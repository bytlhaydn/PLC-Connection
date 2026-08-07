<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LanguageSettingsControl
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
        lblLanguageCaption = New Label()
        cboLanguage = New ComboBox()
        chkFollowSystemLanguage = New CheckBox()
        lblPreview = New Label()
        lblValidationError = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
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
        lblPageDescription.Tag = "PageLanguageDescription"
        lblPageDescription.Text = "Application language and preview."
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
        lblPageTitle.Tag = "PageLanguageTitle"
        lblPageTitle.Text = "Language"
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
        tblFields.RowCount = 4
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 150)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(lblLanguageCaption, 0, 0)
        tblFields.Controls.Add(cboLanguage, 1, 0)
        tblFields.Controls.Add(chkFollowSystemLanguage, 0, 1)
        tblFields.SetColumnSpan(chkFollowSystemLanguage, 3)
        tblFields.Controls.Add(lblPreview, 0, 2)
        tblFields.SetColumnSpan(lblPreview, 3)
        tblFields.Controls.Add(lblValidationError, 0, 3)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' lblLanguageCaption
        '
        lblLanguageCaption.Anchor = AnchorStyles.Left
        lblLanguageCaption.AutoSize = True
        lblLanguageCaption.Font = New Font("Segoe UI", 9.75F)
        lblLanguageCaption.Location = New Point(3, 11)
        lblLanguageCaption.Name = "lblLanguageCaption"
        lblLanguageCaption.Size = New Size(90, 17)
        lblLanguageCaption.TabIndex = 0
        lblLanguageCaption.Tag = "LabelLanguage"
        lblLanguageCaption.Text = "Language"
        '
        ' cboLanguage
        '
        cboLanguage.Anchor = AnchorStyles.Left
        cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList
        cboLanguage.Font = New Font("Segoe UI", 9.75F)
        cboLanguage.Location = New Point(163, 7)
        cboLanguage.Name = "cboLanguage"
        cboLanguage.Size = New Size(150, 25)
        cboLanguage.TabIndex = 1
        '
        ' chkFollowSystemLanguage
        '
        chkFollowSystemLanguage.Anchor = AnchorStyles.Left
        chkFollowSystemLanguage.AutoSize = True
        chkFollowSystemLanguage.Font = New Font("Segoe UI", 9.75F)
        chkFollowSystemLanguage.Location = New Point(3, 48)
        chkFollowSystemLanguage.Name = "chkFollowSystemLanguage"
        chkFollowSystemLanguage.Size = New Size(240, 24)
        chkFollowSystemLanguage.TabIndex = 2
        chkFollowSystemLanguage.Tag = "CheckboxFollowSystemLanguage"
        chkFollowSystemLanguage.Text = "Always Follow System Language"
        '
        ' lblPreview
        '
        lblPreview.Anchor = AnchorStyles.Left
        lblPreview.AutoSize = True
        lblPreview.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblPreview.ForeColor = Color.DimGray
        lblPreview.Location = New Point(3, 88)
        lblPreview.Name = "lblPreview"
        lblPreview.Size = New Size(160, 17)
        lblPreview.TabIndex = 3
        lblPreview.Text = "Current Language: English"
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 128)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 4
        '
        ' LanguageSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "LanguageSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents lblLanguageCaption As Label
    Friend WithEvents cboLanguage As ComboBox
    Friend WithEvents chkFollowSystemLanguage As CheckBox
    Friend WithEvents lblPreview As Label
    Friend WithEvents lblValidationError As Label

End Class
