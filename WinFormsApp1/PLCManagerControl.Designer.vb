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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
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
        CType(dgvPlcs, ComponentModel.ISupportInitialize).BeginInit()
        pnlButtons.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.WhiteSmoke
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
        ' dgvPlcs
        '
        dgvPlcs.AllowUserToAddRows = False
        dgvPlcs.AllowUserToDeleteRows = False
        dgvPlcs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPlcs.BackgroundColor = Color.White
        dgvPlcs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPlcs.Columns.AddRange(New DataGridViewColumn() {colPlcName, colPlcIpAddress, colPlcRack, colPlcSlot, colPlcCpuType, colPlcDescription, colPlcStatus, colPlcConnection, colPlcPollingStatus, colPlcPollingInterval})
        dgvPlcs.Dock = DockStyle.Fill
        dgvPlcs.Location = New Point(0, 70)
        dgvPlcs.MultiSelect = False
        dgvPlcs.Name = "dgvPlcs"
        dgvPlcs.ReadOnly = True
        dgvPlcs.RowHeadersVisible = False
        dgvPlcs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPlcs.Size = New Size(1611, 770)
        dgvPlcs.TabIndex = 1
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
        pnlButtons.BackColor = Color.WhiteSmoke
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
        pnlButtons.Size = New Size(1611, 60)
        pnlButtons.TabIndex = 2
        '
        ' btnAddPlc
        '
        btnAddPlc.Enabled = True
        btnAddPlc.Font = New Font("Segoe UI", 9.0F)
        btnAddPlc.Location = New Point(20, 13)
        btnAddPlc.Name = "btnAddPlc"
        btnAddPlc.Size = New Size(110, 34)
        btnAddPlc.TabIndex = 0
        btnAddPlc.Tag = "PlcMgrBtnAdd"
        btnAddPlc.Text = "Add PLC"
        btnAddPlc.UseVisualStyleBackColor = True
        '
        ' btnEditPlc
        '
        btnEditPlc.Enabled = True
        btnEditPlc.Font = New Font("Segoe UI", 9.0F)
        btnEditPlc.Location = New Point(140, 13)
        btnEditPlc.Name = "btnEditPlc"
        btnEditPlc.Size = New Size(110, 34)
        btnEditPlc.TabIndex = 1
        btnEditPlc.Tag = "PlcMgrBtnEdit"
        btnEditPlc.Text = "Edit PLC"
        btnEditPlc.UseVisualStyleBackColor = True
        '
        ' btnDeletePlc
        '
        btnDeletePlc.Enabled = True
        btnDeletePlc.Font = New Font("Segoe UI", 9.0F)
        btnDeletePlc.Location = New Point(260, 13)
        btnDeletePlc.Name = "btnDeletePlc"
        btnDeletePlc.Size = New Size(110, 34)
        btnDeletePlc.TabIndex = 2
        btnDeletePlc.Tag = "PlcMgrBtnDelete"
        btnDeletePlc.Text = "Delete PLC"
        btnDeletePlc.UseVisualStyleBackColor = True
        '
        ' btnConnectPlc
        '
        btnConnectPlc.Enabled = True
        btnConnectPlc.Font = New Font("Segoe UI", 9.0F)
        btnConnectPlc.Location = New Point(380, 13)
        btnConnectPlc.Name = "btnConnectPlc"
        btnConnectPlc.Size = New Size(110, 34)
        btnConnectPlc.TabIndex = 3
        btnConnectPlc.Tag = "PlcMgrBtnConnect"
        btnConnectPlc.Text = "Connect"
        btnConnectPlc.UseVisualStyleBackColor = True
        '
        ' btnDisconnectPlc
        '
        btnDisconnectPlc.Enabled = True
        btnDisconnectPlc.Font = New Font("Segoe UI", 9.0F)
        btnDisconnectPlc.Location = New Point(500, 13)
        btnDisconnectPlc.Name = "btnDisconnectPlc"
        btnDisconnectPlc.Size = New Size(110, 34)
        btnDisconnectPlc.TabIndex = 4
        btnDisconnectPlc.Tag = "PlcMgrBtnDisconnect"
        btnDisconnectPlc.Text = "Disconnect"
        btnDisconnectPlc.UseVisualStyleBackColor = True
        '
        ' btnStartPolling
        '
        btnStartPolling.Enabled = True
        btnStartPolling.Font = New Font("Segoe UI", 9.0F)
        btnStartPolling.Location = New Point(620, 13)
        btnStartPolling.Name = "btnStartPolling"
        btnStartPolling.Size = New Size(120, 34)
        btnStartPolling.TabIndex = 5
        btnStartPolling.Tag = "PlcMgrBtnStartPoll"
        btnStartPolling.Text = "Start Polling"
        btnStartPolling.UseVisualStyleBackColor = True
        '
        ' btnStopPolling
        '
        btnStopPolling.Enabled = True
        btnStopPolling.Font = New Font("Segoe UI", 9.0F)
        btnStopPolling.Location = New Point(750, 13)
        btnStopPolling.Name = "btnStopPolling"
        btnStopPolling.Size = New Size(120, 34)
        btnStopPolling.TabIndex = 6
        btnStopPolling.Tag = "PlcMgrBtnStopPoll"
        btnStopPolling.Text = "Stop Polling"
        btnStopPolling.UseVisualStyleBackColor = True
        '
        ' btnPlcStatus
        '
        btnPlcStatus.Enabled = True
        btnPlcStatus.Font = New Font("Segoe UI", 9.0F)
        btnPlcStatus.Location = New Point(880, 13)
        btnPlcStatus.Name = "btnPlcStatus"
        btnPlcStatus.Size = New Size(120, 34)
        btnPlcStatus.TabIndex = 7
        btnPlcStatus.Tag = "PlcMgrBtnStatus"
        btnPlcStatus.Text = "PLC Status"
        btnPlcStatus.UseVisualStyleBackColor = True
        '
        ' PLCManagerControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(dgvPlcs)
        Controls.Add(pnlButtons)
        Controls.Add(pnlHeader)
        Name = "PLCManagerControl"
        Size = New Size(1611, 900)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(dgvPlcs, ComponentModel.ISupportInitialize).EndInit()
        pnlButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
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
