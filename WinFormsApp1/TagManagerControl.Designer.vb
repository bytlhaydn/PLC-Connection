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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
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
        dgvTags = New DataGridView()
        colTagName = New DataGridViewTextBoxColumn()
        colTagAddress = New DataGridViewTextBoxColumn()
        colTagDataType = New DataGridViewTextBoxColumn()
        colTagGroup = New DataGridViewTextBoxColumn()
        colTagDescription = New DataGridViewTextBoxColumn()
        colTagStatus = New DataGridViewTextBoxColumn()
        colTagAssignedPlc = New DataGridViewTextBoxColumn()
        pnlButtons = New Panel()
        btnAddTag = New Button()
        btnEditTag = New Button()
        btnDeleteTag = New Button()
        btnEnableTag = New Button()
        btnDisableTag = New Button()
        btnImportTags = New Button()
        btnExportTags = New Button()
        btnAssignPlc = New Button()
        pnlHeader.SuspendLayout()
        pnlToolbar.SuspendLayout()
        pnlFilters.SuspendLayout()
        CType(dgvTags, ComponentModel.ISupportInitialize).BeginInit()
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
        ' pnlToolbar
        '
        pnlToolbar.BackColor = Color.WhiteSmoke
        pnlToolbar.Controls.Add(lblSearchIcon)
        pnlToolbar.Controls.Add(txtSearch)
        pnlToolbar.Controls.Add(btnRefresh)
        pnlToolbar.Controls.Add(btnValidate)
        pnlToolbar.Controls.Add(btnDuplicates)
        pnlToolbar.Controls.Add(btnAddressAnalysis)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 70)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Size = New Size(1611, 50)
        pnlToolbar.TabIndex = 1
        '
        ' lblSearchIcon
        '
        lblSearchIcon.AutoSize = True
        lblSearchIcon.Font = New Font("Segoe UI", 11.0F)
        lblSearchIcon.Location = New Point(20, 13)
        lblSearchIcon.Name = "lblSearchIcon"
        lblSearchIcon.Size = New Size(22, 25)
        lblSearchIcon.TabIndex = 0
        lblSearchIcon.Text = "🔍"
        '
        ' txtSearch
        '
        txtSearch.Font = New Font("Segoe UI", 9.0F)
        txtSearch.Location = New Point(48, 13)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(300, 23)
        txtSearch.TabIndex = 1
        '
        ' btnRefresh
        '
        btnRefresh.Font = New Font("Segoe UI", 9.0F)
        btnRefresh.Location = New Point(364, 11)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(100, 28)
        btnRefresh.TabIndex = 2
        btnRefresh.Tag = "TagMgrBtnRefresh"
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        '
        ' btnValidate
        '
        btnValidate.Font = New Font("Segoe UI", 9.0F)
        btnValidate.Location = New Point(474, 11)
        btnValidate.Name = "btnValidate"
        btnValidate.Size = New Size(100, 28)
        btnValidate.TabIndex = 3
        btnValidate.Tag = "TagMgrBtnValidate"
        btnValidate.Text = "Validate"
        btnValidate.UseVisualStyleBackColor = True
        '
        ' btnDuplicates
        '
        btnDuplicates.Font = New Font("Segoe UI", 9.0F)
        btnDuplicates.Location = New Point(584, 11)
        btnDuplicates.Name = "btnDuplicates"
        btnDuplicates.Size = New Size(100, 28)
        btnDuplicates.TabIndex = 4
        btnDuplicates.Tag = "TagMgrBtnDuplicates"
        btnDuplicates.Text = "Duplicates"
        btnDuplicates.UseVisualStyleBackColor = True
        '
        ' btnAddressAnalysis
        '
        btnAddressAnalysis.Font = New Font("Segoe UI", 9.0F)
        btnAddressAnalysis.Location = New Point(694, 11)
        btnAddressAnalysis.Name = "btnAddressAnalysis"
        btnAddressAnalysis.Size = New Size(140, 28)
        btnAddressAnalysis.TabIndex = 5
        btnAddressAnalysis.Tag = "TagMgrBtnAddrAnalysis"
        btnAddressAnalysis.Text = "Address Analysis"
        btnAddressAnalysis.UseVisualStyleBackColor = True
        '
        ' pnlFilters
        '
        pnlFilters.BackColor = Color.WhiteSmoke
        pnlFilters.Controls.Add(lblFilterGroup)
        pnlFilters.Controls.Add(cmbFilterGroup)
        pnlFilters.Controls.Add(lblFilterDataType)
        pnlFilters.Controls.Add(cmbFilterDataType)
        pnlFilters.Controls.Add(lblFilterStatus)
        pnlFilters.Controls.Add(cmbFilterStatus)
        pnlFilters.Dock = DockStyle.Top
        pnlFilters.Location = New Point(0, 120)
        pnlFilters.Name = "pnlFilters"
        pnlFilters.Size = New Size(1611, 45)
        pnlFilters.TabIndex = 2
        '
        ' lblFilterGroup
        '
        lblFilterGroup.AutoSize = True
        lblFilterGroup.Font = New Font("Segoe UI", 9.0F)
        lblFilterGroup.Location = New Point(20, 14)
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
        cmbFilterGroup.Location = New Point(70, 11)
        cmbFilterGroup.Name = "cmbFilterGroup"
        cmbFilterGroup.Size = New Size(160, 23)
        cmbFilterGroup.TabIndex = 1
        '
        ' lblFilterDataType
        '
        lblFilterDataType.AutoSize = True
        lblFilterDataType.Font = New Font("Segoe UI", 9.0F)
        lblFilterDataType.Location = New Point(260, 14)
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
        cmbFilterDataType.Location = New Point(330, 11)
        cmbFilterDataType.Name = "cmbFilterDataType"
        cmbFilterDataType.Size = New Size(160, 23)
        cmbFilterDataType.TabIndex = 3
        '
        ' lblFilterStatus
        '
        lblFilterStatus.AutoSize = True
        lblFilterStatus.Font = New Font("Segoe UI", 9.0F)
        lblFilterStatus.Location = New Point(520, 14)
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
        cmbFilterStatus.Location = New Point(575, 11)
        cmbFilterStatus.Name = "cmbFilterStatus"
        cmbFilterStatus.Size = New Size(160, 23)
        cmbFilterStatus.TabIndex = 5
        '
        ' dgvTags
        '
        dgvTags.AllowUserToAddRows = False
        dgvTags.AllowUserToDeleteRows = False
        dgvTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTags.BackgroundColor = Color.White
        dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTags.Columns.AddRange(New DataGridViewColumn() {colTagName, colTagAddress, colTagDataType, colTagGroup, colTagDescription, colTagStatus, colTagAssignedPlc})
        dgvTags.Dock = DockStyle.Fill
        dgvTags.Location = New Point(0, 120)
        dgvTags.MultiSelect = False
        dgvTags.Name = "dgvTags"
        dgvTags.ReadOnly = True
        dgvTags.RowHeadersVisible = False
        dgvTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTags.Size = New Size(1611, 720)
        dgvTags.TabIndex = 2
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
        ' pnlButtons
        '
        pnlButtons.BackColor = Color.WhiteSmoke
        pnlButtons.Controls.Add(btnAddTag)
        pnlButtons.Controls.Add(btnEditTag)
        pnlButtons.Controls.Add(btnDeleteTag)
        pnlButtons.Controls.Add(btnEnableTag)
        pnlButtons.Controls.Add(btnDisableTag)
        pnlButtons.Controls.Add(btnImportTags)
        pnlButtons.Controls.Add(btnExportTags)
        pnlButtons.Controls.Add(btnAssignPlc)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(0, 840)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Size = New Size(1611, 60)
        pnlButtons.TabIndex = 3
        '
        ' btnAddTag
        '
        btnAddTag.Enabled = True
        btnAddTag.Font = New Font("Segoe UI", 9.0F)
        btnAddTag.Location = New Point(20, 13)
        btnAddTag.Name = "btnAddTag"
        btnAddTag.Size = New Size(110, 34)
        btnAddTag.TabIndex = 0
        btnAddTag.Tag = "TagMgrBtnAdd"
        btnAddTag.Text = "Add Tag"
        btnAddTag.UseVisualStyleBackColor = True
        '
        ' btnEditTag
        '
        btnEditTag.Enabled = True
        btnEditTag.Font = New Font("Segoe UI", 9.0F)
        btnEditTag.Location = New Point(140, 13)
        btnEditTag.Name = "btnEditTag"
        btnEditTag.Size = New Size(110, 34)
        btnEditTag.TabIndex = 1
        btnEditTag.Tag = "TagMgrBtnEdit"
        btnEditTag.Text = "Edit Tag"
        btnEditTag.UseVisualStyleBackColor = True
        '
        ' btnDeleteTag
        '
        btnDeleteTag.Enabled = False
        btnDeleteTag.Font = New Font("Segoe UI", 9.0F)
        btnDeleteTag.Location = New Point(260, 13)
        btnDeleteTag.Name = "btnDeleteTag"
        btnDeleteTag.Size = New Size(110, 34)
        btnDeleteTag.TabIndex = 2
        btnDeleteTag.Tag = "TagMgrBtnDelete"
        btnDeleteTag.Text = "Delete Tag"
        btnDeleteTag.UseVisualStyleBackColor = True
        '
        ' btnEnableTag
        '
        btnEnableTag.Enabled = True
        btnEnableTag.Font = New Font("Segoe UI", 9.0F)
        btnEnableTag.Location = New Point(390, 13)
        btnEnableTag.Name = "btnEnableTag"
        btnEnableTag.Size = New Size(100, 34)
        btnEnableTag.TabIndex = 3
        btnEnableTag.Tag = "TagMgrBtnEnable"
        btnEnableTag.Text = "Enable"
        btnEnableTag.UseVisualStyleBackColor = True
        '
        ' btnDisableTag
        '
        btnDisableTag.Enabled = True
        btnDisableTag.Font = New Font("Segoe UI", 9.0F)
        btnDisableTag.Location = New Point(500, 13)
        btnDisableTag.Name = "btnDisableTag"
        btnDisableTag.Size = New Size(100, 34)
        btnDisableTag.TabIndex = 4
        btnDisableTag.Tag = "TagMgrBtnDisable"
        btnDisableTag.Text = "Disable"
        btnDisableTag.UseVisualStyleBackColor = True
        '
        ' btnImportTags
        '
        btnImportTags.Enabled = True
        btnImportTags.Font = New Font("Segoe UI", 9.0F)
        btnImportTags.Location = New Point(630, 13)
        btnImportTags.Name = "btnImportTags"
        btnImportTags.Size = New Size(100, 34)
        btnImportTags.TabIndex = 5
        btnImportTags.Tag = "TagMgrBtnImport"
        btnImportTags.Text = "Import"
        btnImportTags.UseVisualStyleBackColor = True
        '
        ' btnExportTags
        '
        btnExportTags.Enabled = True
        btnExportTags.Font = New Font("Segoe UI", 9.0F)
        btnExportTags.Location = New Point(740, 13)
        btnExportTags.Name = "btnExportTags"
        btnExportTags.Size = New Size(100, 34)
        btnExportTags.TabIndex = 6
        btnExportTags.Tag = "TagMgrBtnExport"
        btnExportTags.Text = "Export"
        btnExportTags.UseVisualStyleBackColor = True
        '
        ' btnAssignPlc
        '
        btnAssignPlc.Enabled = True
        btnAssignPlc.Font = New Font("Segoe UI", 9.0F)
        btnAssignPlc.Location = New Point(850, 13)
        btnAssignPlc.Name = "btnAssignPlc"
        btnAssignPlc.Size = New Size(110, 34)
        btnAssignPlc.TabIndex = 7
        btnAssignPlc.Tag = "TagMgrBtnAssignPlc"
        btnAssignPlc.Text = "Assign PLC"
        btnAssignPlc.UseVisualStyleBackColor = True
        '
        ' TagManagerControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(dgvTags)
        Controls.Add(pnlButtons)
        Controls.Add(pnlFilters)
        Controls.Add(pnlToolbar)
        Controls.Add(pnlHeader)
        Name = "TagManagerControl"
        Size = New Size(1611, 900)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        pnlFilters.ResumeLayout(False)
        pnlFilters.PerformLayout()
        CType(dgvTags, ComponentModel.ISupportInitialize).EndInit()
        pnlButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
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
    Friend WithEvents dgvTags As DataGridView
    Friend WithEvents colTagName As DataGridViewTextBoxColumn
    Friend WithEvents colTagAddress As DataGridViewTextBoxColumn
    Friend WithEvents colTagDataType As DataGridViewTextBoxColumn
    Friend WithEvents colTagGroup As DataGridViewTextBoxColumn
    Friend WithEvents colTagDescription As DataGridViewTextBoxColumn
    Friend WithEvents colTagStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTagAssignedPlc As DataGridViewTextBoxColumn
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents btnAddTag As Button
    Friend WithEvents btnEditTag As Button
    Friend WithEvents btnDeleteTag As Button
    Friend WithEvents btnEnableTag As Button
    Friend WithEvents btnDisableTag As Button
    Friend WithEvents btnImportTags As Button
    Friend WithEvents btnExportTags As Button
    Friend WithEvents btnAssignPlc As Button

End Class
