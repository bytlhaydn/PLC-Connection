<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardControl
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

    ' Premium redesign: the KPI row is kept exactly as before (already
    ' responsive, already validated). Every statistics GroupBox that used
    ' to follow it (System Summary, Read/Write/Alarm Statistics, Connection
    ' Analytics, Runtime Statistics, Performance Dashboard) is gone from
    ' here - the new System Health card, Read/Write/Alarm premium cards,
    ' and the collapsible Advanced grid are all built in code (see
    ' DashboardControl.vb's BuildXxx methods), the same approach already
    ' used for PLCMonitorControl's status bar and DiagnosticsControl's
    ' whole page.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlContent = New Panel()
        flpKpiCards = New FlowLayoutPanel()
        pnlCardConnected = New Panel()
        lblConnectedTitle = New Label()
        lblConnectedValue = New Label()
        pnlCardPolling = New Panel()
        lblPollingTitle = New Label()
        lblPollingValue = New Label()
        pnlCardAlarms = New Panel()
        lblAlarmsTitle = New Label()
        lblAlarmsValue = New Label()
        pnlCardCommErrors = New Panel()
        lblCommErrorsTitle = New Label()
        lblCommErrorsValue = New Label()
        pnlCardTotalTags = New Panel()
        lblTotalTagsTitle = New Label()
        lblTotalTagsValue = New Label()
        pnlCardAssignedTags = New Panel()
        lblAssignedTagsTitle = New Label()
        lblAssignedTagsValue = New Label()
        pnlCardUnassignedTags = New Panel()
        lblUnassignedTagsTitle = New Label()
        lblUnassignedTagsValue = New Label()
        pnlCardUptime = New Panel()
        lblUptimeTitle = New Label()
        lblUptimeValue = New Label()
        btnResetStatistics = New Button()
        btnResetWriteStatistics = New Button()
        btnResetAlarmStatistics = New Button()
        pnlHeader.SuspendLayout()
        pnlContent.SuspendLayout()
        flpKpiCards.SuspendLayout()
        pnlCardConnected.SuspendLayout()
        pnlCardPolling.SuspendLayout()
        pnlCardAlarms.SuspendLayout()
        pnlCardCommErrors.SuspendLayout()
        pnlCardTotalTags.SuspendLayout()
        pnlCardAssignedTags.SuspendLayout()
        pnlCardUnassignedTags.SuspendLayout()
        pnlCardUptime.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(214, 230, 250)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1611, 70)
        pnlHeader.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(105, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "DashPageTitle"
        lblPageTitle.Text = "Dashboard"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(390, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "DashPageDescription"
        lblPageDescription.Text = "Live overview of PLC connections, tags, alarms, and communication health."
        '
        ' pnlContent
        '
        pnlContent.AutoScroll = True
        pnlContent.BackColor = Color.FromArgb(214, 230, 250)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(0, 70)
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(20, 0, 20, 20)
        pnlContent.Size = New Size(1611, 770)
        pnlContent.TabIndex = 1
        '
        ' flpKpiCards
        '
        flpKpiCards.AutoSize = True
        flpKpiCards.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpKpiCards.BackColor = Color.FromArgb(214, 230, 250)
        flpKpiCards.Controls.Add(pnlCardConnected)
        flpKpiCards.Controls.Add(pnlCardPolling)
        flpKpiCards.Controls.Add(pnlCardAlarms)
        flpKpiCards.Controls.Add(pnlCardCommErrors)
        flpKpiCards.Controls.Add(pnlCardTotalTags)
        flpKpiCards.Controls.Add(pnlCardAssignedTags)
        flpKpiCards.Controls.Add(pnlCardUnassignedTags)
        flpKpiCards.Controls.Add(pnlCardUptime)
        flpKpiCards.Dock = DockStyle.Top
        flpKpiCards.FlowDirection = FlowDirection.LeftToRight
        flpKpiCards.Location = New Point(0, 0)
        flpKpiCards.Name = "flpKpiCards"
        flpKpiCards.Padding = New Padding(0, 20, 0, 0)
        flpKpiCards.Size = New Size(1611, 300)
        flpKpiCards.TabIndex = 0
        flpKpiCards.WrapContents = True
        '
        ' pnlCardConnected
        '
        pnlCardConnected.BackColor = Color.FromArgb(224, 247, 232)
        pnlCardConnected.Controls.Add(lblConnectedTitle)
        pnlCardConnected.Controls.Add(lblConnectedValue)
        pnlCardConnected.Margin = New Padding(0, 0, 20, 20)
        pnlCardConnected.Name = "pnlCardConnected"
        pnlCardConnected.Size = New Size(370, 130)
        pnlCardConnected.TabIndex = 0
        '
        ' lblConnectedTitle
        '
        lblConnectedTitle.AutoSize = True
        lblConnectedTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblConnectedTitle.ForeColor = Color.DimGray
        lblConnectedTitle.Location = New Point(20, 15)
        lblConnectedTitle.Name = "lblConnectedTitle"
        lblConnectedTitle.Size = New Size(107, 19)
        lblConnectedTitle.TabIndex = 0
        lblConnectedTitle.Tag = "DashConnectedPlcsCard"
        lblConnectedTitle.Text = "Connected PLCs"
        '
        ' lblConnectedValue
        '
        lblConnectedValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblConnectedValue.ForeColor = Color.SeaGreen
        lblConnectedValue.Location = New Point(20, 45)
        lblConnectedValue.Name = "lblConnectedValue"
        lblConnectedValue.Size = New Size(330, 60)
        lblConnectedValue.TabIndex = 1
        lblConnectedValue.Text = "0"
        '
        ' pnlCardPolling
        '
        pnlCardPolling.BackColor = Color.FromArgb(224, 236, 255)
        pnlCardPolling.Controls.Add(lblPollingTitle)
        pnlCardPolling.Controls.Add(lblPollingValue)
        pnlCardPolling.Margin = New Padding(0, 0, 20, 20)
        pnlCardPolling.Name = "pnlCardPolling"
        pnlCardPolling.Size = New Size(370, 130)
        pnlCardPolling.TabIndex = 1
        '
        ' lblPollingTitle
        '
        lblPollingTitle.AutoSize = True
        lblPollingTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblPollingTitle.ForeColor = Color.DimGray
        lblPollingTitle.Location = New Point(20, 15)
        lblPollingTitle.Name = "lblPollingTitle"
        lblPollingTitle.Size = New Size(84, 19)
        lblPollingTitle.TabIndex = 0
        lblPollingTitle.Tag = "DashPollingPlcsCard"
        lblPollingTitle.Text = "Polling PLCs"
        '
        ' lblPollingValue
        '
        lblPollingValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblPollingValue.ForeColor = Color.RoyalBlue
        lblPollingValue.Location = New Point(20, 45)
        lblPollingValue.Name = "lblPollingValue"
        lblPollingValue.Size = New Size(330, 60)
        lblPollingValue.TabIndex = 1
        lblPollingValue.Text = "0"
        '
        ' pnlCardAlarms
        '
        pnlCardAlarms.BackColor = Color.FromArgb(255, 224, 224)
        pnlCardAlarms.Controls.Add(lblAlarmsTitle)
        pnlCardAlarms.Controls.Add(lblAlarmsValue)
        pnlCardAlarms.Margin = New Padding(0, 0, 20, 20)
        pnlCardAlarms.Name = "pnlCardAlarms"
        pnlCardAlarms.Size = New Size(370, 130)
        pnlCardAlarms.TabIndex = 2
        '
        ' lblAlarmsTitle
        '
        lblAlarmsTitle.AutoSize = True
        lblAlarmsTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblAlarmsTitle.ForeColor = Color.DimGray
        lblAlarmsTitle.Location = New Point(20, 15)
        lblAlarmsTitle.Name = "lblAlarmsTitle"
        lblAlarmsTitle.Size = New Size(90, 19)
        lblAlarmsTitle.TabIndex = 0
        lblAlarmsTitle.Tag = "DashActiveAlarmsCard"
        lblAlarmsTitle.Text = "Active Alarms"
        '
        ' lblAlarmsValue
        '
        lblAlarmsValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblAlarmsValue.ForeColor = Color.Firebrick
        lblAlarmsValue.Location = New Point(20, 45)
        lblAlarmsValue.Name = "lblAlarmsValue"
        lblAlarmsValue.Size = New Size(330, 60)
        lblAlarmsValue.TabIndex = 1
        lblAlarmsValue.Text = "0"
        '
        ' pnlCardCommErrors
        '
        pnlCardCommErrors.BackColor = Color.FromArgb(255, 236, 214)
        pnlCardCommErrors.Controls.Add(lblCommErrorsTitle)
        pnlCardCommErrors.Controls.Add(lblCommErrorsValue)
        pnlCardCommErrors.Margin = New Padding(0, 0, 20, 20)
        pnlCardCommErrors.Name = "pnlCardCommErrors"
        pnlCardCommErrors.Size = New Size(370, 130)
        pnlCardCommErrors.TabIndex = 3
        '
        ' lblCommErrorsTitle
        '
        lblCommErrorsTitle.AutoSize = True
        lblCommErrorsTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblCommErrorsTitle.ForeColor = Color.DimGray
        lblCommErrorsTitle.Location = New Point(20, 15)
        lblCommErrorsTitle.Name = "lblCommErrorsTitle"
        lblCommErrorsTitle.Size = New Size(158, 19)
        lblCommErrorsTitle.TabIndex = 0
        lblCommErrorsTitle.Tag = "DashCommErrorsCard"
        lblCommErrorsTitle.Text = "Communication Errors"
        '
        ' lblCommErrorsValue
        '
        lblCommErrorsValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblCommErrorsValue.ForeColor = Color.DarkOrange
        lblCommErrorsValue.Location = New Point(20, 45)
        lblCommErrorsValue.Name = "lblCommErrorsValue"
        lblCommErrorsValue.Size = New Size(330, 60)
        lblCommErrorsValue.TabIndex = 1
        lblCommErrorsValue.Text = "0"
        '
        ' pnlCardTotalTags
        '
        pnlCardTotalTags.BackColor = Color.FromArgb(243, 224, 255)
        pnlCardTotalTags.Controls.Add(lblTotalTagsTitle)
        pnlCardTotalTags.Controls.Add(lblTotalTagsValue)
        pnlCardTotalTags.Margin = New Padding(0, 0, 20, 20)
        pnlCardTotalTags.Name = "pnlCardTotalTags"
        pnlCardTotalTags.Size = New Size(370, 130)
        pnlCardTotalTags.TabIndex = 4
        '
        ' lblTotalTagsTitle
        '
        lblTotalTagsTitle.AutoSize = True
        lblTotalTagsTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblTotalTagsTitle.ForeColor = Color.DimGray
        lblTotalTagsTitle.Location = New Point(20, 15)
        lblTotalTagsTitle.Name = "lblTotalTagsTitle"
        lblTotalTagsTitle.Size = New Size(72, 19)
        lblTotalTagsTitle.TabIndex = 0
        lblTotalTagsTitle.Tag = "DashTotalTagsCard"
        lblTotalTagsTitle.Text = "Total Tags"
        '
        ' lblTotalTagsValue
        '
        lblTotalTagsValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblTotalTagsValue.ForeColor = Color.Purple
        lblTotalTagsValue.Location = New Point(20, 45)
        lblTotalTagsValue.Name = "lblTotalTagsValue"
        lblTotalTagsValue.Size = New Size(330, 60)
        lblTotalTagsValue.TabIndex = 1
        lblTotalTagsValue.Text = "0"
        '
        ' pnlCardAssignedTags
        '
        pnlCardAssignedTags.BackColor = Color.FromArgb(243, 224, 255)
        pnlCardAssignedTags.Controls.Add(lblAssignedTagsTitle)
        pnlCardAssignedTags.Controls.Add(lblAssignedTagsValue)
        pnlCardAssignedTags.Margin = New Padding(0, 0, 20, 20)
        pnlCardAssignedTags.Name = "pnlCardAssignedTags"
        pnlCardAssignedTags.Size = New Size(370, 130)
        pnlCardAssignedTags.TabIndex = 5
        '
        ' lblAssignedTagsTitle
        '
        lblAssignedTagsTitle.AutoSize = True
        lblAssignedTagsTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblAssignedTagsTitle.ForeColor = Color.DimGray
        lblAssignedTagsTitle.Location = New Point(20, 15)
        lblAssignedTagsTitle.Name = "lblAssignedTagsTitle"
        lblAssignedTagsTitle.Size = New Size(97, 19)
        lblAssignedTagsTitle.TabIndex = 0
        lblAssignedTagsTitle.Tag = "DashAssignedTagsCard"
        lblAssignedTagsTitle.Text = "Assigned Tags"
        '
        ' lblAssignedTagsValue
        '
        lblAssignedTagsValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblAssignedTagsValue.ForeColor = Color.Purple
        lblAssignedTagsValue.Location = New Point(20, 45)
        lblAssignedTagsValue.Name = "lblAssignedTagsValue"
        lblAssignedTagsValue.Size = New Size(330, 60)
        lblAssignedTagsValue.TabIndex = 1
        lblAssignedTagsValue.Text = "0"
        '
        ' pnlCardUnassignedTags
        '
        pnlCardUnassignedTags.BackColor = Color.FromArgb(243, 224, 255)
        pnlCardUnassignedTags.Controls.Add(lblUnassignedTagsTitle)
        pnlCardUnassignedTags.Controls.Add(lblUnassignedTagsValue)
        pnlCardUnassignedTags.Margin = New Padding(0, 0, 20, 20)
        pnlCardUnassignedTags.Name = "pnlCardUnassignedTags"
        pnlCardUnassignedTags.Size = New Size(370, 130)
        pnlCardUnassignedTags.TabIndex = 6
        '
        ' lblUnassignedTagsTitle
        '
        lblUnassignedTagsTitle.AutoSize = True
        lblUnassignedTagsTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblUnassignedTagsTitle.ForeColor = Color.DimGray
        lblUnassignedTagsTitle.Location = New Point(20, 15)
        lblUnassignedTagsTitle.Name = "lblUnassignedTagsTitle"
        lblUnassignedTagsTitle.Size = New Size(116, 15)
        lblUnassignedTagsTitle.TabIndex = 0
        lblUnassignedTagsTitle.Tag = "DashUnassignedTagsCard"
        lblUnassignedTagsTitle.Text = "Unassigned Tags"
        '
        ' lblUnassignedTagsValue
        '
        lblUnassignedTagsValue.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblUnassignedTagsValue.ForeColor = Color.Purple
        lblUnassignedTagsValue.Location = New Point(20, 45)
        lblUnassignedTagsValue.Name = "lblUnassignedTagsValue"
        lblUnassignedTagsValue.Size = New Size(330, 60)
        lblUnassignedTagsValue.TabIndex = 1
        lblUnassignedTagsValue.Text = "0"
        '
        ' pnlCardUptime
        '
        pnlCardUptime.BackColor = Color.FromArgb(230, 230, 230)
        pnlCardUptime.Controls.Add(lblUptimeTitle)
        pnlCardUptime.Controls.Add(lblUptimeValue)
        pnlCardUptime.Margin = New Padding(0, 0, 20, 20)
        pnlCardUptime.Name = "pnlCardUptime"
        pnlCardUptime.Size = New Size(370, 130)
        pnlCardUptime.TabIndex = 7
        '
        ' lblUptimeTitle
        '
        lblUptimeTitle.AutoSize = True
        lblUptimeTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblUptimeTitle.ForeColor = Color.DimGray
        lblUptimeTitle.Location = New Point(20, 15)
        lblUptimeTitle.Name = "lblUptimeTitle"
        lblUptimeTitle.Size = New Size(133, 15)
        lblUptimeTitle.TabIndex = 0
        lblUptimeTitle.Tag = "DashUptimeCard"
        lblUptimeTitle.Text = "Application Uptime"
        '
        ' lblUptimeValue
        '
        lblUptimeValue.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold)
        lblUptimeValue.ForeColor = Color.DimGray
        lblUptimeValue.Location = New Point(20, 50)
        lblUptimeValue.Name = "lblUptimeValue"
        lblUptimeValue.Size = New Size(330, 55)
        lblUptimeValue.TabIndex = 1
        lblUptimeValue.Text = "0h 0m 0s"
        '
        ' btnResetStatistics
        '
        btnResetStatistics.Font = New Font("Segoe UI", 8.0F)
        btnResetStatistics.Name = "btnResetStatistics"
        btnResetStatistics.Size = New Size(120, 26)
        btnResetStatistics.TabIndex = 0
        btnResetStatistics.Tag = "DashResetStatisticsButton"
        btnResetStatistics.Text = "Reset"
        btnResetStatistics.UseVisualStyleBackColor = True
        btnResetStatistics.Visible = False
        '
        ' btnResetWriteStatistics
        '
        btnResetWriteStatistics.Font = New Font("Segoe UI", 8.0F)
        btnResetWriteStatistics.Name = "btnResetWriteStatistics"
        btnResetWriteStatistics.Size = New Size(120, 26)
        btnResetWriteStatistics.TabIndex = 0
        btnResetWriteStatistics.Text = "Reset"
        btnResetWriteStatistics.UseVisualStyleBackColor = True
        btnResetWriteStatistics.Visible = False
        '
        ' btnResetAlarmStatistics
        '
        btnResetAlarmStatistics.Font = New Font("Segoe UI", 8.0F)
        btnResetAlarmStatistics.Name = "btnResetAlarmStatistics"
        btnResetAlarmStatistics.Size = New Size(120, 26)
        btnResetAlarmStatistics.TabIndex = 0
        btnResetAlarmStatistics.Text = "Reset"
        btnResetAlarmStatistics.UseVisualStyleBackColor = True
        btnResetAlarmStatistics.Visible = False
        '
        ' DashboardControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlContent)
        Controls.Add(pnlHeader)
        Name = "DashboardControl"
        Size = New Size(1611, 900)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlContent.ResumeLayout(False)
        pnlContent.PerformLayout()
        flpKpiCards.ResumeLayout(False)
        pnlCardConnected.ResumeLayout(False)
        pnlCardConnected.PerformLayout()
        pnlCardPolling.ResumeLayout(False)
        pnlCardPolling.PerformLayout()
        pnlCardAlarms.ResumeLayout(False)
        pnlCardAlarms.PerformLayout()
        pnlCardCommErrors.ResumeLayout(False)
        pnlCardCommErrors.PerformLayout()
        pnlCardTotalTags.ResumeLayout(False)
        pnlCardTotalTags.PerformLayout()
        pnlCardAssignedTags.ResumeLayout(False)
        pnlCardAssignedTags.PerformLayout()
        pnlCardUnassignedTags.ResumeLayout(False)
        pnlCardUnassignedTags.PerformLayout()
        pnlCardUptime.ResumeLayout(False)
        pnlCardUptime.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents flpKpiCards As FlowLayoutPanel
    Friend WithEvents pnlCardConnected As Panel
    Friend WithEvents lblConnectedTitle As Label
    Friend WithEvents lblConnectedValue As Label
    Friend WithEvents pnlCardPolling As Panel
    Friend WithEvents lblPollingTitle As Label
    Friend WithEvents lblPollingValue As Label
    Friend WithEvents pnlCardAlarms As Panel
    Friend WithEvents lblAlarmsTitle As Label
    Friend WithEvents lblAlarmsValue As Label
    Friend WithEvents pnlCardCommErrors As Panel
    Friend WithEvents lblCommErrorsTitle As Label
    Friend WithEvents lblCommErrorsValue As Label
    Friend WithEvents pnlCardTotalTags As Panel
    Friend WithEvents lblTotalTagsTitle As Label
    Friend WithEvents lblTotalTagsValue As Label
    Friend WithEvents pnlCardAssignedTags As Panel
    Friend WithEvents lblAssignedTagsTitle As Label
    Friend WithEvents lblAssignedTagsValue As Label
    Friend WithEvents pnlCardUnassignedTags As Panel
    Friend WithEvents lblUnassignedTagsTitle As Label
    Friend WithEvents lblUnassignedTagsValue As Label
    Friend WithEvents pnlCardUptime As Panel
    Friend WithEvents lblUptimeTitle As Label
    Friend WithEvents lblUptimeValue As Label
    Friend WithEvents btnResetStatistics As Button
    Friend WithEvents btnResetWriteStatistics As Button
    Friend WithEvents btnResetAlarmStatistics As Button

End Class
