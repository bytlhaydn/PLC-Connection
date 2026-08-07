Imports System
Imports System.Threading

''' <summary>
''' Sprint 30.3: Options configuration for executing a Communication Benchmark session.
''' </summary>
Public Class CommunicationBenchmarkOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Number of benchmark iterations executed for read and write tests. Defaults to 50.
    ''' </summary>
    Public Property Iterations As Integer = 50

    ''' <summary>
    ''' Number of tags included in each batch read/write iteration during benchmarking. Defaults to 20.
    ''' </summary>
    Public Property BatchSize As Integer = 20

    ''' <summary>
    ''' Cancellation token to stop the benchmark safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
