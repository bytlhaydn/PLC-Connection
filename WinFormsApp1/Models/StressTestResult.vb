Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed stress test metrics and score for a specific PLC connection.
''' </summary>
Public Class PlcStressTestItem

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String
    Public Property IsConnected As Boolean

    ' Operation Totals
    Public Property TotalOperations As Integer
    Public Property SuccessfulOps As Integer
    Public Property FailedOps As Integer
    Public Property TotalTagsProcessed As Integer

    ' Throughput Metrics
    Public Property OperationsPerSec As Double
    Public Property TagsPerSec As Double

    ' Latency Metrics
    Public Property MinLatencyMs As Double
    Public Property AvgLatencyMs As Double
    Public Property MaxLatencyMs As Double

    ' Stress Assessment
    Public Property StressScore As Double = 100.0
    Public Property StressStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 30.1: Summary DTO representing system-wide stress test execution results.
''' </summary>
Public Class StressTestResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property WorkloadType As String
    Public Property ConcurrentWorkers As Integer
    Public Property TestDurationSeconds As Integer

    Public Property TotalOperationsExecuted As Integer
    Public Property TotalSuccessfulOps As Integer
    Public Property TotalFailedOps As Integer
    Public Property TotalTagsProcessed As Integer

    Public Property OverallOperationsPerSec As Double
    Public Property OverallTagsPerSec As Double

    Public Property OverallMinLatencyMs As Double
    Public Property OverallAvgLatencyMs As Double
    Public Property OverallMaxLatencyMs As Double

    Public Property TotalDurationMs As Long

    Public Property OverallStressScore As Double = 100.0
    Public Property OverallStressStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcItems As New List(Of PlcStressTestItem)()

    ''' <summary>
    ''' Maps numerical Stress Test Score (0-100) to standard status string.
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
