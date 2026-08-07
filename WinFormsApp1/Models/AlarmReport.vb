' Sprint 19.4: a generated, read-only Alarm Report snapshot - built once by
' AlarmReportService and never mutated afterward. Every statistic here is
' scoped to [StartDate, EndDate] only (never the entire Alarm History),
' computed via AlarmHistoryStatisticsService's own stateless calculation
' methods - never a second, independent counting pass.
Public Class AlarmReport

    Public Property Title As String

    Public Property GeneratedAt As DateTime

    Public Property StartDate As DateTime

    Public Property EndDate As DateTime

    Public Property TotalAlarms As Integer

    Public Property ActiveAlarms As Integer

    Public Property ClearedAlarms As Integer

    Public Property AcknowledgedAlarms As Integer

    Public Property CriticalAlarms As Integer

    Public Property WarningAlarms As Integer

    Public Property InformationAlarms As Integer

    Public Property AverageDuration As TimeSpan?

    Public Property LongestDuration As TimeSpan?

    ' "Top 10 Most Frequent Alarms: Alarm Name, Occurrences" - reuses
    ' AlarmFrequencyInfo (Sprint 19.2) rather than a new type for the same
    ' two-field shape.
    Public Property TopAlarms As IReadOnlyList(Of AlarmFrequencyInfo)

    ' Not one of the spec's eleven named properties, but which
    ' Daily/Weekly/Monthly/Custom this report actually is - needed so
    ' AlarmReportControl can label the preview without re-deriving it from
    ' StartDate/EndDate.
    Public Property ReportType As AlarmReportType

    ' Not one of the spec's eleven named properties, but the actual
    ' [StartDate, EndDate]-scoped alarm rows the report's own "Alarm Table"
    ' section (and PDF export) render - without this, AlarmReportControl
    ' would have no way to display the table short of re-querying
    ' AlarmHistoryService itself, duplicating what AlarmReportService
    ' already resolved once.
    Public Property Entries As IReadOnlyList(Of AlarmHistoryEntry)

End Class
