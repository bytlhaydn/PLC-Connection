Imports S7.Net

Public Class SettingsControl

    Private ReadOnly _settingsService As SettingsService
    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService

    ' Sprint 13.7: needed only so the temporary "Import from TIA" button
    ' can call TIAProjectService.ImportDataBlockMembers(repository) - this
    ' control never reads or writes tags any other way.
    Private ReadOnly _tagRepository As TagRepository

    ' Temporary diagnostic-only field (Sprint 13.1/13.2) backing the Test
    ' TIA Connection / Open TIA Project / Close Project buttons. One
    ' instance for this control's lifetime, so a project opened via one
    ' button click stays open for a later "Close Project" click - unlike
    ' Sprint 13.1's original short-lived Using-scoped instance, this one
    ' must persist across separate button clicks.
    Private ReadOnly _tiaProjectService As New TIAProjectService()

    Private _loadedSettings As PLCSettings

    Public Sub New(
        settingsService As SettingsService,
        plcService As PLCService,
        pollingService As PollingService,
        tagRepository As TagRepository)

        InitializeComponent()

        _settingsService = settingsService
        _plcService = plcService
        _pollingService = pollingService
        _tagRepository = tagRepository

        cmbCpuType.Items.Clear()
        cmbCpuType.Items.Add("S7-1200")
        cmbCpuType.Items.Add("S7-1500")

        LoadSettingsIntoForm()

        ' This page is built once and Docked in/out of pnlContent by
        ' Form1.LoadPage rather than being reconstructed per visit, so
        ' reload from disk each time it's actually shown to the user.
        AddHandler Me.VisibleChanged, AddressOf SettingsControl_VisibleChanged

    End Sub

    Private Sub SettingsControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoadSettingsIntoForm()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Load / populate
    ' -----------------------------------------------------------------

    Private Sub LoadSettingsIntoForm()

        _loadedSettings = _settingsService.Load()

        ApplySettingsToControls(_loadedSettings)

        SetStatusMessage("Settings loaded.", Color.DimGray)

        RefreshConnectionPreview()

    End Sub

    Private Sub ApplySettingsToControls(settings As PLCSettings)

        txtIpAddress.Text = settings.IpAddress
        cmbCpuType.SelectedItem = If(settings.CpuType = "S71500", "S7-1500", "S7-1200")
        numRack.Value = Math.Min(numRack.Maximum, Math.Max(numRack.Minimum, settings.Rack))
        numSlot.Value = Math.Min(numSlot.Maximum, Math.Max(numSlot.Minimum, settings.Slot))
        numTimeout.Value = Math.Min(numTimeout.Maximum, Math.Max(numTimeout.Minimum, settings.CommunicationTimeoutMs))
        numPollingInterval.Value = Math.Min(numPollingInterval.Maximum, Math.Max(numPollingInterval.Minimum, settings.PollingInterval))

        chkAutoConnect.Checked = settings.AutoConnectOnStartup
        chkReconnectAutomatically.Checked = settings.ReconnectAutomatically

        chkPingBeforeConnecting.Checked = settings.PingBeforeConnecting
        numMaxReconnectAttempts.Value = Math.Min(numMaxReconnectAttempts.Maximum, Math.Max(numMaxReconnectAttempts.Minimum, settings.MaxReconnectAttempts))
        numReconnectDelay.Value = Math.Min(numReconnectDelay.Maximum, Math.Max(numReconnectDelay.Minimum, settings.ReconnectDelaySeconds))
        chkEnableKeepAlive.Checked = settings.EnableKeepAlive

        numMaxLogEntries.Value = Math.Min(numMaxLogEntries.Maximum, Math.Max(numMaxLogEntries.Minimum, settings.MaxLogEntries))
        numMaxAlarmHistory.Value = Math.Min(numMaxAlarmHistory.Maximum, Math.Max(numMaxAlarmHistory.Minimum, settings.MaxAlarmHistory))
        chkConfirmBeforeDisconnect.Checked = settings.ConfirmBeforeDisconnect

    End Sub

    ' -----------------------------------------------------------------
    ' Validation
    ' -----------------------------------------------------------------

    Private Function TryValidate(ByRef errorMessage As String) As Boolean

        Dim ip As Net.IPAddress = Nothing

        If String.IsNullOrWhiteSpace(txtIpAddress.Text) OrElse
           Not Net.IPAddress.TryParse(txtIpAddress.Text.Trim(), ip) Then

            errorMessage = "IP Address is not a valid address."
            Return False

        End If

        If numRack.Value < 0 Then
            errorMessage = "Rack must be 0 or greater."
            Return False
        End If

        If numSlot.Value < 0 Then
            errorMessage = "Slot must be 0 or greater."
            Return False
        End If

        If numPollingInterval.Value < 100 Then
            errorMessage = "Polling Interval must be at least 100 ms."
            Return False
        End If

        If numTimeout.Value <= 0 Then
            errorMessage = "Communication Timeout must be greater than 0 ms."
            Return False
        End If

        errorMessage = Nothing
        Return True

    End Function

    ' -----------------------------------------------------------------
    ' Build a PLCSettings from the current form values
    ' -----------------------------------------------------------------

    Private Function BuildSettingsFromControls() As PLCSettings

        Return New PLCSettings With {
            .IpAddress = txtIpAddress.Text.Trim(),
            .CpuType = If(cmbCpuType.SelectedItem?.ToString() = "S7-1500", "S71500", "S71200"),
            .Rack = CInt(numRack.Value),
            .Slot = CInt(numSlot.Value),
            .CommunicationTimeoutMs = CInt(numTimeout.Value),
            .PollingInterval = CInt(numPollingInterval.Value),
            .AutoConnectOnStartup = chkAutoConnect.Checked,
            .ReconnectAutomatically = chkReconnectAutomatically.Checked,
            .PingBeforeConnecting = chkPingBeforeConnecting.Checked,
            .MaxReconnectAttempts = CInt(numMaxReconnectAttempts.Value),
            .ReconnectDelaySeconds = CInt(numReconnectDelay.Value),
            .EnableKeepAlive = chkEnableKeepAlive.Checked,
            .MaxLogEntries = CInt(numMaxLogEntries.Value),
            .MaxAlarmHistory = CInt(numMaxAlarmHistory.Value),
            .ConfirmBeforeDisconnect = chkConfirmBeforeDisconnect.Checked
        }

    End Function

    Private Function CommunicationSettingsChanged(newSettings As PLCSettings) As Boolean

        If _loadedSettings Is Nothing Then Return False

        Return _loadedSettings.IpAddress <> newSettings.IpAddress OrElse
               _loadedSettings.CpuType <> newSettings.CpuType OrElse
               _loadedSettings.Rack <> newSettings.Rack OrElse
               _loadedSettings.Slot <> newSettings.Slot OrElse
               _loadedSettings.CommunicationTimeoutMs <> newSettings.CommunicationTimeoutMs OrElse
               _loadedSettings.EnableKeepAlive <> newSettings.EnableKeepAlive

    End Function

    ' -----------------------------------------------------------------
    ' Applying safe, already-existing live settings (Polling Interval only -
    ' everything else here is new configuration that isn't consumed by
    ' polling/alarm/logging logic yet, and wiring that up is out of scope
    ' for "only improve the Settings page").
    ' -----------------------------------------------------------------

    Private Sub ApplyLiveSettings(settings As PLCSettings)

        _pollingService.Interval = settings.PollingInterval

    End Sub

    ' -----------------------------------------------------------------
    ' Save / Apply / Cancel / Restore Defaults
    ' -----------------------------------------------------------------

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            SetStatusMessage($"Cannot save: {errorMessage}", Color.Firebrick)
            Return
        End If

        Dim newSettings As PLCSettings = BuildSettingsFromControls()
        Dim commsChanged As Boolean = CommunicationSettingsChanged(newSettings)
        Dim wasConnected As Boolean = _plcService.IsConnected

        _settingsService.Save(newSettings)
        _loadedSettings = newSettings

        Dim applyNow As DialogResult = MessageBox.Show(
            "Settings have been saved. Apply them now?",
            "Apply Settings",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If applyNow = DialogResult.Yes Then
            ApplyLiveSettings(newSettings)
        End If

        If commsChanged AndAlso wasConnected Then

            SetStatusMessage(
                "Settings saved. Communication settings changed while connected - " &
                "disconnect and reconnect for the new values to take effect.",
                Color.DarkOrange)

        Else

            SetStatusMessage("Settings saved successfully.", Color.SeaGreen)

        End If

        RefreshConnectionPreview()

    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            SetStatusMessage($"Cannot apply: {errorMessage}", Color.Firebrick)
            Return
        End If

        Dim newSettings As PLCSettings = BuildSettingsFromControls()
        Dim commsChanged As Boolean = CommunicationSettingsChanged(newSettings)
        Dim wasConnected As Boolean = _plcService.IsConnected

        _settingsService.Save(newSettings)
        _loadedSettings = newSettings

        ApplyLiveSettings(newSettings)

        If commsChanged AndAlso wasConnected Then

            SetStatusMessage(
                "Settings applied. Communication settings changed while connected - " &
                "disconnect and reconnect for the new values to take effect.",
                Color.DarkOrange)

        Else

            SetStatusMessage("Settings applied.", Color.SeaGreen)

        End If

        RefreshConnectionPreview()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        ApplySettingsToControls(_loadedSettings)

        SetStatusMessage("Changes discarded.", Color.DimGray)

        lblTestConnectionResult.Text = "Not tested yet."
        lblTestConnectionResult.ForeColor = SystemColors.ControlText

    End Sub

    Private Sub btnRestoreDefaults_Click(sender As Object, e As EventArgs) Handles btnRestoreDefaults.Click

        ApplySettingsToControls(New PLCSettings With {
            .IpAddress = "192.168.1.10",
            .CpuType = "S71200",
            .Rack = 0,
            .Slot = 1
        })

        SetStatusMessage("Defaults restored. Press Save or Apply to keep them.", Color.DimGray)

    End Sub

    ' -----------------------------------------------------------------
    ' Test Connection - always uses a throwaway PLCService so the real,
    ' shared connection (and any running polling) is never touched.
    ' -----------------------------------------------------------------

    Private Async Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            lblTestConnectionResult.Text = $"Failure: {errorMessage}"
            lblTestConnectionResult.ForeColor = Color.Firebrick
            Return
        End If

        Dim ip As String = txtIpAddress.Text.Trim()
        Dim rack As Integer = CInt(numRack.Value)
        Dim slot As Integer = CInt(numSlot.Value)
        Dim cpuTypeString As String = If(cmbCpuType.SelectedItem?.ToString() = "S7-1500", "S71500", "S71200")
        Dim cpu As CpuType = PLCService.ParseCpuType(cpuTypeString)
        Dim timeoutMs As Integer = CInt(numTimeout.Value)

        btnTestConnection.Enabled = False
        lblTestConnectionResult.ForeColor = SystemColors.ControlText
        lblTestConnectionResult.Text = "Testing..."

        Dim success As Boolean = False
        Dim resultMessage As String = ""

        Await Task.Run(
            Sub()

                Dim testService As New PLCService()

                Try

                    success = testService.Connect(cpu, ip, rack, slot, timeoutMs, enableKeepAlive:=False)

                    resultMessage = If(success,
                        "Connection successful.",
                        "Unable to establish a connection. Check the IP address, rack/slot, and network path.")

                Catch ex As Exception

                    success = False
                    resultMessage = ex.Message

                Finally

                    testService.Disconnect()

                End Try

            End Sub)

        btnTestConnection.Enabled = True

        If success Then
            lblTestConnectionResult.Text = "Successful: " & resultMessage
            lblTestConnectionResult.ForeColor = Color.SeaGreen
        Else
            lblTestConnectionResult.Text = "Failure: " & resultMessage
            lblTestConnectionResult.ForeColor = Color.Firebrick
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Status helpers
    ' -----------------------------------------------------------------

    Private Sub SetStatusMessage(message As String, color As Color)

        lblStatusMessage.Text = message
        lblStatusMessage.ForeColor = color

    End Sub

    Private Sub RefreshConnectionPreview()

        If _plcService.IsConnected Then

            lblConnectionStatusValue.Text =
                $"Connected" & Environment.NewLine &
                $"IP Address : {txtIpAddress.Text}" & Environment.NewLine &
                $"Rack / Slot : {CInt(numRack.Value)} / {CInt(numSlot.Value)}"

            lblConnectionStatusValue.ForeColor = Color.SeaGreen

        Else

            lblConnectionStatusValue.Text =
                $"Not connected" & Environment.NewLine &
                $"Configured IP : {txtIpAddress.Text}" & Environment.NewLine &
                $"Rack / Slot : {CInt(numRack.Value)} / {CInt(numSlot.Value)}"

            lblConnectionStatusValue.ForeColor = Color.DimGray

        End If

    End Sub

    ' Temporary diagnostic button for Sprint 13.1 (TIA Openness
    ' Foundation) - exercises TIAProjectService.Initialize() end-to-end.
    ' Uses the shared _tiaProjectService field (not a short-lived Using-
    ' scoped instance) so that a TiaPortal started here stays available
    ' for the Open TIA Project / Close Project buttons added in Sprint
    ' 13.2 - the project is meant to remain open until the user explicitly
    ' closes it, so this control no longer tears TIA Openness down after
    ' every click.
    Private Sub btnTestTiaConnection_Click(sender As Object, e As EventArgs) Handles btnTestTiaConnection.Click

        Dim result As TIAConnectionResult = _tiaProjectService.Initialize(TIAPortalMode.WithUserInterface)

        If result.Success Then

            MessageBox.Show(
                "TIA Portal initialized successfully." & vbCrLf & vbCrLf &
                $"Version: {result.PortalVersion}",
                "Test TIA Connection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            MessageBox.Show(
                "Initialization failed." & vbCrLf & vbCrLf &
                $"Reason: {result.ErrorMessage}",
                "Test TIA Connection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    ' Temporary diagnostic button for Sprint 13.2 (Open TIA Project). Lets
    ' the user pick a .ap18 project file; TIAProjectService.OpenProject()
    ' handles auto-initializing TiaPortal if needed, closing any
    ' previously open project, and opening the requested one. Any failure
    ' surfaces here only as a plain .NET Exception (never a Siemens type),
    ' so this Catch never needs to reference Siemens.Engineering.
    Private Sub btnOpenTiaProject_Click(sender As Object, e As EventArgs) Handles btnOpenTiaProject.Click

        Using dialog As New OpenFileDialog()

            dialog.Filter = "TIA Portal Projects (*.ap18)|*.ap18|All Files (*.*)|*.*"

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Try

                Dim info As TIAProjectInfo = _tiaProjectService.OpenProject(dialog.FileName)

                MessageBox.Show(
                    "Project opened successfully" & vbCrLf & vbCrLf &
                    $"Project: {info.ProjectName}" & vbCrLf &
                    $"Version: {info.ProjectVersion}",
                    "Open TIA Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

            Catch ex As Exception

                MessageBox.Show(
                    "Failed to open project." & vbCrLf & vbCrLf &
                    $"Reason: {ex.Message}",
                    "Open TIA Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            End Try

        End Using

    End Sub

    ' Temporary diagnostic button for Sprint 13.2 (Close Project).
    Private Sub btnCloseTiaProject_Click(sender As Object, e As EventArgs) Handles btnCloseTiaProject.Click

        _tiaProjectService.CloseProject()

        MessageBox.Show(
            "Project closed successfully.",
            "Close TIA Project",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

    End Sub

    ' Temporary diagnostic button for Sprint 13.3 (Browse PLC Devices).
    ' GetDevices() already requires TiaPortal initialized and a project
    ' open, and reports that as a plain Exception if not - this handler
    ' just displays the summary, then the read-only DeviceBrowserForm if
    ' at least one device was found.
    Private Sub btnBrowseDevices_Click(sender As Object, e As EventArgs) Handles btnBrowseDevices.Click

        Try

            Dim report As TIADeviceReport = _tiaProjectService.GetDevices()

            MessageBox.Show(
                "Device Enumeration Complete" & vbCrLf & vbCrLf &
                $"Devices: {report.DeviceCount}" & vbCrLf &
                $"PLCs: {report.PLCCount}",
                "Browse Devices",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Devices.Count > 0 Then

                Using browserForm As New DeviceBrowserForm(report.Devices)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Device enumeration failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Browse Devices",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.4 (Browse PLC Software &
    ' Program Blocks). GetProgramBlocks() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception - this handler just displays the
    ' summary, then the read-only ProgramBlockBrowserForm if at least one
    ' block was found.
    Private Sub btnBrowseProgramBlocks_Click(sender As Object, e As EventArgs) Handles btnBrowseProgramBlocks.Click

        Try

            Dim report As TIAProgramBlockReport = _tiaProjectService.GetProgramBlocks()

            MessageBox.Show(
                "Program Block Enumeration Complete" & vbCrLf & vbCrLf &
                $"Blocks: {report.BlockCount}" & vbCrLf &
                $"DB: {report.DataBlockCount}" & vbCrLf &
                $"FB: {report.FunctionBlockCount}" & vbCrLf &
                $"FC: {report.FunctionCount}" & vbCrLf &
                $"OB: {report.OrganizationBlockCount}",
                "Browse Program Blocks",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Blocks.Count > 0 Then

                Using browserForm As New ProgramBlockBrowserForm(report.Blocks)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Program block enumeration failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Browse Program Blocks",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.5 (Browse Data Blocks).
    ' GetDataBlocks() already verifies TiaPortal initialized, a project
    ' open, and PLC software locatable, reporting any failure as a plain
    ' Exception - this handler just displays the summary, then the
    ' read-only DataBlockBrowserForm if at least one Data Block was found.
    Private Sub btnBrowseDataBlocks_Click(sender As Object, e As EventArgs) Handles btnBrowseDataBlocks.Click

        Try

            Dim report As TIADataBlockReport = _tiaProjectService.GetDataBlocks()

            MessageBox.Show(
                "Data Block Enumeration Complete" & vbCrLf & vbCrLf &
                $"Total DB: {report.DataBlockCount}" & vbCrLf &
                $"Global DB: {report.GlobalDataBlockCount}" & vbCrLf &
                $"Instance DB: {report.InstanceDataBlockCount}" & vbCrLf &
                $"System DB: {report.SystemDataBlockCount}",
                "Browse Data Blocks",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.DataBlocks.Count > 0 Then

                Using browserForm As New DataBlockBrowserForm(report.DataBlocks)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Data Block enumeration failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Browse Data Blocks",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.6 (Browse Data Block
    ' Members). GetDataBlockMembers() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception - this handler just displays the
    ' summary, then the read-only DataBlockMemberBrowserForm if at least
    ' one member was found.
    Private Sub btnBrowseDbMembers_Click(sender As Object, e As EventArgs) Handles btnBrowseDbMembers.Click

        Try

            Dim report As TIADataBlockMemberReport = _tiaProjectService.GetDataBlockMembers()

            MessageBox.Show(
                "DB Member Enumeration Complete" & vbCrLf & vbCrLf &
                $"Data Blocks: {report.DataBlockCount}" & vbCrLf &
                $"Members: {report.MemberCount}",
                "Browse DB Members",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Members.Count > 0 Then

                Using browserForm As New DataBlockMemberBrowserForm(report.Members)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                "DB member enumeration failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Browse DB Members",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.7 (Import Data Block
    ' Members). ImportDataBlockMembers() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception; valid members are added directly
    ' to _tagRepository. Summary format matches CsvTagImporter's (Sprint
    ' 12.1) Imported/Skipped/Validation errors MessageBox.
    Private Sub btnImportFromTia_Click(sender As Object, e As EventArgs) Handles btnImportFromTia.Click

        Try

            Dim result As ImportResult = _tiaProjectService.ImportDataBlockMembers(_tagRepository)

            MessageBox.Show(
                "Import completed." & vbCrLf & vbCrLf &
                $"Imported: {result.ImportedCount}" & vbCrLf &
                $"Skipped: {result.SkippedCount}" & vbCrLf &
                $"Validation errors: {result.Errors.Count}",
                "Import from TIA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show(
                "Import failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Import from TIA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.8 (Preview & Incremental
    ' Synchronization). Reuses the existing GetDataBlockMembers() (Sprint
    ' 13.6) to gather current TIA data, then hands the result to
    ' TIASynchronizationService.Compare() - this handler never touches
    ' TagRepository or Siemens types directly, and never modifies
    ' anything; it only displays the comparison.
    Private Sub btnPreviewSynchronization_Click(sender As Object, e As EventArgs) Handles btnPreviewSynchronization.Click

        Try

            Dim memberReport As TIADataBlockMemberReport = _tiaProjectService.GetDataBlockMembers()

            Dim syncReport As TIASynchronizationReport = TIASynchronizationService.Compare(memberReport, _tagRepository)

            MessageBox.Show(
                "Synchronization Preview" & vbCrLf & vbCrLf &
                $"New: {syncReport.NewCount}" & vbCrLf &
                $"Existing: {syncReport.ExistingCount}" & vbCrLf &
                $"Changed: {syncReport.ChangedCount}" & vbCrLf &
                $"Invalid: {syncReport.InvalidCount}",
                "Preview Synchronization",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If syncReport.Entries.Count > 0 Then

                Using previewForm As New SynchronizationPreviewForm(syncReport.Entries)

                    previewForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Synchronization preview failed." & vbCrLf & vbCrLf &
                $"Reason: {ex.Message}",
                "Preview Synchronization",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

End Class
