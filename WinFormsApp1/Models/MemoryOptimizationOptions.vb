Imports System
Imports System.Threading

''' <summary>
''' Sprint 29.5: Options configuration for executing Memory Optimization monitoring audits.
''' </summary>
Public Class MemoryOptimizationOptions

    ''' <summary>
    ''' Interval in milliseconds between memory health audits. Defaults to 5000 ms.
    ''' </summary>
    Public Property MonitoringIntervalMs As Integer = 5000

    ''' <summary>
    ''' Memory usage warning threshold in megabytes. Defaults to 250.0 MB.
    ''' </summary>
    Public Property MemoryWarningMB As Double = 250.0

    ''' <summary>
    ''' Memory usage critical threshold in megabytes. Defaults to 500.0 MB.
    ''' </summary>
    Public Property MemoryCriticalMB As Double = 500.0

    ''' <summary>
    ''' Maximum history records to keep in memory for memory events. Defaults to 1000.
    ''' </summary>
    Public Property MaxHistoryRecords As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop memory monitoring safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
