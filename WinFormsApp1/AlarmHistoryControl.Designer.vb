<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmHistoryControl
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

    ' pnlKpiBar's tiles are built in code (see AlarmHistoryControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        btnClearHistory = New Button()
        btnDetails = New Button()
        btnExportCsv = New Button()
        btnExportPdf = New Button()
        pnlKpiBar = New Panel()
        pnlFilterToolbar = New Panel()
        lblSeverity = New Label()
        cboSeverity = New ComboBox()
        lblState = New Label()
        cboState = New ComboBox()
        lblTag = New Label()
        cboTag = New ComboBox()
        lblDateRange = New Label()
        cboDateRange = New ComboBox()
        dtpStartDate = New DateTimePicker()
        dtpEndDate = New DateTimePicker()
        btnApplyFilter = New Button()
        btnClearFilter = New Button()
        pnlSearchToolbar = New Panel()
        lblSearch = New Label()
        txtSearch = New TextBox()
        lblSearchField = New Label()
        cboSearchField = New ComboBox()
        chkCaseSensitive = New CheckBox()
        btnClearSearch = New Button()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        dgvHistory = New DataGridView()
        colRaisedTime = New DataGridViewTextBoxColumn()
        colClearedTime = New DataGridViewTextBoxColumn()
        colDuration = New DataGridViewTextBoxColumn()
        colSeverity = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colAlarm = New DataGridViewTextBoxColumn()
        colMessage = New DataGridViewTextBoxColumn()
        colState = New DataGridViewTextBoxColumn()
        colAcknowledged = New DataGridViewTextBoxColumn()
        colAcknowledgedBy = New DataGridViewTextBoxColumn()
        colAcknowledgedTime = New DataGridViewTextBoxColumn()
        pnlHeader.SuspendLayout()
        pnlFilterToolbar.SuspendLayout()
        pnlSearchToolbar.SuspendLayout()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(btnClearHistory)
        pnlHeader.Controls.Add(btnDetails)
        pnlHeader.Controls.Add(btnExportCsv)
        pnlHeader.Controls.Add(btnExportPdf)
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
        lblPageTitle.Tag = "AlmHistPageTitle"
        lblPageTitle.Text = "Alarm History"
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
        lblPageDescription.Tag = "AlmHistPageDescription"
        lblPageDescription.Text = "Every alarm occurrence, including cleared alarms. Newest first."
        '
        ' btnClearHistory
        '
        btnClearHistory.BackColor = AppColors.Danger
        btnClearHistory.Cursor = Cursors.Hand
        btnClearHistory.FlatStyle = FlatStyle.Flat
        btnClearHistory.Font = New Font("Segoe UI", 9.0F)
        btnClearHistory.ForeColor = Color.White
        btnClearHistory.Location = New Point(1471, 18)
        btnClearHistory.Name = "btnClearHistory"
        btnClearHistory.Size = New Size(120, 34)
        btnClearHistory.TabIndex = 2
        btnClearHistory.Tag = "AlmHistClearHistory"
        btnClearHistory.Text = "  Clear History"
        btnClearHistory.TextImageRelation = TextImageRelation.ImageBeforeText
        btnClearHistory.UseVisualStyleBackColor = False
        '
        ' btnDetails
        '
        btnDetails.BackColor = AppColors.Primary
        btnDetails.Cursor = Cursors.Hand
        btnDetails.FlatStyle = FlatStyle.Flat
        btnDetails.Font = New Font("Segoe UI", 9.0F)
        btnDetails.ForeColor = Color.White
        btnDetails.Location = New Point(1341, 18)
        btnDetails.Name = "btnDetails"
        btnDetails.Size = New Size(120, 34)
        btnDetails.TabIndex = 3
        btnDetails.Tag = "AlmHistDetails"
        btnDetails.Text = "  Alarm Details"
        btnDetails.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDetails.UseVisualStyleBackColor = False
        '
        ' btnExportCsv
        '
        btnExportCsv.BackColor = Color.Teal
        btnExportCsv.Cursor = Cursors.Hand
        btnExportCsv.FlatStyle = FlatStyle.Flat
        btnExportCsv.Font = New Font("Segoe UI", 9.0F)
        btnExportCsv.ForeColor = Color.White
        btnExportCsv.Location = New Point(1091, 18)
        btnExportCsv.Name = "btnExportCsv"
        btnExportCsv.Size = New Size(110, 34)
        btnExportCsv.TabIndex = 4
        btnExportCsv.Tag = "AlmHistExportCsv"
        btnExportCsv.Text = "  Export CSV"
        btnExportCsv.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExportCsv.UseVisualStyleBackColor = False
        '
        ' btnExportPdf
        '
        btnExportPdf.BackColor = Color.Teal
        btnExportPdf.Cursor = Cursors.Hand
        btnExportPdf.FlatStyle = FlatStyle.Flat
        btnExportPdf.Font = New Font("Segoe UI", 9.0F)
        btnExportPdf.ForeColor = Color.White
        btnExportPdf.Location = New Point(1211, 18)
        btnExportPdf.Name = "btnExportPdf"
        btnExportPdf.Size = New Size(110, 34)
        btnExportPdf.TabIndex = 5
        btnExportPdf.Tag = "AlmHistExportPdf"
        btnExportPdf.Text = "  Export PDF"
        btnExportPdf.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExportPdf.UseVisualStyleBackColor = False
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
        ' pnlFilterToolbar
        '
        pnlFilterToolbar.BackColor = Color.White
        pnlFilterToolbar.Controls.Add(lblSeverity)
        pnlFilterToolbar.Controls.Add(cboSeverity)
        pnlFilterToolbar.Controls.Add(lblState)
        pnlFilterToolbar.Controls.Add(cboState)
        pnlFilterToolbar.Controls.Add(lblTag)
        pnlFilterToolbar.Controls.Add(cboTag)
        pnlFilterToolbar.Controls.Add(lblDateRange)
        pnlFilterToolbar.Controls.Add(cboDateRange)
        pnlFilterToolbar.Controls.Add(dtpStartDate)
        pnlFilterToolbar.Controls.Add(dtpEndDate)
        pnlFilterToolbar.Controls.Add(btnApplyFilter)
        pnlFilterToolbar.Controls.Add(btnClearFilter)
        pnlFilterToolbar.Dock = DockStyle.Top
        pnlFilterToolbar.Location = New Point(0, 162)
        pnlFilterToolbar.Name = "pnlFilterToolbar"
        pnlFilterToolbar.Padding = New Padding(0, 0, 0, 1)
        pnlFilterToolbar.Size = New Size(1611, 54)
        pnlFilterToolbar.TabIndex = 2
        '
        ' lblSeverity
        '
        lblSeverity.AutoSize = True
        lblSeverity.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSeverity.ForeColor = Color.DimGray
        lblSeverity.Location = New Point(20, 17)
        lblSeverity.Name = "lblSeverity"
        lblSeverity.Size = New Size(55, 15)
        lblSeverity.TabIndex = 0
        lblSeverity.Tag = "AlmHistSeverityLabel"
        lblSeverity.Text = "Severity:"
        '
        ' cboSeverity
        '
        cboSeverity.DropDownStyle = ComboBoxStyle.DropDownList
        cboSeverity.Font = New Font("Segoe UI", 9.0F)
        cboSeverity.Location = New Point(80, 13)
        cboSeverity.Name = "cboSeverity"
        cboSeverity.Size = New Size(140, 23)
        cboSeverity.TabIndex = 1
        '
        ' lblState
        '
        lblState.AutoSize = True
        lblState.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblState.ForeColor = Color.DimGray
        lblState.Location = New Point(235, 17)
        lblState.Name = "lblState"
        lblState.Size = New Size(40, 15)
        lblState.TabIndex = 2
        lblState.Tag = "AlmHistStateLabel"
        lblState.Text = "State:"
        '
        ' cboState
        '
        cboState.DropDownStyle = ComboBoxStyle.DropDownList
        cboState.Font = New Font("Segoe UI", 9.0F)
        cboState.Location = New Point(280, 13)
        cboState.Name = "cboState"
        cboState.Size = New Size(110, 23)
        cboState.TabIndex = 3
        '
        ' lblTag
        '
        lblTag.AutoSize = True
        lblTag.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTag.ForeColor = Color.DimGray
        lblTag.Location = New Point(405, 17)
        lblTag.Name = "lblTag"
        lblTag.Size = New Size(32, 15)
        lblTag.TabIndex = 4
        lblTag.Tag = "AlmHistTagLabel"
        lblTag.Text = "Tag:"
        '
        ' cboTag
        '
        cboTag.DropDownStyle = ComboBoxStyle.DropDownList
        cboTag.Font = New Font("Segoe UI", 9.0F)
        cboTag.Location = New Point(440, 13)
        cboTag.Name = "cboTag"
        cboTag.Size = New Size(160, 23)
        cboTag.TabIndex = 5
        '
        ' lblDateRange
        '
        lblDateRange.AutoSize = True
        lblDateRange.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDateRange.ForeColor = Color.DimGray
        lblDateRange.Location = New Point(615, 17)
        lblDateRange.Name = "lblDateRange"
        lblDateRange.Size = New Size(80, 15)
        lblDateRange.TabIndex = 6
        lblDateRange.Tag = "AlmHistDateRangeLabel"
        lblDateRange.Text = "Date Range:"
        '
        ' cboDateRange
        '
        cboDateRange.DropDownStyle = ComboBoxStyle.DropDownList
        cboDateRange.Font = New Font("Segoe UI", 9.0F)
        cboDateRange.Location = New Point(700, 13)
        cboDateRange.Name = "cboDateRange"
        cboDateRange.Size = New Size(150, 23)
        cboDateRange.TabIndex = 7
        '
        ' dtpStartDate
        '
        dtpStartDate.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpStartDate.Font = New Font("Segoe UI", 8.0F)
        dtpStartDate.Format = DateTimePickerFormat.Custom
        dtpStartDate.Location = New Point(860, 13)
        dtpStartDate.Name = "dtpStartDate"
        dtpStartDate.Size = New Size(150, 22)
        dtpStartDate.TabIndex = 8
        '
        ' dtpEndDate
        '
        dtpEndDate.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpEndDate.Font = New Font("Segoe UI", 8.0F)
        dtpEndDate.Format = DateTimePickerFormat.Custom
        dtpEndDate.Location = New Point(1020, 13)
        dtpEndDate.Name = "dtpEndDate"
        dtpEndDate.Size = New Size(150, 22)
        dtpEndDate.TabIndex = 9
        '
        ' btnApplyFilter
        '
        btnApplyFilter.BackColor = AppColors.Primary
        btnApplyFilter.Cursor = Cursors.Hand
        btnApplyFilter.FlatStyle = FlatStyle.Flat
        btnApplyFilter.Font = New Font("Segoe UI", 9.0F)
        btnApplyFilter.ForeColor = Color.White
        btnApplyFilter.Location = New Point(1180, 12)
        btnApplyFilter.Name = "btnApplyFilter"
        btnApplyFilter.Size = New Size(110, 30)
        btnApplyFilter.TabIndex = 10
        btnApplyFilter.Tag = "AlmHistApplyFilter"
        btnApplyFilter.Text = "Apply Filter"
        btnApplyFilter.UseVisualStyleBackColor = False
        '
        ' btnClearFilter
        '
        btnClearFilter.BackColor = Color.Gray
        btnClearFilter.Cursor = Cursors.Hand
        btnClearFilter.FlatStyle = FlatStyle.Flat
        btnClearFilter.Font = New Font("Segoe UI", 9.0F)
        btnClearFilter.ForeColor = Color.White
        btnClearFilter.Location = New Point(1300, 12)
        btnClearFilter.Name = "btnClearFilter"
        btnClearFilter.Size = New Size(110, 30)
        btnClearFilter.TabIndex = 11
        btnClearFilter.Tag = "AlmHistClearFilter"
        btnClearFilter.Text = "Clear Filter"
        btnClearFilter.UseVisualStyleBackColor = False
        '
        ' pnlSearchToolbar
        '
        pnlSearchToolbar.BackColor = Color.White
        pnlSearchToolbar.Controls.Add(lblSearch)
        pnlSearchToolbar.Controls.Add(txtSearch)
        pnlSearchToolbar.Controls.Add(lblSearchField)
        pnlSearchToolbar.Controls.Add(cboSearchField)
        pnlSearchToolbar.Controls.Add(chkCaseSensitive)
        pnlSearchToolbar.Controls.Add(btnClearSearch)
        pnlSearchToolbar.Dock = DockStyle.Top
        pnlSearchToolbar.Location = New Point(0, 216)
        pnlSearchToolbar.Name = "pnlSearchToolbar"
        pnlSearchToolbar.Padding = New Padding(0, 0, 0, 1)
        pnlSearchToolbar.Size = New Size(1611, 54)
        pnlSearchToolbar.TabIndex = 3
        '
        ' lblSearch
        '
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSearch.ForeColor = Color.DimGray
        lblSearch.Location = New Point(20, 17)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(50, 15)
        lblSearch.TabIndex = 0
        lblSearch.Tag = "AlmHistSearchLabel"
        lblSearch.Text = "Search:"
        '
        ' txtSearch
        '
        txtSearch.Font = New Font("Segoe UI", 9.0F)
        txtSearch.Location = New Point(80, 14)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Type to search..."
        txtSearch.Size = New Size(280, 23)
        txtSearch.TabIndex = 1
        '
        ' lblSearchField
        '
        lblSearchField.AutoSize = True
        lblSearchField.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSearchField.ForeColor = Color.DimGray
        lblSearchField.Location = New Point(375, 17)
        lblSearchField.Name = "lblSearchField"
        lblSearchField.Size = New Size(38, 15)
        lblSearchField.TabIndex = 2
        lblSearchField.Tag = "AlmHistSearchFieldLabel"
        lblSearchField.Text = "Field:"
        '
        ' cboSearchField
        '
        cboSearchField.DropDownStyle = ComboBoxStyle.DropDownList
        cboSearchField.Font = New Font("Segoe UI", 9.0F)
        cboSearchField.Location = New Point(415, 13)
        cboSearchField.Name = "cboSearchField"
        cboSearchField.Size = New Size(140, 23)
        cboSearchField.TabIndex = 3
        '
        ' chkCaseSensitive
        '
        chkCaseSensitive.AutoSize = True
        chkCaseSensitive.Font = New Font("Segoe UI", 9.0F)
        chkCaseSensitive.Location = New Point(575, 16)
        chkCaseSensitive.Name = "chkCaseSensitive"
        chkCaseSensitive.Size = New Size(107, 19)
        chkCaseSensitive.TabIndex = 4
        chkCaseSensitive.Tag = "AlmHistCaseSensitive"
        chkCaseSensitive.Text = "Case Sensitive"
        chkCaseSensitive.UseVisualStyleBackColor = True
        '
        ' btnClearSearch
        '
        btnClearSearch.BackColor = Color.Gray
        btnClearSearch.Cursor = Cursors.Hand
        btnClearSearch.FlatStyle = FlatStyle.Flat
        btnClearSearch.Font = New Font("Segoe UI", 9.0F)
        btnClearSearch.ForeColor = Color.White
        btnClearSearch.Location = New Point(700, 12)
        btnClearSearch.Name = "btnClearSearch"
        btnClearSearch.Size = New Size(110, 30)
        btnClearSearch.TabIndex = 5
        btnClearSearch.Tag = "AlmHistClearSearch"
        btnClearSearch.Text = "Clear Search"
        btnClearSearch.UseVisualStyleBackColor = False
        '
        ' pnlContentWrapper
        '
        pnlContentWrapper.BackColor = Color.FromArgb(214, 230, 250)
        pnlContentWrapper.Controls.Add(pnlGridCard)
        pnlContentWrapper.Dock = DockStyle.Fill
        pnlContentWrapper.Location = New Point(0, 270)
        pnlContentWrapper.Name = "pnlContentWrapper"
        pnlContentWrapper.Padding = New Padding(20, 16, 20, 16)
        pnlContentWrapper.Size = New Size(1611, 600)
        pnlContentWrapper.TabIndex = 4
        '
        ' pnlGridCard
        '
        pnlGridCard.BackColor = Color.White
        pnlGridCard.BorderStyle = BorderStyle.FixedSingle
        pnlGridCard.Controls.Add(dgvHistory)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 16)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(1)
        pnlGridCard.Size = New Size(1571, 568)
        pnlGridCard.TabIndex = 0
        '
        ' dgvHistory
        '
        dgvHistory.AllowUserToAddRows = False
        dgvHistory.AllowUserToDeleteRows = False
        dgvHistory.AllowUserToResizeRows = False
        dgvHistory.AutoGenerateColumns = False
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvHistory.BackgroundColor = Color.White
        dgvHistory.BorderStyle = BorderStyle.None
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvHistory.Columns.AddRange(New DataGridViewColumn() {colRaisedTime, colClearedTime, colDuration, colSeverity, colTag, colAlarm, colMessage, colState, colAcknowledged, colAcknowledgedBy, colAcknowledgedTime})
        dgvHistory.Dock = DockStyle.Fill
        dgvHistory.Location = New Point(1, 1)
        dgvHistory.MultiSelect = False
        dgvHistory.Name = "dgvHistory"
        dgvHistory.ReadOnly = True
        dgvHistory.RowHeadersWidth = 30
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistory.Size = New Size(1569, 566)
        dgvHistory.TabIndex = 0
        '
        ' colRaisedTime
        '
        colRaisedTime.Tag = "AlmHistColRaisedTime"
        colRaisedTime.HeaderText = "Raised Time"
        colRaisedTime.Name = "colRaisedTime"
        colRaisedTime.ReadOnly = True
        '
        ' colClearedTime
        '
        colClearedTime.Tag = "AlmHistColClearedTime"
        colClearedTime.HeaderText = "Cleared Time"
        colClearedTime.Name = "colClearedTime"
        colClearedTime.ReadOnly = True
        '
        ' colDuration
        '
        colDuration.Tag = "AlmHistColDuration"
        colDuration.HeaderText = "Duration"
        colDuration.Name = "colDuration"
        colDuration.ReadOnly = True
        '
        ' colSeverity
        '
        colSeverity.Tag = "AlmHistColSeverity"
        colSeverity.HeaderText = "Severity"
        colSeverity.Name = "colSeverity"
        colSeverity.ReadOnly = True
        '
        ' colTag
        '
        colTag.Tag = "AlmHistColTag"
        colTag.HeaderText = "Tag"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        '
        ' colAlarm
        '
        colAlarm.Tag = "AlmHistColAlarm"
        colAlarm.HeaderText = "Alarm"
        colAlarm.Name = "colAlarm"
        colAlarm.ReadOnly = True
        '
        ' colMessage
        '
        colMessage.Tag = "AlmHistColMessage"
        colMessage.HeaderText = "Message"
        colMessage.Name = "colMessage"
        colMessage.ReadOnly = True
        '
        ' colState
        '
        colState.Tag = "AlmHistColState"
        colState.HeaderText = "State"
        colState.Name = "colState"
        colState.ReadOnly = True
        '
        ' colAcknowledged
        '
        colAcknowledged.Tag = "AlmHistColAcknowledged"
        colAcknowledged.HeaderText = "Acknowledged"
        colAcknowledged.Name = "colAcknowledged"
        colAcknowledged.ReadOnly = True
        '
        ' colAcknowledgedBy
        '
        colAcknowledgedBy.Tag = "AlmHistColAcknowledgedBy"
        colAcknowledgedBy.HeaderText = "Acknowledged By"
        colAcknowledgedBy.Name = "colAcknowledgedBy"
        colAcknowledgedBy.ReadOnly = True
        '
        ' colAcknowledgedTime
        '
        colAcknowledgedTime.Tag = "AlmHistColAcknowledgedTime"
        colAcknowledgedTime.HeaderText = "Acknowledged Time"
        colAcknowledgedTime.Name = "colAcknowledgedTime"
        colAcknowledgedTime.ReadOnly = True
        '
        ' AlarmHistoryControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(pnlSearchToolbar)
        Controls.Add(pnlFilterToolbar)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "AlarmHistoryControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFilterToolbar.ResumeLayout(False)
        pnlFilterToolbar.PerformLayout()
        pnlSearchToolbar.ResumeLayout(False)
        pnlSearchToolbar.PerformLayout()
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents btnClearHistory As Button
    Friend WithEvents btnDetails As Button
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents btnExportPdf As Button
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlFilterToolbar As Panel
    Friend WithEvents lblSeverity As Label
    Friend WithEvents cboSeverity As ComboBox
    Friend WithEvents lblState As Label
    Friend WithEvents cboState As ComboBox
    Friend WithEvents lblTag As Label
    Friend WithEvents cboTag As ComboBox
    Friend WithEvents lblDateRange As Label
    Friend WithEvents cboDateRange As ComboBox
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents btnApplyFilter As Button
    Friend WithEvents btnClearFilter As Button
    Friend WithEvents pnlSearchToolbar As Panel
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearchField As Label
    Friend WithEvents cboSearchField As ComboBox
    Friend WithEvents chkCaseSensitive As CheckBox
    Friend WithEvents btnClearSearch As Button
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvHistory As DataGridView
    Friend WithEvents colRaisedTime As DataGridViewTextBoxColumn
    Friend WithEvents colClearedTime As DataGridViewTextBoxColumn
    Friend WithEvents colDuration As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colAlarm As DataGridViewTextBoxColumn
    Friend WithEvents colMessage As DataGridViewTextBoxColumn
    Friend WithEvents colState As DataGridViewTextBoxColumn
    Friend WithEvents colAcknowledged As DataGridViewTextBoxColumn
    Friend WithEvents colAcknowledgedBy As DataGridViewTextBoxColumn
    Friend WithEvents colAcknowledgedTime As DataGridViewTextBoxColumn

End Class
