<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DatabaseSettingsControl
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageDescription = New Label()
        lblPageTitle = New Label()
        tblFields = New TableLayoutPanel()
        lblDatabasePathCaption = New Label()
        lblDatabasePathValue = New Label()
        chkAutomaticCleanupEnabled = New CheckBox()
        lblMaxRuntimeHistoryCaption = New Label()
        numMaxRuntimeHistoryRecords = New NumericUpDown()
        lblMaxRuntimeHistoryUnits = New Label()
        lblMaxTagReadHistoryCaption = New Label()
        numMaxTagReadHistoryRecords = New NumericUpDown()
        lblMaxTagReadHistoryUnits = New Label()
        lblMaxTagWriteHistoryCaption = New Label()
        numMaxTagWriteHistoryRecords = New NumericUpDown()
        lblMaxTagWriteHistoryUnits = New Label()
        chkWalModeEnabled = New CheckBox()
        lblWalModeNote = New Label()
        chkForeignKeysEnabled = New CheckBox()
        lblForeignKeysNote = New Label()
        lblValidationError = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
        CType(numMaxRuntimeHistoryRecords, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMaxTagReadHistoryRecords, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMaxTagWriteHistoryRecords, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.WhiteSmoke
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(800, 70)
        pnlHeader.TabIndex = 0
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(330, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PageDatabaseDescription"
        lblPageDescription.Text = "Database location, history retention, and storage behavior."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(150, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageDatabaseTitle"
        lblPageTitle.Text = "Database"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 3
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFields.Dock = DockStyle.Top
        tblFields.Location = New Point(0, 70)
        tblFields.Name = "tblFields"
        tblFields.Padding = New Padding(20, 20, 20, 0)
        tblFields.RowCount = 10
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.Size = New Size(800, 400)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(lblDatabasePathCaption, 0, 0)
        tblFields.Controls.Add(lblDatabasePathValue, 1, 0)
        tblFields.SetColumnSpan(lblDatabasePathValue, 2)
        tblFields.Controls.Add(chkAutomaticCleanupEnabled, 0, 1)
        tblFields.SetColumnSpan(chkAutomaticCleanupEnabled, 3)
        tblFields.Controls.Add(lblMaxRuntimeHistoryCaption, 0, 2)
        tblFields.Controls.Add(numMaxRuntimeHistoryRecords, 1, 2)
        tblFields.Controls.Add(lblMaxRuntimeHistoryUnits, 2, 2)
        tblFields.Controls.Add(lblMaxTagReadHistoryCaption, 0, 3)
        tblFields.Controls.Add(numMaxTagReadHistoryRecords, 1, 3)
        tblFields.Controls.Add(lblMaxTagReadHistoryUnits, 2, 3)
        tblFields.Controls.Add(lblMaxTagWriteHistoryCaption, 0, 4)
        tblFields.Controls.Add(numMaxTagWriteHistoryRecords, 1, 4)
        tblFields.Controls.Add(lblMaxTagWriteHistoryUnits, 2, 4)
        tblFields.Controls.Add(chkWalModeEnabled, 0, 5)
        tblFields.SetColumnSpan(chkWalModeEnabled, 3)
        tblFields.Controls.Add(lblWalModeNote, 0, 6)
        tblFields.SetColumnSpan(lblWalModeNote, 3)
        tblFields.Controls.Add(chkForeignKeysEnabled, 0, 7)
        tblFields.SetColumnSpan(chkForeignKeysEnabled, 3)
        tblFields.Controls.Add(lblForeignKeysNote, 0, 8)
        tblFields.SetColumnSpan(lblForeignKeysNote, 3)
        tblFields.Controls.Add(lblValidationError, 0, 9)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' lblDatabasePathCaption
        '
        lblDatabasePathCaption.Anchor = AnchorStyles.Left
        lblDatabasePathCaption.AutoSize = True
        lblDatabasePathCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblDatabasePathCaption.ForeColor = Color.DimGray
        lblDatabasePathCaption.Location = New Point(3, 11)
        lblDatabasePathCaption.Name = "lblDatabasePathCaption"
        lblDatabasePathCaption.Size = New Size(110, 17)
        lblDatabasePathCaption.TabIndex = 0
        lblDatabasePathCaption.Tag = "DbPathLabel"
        lblDatabasePathCaption.Text = "Database Path"
        '
        ' lblDatabasePathValue
        '
        lblDatabasePathValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblDatabasePathValue.AutoEllipsis = True
        lblDatabasePathValue.Font = New Font("Segoe UI", 9.75F)
        lblDatabasePathValue.ForeColor = Color.Black
        lblDatabasePathValue.Location = New Point(163, 11)
        lblDatabasePathValue.Name = "lblDatabasePathValue"
        lblDatabasePathValue.Size = New Size(614, 17)
        lblDatabasePathValue.TabIndex = 1
        lblDatabasePathValue.Text = "-"
        '
        ' chkAutomaticCleanupEnabled
        '
        chkAutomaticCleanupEnabled.Anchor = AnchorStyles.Left
        chkAutomaticCleanupEnabled.AutoSize = True
        chkAutomaticCleanupEnabled.Font = New Font("Segoe UI", 9.75F)
        chkAutomaticCleanupEnabled.Location = New Point(3, 48)
        chkAutomaticCleanupEnabled.Name = "chkAutomaticCleanupEnabled"
        chkAutomaticCleanupEnabled.Size = New Size(220, 24)
        chkAutomaticCleanupEnabled.TabIndex = 2
        chkAutomaticCleanupEnabled.Tag = "DbAutoCleanup"
        chkAutomaticCleanupEnabled.Text = "Enable Automatic Cleanup"
        '
        ' lblMaxRuntimeHistoryCaption
        '
        lblMaxRuntimeHistoryCaption.Anchor = AnchorStyles.Left
        lblMaxRuntimeHistoryCaption.AutoSize = True
        lblMaxRuntimeHistoryCaption.Font = New Font("Segoe UI", 9.75F)
        lblMaxRuntimeHistoryCaption.Location = New Point(3, 91)
        lblMaxRuntimeHistoryCaption.Name = "lblMaxRuntimeHistoryCaption"
        lblMaxRuntimeHistoryCaption.Size = New Size(250, 17)
        lblMaxRuntimeHistoryCaption.TabIndex = 3
        lblMaxRuntimeHistoryCaption.Tag = "DbMaxRuntimeHistoryLabel"
        lblMaxRuntimeHistoryCaption.Text = "Maximum Runtime History Records"
        '
        ' numMaxRuntimeHistoryRecords
        '
        numMaxRuntimeHistoryRecords.Anchor = AnchorStyles.Left
        numMaxRuntimeHistoryRecords.Font = New Font("Segoe UI", 9.75F)
        numMaxRuntimeHistoryRecords.Increment = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxRuntimeHistoryRecords.Location = New Point(163, 88)
        numMaxRuntimeHistoryRecords.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        numMaxRuntimeHistoryRecords.Minimum = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxRuntimeHistoryRecords.Name = "numMaxRuntimeHistoryRecords"
        numMaxRuntimeHistoryRecords.Size = New Size(110, 25)
        numMaxRuntimeHistoryRecords.TabIndex = 4
        numMaxRuntimeHistoryRecords.Value = New Decimal(New Integer() {100000, 0, 0, 0})
        '
        ' lblMaxRuntimeHistoryUnits
        '
        lblMaxRuntimeHistoryUnits.Anchor = AnchorStyles.Left
        lblMaxRuntimeHistoryUnits.AutoSize = True
        lblMaxRuntimeHistoryUnits.Font = New Font("Segoe UI", 9.75F)
        lblMaxRuntimeHistoryUnits.ForeColor = Color.Gray
        lblMaxRuntimeHistoryUnits.Location = New Point(283, 91)
        lblMaxRuntimeHistoryUnits.Name = "lblMaxRuntimeHistoryUnits"
        lblMaxRuntimeHistoryUnits.Size = New Size(220, 17)
        lblMaxRuntimeHistoryUnits.TabIndex = 5
        lblMaxRuntimeHistoryUnits.Tag = "DbRecordsUnits"
        lblMaxRuntimeHistoryUnits.Text = "records  (1,000 - 1,000,000)"
        '
        ' lblMaxTagReadHistoryCaption
        '
        lblMaxTagReadHistoryCaption.Anchor = AnchorStyles.Left
        lblMaxTagReadHistoryCaption.AutoSize = True
        lblMaxTagReadHistoryCaption.Font = New Font("Segoe UI", 9.75F)
        lblMaxTagReadHistoryCaption.Location = New Point(3, 131)
        lblMaxTagReadHistoryCaption.Name = "lblMaxTagReadHistoryCaption"
        lblMaxTagReadHistoryCaption.Size = New Size(250, 17)
        lblMaxTagReadHistoryCaption.TabIndex = 6
        lblMaxTagReadHistoryCaption.Tag = "DbMaxTagReadHistoryLabel"
        lblMaxTagReadHistoryCaption.Text = "Maximum Tag Read History Records"
        '
        ' numMaxTagReadHistoryRecords
        '
        numMaxTagReadHistoryRecords.Anchor = AnchorStyles.Left
        numMaxTagReadHistoryRecords.Font = New Font("Segoe UI", 9.75F)
        numMaxTagReadHistoryRecords.Increment = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxTagReadHistoryRecords.Location = New Point(163, 128)
        numMaxTagReadHistoryRecords.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        numMaxTagReadHistoryRecords.Minimum = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxTagReadHistoryRecords.Name = "numMaxTagReadHistoryRecords"
        numMaxTagReadHistoryRecords.Size = New Size(110, 25)
        numMaxTagReadHistoryRecords.TabIndex = 7
        numMaxTagReadHistoryRecords.Value = New Decimal(New Integer() {500000, 0, 0, 0})
        '
        ' lblMaxTagReadHistoryUnits
        '
        lblMaxTagReadHistoryUnits.Anchor = AnchorStyles.Left
        lblMaxTagReadHistoryUnits.AutoSize = True
        lblMaxTagReadHistoryUnits.Font = New Font("Segoe UI", 9.75F)
        lblMaxTagReadHistoryUnits.ForeColor = Color.Gray
        lblMaxTagReadHistoryUnits.Location = New Point(283, 131)
        lblMaxTagReadHistoryUnits.Name = "lblMaxTagReadHistoryUnits"
        lblMaxTagReadHistoryUnits.Size = New Size(220, 17)
        lblMaxTagReadHistoryUnits.TabIndex = 8
        lblMaxTagReadHistoryUnits.Tag = "DbRecordsUnits"
        lblMaxTagReadHistoryUnits.Text = "records  (1,000 - 1,000,000)"
        '
        ' lblMaxTagWriteHistoryCaption
        '
        lblMaxTagWriteHistoryCaption.Anchor = AnchorStyles.Left
        lblMaxTagWriteHistoryCaption.AutoSize = True
        lblMaxTagWriteHistoryCaption.Font = New Font("Segoe UI", 9.75F)
        lblMaxTagWriteHistoryCaption.Location = New Point(3, 171)
        lblMaxTagWriteHistoryCaption.Name = "lblMaxTagWriteHistoryCaption"
        lblMaxTagWriteHistoryCaption.Size = New Size(250, 17)
        lblMaxTagWriteHistoryCaption.TabIndex = 9
        lblMaxTagWriteHistoryCaption.Tag = "DbMaxTagWriteHistoryLabel"
        lblMaxTagWriteHistoryCaption.Text = "Maximum Tag Write History Records"
        '
        ' numMaxTagWriteHistoryRecords
        '
        numMaxTagWriteHistoryRecords.Anchor = AnchorStyles.Left
        numMaxTagWriteHistoryRecords.Font = New Font("Segoe UI", 9.75F)
        numMaxTagWriteHistoryRecords.Increment = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxTagWriteHistoryRecords.Location = New Point(163, 168)
        numMaxTagWriteHistoryRecords.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        numMaxTagWriteHistoryRecords.Minimum = New Decimal(New Integer() {1000, 0, 0, 0})
        numMaxTagWriteHistoryRecords.Name = "numMaxTagWriteHistoryRecords"
        numMaxTagWriteHistoryRecords.Size = New Size(110, 25)
        numMaxTagWriteHistoryRecords.TabIndex = 10
        numMaxTagWriteHistoryRecords.Value = New Decimal(New Integer() {500000, 0, 0, 0})
        '
        ' lblMaxTagWriteHistoryUnits
        '
        lblMaxTagWriteHistoryUnits.Anchor = AnchorStyles.Left
        lblMaxTagWriteHistoryUnits.AutoSize = True
        lblMaxTagWriteHistoryUnits.Font = New Font("Segoe UI", 9.75F)
        lblMaxTagWriteHistoryUnits.ForeColor = Color.Gray
        lblMaxTagWriteHistoryUnits.Location = New Point(283, 171)
        lblMaxTagWriteHistoryUnits.Name = "lblMaxTagWriteHistoryUnits"
        lblMaxTagWriteHistoryUnits.Size = New Size(220, 17)
        lblMaxTagWriteHistoryUnits.TabIndex = 11
        lblMaxTagWriteHistoryUnits.Tag = "DbRecordsUnits"
        lblMaxTagWriteHistoryUnits.Text = "records  (1,000 - 1,000,000)"
        '
        ' chkWalModeEnabled
        '
        chkWalModeEnabled.Anchor = AnchorStyles.Left
        chkWalModeEnabled.AutoSize = True
        chkWalModeEnabled.Font = New Font("Segoe UI", 9.75F)
        chkWalModeEnabled.Location = New Point(3, 208)
        chkWalModeEnabled.Name = "chkWalModeEnabled"
        chkWalModeEnabled.Size = New Size(150, 24)
        chkWalModeEnabled.TabIndex = 12
        chkWalModeEnabled.Tag = "DbWalMode"
        chkWalModeEnabled.Text = "Enable WAL Mode"
        '
        ' lblWalModeNote
        '
        lblWalModeNote.Anchor = AnchorStyles.Left
        lblWalModeNote.AutoSize = True
        lblWalModeNote.Font = New Font("Segoe UI", 8.5F, FontStyle.Italic)
        lblWalModeNote.ForeColor = Color.Gray
        lblWalModeNote.Location = New Point(3, 251)
        lblWalModeNote.Name = "lblWalModeNote"
        lblWalModeNote.Size = New Size(320, 14)
        lblWalModeNote.TabIndex = 13
        lblWalModeNote.Tag = "DbRestartNote"
        lblWalModeNote.Text = "Changes take effect the next time the application starts."
        '
        ' chkForeignKeysEnabled
        '
        chkForeignKeysEnabled.Anchor = AnchorStyles.Left
        chkForeignKeysEnabled.AutoSize = True
        chkForeignKeysEnabled.Font = New Font("Segoe UI", 9.75F)
        chkForeignKeysEnabled.Location = New Point(3, 288)
        chkForeignKeysEnabled.Name = "chkForeignKeysEnabled"
        chkForeignKeysEnabled.Size = New Size(150, 24)
        chkForeignKeysEnabled.TabIndex = 14
        chkForeignKeysEnabled.Tag = "DbForeignKeys"
        chkForeignKeysEnabled.Text = "Enable Foreign Keys"
        '
        ' lblForeignKeysNote
        '
        lblForeignKeysNote.Anchor = AnchorStyles.Left
        lblForeignKeysNote.AutoSize = True
        lblForeignKeysNote.Font = New Font("Segoe UI", 8.5F, FontStyle.Italic)
        lblForeignKeysNote.ForeColor = Color.Gray
        lblForeignKeysNote.Location = New Point(3, 331)
        lblForeignKeysNote.Name = "lblForeignKeysNote"
        lblForeignKeysNote.Size = New Size(320, 14)
        lblForeignKeysNote.TabIndex = 15
        lblForeignKeysNote.Tag = "DbRestartNote"
        lblForeignKeysNote.Text = "Changes take effect the next time the application starts."
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 368)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 16
        '
        ' DatabaseSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "DatabaseSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        CType(numMaxRuntimeHistoryRecords, ComponentModel.ISupportInitialize).EndInit()
        CType(numMaxTagReadHistoryRecords, ComponentModel.ISupportInitialize).EndInit()
        CType(numMaxTagWriteHistoryRecords, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents lblDatabasePathCaption As Label
    Friend WithEvents lblDatabasePathValue As Label
    Friend WithEvents chkAutomaticCleanupEnabled As CheckBox
    Friend WithEvents lblMaxRuntimeHistoryCaption As Label
    Friend WithEvents numMaxRuntimeHistoryRecords As NumericUpDown
    Friend WithEvents lblMaxRuntimeHistoryUnits As Label
    Friend WithEvents lblMaxTagReadHistoryCaption As Label
    Friend WithEvents numMaxTagReadHistoryRecords As NumericUpDown
    Friend WithEvents lblMaxTagReadHistoryUnits As Label
    Friend WithEvents lblMaxTagWriteHistoryCaption As Label
    Friend WithEvents numMaxTagWriteHistoryRecords As NumericUpDown
    Friend WithEvents lblMaxTagWriteHistoryUnits As Label
    Friend WithEvents chkWalModeEnabled As CheckBox
    Friend WithEvents lblWalModeNote As Label
    Friend WithEvents chkForeignKeysEnabled As CheckBox
    Friend WithEvents lblForeignKeysNote As Label
    Friend WithEvents lblValidationError As Label

End Class
