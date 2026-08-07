Imports System
Imports System.Threading

''' <summary>
''' Sprint 28.2: Options configuration for executing a System Benchmark test.
''' </summary>
Public Class SystemBenchmarkOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Number of benchmark iterations per PLC. Defaults to 5.
    ''' </summary>
    Public Property Iterations As Integer = 5

    ''' <summary>
    ''' Number of tags per benchmark batch request. Defaults to 50.
    ''' </summary>
    Public Property BatchSize As Integer = 50

    ''' <summary>
    ''' Maximum allowed iteration count limit for validation. Defaults to 50.
    ''' </summary>
    Public Property MaxIterationCount As Integer = 50

    ''' <summary>
    ''' Maximum allowed batch size limit for validation. Defaults to 500.
    ''' </summary>
    Public Property MaxBatchSize As Integer = 500

    ''' <summary>
    ''' Cancellation token to stop the benchmark safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
