' Sprint 17.2: chart-wide rendering preferences, owned and applied entirely
' by TrendControl (TrendService/TrendColorManager never read this - it is
' purely a visualization concern). No UI exists yet to change these away
' from their defaults; the properties are wired into real rendering
' behavior (see TrendControl) so Sprint 17.3 only has to add controls that
' set them, not invent what they do.
Public Class TrendDisplaySettings

    Public Property ShowLegend As Boolean = True

    ' When False, a newly added Series is drawn in a flat neutral color
    ' instead of whatever TrendColorManager assigned it - the assignment
    ' itself still happens (TrendColorManager's bookkeeping never changes
    ' based on this flag), only the chart's rendering of it does. Prepares
    ' for a future manual color picker without one existing yet.
    Public Property AutoAssignColors As Boolean = True

    Public Property ShowPoints As Boolean = False

    Public Property LineThickness As Integer = 2

End Class
