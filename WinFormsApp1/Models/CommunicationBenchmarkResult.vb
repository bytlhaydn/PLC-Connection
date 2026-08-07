Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed communication benchmark metrics and score for a specific PLC connection.
''' </summary>
Public Class PlcBenchmarkItem

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String
    Public Property IsConnected As Boolean

    ' Iteration Totals
    Public Property ReadIterationsCompleted As Integer
    Public Property WriteIterationsCompleted As Integer

    ' Throughput Metrics
    Public Property ReadOpsPerSec As Double
    Public Property ReadTagsPerSec As Double
    Public Property WriteOpsPerSec As Double
    Public Property WriteTagsPerSec As Double

    ' Latency Metrics
    Public Property MinRoundTripMs As Double
    Public Property AvgRoundTripMs As Double
    Public Property MaxRoundTripMs As Double

    ' Benchmark Assessment
    Public Property PlcBenchmarkScore As Double = 100.0
    Public Property PlcBenchmarkStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 30.3: Summary DTO representing system-wide communication benchmark execution results.
''' </summary>
Public Class CommunicationBenchmarkResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property IterationsRequested As Integer
    Public Property BatchSize As Integer
    Public Property TotalIterationsExecuted As Integer

    Public Property OverallReadOpsPerSec As Double
    Public Property OverallReadTagsPerSec As Double
    Public Property OverallWriteOpsPerSec As Double
    Public Property OverallWriteTagsPerSec As Double

    Public Property OverallMinRoundTripMs As Double
    Public Property OverallAvgRoundTripMs As Double
    Public Property OverallMaxRoundTripMs As Double

    Public Property TotalDurationMs As Long

    Public Property OverallBenchmarkScore As Double = 100.0
    Public Property OverallBenchmarkStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcItems As New List(Of PlcBenchmarkItem)()

    ''' <summary>
    ''' Maps numerical Communication Benchmark Score (0-100) to standard status string.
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
