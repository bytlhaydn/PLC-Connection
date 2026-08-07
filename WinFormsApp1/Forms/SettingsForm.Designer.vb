<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SettingsForm
    Inherits ThemedForm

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
        pnlSettingsNav = New Panel()
        lblSettingsTitle = New Label()
        pnlSettingsContent = New Panel()
        pnlButtons = New Panel()
        btnApply = New Button()
        btnCancel = New Button()
        btnOK = New Button()
        pnlSettingsNav.SuspendLayout()
        pnlButtons.SuspendLayout()
        SuspendLayout()
        '
        ' pnlSettingsNav
        '
        pnlSettingsNav.BackColor = SystemColors.ControlDarkDark
        pnlSettingsNav.Controls.Add(lblSettingsTitle)
        pnlSettingsNav.Dock = DockStyle.Left
        pnlSettingsNav.Location = New Point(0, 0)
        pnlSettingsNav.Name = "pnlSettingsNav"
        pnlSettingsNav.Size = New Size(200, 518)
        pnlSettingsNav.TabIndex = 0
        '
        ' lblSettingsTitle
        '
        lblSettingsTitle.AutoSize = True
        lblSettingsTitle.Dock = DockStyle.Top
        lblSettingsTitle.Font = New Font("Segoe UI", 14.0F)
        lblSettingsTitle.ForeColor = Color.White
        lblSettingsTitle.Location = New Point(0, 0)
        lblSettingsTitle.Name = "lblSettingsTitle"
        lblSettingsTitle.Padding = New Padding(20, 12, 0, 12)
        lblSettingsTitle.Size = New Size(105, 44)
        lblSettingsTitle.TabIndex = 0
        lblSettingsTitle.Text = "Settings"
        '
        ' pnlSettingsContent
        '
        pnlSettingsContent.BackColor = Color.White
        pnlSettingsContent.Dock = DockStyle.Fill
        pnlSettingsContent.Location = New Point(200, 0)
        pnlSettingsContent.Name = "pnlSettingsContent"
        pnlSettingsContent.Size = New Size(600, 468)
        pnlSettingsContent.TabIndex = 1
        '
        ' pnlButtons
        '
        pnlButtons.BackColor = SystemColors.Control
        pnlButtons.Controls.Add(btnApply)
        pnlButtons.Controls.Add(btnCancel)
        pnlButtons.Controls.Add(btnOK)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(200, 468)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Size = New Size(600, 50)
        pnlButtons.TabIndex = 2
        '
        ' btnApply
        '
        btnApply.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnApply.Enabled = False
        btnApply.FlatStyle = FlatStyle.System
        btnApply.Font = New Font("Segoe UI", 9.75F)
        btnApply.Location = New Point(494, 10)
        btnApply.Name = "btnApply"
        btnApply.Size = New Size(90, 30)
        btnApply.TabIndex = 2
        btnApply.Text = "Apply"
        '
        ' btnCancel
        '
        btnCancel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCancel.FlatStyle = FlatStyle.System
        btnCancel.Font = New Font("Segoe UI", 9.75F)
        btnCancel.Location = New Point(394, 10)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(90, 30)
        btnCancel.TabIndex = 1
        btnCancel.Text = "Cancel"
        '
        ' btnOK
        '
        btnOK.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnOK.FlatStyle = FlatStyle.System
        btnOK.Font = New Font("Segoe UI", 9.75F)
        btnOK.Location = New Point(294, 10)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(90, 30)
        btnOK.TabIndex = 0
        btnOK.Text = "OK"
        '
        ' SettingsForm
        '
        AcceptButton = btnOK
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        CancelButton = btnCancel
        ClientSize = New Size(800, 518)
        Controls.Add(pnlSettingsContent)
        Controls.Add(pnlButtons)
        Controls.Add(pnlSettingsNav)
        MinimumSize = New Size(700, 480)
        Name = "SettingsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "Settings"
        pnlSettingsNav.ResumeLayout(False)
        pnlSettingsNav.PerformLayout()
        pnlButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSettingsNav As Panel
    Friend WithEvents lblSettingsTitle As Label
    Friend WithEvents pnlSettingsContent As Panel
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents btnApply As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnOK As Button

End Class
