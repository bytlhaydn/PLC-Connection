<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EmailSettingsControl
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
        chkEnabled = New CheckBox()
        lblHostCaption = New Label()
        txtSmtpHost = New TextBox()
        lblPortCaption = New Label()
        numSmtpPort = New NumericUpDown()
        chkUseSsl = New CheckBox()
        lblUsernameCaption = New Label()
        txtUsername = New TextBox()
        lblPasswordCaption = New Label()
        txtPassword = New TextBox()
        lblFromCaption = New Label()
        txtFromAddress = New TextBox()
        lblToCaption = New Label()
        txtToAddresses = New TextBox()
        lblToHint = New Label()
        lblSeverityCaption = New Label()
        cmbMinimumSeverity = New ComboBox()
        btnSendTestEmail = New Button()
        lblTestResult = New Label()
        lblValidationError = New Label()
        pnlFooter = New Panel()
        btnSaveEmailSettings = New Button()
        lblSaveStatus = New Label()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        tblFields.SuspendLayout()
        CType(numSmtpPort, ComponentModel.ISupportInitialize).BeginInit()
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
        lblPageDescription.Size = New Size(340, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PageEmailDescription"
        lblPageDescription.Text = "Send an email when an alarm is raised."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(300, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageEmailTitle"
        lblPageTitle.Text = "Email Notifications"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 2
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFields.Dock = DockStyle.Top
        tblFields.Location = New Point(0, 70)
        tblFields.Name = "tblFields"
        tblFields.Padding = New Padding(20, 16, 20, 0)
        tblFields.RowCount = 12
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 50.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 456)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(chkEnabled, 0, 0)
        tblFields.SetColumnSpan(chkEnabled, 2)
        tblFields.Controls.Add(lblHostCaption, 0, 1)
        tblFields.Controls.Add(txtSmtpHost, 1, 1)
        tblFields.Controls.Add(lblPortCaption, 0, 2)
        tblFields.Controls.Add(numSmtpPort, 1, 2)
        tblFields.Controls.Add(chkUseSsl, 1, 3)
        tblFields.Controls.Add(lblUsernameCaption, 0, 4)
        tblFields.Controls.Add(txtUsername, 1, 4)
        tblFields.Controls.Add(lblPasswordCaption, 0, 5)
        tblFields.Controls.Add(txtPassword, 1, 5)
        tblFields.Controls.Add(lblFromCaption, 0, 6)
        tblFields.Controls.Add(txtFromAddress, 1, 6)
        tblFields.Controls.Add(lblToCaption, 0, 7)
        tblFields.Controls.Add(txtToAddresses, 1, 7)
        tblFields.Controls.Add(lblToHint, 1, 8)
        tblFields.Controls.Add(lblSeverityCaption, 0, 9)
        tblFields.Controls.Add(cmbMinimumSeverity, 1, 9)
        tblFields.Controls.Add(btnSendTestEmail, 0, 10)
        tblFields.Controls.Add(lblTestResult, 1, 10)
        tblFields.Controls.Add(lblValidationError, 0, 11)
        tblFields.SetColumnSpan(lblValidationError, 2)
        '
        ' chkEnabled
        '
        chkEnabled.Anchor = AnchorStyles.Left
        chkEnabled.AutoSize = True
        chkEnabled.Font = New Font("Segoe UI", 9.75F)
        chkEnabled.Location = New Point(3, 5)
        chkEnabled.Name = "chkEnabled"
        chkEnabled.Size = New Size(260, 24)
        chkEnabled.TabIndex = 0
        chkEnabled.Tag = "EmailChkEnabled"
        chkEnabled.Text = "Enable email notifications for alarms"
        '
        ' lblHostCaption
        '
        lblHostCaption.Anchor = AnchorStyles.Left
        lblHostCaption.AutoSize = True
        lblHostCaption.Font = New Font("Segoe UI", 9.75F)
        lblHostCaption.Location = New Point(3, 45)
        lblHostCaption.Name = "lblHostCaption"
        lblHostCaption.Size = New Size(120, 17)
        lblHostCaption.TabIndex = 1
        lblHostCaption.Tag = "EmailLblHost"
        lblHostCaption.Text = "SMTP Host"
        '
        ' txtSmtpHost
        '
        txtSmtpHost.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtSmtpHost.Font = New Font("Segoe UI", 9.75F)
        txtSmtpHost.Location = New Point(163, 42)
        txtSmtpHost.Name = "txtSmtpHost"
        txtSmtpHost.Size = New Size(400, 25)
        txtSmtpHost.TabIndex = 2
        '
        ' lblPortCaption
        '
        lblPortCaption.Anchor = AnchorStyles.Left
        lblPortCaption.AutoSize = True
        lblPortCaption.Font = New Font("Segoe UI", 9.75F)
        lblPortCaption.Location = New Point(3, 85)
        lblPortCaption.Name = "lblPortCaption"
        lblPortCaption.Size = New Size(120, 17)
        lblPortCaption.TabIndex = 3
        lblPortCaption.Tag = "EmailLblPort"
        lblPortCaption.Text = "SMTP Port"
        '
        ' numSmtpPort
        '
        numSmtpPort.Anchor = AnchorStyles.Left
        numSmtpPort.Font = New Font("Segoe UI", 9.75F)
        numSmtpPort.Location = New Point(163, 82)
        numSmtpPort.Maximum = New Decimal(New Integer() {65535, 0, 0, 0})
        numSmtpPort.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numSmtpPort.Name = "numSmtpPort"
        numSmtpPort.Size = New Size(90, 25)
        numSmtpPort.TabIndex = 4
        numSmtpPort.Value = New Decimal(New Integer() {587, 0, 0, 0})
        '
        ' chkUseSsl
        '
        chkUseSsl.Anchor = AnchorStyles.Left
        chkUseSsl.AutoSize = True
        chkUseSsl.Checked = True
        chkUseSsl.CheckState = CheckState.Checked
        chkUseSsl.Font = New Font("Segoe UI", 9.75F)
        chkUseSsl.Location = New Point(163, 122)
        chkUseSsl.Name = "chkUseSsl"
        chkUseSsl.Size = New Size(200, 24)
        chkUseSsl.TabIndex = 5
        chkUseSsl.Tag = "EmailChkUseSsl"
        chkUseSsl.Text = "Use SSL / TLS"
        '
        ' lblUsernameCaption
        '
        lblUsernameCaption.Anchor = AnchorStyles.Left
        lblUsernameCaption.AutoSize = True
        lblUsernameCaption.Font = New Font("Segoe UI", 9.75F)
        lblUsernameCaption.Location = New Point(3, 165)
        lblUsernameCaption.Name = "lblUsernameCaption"
        lblUsernameCaption.Size = New Size(120, 17)
        lblUsernameCaption.TabIndex = 6
        lblUsernameCaption.Tag = "EmailLblUsername"
        lblUsernameCaption.Text = "Username"
        '
        ' txtUsername
        '
        txtUsername.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtUsername.Font = New Font("Segoe UI", 9.75F)
        txtUsername.Location = New Point(163, 162)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(400, 25)
        txtUsername.TabIndex = 7
        '
        ' lblPasswordCaption
        '
        lblPasswordCaption.Anchor = AnchorStyles.Left
        lblPasswordCaption.AutoSize = True
        lblPasswordCaption.Font = New Font("Segoe UI", 9.75F)
        lblPasswordCaption.Location = New Point(3, 205)
        lblPasswordCaption.Name = "lblPasswordCaption"
        lblPasswordCaption.Size = New Size(120, 17)
        lblPasswordCaption.TabIndex = 8
        lblPasswordCaption.Tag = "EmailLblPassword"
        lblPasswordCaption.Text = "Password"
        '
        ' txtPassword
        '
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.Font = New Font("Segoe UI", 9.75F)
        txtPassword.Location = New Point(163, 202)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(400, 25)
        txtPassword.TabIndex = 9
        '
        ' lblFromCaption
        '
        lblFromCaption.Anchor = AnchorStyles.Left
        lblFromCaption.AutoSize = True
        lblFromCaption.Font = New Font("Segoe UI", 9.75F)
        lblFromCaption.Location = New Point(3, 245)
        lblFromCaption.Name = "lblFromCaption"
        lblFromCaption.Size = New Size(120, 17)
        lblFromCaption.TabIndex = 10
        lblFromCaption.Tag = "EmailLblFrom"
        lblFromCaption.Text = "From Address"
        '
        ' txtFromAddress
        '
        txtFromAddress.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtFromAddress.Font = New Font("Segoe UI", 9.75F)
        txtFromAddress.Location = New Point(163, 242)
        txtFromAddress.Name = "txtFromAddress"
        txtFromAddress.Size = New Size(400, 25)
        txtFromAddress.TabIndex = 11
        '
        ' lblToCaption
        '
        lblToCaption.Anchor = AnchorStyles.Left
        lblToCaption.AutoSize = True
        lblToCaption.Font = New Font("Segoe UI", 9.75F)
        lblToCaption.Location = New Point(3, 285)
        lblToCaption.Name = "lblToCaption"
        lblToCaption.Size = New Size(120, 17)
        lblToCaption.TabIndex = 12
        lblToCaption.Tag = "EmailLblTo"
        lblToCaption.Text = "To Addresses"
        '
        ' txtToAddresses
        '
        txtToAddresses.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtToAddresses.Font = New Font("Segoe UI", 9.75F)
        txtToAddresses.Location = New Point(163, 282)
        txtToAddresses.Name = "txtToAddresses"
        txtToAddresses.Size = New Size(400, 25)
        txtToAddresses.TabIndex = 13
        '
        ' lblToHint
        '
        lblToHint.Anchor = AnchorStyles.Left
        lblToHint.AutoSize = True
        lblToHint.Font = New Font("Segoe UI", 8.25F, FontStyle.Italic)
        lblToHint.ForeColor = Color.Gray
        lblToHint.Location = New Point(163, 332)
        lblToHint.Name = "lblToHint"
        lblToHint.Size = New Size(300, 15)
        lblToHint.TabIndex = 14
        lblToHint.Tag = "EmailLblToHint"
        lblToHint.Text = "Separate multiple addresses with a semicolon (;)"
        '
        ' lblSeverityCaption
        '
        lblSeverityCaption.Anchor = AnchorStyles.Left
        lblSeverityCaption.AutoSize = True
        lblSeverityCaption.Font = New Font("Segoe UI", 9.75F)
        lblSeverityCaption.Location = New Point(3, 371)
        lblSeverityCaption.Name = "lblSeverityCaption"
        lblSeverityCaption.Size = New Size(150, 17)
        lblSeverityCaption.TabIndex = 15
        lblSeverityCaption.Tag = "EmailLblMinSeverity"
        lblSeverityCaption.Text = "Minimum Severity"
        '
        ' cmbMinimumSeverity
        '
        cmbMinimumSeverity.Anchor = AnchorStyles.Left
        cmbMinimumSeverity.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMinimumSeverity.Font = New Font("Segoe UI", 9.75F)
        cmbMinimumSeverity.Location = New Point(163, 368)
        cmbMinimumSeverity.Name = "cmbMinimumSeverity"
        cmbMinimumSeverity.Size = New Size(160, 25)
        cmbMinimumSeverity.TabIndex = 16
        '
        ' btnSendTestEmail
        '
        btnSendTestEmail.Anchor = AnchorStyles.Left
        btnSendTestEmail.Font = New Font("Segoe UI", 9.75F)
        btnSendTestEmail.Location = New Point(3, 411)
        btnSendTestEmail.Name = "btnSendTestEmail"
        btnSendTestEmail.Size = New Size(150, 30)
        btnSendTestEmail.TabIndex = 17
        btnSendTestEmail.Tag = "EmailBtnSendTest"
        btnSendTestEmail.Text = "Send Test Email"
        btnSendTestEmail.UseVisualStyleBackColor = True
        '
        ' lblTestResult
        '
        lblTestResult.Anchor = AnchorStyles.Left
        lblTestResult.AutoSize = True
        lblTestResult.Font = New Font("Segoe UI", 9.0F)
        lblTestResult.Location = New Point(163, 418)
        lblTestResult.Name = "lblTestResult"
        lblTestResult.Size = New Size(0, 15)
        lblTestResult.TabIndex = 18
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 449)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 19
        '
        ' pnlFooter
        '
        pnlFooter.BackColor = Color.White
        pnlFooter.Controls.Add(lblSaveStatus)
        pnlFooter.Controls.Add(btnSaveEmailSettings)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Height = 60
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Padding = New Padding(20, 12, 20, 12)
        pnlFooter.TabIndex = 2
        '
        ' btnSaveEmailSettings
        '
        btnSaveEmailSettings.BackColor = AppColors.Primary
        btnSaveEmailSettings.Cursor = Cursors.Hand
        btnSaveEmailSettings.Dock = DockStyle.Left
        btnSaveEmailSettings.FlatStyle = FlatStyle.Flat
        btnSaveEmailSettings.Font = New Font("Segoe UI", 9.0F)
        btnSaveEmailSettings.ForeColor = Color.White
        btnSaveEmailSettings.Name = "btnSaveEmailSettings"
        btnSaveEmailSettings.Tag = "BtnApply"
        btnSaveEmailSettings.Text = "Apply"
        btnSaveEmailSettings.UseVisualStyleBackColor = False
        btnSaveEmailSettings.Width = 130
        '
        ' lblSaveStatus
        '
        lblSaveStatus.Dock = DockStyle.Fill
        lblSaveStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblSaveStatus.Name = "lblSaveStatus"
        lblSaveStatus.Padding = New Padding(16, 8, 0, 0)
        lblSaveStatus.TabIndex = 1
        '
        ' EmailSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Controls.Add(pnlFooter)
        Name = "EmailSettingsControl"
        Size = New Size(800, 600)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        pnlFooter.ResumeLayout(False)
        CType(numSmtpPort, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents chkEnabled As CheckBox
    Friend WithEvents lblHostCaption As Label
    Friend WithEvents txtSmtpHost As TextBox
    Friend WithEvents lblPortCaption As Label
    Friend WithEvents numSmtpPort As NumericUpDown
    Friend WithEvents chkUseSsl As CheckBox
    Friend WithEvents lblUsernameCaption As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPasswordCaption As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblFromCaption As Label
    Friend WithEvents txtFromAddress As TextBox
    Friend WithEvents lblToCaption As Label
    Friend WithEvents txtToAddresses As TextBox
    Friend WithEvents lblToHint As Label
    Friend WithEvents lblSeverityCaption As Label
    Friend WithEvents cmbMinimumSeverity As ComboBox
    Friend WithEvents btnSendTestEmail As Button
    Friend WithEvents lblTestResult As Label
    Friend WithEvents lblValidationError As Label
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents btnSaveEmailSettings As Button
    Friend WithEvents lblSaveStatus As Label

End Class
