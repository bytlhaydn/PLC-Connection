Imports S7.Net
Imports S7.Net.Types
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.Media
Imports System.Diagnostics

Public Class Form1
    Private connectionStartTime As System.DateTime?
    Private connectionLost As Boolean = False

    ' PollingService's own isPolling flag resets as soon as
    ' RaiseEvent PollRequested() returns, which for this Async Sub
    ' subscriber happens the instant Task.Run is dispatched - long before
    ' the actual PLC I/O finishes. So it never actually prevented
    ' overlapping cycles. This flag is set/cleared around the real
    ' background work instead, so a tick that fires while the previous
    ' cycle's PLC I/O is still running is skipped instead of starting a
    ' second concurrent Task.Run.
    Private pollCycleInProgress As Boolean = False

    Private pingCounter As Integer = 0
    Private connectionCounter As Integer = 0
    Private _initialScanCompleted As Boolean = False
    Private currentLogLevel As LogLevel? = Nothing

    ' Caps allLogs/lstLogs so they don't grow unbounded over a
    ' long-running session. Sourced from PLCSettings.MaxLogEntries
    ' (matches LogsControl's own cap); defaults to 1000 until settings load.
    Private maxStoredLogs As Integer = 1000

    Private ReadOnly settingsService As New SettingsService()
    Private ReadOnly plcService As New PLCService()
    Private ReadOnly loggingService As LoggingService = LoggingService.Instance
    Private ReadOnly pollingService As New PollingService()
    Private ReadOnly writeQueueService As New WriteQueueService()
    Private ReadOnly tagRepository As New TagRepository()
    Private ReadOnly allLogs As New List(Of LogEntry)
    Private dashboardPage As DashboardControl
    Private plcMonitorPage As PLCMonitorControl
    Private diagnosticsPage As DiagnosticsControl
    Private alarmPage As AlarmControl
    Private logsPage As LogsControl
    Private tagManagerPage As TagManagerControl
    Private settingsPage As SettingsControl





    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dashboardPage = New DashboardControl()

        plcMonitorPage = New PLCMonitorControl(
    plcService,
    writeQueueService,
    loggingService,
    settingsService,
    pollingService)

        diagnosticsPage = New DiagnosticsControl(
    plcService,
    pollingService,
    loggingService)
        alarmPage = New AlarmControl(plcService, settingsService)

        logsPage = New LogsControl(loggingService, settingsService)

        tagManagerPage = New TagManagerControl(tagRepository)

        settingsPage = New SettingsControl(settingsService, plcService, pollingService, tagRepository)

        AddHandler loggingService.LogGenerated, AddressOf OnLogGenerated
        loggingService.StartNewSession()

        loggingService.LogInfo("Application Started", "Application")

        Dim settings = settingsService.Load()

        lblPollingValue.Text = settings.PollingInterval & " ms"
        pollingService.Interval = settings.PollingInterval
        maxStoredLogs = Math.Max(1, settings.MaxLogEntries)

        txtIP.Text = settings.IpAddress
        txtRack.Text = settings.Rack.ToString()
        txtSlot.Text = settings.Slot.ToString()
        lblPollingValue.Text = settings.PollingInterval.ToString() & " ms"
        AddHandler plcService.AlarmRaised, AddressOf PlcService_AlarmRaised
        AddHandler plcService.AlarmCleared, AddressOf PlcService_AlarmCleared
        AddHandler pollingService.PollRequested, AddressOf PollingService_PollRequested
        AddHandler plcService.Connected, AddressOf PlcService_Connected
        AddHandler plcService.Disconnected, AddressOf PlcService_Disconnected
        AddHandler plcService.TagWritten, AddressOf PlcService_TagWritten
        AddHandler plcService.ReadCompleted, AddressOf PlcService_ReadCompleted
        AddHandler plcService.ErrorOccurred, AddressOf PlcService_ErrorOccurred
        AddHandler pollingService.Started, AddressOf PollingService_Started
        AddHandler pollingService.Stopped, AddressOf PollingService_Stopped
        AddHandler plcService.TagChanged, AddressOf PlcService_TagChanged
        AddHandler plcService.PingUpdated,
           AddressOf PlcService_PingUpdated
        AddHandler plcMonitorPage.ReadFailed, AddressOf PlcMonitorPage_ReadFailed

        cmbLogLevel.Items.Clear()

        cmbLogLevel.Items.Add("All")
        cmbLogLevel.Items.Add(LogLevel.Trace)
        cmbLogLevel.Items.Add(LogLevel.Debug)
        cmbLogLevel.Items.Add(LogLevel.Info)
        cmbLogLevel.Items.Add(LogLevel.Warning)
        cmbLogLevel.Items.Add(LogLevel.Error)
        cmbLogLevel.Items.Add(LogLevel.Critical)

        cmbLogLevel.SelectedIndex = 0


        UpdateConnectionUI(False)

        LoadPage(dashboardPage)

        AutoConnectIfConfigured(settings)

    End Sub

    ' -----------------------------------------------------------------
    ' Auto Connect on Startup
    ' -----------------------------------------------------------------

    Private Async Sub AutoConnectIfConfigured(settings As PLCSettings)

        If Not settings.AutoConnectOnStartup Then
            Return
        End If

        loggingService.LogInfo("Auto Connect on Startup is enabled - attempting connection.", "PLCService")

        Dim cpu As CpuType = PLCService.ParseCpuType(settings.CpuType)
        Dim connected As Boolean = False

        diagnosticsPage.PLCConnecting()

        ' Task.Run so a slow/unreachable PLC at app startup can't stall the
        ' UI before the main window has even finished loading.
        Await Task.Run(
            Sub()
                connected = plcService.Connect(
                    cpu,
                    settings.IpAddress,
                    settings.Rack,
                    settings.Slot,
                    settings.CommunicationTimeoutMs,
                    settings.EnableKeepAlive,
                    reason:=ConnectReason.AutomaticStartup)
            End Sub)

        If connected Then

            UpdateConnectionUI(True)
            connectionStartTime = System.DateTime.Now
            UpdateHealthStatus()

        Else

            ' No MessageBox - a failed auto-connect attempt is expected
            ' behavior (PLC may not be powered on yet) and must not block
            ' the operator with a popup on every app launch.
            loggingService.LogError("Auto Connect on Startup failed.", "PLCService")
            diagnosticsPage.PLCFault("Auto Connect on Startup failed.")

        End If

    End Sub

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        If Not ValidateSettings() Then
            Return
        End If

        Dim settings As New PLCSettings With {
        .IpAddress = txtIP.Text,
        .Rack = Integer.Parse(txtRack.Text),
        .Slot = Integer.Parse(txtSlot.Text),
        .CpuType = "S71200",
        .PollingInterval = Integer.Parse(lblPollingValue.Text.Replace(" ms", ""))
    }

        settingsService.Save(settings)
        loggingService.LogInfo("Settings changed.", "SettingsService")

        ConnectToPLC()

    End Sub


    Private Function ValidateSettings() As Boolean

        If String.IsNullOrWhiteSpace(txtIP.Text) Then
            MessageBox.Show("IP Address cannot be empty.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim ip As Net.IPAddress = Nothing

        If Not Net.IPAddress.TryParse(txtIP.Text, ip) Then
            MessageBox.Show("Invalid IP Address.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim rack As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then
            MessageBox.Show("Rack must be numeric.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        If rack < 0 Then
            MessageBox.Show("Rack cannot be negative.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        Dim slot As Integer

        If Not Integer.TryParse(txtSlot.Text, slot) Then
            MessageBox.Show("Slot must be numeric.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        If slot < 0 Then
            MessageBox.Show("Slot cannot be negative.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        Dim polling As Integer

        If Not Integer.TryParse(lblPollingValue.Text.Replace(" ms", ""), polling) Then
            MessageBox.Show("Polling Interval is invalid.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            Return False
        End If

        If polling < 100 OrElse polling > 60000 Then
            MessageBox.Show("Polling Interval must be between 100 and 60000 ms.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            Return False
        End If

        Return True

    End Function

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click

        DisconnectFromPLC()

    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        loggingService.LogInfo("Application Closed", "Application")
        DisconnectFromPLC(showMessage:=False, askConfirmation:=False)

    End Sub

    Private Sub ConnectToPLC()

        If plcService.IsConnected Then

            MessageBox.Show("PLC already connected.")
            Return

        End If

        If String.IsNullOrWhiteSpace(txtIP.Text) Then

            MessageBox.Show("Please enter an IP Address.")
            txtIP.Focus()
            Return

        End If

        Dim rack As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then

            MessageBox.Show("Rack must be a valid number.")
            txtRack.Focus()
            Return

        End If

        Dim slot As Integer

        If Not Integer.TryParse(txtSlot.Text, slot) Then

            MessageBox.Show("Slot must be a valid number.")
            txtSlot.Focus()
            Return

        End If



        Dim currentSettings As PLCSettings = settingsService.Load()
        Dim cpu As CpuType = PLCService.ParseCpuType(currentSettings.CpuType)

        diagnosticsPage.PLCConnecting()

        Dim connected As Boolean =
        plcService.Connect(cpu,
                           txtIP.Text.Trim(),
                           rack,
                           slot,
                           currentSettings.CommunicationTimeoutMs,
                           currentSettings.EnableKeepAlive,
                           reason:=ConnectReason.Manual)

        If connected Then

            UpdateConnectionUI(True)

            connectionStartTime = System.DateTime.Now
            pollingService.Start()

            UpdateHealthStatus()

            MessageBox.Show("PLC connected successfully.")

        Else

            UpdateConnectionUI(False)
            loggingService.LogError("PLC connection failed.", "PLCService")
            diagnosticsPage.PLCFault("PLC connection failed.")
            MessageBox.Show("PLC connection failed.")

        End If

    End Sub


    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True,
                                   Optional askConfirmation As Boolean = True)

        Try

            If plcService.IsConnected Then

                If askConfirmation AndAlso settingsService.Load().ConfirmBeforeDisconnect Then

                    Dim confirm As DialogResult = MessageBox.Show(
                        "Disconnect from the PLC?",
                        "Confirm Disconnect",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)

                    If confirm = DialogResult.No Then
                        Return
                    End If

                End If

                pollingService.Stop()
                plcService.Disconnect()
                connectionStartTime = Nothing
                lblConnectionTimeValue.Text = "00:00:00"

            End If

            UpdateConnectionUI(False)



            If showMessage Then
                MessageBox.Show("PLC connection has been disconnected.")
            End If

        Catch ex As Exception

            loggingService.LogException(ex, "PLCService")
            MessageBox.Show(ex.Message)

        End Try
        UpdateHealthStatus()


    End Sub

    Private Sub UpdateConnectionUI(isConnected As Boolean)

        If isConnected Then

            lblStatus.Text = "PLC Connected"
            lblStatus.ForeColor = Color.ForestGreen

            btnConnect.Enabled = False
            btnDisconnect.Enabled = True
            btnRead.Enabled = True
            btnWrite.Enabled = True

        Else

            lblStatus.Text = "PLC Disconnected"
            lblStatus.ForeColor = Color.Red

            btnConnect.Enabled = True
            btnDisconnect.Enabled = False
            btnRead.Enabled = False
            btnWrite.Enabled = False

        End If

    End Sub





    Private Sub ReadPLCData()

        Try

            ExecuteReadTask()
            ExecuteAlarmTask()
            ExecuteUiUpdateTask()

            ' A successful read produces no log entry - only the recovery
            ' from a prior failure is newsworthy.
            If connectionLost Then

                loggingService.LogInfo("Connection restored.", "PLCService")
                connectionLost = False

                ' IsConnected never actually dropped for this to have been a
                ' transient read glitch (otherwise the polling guard would
                ' have routed through AttemptAutomaticReconnect instead), so
                ' just move the indicator back to Connected without
                ' resetting the connection duration timer.
                diagnosticsPage.PLCCommunicationRestored()

            End If

        Catch ex As Exception

            ' Only log the transition into a failed state, not every
            ' failed cycle while the connection stays down. No MessageBox
            ' here: ReadPLCData() runs on a background thread during every
            ' polling cycle, and a modal dialog with no owner, popped from
            ' a ThreadPool thread once per failed cycle, is exactly what
            ' was stacking up dozens of unowned dialogs and making the
            ' whole app look hung whenever the PLC connection dropped. The
            ' Connection Lost/Restored log entries already communicate
            ' this via the Logs page and the health indicator.
            If Not connectionLost Then

                loggingService.LogError($"Connection lost: {ex.Message}", "PLCService")
                connectionLost = True
                diagnosticsPage.PLCFault($"Connection lost: {ex.Message}")

            End If

            diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=False)
            diagnosticsPage.RecordReadFailure()

        End Try

    End Sub

    Private Sub ExecuteReadTask()

        plcService.ReadAllTags(PLCTags.All)

    End Sub

    Private Sub ExecuteAlarmTask()

        plcService.alarmService.CheckForAlarms(PLCTags.All)

    End Sub

    Private Sub ExecuteUiUpdateTask()

        ReadIntegers()
        ReadBooleans()
        ReadStrings()

        lblLastReadValue.Text =
        System.DateTime.Now.ToString("HH:mm:ss")

        '--------------------------
        ' Ping Scheduler
        '--------------------------
        pingCounter += 1

        If pingCounter >= 10 Then

            UpdatePing()

            pingCounter = 0

        End If

        '--------------------------
        ' Connection Time Scheduler
        '--------------------------
        connectionCounter += 1

        If connectionCounter >= 1 Then

            If connectionStartTime.HasValue Then

                Dim elapsed As TimeSpan =
            System.DateTime.Now - connectionStartTime.Value

                lblConnectionTimeValue.Text =
            elapsed.ToString("hh\:mm\:ss")

            End If

            connectionCounter = 0

        End If

    End Sub



    Private Sub ReadIntegers()

        Dim hatNo As Short = CShort(PLCTags.HatNo.Value)
        lblHatNoValue.Text = hatNo.ToString()

        Dim istNo As Short = CShort(PLCTags.IstNo.Value)
        lblIstNoValue.Text = istNo.ToString()

        Dim pcBaslangicIstNo As Short =
    CShort(PLCTags.PCBaslangicIstNo.Value)
        lblPC_Baslangic_IstNoValue.Text = pcBaslangicIstNo.ToString()

    End Sub

    Private Sub ReadBooleans()

        Dim isEmri As Boolean = CBool(PLCTags.IsEmri.Value)
        lblIsEmriValue.Text = If(isEmri, "ON", "OFF")

        Dim rfidVar As Boolean = CBool(PLCTags.RfidVar.Value)
        lblRdifvarValue.Text = If(rfidVar, "YES", "NO")

        Dim harici As Boolean = CBool(PLCTags.Harici.Value)
        lblHariciValue.Text = If(harici, "YES", "NO")

        Dim paletVar As Boolean = CBool(PLCTags.PaletVar.Value)
        lblPaletVarValue.Text = If(paletVar, "YES", "NO")

        Dim otoCalismaIzni As Boolean = CBool(PLCTags.OtoCalismaIzni.Value)
        lblOtoCalismaİzniValue.Text = If(otoCalismaIzni, "YES", "NO")

    End Sub

    Private Sub ReadStrings()

        Dim seriNo As String = CStr(PLCTags.SeriNo.Value)
        lblSerinoValue.Text = seriNo

        Dim tipKodu As String = CStr(PLCTags.TipKodu.Value)
        lblTipkoduValue.Text = tipKodu

    End Sub














    Private Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        If Not plcService.IsConnected Then

            MessageBox.Show("PLC is not connected.")
            Return

        End If

        If String.IsNullOrWhiteSpace(txtWriteValue.Text) Then

            MessageBox.Show("Please enter a value.")
            Return

        End If

        Try

            Select Case cmbWriteVariable.Text

                Case "HatNo"

                    If Not WriteInteger(PLCTags.HatNo,
                        txtWriteValue.Text,
                        "Invalid HatNo value.") Then
                        Return
                    End If

                Case "IstNo"

                    If Not WriteInteger(PLCTags.IstNo,
                        txtWriteValue.Text,
                        "Invalid IstNo value.") Then
                        Return
                    End If

                Case "PC_Baslangic_IstNo"

                    If Not WriteInteger(PLCTags.PCBaslangicIstNo,
                        txtWriteValue.Text,
                        "Invalid PC_Baslangic_IstNo value.") Then
                        Return
                    End If

                Case "IsEmri"

                    If Not WriteBoolean(PLCTags.IsEmri,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "RfidVar"

                    If Not WriteBoolean(PLCTags.RfidVar,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "Harici"

                    If Not WriteBoolean(PLCTags.Harici,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "OtoCalismaIzni"

                    If Not WriteBoolean(PLCTags.OtoCalismaIzni,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "PaletVar"

                    If Not WriteBoolean(PLCTags.PaletVar,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "Seri_No"

                    Dim seriNoValue As String = txtWriteValue.Text.Trim()

                    If String.IsNullOrWhiteSpace(seriNoValue) Then
                        MessageBox.Show("Please enter a serial number.")
                        Return
                    End If

                    WriteString(PLCTags.SeriNo,
                seriNoValue)

                Case "Tip_Kodu"

                    Dim tipKoduValue As String = txtWriteValue.Text.Trim()

                    If String.IsNullOrWhiteSpace(tipKoduValue) Then
                        MessageBox.Show("Please enter a type code.")
                        Return
                    End If

                    WriteString(PLCTags.TipKodu,
                tipKoduValue)

                Case Else

                    MessageBox.Show("Please select a variable.")
                    Return

            End Select

            MessageBox.Show("Write successful.")

            ReadPLCData()

        Catch ex As Exception

            loggingService.LogException(ex, "PLCService")
            diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=True)

            MessageBox.Show("Write Error : " & ex.Message)

        End Try
    End Sub


    Private Function WriteInteger(tag As PLCTag,
                              text As String,
                              errorMessage As String) As Boolean

        Dim value As Short

        If Not Short.TryParse(text, value) Then
            MessageBox.Show(errorMessage)
            Return False
        End If

        EnqueueWrite(tag, value)



        Return True

    End Function


    Private Function WriteBoolean(tag As PLCTag,
                              text As String,
                              errorMessage As String) As Boolean

        Dim parsedValue As Boolean? = ParseBooleanValue(text)

        If Not parsedValue.HasValue Then
            MessageBox.Show(errorMessage)
            Return False
        End If

        EnqueueWrite(tag, parsedValue.Value)



        Return True

    End Function


    Private Sub WriteString(tag As PLCTag,
                        value As String)

        EnqueueWrite(tag, value)



    End Sub


    Private Function ParseBooleanValue(text As String) As Boolean?

        Select Case text.Trim().ToUpper()

            Case "ON", "1", "TRUE", "YES"
                Return True

            Case "OFF", "0", "FALSE", "NO"
                Return False

            Case Else
                Return Nothing

        End Select

    End Function

    Private Sub EnqueueWrite(tag As PLCTag, value As Object)

        Dim request As New WriteRequest(tag, value)

        writeQueueService.Enqueue(request)
        loggingService.LogInfo(
    $"Write queued : {tag.Name} = {value}", "WriteQueueService")

        ' Request an immediate poll so the queued write will be processed
        pollingService.RequestImmediatePoll()

    End Sub



    ' Private Sub plcTimer_Tick(sender As Object, e As EventArgs) Handles plcTimer.Tick

    ' If Not plcService.IsConnected Then
    'Return
    '  End If

    '   ReadPLCData()

    ' End Sub


    Private Async Sub UpdatePing()

        ' Ping.Send() blocks for up to 1000ms; SendPingAsync keeps whichever
        ' thread called this (UI thread on the very first read after
        ' Connect) from stalling.

        Try

            Dim ip As String = txtIP.Text.Trim()

            Using ping As New Ping()

                Dim reply = Await ping.SendPingAsync(ip, 1000)

                If reply.Status = IPStatus.Success Then

                    lblPingValue.Text = reply.RoundtripTime & " ms"

                Else

                    lblPingValue.Text = "Timeout"

                End If

            End Using

        Catch

            lblPingValue.Text = "Error"

        End Try

    End Sub




    Private Sub OnLogGenerated(entry As LogEntry)

        If InvokeRequired Then
            Invoke(Sub() OnLogGenerated(entry))
            Return
        End If

        allLogs.Add(entry)

        If allLogs.Count > maxStoredLogs Then
            allLogs.RemoveAt(0)
        End If

        ' Append just the new entry instead of clearing and rebuilding the
        ' whole ListBox (RefreshLogList did that on every single log event,
        ' which is O(allLogs.Count) and got slower the longer the app ran).
        ' A full rebuild is still used - and still cheap, now that allLogs
        ' is bounded - when the level filter changes; see
        ' cmbLogLevel_SelectedIndexChanged.
        If Not currentLogLevel.HasValue OrElse entry.Severity = currentLogLevel.Value Then

            lstLogs.Items.Add(
                $"{entry.Time:HH:mm:ss.fff} [{entry.Severity}] {entry.Message}")

            If lstLogs.Items.Count > maxStoredLogs Then
                lstLogs.Items.RemoveAt(0)
            End If

            lstLogs.TopIndex = lstLogs.Items.Count - 1

        End If

    End Sub




    Private Async Sub PollingService_PollRequested()

        If pollCycleInProgress Then
            Return
        End If

        pollCycleInProgress = True

        Try

            Await Task.Run(
            Sub()

                If Not plcService.IsConnected Then
                    AttemptAutomaticReconnect()
                    Return
                End If

                Dim hasPendingWrite As Boolean = writeQueueService.HasItems

                If hasPendingWrite Then

                    ' Times only the existing queued-write execution below -
                    ' the one place a queued write is actually sent to the
                    ' PLC, regardless of which page enqueued it. No extra
                    ' write, no new timer.
                    Dim writeStopwatch As Stopwatch = Stopwatch.StartNew()

                    Try

                        loggingService.LogInfo("Write started.", "PLCService")
                        plcService.ProcessWriteQueue(writeQueueService)
                        loggingService.LogInfo("Write completed.", "PLCService")

                        writeStopwatch.Stop()
                        diagnosticsPage.RecordWriteSuccess(writeStopwatch.ElapsedMilliseconds)

                    Catch ex As Exception

                        writeStopwatch.Stop()
                        loggingService.LogError($"Write failed: {ex.Message}", "PLCService")
                        diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=True)
                        diagnosticsPage.RecordWriteFailure()

                    End Try

                End If

                ReadPLCData()

            End Sub)

        Catch ex As Exception

            loggingService.LogException(ex, "PollingService")

        Finally

            pollCycleInProgress = False

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Reconnect Automatically - runs on the polling background thread
    ' (already inside Task.Run), so the attempt/delay loop below never
    ' touches the UI thread. pollCycleInProgress stays True for the whole
    ' sequence, so ticks that fire while reconnecting are simply skipped
    ' rather than starting an overlapping attempt.
    ' -----------------------------------------------------------------

    Private Sub AttemptAutomaticReconnect()

        Dim settings As PLCSettings = settingsService.Load()

        If Not settings.ReconnectAutomatically Then
            Return
        End If

        loggingService.LogWarning("Attempting automatic reconnect...", "PLCService")
        diagnosticsPage.PLCReconnecting()

        Dim cpu As CpuType = PLCService.ParseCpuType(settings.CpuType)
        Dim attempt As Integer = 0
        Dim connected As Boolean = False

        While attempt < settings.MaxReconnectAttempts AndAlso Not connected

            attempt += 1

            connected = plcService.Connect(
                cpu,
                settings.IpAddress,
                settings.Rack,
                settings.Slot,
                settings.CommunicationTimeoutMs,
                settings.EnableKeepAlive,
                reason:=ConnectReason.AutomaticReconnect)

            If Not connected AndAlso attempt < settings.MaxReconnectAttempts Then
                Threading.Thread.Sleep(settings.ReconnectDelaySeconds * 1000)
            End If

        End While

        If connected Then

            loggingService.LogInfo("Connection restored.", "PLCService")
            connectionLost = False

        Else

            Dim failureReason As String =
                $"Automatic reconnect failed after {settings.MaxReconnectAttempts} attempt(s)."

            loggingService.LogError(failureReason, "PLCService")
            diagnosticsPage.PLCFault(failureReason)
            diagnosticsPage.RecordCommunicationError(CommErrorType.ReconnectFailed, failureReason)

        End If

    End Sub

    Private Sub PlcService_Connected()

        loggingService.LogInfo("PLC connected.", "PLCService")

        pollingService.Start()
        ReadPLCData()

        diagnosticsPage.PLCConnected()
        diagnosticsPage.RecordConnectionSuccess(plcService.LastConnectReason)

    End Sub

    Private Sub PlcService_Disconnected()

        loggingService.LogInfo("PLC disconnected.", "PLCService")

        diagnosticsPage.PLCDisconnected()

    End Sub
    Private Sub PlcService_PingUpdated(ping As String)

        diagnosticsPage.UpdatePingValue(ping)

    End Sub

    Private Sub PlcService_TagWritten(tag As PLCTag)

        ' Per-tag detail is development-only noise now that "Write Started" /
        ' "Write Completed" already cover the write operation itself.
        diagnosticsPage.PLCTagWritten()

    End Sub

    Private Sub PlcService_ReadCompleted()

        diagnosticsPage.PLCReadCompleted()

    End Sub

    Private Sub PlcService_ErrorOccurred(message As String)

        loggingService.LogError(message, "PLCService")

        ' PLCService.ErrorOccurred fires for every failed Connect() attempt
        ' regardless of which page initiated it (Form1's own Connect button
        ' or PLCMonitorControl's), so this is the one place that needs to
        ' catch PLCMonitorControl's connect failures for the indicator too,
        ' without giving that page its own DiagnosticsControl reference.
        diagnosticsPage.PLCFault(message)

        ' Same reasoning applies to the Communication Errors panel: this is
        ' the one place that sees every failed Connect() attempt (manual,
        ' auto-startup, or a single attempt inside the reconnect loop),
        ' regardless of which page or sequence triggered it.
        diagnosticsPage.RecordCommunicationError(CommErrorType.ConnectionLost, message)

    End Sub

    ' PLCMonitorControl's Read button runs its own independent read pipeline
    ' (not Form1's polling-cycle ReadPLCData), so it cannot reach
    ' RecordCommunicationError on its own without a DiagnosticsControl
    ' reference. It already logs and shows the error itself; this handler
    ' only adds the Communication Errors panel reporting, exactly once per
    ' real failed read, via the same RecordCommunicationError used by
    ' Form1's own read cycle.
    Private Sub PlcMonitorPage_ReadFailed(ex As Exception)

        diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=False)
        diagnosticsPage.RecordReadFailure()

    End Sub

    Private Sub PollingService_Started()

        loggingService.LogInfo("Polling started.", "PollingService")
        diagnosticsPage.PollingStarted()

    End Sub

    Private Sub PollingService_Stopped()

        loggingService.LogInfo("Polling stopped.", "PollingService")
        diagnosticsPage.PollingStopped()

    End Sub

    Private Sub cmbLogLevel_SelectedIndexChanged(
    sender As Object,
    e As EventArgs) _
    Handles cmbLogLevel.SelectedIndexChanged

        If cmbLogLevel.SelectedItem.ToString() = "All" Then

            currentLogLevel = Nothing

        Else

            currentLogLevel =
            CType(cmbLogLevel.SelectedItem, LogLevel)

        End If

        RefreshLogList()

    End Sub


    Private Sub RefreshLogList()

        lstLogs.Items.Clear()

        For Each log In allLogs

            If currentLogLevel.HasValue Then

                If log.Severity <> currentLogLevel.Value Then
                    Continue For
                End If

            End If

            lstLogs.Items.Add(
                $"{log.Time:HH:mm:ss.fff} [{log.Severity}] {log.Message}")

        Next

        If lstLogs.Items.Count > 0 Then
            lstLogs.TopIndex = lstLogs.Items.Count - 1
        End If

    End Sub


    Private Sub PlcService_TagChanged(change As TagChange)

        If InvokeRequired Then
            Invoke(Sub() PlcService_TagChanged(change))
            Return
        End If

        dgvTagHistory.Rows.Insert(
            0,
            change.Time.ToString("HH:mm:ss"),
            change.TagName,
            change.OldValue,
            change.NewValue
        )

        If dgvTagHistory.Rows.Count > 100 Then
            dgvTagHistory.Rows.RemoveAt(dgvTagHistory.Rows.Count - 1)
        End If

    End Sub




    Private Sub UpdateHealthStatus()

        If Not plcService.IsConnected Then

            lblHealthStatus.Text = "Critical"
            lblHealthStatus.ForeColor = Color.Red
            Return

        End If

        If plcService.ActiveAlarmCount > 0 Then

            lblHealthStatus.Text = "Warning"
            lblHealthStatus.ForeColor = Color.DarkOrange
            Return

        End If

        lblHealthStatus.Text = "Healthy"
        lblHealthStatus.ForeColor = Color.Green

    End Sub



    Private Sub PlcService_AlarmRaised(alarm As PLCAlarm)

        Dim oldValue As String =
            If(alarm.OldValue Is Nothing, "(null)", alarm.OldValue.ToString())

        Dim newValue As String =
            If(alarm.NewValue Is Nothing, "(null)", alarm.NewValue.ToString())

        loggingService.LogWarning(
            $"Alarm raised: {alarm.Message}", "AlarmService")

        dgvAlarms.Rows.Insert(
            0,
            alarm.Time.ToString("HH:mm:ss"),
            alarm.Severity.ToString(),
            alarm.TagName,
            oldValue,
            newValue)

        Dim row As DataGridViewRow = dgvAlarms.Rows(0)

        Select Case alarm.Severity
            Case AlarmSeverity.Info
                row.DefaultCellStyle.BackColor = Color.LightGreen

            Case AlarmSeverity.Warning
                row.DefaultCellStyle.BackColor = Color.Khaki

            Case AlarmSeverity.Error
                row.DefaultCellStyle.BackColor = Color.LightCoral
        End Select

        lblAlarmStatus.Text = "Alarm Status : ACTIVE"
        lblAlarmStatus.ForeColor = Color.Red
        SystemSounds.Exclamation.Play()

        lblActiveAlarmCount.Text = $"Active Alarms : {plcService.ActiveAlarmCount}"

        UpdateHealthStatus()
        diagnosticsPage.AlarmRaised()
    End Sub


    Private Sub PlcService_AlarmCleared(alarm As PLCAlarm)

        loggingService.LogInfo(
            $"Alarm cleared: {alarm.Message}", "AlarmService")

        For Each row As DataGridViewRow In dgvAlarms.Rows

            If row.IsNewRow Then Continue For

            If row.Cells(2).Value IsNot Nothing AndAlso
               row.Cells(2).Value.ToString() = alarm.TagName Then

                dgvAlarms.Rows.Remove(row)
                Exit For

            End If

        Next

        lblActiveAlarmCount.Text = $"Active Alarms : {plcService.ActiveAlarmCount}"

        If dgvAlarms.Rows.Count = 0 Then

            lblAlarmStatus.Text = "Alarm Status : NORMAL"
            lblAlarmStatus.ForeColor = Color.Green

        End If

        UpdateHealthStatus()

        diagnosticsPage.AlarmCleared()
    End Sub


    Private Sub LoadPage(page As UserControl)

        If pnlContent.Controls.Contains(page) Then
            Return
        End If

        pnlContent.SuspendLayout()

        pnlContent.Controls.Clear()

        page.Dock = DockStyle.Fill

        pnlContent.Controls.Add(page)

        pnlContent.ResumeLayout()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click

        LoadPage(dashboardPage)

    End Sub

    Private Sub btnPLCMonitor_Click(sender As Object, e As EventArgs) Handles btnPLCMonitor.Click

        LoadPage(plcMonitorPage)

    End Sub

    Private Sub btnDiagnostics_Click(sender As Object, e As EventArgs) Handles btnDiagnostics.Click

        LoadPage(diagnosticsPage)

    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click

        LoadPage(settingsPage)

    End Sub

    Private Sub btnAlarms_Click(sender As Object, e As EventArgs) Handles btnAlarms.Click

        LoadPage(alarmPage)

    End Sub

    Private Sub btnLogs_Click(sender As Object, e As EventArgs) Handles btnLogs.Click

        LoadPage(logsPage)

    End Sub

    Private Sub btnTagManager_Click(sender As Object, e As EventArgs) Handles btnTagManager.Click

        LoadPage(tagManagerPage)

    End Sub
End Class




