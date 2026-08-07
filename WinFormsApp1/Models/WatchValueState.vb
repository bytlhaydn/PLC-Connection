' Sprint 16.3: per-Tag change-tracking state owned by WatchHighlightService.
' Distinct from WatchTagValue (WatchMonitoringService's own live-value
' cache) - this only remembers enough to answer "did the value just
' change, and when" for highlighting. Not history: exactly one previous
' value and one "last changed" timestamp are kept, never a log of values.
Public Class WatchValueState

    Public Property TagId As Guid

    Public Property PreviousValue As Object

    Public Property CurrentValue As Object

    Public Property HasChanged As Boolean

    Public Property LastChangedTime As DateTime?

End Class
