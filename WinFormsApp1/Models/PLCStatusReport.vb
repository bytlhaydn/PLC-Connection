' Sprint 14.8: the full status snapshot across every configured PLC,
' built fresh by PLCStatusService.BuildStatusReport() every call - the
' per-PLC counts below are derived from Statuses while it's being built,
' never recomputed or stored a second way.
Public Class PLCStatusReport

    Public Property PLCCount As Integer

    Public Property ConnectedCount As Integer

    Public Property DisconnectedCount As Integer

    Public Property PollingCount As Integer

    Public Property FaultCount As Integer

    Public Property Statuses As New List(Of PLCStatusInfo)

End Class
