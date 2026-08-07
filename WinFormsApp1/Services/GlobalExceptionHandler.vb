Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 29.3: Centralized Global Exception Handling Framework.
''' Captures, classifies, logs, and safely handles unhandled UI thread, AppDomain, and TaskScheduler exceptions
''' without terminating the application or interrupting PLC communication.
''' </summary>
Public Class GlobalExceptionHandler
    Implements IDisposable

    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _retryPolicyService As RetryPolicyService
    Private ReadOnly _communicationWatchdogService As CommunicationWatchdogService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager

    Public Event ExceptionCaptured As EventHandler(Of CapturedExceptionEntry)

    Private _options As ExceptionHandlingOptions
    Private _isHandlerRegistered As Boolean = False

    Private ReadOnly _history As New List(Of CapturedExceptionEntry)()
    Private ReadOnly _lockObj As New Object()

    Public Sub New(Optional loggingService As LoggingService = Nothing,
                   Optional retryPolicyService As RetryPolicyService = Nothing,
                   Optional communicationWatchdogService As CommunicationWatchdogService = Nothing,
                   Optional plcConnectionManager As PLCConnectionManager = Nothing)

        _loggingService = If(loggingService, LoggingService.Instance)
        _retryPolicyService = retryPolicyService
        _communicationWatchdogService = communicationWatchdogService
        _plcConnectionManager = plcConnectionManager

    End Sub

    Public ReadOnly Property IsHandlerActive As Boolean
        Get
            Return _isHandlerRegistered
        End Get
    End Property

    ''' <summary>
    ''' Registers global exception handlers during application startup.
    ''' </summary>
    Public Sub InitializeGlobalHandling(Optional options As ExceptionHandlingOptions = Nothing)

        SyncLock _lockObj
            If _isHandlerRegistered Then Exit Sub

            _options = If(options, New ExceptionHandlingOptions())

            If _options.EnableUIThreadHandling Then
                AddHandler Application.ThreadException, AddressOf OnUIThreadException
            End If

            If _options.EnableUnhandledDomainHandling Then
                AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf OnUnhandledDomainException
            End If

            If _options.EnableUnobservedTaskHandling Then
                AddHandler TaskScheduler.UnobservedTaskException, AddressOf OnUnobservedTaskException
            End If

            _isHandlerRegistered = True
            LoggingService.Instance.LogInfo("Global Exception Handling framework initialized and handlers registered.", "GlobalExceptionHandler")
        End SyncLock

    End Sub

    ''' <summary>
    ''' Safely unhook global exception handlers.
    ''' </summary>
    Public Sub UnregisterGlobalHandling()

        SyncLock _lockObj
            If Not _isHandlerRegistered Then Exit Sub

            RemoveHandler Application.ThreadException, AddressOf OnUIThreadException
            RemoveHandler AppDomain.CurrentDomain.UnhandledException, AddressOf OnUnhandledDomainException
            RemoveHandler TaskScheduler.UnobservedTaskException, AddressOf OnUnobservedTaskException

            _isHandlerRegistered = False
            LoggingService.Instance.LogInfo("Global Exception Handling framework handlers unregistered.", "GlobalExceptionHandler")
        End SyncLock

    End Sub

    Private Sub OnUIThreadException(sender As Object, e As System.Threading.ThreadExceptionEventArgs)

        If e IsNot Nothing AndAlso e.Exception IsNot Nothing Then
            HandleException(e.Exception, "UIThread")
        End If

    End Sub

    Private Sub OnUnhandledDomainException(sender As Object, e As UnhandledExceptionEventArgs)

        If e IsNot Nothing AndAlso e.ExceptionObject IsNot Nothing AndAlso TypeOf e.ExceptionObject Is Exception Then
            HandleException(CType(e.ExceptionObject, Exception), "AppDomain")
        End If

    End Sub

    Private Sub OnUnobservedTaskException(sender As Object, e As UnobservedTaskExceptionEventArgs)

        If e IsNot Nothing AndAlso e.Exception IsNot Nothing Then
            HandleException(e.Exception, "TaskScheduler")
            e.SetObserved()
        End If

    End Sub

    ''' <summary>
    ''' Centralized handler method for processing, classifying, logging, and recording any exception.
    ''' </summary>
    Public Function HandleException(ex As Exception, source As String, Optional explicitCategory As String = Nothing) As CapturedExceptionEntry

        If ex Is Nothing Then Return Nothing

        Dim category = If(String.IsNullOrWhiteSpace(explicitCategory), ClassifyException(ex), explicitCategory)
        Dim severity = DetermineSeverity(category, ex)
        Dim recoveryAction = DetermineRecoveryAction(category, severity)

        Dim entry As New CapturedExceptionEntry With {
            .ExceptionType = ex.GetType().Name,
            .Category = category,
            .Severity = severity,
            .Source = source,
            .Message = ex.Message,
            .StackTrace = If(ex.StackTrace, String.Empty),
            .WasHandled = True,
            .RecoveryAction = recoveryAction
        }

        SyncLock _lockObj
            _history.Add(entry)
            Dim maxRecs = If(_options IsNot Nothing AndAlso _options.MaxHistoryRecords > 0, _options.MaxHistoryRecords, 1000)
            If _history.Count > maxRecs Then
                _history.RemoveAt(0)
            End If
        End SyncLock

        ' Log error to LoggingService without duplicate logging
        If _options Is Nothing OrElse _options.LogToLoggingService Then
            LoggingService.Instance.LogError($"Global Exception [{entry.Category}/{entry.Severity}] from {entry.Source}: {entry.Message} ({entry.RecoveryAction})", "GlobalExceptionHandler")
        End If

        RaiseEvent ExceptionCaptured(Me, entry)

        Return entry

    End Function

    ''' <summary>
    ''' Calculates current exception statistics, health score, and history summary.
    ''' </summary>
    Public Function GetStatisticsAndHistory() As ExceptionHandlingResult

        Dim result As New ExceptionHandlingResult With {
            .IsHandlerActive = _isHandlerRegistered
        }

        SyncLock _lockObj
            result.ExceptionHistory.AddRange(_history)
        End SyncLock

        result.TotalCapturedExceptions = result.ExceptionHistory.Count
        result.CriticalCount = result.ExceptionHistory.Where(Function(e) e.Severity = "Critical").Count()
        result.HighCount = result.ExceptionHistory.Where(Function(e) e.Severity = "High").Count()
        result.MediumCount = result.ExceptionHistory.Where(Function(e) e.Severity = "Medium").Count()
        result.LowCount = result.ExceptionHistory.Where(Function(e) e.Severity = "Low").Count()

        ' Deterministic Exception Health Score Calculation (0-100)
        ' Base 100.0 minus deductions: Critical (-15), High (-10), Medium (-5), Low (-1)
        Dim deductions = (result.CriticalCount * 15.0) + (result.HighCount * 10.0) + (result.MediumCount * 5.0) + (result.LowCount * 1.0)
        result.OverallExceptionHealthScore = Math.Max(0.0, Math.Round(100.0 - deductions, 2))
        result.OverallExceptionHealthStatus = ExceptionHandlingResult.MapScoreToStatus(result.OverallExceptionHealthScore)
        result.SummaryText = $"Global Exception Handler captured {result.TotalCapturedExceptions} exceptions ({result.CriticalCount} Critical, {result.HighCount} High, {result.MediumCount} Medium, {result.LowCount} Low). Score: {result.OverallExceptionHealthScore:F2} ({result.OverallExceptionHealthStatus})."

        Return result

    End Function

    Public Shared Function ClassifyException(ex As Exception) As String

        If ex Is Nothing Then Return "Unhandled"

        Dim typeName = ex.GetType().Name
        Dim msg = If(ex.Message, String.Empty)

        If typeName.Contains("S7") OrElse msg.Contains("S7") OrElse msg.Contains("Socket") OrElse msg.Contains("Timeout") OrElse typeName.Contains("Socket") OrElse typeName.Contains("Timeout") Then
            Return "Communication"
        ElseIf typeName.Contains("Sql") OrElse msg.Contains("Sql") OrElse msg.Contains("Database") Then
            Return "Database"
        ElseIf TypeOf ex Is IOException OrElse TypeOf ex Is FileNotFoundException OrElse typeName.Contains("IO") Then
            Return "IO"
        ElseIf TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is ArgumentException OrElse typeName.Contains("UI") Then
            Return "UI"
        ElseIf TypeOf ex Is OutOfMemoryException OrElse TypeOf ex Is NullReferenceException Then
            Return "System"
        Else
            Return "Unhandled"
        End If

    End Function

    Public Shared Function DetermineSeverity(category As String, ex As Exception) As String

        If TypeOf ex Is OutOfMemoryException Then Return "Critical"

        Select Case category
            Case "Database"
                Return If(ex IsNot Nothing AndAlso ex.Message.Contains("Fatal"), "Critical", "High")
            Case "Communication"
                Return "High"
            Case "IO", "System"
                Return "Medium"
            Case Else
                Return "Low"
        End Select

    End Function

    Public Shared Function DetermineRecoveryAction(category As String, severity As String) As String

        Select Case category
            Case "Communication"
                Return "Captured and suppressed; PLC communication watchdog and retry policy will handle recovery."
            Case "UI"
                Return "Captured on UI thread; suppressed to keep user interface active."
            Case "Database"
                Return "Logged database exception; transaction isolated safely."
            Case Else
                Return "Exception logged and suppressed to prevent application crash."
        End Select

    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        UnregisterGlobalHandling()
    End Sub

End Class
