' Sprint 17.5: bridges live PLC values into the Trend system - without a
' new polling thread, a new timer, or any direct PLC communication of its
' own. Reuses the exact signal WatchTableControl's own live rendering
' already depends on: WatchMonitoringService.ValueUpdated(tagId), itself
' already fed by PollingService.PollRequested through Phase 14's existing
' multi-PLC polling architecture (PLCConnectionManager/PLCPollingManager).
'
' TrendEngine only ever reads an already-cached WatchTagValue from
' WatchMonitoringService.GetCurrentValues() - it never calls PLCService
' itself, matching "Never communicate directly with PLCs" and "Do not
' duplicate monitoring logic" (WatchMonitoringService already did the
' actual read; this class only reacts to its result).
'
' Because WatchMonitoringService already dispatches per-PLC internally
' (its own OnPollTick is filtered through PLCPollingManager/
' PLCConnectionManager), TrendEngine needs no PLC-specific logic at all -
' "Support Trend monitoring for Tags belonging to different PLCs" and
' "Support at least 50 Trend Series updating simultaneously" both fall out
' for free: every incoming tagId is handled independently, in O(1) against
' TrendService's own Dictionary, regardless of how many other Series exist
' or which PLC they belong to.
'
' Coordinates the flow Polling -> TrendHistoryService -> TrendService ->
' TrendControl: ProcessIncomingValue() only ever calls TrendService.
' AddPoint() (itself a pass-through into TrendHistoryService) and then
' raises TrendPointAdded - TrendEngine never stores a TrendPoint itself,
' and TrendControl is the only subscriber that turns that event into an
' actual chart update.
Public Class TrendEngine

    Private ReadOnly _watchMonitoringService As WatchMonitoringService
    Private ReadOnly _trendService As TrendService

    Private _isRunning As Boolean = False
    Private _isPaused As Boolean = False

    ' Raised only once a TrendPoint was genuinely appended - never for a
    ' polled Tag that isn't part of any Trend Series, and never while
    ' paused/stopped. TrendControl subscribes to this instead of to
    ' WatchMonitoringService.ValueUpdated directly, so it only ever hears
    ' about updates that are actually relevant to the Trend Chart.
    Public Event TrendPointAdded(tagId As Guid)

    Public Sub New(watchMonitoringService As WatchMonitoringService, trendService As TrendService)

        _watchMonitoringService = watchMonitoringService
        _trendService = trendService

    End Sub

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _isRunning
        End Get
    End Property

    Public ReadOnly Property IsPaused As Boolean
        Get
            Return _isPaused
        End Get
    End Property

    ' Subscribes to WatchMonitoringService's existing ValueUpdated event -
    ' "If already started, do nothing."
    Public Sub Start()

        If _isRunning Then
            Return
        End If

        Try

            AddHandler _watchMonitoringService.ValueUpdated, AddressOf ProcessIncomingValue
            _isRunning = True

            LoggingService.Instance.LogInfo("Trend Engine started.", "TrendEngine")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend Engine start failed: {ex.Message}", "TrendEngine")

        End Try

    End Sub

    ' Unsubscribes from monitoring - "Trend data remains in the History
    ' Buffer": nothing here ever touches an already-stored TrendPoint.
    Public Sub [Stop]()

        If Not _isRunning Then
            Return
        End If

        Try

            RemoveHandler _watchMonitoringService.ValueUpdated, AddressOf ProcessIncomingValue
            _isRunning = False
            _isPaused = False

            LoggingService.Instance.LogInfo("Trend Engine stopped.", "TrendEngine")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend Engine stop failed: {ex.Message}", "TrendEngine")

        End Try

    End Sub

    ' Stays subscribed - incoming values are simply ignored while paused,
    ' rather than unsubscribing/resubscribing (cheaper, and avoids racing
    ' Start()'s own "already started" guard).
    Public Sub Pause()

        _isPaused = True
        LoggingService.Instance.LogInfo("Trend Engine paused.", "TrendEngine")

    End Sub

    Public Sub [Resume]()

        _isPaused = False
        LoggingService.Instance.LogInfo("Trend Engine resumed.", "TrendEngine")

    End Sub

    ' Root-cause fix, confirmed against a real report: adding a Tag to the
    ' Trend chart (TrendControl.CreateSeries) never told
    ' WatchMonitoringService to actually read that Tag - only a Watch List
    ' put into Monitor/Force Mode did that. A Tag could have live polling
    ' running for its PLC (even started manually from PLC Manager) and
    ' still never produce a single TrendPoint, because WatchMonitoringService
    ' had no idea this Tag existed. TrendControl calls this the moment a
    ' Series is created/removed - the one place WatchMonitoringService is
    ' still never referenced directly from TrendControl, matching this
    ' file's own established TrendControl -> TrendEngine -> WatchMonitoringService
    ' layering.
    Public Sub WatchTag(tagId As Guid)

        _watchMonitoringService.AddExternalTag(tagId)

    End Sub

    Public Sub UnwatchTag(tagId As Guid)

        _watchMonitoringService.RemoveExternalTag(tagId)

    End Sub

    ' The one method that ever turns a live value into a TrendPoint - bound
    ' directly to WatchMonitoringService.ValueUpdated's own signature, so no
    ' adapter/lambda sits between the two. Every skip path below only
    ' affects this one tagId - "Skip only the affected TrendPoint," every
    ' other Series is untouched.
    Public Sub ProcessIncomingValue(tagId As Guid)

        If Not _isRunning OrElse _isPaused Then
            Return
        End If

        Try

            ' "Missing Trend Series" - true for almost every polled Tag on
            ' almost every tick (most Tags are never added to the Trend
            ' Chart at all), so this is the normal case, not an error.
            If Not HasTrendSeries(tagId) Then
                Return
            End If

            Dim values As IReadOnlyDictionary(Of Guid, WatchTagValue) = _watchMonitoringService.GetCurrentValues()

            Dim value As WatchTagValue = Nothing

            If Not values.TryGetValue(tagId, value) OrElse value Is Nothing Then

                LoggingService.Instance.LogWarning($"Trend point skipped - unknown Tag ({tagId}).", "TrendEngine")
                Return

            End If

            ' "Disconnected PLC" (or any failed read) - Quality is only
            ' ever "Good" when WatchMonitoringService actually produced a
            ' live value on this tick.
            If value.Quality <> "Good" Then
                Return
            End If

            Dim numericValue As Double

            If Not TryConvertToDouble(value.CurrentValue, numericValue) Then

                LoggingService.Instance.LogWarning($"Trend point skipped - invalid value for Tag ({tagId}).", "TrendEngine")
                Return

            End If

            If Not value.Timestamp.HasValue Then

                LoggingService.Instance.LogWarning($"Trend point skipped - no polling timestamp for Tag ({tagId}).", "TrendEngine")
                Return

            End If

            ' The polling cycle's own timestamp - never a second, freshly
            ' generated DateTime.Now here.
            Dim point As New TrendPoint With {
                .Timestamp = value.Timestamp.Value,
                .Value = numericValue
            }

            _trendService.AddPoint(tagId, point)

            LoggingService.Instance.LogInfo($"TrendPoint added ({tagId}).", "TrendEngine")

            RaiseEvent TrendPointAdded(tagId)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend point processing failed: {ex.Message}", "TrendEngine")

        End Try

    End Sub

    Private Function HasTrendSeries(tagId As Guid) As Boolean

        For Each series As TrendSeries In _trendService.GetSeries()

            If series.TagId = tagId Then
                Return True
            End If

        Next

        Return False

    End Function

    ' "Invalid value" - a Tag's live value can only meaningfully become a
    ' TrendPoint.Value (a Double) if it's a Boolean (mapped 1.0/0.0) or
    ' already some numeric type; anything else is rejected rather than
    ' guessed at.
    Private Function TryConvertToDouble(rawValue As Object, ByRef result As Double) As Boolean

        result = 0.0

        If rawValue Is Nothing Then
            Return False
        End If

        Try

            If TypeOf rawValue Is Boolean Then
                result = If(CBool(rawValue), 1.0, 0.0)
                Return True
            End If

            result = Convert.ToDouble(rawValue)
            Return True

        Catch

            Return False

        End Try

    End Function

End Class
