' Sprint 16.5: a UI-refresh cadence, structurally similar to PollingService
' (a Timer plus a parameterless event) but never touching a PLC, a
' connection, or a Tag - it is not "another polling engine," it is a
' display-only heartbeat. On each tick it only raises RefreshTick(); it is
' WatchTableControl's already-existing per-row update path (reused as-is
' from Sprints 16.2-16.4) that reacts to that event and re-renders from
' WatchMonitoringService's already-cached values. WatchMonitoringService,
' PLCService, PollingService, WatchHighlightService, and WatchListRepository
' are therefore all reused transitively through that same subscriber, not
' referenced directly here - keeping this class exactly what its own name
' says: a refresh cadence, nothing about monitoring or comparison
' duplicated into it.
Public Class WatchAutoRefreshService

    Private ReadOnly _timer As New System.Windows.Forms.Timer()
    Private ReadOnly _settings As New WatchRefreshSettings()

    ' Raised once per tick - carries no payload; the subscriber already
    ' knows which Tags/rows are currently on screen.
    Public Event RefreshTick()

    Public Sub New()

        _timer.Interval = _settings.RefreshInterval

        AddHandler _timer.Tick, AddressOf Timer_Tick

    End Sub

    Public ReadOnly Property Settings As WatchRefreshSettings
        Get
            Return _settings
        End Get
    End Property

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _timer.Enabled
        End Get
    End Property

    ' Begins automatic UI updates at the currently configured interval. A
    ' no-op if already running, per spec.
    Public Sub Start()

        Try

            If _timer.Enabled Then
                Return
            End If

            _timer.Interval = _settings.RefreshInterval
            _timer.Start()
            _settings.AutoRefreshEnabled = True

            LoggingService.Instance.LogInfo("Auto Refresh started.", "WatchAutoRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

    ' Immediately stops automatic updates. The grid is never touched here -
    ' whatever it last displayed simply stays as-is.
    Public Sub [Stop]()

        Try

            _timer.Stop()
            _settings.AutoRefreshEnabled = False

            LoggingService.Instance.LogInfo("Auto Refresh stopped.", "WatchAutoRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

    ' Temporarily suspends ticks without clearing AutoRefreshEnabled -
    ' WatchTableControl uses this around a full grid rebuild (e.g. the user
    ' selecting a different Watch List) so a tick can never fire mid-
    ' rebuild. Resume() picks back up at the same interval with no
    ' "already running"/re-enable noise.
    Public Sub Pause()

        Try

            _timer.Stop()

            LoggingService.Instance.LogInfo("Auto Refresh paused.", "WatchAutoRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

    ' Continues ticking after a Pause() - a no-op if AutoRefreshEnabled was
    ' never turned on (or was fully Stop()-ped) in the first place, since
    ' there is nothing to "resume."
    Public Sub [Resume]()

        Try

            If Not _settings.AutoRefreshEnabled Then
                Return
            End If

            If _timer.Enabled Then
                Return
            End If

            _timer.Start()

            LoggingService.Instance.LogInfo("Auto Refresh resumed.", "WatchAutoRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

    ' Changes only this service's own display cadence - PollingService's
    ' interval (the actual PLC polling rate) is a completely separate
    ' setting, owned by PLCPollingManager/PollingService, and is never
    ' touched here.
    Public Sub UpdateSettings(refreshIntervalMs As Integer)

        Try

            _settings.RefreshInterval = refreshIntervalMs
            _timer.Interval = refreshIntervalMs

            LoggingService.Instance.LogInfo($"Refresh interval changed: {refreshIntervalMs} ms.", "WatchAutoRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)

        Try

            _settings.LastRefreshTime = DateTime.Now

            RaiseEvent RefreshTick()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Refresh failed: {ex.Message}", "WatchAutoRefreshService")

        End Try

    End Sub

End Class
