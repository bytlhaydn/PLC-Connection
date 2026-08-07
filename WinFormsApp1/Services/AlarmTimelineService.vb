' Sprint 18.5: builds a chronological (Timestamp ascending) sequence of
' Raised/Cleared events from Alarm History - never a second alarm engine,
' never a second copy of Alarm History itself (every event only ever
' carries a reference-free snapshot of a few fields, not the
' AlarmHistoryEntry object).
'
' "Generate the timeline only once": BuildTimeline() does the one full
' O(n) pass over AlarmHistoryService.GetHistory() and is guarded so a
' second call is a harmless no-op. After that, this class subscribes to
' AlarmHistoryService.EntryAdded/EntryUpdated - the exact same events
' AlarmHistoryControl itself already reacts to - so every new alarm
' occurrence appends exactly one or two new AlarmTimelineEntry objects to
' the already-built list rather than ever rescanning the whole history
' again ("Do not regenerate the timeline unnecessarily").
Public Class AlarmTimelineService

    Private ReadOnly _historyService As AlarmHistoryService

    Private ReadOnly _timeline As New List(Of AlarmTimelineEntry)

    ' O(1) lookup for GetTimelineForAlarm() - "Support 100,000+ timeline
    ' events" without ever scanning the full list per request.
    Private ReadOnly _byAlarmId As New Dictionary(Of Guid, List(Of AlarmTimelineEntry))

    Private _isBuilt As Boolean = False

    ' Raised once per new event appended after the initial build - lets
    ' AlarmTimelineControl append exactly one new grid row instead of
    ' re-rendering the whole grid on every alarm occurrence.
    Public Event TimelineEventAdded(timelineEntry As AlarmTimelineEntry)

    Public Sub New(historyService As AlarmHistoryService)

        _historyService = historyService

        AddHandler _historyService.EntryAdded, AddressOf HistoryService_EntryAdded
        AddHandler _historyService.EntryUpdated, AddressOf HistoryService_EntryUpdated

    End Sub

    Public ReadOnly Property IsBuilt As Boolean
        Get
            Return _isBuilt
        End Get
    End Property

    ' The one full generation pass - iterates AlarmHistoryService.
    ' GetHistory() exactly once, turns every AlarmHistoryEntry into its
    ' Raised event (and Cleared event, if ClearedTime exists), sorts the
    ' combined result by Timestamp ascending, and stores it. A second call
    ' is a safe no-op - "Generate the timeline only once."
    Public Sub BuildTimeline()

        Try

            If _isBuilt Then

                LoggingService.Instance.LogInfo("Timeline already generated - build skipped.", "AlarmTimelineService")
                Return

            End If

            Dim allEntries As IReadOnlyList(Of AlarmHistoryEntry) = _historyService.GetHistory()

            Dim events As New List(Of AlarmTimelineEntry)

            For Each entry As AlarmHistoryEntry In allEntries

                If entry Is Nothing Then
                    Continue For
                End If

                events.Add(CreateEvent(entry, AlarmEventType.Raised, entry.RaisedTime))

                If entry.ClearedTime.HasValue Then
                    events.Add(CreateEvent(entry, AlarmEventType.Cleared, entry.ClearedTime.Value))
                End If

            Next

            ' AlarmHistoryService.GetHistory() is ordered by when each
            ' occurrence was Raised, not a flat event log - a Cleared event
            ' from an older occurrence can fall after a Raised event from a
            ' newer one. One explicit sort here is what actually guarantees
            ' "Timeline is always sorted by Timestamp ascending."
            events.Sort(Function(a, b) a.Timestamp.CompareTo(b.Timestamp))

            _timeline.Clear()
            _timeline.AddRange(events)

            RebuildIndex()

            _isBuilt = True

            LoggingService.Instance.LogInfo($"Timeline generated ({_timeline.Count} events).", "AlarmTimelineService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Timeline generation failed: {ex.Message}", "AlarmTimelineService")

        End Try

    End Sub

    ' Every event, Timestamp ascending (Oldest First) - AlarmTimelineControl
    ' reverses its own displayed copy for "Newest First" rather than this
    ' service maintaining two orderings. Auto-builds on first call so a
    ' caller can never see an empty timeline just because BuildTimeline()
    ' wasn't called first.
    Public Function GetTimeline() As IReadOnlyList(Of AlarmTimelineEntry)

        If Not _isBuilt Then
            BuildTimeline()
        End If

        Return _timeline.AsReadOnly()

    End Function

    ' Only the (at most two) events belonging to one specific alarm
    ' occurrence - "Show Timeline For Selected Alarm."
    Public Function GetTimelineForAlarm(alarmId As Guid) As IReadOnlyList(Of AlarmTimelineEntry)

        If Not _isBuilt Then
            BuildTimeline()
        End If

        Dim events As List(Of AlarmTimelineEntry) = Nothing

        If _byAlarmId.TryGetValue(alarmId, events) Then
            Return events.AsReadOnly()
        End If

        Return New List(Of AlarmTimelineEntry)().AsReadOnly()

    End Function

    Private Sub HistoryService_EntryAdded(entry As AlarmHistoryEntry)

        Try

            ' Live updates only matter once the initial timeline actually
            ' exists - before that, this occurrence will already be picked
            ' up by BuildTimeline()'s own first full pass.
            If Not _isBuilt OrElse entry Is Nothing Then
                Return
            End If

            AppendEvent(CreateEvent(entry, AlarmEventType.Raised, entry.RaisedTime))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Timeline refresh failed: {ex.Message}", "AlarmTimelineService")

        End Try

    End Sub

    Private Sub HistoryService_EntryUpdated(entry As AlarmHistoryEntry)

        Try

            If Not _isBuilt OrElse entry Is Nothing Then
                Return
            End If

            ' "If ClearedTime exists also create Cleared event" - defensive
            ' here too, even though AlarmHistoryService only ever raises
            ' EntryUpdated once ClearedTime has already been set.
            If Not entry.ClearedTime.HasValue Then
                Return
            End If

            AppendEvent(CreateEvent(entry, AlarmEventType.Cleared, entry.ClearedTime.Value))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Timeline refresh failed: {ex.Message}", "AlarmTimelineService")

        End Try

    End Sub

    ' Appends exactly one new event to both the flat timeline and the
    ' per-alarm index, then raises TimelineEventAdded - never touches any
    ' event already stored.
    Private Sub AppendEvent(timelineEntry As AlarmTimelineEntry)

        _timeline.Add(timelineEntry)

        If Not _byAlarmId.ContainsKey(timelineEntry.AlarmId) Then
            _byAlarmId(timelineEntry.AlarmId) = New List(Of AlarmTimelineEntry)
        End If

        _byAlarmId(timelineEntry.AlarmId).Add(timelineEntry)

        LoggingService.Instance.LogInfo($"Timeline refreshed ({timelineEntry.TagName} {timelineEntry.EventType}).", "AlarmTimelineService")

        RaiseEvent TimelineEventAdded(timelineEntry)

    End Sub

    Private Sub RebuildIndex()

        _byAlarmId.Clear()

        For Each timelineEntry As AlarmTimelineEntry In _timeline

            If Not _byAlarmId.ContainsKey(timelineEntry.AlarmId) Then
                _byAlarmId(timelineEntry.AlarmId) = New List(Of AlarmTimelineEntry)
            End If

            _byAlarmId(timelineEntry.AlarmId).Add(timelineEntry)

        Next

    End Sub

    ' "For every AlarmHistoryEntry create Raised event. If ClearedTime
    ' exists also create Cleared event." - the one place that ever turns an
    ' AlarmHistoryEntry into an AlarmTimelineEntry, used by both the initial
    ' bulk build and every live incremental append, so the two can never
    ' disagree on shape.
    Private Function CreateEvent(entry As AlarmHistoryEntry, eventType As AlarmEventType, timestamp As DateTime) As AlarmTimelineEntry

        Dim description As String

        If eventType = AlarmEventType.Raised Then
            description = If(String.IsNullOrWhiteSpace(entry.Message), "Alarm raised.", entry.Message)
        Else
            description = If(entry.Duration.HasValue, $"Cleared after {entry.Duration.Value:hh\:mm\:ss}.", "Alarm cleared.")
        End If

        Return New AlarmTimelineEntry With {
            .Timestamp = timestamp,
            .AlarmId = entry.AlarmId,
            .TagName = entry.TagName,
            .AlarmName = entry.AlarmName,
            .Severity = entry.Severity,
            .EventType = eventType,
            .Description = description
        }

    End Function

End Class
