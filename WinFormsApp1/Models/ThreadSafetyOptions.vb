Imports System
Imports System.Threading

''' <summary>
''' Sprint 29.4: Options configuration for executing Thread Safety audits and lock contention monitoring.
''' </summary>
Public Class ThreadSafetyOptions

    ''' <summary>
    ''' Timeout threshold in milliseconds for identifying blocked or deadlocked synchronization locks. Defaults to 3000 ms.
    ''' </summary>
    Public Property SyncTimeoutMs As Integer = 3000

    ''' <summary>
    ''' Interval in milliseconds for background deadlock detection sweeps. Defaults to 5000 ms.
    ''' </summary>
    Public Property DeadlockDetectionIntervalMs As Integer = 5000

    ''' <summary>
    ''' Maximum history records to keep in memory for synchronization events. Defaults to 1000.
    ''' </summary>
    Public Property MaxHistoryRecords As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop thread safety monitoring safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
