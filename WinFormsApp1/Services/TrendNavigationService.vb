' Sprint 17.3: manages chart navigation only - Zoom/Pan/Reset/Auto Scale
' all just compute a new TrendViewState from TrendService's existing data
' (read-only: GetSeries()/GetPoints() are only ever read here, never
' mutated). Never references a Chart, ChartArea, Series, or any type from
' System.Windows.Forms.DataVisualization.Charting - TrendControl is solely
' responsible for turning this state into actual AxisX/AxisY values,
' keeping this class reusable even if the chart control itself ever
' changed.
'
' Sprint 17.4: GetFullDataRange() reads points via TrendService.GetPoints()
' (a pass-through to TrendHistoryService's circular buffers) instead of a
' TrendSeries.Points list, which no longer exists on the model - this class
' still never references TrendHistoryService/TrendHistoryBuffer directly.
'
' Sprint 17.5: adds Auto Scroll (State.AutoScrollEnabled) - FollowNewest()
' is the only thing TrendEngine's live updates ever trigger here, and it
' only slides the existing window forward (same width, new end = the
' newest TrendPoint); it never touches ZoomLevel or re-derives the full
' data range. A manual Pan is treated as the user choosing a specific past
' window, so it disengages Auto Scroll until Reset View or the toolbar
' explicitly re-enables it - otherwise every new live point would instantly
' yank a manually-panned view back to "now."
Public Class TrendNavigationService

    Private ReadOnly _trendService As TrendService
    Private ReadOnly _state As New TrendViewState()

    ' Each Zoom In/Out multiplies or divides the visible window's width by
    ' this factor - a >1 ratio so it's clearly noticeable per click/wheel
    ' step without being jarring.
    Private Const ZoomFactor As Double = 1.5

    ' Each Pan Left/Right shifts the visible window by this fraction of its
    ' own current width.
    Private Const PanFraction As Double = 0.25

    ' The narrowest window Zoom In is allowed to reach - "Invalid Zoom
    ' Level" (zooming into a degenerate/zero-width window) is prevented by
    ' clamping here rather than ever producing one.
    Private Const MinVisibleSeconds As Double = 1.0

    Public Sub New(trendService As TrendService)

        _trendService = trendService

    End Sub

    Public ReadOnly Property State As TrendViewState
        Get
            Return _state
        End Get
    End Property

    Public Sub ZoomIn()

        Try

            ApplyZoom(1.0 / ZoomFactor)
            LoggingService.Instance.LogInfo("Zoom In.", "TrendNavigationService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Zoom In failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    Public Sub ZoomOut()

        Try

            ApplyZoom(ZoomFactor)
            LoggingService.Instance.LogInfo("Zoom Out.", "TrendNavigationService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Zoom Out failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    Public Sub PanLeft()

        Try

            ApplyPan(-1)
            LoggingService.Instance.LogInfo("Pan Left.", "TrendNavigationService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Pan Left failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    Public Sub PanRight()

        Try

            ApplyPan(1)
            LoggingService.Instance.LogInfo("Pan Right.", "TrendNavigationService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Pan Right failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    ' "Reset View restores Full Time Range, Auto Scale, Default Zoom." An
    ' Empty Trend (no Series, or Series with no Points) resolves to
    ' GetFullDataRange()'s own degenerate Min=Max fallback - VisibleStartTime/
    ' EndTime end up equal, which TrendControl already treats as "nothing
    ' to show yet" rather than a crash.
    Public Sub ResetView()

        Try

            Dim fullRange As (Min As DateTime, Max As DateTime) = GetFullDataRange()

            _state.VisibleStartTime = fullRange.Min
            _state.VisibleEndTime = fullRange.Max
            _state.ZoomLevel = 1.0
            _state.AutoScaleEnabled = True
            _state.AutoScrollEnabled = True

            LoggingService.Instance.LogInfo("View Reset.", "TrendNavigationService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"View Reset failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    Public Sub EnableAutoScale()

        _state.AutoScaleEnabled = True
        LoggingService.Instance.LogInfo("Auto Scale Enabled.", "TrendNavigationService")

    End Sub

    Public Sub DisableAutoScale()

        _state.AutoScaleEnabled = False
        LoggingService.Instance.LogInfo("Auto Scale Disabled.", "TrendNavigationService")

    End Sub

    Public Sub EnableAutoScroll()

        _state.AutoScrollEnabled = True
        LoggingService.Instance.LogInfo("Auto Scroll Enabled.", "TrendNavigationService")

    End Sub

    Public Sub DisableAutoScroll()

        _state.AutoScrollEnabled = False
        LoggingService.Instance.LogInfo("Auto Scroll Disabled.", "TrendNavigationService")

    End Sub

    ' Slides the visible window forward, keeping its current width, so
    ' newestTimestamp sits at the trailing edge - "the chart automatically
    ' follows the newest TrendPoint." A no-op when Auto Scroll is disabled
    ' - "the current view remains unchanged." Never re-derives the full
    ' data range and never touches ZoomLevel.
    Public Sub FollowNewest(newestTimestamp As DateTime)

        Try

            If Not _state.AutoScrollEnabled Then
                Return
            End If

            Dim widthSeconds As Double = 60.0

            If _state.VisibleStartTime.HasValue AndAlso _state.VisibleEndTime.HasValue Then
                widthSeconds = Math.Max(MinVisibleSeconds, (_state.VisibleEndTime.Value - _state.VisibleStartTime.Value).TotalSeconds)
            End If

            _state.VisibleEndTime = newestTimestamp
            _state.VisibleStartTime = newestTimestamp.AddSeconds(-widthSeconds)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Scroll failed: {ex.Message}", "TrendNavigationService")

        End Try

    End Sub

    ' Shrinks or grows the current visible window around its own center by
    ' widthMultiplier, clamped so it never goes narrower than
    ' MinVisibleSeconds or wider than the full data range itself -
    ' "Navigation beyond available data" and "Invalid Zoom Level" both
    ' resolve to clamping, never an exception.
    Private Sub ApplyZoom(widthMultiplier As Double)

        Dim fullRange As (Min As DateTime, Max As DateTime) = GetFullDataRange()

        If fullRange.Min >= fullRange.Max Then
            Return
        End If

        Dim currentStart As DateTime = If(_state.VisibleStartTime.HasValue, _state.VisibleStartTime.Value, fullRange.Min)
        Dim currentEnd As DateTime = If(_state.VisibleEndTime.HasValue, _state.VisibleEndTime.Value, fullRange.Max)

        Dim center As DateTime = currentStart.AddSeconds((currentEnd - currentStart).TotalSeconds / 2.0)

        Dim fullWidthSeconds As Double = (fullRange.Max - fullRange.Min).TotalSeconds
        Dim newWidthSeconds As Double = (currentEnd - currentStart).TotalSeconds * widthMultiplier

        newWidthSeconds = Math.Max(MinVisibleSeconds, Math.Min(newWidthSeconds, fullWidthSeconds))

        Dim newStart As DateTime = center.AddSeconds(-newWidthSeconds / 2.0)
        Dim newEnd As DateTime = center.AddSeconds(newWidthSeconds / 2.0)

        ClampToFullRange(newStart, newEnd, newWidthSeconds, fullRange)

        _state.ZoomLevel = fullWidthSeconds / newWidthSeconds

    End Sub

    ' Shifts the current visible window by direction (-1 = backward,
    ' +1 = forward) times PanFraction of its own width - never reloads any
    ' TrendPoint, only recomputes the window's own start/end. A manual pan
    ' disengages Auto Scroll - otherwise the very next live point would
    ' instantly yank the view the user just moved back to "now."
    Private Sub ApplyPan(direction As Integer)

        Dim fullRange As (Min As DateTime, Max As DateTime) = GetFullDataRange()

        If fullRange.Min >= fullRange.Max Then
            Return
        End If

        Dim currentStart As DateTime = If(_state.VisibleStartTime.HasValue, _state.VisibleStartTime.Value, fullRange.Min)
        Dim currentEnd As DateTime = If(_state.VisibleEndTime.HasValue, _state.VisibleEndTime.Value, fullRange.Max)

        Dim widthSeconds As Double = (currentEnd - currentStart).TotalSeconds
        Dim shiftSeconds As Double = widthSeconds * PanFraction * direction

        Dim newStart As DateTime = currentStart.AddSeconds(shiftSeconds)
        Dim newEnd As DateTime = currentEnd.AddSeconds(shiftSeconds)

        ClampToFullRange(newStart, newEnd, widthSeconds, fullRange)

        _state.AutoScrollEnabled = False

    End Sub

    ' Slides [newStart, newEnd] back inside [fullRange.Min, fullRange.Max]
    ' if either edge overshoots, keeping the window's width unchanged -
    ' "Clamp navigation limits" rather than ever showing a window that
    ' extends past the Trend's actual data.
    Private Sub ClampToFullRange(newStart As DateTime, newEnd As DateTime, widthSeconds As Double,
                                  fullRange As (Min As DateTime, Max As DateTime))

        If newStart < fullRange.Min Then
            newStart = fullRange.Min
            newEnd = newStart.AddSeconds(widthSeconds)
        End If

        If newEnd > fullRange.Max Then
            newEnd = fullRange.Max
            newStart = newEnd.AddSeconds(-widthSeconds)
        End If

        _state.VisibleStartTime = newStart
        _state.VisibleEndTime = newEnd

    End Sub

    ' The full Timestamp range across every currently loaded Series/Point -
    ' visible or hidden, since hidden Series "remain loaded" and Reset View
    ' should still account for them. An Empty Trend (no Series, or Series
    ' with no Points) returns a degenerate Min=Max "now" range rather than
    ' throwing - callers detect that with Min >= Max and skip navigating.
    Private Function GetFullDataRange() As (Min As DateTime, Max As DateTime)

        Dim minTime As DateTime? = Nothing
        Dim maxTime As DateTime? = Nothing

        For Each series As TrendSeries In _trendService.GetSeries()

            For Each point As TrendPoint In _trendService.GetPoints(series.TagId)

                If Not minTime.HasValue OrElse point.Timestamp < minTime.Value Then
                    minTime = point.Timestamp
                End If

                If Not maxTime.HasValue OrElse point.Timestamp > maxTime.Value Then
                    maxTime = point.Timestamp
                End If

            Next

        Next

        If Not minTime.HasValue Then
            Dim now As DateTime = DateTime.Now
            Return (now, now)
        End If

        Return (minTime.Value, maxTime.Value)

    End Function

End Class
