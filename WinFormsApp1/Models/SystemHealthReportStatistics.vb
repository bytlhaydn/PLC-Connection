Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents detailed metrics and score for a specific health category (Runtime, Communication, PLC, Alarm).
''' </summary>
Public Class SystemHealthCategorySummary

    Public Property CategoryName As String
    Public Property WeightPercent As Double
    Public Property CategoryScore As Double
    Public Property HealthStatus As String
    Public Property MetricValueStr As String
    Public Property SummaryText As String

End Class

''' <summary>
''' Sprint 26.5: DTO holding overall System Health Score (0-100), Health Status, weighted sub-scores, and subsystem metrics.
''' </summary>
Public Class SystemHealthReportStatistics

    ' Overall Health Metrics
    Public Property HealthScore As Double = 100.0
    Public Property HealthStatus As String = "Excellent"

    ' Weighted Category Sub-Scores (0 - 100)
    Public Property RuntimePerformanceScore As Double = 100.0
    Public Property CommunicationReliabilityScore As Double = 100.0
    Public Property PlcAvailabilityScore As Double = 100.0
    Public Property AlarmConditionScore As Double = 100.0

    ' Runtime Subsystem Metrics
    Public Property AverageCpuUsage As Double
    Public Property MaxCpuUsage As Double
    Public Property AverageMemoryMB As Double
    Public Property MaxMemoryMB As Double
    Public Property TotalSnapshots As Integer

    ' PLC Subsystem Metrics
    Public Property TotalPlcs As Integer
    Public Property ConnectedPlcs As Integer
    Public Property DisconnectedPlcs As Integer
    Public Property PlcAvailabilityRate As Double

    ' Communication Subsystem Metrics
    Public Property ConnectionSuccessRate As Double = 100.0
    Public Property TotalHistoryEvents As Integer
    Public Property SuccessfulConnects As Integer
    Public Property FailedConnects As Integer
    Public Property ReconnectedCount As Integer

    ' Alarm Subsystem Metrics
    Public Property TotalAlarms As Integer
    Public Property ActiveAlarmCount As Integer
    Public Property ClearedAlarmCount As Integer
    Public Property CriticalAlarmCount As Integer

    ' Detailed Health Categories List
    Public Property CategorySummaries As New List(Of SystemHealthCategorySummary)()

    ''' <summary>
    ''' Maps a numerical Health Score (0-100) to standard Health Status text.
    ''' 90-100 -> Excellent
    ''' 75-89  -> Good
    ''' 50-74  -> Warning
    ''' 0-49   -> Critical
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
