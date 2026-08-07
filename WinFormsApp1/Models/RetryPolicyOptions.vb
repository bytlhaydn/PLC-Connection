Imports System
Imports System.Threading

''' <summary>
''' Sprint 29.1: Options configuration for executing operations with a retry policy.
''' </summary>
Public Class RetryPolicyOptions

    ''' <summary>
    ''' Maximum number of retry attempts after initial failure. Defaults to 3.
    ''' </summary>
    Public Property MaxRetryCount As Integer = 3

    ''' <summary>
    ''' Initial delay in milliseconds before the first retry attempt. Defaults to 200 ms.
    ''' </summary>
    Public Property InitialDelayMs As Integer = 200

    ''' <summary>
    ''' If True, applies exponential backoff logic between retries. Defaults to True.
    ''' </summary>
    Public Property UseExponentialBackoff As Boolean = True

    ''' <summary>
    ''' Multiplier applied to initial delay during exponential backoff. Defaults to 2.0.
    ''' </summary>
    Public Property BackoffMultiplier As Double = 2.0

    ''' <summary>
    ''' Maximum cap for retry delay in milliseconds. Defaults to 5000 ms.
    ''' </summary>
    Public Property MaxDelayMs As Integer = 5000

    ''' <summary>
    ''' Cancellation token to cancel pending retry attempts safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
