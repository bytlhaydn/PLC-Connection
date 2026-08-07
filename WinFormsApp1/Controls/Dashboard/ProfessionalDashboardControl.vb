Imports System
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Sprint 31.1: Professional Operator-Focused Dashboard Control.
''' Provides KPI summary cards, PLC overview, alarm summary, runtime statistics, and quick status overview
''' with ThemeService, LocalizationService, and High-DPI support without running duplicated timers or polling.
''' </summary>
Public Class ProfessionalDashboardControl

    Private ReadOnly _dashboardService As DashboardService
    Private ReadOnly _readStatisticsService As ReadStatisticsService
    Private ReadOnly _writeStatisticsService As WriteStatisticsService
    Private ReadOnly _alarmStatisticsService As AlarmStatisticsService
    Private ReadOnly _connectionAnalyticsService As ConnectionAnalyticsService
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService
    Private ReadOnly _performanceDashboardService As PerformanceDashboardService

    Private _layoutOptions As DashboardLayoutOptions

    ' Sprint 31.3: one small PictureBox per KPI card, created once and
    ' repositioned/recolored in ApplyIcons() rather than recreated - avoids
    ' any duplicate resource loading and lets ApplyTheme's own re-render
    ' (theme color changes what IconService.GetIcon returns) simply swap
    ' each PictureBox's Image.
    Private ReadOnly _kpiPlcIcon As New PictureBox() With {.SizeMode = PictureBoxSizeMode.CenterImage}
    Private ReadOnly _kpiAlarmsIcon As New PictureBox() With {.SizeMode = PictureBoxSizeMode.CenterImage}
    Private ReadOnly _kpiThroughputIcon As New PictureBox() With {.SizeMode = PictureBoxSizeMode.CenterImage}
    Private ReadOnly _kpiHealthIcon As New PictureBox() With {.SizeMode = PictureBoxSizeMode.CenterImage}

    Public Sub New(dashboardService As DashboardService,
                   readStatisticsService As ReadStatisticsService,
                   writeStatisticsService As WriteStatisticsService,
                   alarmStatisticsService As AlarmStatisticsService,
                   connectionAnalyticsService As ConnectionAnalyticsService,
                   runtimeStatisticsService As RuntimeStatisticsService,
                   performanceDashboardService As PerformanceDashboardService,
                   Optional options As DashboardLayoutOptions = Nothing)

        InitializeComponent()

        _dashboardService = dashboardService
        _readStatisticsService = readStatisticsService
        _writeStatisticsService = writeStatisticsService
        _alarmStatisticsService = alarmStatisticsService
        _connectionAnalyticsService = connectionAnalyticsService
        _runtimeStatisticsService = runtimeStatisticsService
        _performanceDashboardService = performanceDashboardService

        _layoutOptions = If(options, New DashboardLayoutOptions())

        If _dashboardService IsNot Nothing Then
            AddHandler _dashboardService.OverviewChanged, AddressOf OnOverviewChanged
        End If

        Try
            AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
        Catch
        End Try

        Try
            AddHandler LocalizationService.Instance.LanguageChanged, AddressOf OnLanguageChanged
        Catch
        End Try

        Try
            AddHandler ResponsiveLayoutService.Instance.BreakpointChanged, AddressOf OnBreakpointChanged
        Catch
        End Try

        InitializeKpiIcons()
        ApplyTheme()
        ApplyLocalization()
        RefreshAllPanels()

    End Sub

    Private Sub OnBreakpointChanged(newBreakpoint As ResponsiveBreakpoint, dpiScale As Single)
        If InvokeRequired Then
            BeginInvoke(Sub() OnBreakpointChanged(newBreakpoint, dpiScale))
            Return
        End If
        ApplyKpiIcons()
    End Sub

    ' Sprint 31.3: parents each KPI icon into its card, top-right corner,
    ' once - ApplyTheme() only ever updates .Image afterward, never re-adds
    ' or repositions these controls.
    Private Sub InitializeKpiIcons()

        AddKpiIcon(_kpiPlcIcon, pnlKpiPlc)
        AddKpiIcon(_kpiAlarmsIcon, pnlKpiAlarms)
        AddKpiIcon(_kpiThroughputIcon, pnlKpiThroughput)
        AddKpiIcon(_kpiHealthIcon, pnlKpiHealth)

    End Sub

    Private Shared Sub AddKpiIcon(icon As PictureBox, card As Panel)

        icon.Size = New Size(24, 24)
        icon.Location = New Point(card.Width - 8 - 24, 8)
        icon.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        icon.BackColor = Color.Transparent

        card.Controls.Add(icon)
        icon.BringToFront()

    End Sub

    Private Sub ApplyKpiIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size24, .DpiScale = Me.DeviceDpi / 96.0F}

        _kpiPlcIcon.Image = IconService.Instance.GetIcon(IconType.KpiConnectedPlcs, options)
        _kpiAlarmsIcon.Image = IconService.Instance.GetIcon(IconType.KpiActiveAlarms, options)
        _kpiThroughputIcon.Image = IconService.Instance.GetIcon(IconType.KpiThroughput, options)
        _kpiHealthIcon.Image = IconService.Instance.GetIcon(IconType.KpiSystemHealth, options)

    End Sub

    Public Sub UnregisterEvents()
        If _dashboardService IsNot Nothing Then
            RemoveHandler _dashboardService.OverviewChanged, AddressOf OnOverviewChanged
        End If
        Try
            RemoveHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
        Catch
        End Try
        Try
            RemoveHandler LocalizationService.Instance.LanguageChanged, AddressOf OnLanguageChanged
        Catch
        End Try
        Try
            RemoveHandler ResponsiveLayoutService.Instance.BreakpointChanged, AddressOf OnBreakpointChanged
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Thread-safe handler for live dashboard overview changes.
    ''' </summary>
    Private Sub OnOverviewChanged()
        If InvokeRequired Then
            Invoke(Sub() OnOverviewChanged())
            Return
        End If

        RefreshAllPanels()
    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)
        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyTheme()
    End Sub

    Private Sub OnLanguageChanged(effectiveLanguage As AppLanguage)
        If InvokeRequired Then
            Invoke(Sub() OnLanguageChanged(effectiveLanguage))
            Return
        End If

        ApplyLocalization()
    End Sub

    ''' <summary>
    ''' Full UI refresh pass repopulating KPI summary cards and content panels.
    ''' </summary>
    Public Sub RefreshAllPanels()

        PopulateKpiCards()
        PopulatePlcOverview()
        PopulateAlarmSummary()
        PopulateRuntimeStatistics()
        PopulateQuickStatus()

        lblLastUpdated.Text = $"Last Updated: {DateTime.Now:HH:mm:ss}"

    End Sub

    Private Sub PopulateKpiCards()

        If _dashboardService Is Nothing Then Exit Sub

        Try
            Dim overview = _dashboardService.BuildOverview()
            If overview IsNot Nothing Then
                SetLabelIfChanged(lblKpiPlcValue, $"{overview.ConnectedPLCs} / {overview.TotalPLCs}")
                SetLabelIfChanged(lblKpiPlcSubtext, $"Polling: {overview.PollingPLCs} Active | Comm Errors: {overview.CommunicationErrors}")

                SetLabelIfChanged(lblKpiAlarmsValue, $"{overview.ActiveAlarms}")
                SetLabelIfChanged(lblKpiAlarmsSubtext, $"Total Tags: {overview.TotalTags} ({overview.AssignedTags} Assigned)")
            End If

            If _readStatisticsService IsNot Nothing AndAlso _writeStatisticsService IsNot Nothing Then
                Dim readStats = _readStatisticsService.BuildStatistics()
                Dim writeStats = _writeStatisticsService.BuildStatistics()

                Dim totalOps = (If(readStats IsNot Nothing, readStats.TotalReads, 0)) + (If(writeStats IsNot Nothing, writeStats.TotalWrites, 0))
                SetLabelIfChanged(lblKpiThroughputValue, $"{totalOps:N0}")
                SetLabelIfChanged(lblKpiThroughputSubtext, $"Read: {If(readStats IsNot Nothing, readStats.TotalReads, 0)} | Write: {If(writeStats IsNot Nothing, writeStats.TotalWrites, 0)}")
            End If

            If _performanceDashboardService IsNot Nothing Then
                Dim perf = _performanceDashboardService.BuildOverview()
                If perf IsNot Nothing Then
                    SetLabelIfChanged(lblKpiHealthValue, If(perf.PerformanceScore.HasValue, $"{perf.PerformanceScore.Value:F0}%", "100%"))
                    SetLabelIfChanged(lblKpiHealthSubtext, $"Overall Health: {If(perf.OverallHealth.HasValue, perf.OverallHealth.Value.ToString("F0") & "%", "100%")}")
                End If
            End If
        Catch ex As Exception
            LoggingService.Instance.LogError($"Failed to populate KPI cards: {ex.Message}", "ProfessionalDashboardControl")
        End Try

    End Sub

    Private Sub PopulatePlcOverview()

        If _dashboardService Is Nothing Then Exit Sub

        Try
            Dim overview = _dashboardService.BuildOverview()
            If overview IsNot Nothing Then
                Dim text = $"Total Configured PLCs: {overview.TotalPLCs}{Environment.NewLine}" &
                           $"Connected PLCs: {overview.ConnectedPLCs}{Environment.NewLine}" &
                           $"Disconnected PLCs: {overview.DisconnectedPLCs}{Environment.NewLine}" &
                           $"Active Polling PLCs: {overview.PollingPLCs}{Environment.NewLine}" &
                           $"Total Tags Monitored: {overview.TotalTags} (Assigned: {overview.AssignedTags}, Unassigned: {overview.UnassignedTags}){Environment.NewLine}" &
                           $"Application Uptime: {If(overview.ApplicationUptime.HasValue, overview.ApplicationUptime.Value.ToString("hh\:mm\:ss"), "N/A")}"
                SetLabelIfChanged(lblPlcOverviewContent, text)
            Else
                SetLabelIfChanged(lblPlcOverviewContent, "No PLCs configured.")
            End If
        Catch ex As Exception
            LoggingService.Instance.LogError($"Failed to populate PLC Overview: {ex.Message}", "ProfessionalDashboardControl")
        End Try

    End Sub

    Private Sub PopulateAlarmSummary()

        If _alarmStatisticsService Is Nothing Then Exit Sub

        Try
            Dim alarmStats = _alarmStatisticsService.BuildStatistics()
            If alarmStats IsNot Nothing Then
                Dim text = $"Active Alarms: {alarmStats.ActiveAlarms}{Environment.NewLine}" &
                           $"Total Alarms Raised: {alarmStats.TotalAlarms}{Environment.NewLine}" &
                           $"Cleared Alarms: {alarmStats.ClearedAlarms}{Environment.NewLine}" &
                           $"Acknowledged Alarms: {alarmStats.AcknowledgedAlarms}{Environment.NewLine}" &
                           $"Priority Breakdown: High {alarmStats.HighPriorityAlarms} | Med {alarmStats.MediumPriorityAlarms} | Low {alarmStats.LowPriorityAlarms}{Environment.NewLine}" &
                           $"Alarm Rate: {alarmStats.AlarmRate:F1} alarms/hr"
                SetLabelIfChanged(lblAlarmSummaryContent, text)
            Else
                SetLabelIfChanged(lblAlarmSummaryContent, "No alarm data available.")
            End If
        Catch ex As Exception
            LoggingService.Instance.LogError($"Failed to populate Alarm Summary: {ex.Message}", "ProfessionalDashboardControl")
        End Try

    End Sub

    Private Sub PopulateRuntimeStatistics()

        If _runtimeStatisticsService Is Nothing Then Exit Sub

        Try
            Dim stats = _runtimeStatisticsService.RefreshStatistics()
            If stats IsNot Nothing Then
                Dim text = $"CPU Utilization: {If(stats.CpuUsage.HasValue, stats.CpuUsage.Value.ToString("F1") & "%", "N/A")}{Environment.NewLine}" &
                           $"Managed Memory: {If(stats.MemoryUsageMB.HasValue, stats.MemoryUsageMB.Value.ToString("F1") & " MB", "N/A")}{Environment.NewLine}" &
                           $"Working Set: {If(stats.WorkingSetMB.HasValue, stats.WorkingSetMB.Value.ToString("F1") & " MB", "N/A")}{Environment.NewLine}" &
                           $"Active Threads: {If(stats.ThreadCount.HasValue, stats.ThreadCount.Value.ToString(), "N/A")}{Environment.NewLine}" &
                           $"Connected PLCs: {stats.ConnectedPLCCount} | Polling: {stats.PollingPLCCount}{Environment.NewLine}" &
                           $"Pending Writes: {stats.PendingWriteCount} | Active Alarms: {stats.ActiveAlarmCount}"
                SetLabelIfChanged(lblRuntimeStatsContent, text)
            Else
                SetLabelIfChanged(lblRuntimeStatsContent, "No runtime statistics available.")
            End If
        Catch ex As Exception
            LoggingService.Instance.LogError($"Failed to populate Runtime Statistics: {ex.Message}", "ProfessionalDashboardControl")
        End Try

    End Sub

    Private Sub PopulateQuickStatus()

        If _connectionAnalyticsService Is Nothing Then Exit Sub

        Try
            Dim analytics = _connectionAnalyticsService.BuildAnalytics()
            If analytics IsNot Nothing Then
                Dim text = $"Total PLCs Tracked: {analytics.TotalPLCs}{Environment.NewLine}" &
                           $"Connected PLCs: {analytics.ConnectedPLCs} | Disconnected: {analytics.DisconnectedPLCs}{Environment.NewLine}" &
                           $"Recovering PLCs: {analytics.RecoveringPLCs}{Environment.NewLine}" &
                           $"Connection Attempts: {analytics.TotalConnectionAttempts} (Success: {analytics.SuccessfulConnections}, Failed: {analytics.FailedConnections}){Environment.NewLine}" &
                           $"Connection Success Rate: {analytics.ConnectionSuccessRate:F1}%{Environment.NewLine}" &
                           $"Most Reliable PLC: {If(analytics.MostReliablePLC, "N/A")}"
                SetLabelIfChanged(lblQuickStatusContent, text)
            Else
                SetLabelIfChanged(lblQuickStatusContent, "No connection analytics available.")
            End If
        Catch ex As Exception
            LoggingService.Instance.LogError($"Failed to populate Quick Status: {ex.Message}", "ProfessionalDashboardControl")
        End Try

    End Sub

    Private Sub SetLabelIfChanged(lbl As Label, newText As String)
        If lbl IsNot Nothing AndAlso lbl.Text <> newText Then
            lbl.Text = newText
        End If
    End Sub

    Private Sub ApplyTheme()

        Try
            ApplyKpiIcons()

            ' Sprint 32.1: pulled from ThemeService's own ThemePalette
            ' (the single source of truth for both Light and Dark colors)
            ' instead of a second, hand-maintained set of RGB literals that
            ' happened to match it.
            Dim palette As ThemePalette = ThemeService.Instance.GetPalette(ThemeService.Instance.CurrentEffectiveTheme)
            Dim backColor = palette.WindowBackColor
            Dim cardColor = palette.PanelBackColor
            Dim textColor = palette.PanelForeColor
            Dim subtextColor = palette.MutedForeColor

            Me.BackColor = backColor
            pnlHeaderBar.BackColor = cardColor
            lblTitle.ForeColor = textColor
            lblLastUpdated.ForeColor = subtextColor

            pnlKpiPlc.BackColor = cardColor
            lblKpiPlcTitle.ForeColor = subtextColor
            lblKpiPlcValue.ForeColor = textColor
            lblKpiPlcSubtext.ForeColor = subtextColor

            pnlKpiAlarms.BackColor = cardColor
            lblKpiAlarmsTitle.ForeColor = subtextColor
            lblKpiAlarmsValue.ForeColor = textColor
            lblKpiAlarmsSubtext.ForeColor = subtextColor

            pnlKpiThroughput.BackColor = cardColor
            lblKpiThroughputTitle.ForeColor = subtextColor
            lblKpiThroughputValue.ForeColor = textColor
            lblKpiThroughputSubtext.ForeColor = subtextColor

            pnlKpiHealth.BackColor = cardColor
            lblKpiHealthTitle.ForeColor = subtextColor
            lblKpiHealthValue.ForeColor = textColor
            lblKpiHealthSubtext.ForeColor = subtextColor

            pnlPlcOverview.BackColor = cardColor
            lblPlcOverviewTitle.ForeColor = textColor
            lblPlcOverviewContent.ForeColor = subtextColor

            pnlAlarmSummary.BackColor = cardColor
            lblAlarmSummaryTitle.ForeColor = textColor
            lblAlarmSummaryContent.ForeColor = subtextColor

            pnlRuntimeStats.BackColor = cardColor
            lblRuntimeStatsTitle.ForeColor = textColor
            lblRuntimeStatsContent.ForeColor = subtextColor

            pnlQuickStatus.BackColor = cardColor
            lblQuickStatusTitle.ForeColor = textColor
            lblQuickStatusContent.ForeColor = subtextColor
        Catch
        End Try

    End Sub

    Private Sub ApplyLocalization()

        Try
            lblTitle.Text = LocalizationService.Instance.Translate("DashboardTitle")
            lblKpiPlcTitle.Text = LocalizationService.Instance.Translate("KpiConnectedPlcs")
            lblKpiAlarmsTitle.Text = LocalizationService.Instance.Translate("KpiActiveAlarms")
            lblKpiThroughputTitle.Text = LocalizationService.Instance.Translate("KpiThroughput")
            lblKpiHealthTitle.Text = LocalizationService.Instance.Translate("KpiSystemHealth")

            lblPlcOverviewTitle.Text = LocalizationService.Instance.Translate("PanelPlcOverview")
            lblAlarmSummaryTitle.Text = LocalizationService.Instance.Translate("PanelAlarmSummary")
            lblRuntimeStatsTitle.Text = LocalizationService.Instance.Translate("PanelRuntimeStats")
            lblQuickStatusTitle.Text = LocalizationService.Instance.Translate("PanelQuickStatus")
        Catch
        End Try

    End Sub

End Class
