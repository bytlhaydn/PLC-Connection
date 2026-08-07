<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BackupSettingsControl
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
        grpConfig = New GroupBox()
        chkEnabled = New CheckBox()
        chkBackupOnExit = New CheckBox()
        lblDirectory = New Label()
        txtDirectory = New TextBox()
        btnBrowseDirectory = New Button()
        lblMaxCount = New Label()
        numMaxCount = New NumericUpDown()
        grpManual = New GroupBox()
        btnPerformBackup = New Button()
        lblStatus = New Label()
        grpHistory = New GroupBox()
        dgvHistory = New DataGridView()
        colBackupName = New DataGridViewTextBoxColumn()
        colBackupDate = New DataGridViewTextBoxColumn()
        colBackupSize = New DataGridViewTextBoxColumn()
        btnRestoreBackup = New Button()
        btnRefreshHistory = New Button()
        lblValidationError = New Label()
        fbdBrowse = New FolderBrowserDialog()
        grpConfig.SuspendLayout()
        CType(numMaxCount, ComponentModel.ISupportInitialize).BeginInit()
        grpManual.SuspendLayout()
        grpHistory.SuspendLayout()
        CType(dgvHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' grpConfig
        '
        grpConfig.Controls.Add(chkEnabled)
        grpConfig.Controls.Add(chkBackupOnExit)
        grpConfig.Controls.Add(lblDirectory)
        grpConfig.Controls.Add(txtDirectory)
        grpConfig.Controls.Add(btnBrowseDirectory)
        grpConfig.Controls.Add(lblMaxCount)
        grpConfig.Controls.Add(numMaxCount)
        grpConfig.Location = New Point(20, 15)
        grpConfig.Name = "grpConfig"
        grpConfig.Size = New Size(540, 170)
        grpConfig.TabIndex = 0
        grpConfig.TabStop = False
        grpConfig.Tag = "BackupGrpConfig"
        grpConfig.Text = "Backup Configuration"
        '
        ' chkEnabled
        '
        chkEnabled.AutoSize = True
        chkEnabled.Location = New Point(20, 28)
        chkEnabled.Name = "chkEnabled"
        chkEnabled.Size = New Size(162, 19)
        chkEnabled.TabIndex = 0
        chkEnabled.Tag = "BackupChkEnabled"
        chkEnabled.Text = "Enable Automatic Backup"
        '
        ' chkBackupOnExit
        '
        chkBackupOnExit.AutoSize = True
        chkBackupOnExit.Location = New Point(220, 28)
        chkBackupOnExit.Name = "chkBackupOnExit"
        chkBackupOnExit.Size = New Size(194, 19)
        chkBackupOnExit.TabIndex = 1
        chkBackupOnExit.Tag = "BackupChkOnExit"
        chkBackupOnExit.Text = "Backup Before Application Exit"
        '
        ' lblDirectory
        '
        lblDirectory.AutoSize = True
        lblDirectory.Location = New Point(20, 65)
        lblDirectory.Name = "lblDirectory"
        lblDirectory.Size = New Size(100, 15)
        lblDirectory.TabIndex = 2
        lblDirectory.Tag = "BackupLblDirectory"
        lblDirectory.Text = "Backup Directory:"
        '
        ' txtDirectory
        '
        txtDirectory.Location = New Point(20, 85)
        txtDirectory.Name = "txtDirectory"
        txtDirectory.Size = New Size(390, 23)
        txtDirectory.TabIndex = 3
        '
        ' btnBrowseDirectory
        '
        btnBrowseDirectory.Location = New Point(420, 84)
        btnBrowseDirectory.Name = "btnBrowseDirectory"
        btnBrowseDirectory.Size = New Size(100, 25)
        btnBrowseDirectory.TabIndex = 4
        btnBrowseDirectory.Tag = "BackupBtnBrowse"
        btnBrowseDirectory.Text = "Browse..."
        btnBrowseDirectory.UseVisualStyleBackColor = True
        '
        ' lblMaxCount
        '
        lblMaxCount.AutoSize = True
        lblMaxCount.Location = New Point(20, 128)
        lblMaxCount.Name = "lblMaxCount"
        lblMaxCount.Size = New Size(137, 15)
        lblMaxCount.TabIndex = 5
        lblMaxCount.Tag = "BackupLblMaxCount"
        lblMaxCount.Text = "Maximum Backup Count:"
        '
        ' numMaxCount
        '
        numMaxCount.Location = New Point(170, 125)
        numMaxCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numMaxCount.Name = "numMaxCount"
        numMaxCount.Size = New Size(80, 23)
        numMaxCount.TabIndex = 6
        numMaxCount.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        ' grpManual
        '
        grpManual.Controls.Add(btnPerformBackup)
        grpManual.Controls.Add(lblStatus)
        grpManual.Location = New Point(20, 195)
        grpManual.Name = "grpManual"
        grpManual.Size = New Size(540, 75)
        grpManual.TabIndex = 1
        grpManual.TabStop = False
        grpManual.Tag = "BackupGrpManual"
        grpManual.Text = "Manual Backup"
        '
        ' btnPerformBackup
        '
        btnPerformBackup.Location = New Point(20, 28)
        btnPerformBackup.Name = "btnPerformBackup"
        btnPerformBackup.Size = New Size(150, 30)
        btnPerformBackup.TabIndex = 0
        btnPerformBackup.Tag = "BackupBtnCreateNow"
        btnPerformBackup.Text = "Create Backup Now"
        btnPerformBackup.UseVisualStyleBackColor = True
        '
        ' lblStatus
        '
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(185, 35)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(0, 15)
        lblStatus.TabIndex = 1
        '
        ' grpHistory
        '
        grpHistory.Controls.Add(dgvHistory)
        grpHistory.Controls.Add(btnRestoreBackup)
        grpHistory.Controls.Add(btnRefreshHistory)
        grpHistory.Location = New Point(20, 280)
        grpHistory.Name = "grpHistory"
        grpHistory.Size = New Size(540, 230)
        grpHistory.TabIndex = 2
        grpHistory.TabStop = False
        grpHistory.Tag = "BackupGrpHistory"
        grpHistory.Text = "Backup History"
        '
        ' dgvHistory
        '
        dgvHistory.AllowUserToAddRows = False
        dgvHistory.AllowUserToDeleteRows = False
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvHistory.BackgroundColor = Color.White
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHistory.Columns.AddRange(New DataGridViewColumn() {colBackupName, colBackupDate, colBackupSize})
        dgvHistory.Location = New Point(20, 25)
        dgvHistory.MultiSelect = False
        dgvHistory.Name = "dgvHistory"
        dgvHistory.ReadOnly = True
        dgvHistory.RowHeadersVisible = False
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistory.Size = New Size(500, 155)
        dgvHistory.TabIndex = 0
        '
        ' colBackupName
        '
        colBackupName.HeaderText = "Backup Name"
        colBackupName.Name = "colBackupName"
        colBackupName.ReadOnly = True
        colBackupName.Tag = "BackupColName"
        '
        ' colBackupDate
        '
        colBackupDate.HeaderText = "Date Created"
        colBackupDate.Name = "colBackupDate"
        colBackupDate.ReadOnly = True
        colBackupDate.Tag = "BackupColDate"
        '
        ' colBackupSize
        '
        colBackupSize.HeaderText = "Size"
        colBackupSize.Name = "colBackupSize"
        colBackupSize.ReadOnly = True
        colBackupSize.Tag = "BackupColSize"
        '
        ' btnRestoreBackup
        '
        btnRestoreBackup.Location = New Point(230, 190)
        btnRestoreBackup.Name = "btnRestoreBackup"
        btnRestoreBackup.Size = New Size(150, 28)
        btnRestoreBackup.TabIndex = 1
        btnRestoreBackup.Tag = "BackupBtnRestore"
        btnRestoreBackup.Text = "Restore Backup"
        btnRestoreBackup.UseVisualStyleBackColor = True
        '
        ' btnRefreshHistory
        '
        btnRefreshHistory.Location = New Point(390, 190)
        btnRefreshHistory.Name = "btnRefreshHistory"
        btnRefreshHistory.Size = New Size(130, 28)
        btnRefreshHistory.TabIndex = 2
        btnRefreshHistory.Tag = "BackupBtnRefreshHistory"
        btnRefreshHistory.Text = "Refresh History"
        btnRefreshHistory.UseVisualStyleBackColor = True
        '
        ' lblValidationError
        '
        lblValidationError.AutoSize = True
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(20, 520)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 3
        '
        ' BackupSettingsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(grpConfig)
        Controls.Add(grpManual)
        Controls.Add(grpHistory)
        Controls.Add(lblValidationError)
        Name = "BackupSettingsControl"
        Size = New Size(580, 555)
        grpConfig.ResumeLayout(False)
        grpConfig.PerformLayout()
        CType(numMaxCount, ComponentModel.ISupportInitialize).EndInit()
        grpManual.ResumeLayout(False)
        grpManual.PerformLayout()
        grpHistory.ResumeLayout(False)
        CType(dgvHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpConfig As GroupBox
    Friend WithEvents chkEnabled As CheckBox
    Friend WithEvents chkBackupOnExit As CheckBox
    Friend WithEvents lblDirectory As Label
    Friend WithEvents txtDirectory As TextBox
    Friend WithEvents btnBrowseDirectory As Button
    Friend WithEvents lblMaxCount As Label
    Friend WithEvents numMaxCount As NumericUpDown
    Friend WithEvents grpManual As GroupBox
    Friend WithEvents btnPerformBackup As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents grpHistory As GroupBox
    Friend WithEvents dgvHistory As DataGridView
    Friend WithEvents colBackupName As DataGridViewTextBoxColumn
    Friend WithEvents colBackupDate As DataGridViewTextBoxColumn
    Friend WithEvents colBackupSize As DataGridViewTextBoxColumn
    Friend WithEvents btnRestoreBackup As Button
    Friend WithEvents btnRefreshHistory As Button
    Friend WithEvents lblValidationError As Label
    Friend WithEvents fbdBrowse As FolderBrowserDialog

End Class
