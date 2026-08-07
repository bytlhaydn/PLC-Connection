Imports System.Windows.Forms.DataVisualization.Charting

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmStatisticsControl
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
        Dim chartArea1 As ChartArea = New ChartArea()
        Dim legend1 As Legend = New Legend()
        Dim chartArea2 As ChartArea = New ChartArea()
        Dim legend2 As Legend = New Legend()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlCards = New Panel()
        lblTotalCaption = New Label()
        lblTotalValue = New Label()
        lblActiveCaption = New Label()
        lblActiveValue = New Label()
        lblClearedCaption = New Label()
        lblClearedValue = New Label()
        lblAcknowledgedCaption = New Label()
        lblAcknowledgedValue = New Label()
        lblCriticalCaption = New Label()
        lblCriticalValue = New Label()
        lblWarningCaption = New Label()
        lblWarningValue = New Label()
        lblInformationCaption = New Label()
        lblInformationValue = New Label()
        lblAvgDurationCaption = New Label()
        lblAvgDurationValue = New Label()
        lblLongestDurationCaption = New Label()
        lblLongestDurationValue = New Label()
        lblMostFrequentCaption = New Label()
        lblMostFrequentValue = New Label()
        pnlCharts = New Panel()
        grpSeverityPie = New GroupBox()
        chtSeverityPie = New Chart()
        grpAlarmFrequency = New GroupBox()
        chtAlarmFrequency = New Chart()
        pnlHeader.SuspendLayout()
        pnlCards.SuspendLayout()
        pnlCharts.SuspendLayout()
        grpSeverityPie.SuspendLayout()
        CType(chtSeverityPie, ComponentModel.ISupportInitialize).BeginInit()
        grpAlarmFrequency.SuspendLayout()
        CType(chtAlarmFrequency, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.WhiteSmoke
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
        lblPageTitle.Size = New Size(180, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "AlmStatPageTitle"
        lblPageTitle.Text = "Alarm Statistics"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(480, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "AlmStatPageDescription"
        lblPageDescription.Text = "Live, read-only statistics calculated from Alarm History."
        '
        ' pnlCards
        '
        pnlCards.BackColor = Color.WhiteSmoke
        pnlCards.Controls.Add(lblTotalCaption)
        pnlCards.Controls.Add(lblTotalValue)
        pnlCards.Controls.Add(lblActiveCaption)
        pnlCards.Controls.Add(lblActiveValue)
        pnlCards.Controls.Add(lblClearedCaption)
        pnlCards.Controls.Add(lblClearedValue)
        pnlCards.Controls.Add(lblAcknowledgedCaption)
        pnlCards.Controls.Add(lblAcknowledgedValue)
        pnlCards.Controls.Add(lblCriticalCaption)
        pnlCards.Controls.Add(lblCriticalValue)
        pnlCards.Controls.Add(lblWarningCaption)
        pnlCards.Controls.Add(lblWarningValue)
        pnlCards.Controls.Add(lblInformationCaption)
        pnlCards.Controls.Add(lblInformationValue)
        pnlCards.Controls.Add(lblAvgDurationCaption)
        pnlCards.Controls.Add(lblAvgDurationValue)
        pnlCards.Controls.Add(lblLongestDurationCaption)
        pnlCards.Controls.Add(lblLongestDurationValue)
        pnlCards.Controls.Add(lblMostFrequentCaption)
        pnlCards.Controls.Add(lblMostFrequentValue)
        pnlCards.Dock = DockStyle.Top
        pnlCards.Location = New Point(0, 70)
        pnlCards.Name = "pnlCards"
        pnlCards.Size = New Size(1611, 130)
        pnlCards.TabIndex = 1
        '
        ' lblTotalCaption
        '
        lblTotalCaption.AutoSize = True
        lblTotalCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotalCaption.ForeColor = Color.DimGray
        lblTotalCaption.Location = New Point(20, 15)
        lblTotalCaption.Name = "lblTotalCaption"
        lblTotalCaption.Size = New Size(80, 15)
        lblTotalCaption.TabIndex = 0
        lblTotalCaption.Tag = "AlmStatTotal"
        lblTotalCaption.Text = "Total Alarms"
        '
        ' lblTotalValue
        '
        lblTotalValue.AutoSize = True
        lblTotalValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTotalValue.Location = New Point(20, 33)
        lblTotalValue.Name = "lblTotalValue"
        lblTotalValue.Size = New Size(24, 25)
        lblTotalValue.TabIndex = 1
        lblTotalValue.Text = "0"
        '
        ' lblActiveCaption
        '
        lblActiveCaption.AutoSize = True
        lblActiveCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblActiveCaption.ForeColor = Color.DimGray
        lblActiveCaption.Location = New Point(250, 15)
        lblActiveCaption.Name = "lblActiveCaption"
        lblActiveCaption.Size = New Size(43, 15)
        lblActiveCaption.TabIndex = 2
        lblActiveCaption.Tag = "AlmStatActive"
        lblActiveCaption.Text = "Active"
        '
        ' lblActiveValue
        '
        lblActiveValue.AutoSize = True
        lblActiveValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblActiveValue.ForeColor = Color.Firebrick
        lblActiveValue.Location = New Point(250, 33)
        lblActiveValue.Name = "lblActiveValue"
        lblActiveValue.Size = New Size(24, 25)
        lblActiveValue.TabIndex = 3
        lblActiveValue.Text = "0"
        '
        ' lblClearedCaption
        '
        lblClearedCaption.AutoSize = True
        lblClearedCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblClearedCaption.ForeColor = Color.DimGray
        lblClearedCaption.Location = New Point(480, 15)
        lblClearedCaption.Name = "lblClearedCaption"
        lblClearedCaption.Size = New Size(51, 15)
        lblClearedCaption.TabIndex = 4
        lblClearedCaption.Tag = "AlmStatCleared"
        lblClearedCaption.Text = "Cleared"
        '
        ' lblClearedValue
        '
        lblClearedValue.AutoSize = True
        lblClearedValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblClearedValue.ForeColor = Color.SeaGreen
        lblClearedValue.Location = New Point(480, 33)
        lblClearedValue.Name = "lblClearedValue"
        lblClearedValue.Size = New Size(24, 25)
        lblClearedValue.TabIndex = 5
        lblClearedValue.Text = "0"
        '
        ' lblAcknowledgedCaption
        '
        lblAcknowledgedCaption.AutoSize = True
        lblAcknowledgedCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAcknowledgedCaption.ForeColor = Color.DimGray
        lblAcknowledgedCaption.Location = New Point(710, 15)
        lblAcknowledgedCaption.Name = "lblAcknowledgedCaption"
        lblAcknowledgedCaption.Size = New Size(93, 15)
        lblAcknowledgedCaption.TabIndex = 6
        lblAcknowledgedCaption.Tag = "AlmStatAcknowledged"
        lblAcknowledgedCaption.Text = "Acknowledged"
        '
        ' lblAcknowledgedValue
        '
        lblAcknowledgedValue.AutoSize = True
        lblAcknowledgedValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblAcknowledgedValue.Location = New Point(710, 33)
        lblAcknowledgedValue.Name = "lblAcknowledgedValue"
        lblAcknowledgedValue.Size = New Size(24, 25)
        lblAcknowledgedValue.TabIndex = 7
        lblAcknowledgedValue.Text = "0"
        '
        ' lblCriticalCaption
        '
        lblCriticalCaption.AutoSize = True
        lblCriticalCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCriticalCaption.ForeColor = Color.DimGray
        lblCriticalCaption.Location = New Point(940, 15)
        lblCriticalCaption.Name = "lblCriticalCaption"
        lblCriticalCaption.Size = New Size(45, 15)
        lblCriticalCaption.TabIndex = 8
        lblCriticalCaption.Tag = "AlmStatCritical"
        lblCriticalCaption.Text = "Critical"
        '
        ' lblCriticalValue
        '
        lblCriticalValue.AutoSize = True
        lblCriticalValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblCriticalValue.ForeColor = Color.Firebrick
        lblCriticalValue.Location = New Point(940, 33)
        lblCriticalValue.Name = "lblCriticalValue"
        lblCriticalValue.Size = New Size(24, 25)
        lblCriticalValue.TabIndex = 9
        lblCriticalValue.Text = "0"
        '
        ' lblWarningCaption
        '
        lblWarningCaption.AutoSize = True
        lblWarningCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblWarningCaption.ForeColor = Color.DimGray
        lblWarningCaption.Location = New Point(20, 70)
        lblWarningCaption.Name = "lblWarningCaption"
        lblWarningCaption.Size = New Size(56, 15)
        lblWarningCaption.TabIndex = 10
        lblWarningCaption.Tag = "AlmStatWarning"
        lblWarningCaption.Text = "Warning"
        '
        ' lblWarningValue
        '
        lblWarningValue.AutoSize = True
        lblWarningValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblWarningValue.ForeColor = Color.DarkOrange
        lblWarningValue.Location = New Point(20, 88)
        lblWarningValue.Name = "lblWarningValue"
        lblWarningValue.Size = New Size(24, 25)
        lblWarningValue.TabIndex = 11
        lblWarningValue.Text = "0"
        '
        ' lblInformationCaption
        '
        lblInformationCaption.AutoSize = True
        lblInformationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblInformationCaption.ForeColor = Color.DimGray
        lblInformationCaption.Location = New Point(250, 70)
        lblInformationCaption.Name = "lblInformationCaption"
        lblInformationCaption.Size = New Size(72, 15)
        lblInformationCaption.TabIndex = 12
        lblInformationCaption.Tag = "AlmStatInformation"
        lblInformationCaption.Text = "Information"
        '
        ' lblInformationValue
        '
        lblInformationValue.AutoSize = True
        lblInformationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblInformationValue.ForeColor = Color.DimGray
        lblInformationValue.Location = New Point(250, 88)
        lblInformationValue.Name = "lblInformationValue"
        lblInformationValue.Size = New Size(24, 25)
        lblInformationValue.TabIndex = 13
        lblInformationValue.Text = "0"
        '
        ' lblAvgDurationCaption
        '
        lblAvgDurationCaption.AutoSize = True
        lblAvgDurationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAvgDurationCaption.ForeColor = Color.DimGray
        lblAvgDurationCaption.Location = New Point(480, 70)
        lblAvgDurationCaption.Name = "lblAvgDurationCaption"
        lblAvgDurationCaption.Size = New Size(101, 15)
        lblAvgDurationCaption.TabIndex = 14
        lblAvgDurationCaption.Tag = "AlmStatAvgDuration"
        lblAvgDurationCaption.Text = "Average Duration"
        '
        ' lblAvgDurationValue
        '
        lblAvgDurationValue.AutoSize = True
        lblAvgDurationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblAvgDurationValue.Location = New Point(480, 88)
        lblAvgDurationValue.Name = "lblAvgDurationValue"
        lblAvgDurationValue.Size = New Size(37, 25)
        lblAvgDurationValue.TabIndex = 15
        lblAvgDurationValue.Text = "N/A"
        '
        ' lblLongestDurationCaption
        '
        lblLongestDurationCaption.AutoSize = True
        lblLongestDurationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblLongestDurationCaption.ForeColor = Color.DimGray
        lblLongestDurationCaption.Location = New Point(710, 70)
        lblLongestDurationCaption.Name = "lblLongestDurationCaption"
        lblLongestDurationCaption.Size = New Size(97, 15)
        lblLongestDurationCaption.TabIndex = 16
        lblLongestDurationCaption.Tag = "AlmStatLongestDuration"
        lblLongestDurationCaption.Text = "Longest Duration"
        '
        ' lblLongestDurationValue
        '
        lblLongestDurationValue.AutoSize = True
        lblLongestDurationValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblLongestDurationValue.Location = New Point(710, 88)
        lblLongestDurationValue.Name = "lblLongestDurationValue"
        lblLongestDurationValue.Size = New Size(37, 25)
        lblLongestDurationValue.TabIndex = 17
        lblLongestDurationValue.Text = "N/A"
        '
        ' lblMostFrequentCaption
        '
        lblMostFrequentCaption.AutoSize = True
        lblMostFrequentCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblMostFrequentCaption.ForeColor = Color.DimGray
        lblMostFrequentCaption.Location = New Point(940, 70)
        lblMostFrequentCaption.Name = "lblMostFrequentCaption"
        lblMostFrequentCaption.Size = New Size(108, 15)
        lblMostFrequentCaption.TabIndex = 18
        lblMostFrequentCaption.Tag = "AlmStatMostFrequent"
        lblMostFrequentCaption.Text = "Most Frequent Alarm"
        '
        ' lblMostFrequentValue
        '
        lblMostFrequentValue.AutoSize = True
        lblMostFrequentValue.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblMostFrequentValue.Location = New Point(940, 88)
        lblMostFrequentValue.Name = "lblMostFrequentValue"
        lblMostFrequentValue.Size = New Size(37, 25)
        lblMostFrequentValue.TabIndex = 19
        lblMostFrequentValue.Text = "N/A"
        '
        ' pnlCharts
        '
        pnlCharts.Controls.Add(grpAlarmFrequency)
        pnlCharts.Controls.Add(grpSeverityPie)
        pnlCharts.Dock = DockStyle.Fill
        pnlCharts.Location = New Point(0, 200)
        pnlCharts.Name = "pnlCharts"
        pnlCharts.Size = New Size(1611, 670)
        pnlCharts.TabIndex = 2
        '
        ' grpSeverityPie
        '
        grpSeverityPie.Controls.Add(chtSeverityPie)
        grpSeverityPie.Dock = DockStyle.Left
        grpSeverityPie.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpSeverityPie.Location = New Point(0, 0)
        grpSeverityPie.Name = "grpSeverityPie"
        grpSeverityPie.Size = New Size(800, 670)
        grpSeverityPie.TabIndex = 0
        grpSeverityPie.TabStop = False
        grpSeverityPie.Tag = "AlmStatSeverityDistribution"
        grpSeverityPie.Text = "Severity Distribution"
        '
        ' chtSeverityPie
        '
        chartArea1.Name = "SeverityChartArea"
        chtSeverityPie.ChartAreas.Add(chartArea1)
        legend1.Docking = Docking.Bottom
        legend1.Name = "SeverityLegend"
        chtSeverityPie.Legends.Add(legend1)
        chtSeverityPie.Dock = DockStyle.Fill
        chtSeverityPie.Location = New Point(3, 22)
        chtSeverityPie.Name = "chtSeverityPie"
        chtSeverityPie.Size = New Size(794, 645)
        chtSeverityPie.TabIndex = 0
        chtSeverityPie.Text = "chtSeverityPie"
        '
        ' grpAlarmFrequency
        '
        grpAlarmFrequency.Controls.Add(chtAlarmFrequency)
        grpAlarmFrequency.Dock = DockStyle.Fill
        grpAlarmFrequency.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpAlarmFrequency.Location = New Point(800, 0)
        grpAlarmFrequency.Name = "grpAlarmFrequency"
        grpAlarmFrequency.Size = New Size(811, 670)
        grpAlarmFrequency.TabIndex = 1
        grpAlarmFrequency.TabStop = False
        grpAlarmFrequency.Tag = "AlmStatAlarmFrequency"
        grpAlarmFrequency.Text = "Alarm Frequency (Top 10)"
        '
        ' chtAlarmFrequency
        '
        chartArea2.Name = "FrequencyChartArea"
        chtAlarmFrequency.ChartAreas.Add(chartArea2)
        legend2.Docking = Docking.Bottom
        legend2.Enabled = False
        legend2.Name = "FrequencyLegend"
        chtAlarmFrequency.Legends.Add(legend2)
        chtAlarmFrequency.Dock = DockStyle.Fill
        chtAlarmFrequency.Location = New Point(3, 22)
        chtAlarmFrequency.Name = "chtAlarmFrequency"
        chtAlarmFrequency.Size = New Size(805, 645)
        chtAlarmFrequency.TabIndex = 0
        chtAlarmFrequency.Text = "chtAlarmFrequency"
        '
        ' AlarmStatisticsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(pnlCharts)
        Controls.Add(pnlCards)
        Controls.Add(pnlHeader)
        Name = "AlarmStatisticsControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlCards.ResumeLayout(False)
        pnlCards.PerformLayout()
        pnlCharts.ResumeLayout(False)
        grpSeverityPie.ResumeLayout(False)
        CType(chtSeverityPie, ComponentModel.ISupportInitialize).EndInit()
        grpAlarmFrequency.ResumeLayout(False)
        CType(chtAlarmFrequency, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlCards As Panel
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents lblActiveCaption As Label
    Friend WithEvents lblActiveValue As Label
    Friend WithEvents lblClearedCaption As Label
    Friend WithEvents lblClearedValue As Label
    Friend WithEvents lblAcknowledgedCaption As Label
    Friend WithEvents lblAcknowledgedValue As Label
    Friend WithEvents lblCriticalCaption As Label
    Friend WithEvents lblCriticalValue As Label
    Friend WithEvents lblWarningCaption As Label
    Friend WithEvents lblWarningValue As Label
    Friend WithEvents lblInformationCaption As Label
    Friend WithEvents lblInformationValue As Label
    Friend WithEvents lblAvgDurationCaption As Label
    Friend WithEvents lblAvgDurationValue As Label
    Friend WithEvents lblLongestDurationCaption As Label
    Friend WithEvents lblLongestDurationValue As Label
    Friend WithEvents lblMostFrequentCaption As Label
    Friend WithEvents lblMostFrequentValue As Label
    Friend WithEvents pnlCharts As Panel
    Friend WithEvents grpSeverityPie As GroupBox
    Friend WithEvents chtSeverityPie As Chart
    Friend WithEvents grpAlarmFrequency As GroupBox
    Friend WithEvents chtAlarmFrequency As Chart

End Class
