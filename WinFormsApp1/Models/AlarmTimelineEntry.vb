' Sprint 18.5: one chronological event in the Alarm Timeline - a single
' moment (Raised or Cleared) from one AlarmHistoryEntry's lifecycle. Each
' AlarmHistoryEntry produces one or two of these (always a Raised event;
' also a Cleared event once ClearedTime exists). Built once by
' AlarmTimelineService and never mutated afterward.
Public Class AlarmTimelineEntry

    Public Property Timestamp As DateTime

    ' Links back to the AlarmHistoryEntry/AlarmDetails this event came from
    ' - both the Raised and Cleared event for the same occurrence share the
    ' same AlarmId, matching "Show Timeline For Selected Alarm."
    Public Property AlarmId As Guid

    Public Property TagName As String

    Public Property AlarmName As String

    Public Property Severity As AlarmSeverity

    Public Property EventType As AlarmEventType

    Public Property Description As String

End Class
