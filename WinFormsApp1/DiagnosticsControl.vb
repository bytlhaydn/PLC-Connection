Imports S7.Net
Imports System.IO
Imports System.Net.Sockets

Public Class DiagnosticsControl

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _connectionTimer As New Timer()

    Private _connectionStart As DateTime?
    Private _currentState As ConnectionState = ConnectionState.Disconnected
    Private _qualityColor As Color = Color.Gray

    ' Connection Statistics (Sprint 10.4) - runtime-only, never persisted,
    ' reset when the app restarts. Every counter below is incremented from
    ' exactly one place, at the moment the real event it represents occurs,
    ' so nothing can be counted twice - see the Sprint 10.4 summary for the
    ' full mapping of event -> counter.
    Private _manualConnectCount As Integer
    Private _automaticStartupConnectCount As Integer
    Private _automaticReconnectCount As Integer
    Private _manualDisconnectCount As Integer
    Private _connectionLossCount As Integer

    Private _totalConnectedTimeTicks As Long
    Private _longestConnectionDuration As TimeSpan = TimeSpan.Zero
    Private _completedSessionCount As Integer
    Private _lastDisconnectTime As DateTime?

    ' Communication Errors (Sprint 10.7) - runtime-only counters fed by
    ' exceptions/events that already exist in the read cycle, write cycle,
    ' connect attempts and automatic reconnect sequence. No new PLC
    ' communication, timer, or exception handler is added anywhere - every
    ' RecordCommunicationError call below sits inside a Catch block or
    ' failure branch that was already there before this sprint.
    Private _readErrorCount As Integer
    Private _writeErrorCount As Integer
    Private _timeoutErrorCount As Integer
    Private _connectionErrorCount As Integer
    Private _reconnectFailureCount As Integer
    Private _protocolErrorCount As Integer

    Private _lastErrorType As CommErrorType?
    Private _lastErrorTime As DateTime?
    Private _lastErrorMessage As String

    ' Read/Write Performance (Sprint 10.8) - runtime-only, fed exclusively
    ' by the existing ReadAllTags() Stopwatch (already measuring
    ' Communication Latency - see PLCService.LastCommunicationLatencyMs)
    ' and a Stopwatch wrapped around the existing queued-write execution in
    ' Form1.PollingService_PollRequested. No new PLC read, write, timer, or
    ' background thread is introduced anywhere below. Average is kept as a
    ' running sum + sample count (like AverageLatencyMs/AveragePingMs
    ' already do), never by rescanning historical samples.
    Private _readSuccessCount As Integer
    Private _readFailureCount As Integer
    Private _currentReadTimeMs As Long?
    Private _minReadTimeMs As Long?
    Private _maxReadTimeMs As Long?
    Private _readTimeSumMs As Long
    Private _readTimeSampleCount As Integer

    Private _writeSuccessCount As Integer
    Private _writeFailureCount As Integer
    Private _currentWriteTimeMs As Long?
    Private _minWriteTimeMs As Long?
    Private _maxWriteTimeMs As Long?
    Private _writeTimeSumMs As Long
    Private _writeTimeSampleCount As Integer

    Public Sub New(
        plcService As PLCService,
        pollingService As PollingService,
        loggingService As LoggingService)

        InitializeComponent()

        _plcService = plcService
        _pollingService = pollingService
        _loggingService = loggingService

        AddHandler pnlStatusLed.Paint, AddressOf StatusLed_Paint
        AddHandler pnlQualityLed.Paint, AddressOf QualityLed_Paint

        ' Initial UI
        SetState(ConnectionState.Disconnected, Nothing)
        UpdateAlarmStatus(False, 0)
        UpdateHealthStatus()

        UpdatePing("--")

        UpdateLastRead(Nothing)
        UpdateLastWrite(Nothing)
        UpdateLastComm(Nothing)
        UpdateLatency(Nothing)
        UpdateConnectedSince(Nothing)
        UpdatePlcInformation()
        RefreshConnectionStatisticsDisplay()
        RefreshCommunicationErrorsDisplay()
        RefreshReadWritePerformanceDisplay()

        UpdatePolling(_pollingService.Interval)

        UpdateConnectionTime(TimeSpan.Zero)
        _connectionTimer.Interval = 1000
        AddHandler _connectionTimer.Tick, AddressOf ConnectionTimer_Tick

    End Sub

    ' -----------------------------------------------------------------
    ' Connection state machine (from Sprint 10.1 - unchanged logic, just
    ' also refreshes the General/Network/Connection fields added here)
    ' -----------------------------------------------------------------

    Public Sub PLCConnecting()

        If InvokeRequired Then
            Invoke(Sub() PLCConnecting())
            Return
        End If

        SetState(ConnectionState.Connecting, "Attempting to establish connection...")
        UpdatePlcInformation()

    End Sub

    Public Sub PLCReconnecting()

        If InvokeRequired Then
            Invoke(Sub() PLCReconnecting())
            Return
        End If

        SetState(ConnectionState.Reconnecting, "Connection lost - attempting automatic reconnect...")

    End Sub

    Public Sub PLCFault(reason As String)

        If InvokeRequired Then
            Invoke(Sub() PLCFault(reason))
            Return
        End If

        SetState(ConnectionState.Fault, reason)
        UpdateHealthStatus()

        ' Only a Fault where a session was genuinely active represents an
        ' unexpected loss of an established connection - a Fault raised by
        ' a failed connect/reconnect attempt never had a session to lose,
        ' so _connectionStart is already Nothing there and this is skipped.
        If _connectionStart.HasValue Then
            _connectionLossCount += 1
        End If

        StopConnectionTimer()
        RefreshConnectionStatisticsDisplay()

    End Sub

    Public Sub PLCConnected()

        If InvokeRequired Then
            Invoke(Sub() PLCConnected())
            Return
        End If

        SetState(ConnectionState.Connected, Nothing)
        UpdatePlcInformation()
        UpdateHealthStatus()
        StartConnectionTimer()

    End Sub

    ' For recovery from a transient read failure where PLCService.IsConnected
    ' never actually dropped (so no real Disconnect/Connect cycle happened) -
    ' moves the indicator back to Connected without resetting the
    ' connection duration timer or "Connected Since", unlike PLCConnected().
    Public Sub PLCCommunicationRestored()

        If InvokeRequired Then
            Invoke(Sub() PLCCommunicationRestored())
            Return
        End If

        SetState(ConnectionState.Connected, Nothing)
        UpdateHealthStatus()

    End Sub

    Public Sub PLCDisconnected()

        If InvokeRequired Then
            Invoke(Sub() PLCDisconnected())
            Return
        End If

        SetState(ConnectionState.Disconnected, Nothing)
        UpdateHealthStatus()

        ' PLCDisconnected only ever fires from an explicit PLCService.Disconnect()
        ' call (button click or app close) - there is no code path that raises
        ' it for an unexpected loss, so every occurrence here is a genuine
        ' manual disconnect.
        _manualDisconnectCount += 1

        StopConnectionTimer()
        RefreshConnectionStatisticsDisplay()

    End Sub

    ' Called once per successful Connect() (see PLCConnected below), so each
    ' completed attempt is attributed to exactly one of these three counters.
    Public Sub RecordConnectionSuccess(reason As ConnectReason)

        If InvokeRequired Then
            Invoke(Sub() RecordConnectionSuccess(reason))
            Return
        End If

        Select Case reason

            Case ConnectReason.Manual
                _manualConnectCount += 1

            Case ConnectReason.AutomaticStartup
                _automaticStartupConnectCount += 1

            Case ConnectReason.AutomaticReconnect
                _automaticReconnectCount += 1

        End Select

        RefreshConnectionStatisticsDisplay()

    End Sub

    Private Sub SetState(state As ConnectionState, detail As String)

        _currentState = state

        lblStatusText.Text = state.ToString().ToUpperInvariant()
        lblStatusText.ForeColor = GetStateColor(state)
        lblStatusDetail.Text = If(detail, "")

        lblConnStateValue.Text = state.ToString().ToUpperInvariant()
        lblConnStateValue.ForeColor = GetStateColor(state)

        pnlStatusLed.Invalidate()

        RefreshPollingStatus()
        RefreshNetworkQuality()

    End Sub

    Private Function GetStateColor(state As ConnectionState) As Color

        Select Case state

            Case ConnectionState.Connected
                Return Color.Green

            Case ConnectionState.Connecting
                Return Color.RoyalBlue

            Case ConnectionState.Reconnecting
                Return Color.Orange

            Case ConnectionState.Fault
                Return Color.Red

            Case Else ' Disconnected
                Return Color.Gray

        End Select

    End Function

    Private Sub StatusLed_Paint(sender As Object, e As PaintEventArgs)

        Dim color As Color = GetStateColor(_currentState)
        Dim bounds As New Rectangle(2, 2, pnlStatusLed.Width - 5, pnlStatusLed.Height - 5)

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        Using brush As New SolidBrush(color)
            e.Graphics.FillEllipse(brush, bounds)
        End Using

        Using pen As New Pen(Color.DimGray, 2)
            e.Graphics.DrawEllipse(pen, bounds)
        End Using

    End Sub

    ' -----------------------------------------------------------------
    ' Polling status - derived from PollingService.IsRunning and
    ' PLCService.IsConnected rather than adding a new concept to
    ' PollingService itself: Stopped = timer not running, Running = timer
    ' running and actually connected, Paused = timer running but currently
    ' not connected (e.g. mid-reconnect).
    ' -----------------------------------------------------------------

    Public Sub PollingStarted()

        If InvokeRequired Then
            Invoke(Sub() PollingStarted())
            Return
        End If

        RefreshPollingStatus()

    End Sub

    Public Sub PollingStopped()

        If InvokeRequired Then
            Invoke(Sub() PollingStopped())
            Return
        End If

        RefreshPollingStatus()

    End Sub

    Private Sub RefreshPollingStatus()

        If Not _pollingService.IsRunning Then

            lblPollingStatusValue.Text = "Stopped"
            lblPollingStatusValue.ForeColor = Color.Gray

        ElseIf _plcService.IsConnected Then

            lblPollingStatusValue.Text = "Running"
            lblPollingStatusValue.ForeColor = Color.Green

        Else

            lblPollingStatusValue.Text = "Paused"
            lblPollingStatusValue.ForeColor = Color.Orange

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Network Quality - reuses PLCService's ping/latency statistics
    ' (themselves fed by the existing Keep Alive ping timer and the
    ' existing ReadAllTags Stopwatch, see PLCService.vb). No new PLC
    ' communication or timer was added to produce any of these numbers.
    ' -----------------------------------------------------------------

    Private Sub RefreshNetworkStats()

        lblCurrentPingValue.Text = If(_plcService.LastPingMs.HasValue, $"{_plcService.LastPingMs.Value} ms", "--")
        lblAvgPingValue.Text = If(_plcService.AveragePingMs.HasValue, $"{_plcService.AveragePingMs.Value} ms", "--")
        lblMinPingValue.Text = If(_plcService.MinPingMs.HasValue, $"{_plcService.MinPingMs.Value} ms", "--")
        lblMaxPingValue.Text = If(_plcService.MaxPingMs.HasValue, $"{_plcService.MaxPingMs.Value} ms", "--")

        lblCurrentLatencyValue.Text = If(_plcService.LastCommunicationLatencyMs.HasValue, $"{_plcService.LastCommunicationLatencyMs.Value} ms", "--")
        lblAvgLatencyValue.Text = If(_plcService.AverageLatencyMs.HasValue, $"{_plcService.AverageLatencyMs.Value} ms", "--")

        Dim totalPings As Integer = _plcService.PingSuccessCount + _plcService.PingFailureCount

        lblPacketLossValue.Text =
            If(totalPings > 0,
               $"{_plcService.PacketLossPercent}% ({_plcService.PingFailureCount}/{totalPings})",
               "--")

    End Sub

    ' Thresholds (industrial LAN, 1s polling cycle - a segment this fast and
    ' clean only exists on a healthy local Ethernet run to the PLC):
    '   Excellent : ping <  5 ms, latency <  20 ms, 0% packet loss
    '   Good      : ping < 20 ms, latency <  50 ms, packet loss <= 2%
    '   Fair      : ping < 50 ms, latency < 100 ms, packet loss <= 5%
    '   Poor      : connected but worse than Fair on any measure
    '   Offline   : PLCService.IsConnected = False
    Private Sub RefreshNetworkQuality()

        RefreshNetworkStats()

        Dim quality As String
        Dim description As String
        Dim color As Color

        If Not _plcService.IsConnected Then

            quality = "OFFLINE"
            description = "PLC not connected."
            color = Color.Gray

        Else

            Dim ping As Long? = _plcService.LastPingMs
            Dim latency As Long? = _plcService.LastCommunicationLatencyMs
            Dim packetLoss As Double = _plcService.PacketLossPercent

            If Not ping.HasValue OrElse Not latency.HasValue Then

                quality = "GOOD"
                description = "Waiting for first measurement..."
                color = Color.LightGreen

            ElseIf ping.Value < 5 AndAlso latency.Value < 20 AndAlso packetLoss = 0 Then

                quality = "EXCELLENT"
                description = "Stable Ethernet communication."
                color = Color.Green

            ElseIf ping.Value < 20 AndAlso latency.Value < 50 AndAlso packetLoss <= 2 Then

                quality = "GOOD"
                description = "Good communication quality."
                color = Color.LightGreen

            ElseIf ping.Value < 50 AndAlso latency.Value < 100 AndAlso packetLoss <= 5 Then

                quality = "FAIR"
                description = "Acceptable but degraded communication."
                color = Color.Orange

            Else

                quality = "POOR"
                description = "High latency or packet loss detected."
                color = Color.Red

            End If

        End If

        lblNetworkQualityValue.Text = quality
        lblNetworkQualityValue.ForeColor = color
        lblNetworkQualityDesc.Text = description

        _qualityColor = color
        pnlQualityLed.Invalidate()

    End Sub

    Private Sub QualityLed_Paint(sender As Object, e As PaintEventArgs)

        Dim bounds As New Rectangle(2, 2, pnlQualityLed.Width - 5, pnlQualityLed.Height - 5)

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        Using brush As New SolidBrush(_qualityColor)
            e.Graphics.FillEllipse(brush, bounds)
        End Using

        Using pen As New Pen(Color.DimGray, 2)
            e.Graphics.DrawEllipse(pen, bounds)
        End Using

    End Sub

    ' -----------------------------------------------------------------
    ' PLC Information - General / Network groups. Everything here reads
    ' straight from PLCService (which itself reads straight from the live
    ' S7.Net Plc object) - nothing is fetched or stored a second time.
    ' -----------------------------------------------------------------

    Private Sub UpdatePlcInformation()

        If String.IsNullOrEmpty(_plcService.IpAddress) Then

            lblCpuTypeValue.Text = "--"
            lblPlcFamilyValue.Text = "--"
            lblIpAddressValue.Text = "--"
            lblRackValue.Text = "--"
            lblSlotValue.Text = "--"
            lblCommTimeoutValue.Text = "--"
            lblKeepAliveValue.Text = "--"
            lblReadTimeoutValue.Text = "--"
            lblWriteTimeoutValue.Text = "--"

        Else

            lblCpuTypeValue.Text = _plcService.CpuTypeDisplay
            lblPlcFamilyValue.Text = $"SIMATIC {_plcService.CpuTypeDisplay}"
            lblIpAddressValue.Text = _plcService.IpAddress
            lblRackValue.Text = If(_plcService.Rack.HasValue, _plcService.Rack.Value.ToString(), "--")
            lblSlotValue.Text = If(_plcService.Slot.HasValue, _plcService.Slot.Value.ToString(), "--")
            lblKeepAliveValue.Text = If(_plcService.KeepAliveEnabled, "Yes", "No")

            lblReadTimeoutValue.Text = If(_plcService.ReadTimeoutMs.HasValue, $"{_plcService.ReadTimeoutMs.Value} ms", "--")
            lblWriteTimeoutValue.Text = If(_plcService.WriteTimeoutMs.HasValue, $"{_plcService.WriteTimeoutMs.Value} ms", "--")

            ' Read and Write timeout are always configured to the same value
            ' (see PLCService.Connect), so this is the same number, just
            ' under the label the Network group asks for.
            lblCommTimeoutValue.Text = lblReadTimeoutValue.Text

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Connection group - Connected Since / Last Communication / Last Read /
    ' Last Write / Latency. All values are pushed here by events that
    ' already exist (PLCReadCompleted / PLCTagWritten / PLCConnected), no
    ' new timer or polling was added to produce them.
    ' -----------------------------------------------------------------

    Public Sub PLCReadCompleted()

        If InvokeRequired Then
            Invoke(Sub() PLCReadCompleted())
            Return
        End If

        Dim now As DateTime = DateTime.Now

        UpdateLastRead(now)
        UpdateLastComm(now)
        UpdateLatency(_plcService.LastCommunicationLatencyMs)
        RefreshNetworkQuality()

        ' Same measurement already fetched above for the Latency field - not
        ' a second Stopwatch or a second read, just also feeding the Read
        ' Performance panel with the value ReadAllTags() already computed.
        If _plcService.LastCommunicationLatencyMs.HasValue Then
            RecordReadSuccess(_plcService.LastCommunicationLatencyMs.Value)
        End If

    End Sub

    Public Sub PLCTagWritten()

        If InvokeRequired Then
            Invoke(Sub() PLCTagWritten())
            Return
        End If

        Dim now As DateTime = DateTime.Now

        UpdateLastWrite(now)
        UpdateLastComm(now)

    End Sub

    Private Sub UpdateLastRead(lastRead As DateTime?)

        lblLastReadValue.Text = If(lastRead.HasValue, lastRead.Value.ToString("HH:mm:ss"), "--")

    End Sub

    Private Sub UpdateLastWrite(lastWrite As DateTime?)

        lblLastWriteValue.Text = If(lastWrite.HasValue, lastWrite.Value.ToString("HH:mm:ss"), "--")

    End Sub

    Private Sub UpdateLastComm(lastComm As DateTime?)

        lblLastCommValue.Text = If(lastComm.HasValue, lastComm.Value.ToString("HH:mm:ss"), "--")

    End Sub

    Private Sub UpdateLatency(latencyMs As Long?)

        lblLatencyValue.Text = If(latencyMs.HasValue, $"{latencyMs.Value} ms", "--")

    End Sub

    Private Sub UpdateConnectedSince(startTime As DateTime?)

        lblConnectedSinceValue.Text = If(startTime.HasValue, startTime.Value.ToString("HH:mm:ss"), "--")

    End Sub

    ' -----------------------------------------------------------------
    ' System Health / Alarms (unchanged behavior from Sprint 10.1)
    ' -----------------------------------------------------------------

    Private Sub UpdateAlarmStatus(isAlarm As Boolean,
                                  activeAlarmCount As Integer)

        lblAlarmStatusValue.Text = If(isAlarm, "ALARM", "NORMAL")
        lblAlarmStatusValue.ForeColor = If(isAlarm, Color.Red, Color.Green)

        lblActiveAlarmCountValue.Text = activeAlarmCount.ToString()

    End Sub

    ' System Health reflects the current active alarm count, not just the
    ' connection state, so it stays in sync every time an alarm is raised
    ' or cleared - no reconnect/refresh required.
    Private Sub UpdateHealthStatus()

        If _plcService.ActiveAlarmCount = 0 Then

            lblHealthValue.Text = "System Healthy"
            lblHealthValue.ForeColor = Color.Green

        Else

            lblHealthValue.Text = "Warning"
            lblHealthValue.ForeColor = Color.Orange

        End If

    End Sub

    Private Sub UpdatePing(ping As String)

        lblPingValue.Text = ping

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
        UpdateSessionUptime(TimeSpan.Zero)
        UpdateConnectedSince(_connectionStart)

        _connectionTimer.Start()

    End Sub

    Public Sub StopConnectionTimer()

        _connectionTimer.Stop()

        ' Fold the just-ended session into the running totals. Guarded by
        ' _connectionStart.HasValue so a Stop that follows a failed connect
        ' attempt (no session was ever active) does not fabricate a
        ' completed session out of nothing - see PLCFault/PLCDisconnected.
        If _connectionStart.HasValue Then

            Dim sessionDuration As TimeSpan = DateTime.Now - _connectionStart.Value

            _totalConnectedTimeTicks += sessionDuration.Ticks
            _completedSessionCount += 1

            If sessionDuration > _longestConnectionDuration Then
                _longestConnectionDuration = sessionDuration
            End If

            _lastDisconnectTime = DateTime.Now

        End If

        UpdateConnectionTime(TimeSpan.Zero)
        UpdateConnectedSince(Nothing)
        UpdateSessionUptime(TimeSpan.Zero)

        _connectionStart = Nothing

        RefreshConnectionStatisticsDisplay()

    End Sub

    Private Sub ConnectionTimer_Tick(sender As Object,
                                     e As EventArgs)

        If _connectionStart.HasValue Then

            Dim elapsed As TimeSpan = DateTime.Now - _connectionStart.Value

            UpdateConnectionTime(elapsed)
            UpdateSessionUptime(elapsed)

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Connection Statistics (Sprint 10.4). Current Session Uptime reuses
    ' the exact same _connectionTimer tick that already drove Connection
    ' Duration (Sprint 10.1/10.2) - no second timer. Total/Longest/Average
    ' Connection Duration are derived from the running totals folded in by
    ' StopConnectionTimer above, each time a session genuinely ends.
    ' Nothing here is persisted to SettingsService; it all resets to zero
    ' on the next application start, per the sprint's Reset Behavior.
    ' -----------------------------------------------------------------

    Private Sub UpdateSessionUptime(uptime As TimeSpan)

        lblSessionUptimeValue.Text = uptime.ToString("hh\:mm\:ss")

    End Sub

    Private Sub RefreshConnectionStatisticsDisplay()

        lblTotalAttemptsValue.Text = _plcService.TotalConnectionAttempts.ToString()
        lblSuccessfulConnValue.Text = _plcService.SuccessfulConnectionCount.ToString()
        lblFailedConnValue.Text = _plcService.FailedConnectionCount.ToString()

        lblAutoReconnectCountValue.Text = _automaticReconnectCount.ToString()
        lblManualConnectCountValue.Text = _manualConnectCount.ToString()
        lblManualDisconnectCountValue.Text = _manualDisconnectCount.ToString()
        lblConnectionLossCountValue.Text = _connectionLossCount.ToString()

        lblTotalConnectedTimeValue.Text =
            New TimeSpan(_totalConnectedTimeTicks).ToString("hh\:mm\:ss")

        lblLongestConnDurationValue.Text = _longestConnectionDuration.ToString("hh\:mm\:ss")

        lblAvgConnDurationValue.Text =
            If(_completedSessionCount > 0,
               TimeSpan.FromTicks(_totalConnectedTimeTicks \ _completedSessionCount).ToString("hh\:mm\:ss"),
               "00:00:00")

        lblLastDisconnectTimeValue.Text =
            If(_lastDisconnectTime.HasValue, _lastDisconnectTime.Value.ToString("HH:mm:ss"), "--")

    End Sub

    ' -----------------------------------------------------------------
    ' Communication Errors (Sprint 10.7). Two entry points:
    '   - RecordCommunicationError(ex, isWriteContext) is called from a
    '     Catch block that already exists (read cycle, write cycle) and
    '     classifies the real exception it caught.
    '   - RecordCommunicationError(category, message) is called from a
    '     call site that already knows exactly what happened without
    '     needing classification (a failed Connect() via ErrorOccurred,
    '     or the automatic-reconnect sequence giving up).
    ' Neither overload adds a new Catch, timer, or PLC call - both are
    ' invoked from exception handlers / failure branches that were already
    ' present in Form1 before this sprint.
    ' -----------------------------------------------------------------

    Public Sub RecordCommunicationError(ex As Exception, isWriteContext As Boolean)

        If InvokeRequired Then
            Invoke(Sub() RecordCommunicationError(ex, isWriteContext))
            Return
        End If

        Dim category As CommErrorType = ClassifyError(ex, isWriteContext)

        ApplyCommunicationError(category, If(ex?.Message, "Unknown error."))

    End Sub

    Public Sub RecordCommunicationError(category As CommErrorType, errorMessage As String)

        If InvokeRequired Then
            Invoke(Sub() RecordCommunicationError(category, errorMessage))
            Return
        End If

        ApplyCommunicationError(category, errorMessage)

    End Sub

    ' Every caught exception is classified into exactly one of the six
    ' buckets below, in this priority order, so Total Communication Errors
    ' always equals the sum of the six counters (no exception is ever
    ' double-counted into two buckets):
    '   1. Message mentions "timeout"       -> Timeout
    '   2. Message mentions "not connected" -> Connection Lost (an
    '      established session dropped mid read/write - EnsureConnected's
    '      own exception wording)
    '   3. Exception type is a real socket/IO fault (SocketException /
    '      IOException, both genuinely thrown by the underlying TCP layer
    '      S7.Net sits on) -> Communication Exception (protocol/transport
    '      level fault, not an application-level read/write error)
    '   4. Otherwise -> Read Error or Write Error, based on which cycle
    '      the exception was caught in.
    Private Function ClassifyError(ex As Exception, isWriteContext As Boolean) As CommErrorType

        Dim msg As String = If(ex IsNot Nothing, ex.Message, "").ToLowerInvariant()

        If msg.Contains("timeout") Then
            Return CommErrorType.Timeout
        End If

        If msg.Contains("not connected") Then
            Return CommErrorType.ConnectionLost
        End If

        If TypeOf ex Is SocketException OrElse TypeOf ex Is IOException Then
            Return CommErrorType.CommunicationException
        End If

        Return If(isWriteContext, CommErrorType.WriteError, CommErrorType.ReadError)

    End Function

    Private Sub ApplyCommunicationError(category As CommErrorType, errorMessage As String)

        Select Case category

            Case CommErrorType.ReadError
                _readErrorCount += 1

            Case CommErrorType.WriteError
                _writeErrorCount += 1

            Case CommErrorType.Timeout
                _timeoutErrorCount += 1

            Case CommErrorType.ConnectionLost
                _connectionErrorCount += 1

            Case CommErrorType.ReconnectFailed
                _reconnectFailureCount += 1

            Case CommErrorType.CommunicationException
                _protocolErrorCount += 1

        End Select

        _lastErrorType = category
        _lastErrorTime = DateTime.Now
        _lastErrorMessage = errorMessage

        RefreshCommunicationErrorsDisplay()

    End Sub

    Private Function GetErrorTypeDisplay(category As CommErrorType) As String

        Select Case category

            Case CommErrorType.ReadError
                Return "Read Error"

            Case CommErrorType.WriteError
                Return "Write Error"

            Case CommErrorType.Timeout
                Return "Timeout"

            Case CommErrorType.ConnectionLost
                Return "Connection Lost"

            Case CommErrorType.ReconnectFailed
                Return "Reconnect Failed"

            Case Else ' CommunicationException
                Return "Communication Exception"

        End Select

    End Function

    Private Sub RefreshCommunicationErrorsDisplay()

        Dim total As Integer =
            _readErrorCount + _writeErrorCount + _timeoutErrorCount +
            _connectionErrorCount + _reconnectFailureCount + _protocolErrorCount

        lblTotalCommErrorsValue.Text = total.ToString()
        lblReadErrorsValue.Text = _readErrorCount.ToString()
        lblWriteErrorsValue.Text = _writeErrorCount.ToString()
        lblTimeoutErrorsValue.Text = _timeoutErrorCount.ToString()
        lblConnectionErrorsValue.Text = _connectionErrorCount.ToString()
        lblReconnectFailuresValue.Text = _reconnectFailureCount.ToString()
        lblProtocolErrorsValue.Text = _protocolErrorCount.ToString()

        lblLastErrorTypeValue.Text =
            If(_lastErrorType.HasValue, GetErrorTypeDisplay(_lastErrorType.Value), "--")

        lblLastErrorTimeValue.Text =
            If(_lastErrorTime.HasValue, _lastErrorTime.Value.ToString("HH:mm:ss"), "--")

        lblLastErrorMessageValue.Text = If(_lastErrorMessage, "--")

    End Sub

    ' -----------------------------------------------------------------
    ' Read/Write Performance (Sprint 10.8). Four entry points, one per
    ' real outcome of the two existing communication operations:
    '   - RecordReadSuccess is called from PLCReadCompleted (above), fed by
    '     the value ReadAllTags()'s own Stopwatch already produced.
    '   - RecordReadFailure is called from Form1's existing read-failure
    '     catch sites (the polling-cycle ReadPLCData catch, and
    '     PLCMonitorControl's ReadFailed event) - the same places that
    '     already call RecordCommunicationError.
    '   - RecordWriteSuccess/RecordWriteFailure are called from Form1's
    '     PollingService_PollRequested, wrapped around the existing
    '     ProcessWriteQueue call (the one and only place a queued write is
    '     actually executed against the PLC).
    ' Only successful operations feed Current/Min/Max/Average, matching
    ' how AverageLatencyMs already only updates on a successful ReadAllTags
    ' cycle - a failure has no meaningful duration to fold into a
    ' performance average.
    ' -----------------------------------------------------------------

    Public Sub RecordReadSuccess(elapsedMs As Long)

        If InvokeRequired Then
            Invoke(Sub() RecordReadSuccess(elapsedMs))
            Return
        End If

        _readSuccessCount += 1
        _currentReadTimeMs = elapsedMs
        _minReadTimeMs = If(_minReadTimeMs.HasValue, Math.Min(_minReadTimeMs.Value, elapsedMs), elapsedMs)
        _maxReadTimeMs = If(_maxReadTimeMs.HasValue, Math.Max(_maxReadTimeMs.Value, elapsedMs), elapsedMs)
        _readTimeSumMs += elapsedMs
        _readTimeSampleCount += 1

        RefreshReadWritePerformanceDisplay()

    End Sub

    Public Sub RecordReadFailure()

        If InvokeRequired Then
            Invoke(Sub() RecordReadFailure())
            Return
        End If

        _readFailureCount += 1

        RefreshReadWritePerformanceDisplay()

    End Sub

    Public Sub RecordWriteSuccess(elapsedMs As Long)

        If InvokeRequired Then
            Invoke(Sub() RecordWriteSuccess(elapsedMs))
            Return
        End If

        _writeSuccessCount += 1
        _currentWriteTimeMs = elapsedMs
        _minWriteTimeMs = If(_minWriteTimeMs.HasValue, Math.Min(_minWriteTimeMs.Value, elapsedMs), elapsedMs)
        _maxWriteTimeMs = If(_maxWriteTimeMs.HasValue, Math.Max(_maxWriteTimeMs.Value, elapsedMs), elapsedMs)
        _writeTimeSumMs += elapsedMs
        _writeTimeSampleCount += 1

        RefreshReadWritePerformanceDisplay()

    End Sub

    Public Sub RecordWriteFailure()

        If InvokeRequired Then
            Invoke(Sub() RecordWriteFailure())
            Return
        End If

        _writeFailureCount += 1

        RefreshReadWritePerformanceDisplay()

    End Sub

    Private Sub RefreshReadWritePerformanceDisplay()

        Dim totalReads As Integer = _readSuccessCount + _readFailureCount

        lblTotalReadOpsValue.Text = totalReads.ToString()
        lblSuccessfulReadsValue.Text = _readSuccessCount.ToString()
        lblFailedReadsValue.Text = _readFailureCount.ToString()

        lblAvgReadTimeValue.Text =
            If(_readTimeSampleCount > 0,
               $"{Math.Round(_readTimeSumMs / CDbl(_readTimeSampleCount), 1)} ms",
               "--")

        lblMinReadTimeValue.Text = If(_minReadTimeMs.HasValue, $"{_minReadTimeMs.Value} ms", "--")
        lblMaxReadTimeValue.Text = If(_maxReadTimeMs.HasValue, $"{_maxReadTimeMs.Value} ms", "--")
        lblCurrentReadTimeValue.Text = If(_currentReadTimeMs.HasValue, $"{_currentReadTimeMs.Value} ms", "--")

        Dim totalWrites As Integer = _writeSuccessCount + _writeFailureCount

        lblTotalWriteOpsValue.Text = totalWrites.ToString()
        lblSuccessfulWritesValue.Text = _writeSuccessCount.ToString()
        lblFailedWritesValue.Text = _writeFailureCount.ToString()

        lblAvgWriteTimeValue.Text =
            If(_writeTimeSampleCount > 0,
               $"{Math.Round(_writeTimeSumMs / CDbl(_writeTimeSampleCount), 1)} ms",
               "--")

        lblMinWriteTimeValue.Text = If(_minWriteTimeMs.HasValue, $"{_minWriteTimeMs.Value} ms", "--")
        lblMaxWriteTimeValue.Text = If(_maxWriteTimeMs.HasValue, $"{_maxWriteTimeMs.Value} ms", "--")
        lblCurrentWriteTimeValue.Text = If(_currentWriteTimeMs.HasValue, $"{_currentWriteTimeMs.Value} ms", "--")

    End Sub

    Public Sub AlarmRaised()

        If InvokeRequired Then
            Invoke(Sub() AlarmRaised())
            Return
        End If

        UpdateAlarmStatus(True,
                      _plcService.ActiveAlarmCount)

        UpdateHealthStatus()

    End Sub

    Public Sub AlarmCleared()

        If InvokeRequired Then
            Invoke(Sub() AlarmCleared())
            Return
        End If

        UpdateAlarmStatus(
        _plcService.ActiveAlarmCount > 0,
        _plcService.ActiveAlarmCount)

        UpdateHealthStatus()

    End Sub

    Public Sub UpdatePingValue(ping As String)

        If InvokeRequired Then
            Invoke(Sub() UpdatePingValue(ping))
            Return
        End If

        UpdatePing(ping)
        RefreshNetworkQuality()

    End Sub

    Public Sub UpdatePollingInterval(interval As Integer)

        If InvokeRequired Then
            Invoke(Sub() UpdatePollingInterval(interval))
            Return
        End If

        UpdatePolling(interval)

    End Sub

End Class
