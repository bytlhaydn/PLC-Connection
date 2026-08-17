' Sprint 16.2: bridges Watch Table to the multi-PLC polling infrastructure
' built in Phase 14 (PLCConnectionManager/PLCPollingManager) - without
' creating any new timer, thread, or polling engine. Each PLCPollingSession
' already ticks its own PollingService.PollRequested event once per
' interval; before this sprint, nothing in the app subscribed to those
' per-PLC ticks at all (PLCPollingManager's own comments call this out
' explicitly - it was left for whichever sprint first needed per-PLC live
' reads). WatchMonitoringService is that first subscriber. It never starts,
' stops, or replaces a PollingService/Timer itself - only StartPolling/
' StopPolling (called elsewhere, from PLCManagerControl) do that; this
' class only listens.
'
' Data type coverage: PLCService's public surface only exposes address-
' string reads for Bool (ReadBoolean) and Int (ReadInteger) - ReadString
' needs a DB/StartByte/Length breakdown that Tag Manager's single Address
' string never captures, and Byte/DInt/Real have no public read method at
' all. Modifying PLCService to add them is explicitly out of scope ("DO
' NOT MODIFY PLCService"), so those data types are read-attempted, fail
' with NotSupportedException, and surface as Quality "Bad" - the same
' architectural-honesty gap already documented for PLCStatusInfo's
' LastReadTime (Sprint 14.8) and AlarmStatistics.AcknowledgedAlarms
' (Sprint 15.4): implemented faithfully, never fabricated, never crashes.
Public Class WatchMonitoringService

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _watchListRepository As WatchListRepository

    ' TagId -> last known read result. Never cleared on StopMonitoring, so
    ' switching back to a previously-monitored Watch List still shows its
    ' last known values instead of blanking to Unknown.
    Private ReadOnly _values As New Dictionary(Of Guid, WatchTagValue)

    ' Which Tags belong to the currently active Watch List - this is what
    ' OnPollTick filters against, and what RefreshWatchList()/
    ' StartMonitoring() rebuild.
    Private ReadOnly _monitoredTagIds As New HashSet(Of Guid)

    ' Tags requested by a consumer that has no Watch List of its own -
    ' currently only TrendEngine (via AddExternalTag/RemoveExternalTag),
    ' added so a Tag can appear on the Trend chart without also needing to
    ' exist in some Watch List that's been put into Monitor/Force Mode.
    ' Root-cause fix, confirmed against a real report: a Tag added to
    ' Trend, with polling already started from PLC Manager, still never
    ' produced a single point - PLCPollingManager.StartPolling() only
    ' starts the per-PLC Timer/PollingService; it has no idea
    ' WatchMonitoringService exists. WatchMonitoringService itself only
    ' ever subscribes to a PollingService's PollRequested event, and only
    ' ever reads a Tag's value on that tick, for whatever is in
    ' _monitoredTagIds - which before this fix was populated exclusively
    ' from a Watch List (LoadMonitoredTags, called only from
    ' StartMonitoring/RefreshWatchList). Trend never touched any of that,
    ' so a Trend-only Tag was structurally invisible to this whole
    ' pipeline no matter how many other things were "on."
    Private ReadOnly _externalTagIds As New HashSet(Of Guid)

    ' Which PLC's PollingService instance we're currently attached to, and
    ' the exact delegate instance used to attach it (needed to detach the
    ' right one later, since two separately-created lambdas are never
    ' equal to RemoveHandler even if they close over the same value).
    Private ReadOnly _subscribedSessions As New Dictionary(Of Guid, PollingService)
    Private ReadOnly _pollHandlers As New Dictionary(Of Guid, PollingService.PollRequestedEventHandler)

    Private _activeWatchListId As Guid?

    ' Raised after a single Tag's cached value is updated - carries only the
    ' TagId so WatchTableControl can update the one matching grid row in
    ' place instead of rebuilding the whole table.
    Public Event ValueUpdated(tagId As Guid)

    Public Sub New(connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   tagRepository As TagRepository,
                   watchListRepository As WatchListRepository)

        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _tagRepository = tagRepository
        _watchListRepository = watchListRepository

    End Sub

    ' Loads every Tag referenced by the given Watch List and attaches to
    ' whichever already-running per-PLC polling sessions those Tags belong
    ' to. Safe to call again for a different Watch List - it re-syncs
    ' monitored Tags and subscriptions from scratch each time rather than
    ' layering on top of a previous call.
    Public Sub StartMonitoring(watchListId As Guid)

        Try

            _activeWatchListId = watchListId

            LoadMonitoredTags(watchListId)
            SyncSubscriptions()

            LoggingService.Instance.LogInfo(
                $"Watch monitoring started ({_monitoredTagIds.Count} Tag(s)).", "WatchMonitoringService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Monitoring failed: {ex.Message}", "WatchMonitoringService")

        End Try

    End Sub

    ' Detaches from every PollingService we're currently subscribed to.
    ' Cached values are left in place - only the live subscriptions stop.
    Public Sub StopMonitoring()

        Try

            For Each plcId As Guid In New List(Of Guid)(_subscribedSessions.Keys)
                Unsubscribe(plcId)
            Next

            _monitoredTagIds.Clear()
            _activeWatchListId = Nothing

            LoggingService.Instance.LogInfo("Watch monitoring stopped.", "WatchMonitoringService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Monitoring failed: {ex.Message}", "WatchMonitoringService")

        End Try

    End Sub

    ' Re-reads the currently active Watch List's Tag references from
    ' WatchListRepository/TagRepository and re-syncs subscriptions - never
    ' triggers a PLC read itself. Used after a Tag is added to or removed
    ' from the active Watch List, so monitoring picks up the membership
    ' change without waiting for the user to reselect the Watch List.
    Public Sub RefreshWatchList()

        Try

            If Not _activeWatchListId.HasValue Then
                Return
            End If

            LoadMonitoredTags(_activeWatchListId.Value)
            SyncSubscriptions()

            LoggingService.Instance.LogInfo("Watch List refreshed.", "WatchMonitoringService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Monitoring failed: {ex.Message}", "WatchMonitoringService")

        End Try

    End Sub

    ' Registers one Tag for monitoring independent of any Watch List - see
    ' _externalTagIds' own remarks. Idempotent (a HashSet.Add on an
    ' already-present Id is a harmless no-op); safe to call every time a Tag
    ' is added to the Trend chart regardless of whether it's already being
    ' watched some other way.
    Public Sub AddExternalTag(tagId As Guid)

        _externalTagIds.Add(tagId)

        If Not _values.ContainsKey(tagId) Then

            _values(tagId) = New WatchTagValue With {
                .TagId = tagId,
                .CurrentValue = "---",
                .Quality = "Unknown",
                .Timestamp = Nothing
            }

        End If

        SyncSubscriptions()

    End Sub

    ' Unregisters one Tag - e.g. removed from the Trend chart. Cached value
    ' is left in _values (same "never blank an already-seen value" rule
    ' StopMonitoring already follows) in case something else still
    ' references it; only the live subscription bookkeeping is affected.
    Public Sub RemoveExternalTag(tagId As Guid)

        _externalTagIds.Remove(tagId)

        SyncSubscriptions()

    End Sub

    ' A snapshot of every cached value known so far - never performs a PLC
    ' read itself, only returns whatever the last polling tick(s) produced.
    Public Function GetCurrentValues() As IReadOnlyDictionary(Of Guid, WatchTagValue)

        Return New Dictionary(Of Guid, WatchTagValue)(_values)

    End Function

    Private Sub LoadMonitoredTags(watchListId As Guid)

        _monitoredTagIds.Clear()

        For Each watchTag As WatchTag In _watchListRepository.GetTags(watchListId)
            _monitoredTagIds.Add(watchTag.TagId)
        Next

        ' Seed an Unknown entry for any Tag that has never produced a
        ' cached value yet, so GetCurrentValues() never has a hole for a
        ' Tag the UI is showing a row for.
        For Each tagId As Guid In _monitoredTagIds

            If Not _values.ContainsKey(tagId) Then

                _values(tagId) = New WatchTagValue With {
                    .TagId = tagId,
                    .CurrentValue = "---",
                    .Quality = "Unknown",
                    .Timestamp = Nothing
                }

            End If

        Next

    End Sub

    ' Attaches to every PLC's polling session that a currently-monitored or
    ' externally-registered (see _externalTagIds) Tag belongs to, and
    ' detaches from any PLC no longer relevant to either. Also ensures
    ' polling is actually running for each of those PLCs first
    ' (StartPolling is idempotent - a no-op, not an error, if that PLC is
    ' already being polled by anything, PLC Manager included; see its own
    ' remarks) - root-cause fix for the exact same "Start Polling was
    ' already clicked, and it's still not enough" gap this method's own
    ' pre-fix version had for both consumers.
    Private Sub SyncSubscriptions()

        Dim neededPlcIds As New HashSet(Of Guid)

        For Each tagId As Guid In _monitoredTagIds

            Dim tag As Tag = _tagRepository.GetById(tagId)

            If tag IsNot Nothing AndAlso tag.PLCId.HasValue Then
                neededPlcIds.Add(tag.PLCId.Value)
            End If

        Next

        For Each tagId As Guid In _externalTagIds

            Dim tag As Tag = _tagRepository.GetById(tagId)

            If tag IsNot Nothing AndAlso tag.PLCId.HasValue Then
                neededPlcIds.Add(tag.PLCId.Value)
            End If

        Next

        For Each plcId As Guid In neededPlcIds

            _pollingManager.StartPolling(plcId)

            Dim session As PLCPollingSession = _pollingManager.GetPolling(plcId)

            If session Is Nothing Then
                Continue For
            End If

            Dim attachedService As PollingService = Nothing

            If _subscribedSessions.TryGetValue(plcId, attachedService) AndAlso attachedService Is session.PollingService Then
                Continue For
            End If

            ' Either not subscribed yet, or subscribed to a PollingService
            ' instance that's since been replaced (e.g. the PLC was
            ' stopped/restarted) - detach the stale one first.
            If attachedService IsNot Nothing Then
                Unsubscribe(plcId)
            End If

            Dim capturedPlcId As Guid = plcId
            Dim handler As PollingService.PollRequestedEventHandler = Sub() OnPollTick(capturedPlcId)

            AddHandler session.PollingService.PollRequested, handler

            _pollHandlers(plcId) = handler
            _subscribedSessions(plcId) = session.PollingService

        Next

        For Each plcId As Guid In New List(Of Guid)(_subscribedSessions.Keys)

            If Not neededPlcIds.Contains(plcId) Then
                Unsubscribe(plcId)
            End If

        Next

    End Sub

    Private Sub Unsubscribe(plcId As Guid)

        Dim pollingService As PollingService = Nothing
        Dim handler As PollingService.PollRequestedEventHandler = Nothing

        If _subscribedSessions.TryGetValue(plcId, pollingService) AndAlso
           _pollHandlers.TryGetValue(plcId, handler) Then

            RemoveHandler pollingService.PollRequested, handler

        End If

        _subscribedSessions.Remove(plcId)
        _pollHandlers.Remove(plcId)

    End Sub

    ' A fresh snapshot list (never a live reference either HashSet could
    ' mutate mid-iteration) of every Tag this service currently has a
    ' reason to read - the Watch List's own membership plus any
    ' externally-registered Tag (Trend).
    Private Function CombinedTagIds() As List(Of Guid)

        Dim combined As New List(Of Guid)(_monitoredTagIds)

        For Each tagId As Guid In _externalTagIds

            If Not _monitoredTagIds.Contains(tagId) Then
                combined.Add(tagId)
            End If

        Next

        Return combined

    End Function

    ' Fires once per PLC per already-running poll cycle - never a new
    ' timer, never a new thread (PollingService's own Timer.Tick already
    ' runs this on the UI thread, so no Invoke is needed to touch the grid
    ' from ValueUpdated's subscribers).
    Private Sub OnPollTick(plcId As Guid)

        Try

            Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)
            Dim connected As Boolean = connection IsNot Nothing AndAlso connection.IsConnected

            For Each tagId As Guid In CombinedTagIds()

                Dim tag As Tag = _tagRepository.GetById(tagId)

                If tag Is Nothing OrElse Not tag.PLCId.HasValue OrElse tag.PLCId.Value <> plcId Then
                    Continue For
                End If

                UpdateTagValue(tag, connection, connected)

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Monitoring failed: {ex.Message}", "WatchMonitoringService")

        End Try

    End Sub

    Private Sub UpdateTagValue(tag As Tag, connection As PLCConnection, connected As Boolean)

        Dim previous As WatchTagValue = Nothing
        _values.TryGetValue(tag.Id, previous)

        Dim result As New WatchTagValue With {.TagId = tag.Id}

        If Not connected Then

            result.CurrentValue = "---"
            result.Quality = "Disconnected"
            result.Timestamp = If(previous IsNot Nothing, previous.Timestamp, Nothing)

        Else

            Try

                result.CurrentValue = ReadTagValue(connection.PLCService, tag)
                result.Quality = "Good"
                result.Timestamp = DateTime.Now

            Catch ex As Exception

                result.CurrentValue = "---"
                result.Quality = "Bad"
                result.Timestamp = If(previous IsNot Nothing, previous.Timestamp, Nothing)

            End Try

        End If

        _values(tag.Id) = result

        ' Logged only when the value or quality actually changed - mirrors
        ' PLCService.TagChanged only firing on an actual change, so
        ' monitoring several Tags every poll interval never floods
        ' LoggingService with an identical line every tick.
        If previous Is Nothing OrElse
           Not Equals(previous.CurrentValue, result.CurrentValue) OrElse
           previous.Quality <> result.Quality Then

            LoggingService.Instance.LogInfo(
                $"Value updated: {tag.Name} = {result.CurrentValue} ({result.Quality}).", "WatchMonitoringService")

        End If

        RaiseEvent ValueUpdated(tag.Id)

    End Sub

    Private Function ReadTagValue(plcService As PLCService, tag As Tag) As Object

        Select Case If(tag.DataType, "").Trim().ToUpperInvariant()

            Case "BOOL"
                Return plcService.ReadBoolean(tag.Address)

            Case "INT"
                Return plcService.ReadInteger(tag.Address)

            Case Else

                Throw New NotSupportedException(
                    $"Data type '{tag.DataType}' has no live-read path through PLCService's existing public methods.")

        End Select

    End Function

End Class
