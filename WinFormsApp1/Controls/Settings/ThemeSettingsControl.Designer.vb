<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ThemeSettingsControl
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
        lblThemeCaption = New Label()
        cboTheme = New ComboBox()
        chkFollowSystemTheme = New CheckBox()
        lblValidationError = New Label()
        lblPreviewResolved = New Label()
        pnlPreviewOuter = New Panel()
        pnlPreviewBody = New Panel()
        lblPreviewText = New Label()
        lblPreviewMuted = New Label()
        txtPreviewInput = New TextBox()
        btnPreviewButton = New Button()
        pnlPreviewHeader = New Panel()
        lblPreviewTitle = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
        pnlPreviewOuter.SuspendLayout()
        pnlPreviewBody.SuspendLayout()
        pnlPreviewHeader.SuspendLayout()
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
        lblPageDescription.Tag = "PageThemeDescription"
        lblPageDescription.Text = "Application color theme and preview."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(100, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageThemeTitle"
        lblPageTitle.Text = "Theme"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 3
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFields.Dock = DockStyle.Top
        tblFields.Location = New Point(0, 70)
        tblFields.Name = "tblFields"
        tblFields.Padding = New Padding(20, 20, 20, 0)
        tblFields.RowCount = 3
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 110)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(lblThemeCaption, 0, 0)
        tblFields.Controls.Add(cboTheme, 1, 0)
        tblFields.Controls.Add(chkFollowSystemTheme, 0, 1)
        tblFields.SetColumnSpan(chkFollowSystemTheme, 3)
        tblFields.Controls.Add(lblValidationError, 0, 2)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' lblThemeCaption
        '
        lblThemeCaption.Anchor = AnchorStyles.Left
        lblThemeCaption.AutoSize = True
        lblThemeCaption.Font = New Font("Segoe UI", 9.75F)
        lblThemeCaption.Location = New Point(3, 11)
        lblThemeCaption.Name = "lblThemeCaption"
        lblThemeCaption.Size = New Size(90, 17)
        lblThemeCaption.TabIndex = 0
        lblThemeCaption.Tag = "ThemeFieldLabel"
        lblThemeCaption.Text = "Theme"
        '
        ' cboTheme
        '
        cboTheme.Anchor = AnchorStyles.Left
        cboTheme.DropDownStyle = ComboBoxStyle.DropDownList
        cboTheme.Font = New Font("Segoe UI", 9.75F)
        cboTheme.Location = New Point(163, 7)
        cboTheme.Name = "cboTheme"
        cboTheme.Size = New Size(150, 25)
        cboTheme.TabIndex = 1
        '
        ' chkFollowSystemTheme
        '
        chkFollowSystemTheme.Anchor = AnchorStyles.Left
        chkFollowSystemTheme.AutoSize = True
        chkFollowSystemTheme.Font = New Font("Segoe UI", 9.75F)
        chkFollowSystemTheme.Location = New Point(3, 48)
        chkFollowSystemTheme.Name = "chkFollowSystemTheme"
        chkFollowSystemTheme.Size = New Size(220, 24)
        chkFollowSystemTheme.TabIndex = 2
        chkFollowSystemTheme.Tag = "ThemeFollowSystemCheckbox"
        chkFollowSystemTheme.Text = "Always Follow System Theme"
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 88)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 3
        '
        ' lblPreviewResolved
        '
        lblPreviewResolved.AutoSize = True
        lblPreviewResolved.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblPreviewResolved.ForeColor = Color.DimGray
        lblPreviewResolved.Location = New Point(23, 200)
        lblPreviewResolved.Name = "lblPreviewResolved"
        lblPreviewResolved.Size = New Size(160, 17)
        lblPreviewResolved.TabIndex = 2
        lblPreviewResolved.Text = "Preview (Light)"
        '
        ' pnlPreviewOuter
        '
        pnlPreviewOuter.BorderStyle = BorderStyle.FixedSingle
        pnlPreviewOuter.Controls.Add(pnlPreviewBody)
        pnlPreviewOuter.Controls.Add(pnlPreviewHeader)
        pnlPreviewOuter.Location = New Point(23, 222)
        pnlPreviewOuter.Name = "pnlPreviewOuter"
        pnlPreviewOuter.Size = New Size(360, 160)
        pnlPreviewOuter.TabIndex = 3
        '
        ' pnlPreviewHeader
        '
        pnlPreviewHeader.Controls.Add(lblPreviewTitle)
        pnlPreviewHeader.Dock = DockStyle.Top
        pnlPreviewHeader.Location = New Point(0, 0)
        pnlPreviewHeader.Name = "pnlPreviewHeader"
        pnlPreviewHeader.Size = New Size(358, 36)
        pnlPreviewHeader.TabIndex = 0
        '
        ' lblPreviewTitle
        '
        lblPreviewTitle.AutoSize = True
        lblPreviewTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblPreviewTitle.Location = New Point(12, 9)
        lblPreviewTitle.Name = "lblPreviewTitle"
        lblPreviewTitle.Size = New Size(110, 19)
        lblPreviewTitle.TabIndex = 0
        lblPreviewTitle.Tag = "ThemePreviewSampleHeader"
        lblPreviewTitle.Text = "Sample Header"
        '
        ' pnlPreviewBody
        '
        pnlPreviewBody.Controls.Add(btnPreviewButton)
        pnlPreviewBody.Controls.Add(txtPreviewInput)
        pnlPreviewBody.Controls.Add(lblPreviewMuted)
        pnlPreviewBody.Controls.Add(lblPreviewText)
        pnlPreviewBody.Dock = DockStyle.Fill
        pnlPreviewBody.Location = New Point(0, 36)
        pnlPreviewBody.Name = "pnlPreviewBody"
        pnlPreviewBody.Size = New Size(358, 122)
        pnlPreviewBody.TabIndex = 1
        '
        ' lblPreviewText
        '
        lblPreviewText.AutoSize = True
        lblPreviewText.Font = New Font("Segoe UI", 9.75F)
        lblPreviewText.Location = New Point(12, 10)
        lblPreviewText.Name = "lblPreviewText"
        lblPreviewText.Size = New Size(110, 17)
        lblPreviewText.TabIndex = 0
        lblPreviewText.Tag = "ThemePreviewSampleBody"
        lblPreviewText.Text = "Sample body text"
        '
        ' lblPreviewMuted
        '
        lblPreviewMuted.AutoSize = True
        lblPreviewMuted.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPreviewMuted.Location = New Point(12, 32)
        lblPreviewMuted.Name = "lblPreviewMuted"
        lblPreviewMuted.Size = New Size(150, 15)
        lblPreviewMuted.TabIndex = 1
        lblPreviewMuted.Tag = "ThemePreviewMutedText"
        lblPreviewMuted.Text = "Muted description text"
        '
        ' txtPreviewInput
        '
        txtPreviewInput.Font = New Font("Segoe UI", 9.75F)
        txtPreviewInput.Location = New Point(12, 60)
        txtPreviewInput.Name = "txtPreviewInput"
        txtPreviewInput.Size = New Size(150, 25)
        txtPreviewInput.TabIndex = 2
        txtPreviewInput.Tag = "ThemePreviewSampleInput"
        txtPreviewInput.Text = "Sample input"
        '
        ' btnPreviewButton
        '
        btnPreviewButton.Font = New Font("Segoe UI", 9.75F)
        btnPreviewButton.Location = New Point(180, 59)
        btnPreviewButton.Name = "btnPreviewButton"
        btnPreviewButton.Size = New Size(110, 27)
        btnPreviewButton.TabIndex = 3
        btnPreviewButton.Tag = "ThemePreviewSampleButton"
        btnPreviewButton.Text = "Sample Button"
        btnPreviewButton.UseVisualStyleBackColor = False
        '
        ' ThemeSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(pnlPreviewOuter)
        Controls.Add(lblPreviewResolved)
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "ThemeSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        pnlPreviewOuter.ResumeLayout(False)
        pnlPreviewBody.ResumeLayout(False)
        pnlPreviewBody.PerformLayout()
        pnlPreviewHeader.ResumeLayout(False)
        pnlPreviewHeader.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents lblThemeCaption As Label
    Friend WithEvents cboTheme As ComboBox
    Friend WithEvents chkFollowSystemTheme As CheckBox
    Friend WithEvents lblValidationError As Label
    Friend WithEvents lblPreviewResolved As Label
    Friend WithEvents pnlPreviewOuter As Panel
    Friend WithEvents pnlPreviewHeader As Panel
    Friend WithEvents lblPreviewTitle As Label
    Friend WithEvents pnlPreviewBody As Panel
    Friend WithEvents lblPreviewText As Label
    Friend WithEvents lblPreviewMuted As Label
    Friend WithEvents txtPreviewInput As TextBox
    Friend WithEvents btnPreviewButton As Button

End Class
