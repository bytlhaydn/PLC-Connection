<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmReportControl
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

    ' pnlKpiBar's tiles are built in code (see AlarmReportControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlToolbar = New Panel()
        lblReportTypeCaption = New Label()
        cboReportType = New ComboBox()
        lblDateRangeCaption = New Label()
        dtpStartDate = New DateTimePicker()
        lblToCaption = New Label()
        dtpEndDate = New DateTimePicker()
        btnGenerateReport = New Button()
        pnlReportMeta = New Panel()
        lblReportTitleValue = New Label()
        lblReportMetaValue = New Label()
        pnlKpiBar = New Panel()
        grpTopAlarms = New GroupBox()
        dgvTopAlarms = New DataGridView()
        colTopAlarmName = New DataGridViewTextBoxColumn()
        colTopAlarmCount = New DataGridViewTextBoxColumn()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        dgvAlarmTable = New DataGridView()
        colRptRaisedTime = New DataGridViewTextBoxColumn()
        colRptClearedTime = New DataGridViewTextBoxColumn()
        colRptDuration = New DataGridViewTextBoxColumn()
        colRptSeverity = New DataGridViewTextBoxColumn()
        colRptState = New DataGridViewTextBoxColumn()
        colRptAcknowledged = New DataGridViewTextBoxColumn()
        colRptTagName = New DataGridViewTextBoxColumn()
        colRptAlarmName = New DataGridViewTextBoxColumn()
        colRptMessage = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnExportPdf = New Button()
        btnPrint = New Button()
        pnlHeader.SuspendLayout()
        pnlToolbar.SuspendLayout()
        pnlReportMeta.SuspendLayout()
        grpTopAlarms.SuspendLayout()
        CType(dgvTopAlarms, ComponentModel.ISupportInitialize).BeginInit()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvAlarmTable, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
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
        lblPageTitle.Size = New Size(180, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "AlmRptPageTitle"
        lblPageTitle.Text = "Alarm Reports"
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
        lblPageDescription.Tag = "AlmRptPageDescription"
        lblPageDescription.Text = "Generate a professional Alarm Report and review it before exporting."
        '
        ' pnlToolbar
        '
        pnlToolbar.BackColor = Color.White
        pnlToolbar.Controls.Add(lblReportTypeCaption)
        pnlToolbar.Controls.Add(cboReportType)
        pnlToolbar.Controls.Add(lblDateRangeCaption)
        pnlToolbar.Controls.Add(dtpStartDate)
        pnlToolbar.Controls.Add(lblToCaption)
        pnlToolbar.Controls.Add(dtpEndDate)
        pnlToolbar.Controls.Add(btnGenerateReport)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 70)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Padding = New Padding(0, 0, 0, 1)
        pnlToolbar.Size = New Size(1611, 54)
        pnlToolbar.TabIndex = 1
        '
        ' lblReportTypeCaption
        '
        lblReportTypeCaption.AutoSize = True
        lblReportTypeCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblReportTypeCaption.ForeColor = Color.DimGray
        lblReportTypeCaption.Location = New Point(20, 17)
        lblReportTypeCaption.Name = "lblReportTypeCaption"
        lblReportTypeCaption.Size = New Size(80, 15)
        lblReportTypeCaption.TabIndex = 0
        lblReportTypeCaption.Tag = "AlmRptReportTypeLabel"
        lblReportTypeCaption.Text = "Report Type:"
        '
        ' cboReportType
        '
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cboReportType.Font = New Font("Segoe UI", 9.0F)
        cboReportType.Location = New Point(105, 13)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(140, 23)
        cboReportType.TabIndex = 1
        '
        ' lblDateRangeCaption
        '
        lblDateRangeCaption.AutoSize = True
        lblDateRangeCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDateRangeCaption.ForeColor = Color.DimGray
        lblDateRangeCaption.Location = New Point(270, 17)
        lblDateRangeCaption.Name = "lblDateRangeCaption"
        lblDateRangeCaption.Size = New Size(75, 15)
        lblDateRangeCaption.TabIndex = 2
        lblDateRangeCaption.Tag = "AlmRptDateRangeLabel"
        lblDateRangeCaption.Text = "Date Range:"
        '
        ' dtpStartDate
        '
        dtpStartDate.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpStartDate.Enabled = False
        dtpStartDate.Font = New Font("Segoe UI", 8.0F)
        dtpStartDate.Format = DateTimePickerFormat.Custom
        dtpStartDate.Location = New Point(355, 13)
        dtpStartDate.Name = "dtpStartDate"
        dtpStartDate.Size = New Size(150, 22)
        dtpStartDate.TabIndex = 3
        '
        ' lblToCaption
        '
        lblToCaption.AutoSize = True
        lblToCaption.Font = New Font("Segoe UI", 9.0F)
        lblToCaption.ForeColor = Color.DimGray
        lblToCaption.Location = New Point(513, 17)
        lblToCaption.Name = "lblToCaption"
        lblToCaption.Size = New Size(16, 15)
        lblToCaption.TabIndex = 4
        lblToCaption.Tag = "AlmRptToLabel"
        lblToCaption.Text = "to"
        '
        ' dtpEndDate
        '
        dtpEndDate.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpEndDate.Enabled = False
        dtpEndDate.Font = New Font("Segoe UI", 8.0F)
        dtpEndDate.Format = DateTimePickerFormat.Custom
        dtpEndDate.Location = New Point(535, 13)
        dtpEndDate.Name = "dtpEndDate"
        dtpEndDate.Size = New Size(150, 22)
        dtpEndDate.TabIndex = 5
        '
        ' btnGenerateReport
        '
        btnGenerateReport.BackColor = AppColors.Primary
        btnGenerateReport.Cursor = Cursors.Hand
        btnGenerateReport.FlatStyle = FlatStyle.Flat
        btnGenerateReport.Font = New Font("Segoe UI", 9.0F)
        btnGenerateReport.ForeColor = Color.White
        btnGenerateReport.Location = New Point(710, 12)
        btnGenerateReport.Name = "btnGenerateReport"
        btnGenerateReport.Size = New Size(160, 30)
        btnGenerateReport.TabIndex = 6
        btnGenerateReport.Tag = "AlmRptGenerateReport"
        btnGenerateReport.Text = "  Generate Report"
        btnGenerateReport.TextImageRelation = TextImageRelation.ImageBeforeText
        btnGenerateReport.UseVisualStyleBackColor = False
        '
        ' pnlReportMeta
        '
        pnlReportMeta.BackColor = Color.White
        pnlReportMeta.Controls.Add(lblReportTitleValue)
        pnlReportMeta.Controls.Add(lblReportMetaValue)
        pnlReportMeta.Dock = DockStyle.Top
        pnlReportMeta.Location = New Point(0, 124)
        pnlReportMeta.Name = "pnlReportMeta"
        pnlReportMeta.Size = New Size(1611, 60)
        pnlReportMeta.TabIndex = 2
        '
        ' lblReportTitleValue
        '
        lblReportTitleValue.AutoSize = True
        lblReportTitleValue.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblReportTitleValue.ForeColor = Color.Black
        lblReportTitleValue.Location = New Point(20, 8)
        lblReportTitleValue.Name = "lblReportTitleValue"
        lblReportTitleValue.Size = New Size(160, 25)
        lblReportTitleValue.TabIndex = 0
        lblReportTitleValue.Text = "No Report Generated"
        '
        ' lblReportMetaValue
        '
        lblReportMetaValue.AutoSize = True
        lblReportMetaValue.Font = New Font("Segoe UI", 9.0F)
        lblReportMetaValue.ForeColor = Color.DimGray
        lblReportMetaValue.Location = New Point(22, 36)
        lblReportMetaValue.Name = "lblReportMetaValue"
        lblReportMetaValue.Size = New Size(300, 15)
        lblReportMetaValue.TabIndex = 1
        lblReportMetaValue.Text = "Select a Report Type and click Generate Report."
        '
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 184)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Padding = New Padding(20, 8, 20, 12)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Size = New Size(1611, 168)
        pnlKpiBar.TabIndex = 3
        '
        ' grpTopAlarms
        '
        grpTopAlarms.BackColor = Color.White
        grpTopAlarms.Controls.Add(dgvTopAlarms)
        grpTopAlarms.Dock = DockStyle.Top
        grpTopAlarms.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpTopAlarms.ForeColor = Color.DimGray
        grpTopAlarms.Location = New Point(0, 352)
        grpTopAlarms.Margin = New Padding(20, 8, 20, 8)
        grpTopAlarms.Name = "grpTopAlarms"
        grpTopAlarms.Size = New Size(1611, 180)
        grpTopAlarms.TabIndex = 4
        grpTopAlarms.TabStop = False
        grpTopAlarms.Tag = "AlmRptTopAlarms"
        grpTopAlarms.Text = "Top 10 Most Frequent Alarms"
        '
        ' dgvTopAlarms
        '
        dgvTopAlarms.AllowUserToAddRows = False
        dgvTopAlarms.AllowUserToDeleteRows = False
        dgvTopAlarms.AutoGenerateColumns = False
        dgvTopAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTopAlarms.BackgroundColor = Color.White
        dgvTopAlarms.BorderStyle = BorderStyle.None
        dgvTopAlarms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTopAlarms.Columns.AddRange(New DataGridViewColumn() {colTopAlarmName, colTopAlarmCount})
        dgvTopAlarms.Dock = DockStyle.Fill
        dgvTopAlarms.Location = New Point(3, 22)
        dgvTopAlarms.Name = "dgvTopAlarms"
        dgvTopAlarms.ReadOnly = True
        dgvTopAlarms.RowHeadersWidth = 30
        dgvTopAlarms.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTopAlarms.Size = New Size(1605, 155)
        dgvTopAlarms.TabIndex = 0
        '
        ' colTopAlarmName
        '
        colTopAlarmName.Tag = "AlmRptColAlarmName"
        colTopAlarmName.HeaderText = "Alarm Name"
        colTopAlarmName.Name = "colTopAlarmName"
        colTopAlarmName.ReadOnly = True
        '
        ' colTopAlarmCount
        '
        colTopAlarmCount.Tag = "AlmRptColOccurrences"
        colTopAlarmCount.HeaderText = "Occurrences"
        colTopAlarmCount.Name = "colTopAlarmCount"
        colTopAlarmCount.ReadOnly = True
        '
        ' pnlContentWrapper
        '
        pnlContentWrapper.BackColor = Color.FromArgb(214, 230, 250)
        pnlContentWrapper.Controls.Add(pnlGridCard)
        pnlContentWrapper.Dock = DockStyle.Fill
        pnlContentWrapper.Location = New Point(0, 532)
        pnlContentWrapper.Name = "pnlContentWrapper"
        pnlContentWrapper.Padding = New Padding(20, 16, 20, 16)
        pnlContentWrapper.Size = New Size(1611, 278)
        pnlContentWrapper.TabIndex = 5
        '
        ' pnlGridCard
        '
        pnlGridCard.BackColor = Color.White
        pnlGridCard.BorderStyle = BorderStyle.FixedSingle
        pnlGridCard.Controls.Add(dgvAlarmTable)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 16)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(1)
        pnlGridCard.Size = New Size(1571, 246)
        pnlGridCard.TabIndex = 0
        '
        ' dgvAlarmTable
        '
        dgvAlarmTable.AllowUserToAddRows = False
        dgvAlarmTable.AllowUserToDeleteRows = False
        dgvAlarmTable.AutoGenerateColumns = False
        dgvAlarmTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarmTable.BackgroundColor = Color.White
        dgvAlarmTable.BorderStyle = BorderStyle.None
        dgvAlarmTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvAlarmTable.Columns.AddRange(New DataGridViewColumn() {colRptRaisedTime, colRptClearedTime, colRptDuration, colRptSeverity, colRptState, colRptAcknowledged, colRptTagName, colRptAlarmName, colRptMessage})
        dgvAlarmTable.Dock = DockStyle.Fill
        dgvAlarmTable.Location = New Point(1, 1)
        dgvAlarmTable.MultiSelect = False
        dgvAlarmTable.Name = "dgvAlarmTable"
        dgvAlarmTable.ReadOnly = True
        dgvAlarmTable.RowHeadersWidth = 30
        dgvAlarmTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarmTable.Size = New Size(1569, 244)
        dgvAlarmTable.TabIndex = 0
        '
        ' colRptRaisedTime
        '
        colRptRaisedTime.Tag = "AlmRptColRaisedTime"
        colRptRaisedTime.HeaderText = "Raised Time"
        colRptRaisedTime.Name = "colRptRaisedTime"
        colRptRaisedTime.ReadOnly = True
        '
        ' colRptClearedTime
        '
        colRptClearedTime.Tag = "AlmRptColClearedTime"
        colRptClearedTime.HeaderText = "Cleared Time"
        colRptClearedTime.Name = "colRptClearedTime"
        colRptClearedTime.ReadOnly = True
        '
        ' colRptDuration
        '
        colRptDuration.Tag = "AlmRptColDuration"
        colRptDuration.HeaderText = "Duration"
        colRptDuration.Name = "colRptDuration"
        colRptDuration.ReadOnly = True
        '
        ' colRptSeverity
        '
        colRptSeverity.Tag = "AlmRptColSeverity"
        colRptSeverity.HeaderText = "Severity"
        colRptSeverity.Name = "colRptSeverity"
        colRptSeverity.ReadOnly = True
        '
        ' colRptState
        '
        colRptState.Tag = "AlmRptColState"
        colRptState.HeaderText = "State"
        colRptState.Name = "colRptState"
        colRptState.ReadOnly = True
        '
        ' colRptAcknowledged
        '
        colRptAcknowledged.Tag = "AlmRptColAcknowledged"
        colRptAcknowledged.HeaderText = "Acknowledged"
        colRptAcknowledged.Name = "colRptAcknowledged"
        colRptAcknowledged.ReadOnly = True
        '
        ' colRptTagName
        '
        colRptTagName.Tag = "AlmRptColTagName"
        colRptTagName.HeaderText = "Tag Name"
        colRptTagName.Name = "colRptTagName"
        colRptTagName.ReadOnly = True
        '
        ' colRptAlarmName
        '
        colRptAlarmName.Tag = "AlmRptColAlarmName2"
        colRptAlarmName.HeaderText = "Alarm Name"
        colRptAlarmName.Name = "colRptAlarmName"
        colRptAlarmName.ReadOnly = True
        '
        ' colRptMessage
        '
        colRptMessage.Tag = "AlmRptColMessage"
        colRptMessage.HeaderText = "Message"
        colRptMessage.Name = "colRptMessage"
        colRptMessage.ReadOnly = True
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.White
        pnlBottom.Controls.Add(btnExportPdf)
        pnlBottom.Controls.Add(btnPrint)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 810)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(1611, 60)
        pnlBottom.TabIndex = 6
        '
        ' btnExportPdf
        '
        btnExportPdf.BackColor = Color.Teal
        btnExportPdf.Cursor = Cursors.Hand
        btnExportPdf.FlatStyle = FlatStyle.Flat
        btnExportPdf.Font = New Font("Segoe UI", 9.0F)
        btnExportPdf.ForeColor = Color.White
        btnExportPdf.Location = New Point(20, 13)
        btnExportPdf.Name = "btnExportPdf"
        btnExportPdf.Size = New Size(150, 34)
        btnExportPdf.TabIndex = 0
        btnExportPdf.Tag = "AlmRptExportPdf"
        btnExportPdf.Text = "  Export PDF"
        btnExportPdf.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExportPdf.UseVisualStyleBackColor = False
        '
        ' btnPrint
        '
        btnPrint.BackColor = Color.Gray
        btnPrint.Cursor = Cursors.Hand
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.0F)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(180, 13)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(120, 34)
        btnPrint.TabIndex = 1
        btnPrint.Tag = "AlmRptPrint"
        btnPrint.Text = "  Print"
        btnPrint.TextImageRelation = TextImageRelation.ImageBeforeText
        btnPrint.UseVisualStyleBackColor = False
        '
        ' AlarmReportControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(grpTopAlarms)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlReportMeta)
        Controls.Add(pnlBottom)
        Controls.Add(pnlToolbar)
        Controls.Add(pnlHeader)
        Name = "AlarmReportControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        pnlReportMeta.ResumeLayout(False)
        pnlReportMeta.PerformLayout()
        grpTopAlarms.ResumeLayout(False)
        CType(dgvTopAlarms, ComponentModel.ISupportInitialize).EndInit()
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvAlarmTable, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents lblReportTypeCaption As Label
    Friend WithEvents cboReportType As ComboBox
    Friend WithEvents lblDateRangeCaption As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents lblToCaption As Label
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents pnlReportMeta As Panel
    Friend WithEvents lblReportTitleValue As Label
    Friend WithEvents lblReportMetaValue As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents grpTopAlarms As GroupBox
    Friend WithEvents dgvTopAlarms As DataGridView
    Friend WithEvents colTopAlarmName As DataGridViewTextBoxColumn
    Friend WithEvents colTopAlarmCount As DataGridViewTextBoxColumn
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvAlarmTable As DataGridView
    Friend WithEvents colRptRaisedTime As DataGridViewTextBoxColumn
    Friend WithEvents colRptClearedTime As DataGridViewTextBoxColumn
    Friend WithEvents colRptDuration As DataGridViewTextBoxColumn
    Friend WithEvents colRptSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colRptState As DataGridViewTextBoxColumn
    Friend WithEvents colRptAcknowledged As DataGridViewTextBoxColumn
    Friend WithEvents colRptTagName As DataGridViewTextBoxColumn
    Friend WithEvents colRptAlarmName As DataGridViewTextBoxColumn
    Friend WithEvents colRptMessage As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnExportPdf As Button
    Friend WithEvents btnPrint As Button

End Class
