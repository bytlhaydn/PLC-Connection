' Sprint 18.4: builds one AlarmDetails per request - never stores, caches,
' or duplicates Alarm History itself. GetDetails() always resolves through
' AlarmHistoryService.GetById() (an O(1) lookup added this sprint), never
' AlarmHistoryService.GetHistory() (which copies+reverses the entire list)
' - "Load only the selected alarm. Do not reload the complete Alarm
' History."
'
' Enrichment never triggers a PLC read of its own: Tag/Address/DataType
' come from TagRepository (already-loaded, in-memory), PLC Name comes from
' PLCConnectionManager's already-open connections (falling back to the
' Tag's own cached PLCName), and Current Value comes from
' WatchMonitoringService.GetCurrentValues() - the same already-cached read
' path TrendEngine (Sprint 17.5) uses, never PLCService/PollingService
' directly.
Public Class AlarmDetailsService

    Private ReadOnly _historyService As AlarmHistoryService
    Private ReadOnly _alarmService As AlarmService
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _watchMonitoringService As WatchMonitoringService

    Public Sub New(historyService As AlarmHistoryService, alarmService As AlarmService, tagRepository As TagRepository,
                   connectionManager As PLCConnectionManager, watchMonitoringService As WatchMonitoringService)

        _historyService = historyService
        _alarmService = alarmService
        _tagRepository = tagRepository
        _connectionManager = connectionManager
        _watchMonitoringService = watchMonitoringService

    End Sub

    ' The public entry point AlarmDetailsForm calls: resolves alarmId to
    ' its one AlarmHistoryEntry, then hands it to BuildDetails(). Returns
    ' Nothing (never throws) for an unknown/stale alarmId - "Unknown Alarm."
    Public Function GetDetails(alarmId As Guid) As AlarmDetails

        Try

            Dim entry As AlarmHistoryEntry = _historyService.GetById(alarmId)

            If entry Is Nothing Then

                LoggingService.Instance.LogWarning($"Alarm details failed - unknown alarm ({alarmId}).", "AlarmDetailsService")
                Return Nothing

            End If

            Return BuildDetails(entry)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm details failed: {ex.Message}", "AlarmDetailsService")
            Return Nothing

        End Try

    End Function

    ' Enriches an already-resolved AlarmHistoryEntry with Tag/PLC/live-value
    ' information. Never itself looks anything up by AlarmId - callers that
    ' already have an AlarmHistoryEntry (e.g. AlarmHistoryControl, which
    ' already holds one per grid row) can call this directly without a
    ' second GetById() round trip.
    Public Function BuildDetails(entry As AlarmHistoryEntry) As AlarmDetails

        If entry Is Nothing Then
            Return Nothing
        End If

        Dim details As New AlarmDetails With {
            .AlarmId = entry.AlarmId,
            .TagName = entry.TagName,
            .AlarmName = entry.AlarmName,
            .Message = entry.Message,
            .Severity = entry.Severity,
            .State = entry.State,
            .RaisedTime = entry.RaisedTime,
            .ClearedTime = entry.ClearedTime,
            .Duration = entry.Duration,
            .Acknowledged = False
        }

        Try

            ' "Current Alarm Status" cross-check against AlarmService's own
            ' live activeAlarms - purely a defensive read, never written
            ' back to entry.State (AlarmHistoryEntry is never mutated here).
            If entry.State = AlarmHistoryState.Active AndAlso _alarmService IsNot Nothing Then

                Dim stillActive As Boolean = False

                For Each activeAlarm As PLCAlarm In _alarmService.CurrentAlarms

                    If activeAlarm.TagName = entry.TagName Then
                        stillActive = True
                        Exit For
                    End If

                Next

                If Not stillActive Then
                    LoggingService.Instance.LogWarning($"Alarm details - History shows Active but AlarmService no longer lists ({entry.TagName}) as active.", "AlarmDetailsService")
                End If

            End If

            Dim tag As Tag = _tagRepository.GetByName(entry.TagName)

            If tag Is Nothing Then

                LoggingService.Instance.LogWarning($"Alarm details - missing Tag ({entry.TagName}).", "AlarmDetailsService")

                details.PLCName = "Unknown"
                details.Address = "Unknown"
                details.DataType = "Unknown"
                details.CurrentValue = "Unknown"

                Return details

            End If

            details.Address = If(String.IsNullOrWhiteSpace(tag.Address), "Unknown", tag.Address)
            details.DataType = If(String.IsNullOrWhiteSpace(tag.DataType), "Unknown", tag.DataType)
            details.PLCName = ResolvePLCName(tag)
            details.CurrentValue = ResolveCurrentValue(tag)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm details enrichment failed: {ex.Message}", "AlarmDetailsService")

            details.PLCName = "Unknown"
            details.Address = "Unknown"
            details.DataType = "Unknown"
            details.CurrentValue = "Unknown"

        End Try

        Return details

    End Function

    ' PLCConnectionManager (the live, currently-open connection's own
    ' Configuration.Name) is tried first - the most up-to-date source.
    ' Falls back to the Tag's own cached PLCName (set at assignment time,
    ' Sprint 14.7) if the PLC isn't currently connected, and finally
    ' "Unknown" - "Missing PLC" - if neither has anything (e.g. the PLC
    ' configuration itself was deleted).
    Private Function ResolvePLCName(tag As Tag) As String

        Try

            If Not tag.PLCId.HasValue Then
                Return "Unknown"
            End If

            Dim connection As PLCConnection = _connectionManager.GetConnection(tag.PLCId.Value)

            If connection IsNot Nothing AndAlso connection.Configuration IsNot Nothing Then
                Return connection.Configuration.Name
            End If

            If Not String.IsNullOrWhiteSpace(tag.PLCName) Then
                Return tag.PLCName
            End If

            LoggingService.Instance.LogWarning($"Alarm details - missing PLC for Tag ({tag.Name}).", "AlarmDetailsService")
            Return "Unknown"

        Catch ex As Exception

            LoggingService.Instance.LogError($"PLC name resolution failed: {ex.Message}", "AlarmDetailsService")
            Return "Unknown"

        End Try

    End Function

    ' Reads WatchMonitoringService's already-cached last-known value - the
    ' same read-only path TrendEngine (Sprint 17.5) uses - never triggers a
    ' PLC read of its own. Only ever populated for a Tag that is also part
    ' of a currently Monitor/Force-mode-active Watch List (the same known
    ' limitation TrendEngine already carries); otherwise "Unknown."
    Private Function ResolveCurrentValue(tag As Tag) As String

        Try

            Dim values As IReadOnlyDictionary(Of Guid, WatchTagValue) = _watchMonitoringService.GetCurrentValues()

            Dim value As WatchTagValue = Nothing

            If values.TryGetValue(tag.Id, value) AndAlso value IsNot Nothing AndAlso value.CurrentValue IsNot Nothing Then
                Return value.CurrentValue.ToString()
            End If

            Return "Unknown"

        Catch ex As Exception

            LoggingService.Instance.LogError($"Current value resolution failed: {ex.Message}", "AlarmDetailsService")
            Return "Unknown"

        End Try

    End Function

End Class
