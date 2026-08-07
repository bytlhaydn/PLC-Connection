Imports System
Imports System.Threading

''' <summary>
''' Sprint 28.3: Options configuration for executing a Performance Profiler session.
''' </summary>
Public Class PerformanceProfilerOptions

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Duration threshold in milliseconds for identifying slow read/write operations. Defaults to 500 ms.
    ''' </summary>
    Public Property SlowOperationThresholdMs As Long = 500

    ''' <summary>
    ''' Maximum allowed records limit for validation. Defaults to 10000.
    ''' </summary>
    Public Property MaxRecords As Integer = 10000

    ''' <summary>
    ''' Cancellation token to stop profiling safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
