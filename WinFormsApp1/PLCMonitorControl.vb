Imports S7.Net

Public Class PLCMonitorControl

    ' PLCMonitorControl deliberately has no reference to DiagnosticsControl
    ' (see Form1.PlcService_ErrorOccurred for the same reasoning applied to
    ' PLCService's own events). This event is the same kind of bridge, just
    ' for this page's own independent Read button/pipeline: Form1 subscribes
    ' to it and forwards the exception to DiagnosticsControl.RecordCommunicationError.
    Public Event ReadFailed(ex As Exception)

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _writeQueueService As WriteQueueService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _settingsService As SettingsService
    Private ReadOnly _pollingService As PollingService

    Private _connectionLost As Boolean = False

    Public Sub New(
    plcService As PLCService,
    writeQueueService As WriteQueueService,
    loggingService As LoggingService,
    settingsService As SettingsService,
    pollingService As PollingService)

        InitializeComponent()

        _plcService = plcService
        _writeQueueService = writeQueueService
        _loggingService = loggingService
        _settingsService = settingsService
        _pollingService = pollingService

    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click

        If Not _plcService.IsConnected Then

            MessageBox.Show("PLC is not connected.")
            Return

        End If

        ReadPLCData()

    End Sub


    Private Sub ExecuteReadTask()

        _plcService.ReadAllTags(PLCTags.All)

    End Sub


    Private Sub ExecuteAlarmTask()

        _plcService.alarmService.CheckForAlarms(PLCTags.All)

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

    Private Sub ExecuteUiUpdateTask()

        ReadIntegers()
        ReadBooleans()
        ReadStrings()

    End Sub

    Private Sub ReadPLCData()

        Try

            ExecuteReadTask()
            ExecuteAlarmTask()
            ExecuteUiUpdateTask()

            If _connectionLost Then

                _loggingService.LogInfo("Connection restored.", "PLCService")
                _connectionLost = False

            End If

        Catch ex As Exception

            If Not _connectionLost Then

                _loggingService.LogError($"Connection lost: {ex.Message}", "PLCService")
                _connectionLost = True

            End If

            MessageBox.Show("Read Error : " & ex.Message)

            RaiseEvent ReadFailed(ex)

        End Try

    End Sub


    Private Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        If Not _plcService.IsConnected Then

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

                    If Not WriteInteger(
                    PLCTags.HatNo,
                    txtWriteValue.Text,
                    "Invalid HatNo value.") Then
                        Return
                    End If

                Case "IstNo"

                    If Not WriteInteger(
                    PLCTags.IstNo,
                    txtWriteValue.Text,
                    "Invalid IstNo value.") Then
                        Return
                    End If

                Case "PC_Baslangic_IstNo"

                    If Not WriteInteger(
                    PLCTags.PCBaslangicIstNo,
                    txtWriteValue.Text,
                    "Invalid PC_Baslangic_IstNo value.") Then
                        Return
                    End If

                Case "IsEmri"

                    If Not WriteBoolean(
                    PLCTags.IsEmri,
                    txtWriteValue.Text,
                    "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "RfidVar"

                    If Not WriteBoolean(
                    PLCTags.RfidVar,
                    txtWriteValue.Text,
                    "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "Harici"

                    If Not WriteBoolean(
                    PLCTags.Harici,
                    txtWriteValue.Text,
                    "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "OtoCalismaIzni"

                    If Not WriteBoolean(
                    PLCTags.OtoCalismaIzni,
                    txtWriteValue.Text,
                    "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "PaletVar"

                    If Not WriteBoolean(
                    PLCTags.PaletVar,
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

                    WriteString(PLCTags.SeriNo, seriNoValue)

                Case "Tip_Kodu"

                    Dim tipKoduValue As String = txtWriteValue.Text.Trim()

                    If String.IsNullOrWhiteSpace(tipKoduValue) Then
                        MessageBox.Show("Please enter a type code.")
                        Return
                    End If

                    WriteString(PLCTags.TipKodu, tipKoduValue)

                Case Else

                    MessageBox.Show("Please select a variable.")
                    Return

            End Select

            MessageBox.Show("Write successful.")

            ReadPLCData()

        Catch ex As Exception

            _loggingService.LogException(ex, "PLCService")

            MessageBox.Show("Write Error : " & ex.Message)

        End Try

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

        _writeQueueService.Enqueue(request)

        ' Request the polling pipeline to process the queued write
        _pollingService.RequestImmediatePoll()

        _loggingService.LogInfo(
            $"Write queued : {tag.Name} = {value}", "WriteQueueService")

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



    Private Sub UpdateConnectionButtons(isConnected As Boolean)

        btnConnect.Enabled = Not isConnected
        btnDisconnect.Enabled = isConnected
        btnRead.Enabled = isConnected
        btnWrite.Enabled = isConnected

    End Sub

    Private Sub ConnectToPLC()

        If _plcService.IsConnected Then

            MessageBox.Show("PLC already connected.")
            Return

        End If

        Dim rack As Integer = Integer.Parse(txtRack.Text)
        Dim slot As Integer = Integer.Parse(txtSlot.Text)

        Dim currentSettings As PLCSettings = _settingsService.Load()
        Dim cpu As CpuType = PLCService.ParseCpuType(currentSettings.CpuType)

        Dim connected As Boolean =
        _plcService.Connect(
            cpu,
            txtIP.Text.Trim(),
            rack,
            slot,
            currentSettings.CommunicationTimeoutMs,
            currentSettings.EnableKeepAlive)

        If connected Then

            UpdateConnectionButtons(True)

            ReadPLCData()

            MessageBox.Show("PLC connected successfully.")

        Else

            UpdateConnectionButtons(False)

            _loggingService.LogError("PLC connection failed.", "PLCService")

            MessageBox.Show("PLC connection failed.")

        End If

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

        Return True

    End Function


    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        If Not ValidateSettings() Then
            Return
        End If

        Dim currentSettings = _settingsService.Load()

        Dim settings As New PLCSettings With {
    .IpAddress = txtIP.Text,
    .Rack = Integer.Parse(txtRack.Text),
    .Slot = Integer.Parse(txtSlot.Text),
    .CpuType = "S71200",
    .PollingInterval = currentSettings.PollingInterval
}

        _settingsService.Save(settings)
        _loggingService.LogInfo("Settings changed.", "SettingsService")

        ConnectToPLC()

    End Sub


    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True)

        Try

            If _plcService.IsConnected Then

                If _settingsService.Load().ConfirmBeforeDisconnect Then

                    Dim confirm As DialogResult = MessageBox.Show(
                        "Disconnect from the PLC?",
                        "Confirm Disconnect",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)

                    If confirm = DialogResult.No Then
                        Return
                    End If

                End If

                _pollingService.Stop()
                _plcService.Disconnect()

            End If

            UpdateConnectionButtons(False)

            If showMessage Then
                MessageBox.Show("PLC connection has been disconnected.")
            End If

        Catch ex As Exception

            _loggingService.LogException(ex, "PLCService")
            MessageBox.Show(ex.Message)

        End Try

    End Sub


    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click

        DisconnectFromPLC()

    End Sub




End Class
