Imports S7.Net

Public Class DiagnosticsControl

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _connectionTimer As New Timer()

    Private _connectionStart As DateTime

    Public Sub New(
        plcService As PLCService,
        pollingService As PollingService,
        loggingService As LoggingService)

        InitializeComponent()

        _plcService = plcService
        _pollingService = pollingService
        _loggingService = loggingService

        ' Initial UI
        UpdatePLCStatus(_plcService.IsConnected)
        UpdateAlarmStatus(False, 0)
        UpdateHealthStatus(_plcService.IsConnected)

        UpdatePing("--")

        UpdateLastRead(Nothing)

        UpdatePolling(_pollingService.Interval)

        UpdateConnectionTime(TimeSpan.Zero)
        _connectionTimer.Interval = 1000
        AddHandler _connectionTimer.Tick, AddressOf ConnectionTimer_Tick

    End Sub

    Private Sub UpdatePLCStatus(isConnected As Boolean)

        lblPLCStatusValue.Text = If(isConnected, "Connected", "Disconnected")
        lblPLCStatusValue.ForeColor = If(isConnected, Color.Green, Color.Red)

    End Sub

    Public Sub PLCConnected()

        UpdatePLCStatus(True)
        UpdateHealthStatus(True)

    End Sub

    Public Sub PLCDisconnected()

        UpdatePLCStatus(False)
        UpdateHealthStatus(False)

    End Sub

    Public Sub PLCReadCompleted()

        UpdateLastRead(DateTime.Now)

    End Sub

    Private Sub UpdateAlarmStatus(isAlarm As Boolean,
                                  activeAlarmCount As Integer)

        lblAlarmStatusValue.Text = If(isAlarm, "ALARM", "NORMAL")
        lblAlarmStatusValue.ForeColor = If(isAlarm, Color.Red, Color.Green)

        lblActiveAlarmCountValue.Text = activeAlarmCount.ToString()

    End Sub

    Private Sub UpdateHealthStatus(isHealthy As Boolean)

        lblHealthValue.Text = If(isHealthy, "Healthy", "Unhealthy")
        lblHealthValue.ForeColor = If(isHealthy, Color.Green, Color.Red)

    End Sub


    Private Sub UpdatePing(ping As String)

        lblPingValue.Text = ping

    End Sub

    Private Sub UpdateLastRead(lastRead As DateTime?)

        If lastRead.HasValue Then

            lblLastReadValue.Text =
                lastRead.Value.ToString("HH:mm:ss")

        Else

            lblLastReadValue.Text = "--"

        End If

    End Sub

    Private Sub UpdatePolling(interval As Integer)

        lblPollingValue.Text = $"{interval} ms"

    End Sub

    Private Sub UpdateConnectionTime(connectionTime As TimeSpan)

        lblConnectionTimeValue.Text =
            connectionTime.ToString("hh\:mm\:ss")

    End Sub

    Public Sub StartConnectionTimer()

        _connectionStart = DateTime.Now

        UpdateConnectionTime(TimeSpan.Zero)

        _connectionTimer.Start()

    End Sub

    Public Sub StopConnectionTimer()

        _connectionTimer.Stop()

        UpdateConnectionTime(TimeSpan.Zero)

    End Sub

    Private Sub ConnectionTimer_Tick(sender As Object,
                                     e As EventArgs)

        UpdateConnectionTime(DateTime.Now - _connectionStart)

    End Sub

    Public Sub AlarmRaised()

        UpdateAlarmStatus(True,
                      _plcService.ActiveAlarmCount)

        UpdateHealthStatus(False)

    End Sub

    Public Sub AlarmCleared()

        UpdateAlarmStatus(
        _plcService.ActiveAlarmCount > 0,
        _plcService.ActiveAlarmCount)

        UpdateHealthStatus(_plcService.IsConnected)

    End Sub

    Public Sub UpdatePingValue(ping As String)

        UpdatePing(ping)

    End Sub

    Public Sub UpdatePollingInterval(interval As Integer)

        UpdatePolling(interval)

    End Sub



End Class