' Sprint 19.1: manages acknowledgement only - entirely independent of
' AlarmService (which continues to raise/clear alarms exactly as before)
' and AlarmHistoryService (which continues owning Raised/Cleared history).
' Acknowledging an alarm never calls anything on AlarmService and never
' changes an AlarmHistoryEntry's own State/ClearedTime - "Acknowledgement
' must NOT clear the alarm."
'
' Keyed entirely by AlarmId (never by TagName or a PLCAlarm reference), so
' acknowledgement survives an alarm clearing (AlarmHistoryEntry.State
' becomes Cleared, but its AlarmId - and therefore this record - is
' untouched) - "its acknowledgement information must remain available
' inside Alarm History."
Public Class AlarmAcknowledgementService

    Private ReadOnly _alarmService As AlarmService
    Private ReadOnly _historyService As AlarmHistoryService

    Private ReadOnly _acknowledgements As New Dictionary(Of Guid, AlarmAcknowledgementInfo)

    ' Raised exactly once per alarm that actually becomes acknowledged -
    ' AlarmControl/AlarmHistoryControl each update exactly one row in
    ' response, never reloading their whole grid. AcknowledgeAll() firing
    ' this once per alarm (via its own calls to Acknowledge()) is what lets
    ' both controls handle "acknowledge one" and "acknowledge all" through
    ' the exact same single-row-update code path.
    Public Event AcknowledgementChanged(info As AlarmAcknowledgementInfo)

    Public Sub New(alarmService As AlarmService, historyService As AlarmHistoryService)

        _alarmService = alarmService
        _historyService = historyService

    End Sub

    ' Acknowledges exactly one alarm occurrence. Returns False (never
    ' throws) for every error case the spec lists - "Alarm not found,"
    ' "Alarm already cleared," and "Duplicate acknowledgement" - so the UI
    ' can distinguish success from a no-op without a try/catch of its own.
    Public Function Acknowledge(alarmId As Guid) As Boolean

        Try

            Dim entry As AlarmHistoryEntry = _historyService.GetById(alarmId)

            If entry Is Nothing Then

                LoggingService.Instance.LogWarning($"Acknowledge failed - alarm not found ({alarmId}).", "AlarmAcknowledgementService")
                Return False

            End If

            ' "Only Active alarms can be acknowledged. Already Cleared
            ' alarms cannot be acknowledged."
            If entry.State <> AlarmHistoryState.Active Then

                LoggingService.Instance.LogWarning($"Acknowledge failed - alarm already cleared ({entry.TagName}).", "AlarmAcknowledgementService")
                Return False

            End If

            ' "If an alarm is already acknowledged, ignore the request. Do
            ' not overwrite AcknowledgedTime."
            If IsAcknowledged(alarmId) Then

                LoggingService.Instance.LogInfo($"Alarm already acknowledged ({entry.TagName}) - request ignored.", "AlarmAcknowledgementService")
                Return False

            End If

            Dim info As New AlarmAcknowledgementInfo With {
                .AlarmId = alarmId,
                .Acknowledged = AlarmAcknowledgementState.Acknowledged,
                .AcknowledgedBy = "System",
                .AcknowledgedTime = DateTime.Now
            }

            _acknowledgements(alarmId) = info

            LoggingService.Instance.LogInfo($"Alarm acknowledged: {entry.TagName}.", "AlarmAcknowledgementService")

            RaiseEvent AcknowledgementChanged(info)

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Acknowledge failed: {ex.Message}", "AlarmAcknowledgementService")
            Return False

        End Try

    End Function

    ' "Acknowledges every currently Active alarm" - reads AlarmService.
    ' CurrentAlarms directly (never a second Active-Alarms list), resolves
    ' each PLCAlarm to its AlarmId via AlarmHistoryService.
    ' GetEntryForAlarm(), and reuses Acknowledge() per alarm so duplicate
    ' detection and logging behave identically whether one alarm or all of
    ' them are acknowledged at once.
    Public Sub AcknowledgeAll()

        Try

            Dim activeAlarms As New List(Of PLCAlarm)(_alarmService.CurrentAlarms)
            Dim acknowledgedCount As Integer = 0

            For Each alarm As PLCAlarm In activeAlarms

                Dim entry As AlarmHistoryEntry = _historyService.GetEntryForAlarm(alarm)

                If entry IsNot Nothing AndAlso Acknowledge(entry.AlarmId) Then
                    acknowledgedCount += 1
                End If

            Next

            LoggingService.Instance.LogInfo($"All alarms acknowledged ({acknowledgedCount}).", "AlarmAcknowledgementService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Acknowledge All failed: {ex.Message}", "AlarmAcknowledgementService")

        End Try

    End Sub

    Public Function IsAcknowledged(alarmId As Guid) As Boolean

        Return GetAcknowledgement(alarmId).Acknowledged = AlarmAcknowledgementState.Acknowledged

    End Function

    ' Never returns Nothing - a never-acknowledged alarmId synthesizes a
    ' fresh NotAcknowledged record on the fly rather than requiring every
    ' caller (AlarmControl/AlarmHistoryControl, rendering "No" for the vast
    ' majority of rows) to null-check first.
    Public Function GetAcknowledgement(alarmId As Guid) As AlarmAcknowledgementInfo

        Dim info As AlarmAcknowledgementInfo = Nothing

        If _acknowledgements.TryGetValue(alarmId, info) Then
            Return info
        End If

        Return New AlarmAcknowledgementInfo With {
            .AlarmId = alarmId,
            .Acknowledged = AlarmAcknowledgementState.NotAcknowledged
        }

    End Function

    ' Reverts alarmId back to NotAcknowledged - not wired to any UI control
    ' this sprint (nothing in the spec triggers it yet), but required by
    ' name in the spec's own public method list, prepared for a future
    ' sprint the same way TrendService.ClearSeries() was created in Sprint
    ' 17.1 before any button called it.
    Public Sub ClearAcknowledgement(alarmId As Guid)

        Try

            If _acknowledgements.Remove(alarmId) Then
                LoggingService.Instance.LogInfo($"Acknowledgement cleared ({alarmId}).", "AlarmAcknowledgementService")
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Acknowledgement clear failed: {ex.Message}", "AlarmAcknowledgementService")

        End Try

    End Sub

End Class
