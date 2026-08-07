' Sprint 16.5: the auto-refresh UI cadence WatchAutoRefreshService owns -
' entirely separate from PollingService.Interval (the actual PLC polling
' interval, never touched here). RefreshInterval only controls how often
' the Watch Table redraws from already-cached values.
Public Class WatchRefreshSettings

    Public Property AutoRefreshEnabled As Boolean = False

    Public Property RefreshInterval As Integer = 1000

    Public Property LastRefreshTime As DateTime?

End Class
