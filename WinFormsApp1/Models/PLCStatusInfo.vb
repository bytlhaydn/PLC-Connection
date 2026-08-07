' Sprint 14.8: a read-only status snapshot for a single configured PLC,
' built fresh every time by PLCStatusService from PLCConnectionManager/
' PLCPollingManager/TagRepository - never stored or cached anywhere.
Public Class PLCStatusInfo

    Public Property PLCId As Guid

    Public Property PLCName As String

    ' One of "Disconnected", "Connecting", "Connected", "Fault".
    Public Property ConnectionStatus As String

    ' One of "Not Polling", "Polling". Can only be "Polling" while
    ' ConnectionStatus is "Connected" - a PLC may be Connected without
    ' Polling, but never Polling without being Connected.
    Public Property PollingStatus As String

    ' Total Tags currently in TagRepository (repository-wide, not specific
    ' to this PLC - shown alongside AssignedTagCount for context).
    Public Property TagCount As Integer

    ' Tags specifically assigned to this PLC, via
    ' TagRepository.GetTagsForPLC(PLCId).
    Public Property AssignedTagCount As Integer

    Public Property LastReadTime As DateTime?

    Public Property LastWriteTime As DateTime?

    Public Property LastError As String

    Public Property LastErrorTime As DateTime?

    Public Property PollingInterval As Integer?

    Public Property Uptime As TimeSpan?

End Class
