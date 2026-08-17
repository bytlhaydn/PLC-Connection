Imports System.Diagnostics

' Sprint 3.4 - Unified Read Engine: the one place every repository-based
' runtime read ends up, mirroring WriteEngine (Sprint 3.3A). PLCMonitorControl
' no longer calls PLCService.ReadTag directly for a Tag Manager tag - both its
' single-tag Read and its bulk Read go through ReadAsync/ReadManyAsync below,
' which are the only callers of PLCService.ReadTag(tag As Tag) outside
' PLCService itself. Address/Connection/DataType validation, the read call,
' and the ReadSucceeded/ReadFailed events are each written exactly once here
' instead of once per caller - the same shape future Trend/Watch/Dashboard
' polling can subscribe to or call into unmodified.
'
' Deliberately holds no PLCService of its own - every call takes the
' PLCService to read through as a parameter, the same per-call resolution
' WriteEngine already uses, so this works unmodified for a single-PLC app
' today and a multi-PLC one tomorrow.
'
' PLCService itself is untouched by this sprint and remains the only place
' that talks to S7.Net - this class only ever calls the existing
' ReadTag(tag As Tag) overload PLC Monitor already used, never touching the
' socket itself. No polling and no caching are added here - that is Sprint
' 3.5 and later, per this sprint's explicit scope.
Public Class ReadEngine

    ' A single brief, bounded retry for a transient failure - NOT a
    ' reconnect (never calls PLCService.Connect()/Disconnect(); reconnection
    ' stays exactly where this project already decided it belongs, Form1's
    ' own AttemptAutomaticReconnect, the one owner of the shared PLCService's
    ' connection lifecycle - see PLCRecoveryManager's own remarks on why a
    ' second, racing reconnect path must never exist). This exists because a
    ' bulk read walks hundreds/thousands of tags strictly sequentially
    ' (ReadManyAsync below), so a single dropped packet or momentary latency
    ' spike partway through used to permanently fail every tag from that
    ' point on for the rest of that one pass, with no chance to recover
    ' before the next full read/poll cycle even though the connection itself
    ' was still healthy moments later.
    Private Const MaxAttemptsPerRead As Integer = 2
    Private Const RetryDelayMs As Integer = 200

    ' The single canonical "a read happened" notification, regardless of
    ' single-tag or bulk caller - mirrors WriteEngine.WriteSucceeded/Failed.
    ' Raised only once per ReadAsync call (after the last attempt), not once
    ' per retry.
    Public Event ReadSucceeded(plcService As PLCService, tag As Tag, value As Object, durationMs As Long)
    Public Event ReadFailed(plcService As PLCService, tag As Tag, errorMessage As String)

    ' Single-tag read - used by PLC Monitor's Read button and its post-Write
    ' confirmation read. Validates first (Address/Connection/DataType); a
    ' validation failure never reaches PLCService at all.
    Public Async Function ReadAsync(plcService As PLCService, tag As Tag) As Task(Of ReadResult)

        Dim validationError As String = Nothing

        If Not TryValidate(plcService, tag, validationError) Then
            RaiseEvent ReadFailed(plcService, tag, validationError)
            Return ReadResult.Failure(tag, validationError)
        End If

        Dim stopwatch As Stopwatch = Stopwatch.StartNew()

        For attempt As Integer = 1 To MaxAttemptsPerRead

            Dim shouldRetry As Boolean = False

            Try

                Dim value As Object = Await Task.Run(Function() plcService.ReadTag(tag))

                stopwatch.Stop()

                RaiseEvent ReadSucceeded(plcService, tag, value, stopwatch.ElapsedMilliseconds)

                Return ReadResult.Ok(tag, value)

            Catch ex As Exception

                ' A clean PLC-application-level rejection ("Object does not
                ' exist", "Address out of range", etc. - see
                ' S7ErrorResponseClassifier's own remarks) is a complete,
                ' well-formed reply: retrying sends the exact same rejected
                ' request again and cannot ever succeed, so it is never
                ' retried. Likewise, once plcService.IsConnected has already
                ' flipped False, every remaining tag in this same bulk pass
                ' would otherwise pay this retry's delay for a guaranteed
                ' failure (EnsureConnected() throws before any network round
                ' trip even happens) - hundreds of tags x this delay would
                ' make an already-broken pass take dramatically longer to
                ' finish, so retrying is skipped there too and every
                ' remaining tag fails fast instead, exactly as before this
                ' change. Only a failure that is neither of those - the
                ' genuinely transient case (one dropped packet, a momentary
                ' latency spike) while the socket itself still reports
                ' connected - gets the one extra attempt.
                Dim isLastAttempt As Boolean = (attempt = MaxAttemptsPerRead)

                shouldRetry =
                    Not isLastAttempt AndAlso
                    Not S7ErrorResponseClassifier.IsApplicationErrorResponse(ex.Message) AndAlso
                    plcService.IsConnected

                If Not shouldRetry Then

                    stopwatch.Stop()

                    RaiseEvent ReadFailed(plcService, tag, ex.Message)

                    Return ReadResult.Failure(tag, ex.Message)

                End If

            End Try

            ' Await cannot appear inside a Catch block (BC36943) - the delay
            ' runs here instead, reached only when the Catch above decided
            ' shouldRetry and returned nothing.
            Await Task.Delay(RetryDelayMs)

        Next

        ' Unreachable: the loop above always returns on its last iteration
        ' (isLastAttempt forces isRetryable False, which always returns).
        Throw New InvalidOperationException("ReadAsync retry loop exited without returning.")

    End Function

    ' Bulk read - used by PLC Monitor's grid refresh instead of looping
    ' PLCService directly. Strictly sequential: one tag at a time, over the
    ' one PLC connection passed in - no Parallel.ForEach, no Task.WhenAll, so
    ' this never opens more than the single existing connection at once.
    ' A per-tag failure is captured in that tag's ReadResult and does not
    ' stop the remaining tags from being read, matching the previous
    ' loop-and-catch behavior in PLCMonitorControl.ReadDynamicTagValues.
    Public Async Function ReadManyAsync(plcService As PLCService, tags As IEnumerable(Of Tag)) As Task(Of List(Of ReadResult))

        Dim results As New List(Of ReadResult)

        If tags IsNot Nothing Then

            For Each tag As Tag In tags
                results.Add(Await ReadAsync(plcService, tag))
            Next

        End If

        Return results

    End Function

    ' ---------------------------------------------------------------
    ' Validation - moved here from being implicit/absent in
    ' PLCMonitorControl's direct PLCService.ReadTag calls, so every caller
    ' (UI today, Trend/Watch/Dashboard tomorrow) checks the same gates
    ' instead of each reader growing its own copy.
    ' ---------------------------------------------------------------
    Private Function TryValidate(plcService As PLCService, tag As Tag, ByRef errorMessage As String) As Boolean

        If plcService Is Nothing Then
            errorMessage = "No PLC selected."
            Return False
        End If

        If tag Is Nothing Then
            errorMessage = "No Tag selected."
            Return False
        End If

        If String.IsNullOrWhiteSpace(tag.Address) Then
            errorMessage = "This tag has no runtime address."
            Return False
        End If

        If Not plcService.IsConnected Then
            errorMessage = "PLC is not connected."
            Return False
        End If

        If Not IsSupportedDataType(tag.DataType) Then
            errorMessage = "Datatype is not supported."
            Return False
        End If

        errorMessage = Nothing
        Return True

    End Function

    ' The set of Tag.DataType values PLCService.ReadTag(tag As Tag) actually
    ' handles correctly. Wider than WriteEngine.IsSupportedDataType by
    ' design now: PLCService.ReadTag gained explicit BYTE/WORD/DWORD/DINT/
    ' TIME/STRING[n]/scalar-array dispatch (every PrimitiveTypeResolver
    ' primitive except LREAL, which PlcAddressFormatter never produces an
    ' address string for at all), but WriteTag/WriteEngine were not
    ' extended to match - reading these types is safe and requested;
    ' writing them is a separate, unrequested change this class does not
    ' make on its own.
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

        ' Scalar arrays (e.g. "Array[1..22] of Byte") - PLCService.ReadTag's
        ' ReadArrayTag supports every element type above except STRING[n]
        ' (a STRING array's per-element addressing is a separate, not-yet-
        ' implemented case - see ReadArrayTag's own remarks), so a STRING
        ' array must still report unsupported here rather than claim a read
        ' that would throw.
        Dim arrayMatch As System.Text.RegularExpressions.Match = ArrayDeclarationPattern.Match(normalized)

        If arrayMatch.Success Then

            Dim elementType As String = arrayMatch.Groups(1).Value.Trim()

            Return elementType = "BOOL" OrElse elementType = "INT" OrElse elementType = "REAL" OrElse
                   elementType = "BYTE" OrElse elementType = "WORD" OrElse elementType = "DWORD" OrElse
                   elementType = "DINT" OrElse elementType = "TIME"

        End If

        Return False

    End Function

    Private Shared ReadOnly StringDeclaredLengthPattern As New System.Text.RegularExpressions.Regex(
        "^STRING\[(\d+)\]$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase Or System.Text.RegularExpressions.RegexOptions.CultureInvariant Or System.Text.RegularExpressions.RegexOptions.Compiled)

    ' Same "Array[lower..upper] of ElementType" shape PLCService's own
    ' (address-generation-internal) ArrayTypeDeclaration parses - duplicated
    ' here per this project's established convention for small self-
    ' contained regexes, not shared across classes. Only Group 1 (the
    ' element type) is needed here; bounds/count are PLCService's concern.
    Private Shared ReadOnly ArrayDeclarationPattern As New System.Text.RegularExpressions.Regex(
        "^\s*ARRAY\s*\[\s*-?\d+\s*\.\.\s*-?\d+\s*\]\s*OF\s+(.+?)\s*$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase Or System.Text.RegularExpressions.RegexOptions.CultureInvariant Or System.Text.RegularExpressions.RegexOptions.Compiled)

End Class
