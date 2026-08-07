' Sprint 22.4: a statistical summary of one PLC tag's write history
' (Sprint 22.3) over a requested window - never a database entity itself,
' never stored, built fresh by HistoricalAnalyticsService on every call.
Public Class TagWriteAnalyticsResult

    Public Property TagName As String

    Public Property StartDate As DateTime

    Public Property EndDate As DateTime

    Public Property TotalWriteCount As Integer

    Public Property AverageWriteDurationMs As Double?

    Public Property MinWriteDurationMs As Double?

    Public Property MaxWriteDurationMs As Double?

    Public Property LastWriteTime As DateTime?

End Class
