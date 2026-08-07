' Sprint 22.4: a statistical summary over a window of RuntimeStatistics
' history rows (Sprints 21.4/22.1) - never a database entity itself, never
' stored, built fresh by HistoricalAnalyticsService on every call. Every
' Nullable field is Nothing when SampleCount = 0 (no runtime history rows
' fell inside the requested window) or when the underlying metric was
' itself unavailable on every sample (e.g. CpuUsage's first-ever sample).
Public Class RuntimeAnalyticsResult

    Public Property StartDate As DateTime

    Public Property EndDate As DateTime

    ' How many RuntimeStatistics rows this result was computed from - 0
    ' means "no data in range," distinguishing that honestly from "data
    ' whose values happened to be zero."
    Public Property SampleCount As Integer

    Public Property AverageCpuUsage As Double?
    Public Property MinCpuUsage As Double?
    Public Property MaxCpuUsage As Double?

    Public Property AverageMemoryUsageMB As Double?
    Public Property MinMemoryUsageMB As Double?
    Public Property MaxMemoryUsageMB As Double?

    Public Property AverageWorkingSetMB As Double?
    Public Property PeakWorkingSetMB As Double?

    Public Property AverageThreadCount As Double?
    Public Property PeakThreadCount As Integer?

    Public Property AverageActiveAlarmCount As Double?
    Public Property MaxActiveAlarmCount As Integer?

End Class
