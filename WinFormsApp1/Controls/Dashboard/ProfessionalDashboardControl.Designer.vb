<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProfessionalDashboardControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing Then
                UnregisterEvents()
                If components IsNot Nothing Then
                    components.Dispose()
                End If
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlMainContainer = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlHeaderBar = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblLastUpdated = New System.Windows.Forms.Label()
        Me.pnlKpiCardsContainer = New System.Windows.Forms.TableLayoutPanel()
        
        ' KPI Card 1: PLC Status
        Me.pnlKpiPlc = New System.Windows.Forms.Panel()
        Me.lblKpiPlcTitle = New System.Windows.Forms.Label()
        Me.lblKpiPlcValue = New System.Windows.Forms.Label()
        Me.lblKpiPlcSubtext = New System.Windows.Forms.Label()

        ' KPI Card 2: Alarms
        Me.pnlKpiAlarms = New System.Windows.Forms.Panel()
        Me.lblKpiAlarmsTitle = New System.Windows.Forms.Label()
        Me.lblKpiAlarmsValue = New System.Windows.Forms.Label()
        Me.lblKpiAlarmsSubtext = New System.Windows.Forms.Label()

        ' KPI Card 3: Throughput
        Me.pnlKpiThroughput = New System.Windows.Forms.Panel()
        Me.lblKpiThroughputTitle = New System.Windows.Forms.Label()
        Me.lblKpiThroughputValue = New System.Windows.Forms.Label()
        Me.lblKpiThroughputSubtext = New System.Windows.Forms.Label()

        ' KPI Card 4: Health
        Me.pnlKpiHealth = New System.Windows.Forms.Panel()
        Me.lblKpiHealthTitle = New System.Windows.Forms.Label()
        Me.lblKpiHealthValue = New System.Windows.Forms.Label()
        Me.lblKpiHealthSubtext = New System.Windows.Forms.Label()

        ' Content Grid (2x2)
        Me.pnlContentGrid = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlPlcOverview = New System.Windows.Forms.Panel()
        Me.lblPlcOverviewTitle = New System.Windows.Forms.Label()
        Me.lblPlcOverviewContent = New System.Windows.Forms.Label()

        Me.pnlAlarmSummary = New System.Windows.Forms.Panel()
        Me.lblAlarmSummaryTitle = New System.Windows.Forms.Label()
        Me.lblAlarmSummaryContent = New System.Windows.Forms.Label()

        Me.pnlRuntimeStats = New System.Windows.Forms.Panel()
        Me.lblRuntimeStatsTitle = New System.Windows.Forms.Label()
        Me.lblRuntimeStatsContent = New System.Windows.Forms.Label()

        Me.pnlQuickStatus = New System.Windows.Forms.Panel()
        Me.lblQuickStatusTitle = New System.Windows.Forms.Label()
        Me.lblQuickStatusContent = New System.Windows.Forms.Label()

        Me.pnlMainContainer.SuspendLayout()
        Me.pnlHeaderBar.SuspendLayout()
        Me.pnlKpiCardsContainer.SuspendLayout()
        Me.pnlContentGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlMainContainer
        '
        Me.pnlMainContainer.ColumnCount = 1
        Me.pnlMainContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlMainContainer.Controls.Add(Me.pnlHeaderBar, 0, 0)
        Me.pnlMainContainer.Controls.Add(Me.pnlKpiCardsContainer, 0, 1)
        Me.pnlMainContainer.Controls.Add(Me.pnlContentGrid, 0, 2)
        Me.pnlMainContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMainContainer.Location = New System.Drawing.Point(0, 0)
        Me.pnlMainContainer.Name = "pnlMainContainer"
        Me.pnlMainContainer.RowCount = 3
        Me.pnlMainContainer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.pnlMainContainer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110.0!))
        Me.pnlMainContainer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlMainContainer.Size = New System.Drawing.Size(950, 650)
        Me.pnlMainContainer.TabIndex = 0
        '
        ' pnlHeaderBar
        '
        Me.pnlHeaderBar.Controls.Add(Me.lblLastUpdated)
        Me.pnlHeaderBar.Controls.Add(Me.lblTitle)
        Me.pnlHeaderBar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHeaderBar.Location = New System.Drawing.Point(3, 3)
        Me.pnlHeaderBar.Name = "pnlHeaderBar"
        Me.pnlHeaderBar.Size = New System.Drawing.Size(944, 44)
        Me.pnlHeaderBar.TabIndex = 0
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(10, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(260, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "System Control Dashboard"
        '
        ' lblLastUpdated
        '
        Me.lblLastUpdated.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLastUpdated.AutoSize = True
        Me.lblLastUpdated.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblLastUpdated.Location = New System.Drawing.Point(750, 15)
        Me.lblLastUpdated.Name = "lblLastUpdated"
        Me.lblLastUpdated.Size = New System.Drawing.Size(170, 15)
        Me.lblLastUpdated.TabIndex = 1
        Me.lblLastUpdated.Text = "Last Updated: Just now"
        '
        ' pnlKpiCardsContainer
        '
        Me.pnlKpiCardsContainer.ColumnCount = 4
        Me.pnlKpiCardsContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnlKpiCardsContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnlKpiCardsContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnlKpiCardsContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnlKpiCardsContainer.Controls.Add(Me.pnlKpiPlc, 0, 0)
        Me.pnlKpiCardsContainer.Controls.Add(Me.pnlKpiAlarms, 1, 0)
        Me.pnlKpiCardsContainer.Controls.Add(Me.pnlKpiThroughput, 2, 0)
        Me.pnlKpiCardsContainer.Controls.Add(Me.pnlKpiHealth, 3, 0)
        Me.pnlKpiCardsContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpiCardsContainer.Location = New System.Drawing.Point(3, 53)
        Me.pnlKpiCardsContainer.Name = "pnlKpiCardsContainer"
        Me.pnlKpiCardsContainer.RowCount = 1
        Me.pnlKpiCardsContainer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlKpiCardsContainer.Size = New System.Drawing.Size(944, 104)
        Me.pnlKpiCardsContainer.TabIndex = 1
        '
        ' pnlKpiPlc
        '
        Me.pnlKpiPlc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpiPlc.Controls.Add(Me.lblKpiPlcSubtext)
        Me.pnlKpiPlc.Controls.Add(Me.lblKpiPlcValue)
        Me.pnlKpiPlc.Controls.Add(Me.lblKpiPlcTitle)
        Me.pnlKpiPlc.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpiPlc.Location = New System.Drawing.Point(3, 3)
        Me.pnlKpiPlc.Name = "pnlKpiPlc"
        Me.pnlKpiPlc.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlKpiPlc.Size = New System.Drawing.Size(230, 98)
        Me.pnlKpiPlc.TabIndex = 0
        '
        ' lblKpiPlcTitle
        '
        Me.lblKpiPlcTitle.AutoSize = True
        Me.lblKpiPlcTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiPlcTitle.Location = New System.Drawing.Point(8, 8)
        Me.lblKpiPlcTitle.Name = "lblKpiPlcTitle"
        Me.lblKpiPlcTitle.Size = New System.Drawing.Size(92, 15)
        Me.lblKpiPlcTitle.TabIndex = 0
        Me.lblKpiPlcTitle.Text = "Connected PLCs"
        '
        ' lblKpiPlcValue
        '
        Me.lblKpiPlcValue.AutoSize = True
        Me.lblKpiPlcValue.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiPlcValue.Location = New System.Drawing.Point(8, 28)
        Me.lblKpiPlcValue.Name = "lblKpiPlcValue"
        Me.lblKpiPlcValue.Size = New System.Drawing.Size(55, 32)
        Me.lblKpiPlcValue.TabIndex = 1
        Me.lblKpiPlcValue.Text = "0 / 0"
        '
        ' lblKpiPlcSubtext
        '
        Me.lblKpiPlcSubtext.AutoSize = True
        Me.lblKpiPlcSubtext.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiPlcSubtext.Location = New System.Drawing.Point(8, 68)
        Me.lblKpiPlcSubtext.Name = "lblKpiPlcSubtext"
        Me.lblKpiPlcSubtext.Size = New System.Drawing.Size(102, 13)
        Me.lblKpiPlcSubtext.TabIndex = 2
        Me.lblKpiPlcSubtext.Text = "Polling: 0 Active"
        '
        ' pnlKpiAlarms
        '
        Me.pnlKpiAlarms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpiAlarms.Controls.Add(Me.lblKpiAlarmsSubtext)
        Me.pnlKpiAlarms.Controls.Add(Me.lblKpiAlarmsValue)
        Me.pnlKpiAlarms.Controls.Add(Me.lblKpiAlarmsTitle)
        Me.pnlKpiAlarms.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpiAlarms.Location = New System.Drawing.Point(239, 3)
        Me.pnlKpiAlarms.Name = "pnlKpiAlarms"
        Me.pnlKpiAlarms.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlKpiAlarms.Size = New System.Drawing.Size(230, 98)
        Me.pnlKpiAlarms.TabIndex = 1
        '
        ' lblKpiAlarmsTitle
        '
        Me.lblKpiAlarmsTitle.AutoSize = True
        Me.lblKpiAlarmsTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiAlarmsTitle.Location = New System.Drawing.Point(8, 8)
        Me.lblKpiAlarmsTitle.Name = "lblKpiAlarmsTitle"
        Me.lblKpiAlarmsTitle.Size = New System.Drawing.Size(81, 15)
        Me.lblKpiAlarmsTitle.TabIndex = 0
        Me.lblKpiAlarmsTitle.Text = "Active Alarms"
        '
        ' lblKpiAlarmsValue
        '
        Me.lblKpiAlarmsValue.AutoSize = True
        Me.lblKpiAlarmsValue.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiAlarmsValue.Location = New System.Drawing.Point(8, 28)
        Me.lblKpiAlarmsValue.Name = "lblKpiAlarmsValue"
        Me.lblKpiAlarmsValue.Size = New System.Drawing.Size(28, 32)
        Me.lblKpiAlarmsValue.TabIndex = 1
        Me.lblKpiAlarmsValue.Text = "0"
        '
        ' lblKpiAlarmsSubtext
        '
        Me.lblKpiAlarmsSubtext.AutoSize = True
        Me.lblKpiAlarmsSubtext.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiAlarmsSubtext.Location = New System.Drawing.Point(8, 68)
        Me.lblKpiAlarmsSubtext.Name = "lblKpiAlarmsSubtext"
        Me.lblKpiAlarmsSubtext.Size = New System.Drawing.Size(93, 13)
        Me.lblKpiAlarmsSubtext.TabIndex = 2
        Me.lblKpiAlarmsSubtext.Text = "Total Raised: 0"
        '
        ' pnlKpiThroughput
        '
        Me.pnlKpiThroughput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpiThroughput.Controls.Add(Me.lblKpiThroughputSubtext)
        Me.pnlKpiThroughput.Controls.Add(Me.lblKpiThroughputValue)
        Me.pnlKpiThroughput.Controls.Add(Me.lblKpiThroughputTitle)
        Me.pnlKpiThroughput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpiThroughput.Location = New System.Drawing.Point(475, 3)
        Me.pnlKpiThroughput.Name = "pnlKpiThroughput"
        Me.pnlKpiThroughput.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlKpiThroughput.Size = New System.Drawing.Size(230, 98)
        Me.pnlKpiThroughput.TabIndex = 2
        '
        ' lblKpiThroughputTitle
        '
        Me.lblKpiThroughputTitle.AutoSize = True
        Me.lblKpiThroughputTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiThroughputTitle.Location = New System.Drawing.Point(8, 8)
        Me.lblKpiThroughputTitle.Name = "lblKpiThroughputTitle"
        Me.lblKpiThroughputTitle.Size = New System.Drawing.Size(126, 15)
        Me.lblKpiThroughputTitle.TabIndex = 0
        Me.lblKpiThroughputTitle.Text = "Read/Write Operations"
        '
        ' lblKpiThroughputValue
        '
        Me.lblKpiThroughputValue.AutoSize = True
        Me.lblKpiThroughputValue.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiThroughputValue.Location = New System.Drawing.Point(8, 28)
        Me.lblKpiThroughputValue.Name = "lblKpiThroughputValue"
        Me.lblKpiThroughputValue.Size = New System.Drawing.Size(28, 32)
        Me.lblKpiThroughputValue.TabIndex = 1
        Me.lblKpiThroughputValue.Text = "0"
        '
        ' lblKpiThroughputSubtext
        '
        Me.lblKpiThroughputSubtext.AutoSize = True
        Me.lblKpiThroughputSubtext.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiThroughputSubtext.Location = New System.Drawing.Point(8, 68)
        Me.lblKpiThroughputSubtext.Name = "lblKpiThroughputSubtext"
        Me.lblKpiThroughputSubtext.Size = New System.Drawing.Size(110, 13)
        Me.lblKpiThroughputSubtext.TabIndex = 2
        Me.lblKpiThroughputSubtext.Text = "Read: 0 | Write: 0"
        '
        ' pnlKpiHealth
        '
        Me.pnlKpiHealth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpiHealth.Controls.Add(Me.lblKpiHealthSubtext)
        Me.pnlKpiHealth.Controls.Add(Me.lblKpiHealthValue)
        Me.pnlKpiHealth.Controls.Add(Me.lblKpiHealthTitle)
        Me.pnlKpiHealth.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpiHealth.Location = New System.Drawing.Point(711, 3)
        Me.pnlKpiHealth.Name = "pnlKpiHealth"
        Me.pnlKpiHealth.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlKpiHealth.Size = New System.Drawing.Size(230, 98)
        Me.pnlKpiHealth.TabIndex = 3
        '
        ' lblKpiHealthTitle
        '
        Me.lblKpiHealthTitle.AutoSize = True
        Me.lblKpiHealthTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiHealthTitle.Location = New System.Drawing.Point(8, 8)
        Me.lblKpiHealthTitle.Name = "lblKpiHealthTitle"
        Me.lblKpiHealthTitle.Size = New System.Drawing.Size(107, 15)
        Me.lblKpiHealthTitle.TabIndex = 0
        Me.lblKpiHealthTitle.Text = "System Health Score"
        '
        ' lblKpiHealthValue
        '
        Me.lblKpiHealthValue.AutoSize = True
        Me.lblKpiHealthValue.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiHealthValue.Location = New System.Drawing.Point(8, 28)
        Me.lblKpiHealthValue.Name = "lblKpiHealthValue"
        Me.lblKpiHealthValue.Size = New System.Drawing.Size(77, 32)
        Me.lblKpiHealthValue.TabIndex = 1
        Me.lblKpiHealthValue.Text = "100%"
        '
        ' lblKpiHealthSubtext
        '
        Me.lblKpiHealthSubtext.AutoSize = True
        Me.lblKpiHealthSubtext.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblKpiHealthSubtext.Location = New System.Drawing.Point(8, 68)
        Me.lblKpiHealthSubtext.Name = "lblKpiHealthSubtext"
        Me.lblKpiHealthSubtext.Size = New System.Drawing.Size(89, 13)
        Me.lblKpiHealthSubtext.TabIndex = 2
        Me.lblKpiHealthSubtext.Text = "Status: Excellent"
        '
        ' pnlContentGrid
        '
        Me.pnlContentGrid.ColumnCount = 2
        Me.pnlContentGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlContentGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlContentGrid.Controls.Add(Me.pnlPlcOverview, 0, 0)
        Me.pnlContentGrid.Controls.Add(Me.pnlAlarmSummary, 1, 0)
        Me.pnlContentGrid.Controls.Add(Me.pnlRuntimeStats, 0, 1)
        Me.pnlContentGrid.Controls.Add(Me.pnlQuickStatus, 1, 1)
        Me.pnlContentGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContentGrid.Location = New System.Drawing.Point(3, 163)
        Me.pnlContentGrid.Name = "pnlContentGrid"
        Me.pnlContentGrid.RowCount = 2
        Me.pnlContentGrid.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlContentGrid.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlContentGrid.Size = New System.Drawing.Size(944, 484)
        Me.pnlContentGrid.TabIndex = 2
        '
        ' pnlPlcOverview
        '
        Me.pnlPlcOverview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPlcOverview.Controls.Add(Me.lblPlcOverviewContent)
        Me.pnlPlcOverview.Controls.Add(Me.lblPlcOverviewTitle)
        Me.pnlPlcOverview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPlcOverview.Location = New System.Drawing.Point(3, 3)
        Me.pnlPlcOverview.Name = "pnlPlcOverview"
        Me.pnlPlcOverview.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlPlcOverview.Size = New System.Drawing.Size(466, 236)
        Me.pnlPlcOverview.TabIndex = 0
        '
        ' lblPlcOverviewTitle
        '
        Me.lblPlcOverviewTitle.AutoSize = True
        Me.lblPlcOverviewTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblPlcOverviewTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblPlcOverviewTitle.Name = "lblPlcOverviewTitle"
        Me.lblPlcOverviewTitle.Size = New System.Drawing.Size(108, 20)
        Me.lblPlcOverviewTitle.TabIndex = 0
        Me.lblPlcOverviewTitle.Text = "PLC Overview"
        '
        ' lblPlcOverviewContent
        '
        Me.lblPlcOverviewContent.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPlcOverviewContent.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblPlcOverviewContent.Location = New System.Drawing.Point(10, 40)
        Me.lblPlcOverviewContent.Name = "lblPlcOverviewContent"
        Me.lblPlcOverviewContent.Size = New System.Drawing.Size(444, 184)
        Me.lblPlcOverviewContent.TabIndex = 1
        Me.lblPlcOverviewContent.Text = "Loading PLC Overview..."
        '
        ' pnlAlarmSummary
        '
        Me.pnlAlarmSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAlarmSummary.Controls.Add(Me.lblAlarmSummaryContent)
        Me.pnlAlarmSummary.Controls.Add(Me.lblAlarmSummaryTitle)
        Me.pnlAlarmSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAlarmSummary.Location = New System.Drawing.Point(475, 3)
        Me.pnlAlarmSummary.Name = "pnlAlarmSummary"
        Me.pnlAlarmSummary.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlAlarmSummary.Size = New System.Drawing.Size(466, 236)
        Me.pnlAlarmSummary.TabIndex = 1
        '
        ' lblAlarmSummaryTitle
        '
        Me.lblAlarmSummaryTitle.AutoSize = True
        Me.lblAlarmSummaryTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblAlarmSummaryTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblAlarmSummaryTitle.Name = "lblAlarmSummaryTitle"
        Me.lblAlarmSummaryTitle.Size = New System.Drawing.Size(121, 20)
        Me.lblAlarmSummaryTitle.TabIndex = 0
        Me.lblAlarmSummaryTitle.Text = "Alarm Summary"
        '
        ' lblAlarmSummaryContent
        '
        Me.lblAlarmSummaryContent.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblAlarmSummaryContent.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblAlarmSummaryContent.Location = New System.Drawing.Point(10, 40)
        Me.lblAlarmSummaryContent.Name = "lblAlarmSummaryContent"
        Me.lblAlarmSummaryContent.Size = New System.Drawing.Size(444, 184)
        Me.lblAlarmSummaryContent.TabIndex = 1
        Me.lblAlarmSummaryContent.Text = "Loading Alarm Summary..."
        '
        ' pnlRuntimeStats
        '
        Me.pnlRuntimeStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlRuntimeStats.Controls.Add(Me.lblRuntimeStatsContent)
        Me.pnlRuntimeStats.Controls.Add(Me.lblRuntimeStatsTitle)
        Me.pnlRuntimeStats.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRuntimeStats.Location = New System.Drawing.Point(3, 245)
        Me.pnlRuntimeStats.Name = "pnlRuntimeStats"
        Me.pnlRuntimeStats.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlRuntimeStats.Size = New System.Drawing.Size(466, 236)
        Me.pnlRuntimeStats.TabIndex = 2
        '
        ' lblRuntimeStatsTitle
        '
        Me.lblRuntimeStatsTitle.AutoSize = True
        Me.lblRuntimeStatsTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblRuntimeStatsTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblRuntimeStatsTitle.Name = "lblRuntimeStatsTitle"
        Me.lblRuntimeStatsTitle.Size = New System.Drawing.Size(139, 20)
        Me.lblRuntimeStatsTitle.TabIndex = 0
        Me.lblRuntimeStatsTitle.Text = "Runtime Statistics"
        '
        ' lblRuntimeStatsContent
        '
        Me.lblRuntimeStatsContent.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblRuntimeStatsContent.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblRuntimeStatsContent.Location = New System.Drawing.Point(10, 40)
        Me.lblRuntimeStatsContent.Name = "lblRuntimeStatsContent"
        Me.lblRuntimeStatsContent.Size = New System.Drawing.Size(444, 184)
        Me.lblRuntimeStatsContent.TabIndex = 1
        Me.lblRuntimeStatsContent.Text = "Loading Runtime Statistics..."
        '
        ' pnlQuickStatus
        '
        Me.pnlQuickStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlQuickStatus.Controls.Add(Me.lblQuickStatusContent)
        Me.pnlQuickStatus.Controls.Add(Me.lblQuickStatusTitle)
        Me.pnlQuickStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlQuickStatus.Location = New System.Drawing.Point(475, 245)
        Me.pnlQuickStatus.Name = "pnlQuickStatus"
        Me.pnlQuickStatus.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlQuickStatus.Size = New System.Drawing.Size(466, 236)
        Me.pnlQuickStatus.TabIndex = 3
        '
        ' lblQuickStatusTitle
        '
        Me.lblQuickStatusTitle.AutoSize = True
        Me.lblQuickStatusTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblQuickStatusTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblQuickStatusTitle.Name = "lblQuickStatusTitle"
        Me.lblQuickStatusTitle.Size = New System.Drawing.Size(161, 20)
        Me.lblQuickStatusTitle.TabIndex = 0
        Me.lblQuickStatusTitle.Text = "Quick Status Overview"
        '
        ' lblQuickStatusContent
        '
        Me.lblQuickStatusContent.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblQuickStatusContent.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblQuickStatusContent.Location = New System.Drawing.Point(10, 40)
        Me.lblQuickStatusContent.Name = "lblQuickStatusContent"
        Me.lblQuickStatusContent.Size = New System.Drawing.Size(444, 184)
        Me.lblQuickStatusContent.TabIndex = 1
        Me.lblQuickStatusContent.Text = "Loading Quick Status..."
        '
        ' ProfessionalDashboardControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlMainContainer)
        Me.Name = "ProfessionalDashboardControl"
        Me.Size = New System.Drawing.Size(950, 650)
        Me.pnlMainContainer.ResumeLayout(False)
        Me.pnlHeaderBar.ResumeLayout(False)
        Me.pnlHeaderBar.PerformLayout()
        Me.pnlKpiCardsContainer.ResumeLayout(False)
        Me.pnlKpiPlc.ResumeLayout(False)
        Me.pnlKpiPlc.PerformLayout()
        Me.pnlKpiAlarms.ResumeLayout(False)
        Me.pnlKpiAlarms.PerformLayout()
        Me.pnlKpiThroughput.ResumeLayout(False)
        Me.pnlKpiThroughput.PerformLayout()
        Me.pnlKpiHealth.ResumeLayout(False)
        Me.pnlKpiHealth.PerformLayout()
        Me.pnlContentGrid.ResumeLayout(False)
        Me.pnlPlcOverview.ResumeLayout(False)
        Me.pnlPlcOverview.PerformLayout()
        Me.pnlAlarmSummary.ResumeLayout(False)
        Me.pnlAlarmSummary.PerformLayout()
        Me.pnlRuntimeStats.ResumeLayout(False)
        Me.pnlRuntimeStats.PerformLayout()
        Me.pnlQuickStatus.ResumeLayout(False)
        Me.pnlQuickStatus.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlMainContainer As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlHeaderBar As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblLastUpdated As System.Windows.Forms.Label
    Friend WithEvents pnlKpiCardsContainer As System.Windows.Forms.TableLayoutPanel

    Friend WithEvents pnlKpiPlc As System.Windows.Forms.Panel
    Friend WithEvents lblKpiPlcTitle As System.Windows.Forms.Label
    Friend WithEvents lblKpiPlcValue As System.Windows.Forms.Label
    Friend WithEvents lblKpiPlcSubtext As System.Windows.Forms.Label

    Friend WithEvents pnlKpiAlarms As System.Windows.Forms.Panel
    Friend WithEvents lblKpiAlarmsTitle As System.Windows.Forms.Label
    Friend WithEvents lblKpiAlarmsValue As System.Windows.Forms.Label
    Friend WithEvents lblKpiAlarmsSubtext As System.Windows.Forms.Label

    Friend WithEvents pnlKpiThroughput As System.Windows.Forms.Panel
    Friend WithEvents lblKpiThroughputTitle As System.Windows.Forms.Label
    Friend WithEvents lblKpiThroughputValue As System.Windows.Forms.Label
    Friend WithEvents lblKpiThroughputSubtext As System.Windows.Forms.Label

    Friend WithEvents pnlKpiHealth As System.Windows.Forms.Panel
    Friend WithEvents lblKpiHealthTitle As System.Windows.Forms.Label
    Friend WithEvents lblKpiHealthValue As System.Windows.Forms.Label
    Friend WithEvents lblKpiHealthSubtext As System.Windows.Forms.Label

    Friend WithEvents pnlContentGrid As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlPlcOverview As System.Windows.Forms.Panel
    Friend WithEvents lblPlcOverviewTitle As System.Windows.Forms.Label
    Friend WithEvents lblPlcOverviewContent As System.Windows.Forms.Label

    Friend WithEvents pnlAlarmSummary As System.Windows.Forms.Panel
    Friend WithEvents lblAlarmSummaryTitle As System.Windows.Forms.Label
    Friend WithEvents lblAlarmSummaryContent As System.Windows.Forms.Label

    Friend WithEvents pnlRuntimeStats As System.Windows.Forms.Panel
    Friend WithEvents lblRuntimeStatsTitle As System.Windows.Forms.Label
    Friend WithEvents lblRuntimeStatsContent As System.Windows.Forms.Label

    Friend WithEvents pnlQuickStatus As System.Windows.Forms.Panel
    Friend WithEvents lblQuickStatusTitle As System.Windows.Forms.Label
    Friend WithEvents lblQuickStatusContent As System.Windows.Forms.Label

End Class
