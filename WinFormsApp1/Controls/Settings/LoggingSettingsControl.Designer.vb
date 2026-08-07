<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoggingSettingsControl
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
        chkFileLoggingEnabled = New CheckBox()
        lblLogLevelCaption = New Label()
        cboLogLevel = New ComboBox()
        lblMaxLogFileSizeCaption = New Label()
        numMaxLogFileSize = New NumericUpDown()
        lblMaxLogFileSizeUnits = New Label()
        lblMaxLogFilesCaption = New Label()
        numMaxLogFiles = New NumericUpDown()
        lblMaxLogFilesUnits = New Label()
        chkAutoFlush = New CheckBox()
        lblValidationError = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
        CType(numMaxLogFileSize, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMaxLogFiles, ComponentModel.ISupportInitialize).BeginInit()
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
        lblPageDescription.Size = New Size(300, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PageLoggingDescription"
        lblPageDescription.Text = "Log file level, size, and retention."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(130, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageLoggingTitle"
        lblPageTitle.Text = "Logging"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 3
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFields.Dock = DockStyle.Top
        tblFields.Location = New Point(0, 70)
        tblFields.Name = "tblFields"
        tblFields.Padding = New Padding(20, 20, 20, 0)
        tblFields.RowCount = 6
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 220)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(chkFileLoggingEnabled, 0, 0)
        tblFields.SetColumnSpan(chkFileLoggingEnabled, 3)
        tblFields.Controls.Add(lblLogLevelCaption, 0, 1)
        tblFields.Controls.Add(cboLogLevel, 1, 1)
        tblFields.Controls.Add(lblMaxLogFileSizeCaption, 0, 2)
        tblFields.Controls.Add(numMaxLogFileSize, 1, 2)
        tblFields.Controls.Add(lblMaxLogFileSizeUnits, 2, 2)
        tblFields.Controls.Add(lblMaxLogFilesCaption, 0, 3)
        tblFields.Controls.Add(numMaxLogFiles, 1, 3)
        tblFields.Controls.Add(lblMaxLogFilesUnits, 2, 3)
        tblFields.Controls.Add(chkAutoFlush, 0, 4)
        tblFields.SetColumnSpan(chkAutoFlush, 3)
        tblFields.Controls.Add(lblValidationError, 0, 5)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' chkFileLoggingEnabled
        '
        chkFileLoggingEnabled.Anchor = AnchorStyles.Left
        chkFileLoggingEnabled.AutoSize = True
        chkFileLoggingEnabled.Font = New Font("Segoe UI", 9.75F)
        chkFileLoggingEnabled.Location = New Point(3, 8)
        chkFileLoggingEnabled.Name = "chkFileLoggingEnabled"
        chkFileLoggingEnabled.Size = New Size(150, 24)
        chkFileLoggingEnabled.TabIndex = 0
        chkFileLoggingEnabled.Tag = "LoggingEnableFileLogging"
        chkFileLoggingEnabled.Text = "Enable File Logging"
        '
        ' lblLogLevelCaption
        '
        lblLogLevelCaption.Anchor = AnchorStyles.Left
        lblLogLevelCaption.AutoSize = True
        lblLogLevelCaption.Font = New Font("Segoe UI", 9.75F)
        lblLogLevelCaption.Location = New Point(3, 51)
        lblLogLevelCaption.Name = "lblLogLevelCaption"
        lblLogLevelCaption.Size = New Size(80, 17)
        lblLogLevelCaption.TabIndex = 1
        lblLogLevelCaption.Tag = "LoggingLogLevelLabel"
        lblLogLevelCaption.Text = "Log Level"
        '
        ' cboLogLevel
        '
        cboLogLevel.Anchor = AnchorStyles.Left
        cboLogLevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboLogLevel.Font = New Font("Segoe UI", 9.75F)
        cboLogLevel.Location = New Point(163, 47)
        cboLogLevel.Name = "cboLogLevel"
        cboLogLevel.Size = New Size(150, 25)
        cboLogLevel.TabIndex = 2
        '
        ' lblMaxLogFileSizeCaption
        '
        lblMaxLogFileSizeCaption.Anchor = AnchorStyles.Left
        lblMaxLogFileSizeCaption.AutoSize = True
        lblMaxLogFileSizeCaption.Font = New Font("Segoe UI", 9.75F)
        lblMaxLogFileSizeCaption.Location = New Point(3, 91)
        lblMaxLogFileSizeCaption.Name = "lblMaxLogFileSizeCaption"
        lblMaxLogFileSizeCaption.Size = New Size(190, 17)
        lblMaxLogFileSizeCaption.TabIndex = 3
        lblMaxLogFileSizeCaption.Tag = "LoggingMaxFileSizeLabel"
        lblMaxLogFileSizeCaption.Text = "Maximum Log File Size"
        '
        ' numMaxLogFileSize
        '
        numMaxLogFileSize.Anchor = AnchorStyles.Left
        numMaxLogFileSize.Font = New Font("Segoe UI", 9.75F)
        numMaxLogFileSize.Location = New Point(163, 88)
        numMaxLogFileSize.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        numMaxLogFileSize.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numMaxLogFileSize.Name = "numMaxLogFileSize"
        numMaxLogFileSize.Size = New Size(90, 25)
        numMaxLogFileSize.TabIndex = 4
        numMaxLogFileSize.Value = New Decimal(New Integer() {20, 0, 0, 0})
        '
        ' lblMaxLogFileSizeUnits
        '
        lblMaxLogFileSizeUnits.Anchor = AnchorStyles.Left
        lblMaxLogFileSizeUnits.AutoSize = True
        lblMaxLogFileSizeUnits.Font = New Font("Segoe UI", 9.75F)
        lblMaxLogFileSizeUnits.ForeColor = Color.Gray
        lblMaxLogFileSizeUnits.Location = New Point(283, 91)
        lblMaxLogFileSizeUnits.Name = "lblMaxLogFileSizeUnits"
        lblMaxLogFileSizeUnits.Size = New Size(150, 17)
        lblMaxLogFileSizeUnits.TabIndex = 5
        lblMaxLogFileSizeUnits.Tag = "LoggingMaxFileSizeUnits"
        lblMaxLogFileSizeUnits.Text = "MB  (1 - 500)"
        '
        ' lblMaxLogFilesCaption
        '
        lblMaxLogFilesCaption.Anchor = AnchorStyles.Left
        lblMaxLogFilesCaption.AutoSize = True
        lblMaxLogFilesCaption.Font = New Font("Segoe UI", 9.75F)
        lblMaxLogFilesCaption.Location = New Point(3, 131)
        lblMaxLogFilesCaption.Name = "lblMaxLogFilesCaption"
        lblMaxLogFilesCaption.Size = New Size(150, 17)
        lblMaxLogFilesCaption.TabIndex = 6
        lblMaxLogFilesCaption.Tag = "LoggingMaxFilesLabel"
        lblMaxLogFilesCaption.Text = "Maximum Log Files"
        '
        ' numMaxLogFiles
        '
        numMaxLogFiles.Anchor = AnchorStyles.Left
        numMaxLogFiles.Font = New Font("Segoe UI", 9.75F)
        numMaxLogFiles.Location = New Point(163, 128)
        numMaxLogFiles.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        numMaxLogFiles.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numMaxLogFiles.Name = "numMaxLogFiles"
        numMaxLogFiles.Size = New Size(90, 25)
        numMaxLogFiles.TabIndex = 7
        numMaxLogFiles.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        ' lblMaxLogFilesUnits
        '
        lblMaxLogFilesUnits.Anchor = AnchorStyles.Left
        lblMaxLogFilesUnits.AutoSize = True
        lblMaxLogFilesUnits.Font = New Font("Segoe UI", 9.75F)
        lblMaxLogFilesUnits.ForeColor = Color.Gray
        lblMaxLogFilesUnits.Location = New Point(283, 131)
        lblMaxLogFilesUnits.Name = "lblMaxLogFilesUnits"
        lblMaxLogFilesUnits.Size = New Size(150, 17)
        lblMaxLogFilesUnits.TabIndex = 8
        lblMaxLogFilesUnits.Tag = "LoggingMaxFilesUnits"
        lblMaxLogFilesUnits.Text = "files  (1 - 100)"
        '
        ' chkAutoFlush
        '
        chkAutoFlush.Anchor = AnchorStyles.Left
        chkAutoFlush.AutoSize = True
        chkAutoFlush.Font = New Font("Segoe UI", 9.75F)
        chkAutoFlush.Location = New Point(3, 168)
        chkAutoFlush.Name = "chkAutoFlush"
        chkAutoFlush.Size = New Size(140, 24)
        chkAutoFlush.TabIndex = 9
        chkAutoFlush.Tag = "LoggingAutoFlush"
        chkAutoFlush.Text = "Auto Flush Log File"
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 208)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 10
        '
        ' LoggingSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "LoggingSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        CType(numMaxLogFileSize, ComponentModel.ISupportInitialize).EndInit()
        CType(numMaxLogFiles, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents chkFileLoggingEnabled As CheckBox
    Friend WithEvents lblLogLevelCaption As Label
    Friend WithEvents cboLogLevel As ComboBox
    Friend WithEvents lblMaxLogFileSizeCaption As Label
    Friend WithEvents numMaxLogFileSize As NumericUpDown
    Friend WithEvents lblMaxLogFileSizeUnits As Label
    Friend WithEvents lblMaxLogFilesCaption As Label
    Friend WithEvents numMaxLogFiles As NumericUpDown
    Friend WithEvents lblMaxLogFilesUnits As Label
    Friend WithEvents chkAutoFlush As CheckBox
    Friend WithEvents lblValidationError As Label

End Class
