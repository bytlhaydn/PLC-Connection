<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCManagerControl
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

    ' pnlKpiBar's tiles are built in code (see PLCManagerControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        dgvPlcs = New DataGridView()
        colPlcName = New DataGridViewTextBoxColumn()
        colPlcIpAddress = New DataGridViewTextBoxColumn()
        colPlcRack = New DataGridViewTextBoxColumn()
        colPlcSlot = New DataGridViewTextBoxColumn()
        colPlcCpuType = New DataGridViewTextBoxColumn()
        colPlcDescription = New DataGridViewTextBoxColumn()
        colPlcStatus = New DataGridViewTextBoxColumn()
        colPlcConnection = New DataGridViewTextBoxColumn()
        colPlcPollingStatus = New DataGridViewTextBoxColumn()
        colPlcPollingInterval = New DataGridViewTextBoxColumn()
        pnlButtons = New Panel()
        btnAddPlc = New Button()
        btnEditPlc = New Button()
        btnDeletePlc = New Button()
        btnConnectPlc = New Button()
        btnDisconnectPlc = New Button()
        btnStartPolling = New Button()
        btnStopPolling = New Button()
        btnPlcStatus = New Button()
        pnlHeader.SuspendLayout()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvPlcs, ComponentModel.ISupportInitialize).BeginInit()
        pnlButtons.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1611, 70)
        pnlHeader.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(133, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PlcMgrPageTitle"
        lblPageTitle.Text = "PLC Manager"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(230, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PlcMgrPageDesc"
        lblPageDescription.Text = "Manage Siemens PLC configurations."
        '
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 70)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Padding = New Padding(20, 8, 20, 12)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Size = New Size(1611, 92)
        pnlKpiBar.TabIndex = 1
        '
        ' pnlContentWrapper
        '
        pnlContentWrapper.BackColor = Color.FromArgb(214, 230, 250)
        pnlContentWrapper.Controls.Add(pnlGridCard)
        pnlContentWrapper.Dock = DockStyle.Fill
        pnlContentWrapper.Location = New Point(0, 162)
        pnlContentWrapper.Name = "pnlContentWrapper"
        pnlContentWrapper.Padding = New Padding(20, 16, 20, 16)
        pnlContentWrapper.Size = New Size(1611, 678)
        pnlContentWrapper.TabIndex = 2
        '
        ' pnlGridCard
        '
        pnlGridCard.BackColor = Color.White
        pnlGridCard.BorderStyle = BorderStyle.FixedSingle
        pnlGridCard.Controls.Add(dgvPlcs)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 16)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(1)
        pnlGridCard.Size = New Size(1571, 646)
        pnlGridCard.TabIndex = 0
        '
        ' dgvPlcs
        '
        dgvPlcs.AllowUserToAddRows = False
        dgvPlcs.AllowUserToDeleteRows = False
        dgvPlcs.AllowUserToResizeRows = False
        dgvPlcs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPlcs.BackgroundColor = Color.White
        dgvPlcs.BorderStyle = BorderStyle.None
        dgvPlcs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvPlcs.Columns.AddRange(New DataGridViewColumn() {colPlcName, colPlcIpAddress, colPlcRack, colPlcSlot, colPlcCpuType, colPlcDescription, colPlcStatus, colPlcConnection, colPlcPollingStatus, colPlcPollingInterval})
        dgvPlcs.Dock = DockStyle.Fill
        dgvPlcs.Location = New Point(1, 1)
        dgvPlcs.MultiSelect = False
        dgvPlcs.Name = "dgvPlcs"
        dgvPlcs.ReadOnly = True
        dgvPlcs.RowHeadersVisible = False
        dgvPlcs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPlcs.Size = New Size(1569, 644)
        dgvPlcs.TabIndex = 0
        '
        ' colPlcName
        '
        colPlcName.HeaderText = "Name"
        colPlcName.Name = "colPlcName"
        colPlcName.ReadOnly = True
        colPlcName.Tag = "PlcMgrColName"
        '
        ' colPlcIpAddress
        '
        colPlcIpAddress.HeaderText = "IP Address"
        colPlcIpAddress.Name = "colPlcIpAddress"
        colPlcIpAddress.ReadOnly = True
        colPlcIpAddress.Tag = "PlcMgrColIpAddress"
        '
        ' colPlcRack
        '
        colPlcRack.HeaderText = "Rack"
        colPlcRack.Name = "colPlcRack"
        colPlcRack.ReadOnly = True
        colPlcRack.Tag = "PlcMgrColRack"
        '
        ' colPlcSlot
        '
        colPlcSlot.HeaderText = "Slot"
        colPlcSlot.Name = "colPlcSlot"
        colPlcSlot.ReadOnly = True
        colPlcSlot.Tag = "PlcMgrColSlot"
        '
        ' colPlcCpuType
        '
        colPlcCpuType.HeaderText = "CPU Type"
        colPlcCpuType.Name = "colPlcCpuType"
        colPlcCpuType.ReadOnly = True
        colPlcCpuType.Tag = "PlcMgrColCpuType"
        '
        ' colPlcDescription
        '
        colPlcDescription.HeaderText = "Description"
        colPlcDescription.Name = "colPlcDescription"
        colPlcDescription.ReadOnly = True
        colPlcDescription.Tag = "PlcMgrColDescription"
        '
        ' colPlcStatus
        '
        colPlcStatus.HeaderText = "Enabled"
        colPlcStatus.Name = "colPlcStatus"
        colPlcStatus.ReadOnly = True
        colPlcStatus.Tag = "PlcMgrColStatus"
        '
        ' colPlcConnection
        '
        colPlcConnection.HeaderText = "Connection"
        colPlcConnection.Name = "colPlcConnection"
        colPlcConnection.ReadOnly = True
        colPlcConnection.Tag = "PlcMgrColConnection"
        '
        ' colPlcPollingStatus
        '
        colPlcPollingStatus.HeaderText = "Polling"
        colPlcPollingStatus.Name = "colPlcPollingStatus"
        colPlcPollingStatus.ReadOnly = True
        colPlcPollingStatus.Tag = "PlcMgrColPolling"
        '
        ' colPlcPollingInterval
        '
        colPlcPollingInterval.HeaderText = "Interval"
        colPlcPollingInterval.Name = "colPlcPollingInterval"
        colPlcPollingInterval.ReadOnly = True
        colPlcPollingInterval.Tag = "PlcMgrColInterval"
        '
        ' pnlButtons
        '
        pnlButtons.BackColor = Color.White
        pnlButtons.Controls.Add(btnAddPlc)
        pnlButtons.Controls.Add(btnEditPlc)
        pnlButtons.Controls.Add(btnDeletePlc)
        pnlButtons.Controls.Add(btnConnectPlc)
        pnlButtons.Controls.Add(btnDisconnectPlc)
        pnlButtons.Controls.Add(btnStartPolling)
        pnlButtons.Controls.Add(btnStopPolling)
        pnlButtons.Controls.Add(btnPlcStatus)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(0, 840)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Padding = New Padding(0, 1, 0, 0)
        pnlButtons.Size = New Size(1611, 60)
        pnlButtons.TabIndex = 3
        '
        ' btnAddPlc
        '
        btnAddPlc.BackColor = Color.SeaGreen
        btnAddPlc.Cursor = Cursors.Hand
        btnAddPlc.Enabled = True
        btnAddPlc.FlatStyle = FlatStyle.Flat
        btnAddPlc.Font = New Font("Segoe UI", 9.0F)
        btnAddPlc.ForeColor = Color.White
        btnAddPlc.Location = New Point(20, 13)
        btnAddPlc.Name = "btnAddPlc"
        btnAddPlc.Size = New Size(110, 34)
        btnAddPlc.TabIndex = 0
        btnAddPlc.Tag = "PlcMgrBtnAdd"
        btnAddPlc.Text = "  Add PLC"
        btnAddPlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAddPlc.UseVisualStyleBackColor = False
        '
        ' btnEditPlc
        '
        btnEditPlc.BackColor = AppColors.Primary
        btnEditPlc.Cursor = Cursors.Hand
        btnEditPlc.Enabled = True
        btnEditPlc.FlatStyle = FlatStyle.Flat
        btnEditPlc.Font = New Font("Segoe UI", 9.0F)
        btnEditPlc.ForeColor = Color.White
        btnEditPlc.Location = New Point(140, 13)
        btnEditPlc.Name = "btnEditPlc"
        btnEditPlc.Size = New Size(110, 34)
        btnEditPlc.TabIndex = 1
        btnEditPlc.Tag = "PlcMgrBtnEdit"
        btnEditPlc.Text = "  Edit PLC"
        btnEditPlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnEditPlc.UseVisualStyleBackColor = False
        '
        ' btnDeletePlc
        '
        btnDeletePlc.BackColor = AppColors.Danger
        btnDeletePlc.Cursor = Cursors.Hand
        btnDeletePlc.Enabled = True
        btnDeletePlc.FlatStyle = FlatStyle.Flat
        btnDeletePlc.Font = New Font("Segoe UI", 9.0F)
        btnDeletePlc.ForeColor = Color.White
        btnDeletePlc.Location = New Point(260, 13)
        btnDeletePlc.Name = "btnDeletePlc"
        btnDeletePlc.Size = New Size(110, 34)
        btnDeletePlc.TabIndex = 2
        btnDeletePlc.Tag = "PlcMgrBtnDelete"
        btnDeletePlc.Text = "  Delete PLC"
        btnDeletePlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDeletePlc.UseVisualStyleBackColor = False
        '
        ' btnConnectPlc
        '
        btnConnectPlc.BackColor = Color.FromArgb(76, 175, 80)
        btnConnectPlc.Cursor = Cursors.Hand
        btnConnectPlc.Enabled = True
        btnConnectPlc.FlatStyle = FlatStyle.Flat
        btnConnectPlc.Font = New Font("Segoe UI", 9.0F)
        btnConnectPlc.ForeColor = Color.White
        btnConnectPlc.Location = New Point(390, 13)
        btnConnectPlc.Name = "btnConnectPlc"
        btnConnectPlc.Size = New Size(110, 34)
        btnConnectPlc.TabIndex = 3
        btnConnectPlc.Tag = "PlcMgrBtnConnect"
        btnConnectPlc.Text = "  Connect"
        btnConnectPlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnConnectPlc.UseVisualStyleBackColor = False
        '
        ' btnDisconnectPlc
        '
        btnDisconnectPlc.BackColor = Color.Gray
        btnDisconnectPlc.Cursor = Cursors.Hand
        btnDisconnectPlc.Enabled = True
        btnDisconnectPlc.FlatStyle = FlatStyle.Flat
        btnDisconnectPlc.Font = New Font("Segoe UI", 9.0F)
        btnDisconnectPlc.ForeColor = Color.White
        btnDisconnectPlc.Location = New Point(510, 13)
        btnDisconnectPlc.Name = "btnDisconnectPlc"
        btnDisconnectPlc.Size = New Size(110, 34)
        btnDisconnectPlc.TabIndex = 4
        btnDisconnectPlc.Tag = "PlcMgrBtnDisconnect"
        btnDisconnectPlc.Text = "  Disconnect"
        btnDisconnectPlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDisconnectPlc.UseVisualStyleBackColor = False
        '
        ' btnStartPolling
        '
        btnStartPolling.BackColor = AppColors.Primary
        btnStartPolling.Cursor = Cursors.Hand
        btnStartPolling.Enabled = True
        btnStartPolling.FlatStyle = FlatStyle.Flat
        btnStartPolling.Font = New Font("Segoe UI", 9.0F)
        btnStartPolling.ForeColor = Color.White
        btnStartPolling.Location = New Point(630, 13)
        btnStartPolling.Name = "btnStartPolling"
        btnStartPolling.Size = New Size(130, 34)
        btnStartPolling.TabIndex = 5
        btnStartPolling.Tag = "PlcMgrBtnStartPoll"
        btnStartPolling.Text = "  Start Polling"
        btnStartPolling.TextImageRelation = TextImageRelation.ImageBeforeText
        btnStartPolling.UseVisualStyleBackColor = False
        '
        ' btnStopPolling
        '
        btnStopPolling.BackColor = Color.FromArgb(230, 126, 34)
        btnStopPolling.Cursor = Cursors.Hand
        btnStopPolling.Enabled = True
        btnStopPolling.FlatStyle = FlatStyle.Flat
        btnStopPolling.Font = New Font("Segoe UI", 9.0F)
        btnStopPolling.ForeColor = Color.White
        btnStopPolling.Location = New Point(770, 13)
        btnStopPolling.Name = "btnStopPolling"
        btnStopPolling.Size = New Size(130, 34)
        btnStopPolling.TabIndex = 6
        btnStopPolling.Tag = "PlcMgrBtnStopPoll"
        btnStopPolling.Text = "  Stop Polling"
        btnStopPolling.TextImageRelation = TextImageRelation.ImageBeforeText
        btnStopPolling.UseVisualStyleBackColor = False
        '
        ' btnPlcStatus
        '
        btnPlcStatus.BackColor = Color.SlateBlue
        btnPlcStatus.Cursor = Cursors.Hand
        btnPlcStatus.Enabled = True
        btnPlcStatus.FlatStyle = FlatStyle.Flat
        btnPlcStatus.Font = New Font("Segoe UI", 9.0F)
        btnPlcStatus.ForeColor = Color.White
        btnPlcStatus.Location = New Point(910, 13)
        btnPlcStatus.Name = "btnPlcStatus"
        btnPlcStatus.Size = New Size(120, 34)
        btnPlcStatus.TabIndex = 7
        btnPlcStatus.Tag = "PlcMgrBtnStatus"
        btnPlcStatus.Text = "  PLC Status"
        btnPlcStatus.TextImageRelation = TextImageRelation.ImageBeforeText
        btnPlcStatus.UseVisualStyleBackColor = False
        '
        ' PLCManagerControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(pnlButtons)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "PLCManagerControl"
        Size = New Size(1611, 900)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvPlcs, ComponentModel.ISupportInitialize).EndInit()
        pnlButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvPlcs As DataGridView
    Friend WithEvents colPlcName As DataGridViewTextBoxColumn
    Friend WithEvents colPlcIpAddress As DataGridViewTextBoxColumn
    Friend WithEvents colPlcRack As DataGridViewTextBoxColumn
    Friend WithEvents colPlcSlot As DataGridViewTextBoxColumn
    Friend WithEvents colPlcCpuType As DataGridViewTextBoxColumn
    Friend WithEvents colPlcDescription As DataGridViewTextBoxColumn
    Friend WithEvents colPlcStatus As DataGridViewTextBoxColumn
    Friend WithEvents colPlcConnection As DataGridViewTextBoxColumn
    Friend WithEvents colPlcPollingStatus As DataGridViewTextBoxColumn
    Friend WithEvents colPlcPollingInterval As DataGridViewTextBoxColumn
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents btnAddPlc As Button
    Friend WithEvents btnEditPlc As Button
    Friend WithEvents btnDeletePlc As Button
    Friend WithEvents btnConnectPlc As Button
    Friend WithEvents btnDisconnectPlc As Button
    Friend WithEvents btnStartPolling As Button
    Friend WithEvents btnStopPolling As Button
    Friend WithEvents btnPlcStatus As Button

End Class
