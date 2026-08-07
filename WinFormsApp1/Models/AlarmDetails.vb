' Sprint 18.4: the complete, enriched view of a single alarm occurrence -
' an AlarmHistoryEntry plus Tag/PLC/live-value information looked up around
' it. Built once by AlarmDetailsService.BuildDetails() and never mutated
' afterward; AlarmDetailsForm only ever reads these properties.
'
' Address/DataType/PLCName/CurrentValue are pre-resolved to the literal
' string "Unknown" by AlarmDetailsService itself whenever the underlying
' Tag/PLC/live value isn't available - AlarmDetailsForm never contains its
' own "or show Unknown" fallback logic, matching "AlarmDetailsForm is
' responsible only for presentation."
Public Class AlarmDetails

    Public Property AlarmId As Guid

    Public Property TagName As String

    Public Property AlarmName As String

    Public Property Message As String

    Public Property Severity As AlarmSeverity

    Public Property State As AlarmHistoryState

    Public Property RaisedTime As DateTime

    Public Property ClearedTime As DateTime?

    ' The Duration snapshot at the moment this AlarmDetails was built - for
    ' a still-Active alarm, AlarmDetailsForm recomputes and displays
    ' "Now - RaisedTime" on its own timer instead of relying on this value,
    ' but never writes the recomputed value back here.
    Public Property Duration As TimeSpan?

    Public Property PLCName As String

    Public Property Address As String

    Public Property DataType As String

    Public Property CurrentValue As String

    ' No acknowledgement workflow exists anywhere in the alarm system -
    ' always False rather than fabricating one, matching how
    ' AlarmStatisticsService.AcknowledgedAlarms already handles the same gap.
    Public Property Acknowledged As Boolean = False

End Class
