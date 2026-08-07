Imports System
Imports System.Threading

''' <summary>
''' Sprint 29.3: Options configuration for registering and managing Global Exception Handling.
''' </summary>
Public Class ExceptionHandlingOptions

    ''' <summary>
    ''' If True, handles Application.ThreadException for UI thread exceptions. Defaults to True.
    ''' </summary>
    Public Property EnableUIThreadHandling As Boolean = True

    ''' <summary>
    ''' If True, handles AppDomain.CurrentDomain.UnhandledException for domain exceptions. Defaults to True.
    ''' </summary>
    Public Property EnableUnhandledDomainHandling As Boolean = True

    ''' <summary>
    ''' If True, handles TaskScheduler.UnobservedTaskException for unobserved task exceptions. Defaults to True.
    ''' </summary>
    Public Property EnableUnobservedTaskHandling As Boolean = True

    ''' <summary>
    ''' If True, logs captured exceptions to LoggingService. Defaults to True.
    ''' </summary>
    Public Property LogToLoggingService As Boolean = True

    ''' <summary>
    ''' If True, generates recovery action notifications for captured exceptions. Defaults to True.
    ''' </summary>
    Public Property NotifyRecoveryAction As Boolean = True

    ''' <summary>
    ''' Maximum history records to keep in memory. Defaults to 1000.
    ''' </summary>
    Public Property MaxHistoryRecords As Integer = 1000

    ''' <summary>
    ''' Optional cancellation token for managing handler tasks.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
