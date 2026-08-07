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
        pnlStatsCards = New Panel()
        lblTotalCaption = New Label()
        lblTotalValue = New Label()
        lblActiveCaption = New Label()
        lblActiveValue = New Label()
        lblClearedCaption = New Label()
        lblClearedValue = New Label()
        lblAcknowledgedCaption = New Label()
        lblAcknowledgedValue = New Label()
        lblCriticalCaption = New Label()
        lblCriticalValue = New Label()
        lblWarningCaption = New Label()
        lblWarningValue = New Label()
        lblInformationCaption = New Label()
        lblInformationValue = New Label()
        lblAvgDurationCaption = New Label()
        lblAvgDurationValue = New Label()
        lblLongestDurationCaption = New Label()
        lblLongestDurationValue = New Label()
        grpTopAlarms = New GroupBox()
        dgvTopAlarms = New DataGridView()
        colTopAlarmName = New DataGridViewTextBoxColumn()
        colTopAlarmCount = New DataGridViewTextBoxColumn()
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
        pnlStatsCards.SuspendLayout()
        grpTopAlarms.SuspendLayout()
        CType(dgvTopAlarms, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAlarmTable, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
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
        pnlToolbar.BackColor = Color.WhiteSmoke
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
        btnGenerateReport.Font = New Font("Segoe UI", 9.0F)
        btnGenerateReport.Location = New Point(710, 12)
        btnGenerateReport.Name = "btnGenerateReport"
        btnGenerateReport.Size = New Size(140, 30)
        btnGenerateReport.TabIndex = 6
        btnGenerateReport.Tag = "AlmRptGenerateReport"
        btnGenerateReport.Text = "Generate Report"
        btnGenerateReport.UseVisualStyleBackColor = True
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
        ' pnlStatsCards
        '
        pnlStatsCards.BackColor = Color.White
        pnlStatsCards.Controls.Add(lblTotalCaption)
        pnlStatsCards.Controls.Add(lblTotalValue)
        pnlStatsCards.Controls.Add(lblActiveCaption)
        pnlStatsCards.Controls.Add(lblActiveValue)
        pnlStatsCards.Controls.Add(lblClearedCaption)
        pnlStatsCards.Controls.Add(lblClearedValue)
        pnlStatsCards.Controls.Add(lblAcknowledgedCaption)
        pnlStatsCards.Controls.Add(lblAcknowledgedValue)
        pnlStatsCards.Controls.Add(lblCriticalCaption)
        pnlStatsCards.Controls.Add(lblCriticalValue)
        pnlStatsCards.Controls.Add(lblWarningCaption)
        pnlStatsCards.Controls.Add(lblWarningValue)
        pnlStatsCards.Controls.Add(lblInformationCaption)
        pnlStatsCards.Controls.Add(lblInformationValue)
        pnlStatsCards.Controls.Add(lblAvgDurationCaption)
        pnlStatsCards.Controls.Add(lblAvgDurationValue)
        pnlStatsCards.Controls.Add(lblLongestDurationCaption)
        pnlStatsCards.Controls.Add(lblLongestDurationValue)
        pnlStatsCards.Dock = DockStyle.Top
        pnlStatsCards.Location = New Point(0, 184)
        pnlStatsCards.Name = "pnlStatsCards"
        pnlStatsCards.Size = New Size(1611, 130)
        pnlStatsCards.TabIndex = 3
        '
        ' lblTotalCaption
        '
        lblTotalCaption.AutoSize = True
        lblTotalCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotalCaption.ForeColor = Color.DimGray
        lblTotalCaption.Location = New Point(20, 15)
        lblTotalCaption.Name = "lblTotalCaption"
        lblTotalCaption.Size = New Size(80, 15)
        lblTotalCaption.TabIndex = 0
        lblTotalCaption.Tag = "AlmRptTotal"
        lblTotalCaption.Text = "Total Alarms"
        '
        ' lblTotalValue
        '
        lblTotalValue.AutoSize = True
        lblTotalValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTotalValue.Location = New Point(20, 33)
        lblTotalValue.Name = "lblTotalValue"
        lblTotalValue.Size = New Size(24, 25)
        lblTotalValue.TabIndex = 1
        lblTotalValue.Text = "0"
        '
        ' lblActiveCaption
        '
        lblActiveCaption.AutoSize = True
        lblActiveCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblActiveCaption.ForeColor = Color.DimGray
        lblActiveCaption.Location = New Point(250, 15)
        lblActiveCaption.Name = "lblActiveCaption"
        lblActiveCaption.Size = New Size(43, 15)
        lblActiveCaption.TabIndex = 2
        lblActiveCaption.Tag = "AlmRptActive"
        lblActiveCaption.Text = "Active"
        '
        ' lblActiveValue
        '
        lblActiveValue.AutoSize = True
        lblActiveValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblActiveValue.ForeColor = Color.Firebrick
        lblActiveValue.Location = New Point(250, 33)
        lblActiveValue.Name = "lblActiveValue"
        lblActiveValue.Size = New Size(24, 25)
        lblActiveValue.TabIndex = 3
        lblActiveValue.Text = "0"
        '
        ' lblClearedCaption
        '
        lblClearedCaption.AutoSize = True
        lblClearedCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblClearedCaption.ForeColor = Color.DimGray
        lblClearedCaption.Location = New Point(480, 15)
        lblClearedCaption.Name = "lblClearedCaption"
        lblClearedCaption.Size = New Size(51, 15)
        lblClearedCaption.TabIndex = 4
        lblClearedCaption.Tag = "AlmRptCleared"
        lblClearedCaption.Text = "Cleared"
        '
        ' lblClearedValue
        '
        lblClearedValue.AutoSize = True
        lblClearedValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblClearedValue.ForeColor = Color.SeaGreen
        lblClearedValue.Location = New Point(480, 33)
        lblClearedValue.Name = "lblClearedValue"
        lblClearedValue.Size = New Size(24, 25)
        lblClearedValue.TabIndex = 5
        lblClearedValue.Text = "0"
        '
        ' lblAcknowledgedCaption
        '
        lblAcknowledgedCaption.AutoSize = True
        lblAcknowledgedCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAcknowledgedCaption.ForeColor = Color.DimGray
        lblAcknowledgedCaption.Location = New Point(710, 15)
        lblAcknowledgedCaption.Name = "lblAcknowledgedCaption"
        lblAcknowledgedCaption.Size = New Size(93, 15)
        lblAcknowledgedCaption.TabIndex = 6
        lblAcknowledgedCaption.Tag = "AlmRptAcknowledged"
        lblAcknowledgedCaption.Text = "Acknowledged"
        '
        ' lblAcknowledgedValue
        '
        lblAcknowledgedValue.AutoSize = True
        lblAcknowledgedValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblAcknowledgedValue.Location = New Point(710, 33)
        lblAcknowledgedValue.Name = "lblAcknowledgedValue"
        lblAcknowledgedValue.Size = New Size(24, 25)
        lblAcknowledgedValue.TabIndex = 7
        lblAcknowledgedValue.Text = "0"
        '
        ' lblCriticalCaption
        '
        lblCriticalCaption.AutoSize = True
        lblCriticalCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCriticalCaption.ForeColor = Color.DimGray
        lblCriticalCaption.Location = New Point(940, 15)
        lblCriticalCaption.Name = "lblCriticalCaption"
        lblCriticalCaption.Size = New Size(45, 15)
        lblCriticalCaption.TabIndex = 8
        lblCriticalCaption.Tag = "AlmRptCritical"
        lblCriticalCaption.Text = "Critical"
        '
        ' lblCriticalValue
        '
        lblCriticalValue.AutoSize = True
        lblCriticalValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblCriticalValue.ForeColor = Color.Firebrick
        lblCriticalValue.Location = New Point(940, 33)
        lblCriticalValue.Name = "lblCriticalValue"
        lblCriticalValue.Size = New Size(24, 25)
        lblCriticalValue.TabIndex = 9
        lblCriticalValue.Text = "0"
        '
        ' lblWarningCaption
        '
        lblWarningCaption.AutoSize = True
        lblWarningCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblWarningCaption.ForeColor = Color.DimGray
        lblWarningCaption.Location = New Point(20, 70)
        lblWarningCaption.Name = "lblWarningCaption"
        lblWarningCaption.Size = New Size(56, 15)
        lblWarningCaption.TabIndex = 10
        lblWarningCaption.Tag = "AlmRptWarning"
        lblWarningCaption.Text = "Warning"
        '
        ' lblWarningValue
        '
        lblWarningValue.AutoSize = True
        lblWarningValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblWarningValue.ForeColor = Color.DarkOrange
        lblWarningValue.Location = New Point(20, 88)
        lblWarningValue.Name = "lblWarningValue"
        lblWarningValue.Size = New Size(24, 25)
        lblWarningValue.TabIndex = 11
        lblWarningValue.Text = "0"
        '
        ' lblInformationCaption
        '
        lblInformationCaption.AutoSize = True
        lblInformationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblInformationCaption.ForeColor = Color.DimGray
        lblInformationCaption.Location = New Point(250, 70)
        lblInformationCaption.Name = "lblInformationCaption"
        lblInformationCaption.Size = New Size(72, 15)
        lblInformationCaption.TabIndex = 12
        lblInformationCaption.Tag = "AlmRptInformation"
        lblInformationCaption.Text = "Information"
        '
        ' lblInformationValue
        '
        lblInformationValue.AutoSize = True
        lblInformationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblInformationValue.ForeColor = Color.DimGray
        lblInformationValue.Location = New Point(250, 88)
        lblInformationValue.Name = "lblInformationValue"
        lblInformationValue.Size = New Size(24, 25)
        lblInformationValue.TabIndex = 13
        lblInformationValue.Text = "0"
        '
        ' lblAvgDurationCaption
        '
        lblAvgDurationCaption.AutoSize = True
        lblAvgDurationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAvgDurationCaption.ForeColor = Color.DimGray
        lblAvgDurationCaption.Location = New Point(480, 70)
        lblAvgDurationCaption.Name = "lblAvgDurationCaption"
        lblAvgDurationCaption.Size = New Size(101, 15)
        lblAvgDurationCaption.TabIndex = 14
        lblAvgDurationCaption.Tag = "AlmRptAvgDuration"
        lblAvgDurationCaption.Text = "Average Duration"
        '
        ' lblAvgDurationValue
        '
        lblAvgDurationValue.AutoSize = True
        lblAvgDurationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblAvgDurationValue.Location = New Point(480, 88)
        lblAvgDurationValue.Name = "lblAvgDurationValue"
        lblAvgDurationValue.Size = New Size(37, 25)
        lblAvgDurationValue.TabIndex = 15
        lblAvgDurationValue.Text = "N/A"
        '
        ' lblLongestDurationCaption
        '
        lblLongestDurationCaption.AutoSize = True
        lblLongestDurationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblLongestDurationCaption.ForeColor = Color.DimGray
        lblLongestDurationCaption.Location = New Point(710, 70)
        lblLongestDurationCaption.Name = "lblLongestDurationCaption"
        lblLongestDurationCaption.Size = New Size(97, 15)
        lblLongestDurationCaption.TabIndex = 16
        lblLongestDurationCaption.Tag = "AlmRptLongestDuration"
        lblLongestDurationCaption.Text = "Longest Duration"
        '
        ' lblLongestDurationValue
        '
        lblLongestDurationValue.AutoSize = True
        lblLongestDurationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblLongestDurationValue.Location = New Point(710, 88)
        lblLongestDurationValue.Name = "lblLongestDurationValue"
        lblLongestDurationValue.Size = New Size(37, 25)
        lblLongestDurationValue.TabIndex = 17
        lblLongestDurationValue.Text = "N/A"
        '
        ' grpTopAlarms
        '
        grpTopAlarms.Controls.Add(dgvTopAlarms)
        grpTopAlarms.Dock = DockStyle.Top
        grpTopAlarms.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpTopAlarms.Location = New Point(0, 314)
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
        ' dgvAlarmTable
        '
        dgvAlarmTable.AllowUserToAddRows = False
        dgvAlarmTable.AllowUserToDeleteRows = False
        dgvAlarmTable.AutoGenerateColumns = False
        dgvAlarmTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarmTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAlarmTable.Columns.AddRange(New DataGridViewColumn() {colRptRaisedTime, colRptClearedTime, colRptDuration, colRptSeverity, colRptState, colRptAcknowledged, colRptTagName, colRptAlarmName, colRptMessage})
        dgvAlarmTable.Dock = DockStyle.Fill
        dgvAlarmTable.Location = New Point(0, 494)
        dgvAlarmTable.MultiSelect = False
        dgvAlarmTable.Name = "dgvAlarmTable"
        dgvAlarmTable.ReadOnly = True
        dgvAlarmTable.RowHeadersWidth = 30
        dgvAlarmTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarmTable.Size = New Size(1611, 316)
        dgvAlarmTable.TabIndex = 5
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
        pnlBottom.BackColor = Color.WhiteSmoke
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
        btnExportPdf.Font = New Font("Segoe UI", 9.0F)
        btnExportPdf.Location = New Point(20, 13)
        btnExportPdf.Name = "btnExportPdf"
        btnExportPdf.Size = New Size(140, 34)
        btnExportPdf.TabIndex = 0
        btnExportPdf.Tag = "AlmRptExportPdf"
        btnExportPdf.Text = "Export PDF"
        btnExportPdf.UseVisualStyleBackColor = True
        '
        ' btnPrint
        '
        btnPrint.Font = New Font("Segoe UI", 9.0F)
        btnPrint.Location = New Point(170, 13)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(110, 34)
        btnPrint.TabIndex = 1
        btnPrint.Tag = "AlmRptPrint"
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        '
        ' AlarmReportControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(dgvAlarmTable)
        Controls.Add(grpTopAlarms)
        Controls.Add(pnlStatsCards)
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
        pnlStatsCards.ResumeLayout(False)
        pnlStatsCards.PerformLayout()
        grpTopAlarms.ResumeLayout(False)
        CType(dgvTopAlarms, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents pnlStatsCards As Panel
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents lblActiveCaption As Label
    Friend WithEvents lblActiveValue As Label
    Friend WithEvents lblClearedCaption As Label
    Friend WithEvents lblClearedValue As Label
    Friend WithEvents lblAcknowledgedCaption As Label
    Friend WithEvents lblAcknowledgedValue As Label
    Friend WithEvents lblCriticalCaption As Label
    Friend WithEvents lblCriticalValue As Label
    Friend WithEvents lblWarningCaption As Label
    Friend WithEvents lblWarningValue As Label
    Friend WithEvents lblInformationCaption As Label
    Friend WithEvents lblInformationValue As Label
    Friend WithEvents lblAvgDurationCaption As Label
    Friend WithEvents lblAvgDurationValue As Label
    Friend WithEvents lblLongestDurationCaption As Label
    Friend WithEvents lblLongestDurationValue As Label
    Friend WithEvents grpTopAlarms As GroupBox
    Friend WithEvents dgvTopAlarms As DataGridView
    Friend WithEvents colTopAlarmName As DataGridViewTextBoxColumn
    Friend WithEvents colTopAlarmCount As DataGridViewTextBoxColumn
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
