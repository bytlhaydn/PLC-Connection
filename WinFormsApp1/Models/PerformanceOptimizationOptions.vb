Imports System
Imports System.Threading

''' <summary>
''' Sprint 30.2: Options configuration for executing a Performance Optimization analysis.
''' </summary>
Public Class PerformanceOptimizationOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Duration of the performance analysis in seconds. Defaults to 10 seconds.
    ''' </summary>
    Public Property AnalysisDurationSeconds As Integer = 10

    ''' <summary>
    ''' Interval in milliseconds between performance metric samples. Defaults to 1000 ms.
    ''' </summary>
    Public Property SamplingIntervalMs As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop the performance analysis safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
