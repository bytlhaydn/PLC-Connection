Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed benchmark performance metrics and score for a specific PLC connection.
''' </summary>
Public Class PlcBenchmarkResult

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String
    Public Property IsConnected As Boolean

    ' Read Throughput Metrics
    Public Property ReadTotalTags As Integer
    Public Property ReadSuccessfulTags As Integer
    Public Property ReadFailedTags As Integer
    Public Property ReadTotalDurationMs As Long
    Public Property ReadThroughputTagsPerSec As Double
    Public Property ReadAvgLatencyMs As Double

    ' Write Throughput Metrics
    Public Property WriteTotalTags As Integer
    Public Property WriteSuccessfulTags As Integer
    Public Property WriteFailedTags As Integer
    Public Property WriteTotalDurationMs As Long
    Public Property WriteThroughputTagsPerSec As Double
    Public Property WriteAvgLatencyMs As Double

    ' Combined Latency Metrics
    Public Property AverageLatencyMs As Double
    Public Property MinLatencyMs As Double
    Public Property MaxLatencyMs As Double

    ' Benchmark Assessment
    Public Property BenchmarkScore As Double = 100.0
    Public Property BenchmarkStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 28.2: Overall summary DTO representing system-wide benchmark execution results.
''' </summary>
Public Class SystemBenchmarkResult

    Public Property BenchmarkId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalPlcsBenchmarked As Integer
    Public Property TotalReadTagsProcessed As Integer
    Public Property TotalWriteTagsProcessed As Integer

    Public Property OverallReadThroughputTagsPerSec As Double
    Public Property OverallWriteThroughputTagsPerSec As Double

    Public Property OverallAverageLatencyMs As Double
    Public Property OverallMinLatencyMs As Double
    Public Property OverallMaxLatencyMs As Double

    Public Property TotalBenchmarkDurationMs As Long

    Public Property OverallBenchmarkScore As Double = 100.0
    Public Property OverallBenchmarkStatus As String = "Excellent"

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcResults As New List(Of PlcBenchmarkResult)()

    ''' <summary>
    ''' Maps numerical Benchmark Score (0-100) to standard status string.
    ''' </summary>
    Public Shared Function MapScoreToStatus(score As Double) As String
        If score >= 90.0 Then
            Return "Excellent"
        ElseIf score >= 75.0 Then
            Return "Good"
        ElseIf score >= 50.0 Then
            Return "Warning"
        Else
            Return "Critical"
        End If
    End Function

End Class
