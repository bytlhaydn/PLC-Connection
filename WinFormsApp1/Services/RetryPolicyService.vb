Imports System
Imports System.Diagnostics
Imports System.Threading.Tasks

''' <summary>
''' Sprint 29.1: Comprehensive Retry Policy Service.
''' Automatically retries transient communication failures for PLC read, write, and connection operations
''' using exponential backoff over existing PLCService communication methods without creating duplicate connections.
''' </summary>
Public Class RetryPolicyService

    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _communicationDiagnosticsService As CommunicationDiagnosticsService

    ' Sprint 3.3A - Unified Write Engine: ExecuteWriteTagWithRetryAsync's
    ' write attempts now go through WriteEngine instead of calling
    ' plcService.WriteTag directly, the same execution path/events/
    ' statistics PLC Monitor/Watch Write/Batch Write all use.
    Private ReadOnly _writeEngine As WriteEngine

    Public Sub New(writeEngine As WriteEngine,
                   Optional plcConnectionManager As PLCConnectionManager = Nothing,
                   Optional communicationDiagnosticsService As CommunicationDiagnosticsService = Nothing)

        _writeEngine = writeEngine
        _plcConnectionManager = plcConnectionManager
        _communicationDiagnosticsService = communicationDiagnosticsService

    End Sub

    ''' <summary>
    ''' Calculates delay in milliseconds for a specific retry attempt based on options and exponential backoff configuration.
    ''' </summary>
    Public Function CalculateDelayMs(attempt As Integer, options As RetryPolicyOptions) As Integer

        If options Is Nothing Then Return 200

        If Not options.UseExponentialBackoff OrElse attempt <= 1 Then
            Return Math.Min(options.InitialDelayMs, options.MaxDelayMs)
        End If

        Dim delay = options.InitialDelayMs * Math.Pow(options.BackoffMultiplier, attempt - 1)
        Return Math.Min(CInt(Math.Round(delay)), options.MaxDelayMs)

    End Function

    ''' <summary>
    ''' Executes an asynchronous operation with retry logic, stopping immediately on success.
    ''' </summary>
    Public Async Function ExecuteActionWithRetryAsync(Of T)(action As Func(Of Task(Of T)),
                                                            operationType As String,
                                                            targetName As String,
                                                            options As RetryPolicyOptions) As Task(Of (Success As Boolean, Value As T, Result As RetryPolicyResult))

        If options Is Nothing Then options = New RetryPolicyOptions()

        Dim maxAttempts = Math.Max(1, options.MaxRetryCount + 1)
        Dim sw = Stopwatch.StartNew()
        Dim lastError As String = String.Empty

        For attempt = 1 To maxAttempts

            If options.CancellationToken.IsCancellationRequested Then
                sw.Stop()
                Dim cancelRes As New RetryPolicyResult With {
                    .OperationType = operationType,
                    .TargetName = targetName,
                    .IsSuccess = False,
                    .AttemptCount = Math.Max(0, attempt - 1),
                    .TotalDurationMs = sw.ElapsedMilliseconds,
                    .ErrorMessage = "Operation cancelled by user request."
                }
                Return (False, CType(Nothing, T), cancelRes)
            End If

            Dim hasError As Boolean = False
            Dim delayMs As Integer = 0

            Try
                Dim res = Await action()
                sw.Stop()

                Dim succRes As New RetryPolicyResult With {
                    .OperationType = operationType,
                    .TargetName = targetName,
                    .IsSuccess = True,
                    .AttemptCount = attempt,
                    .SuccessfulAttempt = attempt,
                    .TotalDurationMs = sw.ElapsedMilliseconds,
                    .ResultValue = res
                }

                If attempt > 1 Then
                    LoggingService.Instance.LogInfo($"Retry Policy for '{operationType}' on '{targetName}' succeeded on attempt {attempt}/{maxAttempts} in {sw.ElapsedMilliseconds} ms.", "RetryPolicyService")
                End If

                Return (True, res, succRes)

            Catch ex As Exception
                lastError = ex.Message
                hasError = True
                If attempt < maxAttempts Then
                    delayMs = CalculateDelayMs(attempt, options)
                    LoggingService.Instance.LogWarning($"Retry Policy for '{operationType}' on '{targetName}' attempt {attempt}/{maxAttempts} failed ({ex.Message}). Retrying in {delayMs} ms...", "RetryPolicyService")
                End If
            End Try

            If hasError AndAlso attempt < maxAttempts AndAlso delayMs > 0 Then
                Try
                    Await Task.Delay(delayMs, options.CancellationToken)
                Catch exTask As TaskCanceledException
                    Exit For
                End Try
            End If

        Next

        sw.Stop()
        Dim failRes As New RetryPolicyResult With {
            .OperationType = operationType,
            .TargetName = targetName,
            .IsSuccess = False,
            .AttemptCount = maxAttempts,
            .SuccessfulAttempt = 0,
            .TotalDurationMs = sw.ElapsedMilliseconds,
            .ErrorMessage = If(String.IsNullOrWhiteSpace(lastError), "Operation failed after maximum retry attempts.", lastError)
        }

        LoggingService.Instance.LogError($"Retry Policy for '{operationType}' on '{targetName}' failed after {maxAttempts} attempts: {failRes.ErrorMessage}", "RetryPolicyService")

        Return (False, CType(Nothing, T), failRes)

    End Function

    ''' <summary>
    ''' Executes a tag read operation with automatic retry policy over existing PLCService.
    ''' </summary>
    Public Async Function ExecuteReadTagWithRetryAsync(plcService As PLCService,
                                                       tag As Tag,
                                                       options As RetryPolicyOptions) As Task(Of (Success As Boolean, Value As Object, Result As RetryPolicyResult))

        If plcService Is Nothing Then
            Dim failRes As New RetryPolicyResult With {
                .OperationType = "Read",
                .TargetName = If(tag IsNot Nothing, tag.Name, "UnknownTag"),
                .IsSuccess = False,
                .ErrorMessage = "PLCService is null."
            }
            Return (False, Nothing, failRes)
        End If

        If tag Is Nothing Then
            Dim failRes As New RetryPolicyResult With {
                .OperationType = "Read",
                .TargetName = "UnknownTag",
                .IsSuccess = False,
                .ErrorMessage = "Tag is null."
            }
            Return (False, Nothing, failRes)
        End If

        Dim action = Function() Task.Run(Function() plcService.ReadTag(tag))
        Return Await ExecuteActionWithRetryAsync(action, "Read", tag.Name, options)

    End Function

    ''' <summary>
    ''' Executes a tag write operation with automatic retry policy over existing PLCService.
    ''' </summary>
    Public Async Function ExecuteWriteTagWithRetryAsync(plcService As PLCService,
                                                        tag As Tag,
                                                        value As Object,
                                                        options As RetryPolicyOptions) As Task(Of (Success As Boolean, Result As RetryPolicyResult))

        If plcService Is Nothing Then
            Dim failRes As New RetryPolicyResult With {
                .OperationType = "Write",
                .TargetName = If(tag IsNot Nothing, tag.Name, "UnknownTag"),
                .IsSuccess = False,
                .ErrorMessage = "PLCService is null."
            }
            Return (False, failRes)
        End If

        If tag Is Nothing Then
            Dim failRes As New RetryPolicyResult With {
                .OperationType = "Write",
                .TargetName = "UnknownTag",
                .IsSuccess = False,
                .ErrorMessage = "Tag is null."
            }
            Return (False, failRes)
        End If

        Dim action = Function() WriteViaEngineAsync(plcService, tag, value)

        Dim res = Await ExecuteActionWithRetryAsync(action, "Write", tag.Name, options)
        Return (res.Success, res.Result)

    End Function

    ' ExecuteActionWithRetryAsync retries purely by catching an exception
    ' from the action it's given - WriteEngine.WriteAsync instead returns a
    ' WriteResult, so this bridges the two: a failed write becomes a thrown
    ' exception here, exactly as the direct plcService.WriteTag(tag, value)
    ' call this replaced already did.
    Private Async Function WriteViaEngineAsync(plcService As PLCService, tag As Tag, value As Object) As Task(Of Boolean)

        Dim result As WriteResult = Await _writeEngine.WriteAsync(plcService, tag, value)

        If Not result.Success Then
            Throw New Exception(result.ErrorMessage)
        End If

        Return True

    End Function

End Class
