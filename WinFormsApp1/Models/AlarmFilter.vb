' Sprint 18.2: describes one set of Alarm History filter criteria. Purely a
' data holder - AlarmFilterService is the only thing that ever interprets
' these properties against an AlarmHistoryEntry. Nothing/Null on any
' property means "no constraint from this property" (matches everything),
' so an all-Nothing AlarmFilter is equivalent to no filtering at all.
Public Class AlarmFilter

    ' Nothing = "All Severities". The UI offers four labels (Information/
    ' Warning/Alarm/Critical) mapped onto AlarmSeverity's three real values
    ' (Info/Warning/Error) - Alarm and Critical both map to Error, the only
    ' elevated severity AlarmService's detection rules currently ever
    ' assign. AlarmSeverity itself is never modified for this.
    Public Property Severity As AlarmSeverity?

    ' Nothing = "All" (both Active and Cleared).
    Public Property State As AlarmHistoryState?

    ' Nothing/empty = "All Tags". Matched against AlarmHistoryEntry.TagName
    ' by plain string equality - never a live TagRepository lookup, so a Tag
    ' later removed from Tag Manager never breaks filtering against alarms
    ' it already raised.
    Public Property TagName As String

    ' Inclusive lower bound. Nothing = no lower bound.
    Public Property StartDate As DateTime?

    ' Inclusive upper bound. Nothing = no upper bound.
    Public Property EndDate As DateTime?

    ' A convenience shortcut, independent of State: when True, only Active
    ' entries match regardless of what State itself says - kept driven by
    ' the same State ComboBox selection in the UI (selecting "Active" sets
    ' both), never a separate control of its own.
    Public Property ShowActiveOnly As Boolean = False

End Class
