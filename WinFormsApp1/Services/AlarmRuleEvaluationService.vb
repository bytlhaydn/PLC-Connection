' Always-on background evaluator for user-defined AlarmRules - the piece
' that makes "different alarms per Data Block/tag" actually work, since
' Form1's own existing alarm cycle (ExecuteAlarmTask -> CheckForAlarms)
' only ever reads the 10-tag legacy PLCTags.All list and never touches
' TagRepository at all (confirmed by reading every CheckForAlarms call site
' before this class was added - PLCMonitorControl.vb and Form1.vb, both
' PLCTags.All only).
'
' Runs on its own Timer, started once at application startup and never
' tied to any page's visibility - unlike PLCMonitorPollingService (which
' only polls while PLC Monitor is the docked page, for whichever single
' PLC/Data Block is currently selected there), alarm rules must keep
' evaluating regardless of which page the operator is looking at, exactly
' like Form1's own legacy alarm cycle already does.
'
' Only reads the tags enabled rules actually reference - never a full
' TagRepository scan - resolving each one fresh via TagRepository.GetById
' every cycle (not a cached Address) so a rule stays correct even if its
' tag's address changes after the rule was created.
'
' Owns no detection logic of its own - every raise/clear decision is
' AlarmService.CheckRule's, reached through the exact same
' activeAlarms/RaiseEvent AlarmRaised/AlarmCleared pipeline the legacy
' hardcoded rules already use ("Never create another alarm engine" -
' AlarmHistoryService's own remarks). This class only performs the PLC
' reads AlarmService deliberately stays free of.
Public Class AlarmRuleEvaluationService

    Public Const DefaultIntervalMs As Integer = 2000

    Private ReadOnly _alarmRuleRepository As AlarmRuleRepository
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _alarmService As AlarmService
    Private ReadOnly _readEngine As ReadEngine

    Private ReadOnly _timer As New System.Windows.Forms.Timer()
    Private _cycleInProgress As Boolean = False

    ' The set of rule Ids this service actually evaluated last cycle - the
    ' only way to notice "a rule that used to be enabled just became
    ' disabled/deleted" (GetEnabled() simply stops returning it) so its
    ' possibly-still-active alarm gets cleared instead of staying "active"
    ' forever with nothing left evaluating it.
    Private ReadOnly _previouslyEvaluatedRuleIds As New HashSet(Of Guid)

    Public Sub New(alarmRuleRepository As AlarmRuleRepository,
                   tagRepository As TagRepository,
                   plcConnectionManager As PLCConnectionManager,
                   alarmService As AlarmService,
                   readEngine As ReadEngine)

        _alarmRuleRepository = alarmRuleRepository
        _tagRepository = tagRepository
        _plcConnectionManager = plcConnectionManager
        _alarmService = alarmService
        _readEngine = readEngine

        _timer.Interval = DefaultIntervalMs
        AddHandler _timer.Tick, AddressOf OnTimerTick

    End Sub

    Public Sub Start()

        _timer.Start()

    End Sub

    Public Sub [Stop]()

        _timer.Stop()

    End Sub

    Private Async Sub OnTimerTick(sender As Object, e As EventArgs)

        ' Overlap guard - a tick landing while the previous cycle's reads
        ' are still in flight is simply skipped, the same pattern
        ' PLCMonitorPollingService.OnTimerTick already uses.
        If _cycleInProgress Then
            Return
        End If

        _cycleInProgress = True

        Try

            Dim rules As IReadOnlyList(Of AlarmRule) = _alarmRuleRepository.GetEnabled()
            Dim currentRuleIds As New HashSet(Of Guid)

            ' Strictly sequential, one PLC call at a time - the same
            ' convention every other multi-tag read in this app already
            ' follows (ReadEngine.ReadManyAsync, BatchReadService, ...),
            ' not a new one invented here.
            For Each rule As AlarmRule In rules

                currentRuleIds.Add(rule.Id)

                Try

                    Dim conn As PLCConnection = Nothing

                    If rule.PLCId.HasValue Then
                        conn = _plcConnectionManager.GetConnection(rule.PLCId.Value)
                    End If

                    If conn Is Nothing OrElse Not conn.IsConnected OrElse conn.PLCService Is Nothing Then
                        ' Not connected right now - AlarmService.CheckRule's
                        ' own "no data, no verdict" rule only applies to a
                        ' failed READ; a rule whose PLC isn't even connected
                        ' never reaches that call at all, same effect
                        ' (existing alarm state, if any, is left untouched).
                        Continue For
                    End If

                    Dim tag As Tag = _tagRepository.GetById(rule.TagId)

                    If tag Is Nothing OrElse String.IsNullOrWhiteSpace(tag.Address) Then
                        Continue For
                    End If

                    Dim result As ReadResult = Await _readEngine.ReadAsync(conn.PLCService, tag)

                    _alarmService.CheckRule(rule, result.Value, result.Success)

                Catch ex As Exception

                    ' One rule's evaluation failing unexpectedly must never
                    ' stop the rest of this cycle's rules from being
                    ' checked - mirrors ReadManyAsync's own per-tag
                    ' isolation.
                    LoggingService.Instance.LogException(ex, "AlarmRuleEvaluationService")

                End Try

            Next

            For Each previousRuleId As Guid In _previouslyEvaluatedRuleIds

                If Not currentRuleIds.Contains(previousRuleId) Then
                    _alarmService.ClearRuleAlarmById(previousRuleId)
                End If

            Next

            _previouslyEvaluatedRuleIds.Clear()
            _previouslyEvaluatedRuleIds.UnionWith(currentRuleIds)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmRuleEvaluationService")

        Finally

            _cycleInProgress = False

        End Try

    End Sub

End Class
