Imports System
Imports System.Threading

''' <summary>
''' Sprint 30.1: Options configuration for executing a Stress Test session.
''' </summary>
Public Class StressTestOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Workload mode for the stress test. Supported values: "ReadOnly", "WriteOnly", "Mixed". Defaults to "Mixed".
    ''' </summary>
    Public Property WorkloadType As String = "Mixed"

    ''' <summary>
    ''' Number of parallel concurrent worker tasks executing workload iterations. Defaults to 4.
    ''' </summary>
    Public Property ConcurrentWorkers As Integer = 4

    ''' <summary>
    ''' Duration of the stress test in seconds. Defaults to 10 seconds.
    ''' </summary>
    Public Property TestDurationSeconds As Integer = 10

    ''' <summary>
    ''' Number of tags included in each batch read/write request during the stress test. Defaults to 20.
    ''' </summary>
    Public Property BatchSize As Integer = 20

    ''' <summary>
    ''' Cancellation token to stop the stress test safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
