' Sprint 15.2: a read-only snapshot of accumulated PLC read performance,
' built fresh by ReadStatisticsService.BuildStatistics() every call from
' counters DiagnosticsControl already maintains - nothing here is stored
' or computed by a second, independent mechanism.
Public Class ReadStatistics

    Public Property TotalReads As Integer

    Public Property SuccessfulReads As Integer

    Public Property FailedReads As Integer

    ' Percentage (0-100), rounded to 1 decimal place. 0 when TotalReads is 0.
    Public Property SuccessRate As Double

    Public Property CurrentReadLatency As Long?

    Public Property AverageReadLatency As Double?

    Public Property MinimumReadLatency As Long?

    Public Property MaximumReadLatency As Long?

    Public Property LastReadTime As DateTime?

End Class
