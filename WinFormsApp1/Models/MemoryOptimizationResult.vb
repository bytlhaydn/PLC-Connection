Imports System
Imports System.Collections.Generic

''' <summary>
''' Individual memory event captured during memory optimization monitoring.
''' </summary>
Public Class MemoryEvent

    Public Property EventId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now
    Public Property EventType As String ' "Normal", "MemoryWarning", "MemoryCritical", "GCCollection"
    Public Property Message As String
    Public Property MemoryUsageMB As Double

End Class

''' <summary>
''' Sprint 29.5: Summary DTO representing system-wide memory utilization, GC statistics, and pressure detection.
''' </summary>
Public Class MemoryOptimizationResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property ManagedHeapMB As Double
    Public Property WorkingSetMB As Double
    Public Property PrivateMemoryMB As Double

    Public Property Gen0Collections As Integer
    Public Property Gen1Collections As Integer
    Public Property Gen2Collections As Integer

    Public Property IsMemoryPressureDetected As Boolean
    Public Property PressureLevel As String = "Normal" ' "Normal", "Warning", "Critical"

    Public Property OverallMemoryHealthScore As Double = 100.0
    Public Property OverallMemoryHealthStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsMonitoringActive As Boolean

    Public Property MemoryEvents As New List(Of MemoryEvent)()

    ''' <summary>
    ''' Maps numerical Memory Health Score (0-100) to standard status string.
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
