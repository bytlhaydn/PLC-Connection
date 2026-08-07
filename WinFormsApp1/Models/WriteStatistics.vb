' Sprint 15.3: a read-only snapshot of accumulated PLC write performance,
' built fresh by WriteStatisticsService.BuildStatistics() every call from
' counters DiagnosticsControl already maintains (plus the live queue
' length from WriteQueueService) - nothing here is stored or computed by
' a second, independent mechanism.
Public Class WriteStatistics

    Public Property TotalWrites As Integer

    Public Property SuccessfulWrites As Integer

    Public Property FailedWrites As Integer

    ' Percentage (0-100), rounded to 1 decimal place. 0 when TotalWrites is 0.
    Public Property SuccessRate As Double

    Public Property CurrentWriteLatency As Long?

    Public Property AverageWriteLatency As Double?

    Public Property MinimumWriteLatency As Long?

    Public Property MaximumWriteLatency As Long?

    Public Property LastWriteTime As DateTime?

    Public Property PendingWriteCount As Integer

End Class
