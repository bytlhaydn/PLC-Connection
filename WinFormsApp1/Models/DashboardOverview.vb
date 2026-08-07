' Sprint 15.1: a read-only snapshot of the whole system's current state,
' built fresh by DashboardService.BuildOverview() every call - nothing
' here is stored or cached, and nothing here performs any PLC
' communication of its own.
Public Class DashboardOverview

    Public Property ConnectedPLCs As Integer

    Public Property DisconnectedPLCs As Integer

    Public Property PollingPLCs As Integer

    Public Property TotalPLCs As Integer

    Public Property TotalTags As Integer

    Public Property AssignedTags As Integer

    Public Property UnassignedTags As Integer

    Public Property ActiveAlarms As Integer

    Public Property CommunicationErrors As Integer

    Public Property ApplicationUptime As TimeSpan?

End Class
