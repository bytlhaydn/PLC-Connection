' Sprint 17.4: read-only metadata describing one Trend Series' History
' Buffer - never holds the TrendPoints themselves (that's the circular
' array TrendHistoryService owns privately); this is purely the reporting/
' descriptor object TrendHistoryService keeps in sync as points are
' added/cleared or the buffer is resized.
Public Class TrendHistoryBuffer

    Public Property SeriesId As Guid

    Public Property MaximumPoints As Integer

    Public Property CurrentPointCount As Integer

    Public Property OldestTimestamp As DateTime?

    Public Property NewestTimestamp As DateTime?

End Class
