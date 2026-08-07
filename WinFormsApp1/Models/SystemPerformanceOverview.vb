' Sprint 15.7: a read-only snapshot of overall application health, built
' fresh by PerformanceDashboardService.BuildOverview() every call purely
' by combining the six statistics services from Sprints 15.1-15.6 -
' nothing here is measured directly, and no new statistic is introduced.
Public Class SystemPerformanceOverview

    ' All five scores are 0-100 (percentage). Nothing when the inputs
    ' needed to compute them aren't available (e.g. PLCHealth when no PLC
    ' is configured at all).
    Public Property OverallHealth As Double?

    Public Property CommunicationHealth As Double?

    Public Property PLCHealth As Double?

    Public Property SystemHealth As Double?

    Public Property PerformanceScore As Double?

    Public Property ConnectedPLCs As Integer

    Public Property PollingPLCs As Integer

    Public Property ReadSuccessRate As Double

    Public Property WriteSuccessRate As Double

    Public Property AlarmCount As Integer

    Public Property CommunicationErrors As Integer

    Public Property CpuUsage As Double?

    Public Property MemoryUsage As Double?

    Public Property ApplicationUptime As TimeSpan?

End Class
