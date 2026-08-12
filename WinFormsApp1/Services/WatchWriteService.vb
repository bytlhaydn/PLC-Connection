' Sprint 16.6: writes PLC values from Watch Table without ever touching
' Siemens/S7.Net directly and without inventing a new queueing mechanism.
'
' Sprint 16.2-16.5 already solved the equivalent problem for reads by
' giving every PLC its own PLCService/PollingService instance
' (PLCConnectionManager/PLCPollingManager, Sprint 14.5/14.6) and having
' WatchMonitoringService subscribe to each one's already-running
' PollRequested tick. This class does the same thing for writes: every PLC
' that Watch Table ever writes to gets its own pending-write queue, and
' this class attaches to that PLC's existing PollRequested tick to drain
' it - reusing PLCPollingManager's already-running polling exactly as
' WatchMonitoringService already does, never a new timer or thread.
'
' Sprint 3.3A - Unified Write Engine: the per-PLC queue now holds the
' repository Tag itself (PendingWatchWrite) instead of a PLCTag built via
' this class's own MapDataType - the actual write, at drain time, goes
' through WriteEngine.WriteAsync (the same one PLC Monitor/Batch Write/
' RetryPolicyService all use) instead of calling PLCService.WriteTag
' directly, so the datatype dispatch/events/statistics live in exactly one
' place across the whole app. WriteCompleted's own contract/payload is
' unchanged - WatchTableControl needs no changes.
Public Class WatchWriteService

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _watchMonitoringService As WatchMonitoringService
    Private ReadOnly _writeEngine As WriteEngine

    ' A pending write still waiting for its PLC's next poll tick to drain
    ' it - carries the repository Tag directly (see header comment) rather
    ' than a PLCTag.
    Private Class PendingWatchWrite
        Public Property Tag As Tag
        Public Property Value As Object
    End Class

    ' One queue per PLC, created the first time a write targets that PLC -
    ' mirrors PLCConnectionManager/PLCPollingManager's own "every PLC gets
    ' its own instance, never shared" pattern.
    Private ReadOnly _writeQueues As New Dictionary(Of Guid, Queue(Of PendingWatchWrite))

    Private ReadOnly _subscribedSessions As New Dictionary(Of Guid, PollingService)
    Private ReadOnly _pollHandlers As New Dictionary(Of Guid, PollingService.PollRequestedEventHandler)

    ' The value displayed just before each pending write was queued, keyed
    ' by Tag Name (unique, enforced by TagValidator) - used to populate
    ' WatchWriteResult.OldValue once the write actually completes.
    Private ReadOnly _lastKnownOldValues As New Dictionary(Of String, Object)

    ' Raised once a queued write is actually processed - success or
    ' failure - by an existing poll tick. WatchTableControl subscribes to
    ' update the grid (Current Value/Timestamp/highlight on success, or
    ' restore the previous value and show the error on failure).
    Public Event WriteCompleted(result As WatchWriteResult)

    Public Sub New(connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   tagRepository As TagRepository,
                   watchMonitoringService As WatchMonitoringService,
                   writeEngine As WriteEngine)

        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _tagRepository = tagRepository
        _watchMonitoringService = watchMonitoringService
        _writeEngine = writeEngine

    End Sub

    ' Validates and enqueues a write. The returned result reflects only
    ' whether the value was accepted and queued - never blocks the UI
    ' thread waiting for the PLC, so a genuine hardware success/failure is
    ' only known later, through WriteCompleted.
    Public Function WriteValue(tagId As Guid, inputValue As String) As WatchWriteResult

        Try

            Dim tag As Tag = _tagRepository.GetById(tagId)

            If tag Is Nothing Then

                LoggingService.Instance.LogError("Validation failed: Tag no longer exists.", "WatchWriteService")
                Return BuildWriteResult(False, "(Missing Tag)", Nothing, Nothing, "Tag no longer exists.")

            End If

            LoggingService.Instance.LogInfo($"Write requested: {tag.Name} = {inputValue}.", "WatchWriteService")

            Dim oldValue As Object = GetLastKnownValue(tagId)

            Dim validation As ValidationResult = ValidateValue(tag, inputValue)

            If Not validation.IsValid Then

                LoggingService.Instance.LogError($"Validation failed: {tag.Name} - {validation.ErrorMessage}", "WatchWriteService")
                Return BuildWriteResult(False, tag.Name, oldValue, Nothing, validation.ErrorMessage)

            End If

            If Not tag.PLCId.HasValue Then

                Const message As String = "Tag is not assigned to a PLC."
                LoggingService.Instance.LogError($"Write failed: {tag.Name} - {message}", "WatchWriteService")
                Return BuildWriteResult(False, tag.Name, oldValue, Nothing, message)

            End If

            Dim connection As PLCConnection = _connectionManager.GetConnection(tag.PLCId.Value)

            If connection Is Nothing OrElse Not connection.IsConnected Then

                Const message As String = "PLC is disconnected."
                LoggingService.Instance.LogError($"Write failed: {tag.Name} - {message}", "WatchWriteService")
                Return BuildWriteResult(False, tag.Name, oldValue, Nothing, message)

            End If

            Dim session As PLCPollingSession = _pollingManager.GetPolling(tag.PLCId.Value)

            If session Is Nothing Then

                Const message As String = "PLC is not currently polling - write cannot be processed."
                LoggingService.Instance.LogError($"Write failed: {tag.Name} - {message}", "WatchWriteService")
                Return BuildWriteResult(False, tag.Name, oldValue, Nothing, message)

            End If

            Dim parsedValue As Object = Nothing
            ParseValue(tag, inputValue, parsedValue)

            Dim queue As Queue(Of PendingWatchWrite) = GetOrCreateQueue(tag.PLCId.Value)

            _lastKnownOldValues(tag.Name) = oldValue

            queue.Enqueue(New PendingWatchWrite With {.Tag = tag, .Value = parsedValue})

            LoggingService.Instance.LogInfo($"Write queued: {tag.Name} = {parsedValue}.", "WatchWriteService")

            EnsureSubscribed(tag.PLCId.Value)

            ' Nudges the same already-running PollingService a live tick
            ' already uses (Sprint 16.4's exact idiom) - never a second
            ' concurrent read/write request, since RequestImmediatePoll()
            ' already no-ops while that PLC's regular cycle is mid-flight.
            session.PollingService.RequestImmediatePoll()

            Return BuildWriteResult(True, tag.Name, oldValue, parsedValue, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Write failed: {ex.Message}", "WatchWriteService")
            Return BuildWriteResult(False, "", Nothing, Nothing, ex.Message)

        End Try

    End Function

    ' Parses and validates inputValue against tag.DataType without writing
    ' anything - WriteValue() reuses this exact same check rather than
    ' validating a second, different way.
    Public Function ValidateValue(tag As Tag, inputValue As String) As ValidationResult

        If tag Is Nothing Then
            Return ValidationResult.Failure("Tag no longer exists.")
        End If

        Dim parsedValue As Object = Nothing
        Return ParseValue(tag, inputValue, parsedValue)

    End Function

    Public Function BuildWriteResult(success As Boolean,
                                      tagName As String,
                                      oldValue As Object,
                                      newValue As Object,
                                      errorMessage As String) As WatchWriteResult

        Return New WatchWriteResult With {
            .Success = success,
            .TagName = tagName,
            .OldValue = oldValue,
            .NewValue = newValue,
            .Timestamp = DateTime.Now,
            .ErrorMessage = errorMessage
        }

    End Function

    ' Parses inputValue according to tag.DataType, writing the resulting
    ' .NET value out through parsedValue on success. Bool and Int are the
    ' only data types PLCService's existing public write surface can
    ' actually reach from a raw address string (WriteBoolean/WriteInteger,
    ' used inside WriteTag) - Byte/DInt/Real have no public write method at
    ' all, and String's WriteString needs a DB/StartByte/Length breakdown
    ' Tag Manager's single Address field never captures. Rather than
    ' modify PLCService's WriteTag Select Case or guess at a DB/length
    ' split with no established convention anywhere in this codebase,
    ' those four types are rejected here as "Unsupported type" - the exact
    ' rejection reason the sprint's own VALIDATION section names - the same
    ' honest gap Sprint 16.2 already documented for the read side.
    Private Function ParseValue(tag As Tag, inputValue As String, ByRef parsedValue As Object) As ValidationResult

        Select Case If(tag.DataType, "").Trim().ToUpperInvariant()

            Case "BOOL"

                Dim parsedBool As Boolean? = ParseBooleanValue(inputValue)

                If Not parsedBool.HasValue Then
                    Return ValidationResult.Failure("Invalid Boolean value. Enter ON/OFF, TRUE/FALSE, YES/NO, or 1/0.")
                End If

                parsedValue = parsedBool.Value
                Return ValidationResult.Success()

            Case "INT"

                Dim wideValue As Integer

                If Not Integer.TryParse(If(inputValue, "").Trim(), wideValue) Then
                    Return ValidationResult.Failure("Invalid Integer value.")
                End If

                If wideValue < Short.MinValue OrElse wideValue > Short.MaxValue Then
                    Return ValidationResult.Failure($"Value overflows the Int data type range ({Short.MinValue} to {Short.MaxValue}).")
                End If

                parsedValue = CShort(wideValue)
                Return ValidationResult.Success()

            Case "BYTE", "DINT", "REAL", "STRING"

                Return ValidationResult.Failure($"Data type '{tag.DataType}' is not yet supported for writing.")

            Case Else

                Return ValidationResult.Failure($"Unsupported data type '{tag.DataType}'.")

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

    Private Function GetLastKnownValue(tagId As Guid) As Object

        Dim value As WatchTagValue = Nothing

        If _watchMonitoringService.GetCurrentValues().TryGetValue(tagId, value) AndAlso value.Quality = "Good" Then
            Return value.CurrentValue
        End If

        Return Nothing

    End Function

    Private Function GetOrCreateQueue(plcId As Guid) As Queue(Of PendingWatchWrite)

        Dim queue As Queue(Of PendingWatchWrite) = Nothing

        If Not _writeQueues.TryGetValue(plcId, queue) Then

            queue = New Queue(Of PendingWatchWrite)()
            _writeQueues(plcId) = queue

        End If

        Return queue

    End Function

    ' Attaches this PLC's drain handler to its already-running
    ' PollingService.PollRequested - the same event WatchMonitoringService
    ' is already subscribed to for reads. Detects and re-attaches to a
    ' replaced PollingService instance exactly like WatchMonitoringService.
    ' SyncSubscriptions() already does for the same reason (the PLC was
    ' stopped/restarted since the last write).
    Private Sub EnsureSubscribed(plcId As Guid)

        Dim session As PLCPollingSession = _pollingManager.GetPolling(plcId)

        If session Is Nothing Then
            Return
        End If

        Dim attachedService As PollingService = Nothing

        If _subscribedSessions.TryGetValue(plcId, attachedService) AndAlso attachedService Is session.PollingService Then
            Return
        End If

        If attachedService IsNot Nothing AndAlso _pollHandlers.ContainsKey(plcId) Then
            RemoveHandler attachedService.PollRequested, _pollHandlers(plcId)
        End If

        Dim capturedPlcId As Guid = plcId
        Dim handler As PollingService.PollRequestedEventHandler = Sub() OnPlcPollTick(capturedPlcId)

        AddHandler session.PollingService.PollRequested, handler

        _pollHandlers(plcId) = handler
        _subscribedSessions(plcId) = session.PollingService

    End Sub

    ' Drains at most one pending write for this PLC per tick - matching
    ' the legacy single-PLC pipeline's own one-request-per-cycle behavior
    ' (PLCService.ProcessWriteQueue). Left queued (never dropped) if the
    ' PLC is disconnected at the moment of the tick; picked up again on a
    ' later tick once it reconnects.
    Private Async Sub OnPlcPollTick(plcId As Guid)

        Try

            Dim queue As Queue(Of PendingWatchWrite) = Nothing

            If Not _writeQueues.TryGetValue(plcId, queue) OrElse queue.Count = 0 Then
                Return
            End If

            Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

            If connection Is Nothing OrElse Not connection.IsConnected Then
                Return
            End If

            Dim pending As PendingWatchWrite = queue.Dequeue()

            If pending Is Nothing Then
                Return
            End If

            Dim oldValue As Object = Nothing
            _lastKnownOldValues.TryGetValue(pending.Tag.Name, oldValue)

            ' Sprint 3.3A: the actual write now goes through WriteEngine
            ' (same execution path/events/statistics every other writer
            ' uses) instead of calling connection.PLCService.WriteTag
            ' directly - WriteCompleted's own payload below is unchanged.
            Dim result As WriteResult = Await _writeEngine.WriteAsync(connection.PLCService, pending.Tag, pending.Value)

            If result.Success Then

                LoggingService.Instance.LogInfo($"Write succeeded: {pending.Tag.Name} = {pending.Value}.", "WatchWriteService")

                RaiseEvent WriteCompleted(BuildWriteResult(True, pending.Tag.Name, oldValue, pending.Value, Nothing))

            Else

                LoggingService.Instance.LogError($"Write failed: {pending.Tag.Name} - {result.ErrorMessage}", "WatchWriteService")

                RaiseEvent WriteCompleted(BuildWriteResult(False, pending.Tag.Name, oldValue, pending.Value, result.ErrorMessage))

            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Write failed: {ex.Message}", "WatchWriteService")

        End Try

    End Sub

End Class
