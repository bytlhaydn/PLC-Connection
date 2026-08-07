' Sprint 21.5: one historical PLC connection event - Connect Success/
' Failed, Disconnect, Connection Lost, Reconnect Success/Failed. Not a
' duplicate of PLCConnection (an active, in-memory connection session with
' no EventType/Reason/ErrorMessage concept at all) - this is the same kind
' of "one row per repository" model AlarmHistoryEntry/LogEntry already are
' for their own repositories.
Public Class ConnectionHistoryEntry

    Public Property Timestamp As DateTime

    Public Property EventType As ConnectionEventType

    Public Property IpAddress As String

    Public Property Rack As Integer

    Public Property Slot As Integer

    Public Property Reason As String

    Public Property DurationSeconds As Double?

    Public Property ErrorMessage As String

End Class
