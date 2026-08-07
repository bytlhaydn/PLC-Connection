' Sprint 17.3: the Trend Chart's current navigation window - entirely
' separate from the data it's viewing (TrendSeries/TrendPoint are never
' touched by anything that changes this). One shared instance covers the
' whole chart, not one per Series, since "All Trend Series remain
' synchronized during Zoom/Pan/Reset/Auto Scale."
Public Class TrendViewState

    ' How many times narrower the current visible window is than the full
    ' Trend data range - 1.0 means the full range is visible (the Reset
    ' View / initial state), greater than 1.0 means zoomed in.
    Public Property ZoomLevel As Double = 1.0

    ' Nothing until the first ResetView()/Zoom/Pan establishes a window -
    ' TrendControl treats that as "no view established yet" rather than a
    ' real (invalid) time range.
    Public Property VisibleStartTime As DateTime?

    Public Property VisibleEndTime As DateTime?

    Public Property AutoScaleEnabled As Boolean = True

    ' Sprint 17.5: when True, the visible window automatically slides
    ' forward to keep following the newest TrendPoint as live values
    ' arrive; when False, "the current view remains unchanged" - a live
    ' update still lands in the History Buffer either way, only the
    ' chart's own visible window does or doesn't chase it.
    Public Property AutoScrollEnabled As Boolean = True

End Class
