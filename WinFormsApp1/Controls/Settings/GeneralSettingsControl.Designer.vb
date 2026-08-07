<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GeneralSettingsControl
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
        lblAppNameCaption = New Label()
        lblAppNameValue = New Label()
        lblAppVersionCaption = New Label()
        lblAppVersionValue = New Label()
        lblBuildInfoCaption = New Label()
        lblBuildInfoValue = New Label()
        lblDatabasePathCaption = New Label()
        lblDatabasePathValue = New Label()
        lblLogFolderCaption = New Label()
        lblLogFolderValue = New Label()
        lblConfigFileCaption = New Label()
        lblConfigFileValue = New Label()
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
        lblPageDescription.Size = New Size(340, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PageGeneralDescription"
        lblPageDescription.Text = "Application information and file locations."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(120, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageGeneralTitle"
        lblPageTitle.Text = "General"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 2
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 240.0F))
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
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.Size = New Size(800, 260)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(lblAppNameCaption, 0, 0)
        tblFields.Controls.Add(lblAppNameValue, 1, 0)
        tblFields.Controls.Add(lblAppVersionCaption, 0, 1)
        tblFields.Controls.Add(lblAppVersionValue, 1, 1)
        tblFields.Controls.Add(lblBuildInfoCaption, 0, 2)
        tblFields.Controls.Add(lblBuildInfoValue, 1, 2)
        tblFields.Controls.Add(lblDatabasePathCaption, 0, 3)
        tblFields.Controls.Add(lblDatabasePathValue, 1, 3)
        tblFields.Controls.Add(lblLogFolderCaption, 0, 4)
        tblFields.Controls.Add(lblLogFolderValue, 1, 4)
        tblFields.Controls.Add(lblConfigFileCaption, 0, 5)
        tblFields.Controls.Add(lblConfigFileValue, 1, 5)
        '
        ' lblAppNameCaption
        '
        lblAppNameCaption.Anchor = AnchorStyles.Left
        lblAppNameCaption.AutoSize = True
        lblAppNameCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblAppNameCaption.ForeColor = Color.DimGray
        lblAppNameCaption.Location = New Point(3, 11)
        lblAppNameCaption.Name = "lblAppNameCaption"
        lblAppNameCaption.Size = New Size(130, 17)
        lblAppNameCaption.TabIndex = 0
        lblAppNameCaption.Tag = "GenAppNameLabel"
        lblAppNameCaption.Text = "Application Name"
        '
        ' lblAppNameValue
        '
        lblAppNameValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblAppNameValue.AutoEllipsis = True
        lblAppNameValue.Font = New Font("Segoe UI", 9.75F)
        lblAppNameValue.ForeColor = Color.Black
        lblAppNameValue.Location = New Point(243, 11)
        lblAppNameValue.Name = "lblAppNameValue"
        lblAppNameValue.Size = New Size(534, 17)
        lblAppNameValue.TabIndex = 1
        lblAppNameValue.Text = "-"
        '
        ' lblAppVersionCaption
        '
        lblAppVersionCaption.Anchor = AnchorStyles.Left
        lblAppVersionCaption.AutoSize = True
        lblAppVersionCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblAppVersionCaption.ForeColor = Color.DimGray
        lblAppVersionCaption.Location = New Point(3, 51)
        lblAppVersionCaption.Name = "lblAppVersionCaption"
        lblAppVersionCaption.Size = New Size(140, 17)
        lblAppVersionCaption.TabIndex = 2
        lblAppVersionCaption.Tag = "GenAppVersionLabel"
        lblAppVersionCaption.Text = "Application Version"
        '
        ' lblAppVersionValue
        '
        lblAppVersionValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblAppVersionValue.AutoEllipsis = True
        lblAppVersionValue.Font = New Font("Segoe UI", 9.75F)
        lblAppVersionValue.ForeColor = Color.Black
        lblAppVersionValue.Location = New Point(243, 51)
        lblAppVersionValue.Name = "lblAppVersionValue"
        lblAppVersionValue.Size = New Size(534, 17)
        lblAppVersionValue.TabIndex = 3
        lblAppVersionValue.Text = "-"
        '
        ' lblBuildInfoCaption
        '
        lblBuildInfoCaption.Anchor = AnchorStyles.Left
        lblBuildInfoCaption.AutoSize = True
        lblBuildInfoCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblBuildInfoCaption.ForeColor = Color.DimGray
        lblBuildInfoCaption.Location = New Point(3, 91)
        lblBuildInfoCaption.Name = "lblBuildInfoCaption"
        lblBuildInfoCaption.Size = New Size(120, 17)
        lblBuildInfoCaption.TabIndex = 4
        lblBuildInfoCaption.Tag = "GenBuildInfoLabel"
        lblBuildInfoCaption.Text = "Build Information"
        '
        ' lblBuildInfoValue
        '
        lblBuildInfoValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblBuildInfoValue.AutoEllipsis = True
        lblBuildInfoValue.Font = New Font("Segoe UI", 9.75F)
        lblBuildInfoValue.ForeColor = Color.Black
        lblBuildInfoValue.Location = New Point(243, 91)
        lblBuildInfoValue.Name = "lblBuildInfoValue"
        lblBuildInfoValue.Size = New Size(534, 17)
        lblBuildInfoValue.TabIndex = 5
        lblBuildInfoValue.Text = "-"
        '
        ' lblDatabasePathCaption
        '
        lblDatabasePathCaption.Anchor = AnchorStyles.Left
        lblDatabasePathCaption.AutoSize = True
        lblDatabasePathCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblDatabasePathCaption.ForeColor = Color.DimGray
        lblDatabasePathCaption.Location = New Point(3, 131)
        lblDatabasePathCaption.Name = "lblDatabasePathCaption"
        lblDatabasePathCaption.Size = New Size(160, 17)
        lblDatabasePathCaption.TabIndex = 6
        lblDatabasePathCaption.Tag = "GenDatabasePathLabel"
        lblDatabasePathCaption.Text = "Current Database Path"
        '
        ' lblDatabasePathValue
        '
        lblDatabasePathValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblDatabasePathValue.AutoEllipsis = True
        lblDatabasePathValue.Font = New Font("Segoe UI", 9.75F)
        lblDatabasePathValue.ForeColor = Color.Black
        lblDatabasePathValue.Location = New Point(243, 131)
        lblDatabasePathValue.Name = "lblDatabasePathValue"
        lblDatabasePathValue.Size = New Size(534, 17)
        lblDatabasePathValue.TabIndex = 7
        lblDatabasePathValue.Text = "-"
        '
        ' lblLogFolderCaption
        '
        lblLogFolderCaption.Anchor = AnchorStyles.Left
        lblLogFolderCaption.AutoSize = True
        lblLogFolderCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblLogFolderCaption.ForeColor = Color.DimGray
        lblLogFolderCaption.Location = New Point(3, 171)
        lblLogFolderCaption.Name = "lblLogFolderCaption"
        lblLogFolderCaption.Size = New Size(150, 17)
        lblLogFolderCaption.TabIndex = 8
        lblLogFolderCaption.Tag = "GenLogFolderLabel"
        lblLogFolderCaption.Text = "Current Log Folder"
        '
        ' lblLogFolderValue
        '
        lblLogFolderValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblLogFolderValue.AutoEllipsis = True
        lblLogFolderValue.Font = New Font("Segoe UI", 9.75F)
        lblLogFolderValue.ForeColor = Color.Black
        lblLogFolderValue.Location = New Point(243, 171)
        lblLogFolderValue.Name = "lblLogFolderValue"
        lblLogFolderValue.Size = New Size(534, 17)
        lblLogFolderValue.TabIndex = 9
        lblLogFolderValue.Text = "-"
        '
        ' lblConfigFileCaption
        '
        lblConfigFileCaption.Anchor = AnchorStyles.Left
        lblConfigFileCaption.AutoSize = True
        lblConfigFileCaption.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        lblConfigFileCaption.ForeColor = Color.DimGray
        lblConfigFileCaption.Location = New Point(3, 211)
        lblConfigFileCaption.Name = "lblConfigFileCaption"
        lblConfigFileCaption.Size = New Size(210, 17)
        lblConfigFileCaption.TabIndex = 10
        lblConfigFileCaption.Tag = "GenConfigFileLabel"
        lblConfigFileCaption.Text = "Current Configuration File"
        '
        ' lblConfigFileValue
        '
        lblConfigFileValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblConfigFileValue.AutoEllipsis = True
        lblConfigFileValue.Font = New Font("Segoe UI", 9.75F)
        lblConfigFileValue.ForeColor = Color.Black
        lblConfigFileValue.Location = New Point(243, 211)
        lblConfigFileValue.Name = "lblConfigFileValue"
        lblConfigFileValue.Size = New Size(534, 17)
        lblConfigFileValue.TabIndex = 11
        lblConfigFileValue.Text = "-"
        '
        ' GeneralSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "GeneralSettingsControl"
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
    Friend WithEvents lblAppNameCaption As Label
    Friend WithEvents lblAppNameValue As Label
    Friend WithEvents lblAppVersionCaption As Label
    Friend WithEvents lblAppVersionValue As Label
    Friend WithEvents lblBuildInfoCaption As Label
    Friend WithEvents lblBuildInfoValue As Label
    Friend WithEvents lblDatabasePathCaption As Label
    Friend WithEvents lblDatabasePathValue As Label
    Friend WithEvents lblLogFolderCaption As Label
    Friend WithEvents lblLogFolderValue As Label
    Friend WithEvents lblConfigFileCaption As Label
    Friend WithEvents lblConfigFileValue As Label

End Class
