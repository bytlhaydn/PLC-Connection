Imports System
Imports System.Collections.Generic

''' <summary>
''' Individual synchronization event captured during thread safety monitoring.
''' </summary>
Public Class ThreadSyncEvent

    Public Property EventId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property ResourceName As String
    Public Property EventType As String ' "LockAcquired", "ContentionWarning", "DeadlockDetected", "SyncTimeout"

    Public Property DurationMs As Long
    Public Property ThreadId As Integer
    Public Property Message As String

End Class

''' <summary>
''' Detailed thread safety audit status for a specific application component or service.
''' </summary>
Public Class ComponentThreadSafetyStatus

    Public Property ComponentName As String
    Public Property IsThreadSafe As Boolean = True

    Public Property TotalOperations As Integer
    Public Property ContendedOperations As Integer
    Public Property DeadlockCount As Integer

    Public Property AverageWaitMs As Double
    Public Property HealthScore As Double = 100.0
    Public Property StatusText As String = "Healthy"

End Class

''' <summary>
''' Sprint 29.4: Summary DTO representing application-wide thread safety, concurrency statistics, and deadlock status.
''' </summary>
Public Class ThreadSafetyResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property ActiveThreadCount As Integer
    Public Property ThreadPoolWorkerThreads As Integer
    Public Property ThreadPoolCompletionPortThreads As Integer

    Public Property TotalSyncOperations As Integer
    Public Property TotalContendedOperations As Integer
    Public Property TotalDeadlocksDetected As Integer
    Public Property LockContentionRate As Double

    Public Property OverallThreadSafetyScore As Double = 100.0
    Public Property OverallThreadSafetyStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsMonitoringActive As Boolean

    Public Property ComponentStatuses As New List(Of ComponentThreadSafetyStatus)()
    Public Property SyncEvents As New List(Of ThreadSyncEvent)()

    ''' <summary>
    ''' Maps numerical Thread Safety Score (0-100) to standard status string.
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
