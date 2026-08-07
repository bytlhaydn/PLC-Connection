' Sprint 19.1: one alarm occurrence's acknowledgement record - entirely
' separate from AlarmHistoryEntry (State/RaisedTime/ClearedTime) and from
' AlarmService's own Active/Cleared tracking. Linked back to its occurrence
' only by AlarmId, never by holding a reference to the AlarmHistoryEntry or
' PLCAlarm itself.
Public Class AlarmAcknowledgementInfo

    Public Property AlarmId As Guid

    Public Property Acknowledged As AlarmAcknowledgementState = AlarmAcknowledgementState.NotAcknowledged

    ' Always "System" for now - no user login/session exists anywhere in
    ' this app yet. Kept as a free-text field (not an enum, not a User
    ' reference) specifically so a future User Management feature can start
    ' writing real operator names/ids here without a model change -
    ' "Prepare the architecture for future User Management."
    Public Property AcknowledgedBy As String

    Public Property AcknowledgedTime As DateTime?

End Class
