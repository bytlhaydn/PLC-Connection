<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LogsControl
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvLogs = New DataGridView()
        colLogTime = New DataGridViewTextBoxColumn()
        colLogLevel = New DataGridViewTextBoxColumn()
        colLogSource = New DataGridViewTextBoxColumn()
        colLogMessage = New DataGridViewTextBoxColumn()
        pnlHeader = New Panel()
        ledLogStatus = New StatusLedControl()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        pnlHeader.SuspendLayout()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvLogs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' dgvLogs
        '
        dgvLogs.AllowUserToAddRows = False
        dgvLogs.AllowUserToDeleteRows = False
        dgvLogs.AllowUserToResizeRows = False
        dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLogs.BackgroundColor = Color.White
        dgvLogs.BorderStyle = BorderStyle.None
        dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvLogs.Columns.AddRange(New DataGridViewColumn() {colLogTime, colLogLevel, colLogSource, colLogMessage})
        dgvLogs.Dock = DockStyle.Fill
        dgvLogs.Location = New Point(16, 16)
        dgvLogs.MultiSelect = False
        dgvLogs.Name = "dgvLogs"
        dgvLogs.ReadOnly = True
        dgvLogs.RowHeadersVisible = False
        dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLogs.Size = New Size(1228, 513)
        dgvLogs.TabIndex = 0
        '
        ' colLogTime
        '
        colLogTime.Tag = "LogsColTime"
        colLogTime.HeaderText = "Time"
        colLogTime.Name = "colLogTime"
        colLogTime.ReadOnly = True
        '
        ' colLogLevel
        '
        colLogLevel.Tag = "LogsColLevel"
        colLogLevel.HeaderText = "Level"
        colLogLevel.Name = "colLogLevel"
        colLogLevel.ReadOnly = True
        '
        ' colLogSource
        '
        colLogSource.Tag = "LogsColSource"
        colLogSource.HeaderText = "Source"
        colLogSource.Name = "colLogSource"
        colLogSource.ReadOnly = True
        '
        ' colLogMessage
        '
        colLogMessage.Tag = "LogsColMessage"
        colLogMessage.HeaderText = "Message"
        colLogMessage.Name = "colLogMessage"
        colLogMessage.ReadOnly = True
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(ledLogStatus)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1300, 88)
        pnlHeader.TabIndex = 0
        '
        ' ledLogStatus
        '
        ledLogStatus.BackColor = Color.Transparent
        ledLogStatus.LedSize = 32
        ledLogStatus.Location = New Point(20, 26)
        ledLogStatus.Name = "ledLogStatus"
        ledLogStatus.Size = New Size(38, 38)
        ledLogStatus.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(70, 12)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(60, 30)
        lblPageTitle.TabIndex = 1
        lblPageTitle.Tag = "LogsPageTitle"
        lblPageTitle.Text = "Logs"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(72, 46)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(360, 15)
        lblPageDescription.TabIndex = 2
        lblPageDescription.Tag = "LogsPageDescription"
        lblPageDescription.Text = "Live diagnostic and event log from the application."
        '
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 88)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Padding = New Padding(20, 10, 20, 14)
        pnlKpiBar.Size = New Size(1300, 100)
        pnlKpiBar.TabIndex = 1
        '
        ' pnlContentWrapper
        '
        pnlContentWrapper.BackColor = Color.FromArgb(214, 230, 250)
        pnlContentWrapper.Controls.Add(pnlGridCard)
        pnlContentWrapper.Dock = DockStyle.Fill
        pnlContentWrapper.Location = New Point(0, 188)
        pnlContentWrapper.Name = "pnlContentWrapper"
        pnlContentWrapper.Padding = New Padding(20)
        pnlContentWrapper.Size = New Size(1300, 585)
        pnlContentWrapper.TabIndex = 2
        '
        ' pnlGridCard
        '
        pnlGridCard.BackColor = Color.White
        pnlGridCard.BorderStyle = BorderStyle.FixedSingle
        pnlGridCard.Controls.Add(dgvLogs)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 20)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(16)
        pnlGridCard.Size = New Size(1260, 545)
        pnlGridCard.TabIndex = 0
        '
        ' LogsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "LogsControl"
        Size = New Size(1300, 773)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvLogs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvLogs As DataGridView
    Friend WithEvents colLogTime As DataGridViewTextBoxColumn
    Friend WithEvents colLogLevel As DataGridViewTextBoxColumn
    Friend WithEvents colLogSource As DataGridViewTextBoxColumn
    Friend WithEvents colLogMessage As DataGridViewTextBoxColumn
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents ledLogStatus As StatusLedControl
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel

End Class
