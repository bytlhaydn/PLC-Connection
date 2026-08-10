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

    ' pnlKpiBar's tiles are built in code (see AlarmStatisticsControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim chartArea1 As ChartArea = New ChartArea()
        Dim legend1 As Legend = New Legend()
        Dim chartArea2 As ChartArea = New ChartArea()
        Dim legend2 As Legend = New Legend()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlCharts = New Panel()
        grpSeverityPie = New GroupBox()
        chtSeverityPie = New Chart()
        pnlChartSpacer = New Panel()
        grpAlarmFrequency = New GroupBox()
        chtAlarmFrequency = New Chart()
        pnlHeader.SuspendLayout()
        pnlCharts.SuspendLayout()
        grpSeverityPie.SuspendLayout()
        CType(chtSeverityPie, ComponentModel.ISupportInitialize).BeginInit()
        grpAlarmFrequency.SuspendLayout()
        CType(chtAlarmFrequency, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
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
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 70)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Padding = New Padding(20, 8, 20, 12)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Size = New Size(1611, 168)
        pnlKpiBar.TabIndex = 1
        '
        ' pnlCharts
        '
        pnlCharts.BackColor = Color.FromArgb(214, 230, 250)
        pnlCharts.Controls.Add(grpAlarmFrequency)
        pnlCharts.Controls.Add(pnlChartSpacer)
        pnlCharts.Controls.Add(grpSeverityPie)
        pnlCharts.Dock = DockStyle.Fill
        pnlCharts.Location = New Point(0, 238)
        pnlCharts.Name = "pnlCharts"
        pnlCharts.Padding = New Padding(20, 16, 20, 16)
        pnlCharts.Size = New Size(1611, 632)
        pnlCharts.TabIndex = 2
        '
        ' grpSeverityPie
        '
        grpSeverityPie.BackColor = Color.White
        grpSeverityPie.Controls.Add(chtSeverityPie)
        grpSeverityPie.Dock = DockStyle.Left
        grpSeverityPie.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpSeverityPie.ForeColor = Color.DimGray
        grpSeverityPie.Location = New Point(20, 16)
        grpSeverityPie.Name = "grpSeverityPie"
        grpSeverityPie.Size = New Size(780, 600)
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
        chtSeverityPie.Size = New Size(774, 575)
        chtSeverityPie.TabIndex = 0
        chtSeverityPie.Text = "chtSeverityPie"
        '
        ' pnlChartSpacer
        '
        pnlChartSpacer.BackColor = Color.FromArgb(214, 230, 250)
        pnlChartSpacer.Dock = DockStyle.Left
        pnlChartSpacer.Location = New Point(800, 16)
        pnlChartSpacer.Name = "pnlChartSpacer"
        pnlChartSpacer.Size = New Size(16, 600)
        pnlChartSpacer.TabIndex = 1
        '
        ' grpAlarmFrequency
        '
        grpAlarmFrequency.BackColor = Color.White
        grpAlarmFrequency.Controls.Add(chtAlarmFrequency)
        grpAlarmFrequency.Dock = DockStyle.Fill
        grpAlarmFrequency.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpAlarmFrequency.ForeColor = Color.DimGray
        grpAlarmFrequency.Location = New Point(816, 16)
        grpAlarmFrequency.Name = "grpAlarmFrequency"
        grpAlarmFrequency.Size = New Size(775, 600)
        grpAlarmFrequency.TabIndex = 2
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
        chtAlarmFrequency.Size = New Size(769, 575)
        chtAlarmFrequency.TabIndex = 0
        chtAlarmFrequency.Text = "chtAlarmFrequency"
        '
        ' AlarmStatisticsControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(pnlCharts)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "AlarmStatisticsControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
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
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlCharts As Panel
    Friend WithEvents grpSeverityPie As GroupBox
    Friend WithEvents chtSeverityPie As Chart
    Friend WithEvents pnlChartSpacer As Panel
    Friend WithEvents grpAlarmFrequency As GroupBox
    Friend WithEvents chtAlarmFrequency As Chart

End Class
