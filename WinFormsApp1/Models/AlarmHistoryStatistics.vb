' Sprint 19.2: a read-only snapshot of Alarm History statistics, maintained
' incrementally by AlarmHistoryStatisticsService. Named AlarmHistoryStatistics
' (not AlarmStatistics) to avoid colliding with the pre-existing Sprint 15.4
' Models/AlarmStatistics.vb, which still feeds the Dashboard's own Alarm
' Statistics panel with a different shape and is left untouched by this
' sprint.
Public Class AlarmHistoryStatistics

    Public Property TotalAlarms As Integer

    Public Property ActiveAlarms As Integer

    Public Property ClearedAlarms As Integer

    Public Property AcknowledgedAlarms As Integer

    Public Property UnacknowledgedAlarms As Integer

    ' AlarmSeverity.Error is reported here as "Critical" - the same
    ' Information/Warning/Alarm-or-Critical mapping onto the real 3-value
    ' AlarmSeverity enum already established in Sprint 18.2's Alarm
    ' Filtering (Severity ComboBox), reused rather than reinvented.
    Public Property CriticalAlarms As Integer

    Public Property WarningAlarms As Integer

    Public Property InformationAlarms As Integer

    ' Nothing when there are no Cleared alarms yet - "No Cleared Alarms" -
    ' displayed as "N/A" rather than a misleading zero duration.
    Public Property AverageAlarmDuration As TimeSpan?

    Public Property LongestAlarmDuration As TimeSpan?

    ' Nothing when Alarm History is empty - "No Alarm History."
    Public Property MostFrequentAlarm As AlarmFrequencyInfo

End Class

' "Most Frequent Alarm returns Alarm Name, Occurrence Count" - both values
' together, so this is what AlarmHistoryStatistics.MostFrequentAlarm
' actually holds.
Public Class AlarmFrequencyInfo

    Public Property AlarmName As String

    Public Property OccurrenceCount As Integer

End Class
