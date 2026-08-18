<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmControl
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
        dgvAlarms = New DataGridView()
        colTime = New DataGridViewTextBoxColumn()
        colSeverity = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colDescription = New DataGridViewTextBoxColumn()
        colOld = New DataGridViewTextBoxColumn()
        colNew = New DataGridViewTextBoxColumn()
        colAcknowledged = New DataGridViewTextBoxColumn()
        pnlHeader = New Panel()
        ledAlarmStatus = New StatusLedControl()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlHeaderActions = New Panel()
        flpHeaderActions = New FlowLayoutPanel()
        btnAcknowledge = New Button()
        btnAcknowledgeAll = New Button()
        pnlKpiBar = New Panel()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        pnlHeader.SuspendLayout()
        pnlHeaderActions.SuspendLayout()
        flpHeaderActions.SuspendLayout()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvAlarms, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' dgvAlarms
        '
        dgvAlarms.AllowUserToAddRows = False
        dgvAlarms.AllowUserToDeleteRows = False
        dgvAlarms.AllowUserToResizeRows = False
        dgvAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarms.BackgroundColor = Color.White
        dgvAlarms.BorderStyle = BorderStyle.None
        dgvAlarms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvAlarms.Columns.AddRange(New DataGridViewColumn() {colTime, colSeverity, colStatus, colTag, colDescription, colOld, colNew, colAcknowledged})
        dgvAlarms.Dock = DockStyle.Fill
        dgvAlarms.Location = New Point(16, 46)
        dgvAlarms.MultiSelect = False
        dgvAlarms.Name = "dgvAlarms"
        dgvAlarms.ReadOnly = True
        dgvAlarms.RowHeadersVisible = False
        dgvAlarms.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarms.Size = New Size(1268, 573)
        dgvAlarms.TabIndex = 0
        '
        ' colTime
        '
        colTime.Tag = "AlmCtlColTime"
        colTime.HeaderText = "Time"
        colTime.Name = "colTime"
        colTime.ReadOnly = True
        '
        ' colSeverity
        '
        colSeverity.Tag = "AlmCtlColSeverity"
        colSeverity.HeaderText = "Severity"
        colSeverity.Name = "colSeverity"
        colSeverity.ReadOnly = True
        '
        ' colStatus
        '
        colStatus.Tag = "AlmCtlColStatus"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        '
        ' colTag
        '
        colTag.Tag = "AlmCtlColTagName"
        colTag.HeaderText = "Tag Name"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        '
        ' colDescription
        '
        colDescription.Tag = "AlmCtlColDescription"
        colDescription.HeaderText = "Description"
        colDescription.Name = "colDescription"
        colDescription.ReadOnly = True
        '
        ' colOld
        '
        colOld.Tag = "AlmCtlColOldValue"
        colOld.HeaderText = "Old Value"
        colOld.Name = "colOld"
        colOld.ReadOnly = True
        '
        ' colNew
        '
        colNew.Tag = "AlmCtlColNewValue"
        colNew.HeaderText = "New Value"
        colNew.Name = "colNew"
        colNew.ReadOnly = True
        '
        ' colAcknowledged
        '
        colAcknowledged.Tag = "AlmCtlColAcknowledged"
        colAcknowledged.HeaderText = "Acknowledged"
        colAcknowledged.Name = "colAcknowledged"
        colAcknowledged.ReadOnly = True
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(ledAlarmStatus)
        pnlHeader.Controls.Add(pnlHeaderActions)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1300, 88)
        pnlHeader.TabIndex = 0
        '
        ' ledAlarmStatus
        '
        ledAlarmStatus.BackColor = Color.Transparent
        ledAlarmStatus.LedSize = 32
        ledAlarmStatus.Location = New Point(20, 26)
        ledAlarmStatus.Name = "ledAlarmStatus"
        ledAlarmStatus.Size = New Size(38, 38)
        ledAlarmStatus.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(70, 12)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(80, 30)
        lblPageTitle.TabIndex = 1
        lblPageTitle.Tag = "AlmCtlPageTitle"
        lblPageTitle.Text = "Alarms"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(72, 46)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(420, 15)
        lblPageDescription.TabIndex = 2
        lblPageDescription.Tag = "AlmCtlPageDescription"
        lblPageDescription.Text = "Live alarm feed from the PLC. Acknowledge to clear operator attention."
        '
        ' pnlHeaderActions
        '
        pnlHeaderActions.Controls.Add(flpHeaderActions)
        pnlHeaderActions.Dock = DockStyle.Right
        pnlHeaderActions.Location = New Point(1000, 0)
        pnlHeaderActions.Name = "pnlHeaderActions"
        pnlHeaderActions.Size = New Size(300, 88)
        pnlHeaderActions.TabIndex = 3
        '
        ' flpHeaderActions
        '
        flpHeaderActions.Controls.Add(btnAcknowledgeAll)
        flpHeaderActions.Controls.Add(btnAcknowledge)
        flpHeaderActions.Dock = DockStyle.Fill
        flpHeaderActions.FlowDirection = FlowDirection.RightToLeft
        flpHeaderActions.Location = New Point(0, 0)
        flpHeaderActions.Name = "flpHeaderActions"
        flpHeaderActions.Padding = New Padding(10, 24, 20, 0)
        flpHeaderActions.Size = New Size(300, 88)
        flpHeaderActions.TabIndex = 0
        flpHeaderActions.WrapContents = False
        '
        ' btnAcknowledge
        '
        btnAcknowledge.BackColor = AppColors.Primary
        btnAcknowledge.Cursor = Cursors.Hand
        btnAcknowledge.FlatStyle = FlatStyle.Flat
        btnAcknowledge.Font = New Font("Segoe UI", 9.0F)
        btnAcknowledge.ForeColor = Color.White
        btnAcknowledge.Margin = New Padding(0, 0, 8, 0)
        btnAcknowledge.Name = "btnAcknowledge"
        btnAcknowledge.Size = New Size(120, 36)
        btnAcknowledge.TabIndex = 0
        btnAcknowledge.Tag = "AlmCtlAcknowledge"
        btnAcknowledge.Text = "  Acknowledge"
        btnAcknowledge.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAcknowledge.UseVisualStyleBackColor = False
        '
        ' btnAcknowledgeAll
        '
        btnAcknowledgeAll.BackColor = Color.SeaGreen
        btnAcknowledgeAll.Cursor = Cursors.Hand
        btnAcknowledgeAll.FlatStyle = FlatStyle.Flat
        btnAcknowledgeAll.Font = New Font("Segoe UI", 9.0F)
        btnAcknowledgeAll.ForeColor = Color.White
        btnAcknowledgeAll.Margin = New Padding(0)
        btnAcknowledgeAll.Name = "btnAcknowledgeAll"
        btnAcknowledgeAll.Size = New Size(140, 36)
        btnAcknowledgeAll.TabIndex = 1
        btnAcknowledgeAll.Tag = "AlmCtlAcknowledgeAll"
        btnAcknowledgeAll.Text = "  Acknowledge All"
        btnAcknowledgeAll.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAcknowledgeAll.UseVisualStyleBackColor = False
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
        pnlGridCard.Controls.Add(dgvAlarms)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 20)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(16)
        pnlGridCard.Size = New Size(1260, 545)
        pnlGridCard.TabIndex = 0
        '
        ' AlarmControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "AlarmControl"
        Size = New Size(1300, 773)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlHeaderActions.ResumeLayout(False)
        flpHeaderActions.ResumeLayout(False)
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvAlarms, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvAlarms As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colDescription As DataGridViewTextBoxColumn
    Friend WithEvents colOld As DataGridViewTextBoxColumn
    Friend WithEvents colNew As DataGridViewTextBoxColumn
    Friend WithEvents colAcknowledged As DataGridViewTextBoxColumn
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents ledAlarmStatus As StatusLedControl
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlHeaderActions As Panel
    Friend WithEvents flpHeaderActions As FlowLayoutPanel
    Friend WithEvents btnAcknowledge As Button
    Friend WithEvents btnAcknowledgeAll As Button
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel

End Class
