' Sprint 20.2: describes one set of Log Viewer filter criteria. Purely a
' data holder - LogFilterService is the only thing that ever interprets
' these properties against a LogEntry. Nothing/Null on any property means
' "no constraint from this property."
Public Class LogFilter

    ' An optional threshold (e.g. Warning = "Warning and above only"),
    ' independent of the five Show* flags below. Nothing = no threshold.
    ' Not driven by a dedicated toolbar control this sprint (the toolbar's
    ' own "Level Filter" is the five Show* checkboxes - "Allow selecting
    ' multiple levels simultaneously" describes a multi-select, not a
    ' single cutoff) - kept on the model for Sprint 20.3 (Log Search) or
    ' any future caller that wants a simple threshold instead.
    Public Property MinimumLevel As LogLevel?

    ' Nothing/empty = "All Sources." Matched against LogEntry.Source by
    ' plain string equality.
    Public Property Source As String

    ' Inclusive lower bound. Nothing = no lower bound.
    Public Property StartTime As DateTime?

    ' Inclusive upper bound. Nothing = no upper bound.
    Public Property EndTime As DateTime?

    ' Independently toggleable per level - "Allow selecting multiple
    ' levels simultaneously." All default True, so a freshly-constructed
    ' LogFilter (before the operator unchecks anything) matches every
    ' level.
    Public Property ShowInformation As Boolean = True

    Public Property ShowWarning As Boolean = True

    Public Property ShowError As Boolean = True

    Public Property ShowCritical As Boolean = True

    Public Property ShowDebug As Boolean = True

End Class
