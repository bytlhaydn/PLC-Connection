' Sprint 15.4: a read-only snapshot of accumulated alarm activity, built
' fresh by AlarmStatisticsService.BuildStatistics() every call from
' counters AlarmControl already maintains (plus the live active count
' AlarmService/PLCService already track) - nothing here is stored or
' computed by a second, independent alarm-tracking mechanism.
Public Class AlarmStatistics

    Public Property TotalAlarms As Integer

    Public Property ActiveAlarms As Integer

    Public Property ClearedAlarms As Integer

    ' Always 0 - no acknowledgment workflow exists anywhere in the alarm
    ' system (AlarmStatus is only Active/Cleared), and this sprint
    ' explicitly does not introduce one.
    Public Property AcknowledgedAlarms As Integer

    ' AlarmSeverity.Error / Warning / Info mapped to High / Medium / Low.
    Public Property HighPriorityAlarms As Integer

    Public Property MediumPriorityAlarms As Integer

    Public Property LowPriorityAlarms As Integer

    ' Alarms per hour of application runtime. 0 when TotalAlarms is 0.
    Public Property AlarmRate As Double

    Public Property LastAlarmTime As DateTime?

    Public Property MostRecentAlarm As PLCAlarm

End Class
