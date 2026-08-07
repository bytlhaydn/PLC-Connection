Imports System
Imports System.Threading

''' <summary>
''' Sprint 28.4: Options configuration for executing Diagnostic Tools tests.
''' </summary>
Public Class DiagnosticToolOptions

    Public Property PlcId As Guid?

    Public Property PlcName As String

    ''' <summary>
    ''' Diagnostic check timeout in milliseconds. Defaults to 5000 ms.
    ''' </summary>
    Public Property TimeoutMs As Integer = 5000

    ''' <summary>
    ''' Cancellation token to stop diagnostics safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
