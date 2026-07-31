<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DiagnosticsControl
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
        grpStatusIndicator = New GroupBox()
        pnlStatusLed = New Panel()
        lblStatusText = New Label()
        lblStatusDetail = New Label()
        grpGeneral = New GroupBox()
        lblPlcNameTitle = New Label()
        lblPlcNameValue = New Label()
        lblCpuTypeTitle = New Label()
        lblCpuTypeValue = New Label()
        lblPlcFamilyTitle = New Label()
        lblPlcFamilyValue = New Label()
        lblCommDriverTitle = New Label()
        lblCommDriverValue = New Label()
        lblConnTypeTitle = New Label()
        lblConnTypeValue = New Label()
        grpNetwork = New GroupBox()
        lblIpAddressTitle = New Label()
        lblIpAddressValue = New Label()
        lblRackTitle = New Label()
        lblRackValue = New Label()
        lblSlotTitle = New Label()
        lblSlotValue = New Label()
        lblCommTimeoutTitle = New Label()
        lblCommTimeoutValue = New Label()
        lblKeepAliveTitle = New Label()
        lblKeepAliveValue = New Label()
        grpSystemHealth = New GroupBox()
        lblHealthTitle = New Label()
        lblHealthValue = New Label()
        lblAlarmStatusTitle = New Label()
        lblAlarmStatusValue = New Label()
        lblActiveAlarmCountTitle = New Label()
        lblActiveAlarmCountValue = New Label()
        grpConnection = New GroupBox()
        lblConnStateTitle = New Label()
        lblConnStateValue = New Label()
        lblConnectedSinceTitle = New Label()
        lblConnectedSinceValue = New Label()
        lblConnectionTimeTitle = New Label()
        lblConnectionTimeValue = New Label()
        lblLastCommTitle = New Label()
        lblLastCommValue = New Label()
        lblLastReadTitle = New Label()
        lblLastReadValue = New Label()
        lblLastWriteTitle = New Label()
        lblLastWriteValue = New Label()
        grpDeviceInfo = New GroupBox()
        lblFirmwareTitle = New Label()
        lblFirmwareValue = New Label()
        lblHardwareTitle = New Label()
        lblHardwareValue = New Label()
        lblOrderNumberTitle = New Label()
        lblOrderNumberValue = New Label()
        lblSerialNumberTitle = New Label()
        lblSerialNumberValue = New Label()
        lblManufacturerTitle = New Label()
        lblManufacturerValue = New Label()
        lblModuleNameTitle = New Label()
        lblModuleNameValue = New Label()
        grpCommunicationInfo = New GroupBox()
        lblPollingStatusTitle = New Label()
        lblPollingStatusValue = New Label()
        lblPollingTitle = New Label()
        lblPollingValue = New Label()
        lblPingTitle = New Label()
        lblPingValue = New Label()
        lblLatencyTitle = New Label()
        lblLatencyValue = New Label()
        lblReadTimeoutTitle = New Label()
        lblReadTimeoutValue = New Label()
        lblWriteTimeoutTitle = New Label()
        lblWriteTimeoutValue = New Label()
        grpNetworkQuality = New GroupBox()
        pnlQualityLed = New Panel()
        lblNetworkQualityValue = New Label()
        lblNetworkQualityDesc = New Label()
        lblCurrentPingTitle = New Label()
        lblCurrentPingValue = New Label()
        lblAvgPingTitle = New Label()
        lblAvgPingValue = New Label()
        lblMinPingTitle = New Label()
        lblMinPingValue = New Label()
        lblMaxPingTitle = New Label()
        lblMaxPingValue = New Label()
        lblCurrentLatencyTitle = New Label()
        lblCurrentLatencyValue = New Label()
        lblAvgLatencyTitle = New Label()
        lblAvgLatencyValue = New Label()
        lblPacketLossTitle = New Label()
        lblPacketLossValue = New Label()
        grpConnectionStatistics = New GroupBox()
        lblTotalAttemptsTitle = New Label()
        lblTotalAttemptsValue = New Label()
        lblSuccessfulConnTitle = New Label()
        lblSuccessfulConnValue = New Label()
        lblFailedConnTitle = New Label()
        lblFailedConnValue = New Label()
        lblAutoReconnectCountTitle = New Label()
        lblAutoReconnectCountValue = New Label()
        lblManualConnectCountTitle = New Label()
        lblManualConnectCountValue = New Label()
        lblManualDisconnectCountTitle = New Label()
        lblManualDisconnectCountValue = New Label()
        lblConnectionLossCountTitle = New Label()
        lblConnectionLossCountValue = New Label()
        lblSessionUptimeTitle = New Label()
        lblSessionUptimeValue = New Label()
        lblTotalConnectedTimeTitle = New Label()
        lblTotalConnectedTimeValue = New Label()
        lblLongestConnDurationTitle = New Label()
        lblLongestConnDurationValue = New Label()
        lblAvgConnDurationTitle = New Label()
        lblAvgConnDurationValue = New Label()
        lblLastDisconnectTimeTitle = New Label()
        lblLastDisconnectTimeValue = New Label()
        grpCommunicationErrors = New GroupBox()
        lblTotalCommErrorsTitle = New Label()
        lblTotalCommErrorsValue = New Label()
        lblReadErrorsTitle = New Label()
        lblReadErrorsValue = New Label()
        lblWriteErrorsTitle = New Label()
        lblWriteErrorsValue = New Label()
        lblTimeoutErrorsTitle = New Label()
        lblTimeoutErrorsValue = New Label()
        lblConnectionErrorsTitle = New Label()
        lblConnectionErrorsValue = New Label()
        lblReconnectFailuresTitle = New Label()
        lblReconnectFailuresValue = New Label()
        lblProtocolErrorsTitle = New Label()
        lblProtocolErrorsValue = New Label()
        lblLastErrorTypeTitle = New Label()
        lblLastErrorTypeValue = New Label()
        lblLastErrorTimeTitle = New Label()
        lblLastErrorTimeValue = New Label()
        lblLastErrorMessageTitle = New Label()
        lblLastErrorMessageValue = New Label()
        grpReadWritePerformance = New GroupBox()
        lblReadPerfHeader = New Label()
        lblTotalReadOpsTitle = New Label()
        lblTotalReadOpsValue = New Label()
        lblSuccessfulReadsTitle = New Label()
        lblSuccessfulReadsValue = New Label()
        lblFailedReadsTitle = New Label()
        lblFailedReadsValue = New Label()
        lblAvgReadTimeTitle = New Label()
        lblAvgReadTimeValue = New Label()
        lblMinReadTimeTitle = New Label()
        lblMinReadTimeValue = New Label()
        lblMaxReadTimeTitle = New Label()
        lblMaxReadTimeValue = New Label()
        lblCurrentReadTimeTitle = New Label()
        lblCurrentReadTimeValue = New Label()
        lblWritePerfHeader = New Label()
        lblTotalWriteOpsTitle = New Label()
        lblTotalWriteOpsValue = New Label()
        lblSuccessfulWritesTitle = New Label()
        lblSuccessfulWritesValue = New Label()
        lblFailedWritesTitle = New Label()
        lblFailedWritesValue = New Label()
        lblAvgWriteTimeTitle = New Label()
        lblAvgWriteTimeValue = New Label()
        lblMinWriteTimeTitle = New Label()
        lblMinWriteTimeValue = New Label()
        lblMaxWriteTimeTitle = New Label()
        lblMaxWriteTimeValue = New Label()
        lblCurrentWriteTimeTitle = New Label()
        lblCurrentWriteTimeValue = New Label()
        grpStatusIndicator.SuspendLayout()
        grpGeneral.SuspendLayout()
        grpNetwork.SuspendLayout()
        grpSystemHealth.SuspendLayout()
        grpConnection.SuspendLayout()
        grpDeviceInfo.SuspendLayout()
        grpCommunicationInfo.SuspendLayout()
        grpNetworkQuality.SuspendLayout()
        grpConnectionStatistics.SuspendLayout()
        grpCommunicationErrors.SuspendLayout()
        grpReadWritePerformance.SuspendLayout()
        SuspendLayout()
        '
        ' grpStatusIndicator
        '
        grpStatusIndicator.Controls.Add(pnlStatusLed)
        grpStatusIndicator.Controls.Add(lblStatusText)
        grpStatusIndicator.Controls.Add(lblStatusDetail)
        grpStatusIndicator.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpStatusIndicator.Location = New Point(20, 20)
        grpStatusIndicator.Name = "grpStatusIndicator"
        grpStatusIndicator.Size = New Size(400, 180)
        grpStatusIndicator.TabIndex = 0
        grpStatusIndicator.TabStop = False
        grpStatusIndicator.Text = "Connection Status"
        '
        ' pnlStatusLed
        '
        pnlStatusLed.Location = New Point(30, 40)
        pnlStatusLed.Name = "pnlStatusLed"
        pnlStatusLed.Size = New Size(70, 70)
        pnlStatusLed.TabIndex = 0
        '
        ' lblStatusText
        '
        lblStatusText.AutoSize = False
        lblStatusText.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblStatusText.Location = New Point(120, 45)
        lblStatusText.Name = "lblStatusText"
        lblStatusText.Size = New Size(260, 50)
        lblStatusText.TabIndex = 1
        lblStatusText.Text = "DISCONNECTED"
        lblStatusText.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblStatusDetail
        '
        lblStatusDetail.AutoSize = False
        lblStatusDetail.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblStatusDetail.ForeColor = Color.DimGray
        lblStatusDetail.Location = New Point(30, 125)
        lblStatusDetail.Name = "lblStatusDetail"
        lblStatusDetail.Size = New Size(350, 40)
        lblStatusDetail.TabIndex = 2
        lblStatusDetail.Text = ""
        '
        ' grpGeneral
        '
        grpGeneral.Controls.Add(lblPlcNameTitle)
        grpGeneral.Controls.Add(lblPlcNameValue)
        grpGeneral.Controls.Add(lblCpuTypeTitle)
        grpGeneral.Controls.Add(lblCpuTypeValue)
        grpGeneral.Controls.Add(lblPlcFamilyTitle)
        grpGeneral.Controls.Add(lblPlcFamilyValue)
        grpGeneral.Controls.Add(lblCommDriverTitle)
        grpGeneral.Controls.Add(lblCommDriverValue)
        grpGeneral.Controls.Add(lblConnTypeTitle)
        grpGeneral.Controls.Add(lblConnTypeValue)
        grpGeneral.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpGeneral.Location = New Point(440, 20)
        grpGeneral.Name = "grpGeneral"
        grpGeneral.Size = New Size(380, 200)
        grpGeneral.TabIndex = 1
        grpGeneral.TabStop = False
        grpGeneral.Text = "General"
        '
        ' lblPlcNameTitle
        '
        lblPlcNameTitle.AutoSize = True
        lblPlcNameTitle.Font = New Font("Segoe UI", 9.0F)
        lblPlcNameTitle.Location = New Point(20, 35)
        lblPlcNameTitle.Name = "lblPlcNameTitle"
        lblPlcNameTitle.Size = New Size(72, 15)
        lblPlcNameTitle.TabIndex = 0
        lblPlcNameTitle.Text = "PLC Name :"
        '
        ' lblPlcNameValue
        '
        lblPlcNameValue.AutoSize = True
        lblPlcNameValue.Font = New Font("Segoe UI", 9.0F)
        lblPlcNameValue.ForeColor = Color.Gray
        lblPlcNameValue.Location = New Point(200, 35)
        lblPlcNameValue.Name = "lblPlcNameValue"
        lblPlcNameValue.Size = New Size(84, 15)
        lblPlcNameValue.TabIndex = 1
        lblPlcNameValue.Text = "Not Available"
        '
        ' lblCpuTypeTitle
        '
        lblCpuTypeTitle.AutoSize = True
        lblCpuTypeTitle.Font = New Font("Segoe UI", 9.0F)
        lblCpuTypeTitle.Location = New Point(20, 71)
        lblCpuTypeTitle.Name = "lblCpuTypeTitle"
        lblCpuTypeTitle.Size = New Size(72, 15)
        lblCpuTypeTitle.TabIndex = 2
        lblCpuTypeTitle.Text = "CPU Type :"
        '
        ' lblCpuTypeValue
        '
        lblCpuTypeValue.AutoSize = True
        lblCpuTypeValue.Font = New Font("Segoe UI", 9.0F)
        lblCpuTypeValue.Location = New Point(200, 71)
        lblCpuTypeValue.Name = "lblCpuTypeValue"
        lblCpuTypeValue.Size = New Size(17, 15)
        lblCpuTypeValue.TabIndex = 3
        lblCpuTypeValue.Text = "--"
        '
        ' lblPlcFamilyTitle
        '
        lblPlcFamilyTitle.AutoSize = True
        lblPlcFamilyTitle.Font = New Font("Segoe UI", 9.0F)
        lblPlcFamilyTitle.Location = New Point(20, 107)
        lblPlcFamilyTitle.Name = "lblPlcFamilyTitle"
        lblPlcFamilyTitle.Size = New Size(76, 15)
        lblPlcFamilyTitle.TabIndex = 4
        lblPlcFamilyTitle.Text = "PLC Family :"
        '
        ' lblPlcFamilyValue
        '
        lblPlcFamilyValue.AutoSize = True
        lblPlcFamilyValue.Font = New Font("Segoe UI", 9.0F)
        lblPlcFamilyValue.Location = New Point(200, 107)
        lblPlcFamilyValue.Name = "lblPlcFamilyValue"
        lblPlcFamilyValue.Size = New Size(17, 15)
        lblPlcFamilyValue.TabIndex = 5
        lblPlcFamilyValue.Text = "--"
        '
        ' lblCommDriverTitle
        '
        lblCommDriverTitle.AutoSize = True
        lblCommDriverTitle.Font = New Font("Segoe UI", 9.0F)
        lblCommDriverTitle.Location = New Point(20, 143)
        lblCommDriverTitle.Name = "lblCommDriverTitle"
        lblCommDriverTitle.Size = New Size(140, 15)
        lblCommDriverTitle.TabIndex = 6
        lblCommDriverTitle.Text = "Communication Driver :"
        '
        ' lblCommDriverValue
        '
        lblCommDriverValue.AutoSize = True
        lblCommDriverValue.Font = New Font("Segoe UI", 9.0F)
        lblCommDriverValue.Location = New Point(200, 143)
        lblCommDriverValue.Name = "lblCommDriverValue"
        lblCommDriverValue.Size = New Size(160, 15)
        lblCommDriverValue.TabIndex = 7
        lblCommDriverValue.Text = "S7.Net (S7 / ISO-on-TCP)"
        '
        ' lblConnTypeTitle
        '
        lblConnTypeTitle.AutoSize = True
        lblConnTypeTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnTypeTitle.Location = New Point(20, 179)
        lblConnTypeTitle.Name = "lblConnTypeTitle"
        lblConnTypeTitle.Size = New Size(100, 15)
        lblConnTypeTitle.TabIndex = 8
        lblConnTypeTitle.Text = "Connection Type :"
        '
        ' lblConnTypeValue
        '
        lblConnTypeValue.AutoSize = True
        lblConnTypeValue.Font = New Font("Segoe UI", 9.0F)
        lblConnTypeValue.Location = New Point(200, 179)
        lblConnTypeValue.Name = "lblConnTypeValue"
        lblConnTypeValue.Size = New Size(110, 15)
        lblConnTypeValue.TabIndex = 9
        lblConnTypeValue.Text = "Ethernet (TCP/IP)"
        '
        ' grpNetwork
        '
        grpNetwork.Controls.Add(lblIpAddressTitle)
        grpNetwork.Controls.Add(lblIpAddressValue)
        grpNetwork.Controls.Add(lblRackTitle)
        grpNetwork.Controls.Add(lblRackValue)
        grpNetwork.Controls.Add(lblSlotTitle)
        grpNetwork.Controls.Add(lblSlotValue)
        grpNetwork.Controls.Add(lblCommTimeoutTitle)
        grpNetwork.Controls.Add(lblCommTimeoutValue)
        grpNetwork.Controls.Add(lblKeepAliveTitle)
        grpNetwork.Controls.Add(lblKeepAliveValue)
        grpNetwork.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpNetwork.Location = New Point(840, 20)
        grpNetwork.Name = "grpNetwork"
        grpNetwork.Size = New Size(380, 200)
        grpNetwork.TabIndex = 2
        grpNetwork.TabStop = False
        grpNetwork.Text = "Network"
        '
        ' lblIpAddressTitle
        '
        lblIpAddressTitle.AutoSize = True
        lblIpAddressTitle.Font = New Font("Segoe UI", 9.0F)
        lblIpAddressTitle.Location = New Point(20, 35)
        lblIpAddressTitle.Name = "lblIpAddressTitle"
        lblIpAddressTitle.Size = New Size(96, 15)
        lblIpAddressTitle.TabIndex = 0
        lblIpAddressTitle.Text = "PLC IP Address :"
        '
        ' lblIpAddressValue
        '
        lblIpAddressValue.AutoSize = True
        lblIpAddressValue.Font = New Font("Segoe UI", 9.0F)
        lblIpAddressValue.Location = New Point(200, 35)
        lblIpAddressValue.Name = "lblIpAddressValue"
        lblIpAddressValue.Size = New Size(17, 15)
        lblIpAddressValue.TabIndex = 1
        lblIpAddressValue.Text = "--"
        '
        ' lblRackTitle
        '
        lblRackTitle.AutoSize = True
        lblRackTitle.Font = New Font("Segoe UI", 9.0F)
        lblRackTitle.Location = New Point(20, 71)
        lblRackTitle.Name = "lblRackTitle"
        lblRackTitle.Size = New Size(38, 15)
        lblRackTitle.TabIndex = 2
        lblRackTitle.Text = "Rack :"
        '
        ' lblRackValue
        '
        lblRackValue.AutoSize = True
        lblRackValue.Font = New Font("Segoe UI", 9.0F)
        lblRackValue.Location = New Point(200, 71)
        lblRackValue.Name = "lblRackValue"
        lblRackValue.Size = New Size(17, 15)
        lblRackValue.TabIndex = 3
        lblRackValue.Text = "--"
        '
        ' lblSlotTitle
        '
        lblSlotTitle.AutoSize = True
        lblSlotTitle.Font = New Font("Segoe UI", 9.0F)
        lblSlotTitle.Location = New Point(20, 107)
        lblSlotTitle.Name = "lblSlotTitle"
        lblSlotTitle.Size = New Size(30, 15)
        lblSlotTitle.TabIndex = 4
        lblSlotTitle.Text = "Slot :"
        '
        ' lblSlotValue
        '
        lblSlotValue.AutoSize = True
        lblSlotValue.Font = New Font("Segoe UI", 9.0F)
        lblSlotValue.Location = New Point(200, 107)
        lblSlotValue.Name = "lblSlotValue"
        lblSlotValue.Size = New Size(17, 15)
        lblSlotValue.TabIndex = 5
        lblSlotValue.Text = "--"
        '
        ' lblCommTimeoutTitle
        '
        lblCommTimeoutTitle.AutoSize = True
        lblCommTimeoutTitle.Font = New Font("Segoe UI", 9.0F)
        lblCommTimeoutTitle.Location = New Point(20, 143)
        lblCommTimeoutTitle.Name = "lblCommTimeoutTitle"
        lblCommTimeoutTitle.Size = New Size(150, 15)
        lblCommTimeoutTitle.TabIndex = 6
        lblCommTimeoutTitle.Text = "Communication Timeout :"
        '
        ' lblCommTimeoutValue
        '
        lblCommTimeoutValue.AutoSize = True
        lblCommTimeoutValue.Font = New Font("Segoe UI", 9.0F)
        lblCommTimeoutValue.Location = New Point(200, 143)
        lblCommTimeoutValue.Name = "lblCommTimeoutValue"
        lblCommTimeoutValue.Size = New Size(17, 15)
        lblCommTimeoutValue.TabIndex = 7
        lblCommTimeoutValue.Text = "--"
        '
        ' lblKeepAliveTitle
        '
        lblKeepAliveTitle.AutoSize = True
        lblKeepAliveTitle.Font = New Font("Segoe UI", 9.0F)
        lblKeepAliveTitle.Location = New Point(20, 179)
        lblKeepAliveTitle.Name = "lblKeepAliveTitle"
        lblKeepAliveTitle.Size = New Size(130, 15)
        lblKeepAliveTitle.TabIndex = 8
        lblKeepAliveTitle.Text = "Keep Alive Enabled :"
        '
        ' lblKeepAliveValue
        '
        lblKeepAliveValue.AutoSize = True
        lblKeepAliveValue.Font = New Font("Segoe UI", 9.0F)
        lblKeepAliveValue.Location = New Point(200, 179)
        lblKeepAliveValue.Name = "lblKeepAliveValue"
        lblKeepAliveValue.Size = New Size(17, 15)
        lblKeepAliveValue.TabIndex = 9
        lblKeepAliveValue.Text = "--"
        '
        ' grpSystemHealth
        '
        grpSystemHealth.Controls.Add(lblHealthTitle)
        grpSystemHealth.Controls.Add(lblHealthValue)
        grpSystemHealth.Controls.Add(lblAlarmStatusTitle)
        grpSystemHealth.Controls.Add(lblAlarmStatusValue)
        grpSystemHealth.Controls.Add(lblActiveAlarmCountTitle)
        grpSystemHealth.Controls.Add(lblActiveAlarmCountValue)
        grpSystemHealth.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpSystemHealth.Location = New Point(20, 240)
        grpSystemHealth.Name = "grpSystemHealth"
        grpSystemHealth.Size = New Size(400, 150)
        grpSystemHealth.TabIndex = 3
        grpSystemHealth.TabStop = False
        grpSystemHealth.Text = "System Health"
        '
        ' lblHealthTitle
        '
        lblHealthTitle.AutoSize = True
        lblHealthTitle.Font = New Font("Segoe UI", 9.0F)
        lblHealthTitle.Location = New Point(20, 35)
        lblHealthTitle.Name = "lblHealthTitle"
        lblHealthTitle.Size = New Size(89, 15)
        lblHealthTitle.TabIndex = 0
        lblHealthTitle.Text = "System Health :"
        '
        ' lblHealthValue
        '
        lblHealthValue.AutoSize = True
        lblHealthValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblHealthValue.ForeColor = Color.Green
        lblHealthValue.Location = New Point(190, 35)
        lblHealthValue.Name = "lblHealthValue"
        lblHealthValue.Size = New Size(94, 15)
        lblHealthValue.TabIndex = 1
        lblHealthValue.Text = "System Healthy"
        '
        ' lblAlarmStatusTitle
        '
        lblAlarmStatusTitle.AutoSize = True
        lblAlarmStatusTitle.Font = New Font("Segoe UI", 9.0F)
        lblAlarmStatusTitle.Location = New Point(20, 71)
        lblAlarmStatusTitle.Name = "lblAlarmStatusTitle"
        lblAlarmStatusTitle.Size = New Size(80, 15)
        lblAlarmStatusTitle.TabIndex = 2
        lblAlarmStatusTitle.Text = "Alarm Status :"
        '
        ' lblAlarmStatusValue
        '
        lblAlarmStatusValue.AutoSize = True
        lblAlarmStatusValue.Font = New Font("Segoe UI", 9.0F)
        lblAlarmStatusValue.Location = New Point(190, 71)
        lblAlarmStatusValue.Name = "lblAlarmStatusValue"
        lblAlarmStatusValue.Size = New Size(57, 15)
        lblAlarmStatusValue.TabIndex = 3
        lblAlarmStatusValue.Text = "NORMAL"
        '
        ' lblActiveAlarmCountTitle
        '
        lblActiveAlarmCountTitle.AutoSize = True
        lblActiveAlarmCountTitle.Font = New Font("Segoe UI", 9.0F)
        lblActiveAlarmCountTitle.Location = New Point(20, 107)
        lblActiveAlarmCountTitle.Name = "lblActiveAlarmCountTitle"
        lblActiveAlarmCountTitle.Size = New Size(84, 15)
        lblActiveAlarmCountTitle.TabIndex = 4
        lblActiveAlarmCountTitle.Text = "Active Alarms :"
        '
        ' lblActiveAlarmCountValue
        '
        lblActiveAlarmCountValue.AutoSize = True
        lblActiveAlarmCountValue.Font = New Font("Segoe UI", 9.0F)
        lblActiveAlarmCountValue.Location = New Point(190, 107)
        lblActiveAlarmCountValue.Name = "lblActiveAlarmCountValue"
        lblActiveAlarmCountValue.Size = New Size(13, 15)
        lblActiveAlarmCountValue.TabIndex = 5
        lblActiveAlarmCountValue.Text = "0"
        '
        ' grpConnection
        '
        grpConnection.Controls.Add(lblConnStateTitle)
        grpConnection.Controls.Add(lblConnStateValue)
        grpConnection.Controls.Add(lblConnectedSinceTitle)
        grpConnection.Controls.Add(lblConnectedSinceValue)
        grpConnection.Controls.Add(lblConnectionTimeTitle)
        grpConnection.Controls.Add(lblConnectionTimeValue)
        grpConnection.Controls.Add(lblLastCommTitle)
        grpConnection.Controls.Add(lblLastCommValue)
        grpConnection.Controls.Add(lblLastReadTitle)
        grpConnection.Controls.Add(lblLastReadValue)
        grpConnection.Controls.Add(lblLastWriteTitle)
        grpConnection.Controls.Add(lblLastWriteValue)
        grpConnection.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpConnection.Location = New Point(440, 240)
        grpConnection.Name = "grpConnection"
        grpConnection.Size = New Size(380, 225)
        grpConnection.TabIndex = 4
        grpConnection.TabStop = False
        grpConnection.Text = "Connection"
        '
        ' lblConnStateTitle
        '
        lblConnStateTitle.AutoSize = True
        lblConnStateTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnStateTitle.Location = New Point(20, 35)
        lblConnStateTitle.Name = "lblConnStateTitle"
        lblConnStateTitle.Size = New Size(108, 15)
        lblConnStateTitle.TabIndex = 0
        lblConnStateTitle.Text = "Connection State :"
        '
        ' lblConnStateValue
        '
        lblConnStateValue.AutoSize = True
        lblConnStateValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblConnStateValue.Location = New Point(200, 35)
        lblConnStateValue.Name = "lblConnStateValue"
        lblConnStateValue.Size = New Size(90, 15)
        lblConnStateValue.TabIndex = 1
        lblConnStateValue.Text = "DISCONNECTED"
        '
        ' lblConnectedSinceTitle
        '
        lblConnectedSinceTitle.AutoSize = True
        lblConnectedSinceTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnectedSinceTitle.Location = New Point(20, 71)
        lblConnectedSinceTitle.Name = "lblConnectedSinceTitle"
        lblConnectedSinceTitle.Size = New Size(101, 15)
        lblConnectedSinceTitle.TabIndex = 2
        lblConnectedSinceTitle.Text = "Connected Since :"
        '
        ' lblConnectedSinceValue
        '
        lblConnectedSinceValue.AutoSize = True
        lblConnectedSinceValue.Font = New Font("Segoe UI", 9.0F)
        lblConnectedSinceValue.Location = New Point(200, 71)
        lblConnectedSinceValue.Name = "lblConnectedSinceValue"
        lblConnectedSinceValue.Size = New Size(17, 15)
        lblConnectedSinceValue.TabIndex = 3
        lblConnectedSinceValue.Text = "--"
        '
        ' lblConnectionTimeTitle
        '
        lblConnectionTimeTitle.AutoSize = True
        lblConnectionTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnectionTimeTitle.Location = New Point(20, 107)
        lblConnectionTimeTitle.Name = "lblConnectionTimeTitle"
        lblConnectionTimeTitle.Size = New Size(133, 15)
        lblConnectionTimeTitle.TabIndex = 4
        lblConnectionTimeTitle.Text = "Connection Duration :"
        '
        ' lblConnectionTimeValue
        '
        lblConnectionTimeValue.AutoSize = True
        lblConnectionTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblConnectionTimeValue.Location = New Point(200, 107)
        lblConnectionTimeValue.Name = "lblConnectionTimeValue"
        lblConnectionTimeValue.Size = New Size(58, 15)
        lblConnectionTimeValue.TabIndex = 5
        lblConnectionTimeValue.Text = "00:00:00"
        '
        ' lblLastCommTitle
        '
        lblLastCommTitle.AutoSize = True
        lblLastCommTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastCommTitle.Location = New Point(20, 143)
        lblLastCommTitle.Name = "lblLastCommTitle"
        lblLastCommTitle.Size = New Size(137, 15)
        lblLastCommTitle.TabIndex = 6
        lblLastCommTitle.Text = "Last Communication :"
        '
        ' lblLastCommValue
        '
        lblLastCommValue.AutoSize = True
        lblLastCommValue.Font = New Font("Segoe UI", 9.0F)
        lblLastCommValue.Location = New Point(200, 143)
        lblLastCommValue.Name = "lblLastCommValue"
        lblLastCommValue.Size = New Size(17, 15)
        lblLastCommValue.TabIndex = 7
        lblLastCommValue.Text = "--"
        '
        ' lblLastReadTitle
        '
        lblLastReadTitle.AutoSize = True
        lblLastReadTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastReadTitle.Location = New Point(20, 179)
        lblLastReadTitle.Name = "lblLastReadTitle"
        lblLastReadTitle.Size = New Size(133, 15)
        lblLastReadTitle.TabIndex = 8
        lblLastReadTitle.Text = "Last Successful Read :"
        '
        ' lblLastReadValue
        '
        lblLastReadValue.AutoSize = True
        lblLastReadValue.Font = New Font("Segoe UI", 9.0F)
        lblLastReadValue.Location = New Point(200, 179)
        lblLastReadValue.Name = "lblLastReadValue"
        lblLastReadValue.Size = New Size(17, 15)
        lblLastReadValue.TabIndex = 9
        lblLastReadValue.Text = "--"
        '
        ' lblLastWriteTitle
        '
        lblLastWriteTitle.AutoSize = True
        lblLastWriteTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastWriteTitle.Location = New Point(20, 215)
        lblLastWriteTitle.Name = "lblLastWriteTitle"
        lblLastWriteTitle.Size = New Size(136, 15)
        lblLastWriteTitle.TabIndex = 10
        lblLastWriteTitle.Text = "Last Successful Write :"
        '
        ' lblLastWriteValue
        '
        lblLastWriteValue.AutoSize = True
        lblLastWriteValue.Font = New Font("Segoe UI", 9.0F)
        lblLastWriteValue.Location = New Point(200, 215)
        lblLastWriteValue.Name = "lblLastWriteValue"
        lblLastWriteValue.Size = New Size(17, 15)
        lblLastWriteValue.TabIndex = 11
        lblLastWriteValue.Text = "--"
        '
        ' grpDeviceInfo
        '
        grpDeviceInfo.Controls.Add(lblFirmwareTitle)
        grpDeviceInfo.Controls.Add(lblFirmwareValue)
        grpDeviceInfo.Controls.Add(lblHardwareTitle)
        grpDeviceInfo.Controls.Add(lblHardwareValue)
        grpDeviceInfo.Controls.Add(lblOrderNumberTitle)
        grpDeviceInfo.Controls.Add(lblOrderNumberValue)
        grpDeviceInfo.Controls.Add(lblSerialNumberTitle)
        grpDeviceInfo.Controls.Add(lblSerialNumberValue)
        grpDeviceInfo.Controls.Add(lblManufacturerTitle)
        grpDeviceInfo.Controls.Add(lblManufacturerValue)
        grpDeviceInfo.Controls.Add(lblModuleNameTitle)
        grpDeviceInfo.Controls.Add(lblModuleNameValue)
        grpDeviceInfo.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpDeviceInfo.Location = New Point(840, 240)
        grpDeviceInfo.Name = "grpDeviceInfo"
        grpDeviceInfo.Size = New Size(380, 225)
        grpDeviceInfo.TabIndex = 5
        grpDeviceInfo.TabStop = False
        grpDeviceInfo.Text = "Device Information"
        '
        ' lblFirmwareTitle
        '
        lblFirmwareTitle.AutoSize = True
        lblFirmwareTitle.Font = New Font("Segoe UI", 9.0F)
        lblFirmwareTitle.Location = New Point(20, 35)
        lblFirmwareTitle.Name = "lblFirmwareTitle"
        lblFirmwareTitle.Size = New Size(112, 15)
        lblFirmwareTitle.TabIndex = 0
        lblFirmwareTitle.Text = "Firmware Version :"
        '
        ' lblFirmwareValue
        '
        lblFirmwareValue.AutoSize = True
        lblFirmwareValue.Font = New Font("Segoe UI", 9.0F)
        lblFirmwareValue.ForeColor = Color.Gray
        lblFirmwareValue.Location = New Point(200, 35)
        lblFirmwareValue.Name = "lblFirmwareValue"
        lblFirmwareValue.Size = New Size(84, 15)
        lblFirmwareValue.TabIndex = 1
        lblFirmwareValue.Text = "Not Available"
        '
        ' lblHardwareTitle
        '
        lblHardwareTitle.AutoSize = True
        lblHardwareTitle.Font = New Font("Segoe UI", 9.0F)
        lblHardwareTitle.Location = New Point(20, 71)
        lblHardwareTitle.Name = "lblHardwareTitle"
        lblHardwareTitle.Size = New Size(117, 15)
        lblHardwareTitle.TabIndex = 2
        lblHardwareTitle.Text = "Hardware Version :"
        '
        ' lblHardwareValue
        '
        lblHardwareValue.AutoSize = True
        lblHardwareValue.Font = New Font("Segoe UI", 9.0F)
        lblHardwareValue.ForeColor = Color.Gray
        lblHardwareValue.Location = New Point(200, 71)
        lblHardwareValue.Name = "lblHardwareValue"
        lblHardwareValue.Size = New Size(84, 15)
        lblHardwareValue.TabIndex = 3
        lblHardwareValue.Text = "Not Available"
        '
        ' lblOrderNumberTitle
        '
        lblOrderNumberTitle.AutoSize = True
        lblOrderNumberTitle.Font = New Font("Segoe UI", 9.0F)
        lblOrderNumberTitle.Location = New Point(20, 107)
        lblOrderNumberTitle.Name = "lblOrderNumberTitle"
        lblOrderNumberTitle.Size = New Size(103, 15)
        lblOrderNumberTitle.TabIndex = 4
        lblOrderNumberTitle.Text = "Order Number :"
        '
        ' lblOrderNumberValue
        '
        lblOrderNumberValue.AutoSize = True
        lblOrderNumberValue.Font = New Font("Segoe UI", 9.0F)
        lblOrderNumberValue.ForeColor = Color.Gray
        lblOrderNumberValue.Location = New Point(200, 107)
        lblOrderNumberValue.Name = "lblOrderNumberValue"
        lblOrderNumberValue.Size = New Size(84, 15)
        lblOrderNumberValue.TabIndex = 5
        lblOrderNumberValue.Text = "Not Available"
        '
        ' lblSerialNumberTitle
        '
        lblSerialNumberTitle.AutoSize = True
        lblSerialNumberTitle.Font = New Font("Segoe UI", 9.0F)
        lblSerialNumberTitle.Location = New Point(20, 143)
        lblSerialNumberTitle.Name = "lblSerialNumberTitle"
        lblSerialNumberTitle.Size = New Size(101, 15)
        lblSerialNumberTitle.TabIndex = 6
        lblSerialNumberTitle.Text = "Serial Number :"
        '
        ' lblSerialNumberValue
        '
        lblSerialNumberValue.AutoSize = True
        lblSerialNumberValue.Font = New Font("Segoe UI", 9.0F)
        lblSerialNumberValue.ForeColor = Color.Gray
        lblSerialNumberValue.Location = New Point(200, 143)
        lblSerialNumberValue.Name = "lblSerialNumberValue"
        lblSerialNumberValue.Size = New Size(84, 15)
        lblSerialNumberValue.TabIndex = 7
        lblSerialNumberValue.Text = "Not Available"
        '
        ' lblManufacturerTitle
        '
        lblManufacturerTitle.AutoSize = True
        lblManufacturerTitle.Font = New Font("Segoe UI", 9.0F)
        lblManufacturerTitle.Location = New Point(20, 179)
        lblManufacturerTitle.Name = "lblManufacturerTitle"
        lblManufacturerTitle.Size = New Size(103, 15)
        lblManufacturerTitle.TabIndex = 8
        lblManufacturerTitle.Text = "Manufacturer :"
        '
        ' lblManufacturerValue
        '
        lblManufacturerValue.AutoSize = True
        lblManufacturerValue.Font = New Font("Segoe UI", 9.0F)
        lblManufacturerValue.ForeColor = Color.Gray
        lblManufacturerValue.Location = New Point(200, 179)
        lblManufacturerValue.Name = "lblManufacturerValue"
        lblManufacturerValue.Size = New Size(84, 15)
        lblManufacturerValue.TabIndex = 9
        lblManufacturerValue.Text = "Not Available"
        '
        ' lblModuleNameTitle
        '
        lblModuleNameTitle.AutoSize = True
        lblModuleNameTitle.Font = New Font("Segoe UI", 9.0F)
        lblModuleNameTitle.Location = New Point(20, 215)
        lblModuleNameTitle.Name = "lblModuleNameTitle"
        lblModuleNameTitle.Size = New Size(106, 15)
        lblModuleNameTitle.TabIndex = 10
        lblModuleNameTitle.Text = "Module Name :"
        '
        ' lblModuleNameValue
        '
        lblModuleNameValue.AutoSize = True
        lblModuleNameValue.Font = New Font("Segoe UI", 9.0F)
        lblModuleNameValue.ForeColor = Color.Gray
        lblModuleNameValue.Location = New Point(200, 215)
        lblModuleNameValue.Name = "lblModuleNameValue"
        lblModuleNameValue.Size = New Size(84, 15)
        lblModuleNameValue.TabIndex = 11
        lblModuleNameValue.Text = "Not Available"
        '
        ' grpCommunicationInfo
        '
        grpCommunicationInfo.Controls.Add(lblPollingStatusTitle)
        grpCommunicationInfo.Controls.Add(lblPollingStatusValue)
        grpCommunicationInfo.Controls.Add(lblPollingTitle)
        grpCommunicationInfo.Controls.Add(lblPollingValue)
        grpCommunicationInfo.Controls.Add(lblPingTitle)
        grpCommunicationInfo.Controls.Add(lblPingValue)
        grpCommunicationInfo.Controls.Add(lblLatencyTitle)
        grpCommunicationInfo.Controls.Add(lblLatencyValue)
        grpCommunicationInfo.Controls.Add(lblReadTimeoutTitle)
        grpCommunicationInfo.Controls.Add(lblReadTimeoutValue)
        grpCommunicationInfo.Controls.Add(lblWriteTimeoutTitle)
        grpCommunicationInfo.Controls.Add(lblWriteTimeoutValue)
        grpCommunicationInfo.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpCommunicationInfo.Location = New Point(20, 485)
        grpCommunicationInfo.Name = "grpCommunicationInfo"
        grpCommunicationInfo.Size = New Size(780, 170)
        grpCommunicationInfo.TabIndex = 6
        grpCommunicationInfo.TabStop = False
        grpCommunicationInfo.Text = "Communication"
        '
        ' lblPollingStatusTitle
        '
        lblPollingStatusTitle.AutoSize = True
        lblPollingStatusTitle.Font = New Font("Segoe UI", 9.0F)
        lblPollingStatusTitle.Location = New Point(20, 35)
        lblPollingStatusTitle.Name = "lblPollingStatusTitle"
        lblPollingStatusTitle.Size = New Size(97, 15)
        lblPollingStatusTitle.TabIndex = 0
        lblPollingStatusTitle.Text = "Polling Status :"
        '
        ' lblPollingStatusValue
        '
        lblPollingStatusValue.AutoSize = True
        lblPollingStatusValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPollingStatusValue.Location = New Point(180, 35)
        lblPollingStatusValue.Name = "lblPollingStatusValue"
        lblPollingStatusValue.Size = New Size(56, 15)
        lblPollingStatusValue.TabIndex = 1
        lblPollingStatusValue.Text = "Stopped"
        '
        ' lblPollingTitle
        '
        lblPollingTitle.AutoSize = True
        lblPollingTitle.Font = New Font("Segoe UI", 9.0F)
        lblPollingTitle.Location = New Point(20, 71)
        lblPollingTitle.Name = "lblPollingTitle"
        lblPollingTitle.Size = New Size(103, 15)
        lblPollingTitle.TabIndex = 2
        lblPollingTitle.Text = "Polling Interval :"
        '
        ' lblPollingValue
        '
        lblPollingValue.AutoSize = True
        lblPollingValue.Font = New Font("Segoe UI", 9.0F)
        lblPollingValue.Location = New Point(180, 71)
        lblPollingValue.Name = "lblPollingValue"
        lblPollingValue.Size = New Size(50, 15)
        lblPollingValue.TabIndex = 3
        lblPollingValue.Text = "1000 ms"
        '
        ' lblPingTitle
        '
        lblPingTitle.AutoSize = True
        lblPingTitle.Font = New Font("Segoe UI", 9.0F)
        lblPingTitle.Location = New Point(20, 107)
        lblPingTitle.Name = "lblPingTitle"
        lblPingTitle.Size = New Size(45, 15)
        lblPingTitle.TabIndex = 4
        lblPingTitle.Text = "Ping :"
        '
        ' lblPingValue
        '
        lblPingValue.AutoSize = True
        lblPingValue.Font = New Font("Segoe UI", 9.0F)
        lblPingValue.Location = New Point(180, 107)
        lblPingValue.Name = "lblPingValue"
        lblPingValue.Size = New Size(23, 15)
        lblPingValue.TabIndex = 5
        lblPingValue.Text = "--"
        '
        ' lblLatencyTitle
        '
        lblLatencyTitle.AutoSize = True
        lblLatencyTitle.Font = New Font("Segoe UI", 9.0F)
        lblLatencyTitle.Location = New Point(400, 35)
        lblLatencyTitle.Name = "lblLatencyTitle"
        lblLatencyTitle.Size = New Size(58, 15)
        lblLatencyTitle.TabIndex = 6
        lblLatencyTitle.Text = "Latency :"
        '
        ' lblLatencyValue
        '
        lblLatencyValue.AutoSize = True
        lblLatencyValue.Font = New Font("Segoe UI", 9.0F)
        lblLatencyValue.Location = New Point(560, 35)
        lblLatencyValue.Name = "lblLatencyValue"
        lblLatencyValue.Size = New Size(23, 15)
        lblLatencyValue.TabIndex = 7
        lblLatencyValue.Text = "--"
        '
        ' lblReadTimeoutTitle
        '
        lblReadTimeoutTitle.AutoSize = True
        lblReadTimeoutTitle.Font = New Font("Segoe UI", 9.0F)
        lblReadTimeoutTitle.Location = New Point(400, 71)
        lblReadTimeoutTitle.Name = "lblReadTimeoutTitle"
        lblReadTimeoutTitle.Size = New Size(96, 15)
        lblReadTimeoutTitle.TabIndex = 8
        lblReadTimeoutTitle.Text = "Read Timeout :"
        '
        ' lblReadTimeoutValue
        '
        lblReadTimeoutValue.AutoSize = True
        lblReadTimeoutValue.Font = New Font("Segoe UI", 9.0F)
        lblReadTimeoutValue.Location = New Point(560, 71)
        lblReadTimeoutValue.Name = "lblReadTimeoutValue"
        lblReadTimeoutValue.Size = New Size(23, 15)
        lblReadTimeoutValue.TabIndex = 9
        lblReadTimeoutValue.Text = "--"
        '
        ' lblWriteTimeoutTitle
        '
        lblWriteTimeoutTitle.AutoSize = True
        lblWriteTimeoutTitle.Font = New Font("Segoe UI", 9.0F)
        lblWriteTimeoutTitle.Location = New Point(400, 107)
        lblWriteTimeoutTitle.Name = "lblWriteTimeoutTitle"
        lblWriteTimeoutTitle.Size = New Size(99, 15)
        lblWriteTimeoutTitle.TabIndex = 10
        lblWriteTimeoutTitle.Text = "Write Timeout :"
        '
        ' lblWriteTimeoutValue
        '
        lblWriteTimeoutValue.AutoSize = True
        lblWriteTimeoutValue.Font = New Font("Segoe UI", 9.0F)
        lblWriteTimeoutValue.Location = New Point(560, 107)
        lblWriteTimeoutValue.Name = "lblWriteTimeoutValue"
        lblWriteTimeoutValue.Size = New Size(23, 15)
        lblWriteTimeoutValue.TabIndex = 11
        lblWriteTimeoutValue.Text = "--"
        '
        ' grpNetworkQuality
        '
        grpNetworkQuality.Controls.Add(pnlQualityLed)
        grpNetworkQuality.Controls.Add(lblNetworkQualityValue)
        grpNetworkQuality.Controls.Add(lblNetworkQualityDesc)
        grpNetworkQuality.Controls.Add(lblCurrentPingTitle)
        grpNetworkQuality.Controls.Add(lblCurrentPingValue)
        grpNetworkQuality.Controls.Add(lblAvgPingTitle)
        grpNetworkQuality.Controls.Add(lblAvgPingValue)
        grpNetworkQuality.Controls.Add(lblMinPingTitle)
        grpNetworkQuality.Controls.Add(lblMinPingValue)
        grpNetworkQuality.Controls.Add(lblMaxPingTitle)
        grpNetworkQuality.Controls.Add(lblMaxPingValue)
        grpNetworkQuality.Controls.Add(lblCurrentLatencyTitle)
        grpNetworkQuality.Controls.Add(lblCurrentLatencyValue)
        grpNetworkQuality.Controls.Add(lblAvgLatencyTitle)
        grpNetworkQuality.Controls.Add(lblAvgLatencyValue)
        grpNetworkQuality.Controls.Add(lblPacketLossTitle)
        grpNetworkQuality.Controls.Add(lblPacketLossValue)
        grpNetworkQuality.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpNetworkQuality.Location = New Point(820, 485)
        grpNetworkQuality.Name = "grpNetworkQuality"
        grpNetworkQuality.Size = New Size(770, 225)
        grpNetworkQuality.TabIndex = 7
        grpNetworkQuality.TabStop = False
        grpNetworkQuality.Text = "Network Quality"
        '
        ' pnlQualityLed
        '
        pnlQualityLed.Location = New Point(30, 35)
        pnlQualityLed.Name = "pnlQualityLed"
        pnlQualityLed.Size = New Size(40, 40)
        pnlQualityLed.TabIndex = 0
        '
        ' lblNetworkQualityValue
        '
        lblNetworkQualityValue.AutoSize = False
        lblNetworkQualityValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblNetworkQualityValue.Location = New Point(85, 35)
        lblNetworkQualityValue.Name = "lblNetworkQualityValue"
        lblNetworkQualityValue.Size = New Size(280, 35)
        lblNetworkQualityValue.TabIndex = 1
        lblNetworkQualityValue.Text = "OFFLINE"
        lblNetworkQualityValue.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblNetworkQualityDesc
        '
        lblNetworkQualityDesc.AutoSize = False
        lblNetworkQualityDesc.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblNetworkQualityDesc.ForeColor = Color.DimGray
        lblNetworkQualityDesc.Location = New Point(30, 82)
        lblNetworkQualityDesc.Name = "lblNetworkQualityDesc"
        lblNetworkQualityDesc.Size = New Size(710, 20)
        lblNetworkQualityDesc.TabIndex = 2
        lblNetworkQualityDesc.Text = "PLC not connected."
        '
        ' lblCurrentPingTitle
        '
        lblCurrentPingTitle.AutoSize = True
        lblCurrentPingTitle.Font = New Font("Segoe UI", 9.0F)
        lblCurrentPingTitle.Location = New Point(30, 122)
        lblCurrentPingTitle.Name = "lblCurrentPingTitle"
        lblCurrentPingTitle.Size = New Size(93, 15)
        lblCurrentPingTitle.TabIndex = 3
        lblCurrentPingTitle.Text = "Current Ping :"
        '
        ' lblCurrentPingValue
        '
        lblCurrentPingValue.AutoSize = True
        lblCurrentPingValue.Font = New Font("Segoe UI", 9.0F)
        lblCurrentPingValue.Location = New Point(180, 122)
        lblCurrentPingValue.Name = "lblCurrentPingValue"
        lblCurrentPingValue.Size = New Size(23, 15)
        lblCurrentPingValue.TabIndex = 4
        lblCurrentPingValue.Text = "--"
        '
        ' lblAvgPingTitle
        '
        lblAvgPingTitle.AutoSize = True
        lblAvgPingTitle.Font = New Font("Segoe UI", 9.0F)
        lblAvgPingTitle.Location = New Point(30, 147)
        lblAvgPingTitle.Name = "lblAvgPingTitle"
        lblAvgPingTitle.Size = New Size(96, 15)
        lblAvgPingTitle.TabIndex = 5
        lblAvgPingTitle.Text = "Average Ping :"
        '
        ' lblAvgPingValue
        '
        lblAvgPingValue.AutoSize = True
        lblAvgPingValue.Font = New Font("Segoe UI", 9.0F)
        lblAvgPingValue.Location = New Point(180, 147)
        lblAvgPingValue.Name = "lblAvgPingValue"
        lblAvgPingValue.Size = New Size(23, 15)
        lblAvgPingValue.TabIndex = 6
        lblAvgPingValue.Text = "--"
        '
        ' lblMinPingTitle
        '
        lblMinPingTitle.AutoSize = True
        lblMinPingTitle.Font = New Font("Segoe UI", 9.0F)
        lblMinPingTitle.Location = New Point(30, 172)
        lblMinPingTitle.Name = "lblMinPingTitle"
        lblMinPingTitle.Size = New Size(97, 15)
        lblMinPingTitle.TabIndex = 7
        lblMinPingTitle.Text = "Minimum Ping :"
        '
        ' lblMinPingValue
        '
        lblMinPingValue.AutoSize = True
        lblMinPingValue.Font = New Font("Segoe UI", 9.0F)
        lblMinPingValue.Location = New Point(180, 172)
        lblMinPingValue.Name = "lblMinPingValue"
        lblMinPingValue.Size = New Size(23, 15)
        lblMinPingValue.TabIndex = 8
        lblMinPingValue.Text = "--"
        '
        ' lblMaxPingTitle
        '
        lblMaxPingTitle.AutoSize = True
        lblMaxPingTitle.Font = New Font("Segoe UI", 9.0F)
        lblMaxPingTitle.Location = New Point(30, 197)
        lblMaxPingTitle.Name = "lblMaxPingTitle"
        lblMaxPingTitle.Size = New Size(100, 15)
        lblMaxPingTitle.TabIndex = 9
        lblMaxPingTitle.Text = "Maximum Ping :"
        '
        ' lblMaxPingValue
        '
        lblMaxPingValue.AutoSize = True
        lblMaxPingValue.Font = New Font("Segoe UI", 9.0F)
        lblMaxPingValue.Location = New Point(180, 197)
        lblMaxPingValue.Name = "lblMaxPingValue"
        lblMaxPingValue.Size = New Size(23, 15)
        lblMaxPingValue.TabIndex = 10
        lblMaxPingValue.Text = "--"
        '
        ' lblCurrentLatencyTitle
        '
        lblCurrentLatencyTitle.AutoSize = True
        lblCurrentLatencyTitle.Font = New Font("Segoe UI", 9.0F)
        lblCurrentLatencyTitle.Location = New Point(400, 122)
        lblCurrentLatencyTitle.Name = "lblCurrentLatencyTitle"
        lblCurrentLatencyTitle.Size = New Size(150, 15)
        lblCurrentLatencyTitle.TabIndex = 11
        lblCurrentLatencyTitle.Text = "Current Comm. Latency :"
        '
        ' lblCurrentLatencyValue
        '
        lblCurrentLatencyValue.AutoSize = True
        lblCurrentLatencyValue.Font = New Font("Segoe UI", 9.0F)
        lblCurrentLatencyValue.Location = New Point(570, 122)
        lblCurrentLatencyValue.Name = "lblCurrentLatencyValue"
        lblCurrentLatencyValue.Size = New Size(23, 15)
        lblCurrentLatencyValue.TabIndex = 12
        lblCurrentLatencyValue.Text = "--"
        '
        ' lblAvgLatencyTitle
        '
        lblAvgLatencyTitle.AutoSize = True
        lblAvgLatencyTitle.Font = New Font("Segoe UI", 9.0F)
        lblAvgLatencyTitle.Location = New Point(400, 147)
        lblAvgLatencyTitle.Name = "lblAvgLatencyTitle"
        lblAvgLatencyTitle.Size = New Size(153, 15)
        lblAvgLatencyTitle.TabIndex = 13
        lblAvgLatencyTitle.Text = "Average Comm. Latency :"
        '
        ' lblAvgLatencyValue
        '
        lblAvgLatencyValue.AutoSize = True
        lblAvgLatencyValue.Font = New Font("Segoe UI", 9.0F)
        lblAvgLatencyValue.Location = New Point(570, 147)
        lblAvgLatencyValue.Name = "lblAvgLatencyValue"
        lblAvgLatencyValue.Size = New Size(23, 15)
        lblAvgLatencyValue.TabIndex = 14
        lblAvgLatencyValue.Text = "--"
        '
        ' lblPacketLossTitle
        '
        lblPacketLossTitle.AutoSize = True
        lblPacketLossTitle.Font = New Font("Segoe UI", 9.0F)
        lblPacketLossTitle.Location = New Point(400, 172)
        lblPacketLossTitle.Name = "lblPacketLossTitle"
        lblPacketLossTitle.Size = New Size(89, 15)
        lblPacketLossTitle.TabIndex = 15
        lblPacketLossTitle.Text = "Packet Loss :"
        '
        ' lblPacketLossValue
        '
        lblPacketLossValue.AutoSize = True
        lblPacketLossValue.Font = New Font("Segoe UI", 9.0F)
        lblPacketLossValue.Location = New Point(570, 172)
        lblPacketLossValue.Name = "lblPacketLossValue"
        lblPacketLossValue.Size = New Size(23, 15)
        lblPacketLossValue.TabIndex = 16
        lblPacketLossValue.Text = "--"
        '
        ' grpConnectionStatistics
        '
        grpConnectionStatistics.Controls.Add(lblTotalAttemptsTitle)
        grpConnectionStatistics.Controls.Add(lblTotalAttemptsValue)
        grpConnectionStatistics.Controls.Add(lblSuccessfulConnTitle)
        grpConnectionStatistics.Controls.Add(lblSuccessfulConnValue)
        grpConnectionStatistics.Controls.Add(lblFailedConnTitle)
        grpConnectionStatistics.Controls.Add(lblFailedConnValue)
        grpConnectionStatistics.Controls.Add(lblAutoReconnectCountTitle)
        grpConnectionStatistics.Controls.Add(lblAutoReconnectCountValue)
        grpConnectionStatistics.Controls.Add(lblManualConnectCountTitle)
        grpConnectionStatistics.Controls.Add(lblManualConnectCountValue)
        grpConnectionStatistics.Controls.Add(lblManualDisconnectCountTitle)
        grpConnectionStatistics.Controls.Add(lblManualDisconnectCountValue)
        grpConnectionStatistics.Controls.Add(lblConnectionLossCountTitle)
        grpConnectionStatistics.Controls.Add(lblConnectionLossCountValue)
        grpConnectionStatistics.Controls.Add(lblSessionUptimeTitle)
        grpConnectionStatistics.Controls.Add(lblSessionUptimeValue)
        grpConnectionStatistics.Controls.Add(lblTotalConnectedTimeTitle)
        grpConnectionStatistics.Controls.Add(lblTotalConnectedTimeValue)
        grpConnectionStatistics.Controls.Add(lblLongestConnDurationTitle)
        grpConnectionStatistics.Controls.Add(lblLongestConnDurationValue)
        grpConnectionStatistics.Controls.Add(lblAvgConnDurationTitle)
        grpConnectionStatistics.Controls.Add(lblAvgConnDurationValue)
        grpConnectionStatistics.Controls.Add(lblLastDisconnectTimeTitle)
        grpConnectionStatistics.Controls.Add(lblLastDisconnectTimeValue)
        grpConnectionStatistics.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpConnectionStatistics.Location = New Point(20, 725)
        grpConnectionStatistics.Name = "grpConnectionStatistics"
        grpConnectionStatistics.Size = New Size(1570, 230)
        grpConnectionStatistics.TabIndex = 8
        grpConnectionStatistics.TabStop = False
        grpConnectionStatistics.Text = "Connection Statistics"
        '
        ' lblTotalAttemptsTitle
        '
        lblTotalAttemptsTitle.AutoSize = True
        lblTotalAttemptsTitle.Font = New Font("Segoe UI", 9.0F)
        lblTotalAttemptsTitle.Location = New Point(30, 35)
        lblTotalAttemptsTitle.Name = "lblTotalAttemptsTitle"
        lblTotalAttemptsTitle.Size = New Size(160, 15)
        lblTotalAttemptsTitle.TabIndex = 0
        lblTotalAttemptsTitle.Text = "Total Connection Attempts :"
        '
        ' lblTotalAttemptsValue
        '
        lblTotalAttemptsValue.AutoSize = True
        lblTotalAttemptsValue.Font = New Font("Segoe UI", 9.0F)
        lblTotalAttemptsValue.Location = New Point(260, 35)
        lblTotalAttemptsValue.Name = "lblTotalAttemptsValue"
        lblTotalAttemptsValue.Size = New Size(13, 15)
        lblTotalAttemptsValue.TabIndex = 1
        lblTotalAttemptsValue.Text = "0"
        '
        ' lblSuccessfulConnTitle
        '
        lblSuccessfulConnTitle.AutoSize = True
        lblSuccessfulConnTitle.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulConnTitle.Location = New Point(30, 65)
        lblSuccessfulConnTitle.Name = "lblSuccessfulConnTitle"
        lblSuccessfulConnTitle.Size = New Size(150, 15)
        lblSuccessfulConnTitle.TabIndex = 2
        lblSuccessfulConnTitle.Text = "Successful Connections :"
        '
        ' lblSuccessfulConnValue
        '
        lblSuccessfulConnValue.AutoSize = True
        lblSuccessfulConnValue.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulConnValue.Location = New Point(260, 65)
        lblSuccessfulConnValue.Name = "lblSuccessfulConnValue"
        lblSuccessfulConnValue.Size = New Size(13, 15)
        lblSuccessfulConnValue.TabIndex = 3
        lblSuccessfulConnValue.Text = "0"
        '
        ' lblFailedConnTitle
        '
        lblFailedConnTitle.AutoSize = True
        lblFailedConnTitle.Font = New Font("Segoe UI", 9.0F)
        lblFailedConnTitle.Location = New Point(30, 95)
        lblFailedConnTitle.Name = "lblFailedConnTitle"
        lblFailedConnTitle.Size = New Size(115, 15)
        lblFailedConnTitle.TabIndex = 4
        lblFailedConnTitle.Text = "Failed Connections :"
        '
        ' lblFailedConnValue
        '
        lblFailedConnValue.AutoSize = True
        lblFailedConnValue.Font = New Font("Segoe UI", 9.0F)
        lblFailedConnValue.Location = New Point(260, 95)
        lblFailedConnValue.Name = "lblFailedConnValue"
        lblFailedConnValue.Size = New Size(13, 15)
        lblFailedConnValue.TabIndex = 5
        lblFailedConnValue.Text = "0"
        '
        ' lblAutoReconnectCountTitle
        '
        lblAutoReconnectCountTitle.AutoSize = True
        lblAutoReconnectCountTitle.Font = New Font("Segoe UI", 9.0F)
        lblAutoReconnectCountTitle.Location = New Point(30, 125)
        lblAutoReconnectCountTitle.Name = "lblAutoReconnectCountTitle"
        lblAutoReconnectCountTitle.Size = New Size(175, 15)
        lblAutoReconnectCountTitle.TabIndex = 6
        lblAutoReconnectCountTitle.Text = "Automatic Reconnect Count :"
        '
        ' lblAutoReconnectCountValue
        '
        lblAutoReconnectCountValue.AutoSize = True
        lblAutoReconnectCountValue.Font = New Font("Segoe UI", 9.0F)
        lblAutoReconnectCountValue.Location = New Point(260, 125)
        lblAutoReconnectCountValue.Name = "lblAutoReconnectCountValue"
        lblAutoReconnectCountValue.Size = New Size(13, 15)
        lblAutoReconnectCountValue.TabIndex = 7
        lblAutoReconnectCountValue.Text = "0"
        '
        ' lblManualConnectCountTitle
        '
        lblManualConnectCountTitle.AutoSize = True
        lblManualConnectCountTitle.Font = New Font("Segoe UI", 9.0F)
        lblManualConnectCountTitle.Location = New Point(30, 155)
        lblManualConnectCountTitle.Name = "lblManualConnectCountTitle"
        lblManualConnectCountTitle.Size = New Size(150, 15)
        lblManualConnectCountTitle.TabIndex = 8
        lblManualConnectCountTitle.Text = "Manual Connect Count :"
        '
        ' lblManualConnectCountValue
        '
        lblManualConnectCountValue.AutoSize = True
        lblManualConnectCountValue.Font = New Font("Segoe UI", 9.0F)
        lblManualConnectCountValue.Location = New Point(260, 155)
        lblManualConnectCountValue.Name = "lblManualConnectCountValue"
        lblManualConnectCountValue.Size = New Size(13, 15)
        lblManualConnectCountValue.TabIndex = 9
        lblManualConnectCountValue.Text = "0"
        '
        ' lblManualDisconnectCountTitle
        '
        lblManualDisconnectCountTitle.AutoSize = True
        lblManualDisconnectCountTitle.Font = New Font("Segoe UI", 9.0F)
        lblManualDisconnectCountTitle.Location = New Point(30, 185)
        lblManualDisconnectCountTitle.Name = "lblManualDisconnectCountTitle"
        lblManualDisconnectCountTitle.Size = New Size(168, 15)
        lblManualDisconnectCountTitle.TabIndex = 10
        lblManualDisconnectCountTitle.Text = "Manual Disconnect Count :"
        '
        ' lblManualDisconnectCountValue
        '
        lblManualDisconnectCountValue.AutoSize = True
        lblManualDisconnectCountValue.Font = New Font("Segoe UI", 9.0F)
        lblManualDisconnectCountValue.Location = New Point(260, 185)
        lblManualDisconnectCountValue.Name = "lblManualDisconnectCountValue"
        lblManualDisconnectCountValue.Size = New Size(13, 15)
        lblManualDisconnectCountValue.TabIndex = 11
        lblManualDisconnectCountValue.Text = "0"
        '
        ' lblConnectionLossCountTitle
        '
        lblConnectionLossCountTitle.AutoSize = True
        lblConnectionLossCountTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnectionLossCountTitle.Location = New Point(450, 35)
        lblConnectionLossCountTitle.Name = "lblConnectionLossCountTitle"
        lblConnectionLossCountTitle.Size = New Size(148, 15)
        lblConnectionLossCountTitle.TabIndex = 12
        lblConnectionLossCountTitle.Text = "Connection Loss Count :"
        '
        ' lblConnectionLossCountValue
        '
        lblConnectionLossCountValue.AutoSize = True
        lblConnectionLossCountValue.Font = New Font("Segoe UI", 9.0F)
        lblConnectionLossCountValue.Location = New Point(680, 35)
        lblConnectionLossCountValue.Name = "lblConnectionLossCountValue"
        lblConnectionLossCountValue.Size = New Size(13, 15)
        lblConnectionLossCountValue.TabIndex = 13
        lblConnectionLossCountValue.Text = "0"
        '
        ' lblSessionUptimeTitle
        '
        lblSessionUptimeTitle.AutoSize = True
        lblSessionUptimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblSessionUptimeTitle.Location = New Point(450, 65)
        lblSessionUptimeTitle.Name = "lblSessionUptimeTitle"
        lblSessionUptimeTitle.Size = New Size(152, 15)
        lblSessionUptimeTitle.TabIndex = 14
        lblSessionUptimeTitle.Text = "Current Session Uptime :"
        '
        ' lblSessionUptimeValue
        '
        lblSessionUptimeValue.AutoSize = True
        lblSessionUptimeValue.Font = New Font("Segoe UI", 9.0F)
        lblSessionUptimeValue.Location = New Point(680, 65)
        lblSessionUptimeValue.Name = "lblSessionUptimeValue"
        lblSessionUptimeValue.Size = New Size(58, 15)
        lblSessionUptimeValue.TabIndex = 15
        lblSessionUptimeValue.Text = "00:00:00"
        '
        ' lblTotalConnectedTimeTitle
        '
        lblTotalConnectedTimeTitle.AutoSize = True
        lblTotalConnectedTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblTotalConnectedTimeTitle.Location = New Point(450, 95)
        lblTotalConnectedTimeTitle.Name = "lblTotalConnectedTimeTitle"
        lblTotalConnectedTimeTitle.Size = New Size(140, 15)
        lblTotalConnectedTimeTitle.TabIndex = 16
        lblTotalConnectedTimeTitle.Text = "Total Connected Time :"
        '
        ' lblTotalConnectedTimeValue
        '
        lblTotalConnectedTimeValue.AutoSize = True
        lblTotalConnectedTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblTotalConnectedTimeValue.Location = New Point(680, 95)
        lblTotalConnectedTimeValue.Name = "lblTotalConnectedTimeValue"
        lblTotalConnectedTimeValue.Size = New Size(58, 15)
        lblTotalConnectedTimeValue.TabIndex = 17
        lblTotalConnectedTimeValue.Text = "00:00:00"
        '
        ' lblLongestConnDurationTitle
        '
        lblLongestConnDurationTitle.AutoSize = True
        lblLongestConnDurationTitle.Font = New Font("Segoe UI", 9.0F)
        lblLongestConnDurationTitle.Location = New Point(450, 125)
        lblLongestConnDurationTitle.Name = "lblLongestConnDurationTitle"
        lblLongestConnDurationTitle.Size = New Size(168, 15)
        lblLongestConnDurationTitle.TabIndex = 18
        lblLongestConnDurationTitle.Text = "Longest Connection Duration :"
        '
        ' lblLongestConnDurationValue
        '
        lblLongestConnDurationValue.AutoSize = True
        lblLongestConnDurationValue.Font = New Font("Segoe UI", 9.0F)
        lblLongestConnDurationValue.Location = New Point(680, 125)
        lblLongestConnDurationValue.Name = "lblLongestConnDurationValue"
        lblLongestConnDurationValue.Size = New Size(58, 15)
        lblLongestConnDurationValue.TabIndex = 19
        lblLongestConnDurationValue.Text = "00:00:00"
        '
        ' lblAvgConnDurationTitle
        '
        lblAvgConnDurationTitle.AutoSize = True
        lblAvgConnDurationTitle.Font = New Font("Segoe UI", 9.0F)
        lblAvgConnDurationTitle.Location = New Point(450, 155)
        lblAvgConnDurationTitle.Name = "lblAvgConnDurationTitle"
        lblAvgConnDurationTitle.Size = New Size(168, 15)
        lblAvgConnDurationTitle.TabIndex = 20
        lblAvgConnDurationTitle.Text = "Average Connection Duration :"
        '
        ' lblAvgConnDurationValue
        '
        lblAvgConnDurationValue.AutoSize = True
        lblAvgConnDurationValue.Font = New Font("Segoe UI", 9.0F)
        lblAvgConnDurationValue.Location = New Point(680, 155)
        lblAvgConnDurationValue.Name = "lblAvgConnDurationValue"
        lblAvgConnDurationValue.Size = New Size(58, 15)
        lblAvgConnDurationValue.TabIndex = 21
        lblAvgConnDurationValue.Text = "00:00:00"
        '
        ' lblLastDisconnectTimeTitle
        '
        lblLastDisconnectTimeTitle.AutoSize = True
        lblLastDisconnectTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastDisconnectTimeTitle.Location = New Point(450, 185)
        lblLastDisconnectTimeTitle.Name = "lblLastDisconnectTimeTitle"
        lblLastDisconnectTimeTitle.Size = New Size(140, 15)
        lblLastDisconnectTimeTitle.TabIndex = 22
        lblLastDisconnectTimeTitle.Text = "Last Disconnect Time :"
        '
        ' lblLastDisconnectTimeValue
        '
        lblLastDisconnectTimeValue.AutoSize = True
        lblLastDisconnectTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblLastDisconnectTimeValue.Location = New Point(680, 185)
        lblLastDisconnectTimeValue.Name = "lblLastDisconnectTimeValue"
        lblLastDisconnectTimeValue.Size = New Size(23, 15)
        lblLastDisconnectTimeValue.TabIndex = 23
        lblLastDisconnectTimeValue.Text = "--"
        '
        ' grpCommunicationErrors
        '
        grpCommunicationErrors.Controls.Add(lblTotalCommErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblTotalCommErrorsValue)
        grpCommunicationErrors.Controls.Add(lblReadErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblReadErrorsValue)
        grpCommunicationErrors.Controls.Add(lblWriteErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblWriteErrorsValue)
        grpCommunicationErrors.Controls.Add(lblTimeoutErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblTimeoutErrorsValue)
        grpCommunicationErrors.Controls.Add(lblConnectionErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblConnectionErrorsValue)
        grpCommunicationErrors.Controls.Add(lblReconnectFailuresTitle)
        grpCommunicationErrors.Controls.Add(lblReconnectFailuresValue)
        grpCommunicationErrors.Controls.Add(lblProtocolErrorsTitle)
        grpCommunicationErrors.Controls.Add(lblProtocolErrorsValue)
        grpCommunicationErrors.Controls.Add(lblLastErrorTypeTitle)
        grpCommunicationErrors.Controls.Add(lblLastErrorTypeValue)
        grpCommunicationErrors.Controls.Add(lblLastErrorTimeTitle)
        grpCommunicationErrors.Controls.Add(lblLastErrorTimeValue)
        grpCommunicationErrors.Controls.Add(lblLastErrorMessageTitle)
        grpCommunicationErrors.Controls.Add(lblLastErrorMessageValue)
        grpCommunicationErrors.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpCommunicationErrors.Location = New Point(20, 975)
        grpCommunicationErrors.Name = "grpCommunicationErrors"
        grpCommunicationErrors.Size = New Size(1570, 230)
        grpCommunicationErrors.TabIndex = 9
        grpCommunicationErrors.TabStop = False
        grpCommunicationErrors.Text = "Communication Errors"
        '
        ' lblTotalCommErrorsTitle
        '
        lblTotalCommErrorsTitle.AutoSize = True
        lblTotalCommErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblTotalCommErrorsTitle.Location = New Point(30, 35)
        lblTotalCommErrorsTitle.Name = "lblTotalCommErrorsTitle"
        lblTotalCommErrorsTitle.Size = New Size(175, 15)
        lblTotalCommErrorsTitle.TabIndex = 0
        lblTotalCommErrorsTitle.Text = "Total Communication Errors :"
        '
        ' lblTotalCommErrorsValue
        '
        lblTotalCommErrorsValue.AutoSize = True
        lblTotalCommErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblTotalCommErrorsValue.Location = New Point(260, 35)
        lblTotalCommErrorsValue.Name = "lblTotalCommErrorsValue"
        lblTotalCommErrorsValue.Size = New Size(13, 15)
        lblTotalCommErrorsValue.TabIndex = 1
        lblTotalCommErrorsValue.Text = "0"
        '
        ' lblReadErrorsTitle
        '
        lblReadErrorsTitle.AutoSize = True
        lblReadErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblReadErrorsTitle.Location = New Point(30, 65)
        lblReadErrorsTitle.Name = "lblReadErrorsTitle"
        lblReadErrorsTitle.Size = New Size(85, 15)
        lblReadErrorsTitle.TabIndex = 2
        lblReadErrorsTitle.Text = "Read Errors :"
        '
        ' lblReadErrorsValue
        '
        lblReadErrorsValue.AutoSize = True
        lblReadErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblReadErrorsValue.Location = New Point(260, 65)
        lblReadErrorsValue.Name = "lblReadErrorsValue"
        lblReadErrorsValue.Size = New Size(13, 15)
        lblReadErrorsValue.TabIndex = 3
        lblReadErrorsValue.Text = "0"
        '
        ' lblWriteErrorsTitle
        '
        lblWriteErrorsTitle.AutoSize = True
        lblWriteErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblWriteErrorsTitle.Location = New Point(30, 95)
        lblWriteErrorsTitle.Name = "lblWriteErrorsTitle"
        lblWriteErrorsTitle.Size = New Size(88, 15)
        lblWriteErrorsTitle.TabIndex = 4
        lblWriteErrorsTitle.Text = "Write Errors :"
        '
        ' lblWriteErrorsValue
        '
        lblWriteErrorsValue.AutoSize = True
        lblWriteErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblWriteErrorsValue.Location = New Point(260, 95)
        lblWriteErrorsValue.Name = "lblWriteErrorsValue"
        lblWriteErrorsValue.Size = New Size(13, 15)
        lblWriteErrorsValue.TabIndex = 5
        lblWriteErrorsValue.Text = "0"
        '
        ' lblTimeoutErrorsTitle
        '
        lblTimeoutErrorsTitle.AutoSize = True
        lblTimeoutErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblTimeoutErrorsTitle.Location = New Point(30, 125)
        lblTimeoutErrorsTitle.Name = "lblTimeoutErrorsTitle"
        lblTimeoutErrorsTitle.Size = New Size(104, 15)
        lblTimeoutErrorsTitle.TabIndex = 6
        lblTimeoutErrorsTitle.Text = "Timeout Errors :"
        '
        ' lblTimeoutErrorsValue
        '
        lblTimeoutErrorsValue.AutoSize = True
        lblTimeoutErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblTimeoutErrorsValue.Location = New Point(260, 125)
        lblTimeoutErrorsValue.Name = "lblTimeoutErrorsValue"
        lblTimeoutErrorsValue.Size = New Size(13, 15)
        lblTimeoutErrorsValue.TabIndex = 7
        lblTimeoutErrorsValue.Text = "0"
        '
        ' lblConnectionErrorsTitle
        '
        lblConnectionErrorsTitle.AutoSize = True
        lblConnectionErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblConnectionErrorsTitle.Location = New Point(450, 35)
        lblConnectionErrorsTitle.Name = "lblConnectionErrorsTitle"
        lblConnectionErrorsTitle.Size = New Size(130, 15)
        lblConnectionErrorsTitle.TabIndex = 8
        lblConnectionErrorsTitle.Text = "Connection Errors :"
        '
        ' lblConnectionErrorsValue
        '
        lblConnectionErrorsValue.AutoSize = True
        lblConnectionErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblConnectionErrorsValue.Location = New Point(680, 35)
        lblConnectionErrorsValue.Name = "lblConnectionErrorsValue"
        lblConnectionErrorsValue.Size = New Size(13, 15)
        lblConnectionErrorsValue.TabIndex = 9
        lblConnectionErrorsValue.Text = "0"
        '
        ' lblReconnectFailuresTitle
        '
        lblReconnectFailuresTitle.AutoSize = True
        lblReconnectFailuresTitle.Font = New Font("Segoe UI", 9.0F)
        lblReconnectFailuresTitle.Location = New Point(450, 65)
        lblReconnectFailuresTitle.Name = "lblReconnectFailuresTitle"
        lblReconnectFailuresTitle.Size = New Size(140, 15)
        lblReconnectFailuresTitle.TabIndex = 10
        lblReconnectFailuresTitle.Text = "Reconnect Failures :"
        '
        ' lblReconnectFailuresValue
        '
        lblReconnectFailuresValue.AutoSize = True
        lblReconnectFailuresValue.Font = New Font("Segoe UI", 9.0F)
        lblReconnectFailuresValue.Location = New Point(680, 65)
        lblReconnectFailuresValue.Name = "lblReconnectFailuresValue"
        lblReconnectFailuresValue.Size = New Size(13, 15)
        lblReconnectFailuresValue.TabIndex = 11
        lblReconnectFailuresValue.Text = "0"
        '
        ' lblProtocolErrorsTitle
        '
        lblProtocolErrorsTitle.AutoSize = True
        lblProtocolErrorsTitle.Font = New Font("Segoe UI", 9.0F)
        lblProtocolErrorsTitle.Location = New Point(450, 95)
        lblProtocolErrorsTitle.Name = "lblProtocolErrorsTitle"
        lblProtocolErrorsTitle.Size = New Size(105, 15)
        lblProtocolErrorsTitle.TabIndex = 12
        lblProtocolErrorsTitle.Text = "Protocol Errors :"
        '
        ' lblProtocolErrorsValue
        '
        lblProtocolErrorsValue.AutoSize = True
        lblProtocolErrorsValue.Font = New Font("Segoe UI", 9.0F)
        lblProtocolErrorsValue.Location = New Point(680, 95)
        lblProtocolErrorsValue.Name = "lblProtocolErrorsValue"
        lblProtocolErrorsValue.Size = New Size(13, 15)
        lblProtocolErrorsValue.TabIndex = 13
        lblProtocolErrorsValue.Text = "0"
        '
        ' lblLastErrorTypeTitle
        '
        lblLastErrorTypeTitle.AutoSize = True
        lblLastErrorTypeTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastErrorTypeTitle.Location = New Point(30, 160)
        lblLastErrorTypeTitle.Name = "lblLastErrorTypeTitle"
        lblLastErrorTypeTitle.Size = New Size(108, 15)
        lblLastErrorTypeTitle.TabIndex = 14
        lblLastErrorTypeTitle.Text = "Last Error Type :"
        '
        ' lblLastErrorTypeValue
        '
        lblLastErrorTypeValue.AutoSize = True
        lblLastErrorTypeValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblLastErrorTypeValue.ForeColor = Color.Gray
        lblLastErrorTypeValue.Location = New Point(260, 160)
        lblLastErrorTypeValue.Name = "lblLastErrorTypeValue"
        lblLastErrorTypeValue.Size = New Size(17, 15)
        lblLastErrorTypeValue.TabIndex = 15
        lblLastErrorTypeValue.Text = "--"
        '
        ' lblLastErrorTimeTitle
        '
        lblLastErrorTimeTitle.AutoSize = True
        lblLastErrorTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastErrorTimeTitle.Location = New Point(450, 160)
        lblLastErrorTimeTitle.Name = "lblLastErrorTimeTitle"
        lblLastErrorTimeTitle.Size = New Size(108, 15)
        lblLastErrorTimeTitle.TabIndex = 16
        lblLastErrorTimeTitle.Text = "Last Error Time :"
        '
        ' lblLastErrorTimeValue
        '
        lblLastErrorTimeValue.AutoSize = True
        lblLastErrorTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblLastErrorTimeValue.Location = New Point(680, 160)
        lblLastErrorTimeValue.Name = "lblLastErrorTimeValue"
        lblLastErrorTimeValue.Size = New Size(17, 15)
        lblLastErrorTimeValue.TabIndex = 17
        lblLastErrorTimeValue.Text = "--"
        '
        ' lblLastErrorMessageTitle
        '
        lblLastErrorMessageTitle.AutoSize = True
        lblLastErrorMessageTitle.Font = New Font("Segoe UI", 9.0F)
        lblLastErrorMessageTitle.Location = New Point(30, 190)
        lblLastErrorMessageTitle.Name = "lblLastErrorMessageTitle"
        lblLastErrorMessageTitle.Size = New Size(140, 15)
        lblLastErrorMessageTitle.TabIndex = 18
        lblLastErrorMessageTitle.Text = "Last Error Message :"
        '
        ' lblLastErrorMessageValue
        '
        lblLastErrorMessageValue.AutoSize = False
        lblLastErrorMessageValue.Font = New Font("Segoe UI", 9.0F)
        lblLastErrorMessageValue.Location = New Point(260, 190)
        lblLastErrorMessageValue.Name = "lblLastErrorMessageValue"
        lblLastErrorMessageValue.Size = New Size(1280, 30)
        lblLastErrorMessageValue.TabIndex = 19
        lblLastErrorMessageValue.Text = "--"
        '
        ' grpReadWritePerformance
        '
        grpReadWritePerformance.Controls.Add(lblReadPerfHeader)
        grpReadWritePerformance.Controls.Add(lblTotalReadOpsTitle)
        grpReadWritePerformance.Controls.Add(lblTotalReadOpsValue)
        grpReadWritePerformance.Controls.Add(lblSuccessfulReadsTitle)
        grpReadWritePerformance.Controls.Add(lblSuccessfulReadsValue)
        grpReadWritePerformance.Controls.Add(lblFailedReadsTitle)
        grpReadWritePerformance.Controls.Add(lblFailedReadsValue)
        grpReadWritePerformance.Controls.Add(lblAvgReadTimeTitle)
        grpReadWritePerformance.Controls.Add(lblAvgReadTimeValue)
        grpReadWritePerformance.Controls.Add(lblMinReadTimeTitle)
        grpReadWritePerformance.Controls.Add(lblMinReadTimeValue)
        grpReadWritePerformance.Controls.Add(lblMaxReadTimeTitle)
        grpReadWritePerformance.Controls.Add(lblMaxReadTimeValue)
        grpReadWritePerformance.Controls.Add(lblCurrentReadTimeTitle)
        grpReadWritePerformance.Controls.Add(lblCurrentReadTimeValue)
        grpReadWritePerformance.Controls.Add(lblWritePerfHeader)
        grpReadWritePerformance.Controls.Add(lblTotalWriteOpsTitle)
        grpReadWritePerformance.Controls.Add(lblTotalWriteOpsValue)
        grpReadWritePerformance.Controls.Add(lblSuccessfulWritesTitle)
        grpReadWritePerformance.Controls.Add(lblSuccessfulWritesValue)
        grpReadWritePerformance.Controls.Add(lblFailedWritesTitle)
        grpReadWritePerformance.Controls.Add(lblFailedWritesValue)
        grpReadWritePerformance.Controls.Add(lblAvgWriteTimeTitle)
        grpReadWritePerformance.Controls.Add(lblAvgWriteTimeValue)
        grpReadWritePerformance.Controls.Add(lblMinWriteTimeTitle)
        grpReadWritePerformance.Controls.Add(lblMinWriteTimeValue)
        grpReadWritePerformance.Controls.Add(lblMaxWriteTimeTitle)
        grpReadWritePerformance.Controls.Add(lblMaxWriteTimeValue)
        grpReadWritePerformance.Controls.Add(lblCurrentWriteTimeTitle)
        grpReadWritePerformance.Controls.Add(lblCurrentWriteTimeValue)
        grpReadWritePerformance.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpReadWritePerformance.Location = New Point(20, 1225)
        grpReadWritePerformance.Name = "grpReadWritePerformance"
        grpReadWritePerformance.Size = New Size(1570, 300)
        grpReadWritePerformance.TabIndex = 10
        grpReadWritePerformance.TabStop = False
        grpReadWritePerformance.Text = "Read / Write Performance"
        '
        ' lblReadPerfHeader
        '
        lblReadPerfHeader.AutoSize = True
        lblReadPerfHeader.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblReadPerfHeader.Location = New Point(30, 32)
        lblReadPerfHeader.Name = "lblReadPerfHeader"
        lblReadPerfHeader.Size = New Size(107, 17)
        lblReadPerfHeader.TabIndex = 0
        lblReadPerfHeader.Text = "Read Performance"
        '
        ' lblTotalReadOpsTitle
        '
        lblTotalReadOpsTitle.AutoSize = True
        lblTotalReadOpsTitle.Font = New Font("Segoe UI", 9.0F)
        lblTotalReadOpsTitle.Location = New Point(30, 62)
        lblTotalReadOpsTitle.Name = "lblTotalReadOpsTitle"
        lblTotalReadOpsTitle.Size = New Size(148, 15)
        lblTotalReadOpsTitle.TabIndex = 1
        lblTotalReadOpsTitle.Text = "Total Read Operations :"
        '
        ' lblTotalReadOpsValue
        '
        lblTotalReadOpsValue.AutoSize = True
        lblTotalReadOpsValue.Font = New Font("Segoe UI", 9.0F)
        lblTotalReadOpsValue.Location = New Point(260, 62)
        lblTotalReadOpsValue.Name = "lblTotalReadOpsValue"
        lblTotalReadOpsValue.Size = New Size(13, 15)
        lblTotalReadOpsValue.TabIndex = 2
        lblTotalReadOpsValue.Text = "0"
        '
        ' lblSuccessfulReadsTitle
        '
        lblSuccessfulReadsTitle.AutoSize = True
        lblSuccessfulReadsTitle.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulReadsTitle.Location = New Point(30, 92)
        lblSuccessfulReadsTitle.Name = "lblSuccessfulReadsTitle"
        lblSuccessfulReadsTitle.Size = New Size(112, 15)
        lblSuccessfulReadsTitle.TabIndex = 3
        lblSuccessfulReadsTitle.Text = "Successful Reads :"
        '
        ' lblSuccessfulReadsValue
        '
        lblSuccessfulReadsValue.AutoSize = True
        lblSuccessfulReadsValue.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulReadsValue.Location = New Point(260, 92)
        lblSuccessfulReadsValue.Name = "lblSuccessfulReadsValue"
        lblSuccessfulReadsValue.Size = New Size(13, 15)
        lblSuccessfulReadsValue.TabIndex = 4
        lblSuccessfulReadsValue.Text = "0"
        '
        ' lblFailedReadsTitle
        '
        lblFailedReadsTitle.AutoSize = True
        lblFailedReadsTitle.Font = New Font("Segoe UI", 9.0F)
        lblFailedReadsTitle.Location = New Point(30, 122)
        lblFailedReadsTitle.Name = "lblFailedReadsTitle"
        lblFailedReadsTitle.Size = New Size(89, 15)
        lblFailedReadsTitle.TabIndex = 5
        lblFailedReadsTitle.Text = "Failed Reads :"
        '
        ' lblFailedReadsValue
        '
        lblFailedReadsValue.AutoSize = True
        lblFailedReadsValue.Font = New Font("Segoe UI", 9.0F)
        lblFailedReadsValue.Location = New Point(260, 122)
        lblFailedReadsValue.Name = "lblFailedReadsValue"
        lblFailedReadsValue.Size = New Size(13, 15)
        lblFailedReadsValue.TabIndex = 6
        lblFailedReadsValue.Text = "0"
        '
        ' lblAvgReadTimeTitle
        '
        lblAvgReadTimeTitle.AutoSize = True
        lblAvgReadTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblAvgReadTimeTitle.Location = New Point(30, 152)
        lblAvgReadTimeTitle.Name = "lblAvgReadTimeTitle"
        lblAvgReadTimeTitle.Size = New Size(118, 15)
        lblAvgReadTimeTitle.TabIndex = 7
        lblAvgReadTimeTitle.Text = "Average Read Time :"
        '
        ' lblAvgReadTimeValue
        '
        lblAvgReadTimeValue.AutoSize = True
        lblAvgReadTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblAvgReadTimeValue.Location = New Point(260, 152)
        lblAvgReadTimeValue.Name = "lblAvgReadTimeValue"
        lblAvgReadTimeValue.Size = New Size(23, 15)
        lblAvgReadTimeValue.TabIndex = 8
        lblAvgReadTimeValue.Text = "--"
        '
        ' lblMinReadTimeTitle
        '
        lblMinReadTimeTitle.AutoSize = True
        lblMinReadTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblMinReadTimeTitle.Location = New Point(30, 182)
        lblMinReadTimeTitle.Name = "lblMinReadTimeTitle"
        lblMinReadTimeTitle.Size = New Size(122, 15)
        lblMinReadTimeTitle.TabIndex = 9
        lblMinReadTimeTitle.Text = "Minimum Read Time :"
        '
        ' lblMinReadTimeValue
        '
        lblMinReadTimeValue.AutoSize = True
        lblMinReadTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblMinReadTimeValue.Location = New Point(260, 182)
        lblMinReadTimeValue.Name = "lblMinReadTimeValue"
        lblMinReadTimeValue.Size = New Size(23, 15)
        lblMinReadTimeValue.TabIndex = 10
        lblMinReadTimeValue.Text = "--"
        '
        ' lblMaxReadTimeTitle
        '
        lblMaxReadTimeTitle.AutoSize = True
        lblMaxReadTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblMaxReadTimeTitle.Location = New Point(30, 212)
        lblMaxReadTimeTitle.Name = "lblMaxReadTimeTitle"
        lblMaxReadTimeTitle.Size = New Size(126, 15)
        lblMaxReadTimeTitle.TabIndex = 11
        lblMaxReadTimeTitle.Text = "Maximum Read Time :"
        '
        ' lblMaxReadTimeValue
        '
        lblMaxReadTimeValue.AutoSize = True
        lblMaxReadTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblMaxReadTimeValue.Location = New Point(260, 212)
        lblMaxReadTimeValue.Name = "lblMaxReadTimeValue"
        lblMaxReadTimeValue.Size = New Size(23, 15)
        lblMaxReadTimeValue.TabIndex = 12
        lblMaxReadTimeValue.Text = "--"
        '
        ' lblCurrentReadTimeTitle
        '
        lblCurrentReadTimeTitle.AutoSize = True
        lblCurrentReadTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblCurrentReadTimeTitle.Location = New Point(30, 242)
        lblCurrentReadTimeTitle.Name = "lblCurrentReadTimeTitle"
        lblCurrentReadTimeTitle.Size = New Size(116, 15)
        lblCurrentReadTimeTitle.TabIndex = 13
        lblCurrentReadTimeTitle.Text = "Current Read Time :"
        '
        ' lblCurrentReadTimeValue
        '
        lblCurrentReadTimeValue.AutoSize = True
        lblCurrentReadTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblCurrentReadTimeValue.Location = New Point(260, 242)
        lblCurrentReadTimeValue.Name = "lblCurrentReadTimeValue"
        lblCurrentReadTimeValue.Size = New Size(23, 15)
        lblCurrentReadTimeValue.TabIndex = 14
        lblCurrentReadTimeValue.Text = "--"
        '
        ' lblWritePerfHeader
        '
        lblWritePerfHeader.AutoSize = True
        lblWritePerfHeader.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblWritePerfHeader.Location = New Point(820, 32)
        lblWritePerfHeader.Name = "lblWritePerfHeader"
        lblWritePerfHeader.Size = New Size(111, 17)
        lblWritePerfHeader.TabIndex = 15
        lblWritePerfHeader.Text = "Write Performance"
        '
        ' lblTotalWriteOpsTitle
        '
        lblTotalWriteOpsTitle.AutoSize = True
        lblTotalWriteOpsTitle.Font = New Font("Segoe UI", 9.0F)
        lblTotalWriteOpsTitle.Location = New Point(820, 62)
        lblTotalWriteOpsTitle.Name = "lblTotalWriteOpsTitle"
        lblTotalWriteOpsTitle.Size = New Size(154, 15)
        lblTotalWriteOpsTitle.TabIndex = 16
        lblTotalWriteOpsTitle.Text = "Total Write Operations :"
        '
        ' lblTotalWriteOpsValue
        '
        lblTotalWriteOpsValue.AutoSize = True
        lblTotalWriteOpsValue.Font = New Font("Segoe UI", 9.0F)
        lblTotalWriteOpsValue.Location = New Point(1050, 62)
        lblTotalWriteOpsValue.Name = "lblTotalWriteOpsValue"
        lblTotalWriteOpsValue.Size = New Size(13, 15)
        lblTotalWriteOpsValue.TabIndex = 17
        lblTotalWriteOpsValue.Text = "0"
        '
        ' lblSuccessfulWritesTitle
        '
        lblSuccessfulWritesTitle.AutoSize = True
        lblSuccessfulWritesTitle.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulWritesTitle.Location = New Point(820, 92)
        lblSuccessfulWritesTitle.Name = "lblSuccessfulWritesTitle"
        lblSuccessfulWritesTitle.Size = New Size(118, 15)
        lblSuccessfulWritesTitle.TabIndex = 18
        lblSuccessfulWritesTitle.Text = "Successful Writes :"
        '
        ' lblSuccessfulWritesValue
        '
        lblSuccessfulWritesValue.AutoSize = True
        lblSuccessfulWritesValue.Font = New Font("Segoe UI", 9.0F)
        lblSuccessfulWritesValue.Location = New Point(1050, 92)
        lblSuccessfulWritesValue.Name = "lblSuccessfulWritesValue"
        lblSuccessfulWritesValue.Size = New Size(13, 15)
        lblSuccessfulWritesValue.TabIndex = 19
        lblSuccessfulWritesValue.Text = "0"
        '
        ' lblFailedWritesTitle
        '
        lblFailedWritesTitle.AutoSize = True
        lblFailedWritesTitle.Font = New Font("Segoe UI", 9.0F)
        lblFailedWritesTitle.Location = New Point(820, 122)
        lblFailedWritesTitle.Name = "lblFailedWritesTitle"
        lblFailedWritesTitle.Size = New Size(95, 15)
        lblFailedWritesTitle.TabIndex = 20
        lblFailedWritesTitle.Text = "Failed Writes :"
        '
        ' lblFailedWritesValue
        '
        lblFailedWritesValue.AutoSize = True
        lblFailedWritesValue.Font = New Font("Segoe UI", 9.0F)
        lblFailedWritesValue.Location = New Point(1050, 122)
        lblFailedWritesValue.Name = "lblFailedWritesValue"
        lblFailedWritesValue.Size = New Size(13, 15)
        lblFailedWritesValue.TabIndex = 21
        lblFailedWritesValue.Text = "0"
        '
        ' lblAvgWriteTimeTitle
        '
        lblAvgWriteTimeTitle.AutoSize = True
        lblAvgWriteTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblAvgWriteTimeTitle.Location = New Point(820, 152)
        lblAvgWriteTimeTitle.Name = "lblAvgWriteTimeTitle"
        lblAvgWriteTimeTitle.Size = New Size(124, 15)
        lblAvgWriteTimeTitle.TabIndex = 22
        lblAvgWriteTimeTitle.Text = "Average Write Time :"
        '
        ' lblAvgWriteTimeValue
        '
        lblAvgWriteTimeValue.AutoSize = True
        lblAvgWriteTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblAvgWriteTimeValue.Location = New Point(1050, 152)
        lblAvgWriteTimeValue.Name = "lblAvgWriteTimeValue"
        lblAvgWriteTimeValue.Size = New Size(23, 15)
        lblAvgWriteTimeValue.TabIndex = 23
        lblAvgWriteTimeValue.Text = "--"
        '
        ' lblMinWriteTimeTitle
        '
        lblMinWriteTimeTitle.AutoSize = True
        lblMinWriteTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblMinWriteTimeTitle.Location = New Point(820, 182)
        lblMinWriteTimeTitle.Name = "lblMinWriteTimeTitle"
        lblMinWriteTimeTitle.Size = New Size(128, 15)
        lblMinWriteTimeTitle.TabIndex = 24
        lblMinWriteTimeTitle.Text = "Minimum Write Time :"
        '
        ' lblMinWriteTimeValue
        '
        lblMinWriteTimeValue.AutoSize = True
        lblMinWriteTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblMinWriteTimeValue.Location = New Point(1050, 182)
        lblMinWriteTimeValue.Name = "lblMinWriteTimeValue"
        lblMinWriteTimeValue.Size = New Size(23, 15)
        lblMinWriteTimeValue.TabIndex = 25
        lblMinWriteTimeValue.Text = "--"
        '
        ' lblMaxWriteTimeTitle
        '
        lblMaxWriteTimeTitle.AutoSize = True
        lblMaxWriteTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblMaxWriteTimeTitle.Location = New Point(820, 212)
        lblMaxWriteTimeTitle.Name = "lblMaxWriteTimeTitle"
        lblMaxWriteTimeTitle.Size = New Size(132, 15)
        lblMaxWriteTimeTitle.TabIndex = 26
        lblMaxWriteTimeTitle.Text = "Maximum Write Time :"
        '
        ' lblMaxWriteTimeValue
        '
        lblMaxWriteTimeValue.AutoSize = True
        lblMaxWriteTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblMaxWriteTimeValue.Location = New Point(1050, 212)
        lblMaxWriteTimeValue.Name = "lblMaxWriteTimeValue"
        lblMaxWriteTimeValue.Size = New Size(23, 15)
        lblMaxWriteTimeValue.TabIndex = 27
        lblMaxWriteTimeValue.Text = "--"
        '
        ' lblCurrentWriteTimeTitle
        '
        lblCurrentWriteTimeTitle.AutoSize = True
        lblCurrentWriteTimeTitle.Font = New Font("Segoe UI", 9.0F)
        lblCurrentWriteTimeTitle.Location = New Point(820, 242)
        lblCurrentWriteTimeTitle.Name = "lblCurrentWriteTimeTitle"
        lblCurrentWriteTimeTitle.Size = New Size(122, 15)
        lblCurrentWriteTimeTitle.TabIndex = 28
        lblCurrentWriteTimeTitle.Text = "Current Write Time :"
        '
        ' lblCurrentWriteTimeValue
        '
        lblCurrentWriteTimeValue.AutoSize = True
        lblCurrentWriteTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblCurrentWriteTimeValue.Location = New Point(1050, 242)
        lblCurrentWriteTimeValue.Name = "lblCurrentWriteTimeValue"
        lblCurrentWriteTimeValue.Size = New Size(23, 15)
        lblCurrentWriteTimeValue.TabIndex = 29
        lblCurrentWriteTimeValue.Text = "--"
        '
        ' DiagnosticsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.WhiteSmoke
        Controls.Add(grpReadWritePerformance)
        Controls.Add(grpCommunicationErrors)
        Controls.Add(grpConnectionStatistics)
        Controls.Add(grpNetworkQuality)
        Controls.Add(grpCommunicationInfo)
        Controls.Add(grpDeviceInfo)
        Controls.Add(grpConnection)
        Controls.Add(grpSystemHealth)
        Controls.Add(grpNetwork)
        Controls.Add(grpGeneral)
        Controls.Add(grpStatusIndicator)
        Name = "DiagnosticsControl"
        Size = New Size(1611, 1545)
        grpStatusIndicator.ResumeLayout(False)
        grpGeneral.ResumeLayout(False)
        grpGeneral.PerformLayout()
        grpNetwork.ResumeLayout(False)
        grpNetwork.PerformLayout()
        grpSystemHealth.ResumeLayout(False)
        grpSystemHealth.PerformLayout()
        grpConnection.ResumeLayout(False)
        grpConnection.PerformLayout()
        grpDeviceInfo.ResumeLayout(False)
        grpDeviceInfo.PerformLayout()
        grpCommunicationInfo.ResumeLayout(False)
        grpCommunicationInfo.PerformLayout()
        grpNetworkQuality.ResumeLayout(False)
        grpNetworkQuality.PerformLayout()
        grpConnectionStatistics.ResumeLayout(False)
        grpConnectionStatistics.PerformLayout()
        grpCommunicationErrors.ResumeLayout(False)
        grpCommunicationErrors.PerformLayout()
        grpReadWritePerformance.ResumeLayout(False)
        grpReadWritePerformance.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpStatusIndicator As GroupBox
    Friend WithEvents pnlStatusLed As Panel
    Friend WithEvents lblStatusText As Label
    Friend WithEvents lblStatusDetail As Label
    Friend WithEvents grpGeneral As GroupBox
    Friend WithEvents lblPlcNameTitle As Label
    Friend WithEvents lblPlcNameValue As Label
    Friend WithEvents lblCpuTypeTitle As Label
    Friend WithEvents lblCpuTypeValue As Label
    Friend WithEvents lblPlcFamilyTitle As Label
    Friend WithEvents lblPlcFamilyValue As Label
    Friend WithEvents lblCommDriverTitle As Label
    Friend WithEvents lblCommDriverValue As Label
    Friend WithEvents lblConnTypeTitle As Label
    Friend WithEvents lblConnTypeValue As Label
    Friend WithEvents grpNetwork As GroupBox
    Friend WithEvents lblIpAddressTitle As Label
    Friend WithEvents lblIpAddressValue As Label
    Friend WithEvents lblRackTitle As Label
    Friend WithEvents lblRackValue As Label
    Friend WithEvents lblSlotTitle As Label
    Friend WithEvents lblSlotValue As Label
    Friend WithEvents lblCommTimeoutTitle As Label
    Friend WithEvents lblCommTimeoutValue As Label
    Friend WithEvents lblKeepAliveTitle As Label
    Friend WithEvents lblKeepAliveValue As Label
    Friend WithEvents grpSystemHealth As GroupBox
    Friend WithEvents lblHealthTitle As Label
    Friend WithEvents lblHealthValue As Label
    Friend WithEvents lblAlarmStatusTitle As Label
    Friend WithEvents lblAlarmStatusValue As Label
    Friend WithEvents lblActiveAlarmCountTitle As Label
    Friend WithEvents lblActiveAlarmCountValue As Label
    Friend WithEvents grpConnection As GroupBox
    Friend WithEvents lblConnStateTitle As Label
    Friend WithEvents lblConnStateValue As Label
    Friend WithEvents lblConnectedSinceTitle As Label
    Friend WithEvents lblConnectedSinceValue As Label
    Friend WithEvents lblConnectionTimeTitle As Label
    Friend WithEvents lblConnectionTimeValue As Label
    Friend WithEvents lblLastCommTitle As Label
    Friend WithEvents lblLastCommValue As Label
    Friend WithEvents lblLastReadTitle As Label
    Friend WithEvents lblLastReadValue As Label
    Friend WithEvents lblLastWriteTitle As Label
    Friend WithEvents lblLastWriteValue As Label
    Friend WithEvents grpDeviceInfo As GroupBox
    Friend WithEvents lblFirmwareTitle As Label
    Friend WithEvents lblFirmwareValue As Label
    Friend WithEvents lblHardwareTitle As Label
    Friend WithEvents lblHardwareValue As Label
    Friend WithEvents lblOrderNumberTitle As Label
    Friend WithEvents lblOrderNumberValue As Label
    Friend WithEvents lblSerialNumberTitle As Label
    Friend WithEvents lblSerialNumberValue As Label
    Friend WithEvents lblManufacturerTitle As Label
    Friend WithEvents lblManufacturerValue As Label
    Friend WithEvents lblModuleNameTitle As Label
    Friend WithEvents lblModuleNameValue As Label
    Friend WithEvents grpCommunicationInfo As GroupBox
    Friend WithEvents lblPollingStatusTitle As Label
    Friend WithEvents lblPollingStatusValue As Label
    Friend WithEvents lblPollingTitle As Label
    Friend WithEvents lblPollingValue As Label
    Friend WithEvents lblPingTitle As Label
    Friend WithEvents lblPingValue As Label
    Friend WithEvents lblLatencyTitle As Label
    Friend WithEvents lblLatencyValue As Label
    Friend WithEvents lblReadTimeoutTitle As Label
    Friend WithEvents lblReadTimeoutValue As Label
    Friend WithEvents lblWriteTimeoutTitle As Label
    Friend WithEvents lblWriteTimeoutValue As Label
    Friend WithEvents grpNetworkQuality As GroupBox
    Friend WithEvents pnlQualityLed As Panel
    Friend WithEvents lblNetworkQualityValue As Label
    Friend WithEvents lblNetworkQualityDesc As Label
    Friend WithEvents lblCurrentPingTitle As Label
    Friend WithEvents lblCurrentPingValue As Label
    Friend WithEvents lblAvgPingTitle As Label
    Friend WithEvents lblAvgPingValue As Label
    Friend WithEvents lblMinPingTitle As Label
    Friend WithEvents lblMinPingValue As Label
    Friend WithEvents lblMaxPingTitle As Label
    Friend WithEvents lblMaxPingValue As Label
    Friend WithEvents lblCurrentLatencyTitle As Label
    Friend WithEvents lblCurrentLatencyValue As Label
    Friend WithEvents lblAvgLatencyTitle As Label
    Friend WithEvents lblAvgLatencyValue As Label
    Friend WithEvents lblPacketLossTitle As Label
    Friend WithEvents lblPacketLossValue As Label
    Friend WithEvents grpConnectionStatistics As GroupBox
    Friend WithEvents lblTotalAttemptsTitle As Label
    Friend WithEvents lblTotalAttemptsValue As Label
    Friend WithEvents lblSuccessfulConnTitle As Label
    Friend WithEvents lblSuccessfulConnValue As Label
    Friend WithEvents lblFailedConnTitle As Label
    Friend WithEvents lblFailedConnValue As Label
    Friend WithEvents lblAutoReconnectCountTitle As Label
    Friend WithEvents lblAutoReconnectCountValue As Label
    Friend WithEvents lblManualConnectCountTitle As Label
    Friend WithEvents lblManualConnectCountValue As Label
    Friend WithEvents lblManualDisconnectCountTitle As Label
    Friend WithEvents lblManualDisconnectCountValue As Label
    Friend WithEvents lblConnectionLossCountTitle As Label
    Friend WithEvents lblConnectionLossCountValue As Label
    Friend WithEvents lblSessionUptimeTitle As Label
    Friend WithEvents lblSessionUptimeValue As Label
    Friend WithEvents lblTotalConnectedTimeTitle As Label
    Friend WithEvents lblTotalConnectedTimeValue As Label
    Friend WithEvents lblLongestConnDurationTitle As Label
    Friend WithEvents lblLongestConnDurationValue As Label
    Friend WithEvents lblAvgConnDurationTitle As Label
    Friend WithEvents lblAvgConnDurationValue As Label
    Friend WithEvents lblLastDisconnectTimeTitle As Label
    Friend WithEvents lblLastDisconnectTimeValue As Label
    Friend WithEvents grpCommunicationErrors As GroupBox
    Friend WithEvents lblTotalCommErrorsTitle As Label
    Friend WithEvents lblTotalCommErrorsValue As Label
    Friend WithEvents lblReadErrorsTitle As Label
    Friend WithEvents lblReadErrorsValue As Label
    Friend WithEvents lblWriteErrorsTitle As Label
    Friend WithEvents lblWriteErrorsValue As Label
    Friend WithEvents lblTimeoutErrorsTitle As Label
    Friend WithEvents lblTimeoutErrorsValue As Label
    Friend WithEvents lblConnectionErrorsTitle As Label
    Friend WithEvents lblConnectionErrorsValue As Label
    Friend WithEvents lblReconnectFailuresTitle As Label
    Friend WithEvents lblReconnectFailuresValue As Label
    Friend WithEvents lblProtocolErrorsTitle As Label
    Friend WithEvents lblProtocolErrorsValue As Label
    Friend WithEvents lblLastErrorTypeTitle As Label
    Friend WithEvents lblLastErrorTypeValue As Label
    Friend WithEvents lblLastErrorTimeTitle As Label
    Friend WithEvents lblLastErrorTimeValue As Label
    Friend WithEvents lblLastErrorMessageTitle As Label
    Friend WithEvents lblLastErrorMessageValue As Label
    Friend WithEvents grpReadWritePerformance As GroupBox
    Friend WithEvents lblReadPerfHeader As Label
    Friend WithEvents lblTotalReadOpsTitle As Label
    Friend WithEvents lblTotalReadOpsValue As Label
    Friend WithEvents lblSuccessfulReadsTitle As Label
    Friend WithEvents lblSuccessfulReadsValue As Label
    Friend WithEvents lblFailedReadsTitle As Label
    Friend WithEvents lblFailedReadsValue As Label
    Friend WithEvents lblAvgReadTimeTitle As Label
    Friend WithEvents lblAvgReadTimeValue As Label
    Friend WithEvents lblMinReadTimeTitle As Label
    Friend WithEvents lblMinReadTimeValue As Label
    Friend WithEvents lblMaxReadTimeTitle As Label
    Friend WithEvents lblMaxReadTimeValue As Label
    Friend WithEvents lblCurrentReadTimeTitle As Label
    Friend WithEvents lblCurrentReadTimeValue As Label
    Friend WithEvents lblWritePerfHeader As Label
    Friend WithEvents lblTotalWriteOpsTitle As Label
    Friend WithEvents lblTotalWriteOpsValue As Label
    Friend WithEvents lblSuccessfulWritesTitle As Label
    Friend WithEvents lblSuccessfulWritesValue As Label
    Friend WithEvents lblFailedWritesTitle As Label
    Friend WithEvents lblFailedWritesValue As Label
    Friend WithEvents lblAvgWriteTimeTitle As Label
    Friend WithEvents lblAvgWriteTimeValue As Label
    Friend WithEvents lblMinWriteTimeTitle As Label
    Friend WithEvents lblMinWriteTimeValue As Label
    Friend WithEvents lblMaxWriteTimeTitle As Label
    Friend WithEvents lblMaxWriteTimeValue As Label
    Friend WithEvents lblCurrentWriteTimeTitle As Label
    Friend WithEvents lblCurrentWriteTimeValue As Label

End Class
