<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        btnConnect = New Button()
        lblStatus = New Label()
        btnDisconnect = New Button()
        GroupConnection = New GroupBox()
        lblHealthStatus = New Label()
        lblHealthTitle = New Label()
        lblActiveAlarmCount = New Label()
        lblAlarmStatus = New Label()
        lblConnectionTimeValue = New Label()
        lblConnectionTimeTitle = New Label()
        lblPollingValue = New Label()
        lblPollingTitle = New Label()
        lblLastReadValue = New Label()
        lblLastReadTitle = New Label()
        lblPingValue = New Label()
        lblPingTitle = New Label()
        txtSlot = New TextBox()
        txtRack = New TextBox()
        lblSlot = New Label()
        txtIP = New TextBox()
        lblRack = New Label()
        lblIP = New Label()
        grpRead = New GroupBox()
        lblOtoCalismaİzniValue = New Label()
        lblPaletVarValue = New Label()
        lblTipkoduValue = New Label()
        lblSerinoValue = New Label()
        lblOtoCalismaİzniText = New Label()
        lblPaletVarTitle = New Label()
        lblTipKoduTitle = New Label()
        lblSeriNoTitle = New Label()
        lblHariciValue = New Label()
        lblHariciTitle = New Label()
        lblRdifvarValue = New Label()
        lblRfidVarTitle = New Label()
        lblIsEmriValue = New Label()
        lblIstEmriTitle = New Label()
        lblPC_Baslangic_IstNoValue = New Label()
        lblPC_Baslangic_IstNoTitle = New Label()
        lblIstNoValue = New Label()
        lblIstNoTitle = New Label()
        lblHatNoValue = New Label()
        lblHatNoTitle = New Label()
        btnRead = New Button()
        btnWrite = New Button()
        grpWrite = New GroupBox()
        txtWriteValue = New TextBox()
        cmbWriteVariable = New ComboBox()
        lblWriteValue = New Label()
        lblWriteVariable = New Label()
        plcTimer = New Timer(components)
        lstLogs = New ListBox()
        dgvAlarms = New DataGridView()
        colTime = New DataGridViewTextBoxColumn()
        colSeverity = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colOld = New DataGridViewTextBoxColumn()
        colNew = New DataGridViewTextBoxColumn()
        cmbLogLevel = New ComboBox()
        lblAlarmHistory = New Label()
        lblTagHistory = New Label()
        dgvTagHistory = New DataGridView()
        colHistoryTime = New DataGridViewTextBoxColumn()
        colHistoryTag = New DataGridViewTextBoxColumn()
        colHistoryOldValue = New DataGridViewTextBoxColumn()
        colHistoryNewValue = New DataGridViewTextBoxColumn()
        pnlMenu = New Panel()
        btnSettings = New Label()
        btnTagManager = New Label()
        btnAlarms = New Label()
        btnDiagnostics = New Label()
        btnPLCMonitor = New Label()
        btnDashboard = New Label()
        lblTitle = New Label()
        pnlContent = New Panel()
        GroupConnection.SuspendLayout()
        grpRead.SuspendLayout()
        grpWrite.SuspendLayout()
        CType(dgvAlarms, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvTagHistory, ComponentModel.ISupportInitialize).BeginInit()
        pnlMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnConnect
        ' 
        btnConnect.Location = New Point(25, 480)
        btnConnect.Name = "btnConnect"
        btnConnect.Size = New Size(75, 23)
        btnConnect.TabIndex = 1
        btnConnect.Text = "Connect"
        btnConnect.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(22, 166)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(144, 15)
        lblStatus.TabIndex = 3
        lblStatus.Text = "PLC Status : Disconnected"
        ' 
        ' btnDisconnect
        ' 
        btnDisconnect.Location = New Point(133, 480)
        btnDisconnect.Name = "btnDisconnect"
        btnDisconnect.Size = New Size(75, 23)
        btnDisconnect.TabIndex = 5
        btnDisconnect.Text = "Disconnect"
        btnDisconnect.UseVisualStyleBackColor = True
        ' 
        ' GroupConnection
        ' 
        GroupConnection.Controls.Add(lblHealthStatus)
        GroupConnection.Controls.Add(lblHealthTitle)
        GroupConnection.Controls.Add(lblActiveAlarmCount)
        GroupConnection.Controls.Add(lblAlarmStatus)
        GroupConnection.Controls.Add(lblConnectionTimeValue)
        GroupConnection.Controls.Add(lblConnectionTimeTitle)
        GroupConnection.Controls.Add(lblPollingValue)
        GroupConnection.Controls.Add(lblPollingTitle)
        GroupConnection.Controls.Add(lblLastReadValue)
        GroupConnection.Controls.Add(lblLastReadTitle)
        GroupConnection.Controls.Add(lblPingValue)
        GroupConnection.Controls.Add(lblPingTitle)
        GroupConnection.Controls.Add(btnConnect)
        GroupConnection.Controls.Add(txtSlot)
        GroupConnection.Controls.Add(txtRack)
        GroupConnection.Controls.Add(lblSlot)
        GroupConnection.Controls.Add(txtIP)
        GroupConnection.Controls.Add(btnDisconnect)
        GroupConnection.Controls.Add(lblStatus)
        GroupConnection.Controls.Add(lblRack)
        GroupConnection.Controls.Add(lblIP)
        GroupConnection.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        GroupConnection.Location = New Point(1300, 21)
        GroupConnection.Name = "GroupConnection"
        GroupConnection.Size = New Size(218, 551)
        GroupConnection.TabIndex = 10
        GroupConnection.TabStop = False
        GroupConnection.Text = "PLC Diagnostics"
        ' 
        ' lblHealthStatus
        ' 
        lblHealthStatus.AutoSize = True
        lblHealthStatus.ForeColor = Color.Green
        lblHealthStatus.Location = New Point(110, 262)
        lblHealthStatus.Name = "lblHealthStatus"
        lblHealthStatus.Size = New Size(51, 15)
        lblHealthStatus.TabIndex = 20
        lblHealthStatus.Text = " Healthy"
        ' 
        ' lblHealthTitle
        ' 
        lblHealthTitle.AutoSize = True
        lblHealthTitle.Location = New Point(22, 262)
        lblHealthTitle.Name = "lblHealthTitle"
        lblHealthTitle.Size = New Size(89, 15)
        lblHealthTitle.TabIndex = 20
        lblHealthTitle.Text = "System Health :"
        ' 
        ' lblActiveAlarmCount
        ' 
        lblActiveAlarmCount.AutoSize = True
        lblActiveAlarmCount.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblActiveAlarmCount.Location = New Point(25, 233)
        lblActiveAlarmCount.Name = "lblActiveAlarmCount"
        lblActiveAlarmCount.Size = New Size(78, 13)
        lblActiveAlarmCount.TabIndex = 26
        lblActiveAlarmCount.Text = "Active alarms : 0"
        ' 
        ' lblAlarmStatus
        ' 
        lblAlarmStatus.AutoSize = True
        lblAlarmStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAlarmStatus.ForeColor = Color.Green
        lblAlarmStatus.Location = New Point(22, 204)
        lblAlarmStatus.Name = "lblAlarmStatus"
        lblAlarmStatus.Size = New Size(112, 15)
        lblAlarmStatus.TabIndex = 22
        lblAlarmStatus.Text = "Alarm Status : NORMAL"
        ' 
        ' lblConnectionTimeValue
        ' 
        lblConnectionTimeValue.AutoSize = True
        lblConnectionTimeValue.Location = New Point(140, 445)
        lblConnectionTimeValue.Name = "lblConnectionTimeValue"
        lblConnectionTimeValue.Size = New Size(49, 15)
        lblConnectionTimeValue.TabIndex = 24
        lblConnectionTimeValue.Text = "00:00:00"
        ' 
        ' lblConnectionTimeTitle
        ' 
        lblConnectionTimeTitle.AutoSize = True
        lblConnectionTimeTitle.Location = New Point(22, 445)
        lblConnectionTimeTitle.Name = "lblConnectionTimeTitle"
        lblConnectionTimeTitle.Size = New Size(105, 15)
        lblConnectionTimeTitle.TabIndex = 23
        lblConnectionTimeTitle.Text = "Connection Time :"
        ' 
        ' lblPollingValue
        ' 
        lblPollingValue.AutoSize = True
        lblPollingValue.Location = New Point(98, 422)
        lblPollingValue.Name = "lblPollingValue"
        lblPollingValue.Size = New Size(50, 15)
        lblPollingValue.TabIndex = 22
        lblPollingValue.Text = "1000 ms"
        ' 
        ' lblPollingTitle
        ' 
        lblPollingTitle.AutoSize = True
        lblPollingTitle.Location = New Point(22, 422)
        lblPollingTitle.Name = "lblPollingTitle"
        lblPollingTitle.Size = New Size(50, 15)
        lblPollingTitle.TabIndex = 21
        lblPollingTitle.Text = "Polling :"
        ' 
        ' lblLastReadValue
        ' 
        lblLastReadValue.AutoSize = True
        lblLastReadValue.Location = New Point(110, 397)
        lblLastReadValue.Name = "lblLastReadValue"
        lblLastReadValue.Size = New Size(17, 15)
        lblLastReadValue.TabIndex = 20
        lblLastReadValue.Text = "--"
        ' 
        ' lblLastReadTitle
        ' 
        lblLastReadTitle.AutoSize = True
        lblLastReadTitle.Location = New Point(22, 397)
        lblLastReadTitle.Name = "lblLastReadTitle"
        lblLastReadTitle.Size = New Size(63, 15)
        lblLastReadTitle.TabIndex = 19
        lblLastReadTitle.Text = "Last Read :"
        ' 
        ' lblPingValue
        ' 
        lblPingValue.AutoSize = True
        lblPingValue.Location = New Point(83, 368)
        lblPingValue.Name = "lblPingValue"
        lblPingValue.Size = New Size(17, 15)
        lblPingValue.TabIndex = 18
        lblPingValue.Text = "--"
        ' 
        ' lblPingTitle
        ' 
        lblPingTitle.AutoSize = True
        lblPingTitle.Location = New Point(22, 368)
        lblPingTitle.Name = "lblPingTitle"
        lblPingTitle.Size = New Size(37, 15)
        lblPingTitle.TabIndex = 17
        lblPingTitle.Text = "Ping :"
        ' 
        ' txtSlot
        ' 
        txtSlot.Location = New Point(89, 111)
        txtSlot.Name = "txtSlot"
        txtSlot.Size = New Size(100, 23)
        txtSlot.TabIndex = 16
        txtSlot.Text = "1"
        ' 
        ' txtRack
        ' 
        txtRack.Location = New Point(89, 73)
        txtRack.Name = "txtRack"
        txtRack.Size = New Size(100, 23)
        txtRack.TabIndex = 14
        txtRack.Text = "0"
        ' 
        ' lblSlot
        ' 
        lblSlot.AutoSize = True
        lblSlot.Location = New Point(22, 114)
        lblSlot.Name = "lblSlot"
        lblSlot.Size = New Size(27, 15)
        lblSlot.TabIndex = 15
        lblSlot.Text = "Slot"
        ' 
        ' txtIP
        ' 
        txtIP.Location = New Point(89, 41)
        txtIP.Name = "txtIP"
        txtIP.Size = New Size(100, 23)
        txtIP.TabIndex = 12
        txtIP.Text = "192.168.1.10"
        ' 
        ' lblRack
        ' 
        lblRack.AutoSize = True
        lblRack.Location = New Point(22, 76)
        lblRack.Name = "lblRack"
        lblRack.Size = New Size(32, 15)
        lblRack.TabIndex = 13
        lblRack.Text = "Rack"
        ' 
        ' lblIP
        ' 
        lblIP.AutoSize = True
        lblIP.Location = New Point(6, 44)
        lblIP.Name = "lblIP"
        lblIP.Size = New Size(62, 15)
        lblIP.TabIndex = 11
        lblIP.Text = "IP Address"
        ' 
        ' grpRead
        ' 
        grpRead.Controls.Add(lblOtoCalismaİzniValue)
        grpRead.Controls.Add(lblPaletVarValue)
        grpRead.Controls.Add(lblTipkoduValue)
        grpRead.Controls.Add(lblSerinoValue)
        grpRead.Controls.Add(lblOtoCalismaİzniText)
        grpRead.Controls.Add(lblPaletVarTitle)
        grpRead.Controls.Add(lblTipKoduTitle)
        grpRead.Controls.Add(lblSeriNoTitle)
        grpRead.Controls.Add(lblHariciValue)
        grpRead.Controls.Add(lblHariciTitle)
        grpRead.Controls.Add(lblRdifvarValue)
        grpRead.Controls.Add(lblRfidVarTitle)
        grpRead.Controls.Add(lblIsEmriValue)
        grpRead.Controls.Add(lblIstEmriTitle)
        grpRead.Controls.Add(lblPC_Baslangic_IstNoValue)
        grpRead.Controls.Add(lblPC_Baslangic_IstNoTitle)
        grpRead.Controls.Add(lblIstNoValue)
        grpRead.Controls.Add(lblIstNoTitle)
        grpRead.Controls.Add(lblHatNoValue)
        grpRead.Controls.Add(lblHatNoTitle)
        grpRead.Controls.Add(btnRead)
        grpRead.Location = New Point(349, 12)
        grpRead.Name = "grpRead"
        grpRead.Size = New Size(430, 560)
        grpRead.TabIndex = 11
        grpRead.TabStop = False
        grpRead.Text = "Plc Read "
        ' 
        ' lblOtoCalismaİzniValue
        ' 
        lblOtoCalismaİzniValue.BorderStyle = BorderStyle.FixedSingle
        lblOtoCalismaİzniValue.Location = New Point(121, 431)
        lblOtoCalismaİzniValue.Name = "lblOtoCalismaİzniValue"
        lblOtoCalismaİzniValue.Size = New Size(233, 23)
        lblOtoCalismaİzniValue.TabIndex = 21
        lblOtoCalismaİzniValue.Text = "-"
        lblOtoCalismaİzniValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPaletVarValue
        ' 
        lblPaletVarValue.BorderStyle = BorderStyle.FixedSingle
        lblPaletVarValue.Location = New Point(102, 389)
        lblPaletVarValue.Name = "lblPaletVarValue"
        lblPaletVarValue.Size = New Size(252, 23)
        lblPaletVarValue.TabIndex = 20
        lblPaletVarValue.Text = "-"
        lblPaletVarValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTipkoduValue
        ' 
        lblTipkoduValue.BorderStyle = BorderStyle.FixedSingle
        lblTipkoduValue.Location = New Point(102, 344)
        lblTipkoduValue.Name = "lblTipkoduValue"
        lblTipkoduValue.Size = New Size(252, 23)
        lblTipkoduValue.TabIndex = 19
        lblTipkoduValue.Text = "-"
        lblTipkoduValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSerinoValue
        ' 
        lblSerinoValue.BorderStyle = BorderStyle.FixedSingle
        lblSerinoValue.Location = New Point(102, 304)
        lblSerinoValue.Name = "lblSerinoValue"
        lblSerinoValue.Size = New Size(252, 30)
        lblSerinoValue.TabIndex = 18
        lblSerinoValue.Text = "-"
        lblSerinoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblOtoCalismaİzniText
        ' 
        lblOtoCalismaİzniText.AutoSize = True
        lblOtoCalismaİzniText.Location = New Point(17, 435)
        lblOtoCalismaİzniText.Name = "lblOtoCalismaİzniText"
        lblOtoCalismaİzniText.Size = New Size(96, 15)
        lblOtoCalismaİzniText.TabIndex = 17
        lblOtoCalismaİzniText.Text = "OtoCalismaİzni : "
        ' 
        ' lblPaletVarTitle
        ' 
        lblPaletVarTitle.AutoSize = True
        lblPaletVarTitle.Location = New Point(17, 389)
        lblPaletVarTitle.Name = "lblPaletVarTitle"
        lblPaletVarTitle.Size = New Size(55, 15)
        lblPaletVarTitle.TabIndex = 16
        lblPaletVarTitle.Text = "PaletVar :"
        ' 
        ' lblTipKoduTitle
        ' 
        lblTipKoduTitle.AutoSize = True
        lblTipKoduTitle.Location = New Point(17, 344)
        lblTipKoduTitle.Name = "lblTipKoduTitle"
        lblTipKoduTitle.Size = New Size(63, 15)
        lblTipKoduTitle.TabIndex = 14
        lblTipKoduTitle.Text = "Tip_Kodu :"
        ' 
        ' lblSeriNoTitle
        ' 
        lblSeriNoTitle.AutoSize = True
        lblSeriNoTitle.Location = New Point(17, 308)
        lblSeriNoTitle.Name = "lblSeriNoTitle"
        lblSeriNoTitle.Size = New Size(53, 15)
        lblSeriNoTitle.TabIndex = 13
        lblSeriNoTitle.Text = "Seri_No :"
        ' 
        ' lblHariciValue
        ' 
        lblHariciValue.BorderStyle = BorderStyle.FixedSingle
        lblHariciValue.Location = New Point(102, 263)
        lblHariciValue.Name = "lblHariciValue"
        lblHariciValue.Size = New Size(252, 23)
        lblHariciValue.TabIndex = 12
        lblHariciValue.Text = "-"
        lblHariciValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblHariciTitle
        ' 
        lblHariciTitle.AutoSize = True
        lblHariciTitle.Location = New Point(17, 267)
        lblHariciTitle.Name = "lblHariciTitle"
        lblHariciTitle.Size = New Size(47, 15)
        lblHariciTitle.TabIndex = 11
        lblHariciTitle.Text = "Harici : "
        ' 
        ' lblRdifvarValue
        ' 
        lblRdifvarValue.BorderStyle = BorderStyle.FixedSingle
        lblRdifvarValue.Location = New Point(102, 223)
        lblRdifvarValue.Name = "lblRdifvarValue"
        lblRdifvarValue.Size = New Size(252, 23)
        lblRdifvarValue.TabIndex = 10
        lblRdifvarValue.Text = "-"
        lblRdifvarValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRfidVarTitle
        ' 
        lblRfidVarTitle.AutoSize = True
        lblRfidVarTitle.Location = New Point(17, 227)
        lblRfidVarTitle.Name = "lblRfidVarTitle"
        lblRfidVarTitle.Size = New Size(53, 15)
        lblRfidVarTitle.TabIndex = 9
        lblRfidVarTitle.Text = "RfidVar : "
        ' 
        ' lblIsEmriValue
        ' 
        lblIsEmriValue.BorderStyle = BorderStyle.FixedSingle
        lblIsEmriValue.Location = New Point(102, 181)
        lblIsEmriValue.Name = "lblIsEmriValue"
        lblIsEmriValue.Size = New Size(252, 23)
        lblIsEmriValue.TabIndex = 8
        lblIsEmriValue.Text = "-"
        lblIsEmriValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblIstEmriTitle
        ' 
        lblIstEmriTitle.AutoSize = True
        lblIstEmriTitle.Location = New Point(17, 185)
        lblIstEmriTitle.Name = "lblIstEmriTitle"
        lblIstEmriTitle.Size = New Size(51, 15)
        lblIstEmriTitle.TabIndex = 7
        lblIstEmriTitle.Text = "Is Emri : "
        ' 
        ' lblPC_Baslangic_IstNoValue
        ' 
        lblPC_Baslangic_IstNoValue.BorderStyle = BorderStyle.FixedSingle
        lblPC_Baslangic_IstNoValue.Location = New Point(121, 143)
        lblPC_Baslangic_IstNoValue.Name = "lblPC_Baslangic_IstNoValue"
        lblPC_Baslangic_IstNoValue.Size = New Size(233, 23)
        lblPC_Baslangic_IstNoValue.TabIndex = 6
        lblPC_Baslangic_IstNoValue.Text = "-"
        lblPC_Baslangic_IstNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPC_Baslangic_IstNoTitle
        ' 
        lblPC_Baslangic_IstNoTitle.AutoSize = True
        lblPC_Baslangic_IstNoTitle.Location = New Point(6, 147)
        lblPC_Baslangic_IstNoTitle.Name = "lblPC_Baslangic_IstNoTitle"
        lblPC_Baslangic_IstNoTitle.Size = New Size(116, 15)
        lblPC_Baslangic_IstNoTitle.TabIndex = 5
        lblPC_Baslangic_IstNoTitle.Text = "PC_Baslangic_IstNo :"
        ' 
        ' lblIstNoValue
        ' 
        lblIstNoValue.BorderStyle = BorderStyle.FixedSingle
        lblIstNoValue.Location = New Point(102, 107)
        lblIstNoValue.Name = "lblIstNoValue"
        lblIstNoValue.Size = New Size(252, 23)
        lblIstNoValue.TabIndex = 4
        lblIstNoValue.Text = "-"
        lblIstNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblIstNoTitle
        ' 
        lblIstNoTitle.AutoSize = True
        lblIstNoTitle.Location = New Point(17, 111)
        lblIstNoTitle.Name = "lblIstNoTitle"
        lblIstNoTitle.Size = New Size(47, 15)
        lblIstNoTitle.TabIndex = 3
        lblIstNoTitle.Text = "Ist No : "
        ' 
        ' lblHatNoValue
        ' 
        lblHatNoValue.BorderStyle = BorderStyle.FixedSingle
        lblHatNoValue.Location = New Point(102, 65)
        lblHatNoValue.Name = "lblHatNoValue"
        lblHatNoValue.Size = New Size(252, 23)
        lblHatNoValue.TabIndex = 2
        lblHatNoValue.Text = "-"
        lblHatNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblHatNoTitle
        ' 
        lblHatNoTitle.AutoSize = True
        lblHatNoTitle.Location = New Point(17, 65)
        lblHatNoTitle.Name = "lblHatNoTitle"
        lblHatNoTitle.Size = New Size(51, 15)
        lblHatNoTitle.TabIndex = 1
        lblHatNoTitle.Text = "Hat No :"
        ' 
        ' btnRead
        ' 
        btnRead.Location = New Point(177, 489)
        btnRead.Name = "btnRead"
        btnRead.Size = New Size(75, 23)
        btnRead.TabIndex = 0
        btnRead.Text = "Read"
        btnRead.UseVisualStyleBackColor = True
        ' 
        ' btnWrite
        ' 
        btnWrite.Location = New Point(143, 177)
        btnWrite.Name = "btnWrite"
        btnWrite.Size = New Size(75, 23)
        btnWrite.TabIndex = 2
        btnWrite.Text = "Write"
        btnWrite.UseVisualStyleBackColor = True
        ' 
        ' grpWrite
        ' 
        grpWrite.Controls.Add(txtWriteValue)
        grpWrite.Controls.Add(cmbWriteVariable)
        grpWrite.Controls.Add(lblWriteValue)
        grpWrite.Controls.Add(lblWriteVariable)
        grpWrite.Controls.Add(btnWrite)
        grpWrite.Location = New Point(3, 12)
        grpWrite.Name = "grpWrite"
        grpWrite.Size = New Size(345, 228)
        grpWrite.TabIndex = 12
        grpWrite.TabStop = False
        grpWrite.Text = "PLC Write"
        ' 
        ' txtWriteValue
        ' 
        txtWriteValue.Location = New Point(118, 104)
        txtWriteValue.Name = "txtWriteValue"
        txtWriteValue.Size = New Size(100, 23)
        txtWriteValue.TabIndex = 14
        ' 
        ' cmbWriteVariable
        ' 
        cmbWriteVariable.DropDownStyle = ComboBoxStyle.DropDownList
        cmbWriteVariable.FormattingEnabled = True
        cmbWriteVariable.Items.AddRange(New Object() {"HatNo", "IstNo", "PC_Baslangic_IstNo", "IsEmri", "RfidVar", "Harici", "Seri_No", "Tip_Kodu", "PaletVar", "OtoCalismaIzni"})
        cmbWriteVariable.Location = New Point(76, 44)
        cmbWriteVariable.Name = "cmbWriteVariable"
        cmbWriteVariable.Size = New Size(253, 23)
        cmbWriteVariable.TabIndex = 13
        ' 
        ' lblWriteValue
        ' 
        lblWriteValue.AutoSize = True
        lblWriteValue.Location = New Point(16, 107)
        lblWriteValue.Name = "lblWriteValue"
        lblWriteValue.Size = New Size(68, 15)
        lblWriteValue.TabIndex = 1
        lblWriteValue.Text = "New Value :"
        ' 
        ' lblWriteVariable
        ' 
        lblWriteVariable.AutoSize = True
        lblWriteVariable.Location = New Point(16, 47)
        lblWriteVariable.Name = "lblWriteVariable"
        lblWriteVariable.Size = New Size(54, 15)
        lblWriteVariable.TabIndex = 0
        lblWriteVariable.Text = "Variable :"
        ' 
        ' plcTimer
        ' 
        plcTimer.Interval = 1000
        ' 
        ' lstLogs
        ' 
        lstLogs.FormattingEnabled = True
        lstLogs.HorizontalScrollbar = True
        lstLogs.Location = New Point(3, 244)
        lstLogs.Name = "lstLogs"
        lstLogs.Size = New Size(345, 424)
        lstLogs.TabIndex = 13
        ' 
        ' dgvAlarms
        ' 
        dgvAlarms.AllowUserToAddRows = False
        dgvAlarms.AllowUserToDeleteRows = False
        dgvAlarms.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAlarms.Columns.AddRange(New DataGridViewColumn() {colTime, colSeverity, colTag, colOld, colNew})
        dgvAlarms.Location = New Point(785, 36)
        dgvAlarms.MultiSelect = False
        dgvAlarms.Name = "dgvAlarms"
        dgvAlarms.ReadOnly = True
        dgvAlarms.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarms.Size = New Size(429, 166)
        dgvAlarms.TabIndex = 14
        ' 
        ' colTime
        ' 
        colTime.HeaderText = "Time"
        colTime.Name = "colTime"
        colTime.ReadOnly = True
        ' 
        ' colSeverity
        ' 
        colSeverity.HeaderText = "Severity"
        colSeverity.Name = "colSeverity"
        colSeverity.ReadOnly = True
        ' 
        ' colTag
        ' 
        colTag.HeaderText = "Tag"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        ' 
        ' colOld
        ' 
        colOld.HeaderText = "Old Value"
        colOld.Name = "colOld"
        colOld.ReadOnly = True
        ' 
        ' colNew
        ' 
        colNew.HeaderText = "New Value"
        colNew.Name = "colNew"
        colNew.ReadOnly = True
        ' 
        ' cmbLogLevel
        ' 
        cmbLogLevel.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLogLevel.FormattingEnabled = True
        cmbLogLevel.Location = New Point(210, 244)
        cmbLogLevel.Name = "cmbLogLevel"
        cmbLogLevel.Size = New Size(138, 23)
        cmbLogLevel.TabIndex = 15
        ' 
        ' lblAlarmHistory
        ' 
        lblAlarmHistory.AutoSize = True
        lblAlarmHistory.Location = New Point(963, 9)
        lblAlarmHistory.Name = "lblAlarmHistory"
        lblAlarmHistory.Size = New Size(78, 15)
        lblAlarmHistory.TabIndex = 16
        lblAlarmHistory.Text = "Active Alarm "
        ' 
        ' lblTagHistory
        ' 
        lblTagHistory.AutoSize = True
        lblTagHistory.Location = New Point(947, 235)
        lblTagHistory.Name = "lblTagHistory"
        lblTagHistory.Size = New Size(111, 15)
        lblTagHistory.TabIndex = 17
        lblTagHistory.Text = "Tag Change History"
        ' 
        ' dgvTagHistory
        ' 
        dgvTagHistory.AllowUserToAddRows = False
        dgvTagHistory.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvTagHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTagHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTagHistory.Columns.AddRange(New DataGridViewColumn() {colHistoryTime, colHistoryTag, colHistoryOldValue, colHistoryNewValue})
        dgvTagHistory.Location = New Point(785, 265)
        dgvTagHistory.Name = "dgvTagHistory"
        dgvTagHistory.Size = New Size(429, 206)
        dgvTagHistory.TabIndex = 19
        ' 
        ' colHistoryTime
        ' 
        colHistoryTime.HeaderText = "Time"
        colHistoryTime.Name = "colHistoryTime"
        ' 
        ' colHistoryTag
        ' 
        colHistoryTag.HeaderText = "Tag"
        colHistoryTag.Name = "colHistoryTag"
        ' 
        ' colHistoryOldValue
        ' 
        colHistoryOldValue.HeaderText = "Old Value"
        colHistoryOldValue.Name = "colHistoryOldValue"
        ' 
        ' colHistoryNewValue
        ' 
        colHistoryNewValue.HeaderText = "New Value"
        colHistoryNewValue.Name = "colHistoryNewValue"
        btnLogViewer = New Label()
        btnWriteHistory = New Label()
        btnSnapshots = New Label()
        btnAlarmRules = New Label()
        btnAlarmReports = New Label()
        btnAlarmStatistics = New Label()
        btnAlarmTimeline = New Label()
        btnAlarmHistory = New Label()
        btnSettings = New Label()
        btnUsers = New Label()
        btnReports = New Label()
        btnEmailNotifications = New Label()
        btnTrend = New Label()
        btnPlcManager = New Label()
        btnWatchTable = New Label()
        btnTagManager = New Label()
        btnAlarms = New Label()
        btnDiagnostics = New Label()
        btnPLCMonitor = New Label()
        btnDashboard = New Label()
        lblTitle = New Label()
        splitterMenu = New Splitter()
        pnlContent = New Panel()
        '
        ' pnlMenu
        '
        pnlMenu.BackColor = Color.FromArgb(30, 41, 59)
        pnlMenu.Controls.Add(btnSettings)
        pnlMenu.Controls.Add(btnEmailNotifications)
        pnlMenu.Controls.Add(btnUsers)
        pnlMenu.Controls.Add(btnReports)
        pnlMenu.Controls.Add(btnWriteHistory)
        pnlMenu.Controls.Add(btnSnapshots)
        pnlMenu.Controls.Add(btnLogViewer)
        pnlMenu.Controls.Add(btnTrend)
        pnlMenu.Controls.Add(btnPlcManager)
        pnlMenu.Controls.Add(btnWatchTable)
        pnlMenu.Controls.Add(btnTagManager)
        pnlMenu.Controls.Add(btnAlarmRules)
        pnlMenu.Controls.Add(btnAlarmReports)
        pnlMenu.Controls.Add(btnAlarmStatistics)
        pnlMenu.Controls.Add(btnAlarmTimeline)
        pnlMenu.Controls.Add(btnAlarmHistory)
        pnlMenu.Controls.Add(btnAlarms)
        pnlMenu.Controls.Add(btnDiagnostics)
        pnlMenu.Controls.Add(btnPLCMonitor)
        pnlMenu.Controls.Add(btnDashboard)
        pnlMenu.Controls.Add(lblTitle)
        pnlMenu.Dock = DockStyle.Left
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(240, 818)
        pnlMenu.TabIndex = 20
        '
        ' splitterMenu
        '
        splitterMenu.BackColor = Color.FromArgb(60, 60, 60)
        splitterMenu.Dock = DockStyle.Left
        splitterMenu.Location = New Point(240, 0)
        splitterMenu.MinExtra = 500
        splitterMenu.MinSize = 180
        splitterMenu.Name = "splitterMenu"
        splitterMenu.Size = New Size(4, 818)
        splitterMenu.TabStop = False
        '
        ' btnLogViewer
        ' 
        btnLogViewer.BackColor = Color.FromArgb(30, 41, 59)
        btnLogViewer.Cursor = Cursors.Hand
        btnLogViewer.Dock = DockStyle.Top
        btnLogViewer.FlatStyle = FlatStyle.Flat
        btnLogViewer.Font = New Font("Segoe UI", 10.0F)
        btnLogViewer.ForeColor = Color.White
        btnLogViewer.Location = New Point(0, 740)
        btnLogViewer.Name = "btnLogViewer"
        btnLogViewer.Padding = New Padding(20, 10, 0, 0)
        btnLogViewer.Size = New Size(240, 50)
        btnLogViewer.TabIndex = 15
        btnLogViewer.Tag = "NavLogViewer"
        btnLogViewer.Text = "Log Viewer"
        '
        ' btnSnapshots
        '
        btnSnapshots.BackColor = Color.FromArgb(30, 41, 59)
        btnSnapshots.Cursor = Cursors.Hand
        btnSnapshots.Dock = DockStyle.Top
        btnSnapshots.FlatStyle = FlatStyle.Flat
        btnSnapshots.Font = New Font("Segoe UI", 10.0F)
        btnSnapshots.ForeColor = Color.White
        btnSnapshots.Location = New Point(0, 790)
        btnSnapshots.Name = "btnSnapshots"
        btnSnapshots.Padding = New Padding(20, 10, 0, 0)
        btnSnapshots.Size = New Size(240, 50)
        btnSnapshots.TabIndex = 16
        btnSnapshots.Tag = "NavSnapshots"
        btnSnapshots.Text = "Snapshots"
        '
        ' btnWriteHistory
        '
        btnWriteHistory.BackColor = Color.FromArgb(30, 41, 59)
        btnWriteHistory.Cursor = Cursors.Hand
        btnWriteHistory.Dock = DockStyle.Top
        btnWriteHistory.FlatStyle = FlatStyle.Flat
        btnWriteHistory.Font = New Font("Segoe UI", 10.0F)
        btnWriteHistory.ForeColor = Color.White
        btnWriteHistory.Location = New Point(0, 840)
        btnWriteHistory.Name = "btnWriteHistory"
        btnWriteHistory.Padding = New Padding(20, 10, 0, 0)
        btnWriteHistory.Size = New Size(240, 50)
        btnWriteHistory.TabIndex = 17
        btnWriteHistory.Tag = "NavWriteHistory"
        btnWriteHistory.Text = "Write History"
        '
        ' btnAlarmReports
        ' 
        btnAlarmReports.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarmReports.Cursor = Cursors.Hand
        btnAlarmReports.Dock = DockStyle.Top
        btnAlarmReports.FlatStyle = FlatStyle.Flat
        btnAlarmReports.Font = New Font("Segoe UI", 10.0F)
        btnAlarmReports.ForeColor = Color.White
        btnAlarmReports.Location = New Point(0, 690)
        btnAlarmReports.Name = "btnAlarmReports"
        btnAlarmReports.Padding = New Padding(20, 10, 0, 0)
        btnAlarmReports.Size = New Size(240, 50)
        btnAlarmReports.TabIndex = 14
        btnAlarmReports.Tag = "NavAlarmReports"
        btnAlarmReports.Text = "Alarm Reports"
        '
        ' btnAlarmRules
        '
        btnAlarmRules.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarmRules.Cursor = Cursors.Hand
        btnAlarmRules.Dock = DockStyle.Top
        btnAlarmRules.FlatStyle = FlatStyle.Flat
        btnAlarmRules.Font = New Font("Segoe UI", 10.0F)
        btnAlarmRules.ForeColor = Color.White
        btnAlarmRules.Location = New Point(0, 740)
        btnAlarmRules.Name = "btnAlarmRules"
        btnAlarmRules.Padding = New Padding(20, 10, 0, 0)
        btnAlarmRules.Size = New Size(240, 50)
        btnAlarmRules.TabIndex = 17
        btnAlarmRules.Tag = "NavAlarmRules"
        btnAlarmRules.Text = "Alarm Rules"
        '
        ' btnAlarmStatistics
        ' 
        btnAlarmStatistics.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarmStatistics.Cursor = Cursors.Hand
        btnAlarmStatistics.Dock = DockStyle.Top
        btnAlarmStatistics.FlatStyle = FlatStyle.Flat
        btnAlarmStatistics.Font = New Font("Segoe UI", 10.0F)
        btnAlarmStatistics.ForeColor = Color.White
        btnAlarmStatistics.Location = New Point(0, 640)
        btnAlarmStatistics.Name = "btnAlarmStatistics"
        btnAlarmStatistics.Padding = New Padding(20, 10, 0, 0)
        btnAlarmStatistics.Size = New Size(240, 50)
        btnAlarmStatistics.TabIndex = 13
        btnAlarmStatistics.Tag = "NavAlarmStatistics"
        btnAlarmStatistics.Text = "Alarm Statistics"
        ' 
        ' btnAlarmTimeline
        ' 
        btnAlarmTimeline.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarmTimeline.Cursor = Cursors.Hand
        btnAlarmTimeline.Dock = DockStyle.Top
        btnAlarmTimeline.FlatStyle = FlatStyle.Flat
        btnAlarmTimeline.Font = New Font("Segoe UI", 10.0F)
        btnAlarmTimeline.ForeColor = Color.White
        btnAlarmTimeline.Location = New Point(0, 590)
        btnAlarmTimeline.Name = "btnAlarmTimeline"
        btnAlarmTimeline.Padding = New Padding(20, 10, 0, 0)
        btnAlarmTimeline.Size = New Size(240, 50)
        btnAlarmTimeline.TabIndex = 12
        btnAlarmTimeline.Tag = "NavAlarmTimeline"
        btnAlarmTimeline.Text = "Alarm Timeline"
        ' 
        ' btnAlarmHistory
        ' 
        btnAlarmHistory.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarmHistory.Cursor = Cursors.Hand
        btnAlarmHistory.Dock = DockStyle.Top
        btnAlarmHistory.FlatStyle = FlatStyle.Flat
        btnAlarmHistory.Font = New Font("Segoe UI", 10.0F)
        btnAlarmHistory.ForeColor = Color.White
        btnAlarmHistory.Location = New Point(0, 540)
        btnAlarmHistory.Name = "btnAlarmHistory"
        btnAlarmHistory.Padding = New Padding(20, 10, 0, 0)
        btnAlarmHistory.Size = New Size(240, 50)
        btnAlarmHistory.TabIndex = 11
        btnAlarmHistory.Tag = "NavAlarmHistory"
        btnAlarmHistory.Text = "Alarm History"
        ' 
        ' btnSettings
        ' 
        btnSettings.BackColor = Color.FromArgb(30, 41, 59)
        btnSettings.Cursor = Cursors.Hand
        btnSettings.Dock = DockStyle.Top
        btnSettings.FlatStyle = FlatStyle.Flat
        btnSettings.Font = New Font("Segoe UI", 10.0F)
        btnSettings.ForeColor = Color.White
        btnSettings.Location = New Point(0, 490)
        btnSettings.Name = "btnSettings"
        btnSettings.Padding = New Padding(20, 10, 0, 0)
        btnSettings.Size = New Size(240, 50)
        btnSettings.TabIndex = 9
        btnSettings.Tag = "NavSettings"
        btnSettings.Text = "Settings"
        '
        ' btnUsers
        '
        btnUsers.BackColor = Color.FromArgb(30, 41, 59)
        btnUsers.Cursor = Cursors.Hand
        btnUsers.Dock = DockStyle.Top
        btnUsers.FlatStyle = FlatStyle.Flat
        btnUsers.Font = New Font("Segoe UI", 10.0F)
        btnUsers.ForeColor = Color.White
        btnUsers.Location = New Point(0, 940)
        btnUsers.Name = "btnUsers"
        btnUsers.Padding = New Padding(20, 10, 0, 0)
        btnUsers.Size = New Size(240, 50)
        btnUsers.TabIndex = 21
        btnUsers.Tag = "NavUsers"
        btnUsers.Text = "User Management"
        '
        ' btnReports
        '
        btnReports.BackColor = Color.FromArgb(30, 41, 59)
        btnReports.Cursor = Cursors.Hand
        btnReports.Dock = DockStyle.Top
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.Font = New Font("Segoe UI", 10.0F)
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(0, 890)
        btnReports.Name = "btnReports"
        btnReports.Padding = New Padding(20, 10, 0, 0)
        btnReports.Size = New Size(240, 50)
        btnReports.TabIndex = 18
        btnReports.Tag = "NavReports"
        btnReports.Text = "Reports"
        '
        ' btnEmailNotifications
        '
        btnEmailNotifications.BackColor = Color.FromArgb(30, 41, 59)
        btnEmailNotifications.Cursor = Cursors.Hand
        btnEmailNotifications.Dock = DockStyle.Top
        btnEmailNotifications.FlatStyle = FlatStyle.Flat
        btnEmailNotifications.Font = New Font("Segoe UI", 10.0F)
        btnEmailNotifications.ForeColor = Color.White
        btnEmailNotifications.Location = New Point(0, 990)
        btnEmailNotifications.Name = "btnEmailNotifications"
        btnEmailNotifications.Padding = New Padding(20, 10, 0, 0)
        btnEmailNotifications.Size = New Size(240, 50)
        btnEmailNotifications.TabIndex = 22
        btnEmailNotifications.Tag = "NavEmail"
        btnEmailNotifications.Text = "Email Notifications"
        '
        ' btnTrend
        ' 
        btnTrend.BackColor = Color.FromArgb(30, 41, 59)
        btnTrend.Cursor = Cursors.Hand
        btnTrend.Dock = DockStyle.Top
        btnTrend.FlatStyle = FlatStyle.Flat
        btnTrend.Font = New Font("Segoe UI", 10.0F)
        btnTrend.ForeColor = Color.White
        btnTrend.Location = New Point(0, 440)
        btnTrend.Name = "btnTrend"
        btnTrend.Padding = New Padding(20, 10, 0, 0)
        btnTrend.Size = New Size(240, 50)
        btnTrend.TabIndex = 10
        btnTrend.Tag = "NavTrend"
        btnTrend.Text = "Trend"
        ' 
        ' btnPlcManager
        ' 
        btnPlcManager.BackColor = Color.FromArgb(30, 41, 59)
        btnPlcManager.Cursor = Cursors.Hand
        btnPlcManager.Dock = DockStyle.Top
        btnPlcManager.FlatStyle = FlatStyle.Flat
        btnPlcManager.Font = New Font("Segoe UI", 10.0F)
        btnPlcManager.ForeColor = Color.White
        btnPlcManager.Location = New Point(0, 390)
        btnPlcManager.Name = "btnPlcManager"
        btnPlcManager.Padding = New Padding(20, 10, 0, 0)
        btnPlcManager.Size = New Size(240, 50)
        btnPlcManager.TabIndex = 8
        btnPlcManager.Tag = "NavPlcManager"
        btnPlcManager.Text = "PLC Manager"
        ' 
        ' btnWatchTable
        ' 
        btnWatchTable.BackColor = Color.FromArgb(30, 41, 59)
        btnWatchTable.Cursor = Cursors.Hand
        btnWatchTable.Dock = DockStyle.Top
        btnWatchTable.FlatStyle = FlatStyle.Flat
        btnWatchTable.Font = New Font("Segoe UI", 10.0F)
        btnWatchTable.ForeColor = Color.White
        btnWatchTable.Location = New Point(0, 340)
        btnWatchTable.Name = "btnWatchTable"
        btnWatchTable.Padding = New Padding(20, 10, 0, 0)
        btnWatchTable.Size = New Size(240, 50)
        btnWatchTable.TabIndex = 7
        btnWatchTable.Tag = "NavWatchTable"
        btnWatchTable.Text = "Watch Table"
        ' 
        ' btnTagManager
        ' 
        btnTagManager.BackColor = Color.FromArgb(30, 41, 59)
        btnTagManager.Cursor = Cursors.Hand
        btnTagManager.Dock = DockStyle.Top
        btnTagManager.FlatStyle = FlatStyle.Flat
        btnTagManager.Font = New Font("Segoe UI", 10.0F)
        btnTagManager.ForeColor = Color.White
        btnTagManager.Location = New Point(0, 290)
        btnTagManager.Name = "btnTagManager"
        btnTagManager.Padding = New Padding(20, 10, 0, 0)
        btnTagManager.Size = New Size(240, 50)
        btnTagManager.TabIndex = 6
        btnTagManager.Tag = "NavTagManager"
        btnTagManager.Text = "Tag Manager"
        '
        ' btnAlarms
        ' 
        btnAlarms.BackColor = Color.FromArgb(30, 41, 59)
        btnAlarms.Cursor = Cursors.Hand
        btnAlarms.Dock = DockStyle.Top
        btnAlarms.FlatStyle = FlatStyle.Flat
        btnAlarms.Font = New Font("Segoe UI", 10.0F)
        btnAlarms.ForeColor = Color.White
        btnAlarms.Location = New Point(0, 190)
        btnAlarms.Name = "btnAlarms"
        btnAlarms.Padding = New Padding(20, 10, 0, 0)
        btnAlarms.Size = New Size(240, 50)
        btnAlarms.TabIndex = 4
        btnAlarms.Tag = "NavAlarms"
        btnAlarms.Text = "Alarms"
        ' 
        ' btnDiagnostics
        ' 
        btnDiagnostics.BackColor = Color.FromArgb(30, 41, 59)
        btnDiagnostics.Dock = DockStyle.Top
        btnDiagnostics.FlatStyle = FlatStyle.Flat
        btnDiagnostics.Font = New Font("Segoe UI", 10.0F)
        btnDiagnostics.ForeColor = Color.White
        btnDiagnostics.Location = New Point(0, 140)
        btnDiagnostics.Name = "btnDiagnostics"
        btnDiagnostics.Padding = New Padding(20, 10, 0, 0)
        btnDiagnostics.Size = New Size(240, 50)
        btnDiagnostics.TabIndex = 3
        btnDiagnostics.Tag = "NavDiagnostics"
        btnDiagnostics.Text = "Diagnostics"
        ' 
        ' btnPLCMonitor
        ' 
        btnPLCMonitor.BackColor = Color.FromArgb(30, 41, 59)
        btnPLCMonitor.Cursor = Cursors.Hand
        btnPLCMonitor.Dock = DockStyle.Top
        btnPLCMonitor.FlatStyle = FlatStyle.Flat
        btnPLCMonitor.Font = New Font("Segoe UI", 10.0F)
        btnPLCMonitor.ForeColor = Color.White
        btnPLCMonitor.Location = New Point(0, 90)
        btnPLCMonitor.Name = "btnPLCMonitor"
        btnPLCMonitor.Padding = New Padding(20, 10, 0, 0)
        btnPLCMonitor.Size = New Size(240, 50)
        btnPLCMonitor.TabIndex = 2
        btnPLCMonitor.Tag = "NavPlcMonitor"
        btnPLCMonitor.Text = "PLC Monitor"
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.FromArgb(30, 41, 59)
        btnDashboard.Dock = DockStyle.Top
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 10.0F)
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(0, 40)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Padding = New Padding(20, 10, 0, 0)
        btnDashboard.Size = New Size(240, 50)
        btnDashboard.TabIndex = 0
        btnDashboard.Tag = "NavDashboard"
        btnDashboard.Text = "Dashboard"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Dock = DockStyle.Top
        lblTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(0, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Padding = New Padding(20, 14, 0, 14)
        lblTitle.Size = New Size(221, 40)
        lblTitle.TabIndex = 1
        lblTitle.Tag = "AppTitle"
        lblTitle.Text = "POLAR"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlContent
        ' 
        pnlContent.BackColor = Color.FromArgb(214, 230, 250)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(240, 0)
        pnlContent.Name = "pnlContent"
        pnlContent.Size = New Size(1280, 818)
        pnlContent.TabIndex = 21
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(1520, 818)
        Controls.Add(pnlContent)
        Controls.Add(pnlMenu)
        Controls.Add(splitterMenu)
        Controls.Add(dgvTagHistory)
        Controls.Add(lblTagHistory)
        Controls.Add(lblAlarmHistory)
        Controls.Add(cmbLogLevel)
        Controls.Add(dgvAlarms)
        Controls.Add(lstLogs)
        Controls.Add(grpWrite)
        Controls.Add(grpRead)
        Controls.Add(GroupConnection)
        MinimumSize = New Size(1400, 800)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "POLAR"
        GroupConnection.ResumeLayout(False)
        GroupConnection.PerformLayout()
        grpRead.ResumeLayout(False)
        grpRead.PerformLayout()
        grpWrite.ResumeLayout(False)
        grpWrite.PerformLayout()
        CType(dgvAlarms, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvTagHistory, ComponentModel.ISupportInitialize).EndInit()
        pnlMenu.ResumeLayout(False)
        pnlMenu.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnConnect As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnDisconnect As Button
    Friend WithEvents GroupConnection As GroupBox
    Friend WithEvents lblIP As Label
    Friend WithEvents txtIP As TextBox
    Friend WithEvents lblRack As Label
    Friend WithEvents txtRack As TextBox
    Friend WithEvents txtSlot As TextBox
    Friend WithEvents lblSlot As Label
    Friend WithEvents grpRead As GroupBox
    Friend WithEvents btnRead As Button
    Friend WithEvents btnWrite As Button
    Friend WithEvents lblHatNoTitle As Label
    Friend WithEvents lblHatNoValue As Label
    Friend WithEvents lblIstNoTitle As Label
    Friend WithEvents lblIstNoValue As Label
    Friend WithEvents lblPC_Baslangic_IstNoTitle As Label
    Friend WithEvents lblPC_Baslangic_IstNoValue As Label
    Friend WithEvents lblIsEmriValue As Label
    Friend WithEvents lblIstEmriTitle As Label
    Friend WithEvents lblRfidVarTitle As Label
    Friend WithEvents lblRdifvarValue As Label
    Friend WithEvents lblHariciTitle As Label
    Friend WithEvents lblHariciValue As Label
    Friend WithEvents lblOtoCalismaİzniText As Label
    Friend WithEvents lblPaletVarTitle As Label
    Friend WithEvents lblOtoCalismaİzni As Label
    Friend WithEvents lblTipKoduTitle As Label
    Friend WithEvents lblSeriNoTitle As Label
    Friend WithEvents lblSerinoValue As Label
    Friend WithEvents lblTipkoduValue As Label
    Friend WithEvents lblPaletVarValue As Label
    Friend WithEvents lblOtoCalismaİzniValue As Label
    Friend WithEvents grpWrite As GroupBox
    Friend WithEvents lblWriteVariable As Label
    Friend WithEvents cmbWriteVariable As ComboBox
    Friend WithEvents txtWriteValue As TextBox
    Friend WithEvents lblWriteValue As Label
    Friend WithEvents plcTimer As Timer
    Friend WithEvents lstLogs As ListBox
    Friend WithEvents dgvAlarms As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colOld As DataGridViewTextBoxColumn
    Friend WithEvents colNew As DataGridViewTextBoxColumn
    Friend WithEvents lblPingValue As Label
    Friend WithEvents lblPingTitle As Label
    Friend WithEvents lblPollingValue As Label
    Friend WithEvents lblPollingTitle As Label
    Friend WithEvents lblLastReadValue As Label
    Friend WithEvents lblLastReadTitle As Label
    Friend WithEvents lblConnectionTimeValue As Label
    Friend WithEvents lblConnectionTimeTitle As Label
    Friend WithEvents cmbLogLevel As ComboBox
    Friend WithEvents lblAlarmStatus As Label
    Friend WithEvents lblActiveAlarmCount As Label
    Friend WithEvents lblHealthTitle As Label
    Friend WithEvents lblAlarmHistory As Label
    Friend WithEvents lblTagHistory As Label
    Friend WithEvents dgvTagHistory As DataGridView
    Friend WithEvents colHistoryTime As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryTag As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryOldValue As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryNewValue As DataGridViewTextBoxColumn
    Friend WithEvents lblHealthStatus As Label
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents splitterMenu As Splitter
    Friend WithEvents pnlContent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnDashboard As Label
    Friend WithEvents btnDiagnostics As Label
    Friend WithEvents btnPLCMonitor As Label
    Friend WithEvents btnSettings As Label
    Friend WithEvents btnTrend As Label
    Friend WithEvents btnAlarmHistory As Label
    Friend WithEvents btnAlarmTimeline As Label
    Friend WithEvents btnAlarmStatistics As Label
    Friend WithEvents btnAlarmReports As Label
    Friend WithEvents btnAlarmRules As Label
    Friend WithEvents btnLogViewer As Label
    Friend WithEvents btnSnapshots As Label
    Friend WithEvents btnWriteHistory As Label
    Friend WithEvents btnReports As Label
    Friend WithEvents btnUsers As Label
    Friend WithEvents btnEmailNotifications As Label
    Friend WithEvents btnPlcManager As Label
    Friend WithEvents btnTagManager As Label
    Friend WithEvents btnWatchTable As Label
    Friend WithEvents btnAlarms As Label
End Class
