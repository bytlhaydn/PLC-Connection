<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DiagnosticsControl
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

    ' Only the root containers and the two custom-painted LED panels are
    ' declared here. Every KPI card, progress bar, warning row, and Advanced
    ' Details info row is built in code (see DiagnosticsControl.vb's
    ' BuildXxx methods) - the same approach already used for Form1's nav
    ' icons, DashboardControl's KPI row, and PLCMonitorControl's status bar,
    ' since hand-authoring ~85 near-identical Designer.vb label blocks is
    ' what produced this file's own previous bloat.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageDescription = New Label()
        lblPageTitle = New Label()
        pnlContent = New Panel()
        pnlStatusLed = New Panel()
        pnlQualityLed = New Panel()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(214, 230, 250)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1300, 70)
        pnlHeader.TabIndex = 0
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
        lblPageTitle.Text = "Diagnostics"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(420, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Text = "System health, communication quality, and performance at a glance."
        '
        ' pnlContent
        '
        pnlContent.AutoScroll = True
        pnlContent.BackColor = Color.FromArgb(214, 230, 250)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(0, 70)
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(20)
        pnlContent.Size = New Size(1300, 703)
        pnlContent.TabIndex = 1
        '
        ' pnlStatusLed
        '
        pnlStatusLed.BackColor = Color.Transparent
        pnlStatusLed.Location = New Point(0, 0)
        pnlStatusLed.Name = "pnlStatusLed"
        pnlStatusLed.Size = New Size(48, 48)
        pnlStatusLed.TabIndex = 0
        '
        ' pnlQualityLed
        '
        pnlQualityLed.BackColor = Color.Transparent
        pnlQualityLed.Location = New Point(0, 0)
        pnlQualityLed.Name = "pnlQualityLed"
        pnlQualityLed.Size = New Size(20, 20)
        pnlQualityLed.TabIndex = 0
        '
        ' DiagnosticsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContent)
        Controls.Add(pnlHeader)
        Name = "DiagnosticsControl"
        Size = New Size(1300, 773)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlStatusLed As Panel
    Friend WithEvents pnlQualityLed As Panel

End Class
