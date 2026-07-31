Imports S7.Net
Imports S7.Net.Types
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.Media

Public Class Form1
    Private connectionStartTime As System.DateTime?
    Private pingCounter As Integer = 0
    Private connectionCounter As Integer = 0
    Private _initialScanCompleted As Boolean = False
    Private currentLogLevel As LogLevel? = Nothing
    Private ReadOnly settingsService As New SettingsService()
    Private ReadOnly plcService As New PLCService()
    Private ReadOnly alarms As New List(Of PLCAlarm)
    Private ReadOnly loggingService As LoggingService = LoggingService.Instance
    Private ReadOnly pollingService As New PollingService()
    Private ReadOnly writeQueueService As New WriteQueueService()
    Private ReadOnly allLogs As New List(Of LogEntry)
    Private dashboardPage As DashboardControl
    Private plcMonitorPage As PLCMonitorControl
    Private diagnosticsPage As DiagnosticsControl
    Private alarmPage As AlarmControl
    Private logsPage As LogsControl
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
        alarmPage = New AlarmControl(plcService)

        logsPage = New LogsControl()

        settingsPage = New SettingsControl()

        AddHandler loggingService.LogGenerated, AddressOf OnLogGenerated
        loggingService.StartNewSession()

        loggingService.LogInfo("Application Started")

        Dim settings = settingsService.Load()

        lblPollingValue.Text = settings.PollingInterval & " ms"
        pollingService.Interval = settings.PollingInterval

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
        loggingService.LogInfo("Application Closing")
        DisconnectFromPLC(False)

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



        Dim cpu As CpuType = CpuType.S71200

        Dim connected As Boolean =
        plcService.Connect(cpu,
                           txtIP.Text.Trim(),
                           rack,
                           slot)

        If connected Then

            UpdateConnectionUI(True)

            connectionStartTime = System.DateTime.Now
            pollingService.Start()

            UpdateHealthStatus()

            MessageBox.Show("PLC connected successfully.")

        Else

            UpdateConnectionUI(False)
            loggingService.LogError("PLC Connection Failed")
            MessageBox.Show("PLC connection failed.")

        End If

    End Sub


    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True)

        Try

            If plcService.IsConnected Then

                plcService.Disconnect()
                connectionStartTime = Nothing
                lblConnectionTimeValue.Text = "00:00:00"
                pollingService.Stop()


            End If

            UpdateConnectionUI(False)



            If showMessage Then
                MessageBox.Show("PLC connection has been disconnected.")
            End If

        Catch ex As Exception

            loggingService.LogException(ex)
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

        Catch ex As Exception

            loggingService.LogException(ex)

            MessageBox.Show("Read Error : " & ex.Message)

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

            loggingService.LogException(ex)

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
    $"WRITE QUEUED : {tag.Name} = {value}")

        ' Request an immediate poll so the queued write will be processed
        pollingService.RequestImmediatePoll()

    End Sub



    ' Private Sub plcTimer_Tick(sender As Object, e As EventArgs) Handles plcTimer.Tick

    ' If Not plcService.IsConnected Then
    'Return
    '  End If

    '   ReadPLCData()

    ' End Sub


    Private Sub UpdatePing()

        Try

            Using ping As New Ping()

                Dim reply = ping.Send(txtIP.Text.Trim(), 1000)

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

        RefreshLogList()

    End Sub




    Private Async Sub PollingService_PollRequested()

        Try

            Await Task.Run(
            Sub()

                plcService.ProcessWriteQueue(writeQueueService)

                ReadPLCData()

            End Sub)

        Catch ex As Exception

            loggingService.LogException(ex)

        End Try

    End Sub

    Private Sub PlcService_Connected()

        loggingService.LogInfo("PLC Connected")

        pollingService.Start()
        ReadPLCData()

        diagnosticsPage.PLCConnected()

    End Sub

    Private Sub PlcService_Disconnected()

        loggingService.LogInfo("PLC Disconnected")

        diagnosticsPage.PLCDisconnected()

    End Sub
    Private Sub PlcService_PingUpdated(ping As String)

        diagnosticsPage.UpdatePingValue(ping)

    End Sub

    Private Sub PlcService_TagWritten(tag As PLCTag)

        loggingService.LogDebug(
        $"Tag Written : {tag.Name}")

    End Sub

    Private Sub PlcService_ReadCompleted()

        diagnosticsPage.PLCReadCompleted()

    End Sub

    Private Sub PlcService_ErrorOccurred(message As String)

        loggingService.LogError(message)

    End Sub

    Private Sub PollingService_Started()

        loggingService.LogInfo("Polling Started")

    End Sub

    Private Sub PollingService_Stopped()

        loggingService.LogInfo("Polling Stopped")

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

        alarms.Add(alarm)

        Dim oldValue As String =
            If(alarm.OldValue Is Nothing, "(null)", alarm.OldValue.ToString())

        Dim newValue As String =
            If(alarm.NewValue Is Nothing, "(null)", alarm.NewValue.ToString())

        loggingService.LogWarning(
            $"ALARM : {alarm.TagName} changed from {oldValue} to {newValue}")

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
            $"ALARM CLEARED : {alarm.TagName}")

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
End Class




