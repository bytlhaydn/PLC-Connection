<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AboutSettingsControl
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
        lblPlaceholder = New Label()
        pnlHeader.SuspendLayout()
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
        lblPageDescription.Tag = "PageAboutDescription"
        lblPageDescription.Text = "Application information and credits."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(110, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageAboutTitle"
        lblPageTitle.Text = "About"
        '
        ' lblPlaceholder
        '
        lblPlaceholder.Dock = DockStyle.Fill
        lblPlaceholder.Font = New Font("Segoe UI", 12.0F)
        lblPlaceholder.ForeColor = Color.Gray
        lblPlaceholder.Location = New Point(0, 70)
        lblPlaceholder.Name = "lblPlaceholder"
        lblPlaceholder.Size = New Size(800, 430)
        lblPlaceholder.TabIndex = 1
        lblPlaceholder.Tag = "AboutComingSoon"
        lblPlaceholder.Text = "ℹ  Coming in a future sprint."
        lblPlaceholder.TextAlign = ContentAlignment.MiddleCenter
        '
        ' AboutSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(lblPlaceholder)
        Controls.Add(pnlHeader)
        Name = "AboutSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents lblPlaceholder As Label

End Class
