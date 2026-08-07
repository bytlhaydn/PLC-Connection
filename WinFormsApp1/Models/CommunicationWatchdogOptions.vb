Imports System
Imports System.Threading

''' <summary>
''' Sprint 29.2: Options configuration for executing the Communication Watchdog monitoring service.
''' </summary>
Public Class CommunicationWatchdogOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Interval in milliseconds between watchdog health checks. Defaults to 5000 ms.
    ''' </summary>
    Public Property HeartbeatIntervalMs As Integer = 5000

    ''' <summary>
    ''' Timeout threshold in milliseconds for considering communication delayed. Defaults to 10000 ms.
    ''' </summary>
    Public Property TimeoutThresholdMs As Integer = 10000

    ''' <summary>
    ''' Maximum allowed consecutive missed heartbeats before marking a PLC as stalled. Defaults to 3.
    ''' </summary>
    Public Property MaxMissedHeartbeats As Integer = 3

    ''' <summary>
    ''' Cancellation token to stop watchdog monitoring safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
