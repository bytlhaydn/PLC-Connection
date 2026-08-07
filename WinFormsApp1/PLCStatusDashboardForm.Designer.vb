<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCStatusDashboardForm
    Inherits ThemedForm

    'Form overrides dispose to clean up the component list.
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
        pnlSummary = New Panel()
        lblTotalSummary = New Label()
        lblConnectedSummary = New Label()
        lblDisconnectedSummary = New Label()
        lblPollingSummary = New Label()
        lblFaultSummary = New Label()
        dgvStatus = New DataGridView()
        colStatusPlc = New DataGridViewTextBoxColumn()
        colStatusConnection = New DataGridViewTextBoxColumn()
        colStatusPolling = New DataGridViewTextBoxColumn()
        colStatusAssignedTags = New DataGridViewTextBoxColumn()
        colStatusInterval = New DataGridViewTextBoxColumn()
        colStatusUptime = New DataGridViewTextBoxColumn()
        colStatusLastRead = New DataGridViewTextBoxColumn()
        colStatusLastWrite = New DataGridViewTextBoxColumn()
        colStatusLastError = New DataGridViewTextBoxColumn()
        colStatusRecovery = New DataGridViewTextBoxColumn()
        colStatusRecoveryAttempts = New DataGridViewTextBoxColumn()
        colStatusLastRecovery = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnRefreshStatus = New Button()
        btnClose = New Button()
        pnlSummary.SuspendLayout()
        CType(dgvStatus, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' pnlSummary
        '
        pnlSummary.BackColor = Color.WhiteSmoke
        pnlSummary.Controls.Add(lblTotalSummary)
        pnlSummary.Controls.Add(lblConnectedSummary)
        pnlSummary.Controls.Add(lblDisconnectedSummary)
        pnlSummary.Controls.Add(lblPollingSummary)
        pnlSummary.Controls.Add(lblFaultSummary)
        pnlSummary.Dock = DockStyle.Top
        pnlSummary.Location = New Point(0, 0)
        pnlSummary.Name = "pnlSummary"
        pnlSummary.Size = New Size(1450, 45)
        pnlSummary.TabIndex = 0
        '
        ' lblTotalSummary
        '
        lblTotalSummary.AutoSize = True
        lblTotalSummary.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblTotalSummary.Location = New Point(20, 13)
        lblTotalSummary.Name = "lblTotalSummary"
        lblTotalSummary.Size = New Size(90, 19)
        lblTotalSummary.TabIndex = 0
        lblTotalSummary.Text = "Total PLCs: 0"
        '
        ' lblConnectedSummary
        '
        lblConnectedSummary.AutoSize = True
        lblConnectedSummary.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblConnectedSummary.ForeColor = Color.SeaGreen
        lblConnectedSummary.Location = New Point(180, 13)
        lblConnectedSummary.Name = "lblConnectedSummary"
        lblConnectedSummary.Size = New Size(102, 19)
        lblConnectedSummary.TabIndex = 1
        lblConnectedSummary.Text = "Connected: 0"
        '
        ' lblDisconnectedSummary
        '
        lblDisconnectedSummary.AutoSize = True
        lblDisconnectedSummary.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblDisconnectedSummary.ForeColor = Color.Gray
        lblDisconnectedSummary.Location = New Point(360, 13)
        lblDisconnectedSummary.Name = "lblDisconnectedSummary"
        lblDisconnectedSummary.Size = New Size(126, 19)
        lblDisconnectedSummary.TabIndex = 2
        lblDisconnectedSummary.Text = "Disconnected: 0"
        '
        ' lblPollingSummary
        '
        lblPollingSummary.AutoSize = True
        lblPollingSummary.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblPollingSummary.ForeColor = Color.SteelBlue
        lblPollingSummary.Location = New Point(560, 13)
        lblPollingSummary.Name = "lblPollingSummary"
        lblPollingSummary.Size = New Size(84, 19)
        lblPollingSummary.TabIndex = 3
        lblPollingSummary.Text = "Polling: 0"
        '
        ' lblFaultSummary
        '
        lblFaultSummary.AutoSize = True
        lblFaultSummary.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblFaultSummary.ForeColor = Color.Firebrick
        lblFaultSummary.Location = New Point(720, 13)
        lblFaultSummary.Name = "lblFaultSummary"
        lblFaultSummary.Size = New Size(72, 19)
        lblFaultSummary.TabIndex = 4
        lblFaultSummary.Text = "Fault: 0"
        '
        ' dgvStatus
        '
        dgvStatus.AllowUserToAddRows = False
        dgvStatus.AllowUserToDeleteRows = False
        dgvStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStatus.BackgroundColor = Color.White
        dgvStatus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStatus.Columns.AddRange(New DataGridViewColumn() {colStatusPlc, colStatusConnection, colStatusPolling, colStatusAssignedTags, colStatusInterval, colStatusUptime, colStatusLastRead, colStatusLastWrite, colStatusLastError, colStatusRecovery, colStatusRecoveryAttempts, colStatusLastRecovery})
        dgvStatus.Dock = DockStyle.Fill
        dgvStatus.Location = New Point(0, 45)
        dgvStatus.MultiSelect = False
        dgvStatus.Name = "dgvStatus"
        dgvStatus.ReadOnly = True
        dgvStatus.RowHeadersVisible = False
        dgvStatus.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStatus.Size = New Size(1450, 465)
        dgvStatus.TabIndex = 1
        '
        ' colStatusPlc
        '
        colStatusPlc.HeaderText = "PLC"
        colStatusPlc.Name = "colStatusPlc"
        colStatusPlc.ReadOnly = True
        colStatusPlc.Tag = "PlcDashColPlc"
        '
        ' colStatusConnection
        '
        colStatusConnection.HeaderText = "Connection"
        colStatusConnection.Name = "colStatusConnection"
        colStatusConnection.ReadOnly = True
        colStatusConnection.Tag = "PlcDashColConnection"
        '
        ' colStatusPolling
        '
        colStatusPolling.HeaderText = "Polling"
        colStatusPolling.Name = "colStatusPolling"
        colStatusPolling.ReadOnly = True
        colStatusPolling.Tag = "PlcDashColPolling"
        '
        ' colStatusAssignedTags
        '
        colStatusAssignedTags.HeaderText = "Assigned Tags"
        colStatusAssignedTags.Name = "colStatusAssignedTags"
        colStatusAssignedTags.ReadOnly = True
        colStatusAssignedTags.Tag = "PlcDashColAssignedTags"
        '
        ' colStatusInterval
        '
        colStatusInterval.HeaderText = "Interval"
        colStatusInterval.Name = "colStatusInterval"
        colStatusInterval.ReadOnly = True
        colStatusInterval.Tag = "PlcDashColInterval"
        '
        ' colStatusUptime
        '
        colStatusUptime.HeaderText = "Uptime"
        colStatusUptime.Name = "colStatusUptime"
        colStatusUptime.ReadOnly = True
        colStatusUptime.Tag = "PlcDashColUptime"
        '
        ' colStatusLastRead
        '
        colStatusLastRead.HeaderText = "Last Read"
        colStatusLastRead.Name = "colStatusLastRead"
        colStatusLastRead.ReadOnly = True
        colStatusLastRead.Tag = "PlcDashColLastRead"
        '
        ' colStatusLastWrite
        '
        colStatusLastWrite.HeaderText = "Last Write"
        colStatusLastWrite.Name = "colStatusLastWrite"
        colStatusLastWrite.ReadOnly = True
        colStatusLastWrite.Tag = "PlcDashColLastWrite"
        '
        ' colStatusLastError
        '
        colStatusLastError.HeaderText = "Last Error"
        colStatusLastError.Name = "colStatusLastError"
        colStatusLastError.ReadOnly = True
        colStatusLastError.Tag = "PlcDashColLastError"
        '
        ' colStatusRecovery
        '
        colStatusRecovery.HeaderText = "Recovery"
        colStatusRecovery.Name = "colStatusRecovery"
        colStatusRecovery.ReadOnly = True
        colStatusRecovery.Tag = "PlcDashColRecovery"
        '
        ' colStatusRecoveryAttempts
        '
        colStatusRecoveryAttempts.HeaderText = "Attempts"
        colStatusRecoveryAttempts.Name = "colStatusRecoveryAttempts"
        colStatusRecoveryAttempts.ReadOnly = True
        colStatusRecoveryAttempts.Tag = "PlcDashColAttempts"
        '
        ' colStatusLastRecovery
        '
        colStatusLastRecovery.HeaderText = "Last Recovery"
        colStatusLastRecovery.Name = "colStatusLastRecovery"
        colStatusLastRecovery.ReadOnly = True
        colStatusLastRecovery.Tag = "PlcDashColLastRecovery"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnRefreshStatus)
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 510)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(1450, 50)
        pnlBottom.TabIndex = 2
        '
        ' btnRefreshStatus
        '
        btnRefreshStatus.Font = New Font("Segoe UI", 9.0F)
        btnRefreshStatus.Location = New Point(20, 9)
        btnRefreshStatus.Name = "btnRefreshStatus"
        btnRefreshStatus.Size = New Size(130, 32)
        btnRefreshStatus.TabIndex = 0
        btnRefreshStatus.Tag = "PlcDashBtnRefresh"
        btnRefreshStatus.Text = "Refresh Status"
        btnRefreshStatus.UseVisualStyleBackColor = True
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(1330, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 1
        btnClose.Tag = "PlcDashBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' PLCStatusDashboardForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1450, 560)
        Controls.Add(dgvStatus)
        Controls.Add(pnlBottom)
        Controls.Add(pnlSummary)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(800, 400)
        Name = "PLCStatusDashboardForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "PlcDashFormTitle"
        Text = "PLC Status Dashboard"
        pnlSummary.ResumeLayout(False)
        pnlSummary.PerformLayout()
        CType(dgvStatus, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSummary As Panel
    Friend WithEvents lblTotalSummary As Label
    Friend WithEvents lblConnectedSummary As Label
    Friend WithEvents lblDisconnectedSummary As Label
    Friend WithEvents lblPollingSummary As Label
    Friend WithEvents lblFaultSummary As Label
    Friend WithEvents dgvStatus As DataGridView
    Friend WithEvents colStatusPlc As DataGridViewTextBoxColumn
    Friend WithEvents colStatusConnection As DataGridViewTextBoxColumn
    Friend WithEvents colStatusPolling As DataGridViewTextBoxColumn
    Friend WithEvents colStatusAssignedTags As DataGridViewTextBoxColumn
    Friend WithEvents colStatusInterval As DataGridViewTextBoxColumn
    Friend WithEvents colStatusUptime As DataGridViewTextBoxColumn
    Friend WithEvents colStatusLastRead As DataGridViewTextBoxColumn
    Friend WithEvents colStatusLastWrite As DataGridViewTextBoxColumn
    Friend WithEvents colStatusLastError As DataGridViewTextBoxColumn
    Friend WithEvents colStatusRecovery As DataGridViewTextBoxColumn
    Friend WithEvents colStatusRecoveryAttempts As DataGridViewTextBoxColumn
    Friend WithEvents colStatusLastRecovery As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnRefreshStatus As Button
    Friend WithEvents btnClose As Button

End Class
