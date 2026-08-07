Imports System

''' <summary>
''' Sprint 26.3: DTO holding calculated connection, read/write operation, and latency statistics.
''' </summary>
Public Class CommunicationReportStatistics

    ' Connection History Metrics
    Public Property TotalEvents As Integer
    Public Property ConnectedCount As Integer
    Public Property DisconnectedCount As Integer
    Public Property ReconnectingCount As Integer
    Public Property ReconnectedCount As Integer
    Public Property FailedCount As Integer
    Public Property ConnectionSuccessRate As Double

    ' Read Operation Metrics
    Public Property TotalReadOperations As Integer
    Public Property GoodQualityReads As Integer
    Public Property BadQualityReads As Integer
    Public Property AverageReadDurationMs As Double

    ' Write Operation Metrics
    Public Property TotalWriteOperations As Integer
    Public Property SuccessfulWrites As Integer
    Public Property FailedWrites As Integer
    Public Property AverageWriteDurationMs As Double

    ' Latency Metrics (ms)
    Public Property AverageLatencyMs As Double
    Public Property MaxLatencyMs As Double

End Class
