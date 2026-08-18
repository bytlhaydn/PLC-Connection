<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WatchTableControl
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

    ' pnlKpiBar's tiles are built in code (see WatchTableControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlLeft = New Panel()
        lstWatchLists = New ListBox()
        pnlLeftButtons = New Panel()
        btnNewWatchList = New Button()
        btnRenameWatchList = New Button()
        btnDeleteWatchList = New Button()
        lblWatchListsTitle = New Label()
        pnlRight = New Panel()
        dgvWatchTable = New DataGridView()
        colWatchTagName = New DataGridViewTextBoxColumn()
        colWatchPlc = New DataGridViewTextBoxColumn()
        colWatchAddress = New DataGridViewTextBoxColumn()
        colWatchDataType = New DataGridViewTextBoxColumn()
        colWatchPreviousValue = New DataGridViewTextBoxColumn()
        colWatchCurrentValue = New DataGridViewTextBoxColumn()
        colWatchQuality = New DataGridViewTextBoxColumn()
        colWatchTimestamp = New DataGridViewTextBoxColumn()
        colWatchLastChanged = New DataGridViewTextBoxColumn()
        pnlRightToolbar = New Panel()
        btnAddTag = New Button()
        btnRemoveTag = New Button()
        btnRefresh = New Button()
        btnRefreshSelected = New Button()
        chkAutoRefresh = New CheckBox()
        cmbRefreshInterval = New ComboBox()
        lblLastRefresh = New Label()
        lblLastRefreshValue = New Label()
        btnApply = New Button()
        pnlRightToolbar2 = New Panel()
        lblOperatingMode = New Label()
        cmbOperatingMode = New ComboBox()
        pnlStatusBar = New Panel()
        lblModeStatus = New Label()
        pnlHeader.SuspendLayout()
        pnlLeft.SuspendLayout()
        pnlLeftButtons.SuspendLayout()
        pnlRight.SuspendLayout()
        CType(dgvWatchTable, ComponentModel.ISupportInitialize).BeginInit()
        pnlRightToolbar.SuspendLayout()
        pnlRightToolbar2.SuspendLayout()
        pnlStatusBar.SuspendLayout()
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
        lblPageTitle.Size = New Size(122, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "WatchPageTitle"
        lblPageTitle.Text = "Watch Table"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(360, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "WatchPageDescription"
        lblPageDescription.Text = "Organize existing Tags from Tag Manager into Watch Lists."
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
        ' pnlLeft
        '
        pnlLeft.BackColor = Color.White
        pnlLeft.Controls.Add(lstWatchLists)
        pnlLeft.Controls.Add(pnlLeftButtons)
        pnlLeft.Controls.Add(lblWatchListsTitle)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 162)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Padding = New Padding(0, 0, 1, 0)
        pnlLeft.Size = New Size(280, 738)
        pnlLeft.TabIndex = 2
        '
        ' lblWatchListsTitle
        '
        lblWatchListsTitle.AutoSize = True
        lblWatchListsTitle.Dock = DockStyle.Top
        lblWatchListsTitle.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblWatchListsTitle.ForeColor = Color.DimGray
        lblWatchListsTitle.Location = New Point(0, 0)
        lblWatchListsTitle.Name = "lblWatchListsTitle"
        lblWatchListsTitle.Padding = New Padding(15, 12, 0, 8)
        lblWatchListsTitle.Size = New Size(122, 39)
        lblWatchListsTitle.TabIndex = 0
        lblWatchListsTitle.Tag = "WatchListsTitle"
        lblWatchListsTitle.Text = "Watch Lists"
        '
        ' lstWatchLists
        '
        lstWatchLists.BorderStyle = BorderStyle.None
        lstWatchLists.Dock = DockStyle.Fill
        lstWatchLists.Font = New Font("Segoe UI", 9.5F)
        lstWatchLists.FormattingEnabled = True
        lstWatchLists.ItemHeight = 22
        lstWatchLists.Location = New Point(0, 39)
        lstWatchLists.Name = "lstWatchLists"
        lstWatchLists.Size = New Size(279, 539)
        lstWatchLists.TabIndex = 1
        '
        ' pnlLeftButtons
        '
        pnlLeftButtons.Controls.Add(btnNewWatchList)
        pnlLeftButtons.Controls.Add(btnRenameWatchList)
        pnlLeftButtons.Controls.Add(btnDeleteWatchList)
        pnlLeftButtons.Dock = DockStyle.Bottom
        pnlLeftButtons.Location = New Point(0, 578)
        pnlLeftButtons.Name = "pnlLeftButtons"
        pnlLeftButtons.Size = New Size(279, 160)
        pnlLeftButtons.TabIndex = 2
        '
        ' btnNewWatchList
        '
        btnNewWatchList.BackColor = Color.SeaGreen
        btnNewWatchList.Cursor = Cursors.Hand
        btnNewWatchList.FlatStyle = FlatStyle.Flat
        btnNewWatchList.Font = New Font("Segoe UI", 9.0F)
        btnNewWatchList.ForeColor = Color.White
        btnNewWatchList.Location = New Point(20, 10)
        btnNewWatchList.Name = "btnNewWatchList"
        btnNewWatchList.Size = New Size(240, 34)
        btnNewWatchList.TabIndex = 0
        btnNewWatchList.Tag = "WatchNewWatchList"
        btnNewWatchList.Text = "  New Watch List"
        btnNewWatchList.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNewWatchList.UseVisualStyleBackColor = False
        '
        ' btnRenameWatchList
        '
        btnRenameWatchList.BackColor = AppColors.Primary
        btnRenameWatchList.Cursor = Cursors.Hand
        btnRenameWatchList.FlatStyle = FlatStyle.Flat
        btnRenameWatchList.Font = New Font("Segoe UI", 9.0F)
        btnRenameWatchList.ForeColor = Color.White
        btnRenameWatchList.Location = New Point(20, 54)
        btnRenameWatchList.Name = "btnRenameWatchList"
        btnRenameWatchList.Size = New Size(240, 34)
        btnRenameWatchList.TabIndex = 1
        btnRenameWatchList.Tag = "WatchRename"
        btnRenameWatchList.Text = "  Rename"
        btnRenameWatchList.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRenameWatchList.UseVisualStyleBackColor = False
        '
        ' btnDeleteWatchList
        '
        btnDeleteWatchList.BackColor = AppColors.Danger
        btnDeleteWatchList.Cursor = Cursors.Hand
        btnDeleteWatchList.FlatStyle = FlatStyle.Flat
        btnDeleteWatchList.Font = New Font("Segoe UI", 9.0F)
        btnDeleteWatchList.ForeColor = Color.White
        btnDeleteWatchList.Location = New Point(20, 98)
        btnDeleteWatchList.Name = "btnDeleteWatchList"
        btnDeleteWatchList.Size = New Size(240, 34)
        btnDeleteWatchList.TabIndex = 2
        btnDeleteWatchList.Tag = "WatchDelete"
        btnDeleteWatchList.Text = "  Delete"
        btnDeleteWatchList.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDeleteWatchList.UseVisualStyleBackColor = False
        '
        ' pnlRight
        '
        pnlRight.Controls.Add(dgvWatchTable)
        pnlRight.Controls.Add(pnlRightToolbar2)
        pnlRight.Controls.Add(pnlRightToolbar)
        pnlRight.Dock = DockStyle.Fill
        pnlRight.Location = New Point(280, 162)
        pnlRight.Name = "pnlRight"
        pnlRight.Size = New Size(1331, 738)
        pnlRight.TabIndex = 3
        '
        ' dgvWatchTable
        '
        dgvWatchTable.AllowUserToAddRows = False
        dgvWatchTable.AllowUserToDeleteRows = False
        dgvWatchTable.AllowUserToResizeRows = False
        dgvWatchTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvWatchTable.BackgroundColor = Color.White
        dgvWatchTable.BorderStyle = BorderStyle.None
        dgvWatchTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvWatchTable.Columns.AddRange(New DataGridViewColumn() {colWatchTagName, colWatchPlc, colWatchAddress, colWatchDataType, colWatchPreviousValue, colWatchCurrentValue, colWatchQuality, colWatchTimestamp, colWatchLastChanged})
        dgvWatchTable.Dock = DockStyle.Fill
        dgvWatchTable.Location = New Point(0, 95)
        dgvWatchTable.MultiSelect = False
        dgvWatchTable.Name = "dgvWatchTable"
        dgvWatchTable.RowHeadersVisible = False
        dgvWatchTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvWatchTable.Size = New Size(1331, 643)
        dgvWatchTable.TabIndex = 2
        '
        ' colWatchTagName
        '
        colWatchTagName.Tag = "WatchColTagName"
        colWatchTagName.HeaderText = "Tag Name"
        colWatchTagName.Name = "colWatchTagName"
        colWatchTagName.ReadOnly = True
        '
        ' colWatchPlc
        '
        colWatchPlc.Tag = "WatchColPlc"
        colWatchPlc.HeaderText = "PLC"
        colWatchPlc.Name = "colWatchPlc"
        colWatchPlc.ReadOnly = True
        '
        ' colWatchAddress
        '
        colWatchAddress.Tag = "WatchColAddress"
        colWatchAddress.HeaderText = "Address"
        colWatchAddress.Name = "colWatchAddress"
        colWatchAddress.ReadOnly = True
        '
        ' colWatchDataType
        '
        colWatchDataType.Tag = "WatchColDataType"
        colWatchDataType.HeaderText = "Data Type"
        colWatchDataType.Name = "colWatchDataType"
        colWatchDataType.ReadOnly = True
        '
        ' colWatchPreviousValue
        '
        colWatchPreviousValue.Tag = "WatchColPreviousValue"
        colWatchPreviousValue.HeaderText = "Previous Value"
        colWatchPreviousValue.Name = "colWatchPreviousValue"
        colWatchPreviousValue.ReadOnly = True
        '
        ' colWatchCurrentValue
        '
        colWatchCurrentValue.Tag = "WatchColCurrentValue"
        colWatchCurrentValue.HeaderText = "Current Value"
        colWatchCurrentValue.Name = "colWatchCurrentValue"
        colWatchCurrentValue.ReadOnly = False
        '
        ' colWatchQuality
        '
        colWatchQuality.Tag = "WatchColQuality"
        colWatchQuality.HeaderText = "Quality"
        colWatchQuality.Name = "colWatchQuality"
        colWatchQuality.ReadOnly = True
        '
        ' colWatchTimestamp
        '
        colWatchTimestamp.Tag = "WatchColTimestamp"
        colWatchTimestamp.HeaderText = "Timestamp"
        colWatchTimestamp.Name = "colWatchTimestamp"
        colWatchTimestamp.ReadOnly = True
        '
        ' colWatchLastChanged
        '
        colWatchLastChanged.Tag = "WatchColLastChanged"
        colWatchLastChanged.HeaderText = "Last Changed"
        colWatchLastChanged.Name = "colWatchLastChanged"
        colWatchLastChanged.ReadOnly = True
        '
        ' pnlRightToolbar
        '
        pnlRightToolbar.BackColor = Color.White
        pnlRightToolbar.Controls.Add(btnAddTag)
        pnlRightToolbar.Controls.Add(btnRemoveTag)
        pnlRightToolbar.Controls.Add(btnRefresh)
        pnlRightToolbar.Controls.Add(btnRefreshSelected)
        pnlRightToolbar.Controls.Add(chkAutoRefresh)
        pnlRightToolbar.Controls.Add(cmbRefreshInterval)
        pnlRightToolbar.Controls.Add(lblLastRefresh)
        pnlRightToolbar.Controls.Add(lblLastRefreshValue)
        pnlRightToolbar.Controls.Add(btnApply)
        pnlRightToolbar.Dock = DockStyle.Top
        pnlRightToolbar.Location = New Point(0, 0)
        pnlRightToolbar.Name = "pnlRightToolbar"
        pnlRightToolbar.Size = New Size(1331, 50)
        pnlRightToolbar.TabIndex = 0
        '
        ' btnAddTag
        '
        btnAddTag.BackColor = Color.SeaGreen
        btnAddTag.Cursor = Cursors.Hand
        btnAddTag.FlatStyle = FlatStyle.Flat
        btnAddTag.Font = New Font("Segoe UI", 9.0F)
        btnAddTag.ForeColor = Color.White
        btnAddTag.Location = New Point(20, 9)
        btnAddTag.Name = "btnAddTag"
        btnAddTag.Size = New Size(110, 32)
        btnAddTag.TabIndex = 0
        btnAddTag.Tag = "WatchAddTag"
        btnAddTag.Text = "  Add Tag"
        btnAddTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAddTag.UseVisualStyleBackColor = False
        '
        ' btnRemoveTag
        '
        btnRemoveTag.BackColor = AppColors.Danger
        btnRemoveTag.Cursor = Cursors.Hand
        btnRemoveTag.FlatStyle = FlatStyle.Flat
        btnRemoveTag.Font = New Font("Segoe UI", 9.0F)
        btnRemoveTag.ForeColor = Color.White
        btnRemoveTag.Location = New Point(140, 9)
        btnRemoveTag.Name = "btnRemoveTag"
        btnRemoveTag.Size = New Size(120, 32)
        btnRemoveTag.TabIndex = 1
        btnRemoveTag.Tag = "WatchRemoveTag"
        btnRemoveTag.Text = "  Remove Tag"
        btnRemoveTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRemoveTag.UseVisualStyleBackColor = False
        '
        ' btnRefresh
        '
        btnRefresh.BackColor = AppColors.Primary
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI", 9.0F)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(280, 9)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(110, 32)
        btnRefresh.TabIndex = 2
        btnRefresh.Tag = "WatchRefresh"
        btnRefresh.Text = "  Refresh"
        btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRefresh.UseVisualStyleBackColor = False
        '
        ' btnRefreshSelected
        '
        btnRefreshSelected.BackColor = Color.SlateBlue
        btnRefreshSelected.Cursor = Cursors.Hand
        btnRefreshSelected.FlatStyle = FlatStyle.Flat
        btnRefreshSelected.Font = New Font("Segoe UI", 9.0F)
        btnRefreshSelected.ForeColor = Color.White
        btnRefreshSelected.Location = New Point(400, 9)
        btnRefreshSelected.Name = "btnRefreshSelected"
        btnRefreshSelected.Size = New Size(140, 32)
        btnRefreshSelected.TabIndex = 3
        btnRefreshSelected.Tag = "WatchRefreshSelected"
        btnRefreshSelected.Text = "  Refresh Selected"
        btnRefreshSelected.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRefreshSelected.UseVisualStyleBackColor = False
        '
        ' chkAutoRefresh
        '
        chkAutoRefresh.AutoSize = True
        chkAutoRefresh.Font = New Font("Segoe UI", 9.0F)
        chkAutoRefresh.Location = New Point(560, 15)
        chkAutoRefresh.Name = "chkAutoRefresh"
        chkAutoRefresh.Size = New Size(93, 19)
        chkAutoRefresh.TabIndex = 4
        chkAutoRefresh.Tag = "WatchAutoRefresh"
        chkAutoRefresh.Text = "Auto Refresh"
        chkAutoRefresh.UseVisualStyleBackColor = True
        '
        ' cmbRefreshInterval
        '
        cmbRefreshInterval.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRefreshInterval.Font = New Font("Segoe UI", 9.0F)
        cmbRefreshInterval.FormattingEnabled = True
        cmbRefreshInterval.Location = New Point(670, 11)
        cmbRefreshInterval.Name = "cmbRefreshInterval"
        cmbRefreshInterval.Size = New Size(90, 23)
        cmbRefreshInterval.TabIndex = 5
        '
        ' lblLastRefresh
        '
        lblLastRefresh.AutoSize = True
        lblLastRefresh.Font = New Font("Segoe UI", 9.0F)
        lblLastRefresh.ForeColor = Color.Gray
        lblLastRefresh.Location = New Point(780, 15)
        lblLastRefresh.Name = "lblLastRefresh"
        lblLastRefresh.Size = New Size(80, 15)
        lblLastRefresh.TabIndex = 6
        lblLastRefresh.Tag = "WatchLastRefreshLabel"
        lblLastRefresh.Text = "Last Refresh:"
        '
        ' lblLastRefreshValue
        '
        lblLastRefreshValue.AutoSize = True
        lblLastRefreshValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblLastRefreshValue.ForeColor = Color.RoyalBlue
        lblLastRefreshValue.Location = New Point(865, 15)
        lblLastRefreshValue.Name = "lblLastRefreshValue"
        lblLastRefreshValue.Size = New Size(30, 15)
        lblLastRefreshValue.TabIndex = 7
        lblLastRefreshValue.Text = "---"
        '
        ' btnApply
        '
        btnApply.BackColor = Color.FromArgb(230, 126, 34)
        btnApply.Cursor = Cursors.Hand
        btnApply.FlatStyle = FlatStyle.Flat
        btnApply.Font = New Font("Segoe UI", 9.0F)
        btnApply.ForeColor = Color.White
        btnApply.Location = New Point(970, 9)
        btnApply.Name = "btnApply"
        btnApply.Size = New Size(100, 32)
        btnApply.TabIndex = 8
        btnApply.Tag = "WatchApply"
        btnApply.Text = "  Apply"
        btnApply.TextImageRelation = TextImageRelation.ImageBeforeText
        btnApply.UseVisualStyleBackColor = False
        '
        ' pnlRightToolbar2
        '
        pnlRightToolbar2.BackColor = Color.White
        pnlRightToolbar2.Controls.Add(lblOperatingMode)
        pnlRightToolbar2.Controls.Add(cmbOperatingMode)
        pnlRightToolbar2.Dock = DockStyle.Top
        pnlRightToolbar2.Location = New Point(0, 50)
        pnlRightToolbar2.Name = "pnlRightToolbar2"
        pnlRightToolbar2.Padding = New Padding(0, 0, 0, 1)
        pnlRightToolbar2.Size = New Size(1331, 45)
        pnlRightToolbar2.TabIndex = 1
        '
        ' lblOperatingMode
        '
        lblOperatingMode.AutoSize = True
        lblOperatingMode.Font = New Font("Segoe UI", 9.0F)
        lblOperatingMode.ForeColor = Color.Gray
        lblOperatingMode.Location = New Point(20, 13)
        lblOperatingMode.Name = "lblOperatingMode"
        lblOperatingMode.Size = New Size(96, 15)
        lblOperatingMode.TabIndex = 0
        lblOperatingMode.Tag = "WatchOperatingModeLabel"
        lblOperatingMode.Text = "Operating Mode:"
        '
        ' cmbOperatingMode
        '
        cmbOperatingMode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbOperatingMode.Font = New Font("Segoe UI", 9.0F)
        cmbOperatingMode.FormattingEnabled = True
        cmbOperatingMode.Location = New Point(130, 9)
        cmbOperatingMode.Name = "cmbOperatingMode"
        cmbOperatingMode.Size = New Size(120, 23)
        cmbOperatingMode.TabIndex = 1
        '
        ' pnlStatusBar
        '
        pnlStatusBar.BackColor = Color.DimGray
        pnlStatusBar.Controls.Add(lblModeStatus)
        pnlStatusBar.Dock = DockStyle.Bottom
        pnlStatusBar.Location = New Point(0, 900)
        pnlStatusBar.Name = "pnlStatusBar"
        pnlStatusBar.Size = New Size(1611, 30)
        pnlStatusBar.TabIndex = 4
        '
        ' lblModeStatus
        '
        lblModeStatus.AutoSize = True
        lblModeStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblModeStatus.ForeColor = Color.White
        lblModeStatus.Location = New Point(20, 7)
        lblModeStatus.Name = "lblModeStatus"
        lblModeStatus.Size = New Size(84, 15)
        lblModeStatus.TabIndex = 0
        lblModeStatus.Text = "Mode: Normal"
        '
        ' WatchTableControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        Controls.Add(pnlStatusBar)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "WatchTableControl"
        Size = New Size(1611, 930)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlLeft.ResumeLayout(False)
        pnlLeftButtons.ResumeLayout(False)
        pnlRight.ResumeLayout(False)
        CType(dgvWatchTable, ComponentModel.ISupportInitialize).EndInit()
        pnlRightToolbar.ResumeLayout(False)
        pnlRightToolbar.PerformLayout()
        pnlRightToolbar2.ResumeLayout(False)
        pnlRightToolbar2.PerformLayout()
        pnlStatusBar.ResumeLayout(False)
        pnlStatusBar.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents lblWatchListsTitle As Label
    Friend WithEvents lstWatchLists As ListBox
    Friend WithEvents pnlLeftButtons As Panel
    Friend WithEvents btnNewWatchList As Button
    Friend WithEvents btnRenameWatchList As Button
    Friend WithEvents btnDeleteWatchList As Button
    Friend WithEvents pnlRight As Panel
    Friend WithEvents dgvWatchTable As DataGridView
    Friend WithEvents colWatchTagName As DataGridViewTextBoxColumn
    Friend WithEvents colWatchPlc As DataGridViewTextBoxColumn
    Friend WithEvents colWatchAddress As DataGridViewTextBoxColumn
    Friend WithEvents colWatchDataType As DataGridViewTextBoxColumn
    Friend WithEvents colWatchPreviousValue As DataGridViewTextBoxColumn
    Friend WithEvents colWatchCurrentValue As DataGridViewTextBoxColumn
    Friend WithEvents colWatchQuality As DataGridViewTextBoxColumn
    Friend WithEvents colWatchTimestamp As DataGridViewTextBoxColumn
    Friend WithEvents colWatchLastChanged As DataGridViewTextBoxColumn
    Friend WithEvents pnlRightToolbar As Panel
    Friend WithEvents btnAddTag As Button
    Friend WithEvents btnRemoveTag As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnRefreshSelected As Button
    Friend WithEvents chkAutoRefresh As CheckBox
    Friend WithEvents cmbRefreshInterval As ComboBox
    Friend WithEvents lblLastRefresh As Label
    Friend WithEvents lblLastRefreshValue As Label
    Friend WithEvents btnApply As Button
    Friend WithEvents pnlRightToolbar2 As Panel
    Friend WithEvents lblOperatingMode As Label
    Friend WithEvents cmbOperatingMode As ComboBox
    Friend WithEvents pnlStatusBar As Panel
    Friend WithEvents lblModeStatus As Label

End Class
