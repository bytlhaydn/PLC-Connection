Imports System
Imports System.Threading

''' <summary>
''' Sprint 30.4: Options configuration for executing a Recovery Testing session.
''' </summary>
Public Class RecoveryTestOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Maximum allowed duration in milliseconds for a recovery scenario test pass. Defaults to 5000 ms.
    ''' </summary>
    Public Property RecoveryTimeoutMs As Integer = 5000

    ''' <summary>
    ''' Maximum retry attempts for transient recovery operations. Defaults to 3.
    ''' </summary>
    Public Property MaxRetryAttempts As Integer = 3

    ''' <summary>
    ''' Cancellation token to stop recovery testing safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
