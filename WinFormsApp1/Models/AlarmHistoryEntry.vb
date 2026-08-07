' Sprint 18.1: one historical record of a single alarm occurrence - from the
' moment it was Raised through (eventually) Cleared. Created once by
' AlarmHistoryService.RecordAlarmRaised() and updated in place by
' RecordAlarmCleared() - never duplicated for the same occurrence.
Public Class AlarmHistoryEntry

    ' This history row's own identity - what AlarmHistoryControl uses to
    ' find and update the one matching grid row when the alarm clears.
    Public Property Id As Guid = Guid.NewGuid()

    ' Reserved for the underlying alarm occurrence itself. PLCAlarm carries
    ' no identifier of its own to correlate against, so this currently
    ' always equals Id - kept as a separate property (rather than collapsing
    ' into Id) so Sprint 18.2 (Alarm Filtering) can assign a differentiated
    ' AlarmId (e.g. per Tag+rule) without changing this model.
    Public Property AlarmId As Guid

    Public Property TagName As String

    ' No independent "alarm name" concept exists anywhere upstream (Tag and
    ' alarm condition are the same thing in AlarmService) - always equals
    ' TagName today, kept as its own column purely to match the spec's
    ' required grid layout and to leave room for a real alarm catalog later.
    Public Property AlarmName As String

    Public Property Severity As AlarmSeverity

    Public Property Message As String

    Public Property RaisedTime As DateTime

    Public Property ClearedTime As DateTime?

    Public Property Duration As TimeSpan?

    Public Property State As AlarmHistoryState = AlarmHistoryState.Active

End Class
