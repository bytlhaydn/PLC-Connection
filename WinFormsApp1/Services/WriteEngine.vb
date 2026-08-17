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
    ' which calls this directly) treats as supported. Kept in sync with
    ' PLCService.WriteTag(tag As Tag, value)'s own dispatch - every branch
    ' added there (Byte/Word/DWord/DInt/Time/String[n]/scalar-array,
    ' alongside ReadEngine's matching Read-side extension) gets a matching
    ' case in TryValidateWriteValue below. LReal excluded: PlcAddressFormatter
    ' never produces an address string for it, so there is nothing to write
    ' to. STRING arrays excluded for the same reason PLCService.WriteArrayTag
    ' does not implement them - see its own remarks.
    Public Function IsSupportedDataType(dataType As String) As Boolean

        Dim normalized As String = If(dataType, "").Trim().ToUpperInvariant()

        If normalized = "BOOL" OrElse normalized = "INT" OrElse normalized = "REAL" OrElse
           normalized = "BYTE" OrElse normalized = "WORD" OrElse normalized = "DWORD" OrElse
           normalized = "DINT" OrElse normalized = "TIME" Then
            Return True
        End If

        If StringDeclaredLengthPattern.IsMatch(normalized) Then
            Return True
        End If

        Dim arrayMatch As System.Text.RegularExpressions.Match = ArrayDeclarationPattern.Match(normalized)

        If arrayMatch.Success Then

            Dim elementType As String = arrayMatch.Groups(3).Value.Trim()

            Return elementType = "BOOL" OrElse elementType = "INT" OrElse elementType = "REAL" OrElse
                   elementType = "BYTE" OrElse elementType = "WORD" OrElse elementType = "DWORD" OrElse
                   elementType = "DINT" OrElse elementType = "TIME"

        End If

        Return False

    End Function

    ' Matches the "String[13]"-shaped Datatype text TIA Export XML/
    ' TagRepository use for STRING members - same pattern this project
    ' already established in PrimitiveTypeResolver/ReadEngine/PLCService,
    ' duplicated here rather than shared across classes (this project's
    ' existing convention for this exact regex - see those classes' own
    ' comments on why: no new cross-class coupling for a five-line pattern).
    Private Shared ReadOnly StringDeclaredLengthPattern As New System.Text.RegularExpressions.Regex(
        "^STRING\[(\d+)\]$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase Or System.Text.RegularExpressions.RegexOptions.CultureInvariant Or System.Text.RegularExpressions.RegexOptions.Compiled)

    ' Same "Array[lower..upper] of ElementType" shape PLCService's own
    ' ArrayTypeDeclaration/ReadEngine's ArrayDeclarationPattern parse -
    ' duplicated here per this project's established convention. Bounds are
    ' captured (not just the element type, unlike ReadEngine's copy) since
    ' TryValidateWriteValue below needs the element count to check a
    ' comma-separated value list is the right length.
    Private Shared ReadOnly ArrayDeclarationPattern As New System.Text.RegularExpressions.Regex(
        "^\s*ARRAY\s*\[\s*(-?\d+)\s*\.\.\s*(-?\d+)\s*\]\s*OF\s+(.+?)\s*$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase Or System.Text.RegularExpressions.RegexOptions.CultureInvariant Or System.Text.RegularExpressions.RegexOptions.Compiled)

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

            Case "BYTE"

                Dim parsedByte As Byte

                If Not Byte.TryParse(text, parsedByte) Then
                    errorMessage = "Invalid Byte value (0-255)."
                    Return False
                End If

                value = parsedByte
                Return True

            Case "WORD"

                Dim parsedWord As UShort

                If Not UShort.TryParse(text, parsedWord) Then
                    errorMessage = "Invalid Word value (0-65535)."
                    Return False
                End If

                value = parsedWord
                Return True

            Case "DWORD"

                Dim parsedDWord As UInteger

                If Not UInteger.TryParse(text, parsedDWord) Then
                    errorMessage = "Invalid DWord value (0-4294967295)."
                    Return False
                End If

                value = parsedDWord
                Return True

            Case "DINT"

                Dim parsedDInt As Integer

                If Not Integer.TryParse(text, parsedDInt) Then
                    errorMessage = "Invalid DInt value."
                    Return False
                End If

                value = parsedDInt
                Return True

            Case "TIME"

                ' Matches how a Time value is displayed on Read (raw
                ' milliseconds, see PLCMonitorControl.FormatTagValue) -
                ' entering the same number back is the round-trip a user
                ' expects, not a T#... duration literal this project has
                ' never parsed anywhere.
                Dim parsedTimeMs As Integer

                If Not Integer.TryParse(text, parsedTimeMs) Then
                    errorMessage = "Invalid Time value (enter milliseconds as a whole number)."
                    Return False
                End If

                value = parsedTimeMs
                Return True

            Case Else

                Dim stringMatch As System.Text.RegularExpressions.Match = StringDeclaredLengthPattern.Match(normalized)

                If stringMatch.Success Then

                    Dim declaredLength As Integer = Integer.Parse(stringMatch.Groups(1).Value)

                    If text.Length > declaredLength Then
                        errorMessage = $"Value exceeds this String's declared length ({declaredLength})."
                        Return False
                    End If

                    value = text
                    Return True

                End If

                Dim arrayMatch As System.Text.RegularExpressions.Match = ArrayDeclarationPattern.Match(normalized)

                If arrayMatch.Success Then
                    Return TryValidateArrayWriteValue(arrayMatch, text, value, errorMessage)
                End If

                errorMessage = "Datatype is not supported."
                Return False

        End Select

    End Function

    ' Array input is a comma-separated value list, one token per element in
    ' declaration order (e.g. "1,0,1,1,0" for Array[1..5] of Bool) - the
    ' text-box equivalent of what PLCService.WriteArrayTag expects as an
    ' already-typed array. Token count must match the array's own declared
    ' element count exactly; a partial list would otherwise silently leave
    ' the array's remaining PLC-side elements unspecified/unwritten with no
    ' indication which ones.
    Private Function TryValidateArrayWriteValue(arrayMatch As System.Text.RegularExpressions.Match, text As String, ByRef value As Object, ByRef errorMessage As String) As Boolean

        Dim lowerBound As Integer
        Dim upperBound As Integer

        If Not Integer.TryParse(arrayMatch.Groups(1).Value, lowerBound) OrElse
           Not Integer.TryParse(arrayMatch.Groups(2).Value, upperBound) OrElse
           upperBound < lowerBound Then
            errorMessage = "Datatype is not supported."
            Return False
        End If

        Dim elementCount As Integer = upperBound - lowerBound + 1
        Dim elementType As String = arrayMatch.Groups(3).Value.Trim()

        Dim tokens() As String = If(text, "").Split(","c)

        If tokens.Length <> elementCount Then
            errorMessage = $"Expected {elementCount} comma-separated values, got {tokens.Length}."
            Return False
        End If

        For i As Integer = 0 To tokens.Length - 1
            tokens(i) = tokens(i).Trim()
        Next

        Select Case elementType

            Case "BOOL"

                Dim boolValues(elementCount - 1) As Boolean

                For i As Integer = 0 To elementCount - 1
                    Dim parsedBool As Boolean? = ParseBooleanValue(tokens(i))
                    If Not parsedBool.HasValue Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not ON/OFF, TRUE/FALSE, YES/NO or 1/0."
                        Return False
                    End If
                    boolValues(i) = parsedBool.Value
                Next

                value = boolValues
                Return True

            Case "BYTE"

                Dim byteValues(elementCount - 1) As Byte

                For i As Integer = 0 To elementCount - 1
                    If Not Byte.TryParse(tokens(i), byteValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid Byte (0-255)."
                        Return False
                    End If
                Next

                value = byteValues
                Return True

            Case "WORD"

                Dim wordValues(elementCount - 1) As UShort

                For i As Integer = 0 To elementCount - 1
                    If Not UShort.TryParse(tokens(i), wordValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid Word (0-65535)."
                        Return False
                    End If
                Next

                value = wordValues
                Return True

            Case "INT"

                Dim intValues(elementCount - 1) As Short

                For i As Integer = 0 To elementCount - 1
                    If Not Short.TryParse(tokens(i), intValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid Int."
                        Return False
                    End If
                Next

                value = intValues
                Return True

            Case "DWORD"

                Dim dwordValues(elementCount - 1) As UInteger

                For i As Integer = 0 To elementCount - 1
                    If Not UInteger.TryParse(tokens(i), dwordValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid DWord (0-4294967295)."
                        Return False
                    End If
                Next

                value = dwordValues
                Return True

            Case "DINT", "TIME"

                Dim dintValues(elementCount - 1) As Integer

                For i As Integer = 0 To elementCount - 1
                    If Not Integer.TryParse(tokens(i), dintValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid whole number."
                        Return False
                    End If
                Next

                value = dintValues
                Return True

            Case "REAL"

                Dim realValues(elementCount - 1) As Single

                For i As Integer = 0 To elementCount - 1
                    If Not Single.TryParse(tokens(i), realValues(i)) Then
                        errorMessage = $"Value #{i + 1} ('{tokens(i)}') is not a valid Real."
                        Return False
                    End If
                Next

                value = realValues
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
