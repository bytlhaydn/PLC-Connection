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

    ' Category navigation (pnlCategoryNav's Labels) and each ISettingsPage
    ' category's embedded UserControl are built in code-behind (see
    ' SettingsControl.vb's BuildCategories/BuildNavLabel) - the same
    ' data-driven approach SettingsForm.vb already used for its own
    ' category list, rather than hand-authoring one near-identical
    ' Designer.vb block per category.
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
        btnExecuteSynchronization = New Button()
        btnBrowsePlcs = New Button()
        pnlConnectionCategory = New Panel()
        pnlTiaCategory = New Panel()
        pnlHeader = New Panel()
        lblPageDescription = New Label()
        lblPageTitle = New Label()
        pnlBody = New Panel()
        pnlCategoryNav = New Panel()
        pnlCategoryContent = New Panel()
        lblCategoryTitle = New Label()
        pnlCategoryFooter = New Panel()
        btnCategoryApply = New Button()
        lblCategoryStatus = New Label()
        pnlCategoryPageHost = New Panel()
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
        pnlConnectionCategory.SuspendLayout()
        pnlTiaCategory.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlBody.SuspendLayout()
        pnlCategoryContent.SuspendLayout()
        pnlCategoryFooter.SuspendLayout()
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
        grpConnection.Tag = "SetCtlGrpConnection"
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
        lblIpAddress.Tag = "SetCtlIpAddress"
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
        lblCpuType.Tag = "SetCtlCpuType"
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
        lblRack.Tag = "SetCtlRack"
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
        lblSlot.Tag = "SetCtlSlot"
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
        lblTimeout.Tag = "SetCtlTimeout"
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
        lblPollingInterval.Tag = "SetCtlPollingInterval"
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
        chkAutoConnect.Tag = "SetCtlAutoConnect"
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
        chkReconnectAutomatically.Tag = "SetCtlReconnectAuto"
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
        grpCommunication.Tag = "SetCtlGrpComm"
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
        chkPingBeforeConnecting.Tag = "SetCtlPingBefore"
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
        lblMaxReconnectAttempts.Tag = "SetCtlMaxReconnect"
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
        lblReconnectDelay.Tag = "SetCtlReconnectDelay"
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
        chkEnableKeepAlive.Tag = "SetCtlKeepAlive"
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
        lblConnectionPreviewTitle.Tag = "SetCtlConnPreview"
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
        grpApplication.Tag = "SetCtlGrpApp"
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
        lblMaxLogEntries.Tag = "SetCtlMaxLogEntries"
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
        lblMaxAlarmHistory.Tag = "SetCtlMaxAlarmHistory"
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
        chkConfirmBeforeDisconnect.Tag = "SetCtlConfirmDisconnect"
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
        grpTestConnection.Tag = "SetCtlGrpTest"
        grpTestConnection.Text = "Test Connection"
        '
        ' btnTestConnection
        '
        btnTestConnection.Font = New Font("Segoe UI", 9.0F)
        btnTestConnection.Location = New Point(20, 32)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(160, 32)
        btnTestConnection.TabIndex = 0
        btnTestConnection.Tag = "SetCtlBtnTestConn"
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
        btnSave.BackColor = AppColors.Primary
        btnSave.Cursor = Cursors.Hand
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(20, 590)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(130, 34)
        btnSave.TabIndex = 5
        btnSave.Tag = "SetCtlBtnSave"
        btnSave.Text = "Save Settings"
        btnSave.UseVisualStyleBackColor = False
        '
        ' btnApply
        '
        btnApply.Font = New Font("Segoe UI", 9.0F)
        btnApply.Location = New Point(160, 590)
        btnApply.Name = "btnApply"
        btnApply.Size = New Size(110, 34)
        btnApply.TabIndex = 6
        btnApply.Tag = "SetCtlBtnApply"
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
        btnCancel.Tag = "SetCtlBtnCancel"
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
        btnRestoreDefaults.Tag = "SetCtlBtnRestore"
        btnRestoreDefaults.Text = "Restore Defaults"
        btnRestoreDefaults.UseVisualStyleBackColor = True
        '
        ' btnTestTiaConnection
        '
        btnTestTiaConnection.Font = New Font("Segoe UI", 9.0F)
        btnTestTiaConnection.Location = New Point(20, 20)
        btnTestTiaConnection.Name = "btnTestTiaConnection"
        btnTestTiaConnection.Size = New Size(180, 34)
        btnTestTiaConnection.TabIndex = 0
        btnTestTiaConnection.Tag = "SetCtlBtnTiaTest"
        btnTestTiaConnection.Text = "Test TIA Connection"
        btnTestTiaConnection.UseVisualStyleBackColor = True
        '
        ' btnOpenTiaProject
        '
        btnOpenTiaProject.Font = New Font("Segoe UI", 9.0F)
        btnOpenTiaProject.Location = New Point(210, 20)
        btnOpenTiaProject.Name = "btnOpenTiaProject"
        btnOpenTiaProject.Size = New Size(160, 34)
        btnOpenTiaProject.TabIndex = 1
        btnOpenTiaProject.Tag = "SetCtlBtnOpenTia"
        btnOpenTiaProject.Text = "Open TIA Project"
        btnOpenTiaProject.UseVisualStyleBackColor = True
        '
        ' btnCloseTiaProject
        '
        btnCloseTiaProject.Font = New Font("Segoe UI", 9.0F)
        btnCloseTiaProject.Location = New Point(380, 20)
        btnCloseTiaProject.Name = "btnCloseTiaProject"
        btnCloseTiaProject.Size = New Size(140, 34)
        btnCloseTiaProject.TabIndex = 2
        btnCloseTiaProject.Tag = "SetCtlBtnCloseTia"
        btnCloseTiaProject.Text = "Close Project"
        btnCloseTiaProject.UseVisualStyleBackColor = True
        '
        ' btnBrowseDevices
        '
        btnBrowseDevices.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDevices.Location = New Point(530, 20)
        btnBrowseDevices.Name = "btnBrowseDevices"
        btnBrowseDevices.Size = New Size(140, 34)
        btnBrowseDevices.TabIndex = 3
        btnBrowseDevices.Tag = "SetCtlBtnBrowseDev"
        btnBrowseDevices.Text = "Browse Devices"
        btnBrowseDevices.UseVisualStyleBackColor = True
        '
        ' btnBrowseProgramBlocks
        '
        btnBrowseProgramBlocks.Font = New Font("Segoe UI", 9.0F)
        btnBrowseProgramBlocks.Location = New Point(680, 20)
        btnBrowseProgramBlocks.Name = "btnBrowseProgramBlocks"
        btnBrowseProgramBlocks.Size = New Size(180, 34)
        btnBrowseProgramBlocks.TabIndex = 4
        btnBrowseProgramBlocks.Tag = "SetCtlBtnBrowseProg"
        btnBrowseProgramBlocks.Text = "Browse Program Blocks"
        btnBrowseProgramBlocks.UseVisualStyleBackColor = True
        '
        ' btnBrowseDataBlocks
        '
        btnBrowseDataBlocks.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDataBlocks.Location = New Point(20, 70)
        btnBrowseDataBlocks.Name = "btnBrowseDataBlocks"
        btnBrowseDataBlocks.Size = New Size(160, 34)
        btnBrowseDataBlocks.TabIndex = 5
        btnBrowseDataBlocks.Tag = "SetCtlBtnBrowseDb"
        btnBrowseDataBlocks.Text = "Browse Data Blocks"
        btnBrowseDataBlocks.UseVisualStyleBackColor = True
        '
        ' btnBrowseDbMembers
        '
        btnBrowseDbMembers.Font = New Font("Segoe UI", 9.0F)
        btnBrowseDbMembers.Location = New Point(190, 70)
        btnBrowseDbMembers.Name = "btnBrowseDbMembers"
        btnBrowseDbMembers.Size = New Size(160, 34)
        btnBrowseDbMembers.TabIndex = 6
        btnBrowseDbMembers.Tag = "SetCtlBtnBrowseDbMem"
        btnBrowseDbMembers.Text = "Browse DB Members"
        btnBrowseDbMembers.UseVisualStyleBackColor = True
        '
        ' btnImportFromTia
        '
        btnImportFromTia.Font = New Font("Segoe UI", 9.0F)
        btnImportFromTia.Location = New Point(360, 70)
        btnImportFromTia.Name = "btnImportFromTia"
        btnImportFromTia.Size = New Size(160, 34)
        btnImportFromTia.TabIndex = 7
        btnImportFromTia.Tag = "SetCtlBtnImportTia"
        btnImportFromTia.Text = "Import from TIA"
        btnImportFromTia.UseVisualStyleBackColor = True
        '
        ' btnPreviewSynchronization
        '
        btnPreviewSynchronization.Font = New Font("Segoe UI", 9.0F)
        btnPreviewSynchronization.Location = New Point(530, 70)
        btnPreviewSynchronization.Name = "btnPreviewSynchronization"
        btnPreviewSynchronization.Size = New Size(180, 34)
        btnPreviewSynchronization.TabIndex = 8
        btnPreviewSynchronization.Tag = "SetCtlBtnPreviewSync"
        btnPreviewSynchronization.Text = "Preview Synchronization"
        btnPreviewSynchronization.UseVisualStyleBackColor = True
        '
        ' btnExecuteSynchronization
        '
        btnExecuteSynchronization.Font = New Font("Segoe UI", 9.0F)
        btnExecuteSynchronization.Location = New Point(720, 70)
        btnExecuteSynchronization.Name = "btnExecuteSynchronization"
        btnExecuteSynchronization.Size = New Size(180, 34)
        btnExecuteSynchronization.TabIndex = 9
        btnExecuteSynchronization.Tag = "SetCtlBtnExecSync"
        btnExecuteSynchronization.Text = "Execute Synchronization"
        btnExecuteSynchronization.UseVisualStyleBackColor = True
        '
        ' btnBrowsePlcs
        '
        btnBrowsePlcs.Font = New Font("Segoe UI", 9.0F)
        btnBrowsePlcs.Location = New Point(910, 70)
        btnBrowsePlcs.Name = "btnBrowsePlcs"
        btnBrowsePlcs.Size = New Size(130, 34)
        btnBrowsePlcs.TabIndex = 10
        btnBrowsePlcs.Tag = "SetCtlBtnBrowsePlcs"
        btnBrowsePlcs.Text = "Browse PLCs"
        btnBrowsePlcs.UseVisualStyleBackColor = True
        '
        ' pnlConnectionCategory
        '
        ' Holds this app's original, hand-rolled PLC connection settings
        ' (IP/Rack/Slot/Timeout/Polling, saved through SettingsService/
        ' PLCSettings) completely unchanged - only its parent changed, from
        ' Me directly to this category page, so it can sit alongside the
        ' newer Controls/Settings/*.vb categories below in the same nav.
        pnlConnectionCategory.AutoScroll = True
        pnlConnectionCategory.BackColor = Color.FromArgb(214, 230, 250)
        pnlConnectionCategory.Controls.Add(grpConnection)
        pnlConnectionCategory.Controls.Add(grpCommunication)
        pnlConnectionCategory.Controls.Add(grpApplication)
        pnlConnectionCategory.Controls.Add(grpTestConnection)
        pnlConnectionCategory.Controls.Add(lblStatusMessage)
        pnlConnectionCategory.Controls.Add(btnSave)
        pnlConnectionCategory.Controls.Add(btnApply)
        pnlConnectionCategory.Controls.Add(btnCancel)
        pnlConnectionCategory.Controls.Add(btnRestoreDefaults)
        pnlConnectionCategory.Dock = DockStyle.Fill
        pnlConnectionCategory.Location = New Point(0, 0)
        pnlConnectionCategory.Name = "pnlConnectionCategory"
        pnlConnectionCategory.Size = New Size(400, 300)
        pnlConnectionCategory.TabIndex = 0
        '
        ' pnlTiaCategory
        '
        ' The existing TIA Openness diagnostic buttons, unchanged - only
        ' their parent and on-screen position changed (they now sit at the
        ' top of their own category page instead of far down the old single
        ' long PLC Connection page).
        pnlTiaCategory.AutoScroll = True
        pnlTiaCategory.BackColor = Color.FromArgb(214, 230, 250)
        pnlTiaCategory.Controls.Add(btnTestTiaConnection)
        pnlTiaCategory.Controls.Add(btnOpenTiaProject)
        pnlTiaCategory.Controls.Add(btnCloseTiaProject)
        pnlTiaCategory.Controls.Add(btnBrowseDevices)
        pnlTiaCategory.Controls.Add(btnBrowseProgramBlocks)
        pnlTiaCategory.Controls.Add(btnBrowseDataBlocks)
        pnlTiaCategory.Controls.Add(btnBrowseDbMembers)
        pnlTiaCategory.Controls.Add(btnImportFromTia)
        pnlTiaCategory.Controls.Add(btnPreviewSynchronization)
        pnlTiaCategory.Controls.Add(btnExecuteSynchronization)
        pnlTiaCategory.Controls.Add(btnBrowsePlcs)
        pnlTiaCategory.Dock = DockStyle.Fill
        pnlTiaCategory.Location = New Point(0, 0)
        pnlTiaCategory.Name = "pnlTiaCategory"
        pnlTiaCategory.Size = New Size(400, 300)
        pnlTiaCategory.TabIndex = 0
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1300, 88)
        pnlHeader.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 18)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(100, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "SetCtlPageTitle"
        lblPageTitle.Text = "Settings"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 52)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(420, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "SetCtlPageDescription"
        lblPageDescription.Text = "PLC connection, application behavior, and appearance."
        '
        ' pnlBody
        '
        pnlBody.Controls.Add(pnlCategoryContent)
        pnlBody.Controls.Add(pnlCategoryNav)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(0, 88)
        pnlBody.Name = "pnlBody"
        pnlBody.Size = New Size(1300, 685)
        pnlBody.TabIndex = 1
        '
        ' pnlCategoryNav
        '
        ' Category Label buttons are added here in code-behind
        ' (BuildCategories/BuildNavLabel) - same data-driven, one-call-per-
        ' category shape SettingsForm.vb already used for its own nav.
        pnlCategoryNav.BackColor = Color.FromArgb(45, 45, 48)
        pnlCategoryNav.Dock = DockStyle.Left
        pnlCategoryNav.Location = New Point(0, 0)
        pnlCategoryNav.Name = "pnlCategoryNav"
        pnlCategoryNav.Size = New Size(230, 685)
        pnlCategoryNav.TabIndex = 0
        '
        ' pnlCategoryContent
        '
        pnlCategoryContent.BackColor = Color.FromArgb(214, 230, 250)
        pnlCategoryContent.Controls.Add(pnlCategoryPageHost)
        pnlCategoryContent.Controls.Add(pnlCategoryFooter)
        pnlCategoryContent.Controls.Add(lblCategoryTitle)
        pnlCategoryContent.Dock = DockStyle.Fill
        pnlCategoryContent.Location = New Point(230, 0)
        pnlCategoryContent.Name = "pnlCategoryContent"
        pnlCategoryContent.Size = New Size(1070, 685)
        pnlCategoryContent.TabIndex = 1
        '
        ' lblCategoryTitle
        '
        lblCategoryTitle.BackColor = Color.White
        lblCategoryTitle.Dock = DockStyle.Top
        lblCategoryTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblCategoryTitle.ForeColor = Color.Black
        lblCategoryTitle.Height = 50
        lblCategoryTitle.Padding = New Padding(20, 14, 0, 0)
        lblCategoryTitle.Name = "lblCategoryTitle"
        lblCategoryTitle.TabIndex = 0
        lblCategoryTitle.Text = "PLC Connection"
        '
        ' pnlCategoryFooter
        '
        pnlCategoryFooter.BackColor = Color.White
        pnlCategoryFooter.Controls.Add(lblCategoryStatus)
        pnlCategoryFooter.Controls.Add(btnCategoryApply)
        pnlCategoryFooter.Dock = DockStyle.Bottom
        pnlCategoryFooter.Height = 60
        pnlCategoryFooter.Name = "pnlCategoryFooter"
        pnlCategoryFooter.Padding = New Padding(20, 12, 20, 12)
        pnlCategoryFooter.TabIndex = 2
        '
        ' btnCategoryApply
        '
        btnCategoryApply.BackColor = AppColors.Primary
        btnCategoryApply.Cursor = Cursors.Hand
        btnCategoryApply.Dock = DockStyle.Left
        btnCategoryApply.FlatStyle = FlatStyle.Flat
        btnCategoryApply.Font = New Font("Segoe UI", 9.0F)
        btnCategoryApply.ForeColor = Color.White
        btnCategoryApply.Name = "btnCategoryApply"
        btnCategoryApply.Tag = "BtnApply"
        btnCategoryApply.Text = "Apply"
        btnCategoryApply.UseVisualStyleBackColor = False
        btnCategoryApply.Width = 130
        '
        ' lblCategoryStatus
        '
        lblCategoryStatus.Dock = DockStyle.Fill
        lblCategoryStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblCategoryStatus.Name = "lblCategoryStatus"
        lblCategoryStatus.Padding = New Padding(16, 8, 0, 0)
        lblCategoryStatus.TabIndex = 1
        '
        ' pnlCategoryPageHost
        '
        ' The currently selected category's page is Controls.Clear()'d and
        ' re-Add()'d here on every nav click (see ShowCategory) - the title
        ' bar and footer above/below it are never touched by that swap.
        pnlCategoryPageHost.AutoScroll = True
        pnlCategoryPageHost.Dock = DockStyle.Fill
        pnlCategoryPageHost.Name = "pnlCategoryPageHost"
        pnlCategoryPageHost.TabIndex = 1
        '
        ' SettingsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlBody)
        Controls.Add(pnlHeader)
        Name = "SettingsControl"
        Size = New Size(1300, 773)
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
        pnlConnectionCategory.ResumeLayout(False)
        pnlTiaCategory.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlBody.ResumeLayout(False)
        pnlCategoryContent.ResumeLayout(False)
        pnlCategoryFooter.ResumeLayout(False)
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
    Friend WithEvents btnExecuteSynchronization As Button
    Friend WithEvents btnBrowsePlcs As Button
    Friend WithEvents pnlConnectionCategory As Panel
    Friend WithEvents pnlTiaCategory As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlBody As Panel
    Friend WithEvents pnlCategoryNav As Panel
    Friend WithEvents pnlCategoryContent As Panel
    Friend WithEvents lblCategoryTitle As Label
    Friend WithEvents pnlCategoryFooter As Panel
    Friend WithEvents btnCategoryApply As Button
    Friend WithEvents lblCategoryStatus As Label
    Friend WithEvents pnlCategoryPageHost As Panel

End Class
