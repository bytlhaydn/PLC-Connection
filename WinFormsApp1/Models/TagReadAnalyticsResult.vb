' Sprint 22.4: a statistical summary of one PLC tag's read history
' (Sprint 22.2) over a requested window - never a database entity itself,
' never stored, built fresh by HistoricalAnalyticsService on every call.
Public Class TagReadAnalyticsResult

    Public Property TagName As String

    Public Property StartDate As DateTime

    Public Property EndDate As DateTime

    Public Property TotalReadCount As Integer

    ' Sprint 22.2's TagReadHistory only ever contains successful reads (a
    ' failed read is never given a TagRead event at all - see
    ' PLCService.ReadAllTags), so this always equals TotalReadCount today.
    ' Kept as its own column rather than omitted, matching the same
    ' "architectural honesty, not fabrication" precedent TagReadQuality.vb
    ' documents - if a later sprint ever records failed reads, this number
    ' can diverge from TotalReadCount without an analytics model change.
    Public Property SuccessfulReadCount As Integer

    Public Property AverageReadDurationMs As Double?

    Public Property MinReadDurationMs As Double?

    Public Property MaxReadDurationMs As Double?

    Public Property LastReadTime As DateTime?

End Class
