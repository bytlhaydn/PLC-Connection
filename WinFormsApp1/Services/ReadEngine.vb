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

    ' The single canonical "a read happened" notification, regardless of
    ' single-tag or bulk caller - mirrors WriteEngine.WriteSucceeded/Failed.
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

        Try

            Dim value As Object = Await Task.Run(Function() plcService.ReadTag(tag))

            stopwatch.Stop()

            RaiseEvent ReadSucceeded(plcService, tag, value, stopwatch.ElapsedMilliseconds)

            Return ReadResult.Ok(tag, value)

        Catch ex As Exception

            stopwatch.Stop()

            RaiseEvent ReadFailed(plcService, tag, ex.Message)

            Return ReadResult.Failure(tag, ex.Message)

        End Try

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
    ' handles correctly today (BOOL and REAL explicitly, INT via its Integer
    ' fallback branch) - kept identical to WriteEngine.IsSupportedDataType so
    ' a tag that can be written can also be cleanly read, and vice versa.
    Public Function IsSupportedDataType(dataType As String) As Boolean

        Dim normalized As String = If(dataType, "").Trim().ToUpperInvariant()

        Return normalized = "BOOL" OrElse normalized = "INT" OrElse normalized = "REAL"

    End Function

End Class
