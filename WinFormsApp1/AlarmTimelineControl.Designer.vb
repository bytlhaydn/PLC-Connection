<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmTimelineControl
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
        pnlToolbar = New Panel()
        rbAllAlarms = New RadioButton()
        rbSelectedAlarm = New RadioButton()
        cboAlarmSelector = New ComboBox()
        btnToggleSort = New Button()
        dgvTimeline = New DataGridView()
        colTime = New DataGridViewTextBoxColumn()
        colEvent = New DataGridViewTextBoxColumn()
        colSeverity = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colAlarm = New DataGridViewTextBoxColumn()
        colDescription = New DataGridViewTextBoxColumn()
        pnlHeader.SuspendLayout()
        pnlToolbar.SuspendLayout()
        CType(dgvTimeline, ComponentModel.ISupportInitialize).BeginInit()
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
        lblPageTitle.Size = New Size(180, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "AlmTimePageTitle"
        lblPageTitle.Text = "Alarm Timeline"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(480, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "AlmTimePageDescription"
        lblPageDescription.Text = "Chronological sequence of every alarm Raised / Cleared event."
        '
        ' pnlToolbar
        '
        pnlToolbar.BackColor = Color.WhiteSmoke
        pnlToolbar.Controls.Add(rbAllAlarms)
        pnlToolbar.Controls.Add(rbSelectedAlarm)
        pnlToolbar.Controls.Add(cboAlarmSelector)
        pnlToolbar.Controls.Add(btnToggleSort)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 70)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Size = New Size(1611, 54)
        pnlToolbar.TabIndex = 1
        '
        ' rbAllAlarms
        '
        rbAllAlarms.AutoSize = True
        rbAllAlarms.Checked = True
        rbAllAlarms.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        rbAllAlarms.Location = New Point(20, 16)
        rbAllAlarms.Name = "rbAllAlarms"
        rbAllAlarms.Size = New Size(90, 19)
        rbAllAlarms.TabIndex = 0
        rbAllAlarms.TabStop = True
        rbAllAlarms.Tag = "AlmTimeAllAlarms"
        rbAllAlarms.Text = "All Alarms"
        rbAllAlarms.UseVisualStyleBackColor = True
        '
        ' rbSelectedAlarm
        '
        rbSelectedAlarm.AutoSize = True
        rbSelectedAlarm.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        rbSelectedAlarm.Location = New Point(130, 16)
        rbSelectedAlarm.Name = "rbSelectedAlarm"
        rbSelectedAlarm.Size = New Size(115, 19)
        rbSelectedAlarm.TabIndex = 1
        rbSelectedAlarm.Tag = "AlmTimeSelectedAlarm"
        rbSelectedAlarm.Text = "Selected Alarm"
        rbSelectedAlarm.UseVisualStyleBackColor = True
        '
        ' cboAlarmSelector
        '
        cboAlarmSelector.DropDownStyle = ComboBoxStyle.DropDownList
        cboAlarmSelector.Enabled = False
        cboAlarmSelector.Font = New Font("Segoe UI", 9.0F)
        cboAlarmSelector.Location = New Point(260, 13)
        cboAlarmSelector.Name = "cboAlarmSelector"
        cboAlarmSelector.Size = New Size(320, 23)
        cboAlarmSelector.TabIndex = 2
        '
        ' btnToggleSort
        '
        btnToggleSort.Font = New Font("Segoe UI", 9.0F)
        btnToggleSort.Location = New Point(600, 12)
        btnToggleSort.Name = "btnToggleSort"
        btnToggleSort.Size = New Size(160, 30)
        btnToggleSort.TabIndex = 3
        btnToggleSort.Tag = "AlmTimeSortOldestFirst"
        btnToggleSort.Text = "Sort: Oldest First"
        btnToggleSort.UseVisualStyleBackColor = True
        '
        ' dgvTimeline
        '
        dgvTimeline.AllowUserToAddRows = False
        dgvTimeline.AllowUserToDeleteRows = False
        dgvTimeline.AutoGenerateColumns = False
        dgvTimeline.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTimeline.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTimeline.Columns.AddRange(New DataGridViewColumn() {colTime, colEvent, colSeverity, colTag, colAlarm, colDescription})
        dgvTimeline.Dock = DockStyle.Fill
        dgvTimeline.Location = New Point(0, 124)
        dgvTimeline.MultiSelect = False
        dgvTimeline.Name = "dgvTimeline"
        dgvTimeline.ReadOnly = True
        dgvTimeline.RowHeadersWidth = 30
        dgvTimeline.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTimeline.Size = New Size(1611, 746)
        dgvTimeline.TabIndex = 2
        '
        ' colTime
        '
        colTime.Tag = "AlmTimeColTime"
        colTime.HeaderText = "Time"
        colTime.Name = "colTime"
        colTime.ReadOnly = True
        '
        ' colEvent
        '
        colEvent.Tag = "AlmTimeColEvent"
        colEvent.HeaderText = "Event"
        colEvent.Name = "colEvent"
        colEvent.ReadOnly = True
        '
        ' colSeverity
        '
        colSeverity.Tag = "AlmTimeColSeverity"
        colSeverity.HeaderText = "Severity"
        colSeverity.Name = "colSeverity"
        colSeverity.ReadOnly = True
        '
        ' colTag
        '
        colTag.Tag = "AlmTimeColTag"
        colTag.HeaderText = "Tag"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        '
        ' colAlarm
        '
        colAlarm.Tag = "AlmTimeColAlarm"
        colAlarm.HeaderText = "Alarm"
        colAlarm.Name = "colAlarm"
        colAlarm.ReadOnly = True
        '
        ' colDescription
        '
        colDescription.Tag = "AlmTimeColDescription"
        colDescription.HeaderText = "Description"
        colDescription.Name = "colDescription"
        colDescription.ReadOnly = True
        '
        ' AlarmTimelineControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(dgvTimeline)
        Controls.Add(pnlToolbar)
        Controls.Add(pnlHeader)
        Name = "AlarmTimelineControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        CType(dgvTimeline, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents rbAllAlarms As RadioButton
    Friend WithEvents rbSelectedAlarm As RadioButton
    Friend WithEvents cboAlarmSelector As ComboBox
    Friend WithEvents btnToggleSort As Button
    Friend WithEvents dgvTimeline As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colEvent As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colAlarm As DataGridViewTextBoxColumn
    Friend WithEvents colDescription As DataGridViewTextBoxColumn

End Class
