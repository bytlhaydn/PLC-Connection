' Sprint 15.5: a read-only snapshot of connection activity across every
' configured PLC, built fresh by ConnectionAnalyticsService.BuildAnalytics()
' every call from PLCConfigurationRepository/PLCConnectionManager/
' PLCRecoveryManager and each currently-connected PLC's own Sprint 10.4
' connection counters - nothing here is stored or computed by a second,
' independent tracking mechanism.
Public Class ConnectionAnalytics

    Public Property TotalPLCs As Integer

    Public Property ConnectedPLCs As Integer

    Public Property DisconnectedPLCs As Integer

    Public Property RecoveringPLCs As Integer

    ' Sum of TotalConnectionAttempts/SuccessfulConnectionCount/
    ' FailedConnectionCount across every *currently connected* PLC's own
    ' PLCService - a PLC that has since disconnected takes its counters
    ' with it (PLCConnectionManager only tracks live connections), so
    ' these reflect only what's connected right now, not full session
    ' history.
    Public Property TotalConnectionAttempts As Integer

    Public Property SuccessfulConnections As Integer

    Public Property FailedConnections As Integer

    Public Property ConnectionSuccessRate As Double

    Public Property AverageConnectionDuration As TimeSpan?

    Public Property LongestConnectionDuration As TimeSpan?

    Public Property TotalConnectedTime As TimeSpan?

    ' "Name (rate%)", or Nothing when no currently-connected PLC has ever
    ' attempted a connection.
    Public Property MostReliablePLC As String

    Public Property LeastReliablePLC As String

End Class
