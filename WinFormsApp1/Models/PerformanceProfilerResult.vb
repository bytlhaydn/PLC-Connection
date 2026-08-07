Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed performance profiling metrics and score for a specific PLC connection.
''' </summary>
Public Class PlcPerformanceProfile

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String
    Public Property IsConnected As Boolean

    ' Read Operation Profiling
    Public Property TotalReads As Integer
    Public Property AverageReadMs As Double
    Public Property PeakReadMs As Double

    ' Write Operation Profiling
    Public Property TotalWrites As Integer
    Public Property AverageWriteMs As Double
    Public Property PeakWriteMs As Double

    ' Latency & Slow Operations
    Public Property AverageLatencyMs As Double
    Public Property SlowOperationCount As Integer

    ' Performance Assessment
    Public Property PerformanceScore As Double = 100.0
    Public Property PerformanceStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 28.3: Overall summary DTO representing application runtime performance profiling results.
''' </summary>
Public Class PerformanceProfilerResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property StartDate As DateTime
    Public Property EndDate As DateTime

    ' Resource Usage Profiling
    Public Property TotalRuntimeSnapshots As Integer
    Public Property AverageCpuUsage As Double
    Public Property PeakCpuUsage As Double
    Public Property AverageMemoryMB As Double
    Public Property PeakMemoryMB As Double
    Public Property AverageWorkingSetMB As Double
    Public Property PeakWorkingSetMB As Double

    ' Thread Count Profiling
    Public Property AverageThreadCount As Double
    Public Property PeakThreadCount As Integer

    ' Operation & Latency Profiling
    Public Property TotalReadsProfiled As Integer
    Public Property TotalWritesProfiled As Integer
    Public Property AverageLatencyMs As Double
    Public Property MinLatencyMs As Double
    Public Property MaxLatencyMs As Double

    ' Bottleneck Analysis
    Public Property SlowOperationThresholdMs As Long = 500
    Public Property SlowOperationCount As Integer
    Public Property IdentifiedBottlenecks As New List(Of String)()

    ' Overall Assessment
    Public Property OverallPerformanceScore As Double = 100.0
    Public Property OverallPerformanceStatus As String = "Excellent"

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcProfiles As New List(Of PlcPerformanceProfile)()

    ''' <summary>
    ''' Maps numerical Performance Score (0-100) to standard status string.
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
