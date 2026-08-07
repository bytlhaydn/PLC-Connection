' Sprint 17.1: one Tag's trend line - TagId/TagName/Color/Visible, exactly
' the four properties the spec names explicitly.
'
' Sprint 17.1-17.3 temporarily added a Points list here, since a Series had
' to hold its TrendPoints somewhere before a real storage mechanism
' existed. Sprint 17.4's TrendHistoryService/TrendHistoryBuffer (a proper
' fixed-size circular buffer) is that mechanism now - TrendSeries goes back
' to being a lightweight, data-only record; its actual points are fetched
' through TrendService.GetPoints(series.TagId) instead.
Public Class TrendSeries

    Public Property TagId As Guid

    Public Property TagName As String

    Public Property Color As Color

    Public Property Visible As Boolean = True

End Class
