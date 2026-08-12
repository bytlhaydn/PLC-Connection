Imports System.Diagnostics

' Sprint 3.3A - Unified Write Engine: the one place every write in the
' application ends up, regardless of source (PLC Monitor, Watch Write,
' Batch Write, RetryPolicyService today; Recipe/Scripts/Alarm Acknowledge
' in the future) or calling convention (await-until-done vs. fire-and-
' forget). Every mode below funnels into the single private
' ExecuteWriteAsync, which is the only place in this class - and, after
' this sprint, the only place in the application outside PLCService itself
' - that calls PLCService.WriteTag. Datatype validation, the write call,
' and the WriteSucceeded/WriteFailed events are each written exactly once
' here rather than once per caller.
'
' Deliberately holds no PLCService of its own - every call takes the
' PLCService to write through as a parameter, the same per-call resolution
' PLCMonitorControl.ActivePlcService/BatchWriteService/WatchWriteService/
' RetryPolicyService already each do their own way, so this works
' unmodified for a single-PLC app today and a multi-PLC one tomorrow.
'
' PLCService itself is untouched by this sprint and remains the only place
' that talks to S7.Net - this class only ever calls the same
' WriteTag(tag As Tag, value As Object) overload PLC Monitor's Sprint 3.3
' already established, never touching the socket itself.
Public Class WriteEngine

    ' The single canonical "a write happened" notification, regardless of
    ' which mode or caller initiated it - callers that want write
    ' statistics/history/audit subscribe here exactly once instead of each
    ' write source wiring its own copy. See Form1's WriteEngine_WriteSucceeded/
    ' WriteEngine_WriteFailed for where this restores the Write Success %/
    ' Last Write statistics PLC Monitor's Sprint 3.3 direct-write change
    ' stopped feeding.
    Public Event WriteSucceeded(plcService As PLCService, tag As Tag, value As Object, durationMs As Long)
    Public Event WriteFailed(plcService As PLCService, tag As Tag, value As Object, errorMessage As String)

    ' ---------------------------------------------------------------
    ' Mode 1 - WriteAsync: wait until the write has actually completed,
    ' return success/failure. Used today by PLC Monitor (text overload) and
    ' WatchWriteService/RetryPolicyService/BatchWriteService (typed-value
    ' overload, since each of those already has an already-parsed value by
    ' the time it reaches here).
    ' ---------------------------------------------------------------

    ' Text-value overload - for callers working directly from raw UI input
    ' (PLC Monitor's New Value textbox today; a future Recipe/Scripts value
    ' entry). Validates and parses rawText against tag.DataType before
    ' attempting anything on the wire; a validation failure never reaches
    ' PLCService at all.
    Public Async Function WriteAsync(plcService As PLCService, tag As Tag, rawText As String) As Task(Of WriteResult)

        If Not IsSupportedDataType(tag.DataType) Then
            Return WriteResult.Failure("Datatype is not supported.")
        End If

        Dim parsedValue As Object = Nothing
        Dim validationError As String = Nothing

        If Not TryValidateWriteValue(tag.DataType, rawText, parsedValue, validationError) Then
            Return WriteResult.Failure(validationError)
        End If

        Return Await ExecuteWriteAsync(plcService, tag, parsedValue)

    End Function

    ' Typed-value overload - for callers that already have a correctly
    ' typed value and do not need (or want) text validation applied:
    ' WatchWriteService (its own ParseValue already validated/parsed the
    ' text, with its own narrower supported-type list), BatchWriteService
    ' and RetryPolicyService (values come from a batch item/caller, never a
    ' textbox). No IsSupportedDataType gate here - unchanged from how
    ' PLCService.WriteTag(tag As Tag, value) already behaved before this
    ' sprint for any type outside Bool/Real.
    Public Async Function WriteAsync(plcService As PLCService, tag As Tag, value As Object) As Task(Of WriteResult)

        Return Await ExecuteWriteAsync(plcService, tag, value)

    End Function

    ' ---------------------------------------------------------------
    ' Mode 2 - Enqueue: fire-and-forget, for background/bulk writers that
    ' don't need to wait on any individual write. Internally executes
    ' through the exact same ExecuteWriteAsync as both WriteAsync overloads
    ' - the only difference is that the caller does not await the result.
    ' No current caller in the app uses this mode yet (WatchWriteService/
    ' BatchWriteService/RetryPolicyService each need to know their own
    ' write's outcome synchronously - see Sprint 3.3A's report for why);
    ' it exists for a future bulk/background writer (Recipe, Scripts) that
    ' genuinely doesn't need per-item confirmation.
    ' ---------------------------------------------------------------
    Public Sub Enqueue(plcService As PLCService, tag As Tag, value As Object)

        Task.Run(Function() ExecuteWriteAsync(plcService, tag, value))

    End Sub

    ' The one execution path every mode above reaches - the only place in
    ' this class that calls PLCService.WriteTag.
    Private Async Function ExecuteWriteAsync(plcService As PLCService, tag As Tag, value As Object) As Task(Of WriteResult)

        Dim stopwatch As Stopwatch = Stopwatch.StartNew()

        Try

            Await Task.Run(Sub() plcService.WriteTag(tag, value))

            stopwatch.Stop()

            RaiseEvent WriteSucceeded(plcService, tag, value, stopwatch.ElapsedMilliseconds)

            Return WriteResult.Ok()

        Catch ex As Exception

            stopwatch.Stop()

            RaiseEvent WriteFailed(plcService, tag, value, ex.Message)

            Return WriteResult.Failure(ex.Message)

        End Try

    End Function

    ' ---------------------------------------------------------------
    ' Datatype validation - moved here from PLCMonitorControl so every
    ' caller checks the same allow-list and parses text the same way,
    ' instead of each writer keeping its own copy.
    ' ---------------------------------------------------------------

    ' The set of Tag.DataType values this engine's text-validating
    ' WriteAsync overload (and PLCMonitorControl's own pre-flight check,
    ' which calls this directly) treats as supported. String has no length
    ' field anywhere on the repository Tag model to attempt a correct S7
    ' string write with; Byte/DInt/a raw unmapped TIA type name are simply
    ' not implemented yet.
    Public Function IsSupportedDataType(dataType As String) As Boolean

        Dim normalized As String = If(dataType, "").Trim().ToUpperInvariant()

        Return normalized = "BOOL" OrElse normalized = "INT" OrElse normalized = "REAL"

    End Function

    Public Function TryValidateWriteValue(dataType As String, text As String, ByRef value As Object, ByRef errorMessage As String) As Boolean

        Dim normalized As String = If(dataType, "").Trim().ToUpperInvariant()

        Select Case normalized

            Case "BOOL"

                Dim parsedBool As Boolean? = ParseBooleanValue(text)

                If Not parsedBool.HasValue Then
                    errorMessage = "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0."
                    Return False
                End If

                value = parsedBool.Value
                Return True

            Case "INT"

                Dim parsedInt As Short

                If Not Short.TryParse(text, parsedInt) Then
                    errorMessage = "Invalid Int value."
                    Return False
                End If

                value = parsedInt
                Return True

            Case "REAL"

                Dim parsedReal As Single

                If Not Single.TryParse(text, parsedReal) Then
                    errorMessage = "Invalid Real value."
                    Return False
                End If

                value = parsedReal
                Return True

            Case Else

                errorMessage = "Datatype is not supported."
                Return False

        End Select

    End Function

    Private Function ParseBooleanValue(text As String) As Boolean?

        Select Case If(text, "").Trim().ToUpperInvariant()

            Case "ON", "1", "TRUE", "YES"
                Return True

            Case "OFF", "0", "FALSE", "NO"
                Return False

            Case Else
                Return Nothing

        End Select

    End Function

End Class
