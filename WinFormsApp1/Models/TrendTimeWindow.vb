' Sprint 17.6: describes the currently active visible time window on the
' Trend Chart. TrendTimeRangeService owns a single shared instance; every
' Trend Series uses the same window, matching "Every Trend Series must use
' the same visible time window."
Public Class TrendTimeWindow

    ' The currently selected preset (or Custom).
    Public Property Range As TrendTimeRange = TrendTimeRange.Last1Minute

    ' Computed start of the visible window.
    Public Property StartTime As DateTime

    ' Computed end of the visible window.
    Public Property EndTime As DateTime

    ' True when the user picked an explicit Start/End pair rather than one
    ' of the six fixed-duration presets.
    Public ReadOnly Property IsCustom As Boolean
        Get
            Return Range = TrendTimeRange.Custom
        End Get
    End Property

End Class
