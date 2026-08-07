' Sprint 17.1: one plotted sample belonging to a TrendSeries. Deliberately
' just two fields - no Quality, no TagId (a TrendPoint only ever lives
' inside the one TrendSeries.Points list it was added to, so it never needs
' to identify which Tag it belongs to itself).
Public Class TrendPoint

    Public Property Timestamp As DateTime

    Public Property Value As Double

End Class
