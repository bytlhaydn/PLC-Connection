<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        grpConnection = New GroupBox()
        lblIpAddress = New Label()
        txtIpAddress = New TextBox()
        lblCpuType = New Label()
        cmbCpuType = New ComboBox()
        lblRack = New Label()
        numRack = New NumericUpDown()
        lblSlot = New Label()
        numSlot = New NumericUpDown()
        lblTimeout = New Label()
        numTimeout = New NumericUpDown()
        lblPollingInterval = New Label()
        numPollingInterval = New NumericUpDown()
        chkAutoConnect = New CheckBox()
        chkReconnectAutomatically = New CheckBox()
        grpCommunication = New GroupBox()
        chkPingBeforeConnecting = New CheckBox()
        lblMaxReconnectAttempts = New Label()
        numMaxReconnectAttempts = New NumericUpDown()
        lblReconnectDelay = New Label()
        numReconnectDelay = New NumericUpDown()
        chkEnableKeepAlive = New CheckBox()
        lblConnectionPreviewTitle = New Label()
        lblConnectionStatusValue = New Label()
        grpApplication = New GroupBox()
        lblMaxLogEntries = New Label()
        numMaxLogEntries = New NumericUpDown()
        lblMaxAlarmHistory = New Label()
        numMaxAlarmHistory = New NumericUpDown()
        chkConfirmBeforeDisconnect = New CheckBox()
        grpTestConnection = New GroupBox()
        btnTestConnection = New Button()
        lblTestConnectionResult = New Label()
        lblStatusMessage = New Label()
        btnSave = New Button()
        btnApply = New Button()
        btnCancel = New Button()
        btnRestoreDefaults = New Button()
        btnTestTiaConnection = New Button()
        btnOpenTiaProject = New Button()
        btnCloseTiaProject = New Button()
        btnBrowseDevices = New Button()
        btnBrowseProgramBlocks = New Button()
        btnBrowseDataBlocks = New Button()
        btnBrowseDbMembers = New Button()
        btnImportFromTia = New Button()
        btnPreviewSynchronization = New Button()
        grpConnection.SuspendLayout()
        CType(numRack, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSlot, ComponentModel.ISupportInitialize).BeginInit()
        CType(numTimeout, ComponentModel.ISupportInitialize).BeginInit()
        CType(numPollingInterval, ComponentModel.ISupportInitialize).BeginInit()
        grpCommunication.SuspendLayout()
        CType(numMaxReconnectAttempts, ComponentModel.ISupportInitialize).BeginInit()
        CType(numReconnectDelay, ComponentModel.ISupportInitialize).BeginInit()
        grpApplication.SuspendLayout()
        CType(numMaxLogEntries, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMaxAlarmHistory, ComponentModel.ISupportInitialize).BeginInit()
        grpTestConnection.SuspendLayout()
        SuspendLayout()
        '
        ' grpConnection
        '
        grpConnection.Controls.Add(lblIpAddress)
        grpConnection.Controls.Add(txtIpAddress)
        grpConnection.Controls.Add(lblCpuType)
        grpConnection.Controls.Add(cmbCpuType)
        grpConnection.Controls.Add(lblRack)
        grpConnection.Controls.Add(numRack)
        grpConnection.Controls.Add(lblSlot)
        grpConnection.Controls.Add(numSlot)
        grpConnection.Controls.Add(lblTimeout)
        grpConnection.Controls.Add(numTimeout)
        grpConnection.Controls.Add(lblPollingInterval)
        grpConnection.Controls.Add(numPollingInterval)
        grpConnection.Controls.Add(chkAutoConnect)
        grpConnection.Controls.Add(chkReconnectAutomatically)
        grpConnection.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpConnection.Location = New Point(20, 20)
        grpConnection.Name = "grpConnection"
        grpConnection.Size = New Size(580, 340)
        grpConnection.TabIndex = 0
        grpConnection.TabStop = False
        grpConnection.Text = "PLC Connection"
        '
        ' lblIpAddress
        '
        lblIpAddress.AutoSize = True
        lblIpAddress.Font = New Font("Segoe UI", 9.0F)
        lblIpAddress.Location = New Point(20, 38)
        lblIpAddress.Name = "lblIpAddress"
        lblIpAddress.Size = New Size(72, 15)
        lblIpAddress.TabIndex = 0
        lblIpAddress.Text = "IP Address:"
        '
        ' txtIpAddress
        '
        txtIpAddress.Font = New Font("Segoe UI", 9.0F)
        txtIpAddress.Location = New Point(200, 35)
        txtIpAddress.Name = "txtIpAddress"
        txtIpAddress.Size = New Size(200, 23)
        txtIpAddress.TabIndex = 1
        '
        ' lblCpuType
        '
        lblCpuType.AutoSize = True
        lblCpuType.Font = New Font("Segoe UI", 9.0F)
        lblCpuType.Location = New Point(20, 73)
        lblCpuType.Name = "lblCpuType"
        lblCpuType.Size = New Size(62, 15)
        lblCpuType.TabIndex = 2
        lblCpuType.Text = "CPU Type:"
        '
        ' cmbCpuType
        '
        cmbCpuType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCpuType.Font = New Font("Segoe UI", 9.0F)
        cmbCpuType.FormattingEnabled = True
        cmbCpuType.Location = New Point(200, 70)
        cmbCpuType.Name = "cmbCpuType"
        cmbCpuType.Size = New Size(200, 23)
        cmbCpuType.TabIndex = 3
        '
        ' lblRack
        '
        lblRack.AutoSize = True
        lblRack.Font = New Font("Segoe UI", 9.0F)
        lblRack.Location = New Point(20, 108)
        lblRack.Name = "lblRack"
        lblRack.Size = New Size(38, 15)
        lblRack.TabIndex = 4
        lblRack.Text = "Rack:"
        '
        ' numRack
        '
        numRack.Font = New Font("Segoe UI", 9.0F)
        numRack.Location = New Point(200, 105)
        numRack.Maximum = New Decimal(New Integer() {7, 0, 0, 0})
        numRack.Name = "numRack"
        numRack.Size = New Size(80, 23)
        numRack.TabIndex = 5
        '
        ' lblSlot
        '
        lblSlot.AutoSize = True
        lblSlot.Font = New Font("Segoe UI", 9.0F)
        lblSlot.Location = New Point(320, 108)
        lblSlot.Name = "lblSlot"
        lblSlot.Size = New Size(30, 15)
        lblSlot.TabIndex = 6
        lblSlot.Text = "Slot:"
        '
        ' numSlot
        '
        numSlot.Font = New Font("Segoe UI", 9.0F)
        numSlot.Location = New Point(400, 105)
        numSlot.Maximum = New Decimal(New Integer() {31, 0, 0, 0})
        numSlot.Name = "numSlot"
        numSlot.Size = New Size(80, 23)
        numSlot.TabIndex = 7
        '
        ' lblTimeout
        '
        lblTimeout.AutoSize = True
        lblTimeout.Font = New Font("Segoe UI", 9.0F)
        lblTimeout.Location = New Point(20, 143)
        lblTimeout.Name = "lblTimeout"
        lblTimeout.Size = New Size(158, 15)
        lblTimeout.TabIndex = 8
        lblTimeout.Text = "Communication Timeout (ms):"
        '
        ' numTimeout
        '
        numTimeout.Font = New Font("Segoe UI", 9.0F)
        numTimeout.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numTimeout.Location = New Point(200, 140)
        numTimeout.Maximum = New Decimal(New Integer() {60000, 0, 0, 0})
        numTimeout.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numTimeout.Name = "numTimeout"
        numTimeout.Size = New Size(100, 23)
        numTimeout.TabIndex = 9
        numTimeout.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        ' lblPollingInterval
        '
        lblPollingInterval.AutoSize = True
        lblPollingInterval.Font = New Font("Segoe UI", 9.0F)
        lblPollingInterval.Location = New Point(20, 178)
        lblPollingInterval.Name = "lblPollingInterval"
        lblPollingInterval.Size = New Size(126, 15)
        lblPollingInterval.TabIndex = 10
        lblPollingInterval.Text = "Polling Interval (ms):"
        '
        ' numPollingInterval
        '
        numPollingInterval.Font = New Font("Segoe UI", 9.0F)
        numPollingInterval.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numPollingInterval.Location = New Point(200, 175)
        numPollingInterval.Maximum = New Decimal(New Integer() {60000, 0, 0, 0})
        numPollingInterval.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        numPollingInterval.Name = "numPollingInterval"
        numPollingInterval.Size = New Size(100, 23)
        numPollingInterval.TabIndex = 11
        numPollingInterval.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        ' chkAutoConnect
        '
        chkAutoConnect.AutoSize = True
        chkAutoConnect.Font = New Font("Segoe UI", 9.0F)
        chkAutoConnect.Location = New Point(20, 215)
        chkAutoConnect.Name = "chkAutoConnect"
        chkAutoConnect.Size = New Size(159, 19)
        chkAutoConnect.TabIndex = 12
        chkAutoConnect.Text = "Auto Connect on Startup"
        '
        ' chkReconnectAutomatically
        '
        chkReconnectAutomatically.AutoSize = True
        chkReconnectAutomatically.Font = New Font("Segoe UI", 9.0F)
        chkReconnectAutomatically.Location = New Point(20, 245)
        chkReconnectAutomatically.Name = "chkReconnectAutomatically"
        chkReconnectAutomatically.Size = New Size(163, 19)
        chkReconnectAutomatically.TabIndex = 13
        chkReconnectAutomatically.Text = "Reconnect Automatically"
        '
        ' grpCommunication
        '
        grpCommunication.Controls.Add(chkPingBeforeConnecting)
        grpCommunication.Controls.Add(lblMaxReconnectAttempts)
        grpCommunication.Controls.Add(numMaxReconnectAttempts)
        grpCommunication.Controls.Add(lblReconnectDelay)
        grpCommunication.Controls.Add(numReconnectDelay)
        grpCommunication.Controls.Add(chkEnableKeepAlive)
        grpCommunication.Controls.Add(lblConnectionPreviewTitle)
        grpCommunication.Controls.Add(lblConnectionStatusValue)
        grpCommunication.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpCommunication.Location = New Point(620, 20)
        grpCommunication.Name = "grpCommunication"
        grpCommunication.Size = New Size(480, 340)
        grpCommunication.TabIndex = 1
        grpCommunication.TabStop = False
        grpCommunication.Text = "Communication"
        '
        ' chkPingBeforeConnecting
        '
        chkPingBeforeConnecting.AutoSize = True
        chkPingBeforeConnecting.Font = New Font("Segoe UI", 9.0F)
        chkPingBeforeConnecting.Location = New Point(20, 38)
        chkPingBeforeConnecting.Name = "chkPingBeforeConnecting"
        chkPingBeforeConnecting.Size = New Size(142, 19)
        chkPingBeforeConnecting.TabIndex = 0
        chkPingBeforeConnecting.Text = "Ping before connecting"
        '
        ' lblMaxReconnectAttempts
        '
        lblMaxReconnectAttempts.AutoSize = True
        lblMaxReconnectAttempts.Font = New Font("Segoe UI", 9.0F)
        lblMaxReconnectAttempts.Location = New Point(20, 78)
        lblMaxReconnectAttempts.Name = "lblMaxReconnectAttempts"
        lblMaxReconnectAttempts.Size = New Size(146, 15)
        lblMaxReconnectAttempts.TabIndex = 1
        lblMaxReconnectAttempts.Text = "Maximum Reconnect Attempts:"
        '
        ' numMaxReconnectAttempts
        '
        numMaxReconnectAttempts.Font = New Font("Segoe UI", 9.0F)
        numMaxReconnectAttempts.Location = New Point(280, 75)
        numMaxReconnectAttempts.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        numMaxReconnectAttempts.Name = "numMaxReconnectAttempts"
        numMaxReconnectAttempts.Size = New Size(80, 23)
        numMaxReconnectAttempts.TabIndex = 2
        '
        ' lblReconnectDelay
        '
        lblReconnectDelay.AutoSize = True
        lblReconnectDelay.Font = New Font("Segoe UI", 9.0F)
        lblReconnectDelay.Location = New Point(20, 113)
        lblReconnectDelay.Name = "lblReconnectDelay"
        lblReconnectDelay.Size = New Size(126, 15)
        lblReconnectDelay.TabIndex = 3
        lblReconnectDelay.Text = "Reconnect Delay (s):"
        '
        ' numReconnectDelay
        '
        numReconnectDelay.Font = New Font("Segoe UI", 9.0F)
        numReconnectDelay.Location = New Point(280, 110)
        numReconnectDelay.Maximum = New Decimal(New Integer() {3600, 0, 0, 0})
        numReconnectDelay.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numReconnectDelay.Name = "numReconnectDelay"
        numReconnectDelay.Size = New Size(80, 23)
        numReconnectDelay.TabIndex = 4
        numReconnectDelay.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        ' chkEnableKeepAlive
        '
        chkEnableKeepAlive.AutoSize = True
        chkEnableKeepAlive.Font = New Font("Segoe UI", 9.0F)
        chkEnableKeepAlive.Location = New Point(20, 148)
        chkEnableKeepAlive.Name = "chkEnableKeepAlive"
        chkEnableKeepAlive.Size = New Size(113, 19)
        chkEnableKeepAlive.TabIndex = 5
        chkEnableKeepAlive.Text = "Enable Keep Alive"
        '
        ' lblConnectionPreviewTitle
        '
        lblConnectionPreviewTitle.AutoSize = True
        lblConnectionPreviewTitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblConnectionPreviewTitle.Location = New Point(20, 195)
        lblConnectionPreviewTitle.Name = "lblConnectionPreviewTitle"
        lblConnectionPreviewTitle.Size = New Size(146, 15)
        lblConnectionPreviewTitle.TabIndex = 6
        lblConnectionPreviewTitle.Text = "Connection Status Preview:"
        '
        ' lblConnectionStatusValue
        '
        lblConnectionStatusValue.BackColor = Color.White
        lblConnectionStatusValue.BorderStyle = BorderStyle.FixedSingle
        lblConnectionStatusValue.Font = New Font("Segoe UI", 9.0F)
        lblConnectionStatusValue.Location = New Point(20, 220)
        lblConnectionStatusValue.Name = "lblConnectionStatusValue"
        lblConnectionStatusValue.Padding = New Padding(6, 4, 6, 4)
        lblConnectionStatusValue.Size = New Size(430, 90)
        lblConnectionStatusValue.TabIndex = 7
        lblConnectionStatusValue.Text = "Not connected."
        '
        ' grpApplication
        '
        grpApplication.Controls.Add(lblMaxLogEntries)
        grpApplication.Controls.Add(numMaxLogEntries)
        grpApplication.Controls.Add(lblMaxAlarmHistory)
        grpApplication.Controls.Add(numMaxAlarmHistory)
        grpApplication.Controls.Add(chkConfirmBeforeDisconnect)
        grpApplication.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpApplication.Location = New Point(20, 375)
        grpApplication.Name = "grpApplication"
        grpApplication.Size = New Size(580, 160)
        grpApplication.TabIndex = 2
        grpApplication.TabStop = False
        grpApplication.Text = "Application"
        '
        ' lblMaxLogEntries
        '
        lblMaxLogEntries.AutoSize = True
        lblMaxLogEntries.Font = New Font("Segoe UI", 9.0F)
        lblMaxLogEntries.Location = New Point(20, 38)
        lblMaxLogEntries.Name = "lblMaxLogEntries"
        lblMaxLogEntries.Size = New Size(125, 15)
        lblMaxLogEntries.TabIndex = 0
        lblMaxLogEntries.Text = "Maximum Log Entries:"
        '
        ' numMaxLogEntries
        '
        numMaxLogEntries.Font = New Font("Segoe UI", 9.0F)
        numMaxLogEntries.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numMaxLogEntries.Location = New Point(260, 35)
        numMaxLogEntries.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        numMaxLogEntries.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        numMaxLogEntries.Name = "numMaxLogEntries"
        numMaxLogEntries.Size = New Size(100, 23)
        numMaxLogEntries.TabIndex = 1
        numMaxLogEntries.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        ' lblMaxAlarmHistory
        '
        lblMaxAlarmHistory.AutoSize = True
        lblMaxAlarmHistory.Font = New Font("Segoe UI", 9.0F)
        lblMaxAlarmHistory.Location = New Point(20, 73)
        lblMaxAlarmHistory.Name = "lblMaxAlarmHistory"
        lblMaxAlarmHistory.Size = New Size(142, 15)
        lblMaxAlarmHistory.TabIndex = 2
        lblMaxAlarmHistory.Text = "Maximum Alarm History:"
        '
        ' numMaxAlarmHistory
        '
        numMaxAlarmHistory.Font = New Font("Segoe UI", 9.0F)
        numMaxAlarmHistory.Increment = New Decimal(New Integer() {50, 0, 0, 0})
        numMaxAlarmHistory.Location = New Point(260, 70)
        numMaxAlarmHistory.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        numMaxAlarmHistory.Minimum = New Decimal(New Integer() {50, 0, 0, 0})
        numMaxAlarmHistory.Name = "numMaxAlarmHistory"
        numMaxAlarmHistory.Size = New Size(100, 23)
        numMaxAlarmHistory.TabIndex = 3
        numMaxAlarmHistory.Value = New Decimal(New Integer() {50, 0, 0, 0})
        '
        ' chkConfirmBeforeDisconnect
        '
        chkConfirmBeforeDisconnect.AutoSize = True
        chkConfirmBeforeDisconnect.Font = New Font("Segoe UI", 9.0F)
        chkConfirmBeforeDisconnect.Location = New Point(20, 108)
        chkConfirmBeforeDisconnect.Name = "chkConfirmBeforeDisconnect"
        chkConfirmBeforeDisconnect.Size = New Size(166, 19)
        chkConfirmBeforeDisconnect.TabIndex = 4
        chkConfirmBeforeDisconnect.Text = "Confirm before disconnect"
        '
        ' grpTestConnection
        '
        grpTestConnection.Controls.Add(btnTestConnection)
        grpTestConnection.Controls.Add(lblTestConnectionResult)
        grpTestConnection.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpTestConnection.Location = New Point(620, 375)
        grpTestConnection.Name = "grpTestConnection"
        grpTestConnection.Size = New Size(480, 160)
        grpTestConnection.TabIndex = 3
        grpTestConnection.TabStop = False
        grpTestConnection.Text = "Test Connection"
        '
        ' btnTestConnection
        '
        btnTestConnection.Font = New Font("Segoe UI", 9.0F)
        btnTestConnection.Location = New Point(20, 32)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(160, 32)
        btnTestConnection.TabIndex = 0
        btnTestConnection.Text = "Test Connection"
        btnTestConnection.UseVisualStyleBackColor = True
        '
        ' lblTestConnectionResult
        '
        lblTestConnectionResult.Font = New Font("Segoe UI", 9.0F)
        lblTestConnectionResult.Location = New Point(20, 78)
        lblTestConnectionResult.Name = "lblTestConnectionResult"
        lblTestConnectionResult.Size = New Size(440, 70)
        lblTestConnectionResult.TabIndex = 1
        lblTestConnectionResult.Text = "Not tested yet."
        '
        ' lblStatusMessage
        '
        lblStatusMessage.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblStatusMessage.Location = New Point(20, 555)
        lblStatusMessage.Name = "lblStatusMessage"
        lblStatusMessage.Size = New Size(1080, 25)
        lblStatusMessage.TabIndex = 4
        '
        ' btnSave
        '
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.Location = New Point(20, 590)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(130, 34)
        btnSave.TabIndex = 5
        btnSave.Text = "Save Settings"
        btnSave.UseVisualStyleBackColor = True
        '
        ' btnApply
        '
        btnApply.Font = New Font("Segoe UI", 9.0F)
        btnApply.Location = New Point(160, 590)
        btnApply.Name = "btnApply"
        btnApply.Size = New Size(110, 34)
        btnApply.TabIndex = 6
        btnApply.Text = "Apply"
        btnApply.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(280, 590)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(110, 34)
        btnCancel.TabIndex = 7
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' btnRestoreDefaults
        '
        btnRestoreDefaults.Font = New Font("Segoe UI", 9.0F)
        btnRestoreDefaults.Location = New Point(400, 590)
        btnRestoreDefaults.Name = "btnRestoreDefaults"
        btnRestoreDefaults.Size = New Size(150, 34)
        btnRestoreDefaults.TabIndex = 8
        btnRestoreDefaults.Text = "Restore Defaults"
        btnRestoreDefaults.UseVisualStyleBackColor = True
        '
        ' btnTestTiaConnection
        '
        ' Temporary diagnostic button for Sprint 13.1 (TIA Openness
        ' Foundation) - not part of the permanent Settings UI.
        btnTestTiaConnection.Font = New Font("Segoe UI", 9.0F)
        btnTestTiaConnection.Location = New Point(560, 590)
        btnTestTiaConnection.Name = "btnTestTiaConnection"
        btnTestTiaConnection.Size = New Size(180, 34)
        btnTestTiaConnection.TabIndex = 9
        btnTestTiaConnection.Text = "Test TIA Connection"
        btnTestTiaConnection.UseVisualStyleBackColor = True
        '
        ' btnOpenTiaProject
        '
        ' Temporary diagnostic button for Sprint 13.2 (Open TIA Project) -
        ' not part of the permanent Settings UI.
        btnOpenTiaProject.Font = New Font("Segoe UI", 9.0F)
        btnOpenTiaProject.Location = New Point(750, 590)
        btnOpenTiaProject.Name = "btnOpenTiaProject"
        btnOpenTiaProject.Size = New Size(160, 34)
        btnOpenTiaProject.TabIndex = 10
        btnOpenTiaProject.Text = "Open TIA Project"
        btnOpenTiaProject.UseVisualStyleBackColor = True
        '
        ' btnCloseTiaProject
        '
        ' Temporary diagnostic button for Sprint 13.2 (Close Project) -
        ' not part of the permanent Settings UI.
        btnCloseTiaProject.Font = New Font("Segoe UI", 9.0F)
        btnCloseTiaProject.Location = New Point(920, 590)
        btnCloseTiaProject.Name = "btnCloseTiaProject"
        btnCloseTiaProject.Size = New Size(140, 34)
        btnCloseTiaProject.TabIndex = 11
        btnCloseTiaProject.Text = "Close Project"
        btnCloseTiaProject.UseVisualStyleBackColor = True
        '
        ' btnBrowseDevices
        '
        ' Temporary diagnostic button for Sprint 13.3 (Browse PLC Devices)
        ' - not part of the permanent Settings UI.
        btnBrowseDevices.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDevices.Location = New Point(1070, 590)
        btnBrowseDevices.Name = "btnBrowseDevices"
        btnBrowseDevices.Size = New Size(140, 34)
        btnBrowseDevices.TabIndex = 12
        btnBrowseDevices.Text = "Browse Devices"
        btnBrowseDevices.UseVisualStyleBackColor = True
        '
        ' btnBrowseProgramBlocks
        '
        ' Temporary diagnostic button for Sprint 13.4 (Browse PLC Software
        ' & Program Blocks) - not part of the permanent Settings UI.
        btnBrowseProgramBlocks.Font = New Font("Segoe UI", 9.0F)
        btnBrowseProgramBlocks.Location = New Point(1220, 590)
        btnBrowseProgramBlocks.Name = "btnBrowseProgramBlocks"
        btnBrowseProgramBlocks.Size = New Size(180, 34)
        btnBrowseProgramBlocks.TabIndex = 13
        btnBrowseProgramBlocks.Text = "Browse Program Blocks"
        btnBrowseProgramBlocks.UseVisualStyleBackColor = True
        '
        ' btnBrowseDataBlocks
        '
        ' Temporary diagnostic button for Sprint 13.5 (Browse Data Blocks)
        ' - not part of the permanent Settings UI. Placed on its own row
        ' since the diagnostic button row above is already at the
        ' control's width limit.
        btnBrowseDataBlocks.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDataBlocks.Location = New Point(20, 630)
        btnBrowseDataBlocks.Name = "btnBrowseDataBlocks"
        btnBrowseDataBlocks.Size = New Size(160, 34)
        btnBrowseDataBlocks.TabIndex = 14
        btnBrowseDataBlocks.Text = "Browse Data Blocks"
        btnBrowseDataBlocks.UseVisualStyleBackColor = True
        '
        ' btnBrowseDbMembers
        '
        ' Temporary diagnostic button for Sprint 13.6 (Browse Data Block
        ' Members) - not part of the permanent Settings UI.
        btnBrowseDbMembers.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDbMembers.Location = New Point(190, 630)
        btnBrowseDbMembers.Name = "btnBrowseDbMembers"
        btnBrowseDbMembers.Size = New Size(160, 34)
        btnBrowseDbMembers.TabIndex = 15
        btnBrowseDbMembers.Text = "Browse DB Members"
        btnBrowseDbMembers.UseVisualStyleBackColor = True
        '
        ' btnImportFromTia
        '
        ' Temporary diagnostic button for Sprint 13.7 (Import Data Block
        ' Members into TagRepository) - not part of the permanent Settings
        ' UI.
        btnImportFromTia.Font = New Font("Segoe UI", 9.0F)
        btnImportFromTia.Location = New Point(360, 630)
        btnImportFromTia.Name = "btnImportFromTia"
        btnImportFromTia.Size = New Size(160, 34)
        btnImportFromTia.TabIndex = 16
        btnImportFromTia.Text = "Import from TIA"
        btnImportFromTia.UseVisualStyleBackColor = True
        '
        ' btnPreviewSynchronization
        '
        ' Temporary diagnostic button for Sprint 13.8 (Preview &
        ' Incremental Synchronization) - not part of the permanent
        ' Settings UI.
        btnPreviewSynchronization.Font = New Font("Segoe UI", 9.0F)
        btnPreviewSynchronization.Location = New Point(530, 630)
        btnPreviewSynchronization.Name = "btnPreviewSynchronization"
        btnPreviewSynchronization.Size = New Size(180, 34)
        btnPreviewSynchronization.TabIndex = 17
        btnPreviewSynchronization.Text = "Preview Synchronization"
        btnPreviewSynchronization.UseVisualStyleBackColor = True
        '
        ' SettingsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(grpConnection)
        Controls.Add(grpCommunication)
        Controls.Add(grpApplication)
        Controls.Add(grpTestConnection)
        Controls.Add(lblStatusMessage)
        Controls.Add(btnSave)
        Controls.Add(btnApply)
        Controls.Add(btnCancel)
        Controls.Add(btnRestoreDefaults)
        Controls.Add(btnTestTiaConnection)
        Controls.Add(btnOpenTiaProject)
        Controls.Add(btnCloseTiaProject)
        Controls.Add(btnBrowseDevices)
        Controls.Add(btnBrowseProgramBlocks)
        Controls.Add(btnBrowseDataBlocks)
        Controls.Add(btnBrowseDbMembers)
        Controls.Add(btnImportFromTia)
        Controls.Add(btnPreviewSynchronization)
        Name = "SettingsControl"
        Size = New Size(1614, 761)
        grpConnection.ResumeLayout(False)
        grpConnection.PerformLayout()
        CType(numRack, ComponentModel.ISupportInitialize).EndInit()
        CType(numSlot, ComponentModel.ISupportInitialize).EndInit()
        CType(numTimeout, ComponentModel.ISupportInitialize).EndInit()
        CType(numPollingInterval, ComponentModel.ISupportInitialize).EndInit()
        grpCommunication.ResumeLayout(False)
        grpCommunication.PerformLayout()
        CType(numMaxReconnectAttempts, ComponentModel.ISupportInitialize).EndInit()
        CType(numReconnectDelay, ComponentModel.ISupportInitialize).EndInit()
        grpApplication.ResumeLayout(False)
        grpApplication.PerformLayout()
        CType(numMaxLogEntries, ComponentModel.ISupportInitialize).EndInit()
        CType(numMaxAlarmHistory, ComponentModel.ISupportInitialize).EndInit()
        grpTestConnection.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpConnection As GroupBox
    Friend WithEvents lblIpAddress As Label
    Friend WithEvents txtIpAddress As TextBox
    Friend WithEvents lblCpuType As Label
    Friend WithEvents cmbCpuType As ComboBox
    Friend WithEvents lblRack As Label
    Friend WithEvents numRack As NumericUpDown
    Friend WithEvents lblSlot As Label
    Friend WithEvents numSlot As NumericUpDown
    Friend WithEvents lblTimeout As Label
    Friend WithEvents numTimeout As NumericUpDown
    Friend WithEvents lblPollingInterval As Label
    Friend WithEvents numPollingInterval As NumericUpDown
    Friend WithEvents chkAutoConnect As CheckBox
    Friend WithEvents chkReconnectAutomatically As CheckBox
    Friend WithEvents grpCommunication As GroupBox
    Friend WithEvents chkPingBeforeConnecting As CheckBox
    Friend WithEvents lblMaxReconnectAttempts As Label
    Friend WithEvents numMaxReconnectAttempts As NumericUpDown
    Friend WithEvents lblReconnectDelay As Label
    Friend WithEvents numReconnectDelay As NumericUpDown
    Friend WithEvents chkEnableKeepAlive As CheckBox
    Friend WithEvents lblConnectionPreviewTitle As Label
    Friend WithEvents lblConnectionStatusValue As Label
    Friend WithEvents grpApplication As GroupBox
    Friend WithEvents lblMaxLogEntries As Label
    Friend WithEvents numMaxLogEntries As NumericUpDown
    Friend WithEvents lblMaxAlarmHistory As Label
    Friend WithEvents numMaxAlarmHistory As NumericUpDown
    Friend WithEvents chkConfirmBeforeDisconnect As CheckBox
    Friend WithEvents grpTestConnection As GroupBox
    Friend WithEvents btnTestConnection As Button
    Friend WithEvents lblTestConnectionResult As Label
    Friend WithEvents lblStatusMessage As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnApply As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnRestoreDefaults As Button
    Friend WithEvents btnTestTiaConnection As Button
    Friend WithEvents btnOpenTiaProject As Button
    Friend WithEvents btnCloseTiaProject As Button
    Friend WithEvents btnBrowseDevices As Button
    Friend WithEvents btnBrowseProgramBlocks As Button
    Friend WithEvents btnBrowseDataBlocks As Button
    Friend WithEvents btnBrowseDbMembers As Button
    Friend WithEvents btnImportFromTia As Button
    Friend WithEvents btnPreviewSynchronization As Button

End Class
