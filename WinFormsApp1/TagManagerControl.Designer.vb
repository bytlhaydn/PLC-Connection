<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TagManagerControl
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

    ' pnlKpiBar's tiles are built in code (see TagManagerControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for
    ' Alarms/Logs/Dashboard/Diagnostics's own KPI rows this session.
    '
    ' Tag Manager TIA Integration Task: cmsImport is deliberately
    ' constructed as New ContextMenuStrip() rather than New
    ' ContextMenuStrip(components) - components (above) is declared but
    ' never actually instantiated anywhere in this partial class, and
    ' passing that Nothing reference into ContextMenuStrip's IContainer
    ' constructor overload crashed Form1's entire construction (verified
    ' empirically). A plain parameterless New() is exactly what every
    ' other hand-added control in this file already uses.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlToolbar = New Panel()
        lblSearchIcon = New Label()
        txtSearch = New TextBox()
        btnRefresh = New Button()
        btnValidate = New Button()
        btnDuplicates = New Button()
        btnAddressAnalysis = New Button()
        pnlFilters = New Panel()
        lblFilterGroup = New Label()
        cmbFilterGroup = New ComboBox()
        lblFilterDataType = New Label()
        cmbFilterDataType = New ComboBox()
        lblFilterStatus = New Label()
        cmbFilterStatus = New ComboBox()
        lblFilterRuntimeStatus = New Label()
        cmbFilterRuntimeStatus = New ComboBox()
        pnlContentWrapper = New Panel()
        pnlGridCard = New Panel()
        dgvTags = New DataGridView()
        colTagName = New DataGridViewTextBoxColumn()
        colTagAddress = New DataGridViewTextBoxColumn()
        colTagDataType = New DataGridViewTextBoxColumn()
        colTagGroup = New DataGridViewTextBoxColumn()
        colTagDescription = New DataGridViewTextBoxColumn()
        colTagStatus = New DataGridViewTextBoxColumn()
        colTagAssignedPlc = New DataGridViewTextBoxColumn()
        colTagRuntimeStatus = New DataGridViewTextBoxColumn()
        pnlButtons = New Panel()
        btnAddTag = New Button()
        btnEditTag = New Button()
        btnDeleteTag = New Button()
        btnEnableTag = New Button()
        btnDisableTag = New Button()
        btnImportTags = New Button()
        btnExportTags = New Button()
        btnAssignPlc = New Button()
        btnAssignAddress = New Button()
        btnDeleteAllTags = New Button()
        cmsImport = New ContextMenuStrip()
        tsmiImportCsv = New ToolStripMenuItem()
        tsmiImportTia = New ToolStripMenuItem()
        cmsImport.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlToolbar.SuspendLayout()
        pnlFilters.SuspendLayout()
        pnlContentWrapper.SuspendLayout()
        pnlGridCard.SuspendLayout()
        CType(dgvTags, ComponentModel.ISupportInitialize).BeginInit()
        pnlButtons.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(214, 230, 250)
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
        lblPageTitle.Size = New Size(139, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "TagMgrPageTitle"
        lblPageTitle.Text = "Tag Manager"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(240, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "TagMgrPageDesc"
        lblPageDescription.Text = "Manage PLC Tags used by the application."
        '
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 70)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Padding = New Padding(20, 8, 20, 12)
        pnlKpiBar.Size = New Size(1611, 92)
        pnlKpiBar.TabIndex = 1
        '
        ' pnlToolbar
        '
        pnlToolbar.BackColor = Color.White
        pnlToolbar.Controls.Add(lblSearchIcon)
        pnlToolbar.Controls.Add(txtSearch)
        pnlToolbar.Controls.Add(btnRefresh)
        pnlToolbar.Controls.Add(btnValidate)
        pnlToolbar.Controls.Add(btnDuplicates)
        pnlToolbar.Controls.Add(btnAddressAnalysis)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 162)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Padding = New Padding(0, 0, 0, 1)
        pnlToolbar.Size = New Size(1611, 56)
        pnlToolbar.TabIndex = 2
        '
        ' lblSearchIcon
        '
        lblSearchIcon.AutoSize = True
        lblSearchIcon.Font = New Font("Segoe UI", 11.0F)
        lblSearchIcon.ForeColor = Color.Gray
        lblSearchIcon.Location = New Point(20, 15)
        lblSearchIcon.Name = "lblSearchIcon"
        lblSearchIcon.Size = New Size(22, 25)
        lblSearchIcon.TabIndex = 0
        lblSearchIcon.Text = "🔍"
        '
        ' txtSearch
        '
        txtSearch.Font = New Font("Segoe UI", 9.5F)
        txtSearch.Location = New Point(48, 14)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(300, 25)
        txtSearch.TabIndex = 1
        '
        ' btnRefresh
        '
        btnRefresh.BackColor = AppColors.Primary
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI", 9.0F)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(364, 12)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(100, 30)
        btnRefresh.TabIndex = 2
        btnRefresh.Tag = "TagMgrBtnRefresh"
        btnRefresh.Text = "  Refresh"
        btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRefresh.UseVisualStyleBackColor = False
        '
        ' btnValidate
        '
        btnValidate.BackColor = Color.SeaGreen
        btnValidate.Cursor = Cursors.Hand
        btnValidate.FlatStyle = FlatStyle.Flat
        btnValidate.Font = New Font("Segoe UI", 9.0F)
        btnValidate.ForeColor = Color.White
        btnValidate.Location = New Point(474, 12)
        btnValidate.Name = "btnValidate"
        btnValidate.Size = New Size(100, 30)
        btnValidate.TabIndex = 3
        btnValidate.Tag = "TagMgrBtnValidate"
        btnValidate.Text = "  Validate"
        btnValidate.TextImageRelation = TextImageRelation.ImageBeforeText
        btnValidate.UseVisualStyleBackColor = False
        '
        ' btnDuplicates
        '
        btnDuplicates.BackColor = Color.FromArgb(230, 126, 34)
        btnDuplicates.Cursor = Cursors.Hand
        btnDuplicates.FlatStyle = FlatStyle.Flat
        btnDuplicates.Font = New Font("Segoe UI", 9.0F)
        btnDuplicates.ForeColor = Color.White
        btnDuplicates.Location = New Point(584, 12)
        btnDuplicates.Name = "btnDuplicates"
        btnDuplicates.Size = New Size(110, 30)
        btnDuplicates.TabIndex = 4
        btnDuplicates.Tag = "TagMgrBtnDuplicates"
        btnDuplicates.Text = "  Duplicates"
        btnDuplicates.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDuplicates.UseVisualStyleBackColor = False
        '
        ' btnAddressAnalysis
        '
        btnAddressAnalysis.BackColor = Color.SlateBlue
        btnAddressAnalysis.Cursor = Cursors.Hand
        btnAddressAnalysis.FlatStyle = FlatStyle.Flat
        btnAddressAnalysis.Font = New Font("Segoe UI", 9.0F)
        btnAddressAnalysis.ForeColor = Color.White
        btnAddressAnalysis.Location = New Point(704, 12)
        btnAddressAnalysis.Name = "btnAddressAnalysis"
        btnAddressAnalysis.Size = New Size(150, 30)
        btnAddressAnalysis.TabIndex = 5
        btnAddressAnalysis.Tag = "TagMgrBtnAddrAnalysis"
        btnAddressAnalysis.Text = "  Address Analysis"
        btnAddressAnalysis.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAddressAnalysis.UseVisualStyleBackColor = False
        '
        ' pnlFilters
        '
        pnlFilters.BackColor = Color.White
        pnlFilters.Controls.Add(lblFilterGroup)
        pnlFilters.Controls.Add(cmbFilterGroup)
        pnlFilters.Controls.Add(lblFilterDataType)
        pnlFilters.Controls.Add(cmbFilterDataType)
        pnlFilters.Controls.Add(lblFilterStatus)
        pnlFilters.Controls.Add(cmbFilterStatus)
        pnlFilters.Controls.Add(lblFilterRuntimeStatus)
        pnlFilters.Controls.Add(cmbFilterRuntimeStatus)
        pnlFilters.Dock = DockStyle.Top
        pnlFilters.Location = New Point(0, 218)
        pnlFilters.Name = "pnlFilters"
        pnlFilters.Padding = New Padding(0, 0, 0, 1)
        pnlFilters.Size = New Size(1611, 46)
        pnlFilters.TabIndex = 3
        '
        ' lblFilterGroup
        '
        lblFilterGroup.AutoSize = True
        lblFilterGroup.Font = New Font("Segoe UI", 9.0F)
        lblFilterGroup.ForeColor = Color.Gray
        lblFilterGroup.Location = New Point(20, 15)
        lblFilterGroup.Name = "lblFilterGroup"
        lblFilterGroup.Size = New Size(45, 15)
        lblFilterGroup.TabIndex = 0
        lblFilterGroup.Tag = "TagMgrLblFilterGroup"
        lblFilterGroup.Text = "Group:"
        '
        ' cmbFilterGroup
        '
        cmbFilterGroup.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterGroup.Font = New Font("Segoe UI", 9.0F)
        cmbFilterGroup.FormattingEnabled = True
        cmbFilterGroup.Location = New Point(70, 12)
        cmbFilterGroup.Name = "cmbFilterGroup"
        cmbFilterGroup.Size = New Size(160, 23)
        cmbFilterGroup.TabIndex = 1
        '
        ' lblFilterDataType
        '
        lblFilterDataType.AutoSize = True
        lblFilterDataType.Font = New Font("Segoe UI", 9.0F)
        lblFilterDataType.ForeColor = Color.Gray
        lblFilterDataType.Location = New Point(260, 15)
        lblFilterDataType.Name = "lblFilterDataType"
        lblFilterDataType.Size = New Size(66, 15)
        lblFilterDataType.TabIndex = 2
        lblFilterDataType.Tag = "TagMgrLblFilterDataType"
        lblFilterDataType.Text = "Data Type:"
        '
        ' cmbFilterDataType
        '
        cmbFilterDataType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterDataType.Font = New Font("Segoe UI", 9.0F)
        cmbFilterDataType.FormattingEnabled = True
        cmbFilterDataType.Location = New Point(330, 12)
        cmbFilterDataType.Name = "cmbFilterDataType"
        cmbFilterDataType.Size = New Size(160, 23)
        cmbFilterDataType.TabIndex = 3
        '
        ' lblFilterStatus
        '
        lblFilterStatus.AutoSize = True
        lblFilterStatus.Font = New Font("Segoe UI", 9.0F)
        lblFilterStatus.ForeColor = Color.Gray
        lblFilterStatus.Location = New Point(520, 15)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(47, 15)
        lblFilterStatus.TabIndex = 4
        lblFilterStatus.Tag = "TagMgrLblFilterStatus"
        lblFilterStatus.Text = "Status:"
        '
        ' cmbFilterStatus
        '
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterStatus.Font = New Font("Segoe UI", 9.0F)
        cmbFilterStatus.FormattingEnabled = True
        cmbFilterStatus.Location = New Point(575, 12)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(160, 23)
        cmbFilterStatus.TabIndex = 5
        '
        ' lblFilterRuntimeStatus
        '
        lblFilterRuntimeStatus.AutoSize = True
        lblFilterRuntimeStatus.Font = New Font("Segoe UI", 9.0F)
        lblFilterRuntimeStatus.ForeColor = Color.Gray
        lblFilterRuntimeStatus.Location = New Point(765, 15)
        lblFilterRuntimeStatus.Name = "lblFilterRuntimeStatus"
        lblFilterRuntimeStatus.Size = New Size(97, 15)
        lblFilterRuntimeStatus.TabIndex = 6
        lblFilterRuntimeStatus.Tag = "TagMgrLblFilterRuntimeStatus"
        lblFilterRuntimeStatus.Text = "Runtime Status:"
        '
        ' cmbFilterRuntimeStatus
        '
        cmbFilterRuntimeStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterRuntimeStatus.Font = New Font("Segoe UI", 9.0F)
        cmbFilterRuntimeStatus.FormattingEnabled = True
        cmbFilterRuntimeStatus.Location = New Point(865, 12)
        cmbFilterRuntimeStatus.Name = "cmbFilterRuntimeStatus"
        cmbFilterRuntimeStatus.Size = New Size(160, 23)
        cmbFilterRuntimeStatus.TabIndex = 7
        '
        ' pnlContentWrapper
        '
        pnlContentWrapper.BackColor = Color.FromArgb(214, 230, 250)
        pnlContentWrapper.Controls.Add(pnlGridCard)
        pnlContentWrapper.Dock = DockStyle.Fill
        pnlContentWrapper.Location = New Point(0, 264)
        pnlContentWrapper.Name = "pnlContentWrapper"
        pnlContentWrapper.Padding = New Padding(20, 16, 20, 16)
        pnlContentWrapper.Size = New Size(1611, 576)
        pnlContentWrapper.TabIndex = 4
        '
        ' pnlGridCard
        '
        pnlGridCard.BackColor = Color.White
        pnlGridCard.BorderStyle = BorderStyle.FixedSingle
        pnlGridCard.Controls.Add(dgvTags)
        pnlGridCard.Dock = DockStyle.Fill
        pnlGridCard.Location = New Point(20, 16)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Padding = New Padding(1)
        pnlGridCard.Size = New Size(1571, 544)
        pnlGridCard.TabIndex = 0
        '
        ' dgvTags
        '
        dgvTags.AllowUserToAddRows = False
        dgvTags.AllowUserToDeleteRows = False
        dgvTags.AllowUserToResizeRows = False
        dgvTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTags.BackgroundColor = Color.White
        dgvTags.BorderStyle = BorderStyle.None
        dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvTags.Columns.AddRange(New DataGridViewColumn() {colTagName, colTagAddress, colTagDataType, colTagGroup, colTagDescription, colTagStatus, colTagAssignedPlc, colTagRuntimeStatus})
        dgvTags.Dock = DockStyle.Fill
        dgvTags.Location = New Point(1, 1)
        dgvTags.MultiSelect = True
        dgvTags.Name = "dgvTags"
        dgvTags.ReadOnly = True
        dgvTags.RowHeadersVisible = False
        dgvTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTags.Size = New Size(1569, 542)
        dgvTags.TabIndex = 0
        '
        ' colTagName
        '
        colTagName.HeaderText = "Name"
        colTagName.Name = "colTagName"
        colTagName.ReadOnly = True
        colTagName.Tag = "TagMgrColName"
        '
        ' colTagAddress
        '
        colTagAddress.HeaderText = "PLC Address"
        colTagAddress.Name = "colTagAddress"
        colTagAddress.ReadOnly = True
        colTagAddress.Tag = "TagMgrColAddress"
        '
        ' colTagDataType
        '
        colTagDataType.HeaderText = "Data Type"
        colTagDataType.Name = "colTagDataType"
        colTagDataType.ReadOnly = True
        colTagDataType.Tag = "TagMgrColDataType"
        '
        ' colTagGroup
        '
        colTagGroup.HeaderText = "Group"
        colTagGroup.Name = "colTagGroup"
        colTagGroup.ReadOnly = True
        colTagGroup.Tag = "TagMgrColGroup"
        '
        ' colTagDescription
        '
        colTagDescription.HeaderText = "Description"
        colTagDescription.Name = "colTagDescription"
        colTagDescription.ReadOnly = True
        colTagDescription.Tag = "TagMgrColDescription"
        '
        ' colTagStatus
        '
        colTagStatus.HeaderText = "Status"
        colTagStatus.Name = "colTagStatus"
        colTagStatus.ReadOnly = True
        colTagStatus.Tag = "TagMgrColStatus"
        '
        ' colTagAssignedPlc
        '
        colTagAssignedPlc.HeaderText = "Assigned PLC"
        colTagAssignedPlc.Name = "colTagAssignedPlc"
        colTagAssignedPlc.ReadOnly = True
        colTagAssignedPlc.Tag = "TagMgrColAssignedPlc"
        '
        ' colTagRuntimeStatus
        '
        colTagRuntimeStatus.HeaderText = "Runtime Status"
        colTagRuntimeStatus.Name = "colTagRuntimeStatus"
        colTagRuntimeStatus.ReadOnly = True
        colTagRuntimeStatus.Tag = "TagMgrColRuntimeStatus"
        '
        ' pnlButtons
        '
        pnlButtons.BackColor = Color.White
        pnlButtons.Controls.Add(btnAddTag)
        pnlButtons.Controls.Add(btnEditTag)
        pnlButtons.Controls.Add(btnDeleteTag)
        pnlButtons.Controls.Add(btnEnableTag)
        pnlButtons.Controls.Add(btnDisableTag)
        pnlButtons.Controls.Add(btnImportTags)
        pnlButtons.Controls.Add(btnExportTags)
        pnlButtons.Controls.Add(btnAssignPlc)
        pnlButtons.Controls.Add(btnAssignAddress)
        pnlButtons.Controls.Add(btnDeleteAllTags)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(0, 840)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Padding = New Padding(0, 1, 0, 0)
        pnlButtons.Size = New Size(1611, 60)
        pnlButtons.TabIndex = 5
        '
        ' btnAddTag
        '
        btnAddTag.BackColor = Color.SeaGreen
        btnAddTag.Cursor = Cursors.Hand
        btnAddTag.Enabled = True
        btnAddTag.FlatStyle = FlatStyle.Flat
        btnAddTag.Font = New Font("Segoe UI", 9.0F)
        btnAddTag.ForeColor = Color.White
        btnAddTag.Location = New Point(20, 13)
        btnAddTag.Name = "btnAddTag"
        btnAddTag.Size = New Size(110, 34)
        btnAddTag.TabIndex = 0
        btnAddTag.Tag = "TagMgrBtnAdd"
        btnAddTag.Text = "  Add Tag"
        btnAddTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAddTag.UseVisualStyleBackColor = False
        '
        ' btnEditTag
        '
        btnEditTag.BackColor = AppColors.Primary
        btnEditTag.Cursor = Cursors.Hand
        btnEditTag.Enabled = True
        btnEditTag.FlatStyle = FlatStyle.Flat
        btnEditTag.Font = New Font("Segoe UI", 9.0F)
        btnEditTag.ForeColor = Color.White
        btnEditTag.Location = New Point(140, 13)
        btnEditTag.Name = "btnEditTag"
        btnEditTag.Size = New Size(110, 34)
        btnEditTag.TabIndex = 1
        btnEditTag.Tag = "TagMgrBtnEdit"
        btnEditTag.Text = "  Edit Tag"
        btnEditTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnEditTag.UseVisualStyleBackColor = False
        '
        ' btnDeleteTag
        '
        btnDeleteTag.BackColor = AppColors.Danger
        btnDeleteTag.Cursor = Cursors.Hand
        btnDeleteTag.Enabled = True
        btnDeleteTag.FlatStyle = FlatStyle.Flat
        btnDeleteTag.Font = New Font("Segoe UI", 9.0F)
        btnDeleteTag.ForeColor = Color.White
        btnDeleteTag.Location = New Point(260, 13)
        btnDeleteTag.Name = "btnDeleteTag"
        btnDeleteTag.Size = New Size(110, 34)
        btnDeleteTag.TabIndex = 2
        btnDeleteTag.Tag = "TagMgrBtnDelete"
        btnDeleteTag.Text = "  Delete Tag"
        btnDeleteTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDeleteTag.UseVisualStyleBackColor = False
        '
        ' btnEnableTag
        '
        btnEnableTag.BackColor = Color.FromArgb(76, 175, 80)
        btnEnableTag.Cursor = Cursors.Hand
        btnEnableTag.Enabled = True
        btnEnableTag.FlatStyle = FlatStyle.Flat
        btnEnableTag.Font = New Font("Segoe UI", 9.0F)
        btnEnableTag.ForeColor = Color.White
        btnEnableTag.Location = New Point(390, 13)
        btnEnableTag.Name = "btnEnableTag"
        btnEnableTag.Size = New Size(100, 34)
        btnEnableTag.TabIndex = 3
        btnEnableTag.Tag = "TagMgrBtnEnable"
        btnEnableTag.Text = "  Enable"
        btnEnableTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnEnableTag.UseVisualStyleBackColor = False
        '
        ' btnDisableTag
        '
        btnDisableTag.BackColor = Color.Gray
        btnDisableTag.Cursor = Cursors.Hand
        btnDisableTag.Enabled = True
        btnDisableTag.FlatStyle = FlatStyle.Flat
        btnDisableTag.Font = New Font("Segoe UI", 9.0F)
        btnDisableTag.ForeColor = Color.White
        btnDisableTag.Location = New Point(500, 13)
        btnDisableTag.Name = "btnDisableTag"
        btnDisableTag.Size = New Size(100, 34)
        btnDisableTag.TabIndex = 4
        btnDisableTag.Tag = "TagMgrBtnDisable"
        btnDisableTag.Text = "  Disable"
        btnDisableTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDisableTag.UseVisualStyleBackColor = False
        '
        ' btnImportTags
        '
        btnImportTags.BackColor = Color.Teal
        btnImportTags.Cursor = Cursors.Hand
        btnImportTags.Enabled = True
        btnImportTags.FlatStyle = FlatStyle.Flat
        btnImportTags.Font = New Font("Segoe UI", 9.0F)
        btnImportTags.ForeColor = Color.White
        btnImportTags.Location = New Point(630, 13)
        btnImportTags.Name = "btnImportTags"
        btnImportTags.Size = New Size(100, 34)
        btnImportTags.TabIndex = 5
        btnImportTags.Tag = "TagMgrBtnImport"
        btnImportTags.Text = "  Import ▼"
        btnImportTags.TextImageRelation = TextImageRelation.ImageBeforeText
        btnImportTags.UseVisualStyleBackColor = False
        '
        ' cmsImport
        '
        cmsImport.Items.AddRange(New ToolStripItem() {tsmiImportCsv, tsmiImportTia})
        cmsImport.Name = "cmsImport"
        cmsImport.Size = New Size(211, 48)
        '
        ' tsmiImportCsv
        '
        tsmiImportCsv.Name = "tsmiImportCsv"
        tsmiImportCsv.Size = New Size(210, 22)
        tsmiImportCsv.Text = "Import from CSV"
        '
        ' tsmiImportTia
        '
        tsmiImportTia.Name = "tsmiImportTia"
        tsmiImportTia.Size = New Size(210, 22)
        tsmiImportTia.Text = "Import from TIA Portal"
        '
        ' btnExportTags
        '
        btnExportTags.BackColor = Color.Teal
        btnExportTags.Cursor = Cursors.Hand
        btnExportTags.Enabled = True
        btnExportTags.FlatStyle = FlatStyle.Flat
        btnExportTags.Font = New Font("Segoe UI", 9.0F)
        btnExportTags.ForeColor = Color.White
        btnExportTags.Location = New Point(740, 13)
        btnExportTags.Name = "btnExportTags"
        btnExportTags.Size = New Size(100, 34)
        btnExportTags.TabIndex = 6
        btnExportTags.Tag = "TagMgrBtnExport"
        btnExportTags.Text = "  Export"
        btnExportTags.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExportTags.UseVisualStyleBackColor = False
        '
        ' btnAssignPlc
        '
        btnAssignPlc.BackColor = Color.SlateBlue
        btnAssignPlc.Cursor = Cursors.Hand
        btnAssignPlc.Enabled = True
        btnAssignPlc.FlatStyle = FlatStyle.Flat
        btnAssignPlc.Font = New Font("Segoe UI", 9.0F)
        btnAssignPlc.ForeColor = Color.White
        btnAssignPlc.Location = New Point(850, 13)
        btnAssignPlc.Name = "btnAssignPlc"
        btnAssignPlc.Size = New Size(120, 34)
        btnAssignPlc.TabIndex = 7
        btnAssignPlc.Tag = "TagMgrBtnAssignPlc"
        btnAssignPlc.Text = "  Assign PLC"
        btnAssignPlc.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAssignPlc.UseVisualStyleBackColor = False
        '
        ' btnAssignAddress
        '
        btnAssignAddress.BackColor = Color.FromArgb(0, 150, 136)
        btnAssignAddress.Cursor = Cursors.Hand
        btnAssignAddress.Enabled = True
        btnAssignAddress.FlatStyle = FlatStyle.Flat
        btnAssignAddress.Font = New Font("Segoe UI", 9.0F)
        btnAssignAddress.ForeColor = Color.White
        btnAssignAddress.Location = New Point(990, 13)
        btnAssignAddress.Name = "btnAssignAddress"
        btnAssignAddress.Size = New Size(140, 34)
        btnAssignAddress.TabIndex = 8
        btnAssignAddress.Tag = "TagMgrBtnAssignAddress"
        btnAssignAddress.Text = "  Assign Address"
        btnAssignAddress.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAssignAddress.UseVisualStyleBackColor = False
        '
        ' btnDeleteAllTags
        '
        btnDeleteAllTags.BackColor = Color.DarkRed
        btnDeleteAllTags.Cursor = Cursors.Hand
        btnDeleteAllTags.Enabled = True
        btnDeleteAllTags.FlatStyle = FlatStyle.Flat
        btnDeleteAllTags.Font = New Font("Segoe UI", 9.0F)
        btnDeleteAllTags.ForeColor = Color.White
        btnDeleteAllTags.Location = New Point(1140, 13)
        btnDeleteAllTags.Name = "btnDeleteAllTags"
        btnDeleteAllTags.Size = New Size(130, 34)
        btnDeleteAllTags.TabIndex = 9
        btnDeleteAllTags.Tag = "TagMgrBtnDeleteAll"
        btnDeleteAllTags.Text = "  Delete All"
        btnDeleteAllTags.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDeleteAllTags.UseVisualStyleBackColor = False
        '
        ' TagManagerControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContentWrapper)
        Controls.Add(pnlButtons)
        Controls.Add(pnlFilters)
        Controls.Add(pnlToolbar)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "TagManagerControl"
        Size = New Size(1611, 900)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        pnlFilters.ResumeLayout(False)
        pnlFilters.PerformLayout()
        pnlContentWrapper.ResumeLayout(False)
        pnlGridCard.ResumeLayout(False)
        CType(dgvTags, ComponentModel.ISupportInitialize).EndInit()
        pnlButtons.ResumeLayout(False)
        cmsImport.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents lblSearchIcon As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnValidate As Button
    Friend WithEvents btnDuplicates As Button
    Friend WithEvents btnAddressAnalysis As Button
    Friend WithEvents pnlFilters As Panel
    Friend WithEvents lblFilterGroup As Label
    Friend WithEvents cmbFilterGroup As ComboBox
    Friend WithEvents lblFilterDataType As Label
    Friend WithEvents cmbFilterDataType As ComboBox
    Friend WithEvents lblFilterStatus As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents lblFilterRuntimeStatus As Label
    Friend WithEvents cmbFilterRuntimeStatus As ComboBox
    Friend WithEvents pnlContentWrapper As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvTags As DataGridView
    Friend WithEvents colTagName As DataGridViewTextBoxColumn
    Friend WithEvents colTagAddress As DataGridViewTextBoxColumn
    Friend WithEvents colTagDataType As DataGridViewTextBoxColumn
    Friend WithEvents colTagGroup As DataGridViewTextBoxColumn
    Friend WithEvents colTagDescription As DataGridViewTextBoxColumn
    Friend WithEvents colTagStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTagAssignedPlc As DataGridViewTextBoxColumn
    Friend WithEvents colTagRuntimeStatus As DataGridViewTextBoxColumn
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents btnAddTag As Button
    Friend WithEvents btnEditTag As Button
    Friend WithEvents btnDeleteTag As Button
    Friend WithEvents btnEnableTag As Button
    Friend WithEvents btnDisableTag As Button
    Friend WithEvents btnImportTags As Button
    Friend WithEvents btnExportTags As Button
    Friend WithEvents btnAssignPlc As Button
    Friend WithEvents btnAssignAddress As Button
    Friend WithEvents btnDeleteAllTags As Button
    Friend WithEvents cmsImport As ContextMenuStrip
    Friend WithEvents tsmiImportCsv As ToolStripMenuItem
    Friend WithEvents tsmiImportTia As ToolStripMenuItem

End Class
