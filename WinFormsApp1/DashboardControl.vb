' Sprint 15.1: live monitoring dashboard, replacing the earlier
' placeholder label. Purely a rendering of DashboardService.BuildOverview() -
' this control performs no aggregation itself and no PLC communication.
'
' Bug fix (Connected/Polling cards stuck at 0): PopulateOverview() used to
' only ever run once, at construction, and again on a manual "Refresh
' Dashboard" click - so the Connected/Polling PLC cards never moved unless
' a user happened to click Refresh after a PLC connected or started
' polling. DashboardService.OverviewChanged now fires whenever
' PLCConnectionManager/PLCPollingManager's own Connected/Disconnected/
' PollingStarted/PollingStopped events fire.
'
' UI improvement (fully live Dashboard): the "Refresh Dashboard" button is
' gone entirely - DashboardService.OverviewChanged now also relays
' DiagnosticsControl's ReadStatisticsChanged/WriteStatisticsChanged/
' CommunicationErrorChanged, PLCService's AlarmRaised/AlarmCleared, and
' TagManagerControl's TagsChanged (Sprint 15.6/RuntimeStatisticsService's
' own numbers ride along on the same full refresh, since they're built from
' the same underlying counters). RefreshAllPanels() - the single method
' both the constructor and the event handler call - is exactly the same
' full pass "Refresh Dashboard" used to trigger manually; nothing about
' *what* gets refreshed changed, only *when*. Every label write now goes
' through SetLabelIfChanged, so a panel whose numbers haven't moved since
' the last refresh performs no redraw at all. PLCRecoveryManager reconnects
' PLCs from its own background Task, so the event handler marshals to the
' UI thread first - the same InvokeRequired/Invoke pattern already used by
' AlarmControl/DiagnosticsControl for their own PLCService subscriptions.
'
' Premium redesign: every statistics GroupBox that used to sit directly on
' the page (System Summary, Read/Write/Alarm Statistics, Connection
' Analytics, Runtime Statistics, Performance Dashboard) is now built here
' in code as a white "card" (matching PLCMonitorControl/DiagnosticsControl's
' visual language) instead of a Designer.vb GroupBox with absolute-
' positioned children - this also removes the old RescaleGroupBoxColumns
' proportional-rescale workaround entirely, since Dock/TableLayoutPanel-
' based layout doesn't need it. Every Populate* method's actual
' calculation/data-source call is unchanged; only where each value gets
' displayed changed.
Public Class DashboardControl

    Private ReadOnly _dashboardService As DashboardService

    ' Sprint 15.2: rendered independently of DashboardOverview -
    ' RefreshAllPanels() repopulates both in the same pass, but neither
    ' service depends on the other.
    Private ReadOnly _readStatisticsService As ReadStatisticsService

    ' Sprint 15.3: same independence as _readStatisticsService -
    ' RefreshAllPanels() repopulates all three in the same pass, but none
    ' depends on another.
    Private ReadOnly _writeStatisticsService As WriteStatisticsService

    ' Sprint 15.4: same independence as the other two statistics services.
    Private ReadOnly _alarmStatisticsService As AlarmStatisticsService

    ' Sprint 15.5: same independence as the other statistics services.
    Private ReadOnly _connectionAnalyticsService As ConnectionAnalyticsService

    ' Sprint 15.6: same independence as the other statistics services.
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService

    ' Sprint 15.7: combines every statistics service above - built and
    ' populated last, after all the individual panels, but otherwise
    ' independent (RefreshAllPanels() repopulates all of them in one pass).
    Private ReadOnly _performanceDashboardService As PerformanceDashboardService

    ' Premium redesign: every value/KPI-tile control the new layout builds
    ' is looked up by a short key instead of a dedicated Designer.vb field -
    ' see BuildXxxCard()/AddInfoRow()/AddKpiTile() and SetValueIfExists(),
    ' which preserves SetLabelIfChanged's original "only redraw if the text
    ' actually changed" behavior.
    Private ReadOnly _values As New Dictionary(Of String, Label)
    Private _advancedContent As Panel
    Private _advancedToggle As Label
    Private _advancedExpanded As Boolean = False

    Public Sub New(dashboardService As DashboardService,
                   readStatisticsService As ReadStatisticsService,
                   writeStatisticsService As WriteStatisticsService,
                   alarmStatisticsService As AlarmStatisticsService,
                   connectionAnalyticsService As ConnectionAnalyticsService,
                   runtimeStatisticsService As RuntimeStatisticsService,
                   performanceDashboardService As PerformanceDashboardService)

        InitializeComponent()

        _dashboardService = dashboardService
        _readStatisticsService = readStatisticsService
        _writeStatisticsService = writeStatisticsService
        _alarmStatisticsService = alarmStatisticsService
        _connectionAnalyticsService = connectionAnalyticsService
        _runtimeStatisticsService = runtimeStatisticsService
        _performanceDashboardService = performanceDashboardService

        GradientBackground.Apply(pnlContent, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        BuildLayout()

        AddHandler _dashboardService.OverviewChanged, AddressOf DashboardService_OverviewChanged

        RefreshAllPanels()

    End Sub

    ' -----------------------------------------------------------------
    ' Layout construction (premium redesign)
    ' -----------------------------------------------------------------

    ' Dock=Top children stack with the LAST one added ending up topmost
    ' (the same rule already relied on throughout this app - see
    ' DiagnosticsControl/Form1's nav sidebar) - so these are added in
    ' reverse of the intended visual order: Advanced content at the very
    ' bottom, the KPI row (already fully built in Designer.vb) added last
    ' so it stays the first thing the operator sees.
    Private Sub BuildLayout()

        ApplyKpiCardIcons()

        pnlContent.Controls.Add(BuildAdvancedSection())
        pnlContent.Controls.Add(BuildAdvancedToggle())
        pnlContent.Controls.Add(BuildAlarmCard())
        pnlContent.Controls.Add(BuildReadWriteRow())
        pnlContent.Controls.Add(BuildHealthCard())
        pnlContent.Controls.Add(flpKpiCards)

    End Sub

    ' Small IconService glyph in the top-left corner of each existing KPI
    ' card - purely decorative, the cards/labels/values underneath are
    ' completely unchanged.
    Private Sub ApplyKpiCardIcons()

        AddCardIcon(pnlCardConnected, IconType.KpiConnectedPlcs, Color.SeaGreen)
        AddCardIcon(pnlCardPolling, IconType.PlcConnect, Color.RoyalBlue)
        AddCardIcon(pnlCardAlarms, IconType.KpiActiveAlarms, Color.Firebrick)
        AddCardIcon(pnlCardCommErrors, IconType.StatusError, Color.DarkOrange)
        AddCardIcon(pnlCardTotalTags, IconType.NavTagManager, Color.Purple)
        AddCardIcon(pnlCardAssignedTags, IconType.StatusSuccess, Color.Purple)
        AddCardIcon(pnlCardUnassignedTags, IconType.StatusWarning, Color.Purple)
        AddCardIcon(pnlCardUptime, IconType.KpiSystemHealth, Color.DimGray)

    End Sub

    Private Sub AddCardIcon(card As Panel, iconType As IconType, tint As Color)

        Dim options As New IconOptions With {.Size = IconSize.Size24, .TintColor = tint}

        Dim icon As New PictureBox() With {
            .Image = IconService.Instance.GetIcon(iconType, options),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .Size = New Size(24, 24),
            .Location = New Point(card.Width - 44, 15),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.Transparent
        }

        card.Controls.Add(icon)

    End Sub

    ' Optimization pass: every card now gets a colored left accent bar and a
    ' thin border so adjacent cards read as clearly separate surfaces
    ' instead of blending into the page background and each other. Also
    ' fixes a real layout bug: several cards used to position a
    ' right-anchored control (reset buttons, KPI tile rows) via a guessed
    ' pixel X - but a Dock=Fill card's real Width isn't known yet at the
    ' point code runs inside BuildXxxCard() (it's still the WinForms
    ' default ~100-200px until the control tree is actually laid out), so
    ' the anchor's "distance from the right edge" got established against
    ' the wrong baseline and could push content far outside the card once
    ' the real width resolved - exactly the "içine girmiş" (overlapping/
    ' jumbled) look reported. Every header/tile row below now uses
    ' Dock=Top/Left/Right/Fill exclusively, which WinForms recomputes fresh
    ' from the real parent size on every layout pass - immune to this.
    Private Function CreateCardShell(height As Integer) As Panel

        Return New Panel() With {
            .Dock = DockStyle.Top,
            .BackColor = Color.White,
            .Height = height,
            .Margin = New Padding(0, 0, 0, 20),
            .BorderStyle = BorderStyle.FixedSingle
        }

    End Function

    ' Adds the colored left accent bar - always called LAST, after every
    ' other Dock-based child is already on the card. Docked children stack
    ' with the most-recently-added one claiming its edge first/outermost
    ' (the same rule the rest of this app's Dock=Top stacking already
    ' relies on) - adding the accent bar last is what makes it span the
    ' card's full height instead of only the strip below the header.
    Private Sub FinalizeCard(card As Panel, accentColor As Color)

        Dim accent As New Panel() With {
            .Dock = DockStyle.Left,
            .Width = 5,
            .BackColor = accentColor
        }

        card.Controls.Add(accent)

    End Sub

    ' A fixed-height strip (title left-aligned, an optional button docked
    ' right) - the button's position never depends on the card's real
    ' width being known yet, since Dock=Right is recomputed on every real
    ' layout pass rather than fixed at creation time.
    Private Function AddCardHeader(card As Panel, title As String, Optional actionButton As Button = Nothing, Optional icon As IconType? = Nothing) As Panel

        Dim header As New Panel() With {.Dock = DockStyle.Top, .Height = 46}

        Dim titleLbl As New Label() With {
            .Text = title,
            .Dock = DockStyle.Left,
            .AutoSize = True,
            .Padding = New Padding(If(icon.HasValue, 41, 15), 16, 0, 0),
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Color.Black
        }
        header.Controls.Add(titleLbl)

        If icon.HasValue Then
            AddTitleIcon(header, icon.Value, New Point(15, 14))
        End If

        If actionButton IsNot Nothing Then

            ' Hosted in its own small Dock=Right strip (rather than docking
            ' the button directly) purely for margin/padding control - a
            ' fixed-width host is safe here since it's a Dock claim, not a
            ' guessed pixel position.
            Dim buttonHost As New Panel() With {.Dock = DockStyle.Right, .Width = 140, .Padding = New Padding(10, 9, 15, 9)}

            actionButton.Dock = DockStyle.Fill
            actionButton.Visible = True

            buttonHost.Controls.Add(actionButton)
            header.Controls.Add(buttonHost)

        End If

        card.Controls.Add(header)

        Return header

    End Function

    ' hasIcon shifts the title text right to leave room for a 20px icon -
    ' the icon itself is added separately (AddTitleIcon) by the caller right
    ' after parenting this Label, since a Label handed back by this function
    ' has no Parent yet to add a sibling PictureBox to.
    Private Function CreateCardTitle(text As String, Optional hasIcon As Boolean = False) As Label

        Return New Label() With {
            .Text = text,
            .Location = New Point(If(hasIcon, 46, 20), 14),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Color.Black
        }

    End Function

    Private Sub AddTitleIcon(parent As Control, icon As IconType, location As Point)

        Dim pic As New PictureBox() With {
            .Image = IconService.Instance.GetIcon(icon, New IconOptions With {.Size = 18, .TintColor = Color.FromArgb(70, 70, 70)}),
            .Size = New Size(20, 20),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .BackColor = Color.Transparent,
            .Location = location
        }

        parent.Controls.Add(pic)

    End Sub

    Private Function AddKpiTile(parent As TableLayoutPanel, col As Integer, row As Integer, caption As String, key As String, accentColor As Color, Optional icon As IconType? = Nothing) As Panel

        Dim mini As New Panel() With {.Dock = DockStyle.Fill, .Margin = New Padding(4), .BackColor = Color.FromArgb(246, 248, 250)}

        Dim topStripe As New Panel() With {.Dock = DockStyle.Top, .Height = 3, .BackColor = accentColor}

        Dim captionLbl As New Label() With {
            .Text = caption,
            .Dock = DockStyle.Bottom,
            .Height = 22,
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = accentColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoEllipsis = True
        }

        mini.Controls.Add(valueLbl)
        mini.Controls.Add(captionLbl)
        mini.Controls.Add(topStripe)

        If icon.HasValue Then

            Dim pic As New PictureBox() With {
                .Image = IconService.Instance.GetIcon(icon.Value, New IconOptions With {.Size = 15, .TintColor = accentColor}),
                .Dock = DockStyle.Top,
                .Height = 22,
                .SizeMode = PictureBoxSizeMode.CenterImage,
                .BackColor = Color.Transparent
            }
            mini.Controls.Add(pic)

        End If

        _values(key) = valueLbl

        parent.Controls.Add(mini, col, row)

        Return mini

    End Function

    Private Function AddInfoRow(parent As Control, y As Integer, caption As String, key As String) As Integer

        Dim captionLbl As New Label() With {
            .Text = caption & " :",
            .Location = New Point(20, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = Color.Gray
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Location = New Point(260, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.Black
        }

        parent.Controls.Add(captionLbl)
        parent.Controls.Add(valueLbl)
        _values(key) = valueLbl

        Return y + 26

    End Function

    ' 1. System Health - promoted from the bottom of the old page (it used
    ' to be buried inside "Performance Dashboard", the very last GroupBox)
    ' to right under the KPI row, since an overall health verdict is
    ' exactly the "essential information" an operator should see first.
    Private Function BuildHealthCard() As Panel

        Dim card As Panel = CreateCardShell(226)

        Dim tiles As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 110,
            .Padding = New Padding(15, 0, 15, 0),
            .ColumnCount = 5,
            .RowCount = 1
        }
        For i As Integer = 0 To 4
            tiles.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next
        tiles.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        AddKpiTile(tiles, 0, 0, "Overall Health", "OverallHealth", Color.DimGray, IconType.KpiSystemHealth)
        AddKpiTile(tiles, 1, 0, "Communication", "CommHealth", Color.DimGray, IconType.SettingsCommunication)
        AddKpiTile(tiles, 2, 0, "PLC Health", "PlcHealth", Color.DimGray, IconType.PlcDevice)
        AddKpiTile(tiles, 3, 0, "System Health", "SystemHealthScore", Color.DimGray, IconType.StatusInfo)
        AddKpiTile(tiles, 4, 0, "Performance Score", "PerformanceScore", Color.DimGray, IconType.KpiThroughput)

        card.Controls.Add(tiles)

        AddInfoRowInline(card, 20, 191, "Total PLCs", "SummaryTotalPlcs")
        AddInfoRowInline(card, 220, 191, "Disconnected", "SummaryDisconnected")

        AddCardHeader(card, "System Health", icon:=IconType.KpiSystemHealth)
        FinalizeCard(card, AppColors.Primary)

        Return card

    End Function

    Private Sub AddInfoRowInline(parent As Control, x As Integer, y As Integer, caption As String, key As String)

        Dim captionLbl As New Label() With {
            .Text = caption & " :",
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Location = New Point(x + 90, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.Black
        }

        parent.Controls.Add(captionLbl)
        parent.Controls.Add(valueLbl)
        _values(key) = valueLbl

    End Sub

    ' 2. Read Statistics | Write Statistics side by side - KPI tiles for
    ' the headline numbers, compact rows underneath for latency detail.
    Private Function BuildReadWriteRow() As TableLayoutPanel

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 260,
            .ColumnCount = 2,
            .RowCount = 1,
            .Margin = New Padding(0, 0, 0, 20)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        table.Controls.Add(BuildReadCard(), 0, 0)
        table.Controls.Add(BuildWriteCard(), 1, 0)

        Return table

    End Function

    Private Function BuildReadCard() As Panel

        Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(0, 0, 10, 0), .BorderStyle = BorderStyle.FixedSingle}

        Dim tiles As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 90,
            .Padding = New Padding(15, 0, 15, 0),
            .ColumnCount = 3,
            .RowCount = 1
        }
        For i As Integer = 0 To 2
            tiles.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3F))
        Next
        tiles.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        AddKpiTile(tiles, 0, 0, "Total Reads", "TotalReads", AppColors.Primary, IconType.ActionSearch)
        AddKpiTile(tiles, 1, 0, "Success Rate", "SuccessRate", Color.SeaGreen, IconType.StatusSuccess)
        AddKpiTile(tiles, 2, 0, "Failed", "FailedReads", AppColors.Danger, IconType.StatusError)

        card.Controls.Add(tiles)

        Dim y As Integer = 152
        y = AddInfoRow(card, y, "Average Latency", "AverageLatency")
        y = AddInfoRow(card, y, "Current / Min / Max", "ReadLatencyRange")
        AddInfoRow(card, y, "Last Read Time", "LastReadTime")

        AddCardHeader(card, "Read Statistics", btnResetStatistics, IconType.ActionSearch)
        FinalizeCard(card, AppColors.Primary)

        Return card

    End Function

    Private Function BuildWriteCard() As Panel

        Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(10, 0, 0, 0), .BorderStyle = BorderStyle.FixedSingle}

        Dim tiles As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 90,
            .Padding = New Padding(15, 0, 15, 0),
            .ColumnCount = 3,
            .RowCount = 1
        }
        For i As Integer = 0 To 2
            tiles.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3F))
        Next
        tiles.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        AddKpiTile(tiles, 0, 0, "Total Writes", "TotalWrites", Color.FromArgb(230, 126, 34), IconType.ActionSave)
        AddKpiTile(tiles, 1, 0, "Success Rate", "WriteSuccessRate", Color.SeaGreen, IconType.StatusSuccess)
        AddKpiTile(tiles, 2, 0, "Failed", "FailedWrites", AppColors.Danger, IconType.StatusError)

        card.Controls.Add(tiles)

        Dim y As Integer = 152
        y = AddInfoRow(card, y, "Average Latency", "WriteAverageLatency")
        y = AddInfoRow(card, y, "Pending Writes", "PendingWrites")
        AddInfoRow(card, y, "Last Write Time", "LastWriteTime")

        AddCardHeader(card, "Write Statistics", btnResetWriteStatistics, IconType.ActionSave)
        FinalizeCard(card, Color.FromArgb(230, 126, 34))

        Return card

    End Function

    ' 3. Alarm Statistics - one full-width card: headline counts as tiles,
    ' priority breakdown + rate/most-recent as compact rows.
    Private Function BuildAlarmCard() As Panel

        Dim card As Panel = CreateCardShell(246)

        Dim tiles As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 90,
            .Padding = New Padding(15, 0, 15, 0),
            .ColumnCount = 6,
            .RowCount = 1
        }
        For i As Integer = 0 To 5
            tiles.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / 6.0F))
        Next
        tiles.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        AddKpiTile(tiles, 0, 0, "Total", "TotalAlarms", Color.DimGray, IconType.AlarmBell)
        AddKpiTile(tiles, 1, 0, "Active", "ActiveAlarmsStat", AppColors.Danger, IconType.AlarmActive)
        AddKpiTile(tiles, 2, 0, "Cleared", "ClearedAlarms", Color.SeaGreen, IconType.AlarmCleared)
        AddKpiTile(tiles, 3, 0, "High", "HighPriority", AppColors.Danger, IconType.StatusWarning)
        AddKpiTile(tiles, 4, 0, "Medium", "MediumPriority", Color.DarkOrange, IconType.StatusWarning)
        AddKpiTile(tiles, 5, 0, "Low", "LowPriority", Color.Goldenrod, IconType.StatusWarning)

        card.Controls.Add(tiles)

        Dim y As Integer = 152
        AddInfoRowInline(card, 20, y, "Acknowledged", "AcknowledgedAlarms")
        AddInfoRowInline(card, 220, y, "Alarm Rate", "AlarmRate")
        AddInfoRowInline(card, 460, y, "Last Alarm", "LastAlarmTime")

        Dim mostRecentCaption As New Label() With {
            .Text = "Most Recent :",
            .Location = New Point(20, y + 30),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray
        }
        Dim mostRecentValue As New Label() With {
            .Text = "--",
            .Location = New Point(110, y + 30),
            .AutoSize = True,
            .MaximumSize = New Size(1080, 0),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.Black
        }
        card.Controls.Add(mostRecentCaption)
        card.Controls.Add(mostRecentValue)
        _values("MostRecentAlarm") = mostRecentValue

        AddCardHeader(card, "Alarm Statistics", btnResetAlarmStatistics, IconType.AlarmBell)
        FinalizeCard(card, AppColors.Danger)

        Return card

    End Function

    ' 4. Advanced (collapsed by default) - Connection Analytics, Runtime
    ' Statistics, and the extended Performance Dashboard breakdown, all of
    ' which either duplicate a number already shown above (Connected PLCs,
    ' Read/Write Success Rate, CPU/Memory, Uptime) or are detailed enough
    ' to not need front-page space.
    Private Function BuildAdvancedToggle() As Label

        Dim toggle As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 40,
            .BackColor = Color.White,
            .Text = "  ▶  Advanced Details (Connection Analytics, Runtime, Performance)",
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = AppColors.Primary,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Cursor = Cursors.Hand,
            .Margin = New Padding(0, 0, 0, 20)
        }
        AddHandler toggle.Click, AddressOf AdvancedToggle_Click
        _advancedToggle = toggle

        Return toggle

    End Function

    Private Sub AdvancedToggle_Click(sender As Object, e As EventArgs)

        _advancedExpanded = Not _advancedExpanded
        _advancedContent.Visible = _advancedExpanded
        _advancedToggle.Text = If(_advancedExpanded,
            "  ▼  Advanced Details (Connection Analytics, Runtime, Performance)",
            "  ▶  Advanced Details (Connection Analytics, Runtime, Performance)")

    End Sub

    Private Function BuildAdvancedSection() As Panel

        Dim outer As New Panel() With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Visible = False,
            .Margin = New Padding(0)
        }
        _advancedContent = outer

        Dim grid As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 2,
            .RowCount = 2
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        For i As Integer = 0 To 1
            grid.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next

        AddGridCard(grid, BuildConnectionAnalyticsCard(), 0, 0)
        AddGridCard(grid, BuildRuntimeStatisticsCard(), 1, 0)

        Dim perfCard As Panel = BuildPerformanceDetailCard()
        perfCard.Dock = DockStyle.Top
        perfCard.Margin = New Padding(0, 0, 0, 20)
        grid.SetColumnSpan(perfCard, 2)
        grid.Controls.Add(perfCard, 0, 1)

        outer.Controls.Add(grid)

        Return outer

    End Function

    Private Sub AddGridCard(grid As TableLayoutPanel, card As Panel, col As Integer, row As Integer)

        card.Dock = DockStyle.Top
        card.Margin = New Padding(If(col = 0, 0, 10), 0, If(col = 0, 10, 0), 20)

        grid.Controls.Add(card, col, row)

    End Sub

    Private Function BuildConnectionAnalyticsCard() As Panel

        Dim rows As String()() = {
            New String() {"Total PLCs", "TotalPlcsAnalytics"},
            New String() {"Connected PLCs", "ConnectedPlcsAnalytics"},
            New String() {"Disconnected PLCs", "DisconnectedPlcsAnalytics"},
            New String() {"Recovering PLCs", "RecoveringPlcs"},
            New String() {"Connection Attempts", "ConnectionAttempts"},
            New String() {"Successful Connections", "SuccessfulConnections"},
            New String() {"Failed Connections", "FailedConnections"},
            New String() {"Connection Success Rate", "ConnectionSuccessRate"},
            New String() {"Average Connection Duration", "AverageConnectionDuration"},
            New String() {"Longest Connection Duration", "LongestConnectionDuration"},
            New String() {"Total Connected Time", "TotalConnectedTime"},
            New String() {"Most Reliable PLC", "MostReliablePlc"},
            New String() {"Least Reliable PLC", "LeastReliablePlc"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Connection Analytics", hasIcon:=True))
        AddTitleIcon(card, IconType.PlcConnect, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, Color.SlateGray)

        Return card

    End Function

    Private Function BuildRuntimeStatisticsCard() As Panel

        Dim rows As String()() = {
            New String() {"Application Uptime", "AppUptime"},
            New String() {"CPU Usage", "CpuUsage"},
            New String() {"Managed Memory", "ManagedMemory"},
            New String() {"Working Set", "WorkingSet"},
            New String() {"Thread Count", "ThreadCount"},
            New String() {"Connected PLCs", "RuntimeConnectedPlcs"},
            New String() {"Polling PLCs", "RuntimePollingPlcs"},
            New String() {"Pending Writes", "RuntimePendingWrites"},
            New String() {"Active Alarms", "RuntimeActiveAlarms"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Runtime Statistics", hasIcon:=True))
        AddTitleIcon(card, IconType.KpiThroughput, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, Color.SlateGray)

        Return card

    End Function

    Private Function BuildPerformanceDetailCard() As Panel

        Dim rows As String()() = {
            New String() {"Connected PLCs", "PerfConnectedPlcs"},
            New String() {"Polling PLCs", "PerfPollingPlcs"},
            New String() {"Read Success Rate", "PerfReadSuccessRate"},
            New String() {"Write Success Rate", "PerfWriteSuccessRate"},
            New String() {"Communication Errors", "PerfCommErrors"},
            New String() {"Alarm Count", "PerfAlarmCount"},
            New String() {"CPU Usage", "PerfCpuUsage"},
            New String() {"Memory Usage", "PerfMemoryUsage"},
            New String() {"Application Uptime", "PerfUptime"}
        }

        Dim card As Panel = CreateCardShell(50 + CInt(Math.Ceiling(rows.Length / 3.0)) * 26 + 10)
        card.Controls.Add(CreateCardTitle("Performance Overview (Detail)", hasIcon:=True))
        AddTitleIcon(card, IconType.ReportChart, New Point(16, 12))

        Dim colWidth As Integer = 390
        For i As Integer = 0 To rows.Length - 1
            Dim col As Integer = i Mod 3
            Dim rowIndex As Integer = i \ 3
            AddInfoRowInline(card, 20 + col * colWidth, 50 + rowIndex * 26, rows(i)(0), rows(i)(1))
        Next

        FinalizeCard(card, Color.SlateGray)

        Return card

    End Function

    ' -----------------------------------------------------------------
    ' Data population (unchanged calculations - only the output target,
    ' via SetValueIfExists instead of SetLabelIfChanged, changed)
    ' -----------------------------------------------------------------

    ' The single full-refresh pass every qualifying application-state change
    ' now drives automatically - identical to what the removed "Refresh
    ' Dashboard" button used to trigger manually. Each Populate* method only
    ' rewrites a label whose text actually changed (SetValueIfExists), so a
    ' panel unaffected by whatever just changed costs nothing here.
    Private Sub RefreshAllPanels()

        PopulateOverview()
        PopulateReadStatistics()
        PopulateWriteStatistics()
        PopulateAlarmStatistics()
        PopulateConnectionAnalytics()
        PopulateRuntimeStatistics()
        PopulatePerformanceDashboard()

    End Sub

    ' Fires whenever a PLC connects/disconnects, polling starts/stops, a
    ' read/write/communication-error counter changes, an alarm is raised/
    ' cleared, or the Tag count changes - may arrive on PLCRecoveryManager's
    ' background recovery Task rather than the UI thread, so this always
    ' marshals back before touching any control.
    Private Sub DashboardService_OverviewChanged()

        If InvokeRequired Then
            Invoke(Sub() DashboardService_OverviewChanged())
            Return
        End If

        RefreshAllPanels()

        LoggingService.Instance.LogInfo("Dashboard automatically updated.", "DashboardControl")

    End Sub

    ' Only writes a Label's Text when it actually differs from what's
    ' already displayed - every Populate* method below routes its label
    ' updates through this, so a refresh triggered by (say) a single Read
    ' Statistics change doesn't force a redraw of Connection Analytics
    ' labels whose values haven't moved. No-ops silently if the key isn't
    ' currently on screen (e.g. the Advanced grid hasn't been touched, but
    ' its Labels always exist once BuildLayout() has run).
    Private Sub SetValueIfExists(key As String, newText As String, Optional color As Color? = Nothing)

        Dim lbl As Label = Nothing

        If Not _values.TryGetValue(key, lbl) Then Return

        If lbl.Text <> newText Then
            lbl.Text = newText
        End If

        If color.HasValue AndAlso lbl.ForeColor <> color.Value Then
            lbl.ForeColor = color.Value
        End If

    End Sub

    Private Sub PopulateOverview()

        Try

            Dim overview As DashboardOverview = _dashboardService.BuildOverview()

            lblConnectedValue.Text = overview.ConnectedPLCs.ToString()
            lblPollingValue.Text = overview.PollingPLCs.ToString()
            lblAlarmsValue.Text = overview.ActiveAlarms.ToString()
            lblCommErrorsValue.Text = overview.CommunicationErrors.ToString()

            lblTotalTagsValue.Text = overview.TotalTags.ToString()
            lblAssignedTagsValue.Text = overview.AssignedTags.ToString()
            lblUnassignedTagsValue.Text = overview.UnassignedTags.ToString()

            lblUptimeValue.Text =
                If(overview.ApplicationUptime.HasValue, FormatUptime(overview.ApplicationUptime.Value), "N/A")

            SetValueIfExists("SummaryTotalPlcs", overview.TotalPLCs.ToString())
            SetValueIfExists("SummaryDisconnected", overview.DisconnectedPLCs.ToString())

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Sub PopulateReadStatistics()

        Try

            Dim stats As ReadStatistics = _readStatisticsService.BuildStatistics()

            SetValueIfExists("TotalReads", stats.TotalReads.ToString())
            SetValueIfExists("SuccessRate", $"{stats.SuccessRate} %")
            SetValueIfExists("FailedReads", stats.FailedReads.ToString())

            SetValueIfExists("AverageLatency", If(stats.AverageReadLatency.HasValue, $"{Math.Round(stats.AverageReadLatency.Value, 1)} ms", "N/A"))

            SetValueIfExists("ReadLatencyRange",
                $"{If(stats.CurrentReadLatency.HasValue, $"{stats.CurrentReadLatency.Value}", "-")} / " &
                $"{If(stats.MinimumReadLatency.HasValue, $"{stats.MinimumReadLatency.Value}", "-")} / " &
                $"{If(stats.MaximumReadLatency.HasValue, $"{stats.MaximumReadLatency.Value}", "-")} ms")

            SetValueIfExists("LastReadTime", If(stats.LastReadTime.HasValue, stats.LastReadTime.Value.ToString("HH:mm:ss"), "N/A"))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Sub btnResetStatistics_Click(sender As Object, e As EventArgs) Handles btnResetStatistics.Click

        _readStatisticsService.ResetStatistics()
        PopulateReadStatistics()

    End Sub

    Private Sub PopulateWriteStatistics()

        Try

            Dim stats As WriteStatistics = _writeStatisticsService.BuildStatistics()

            SetValueIfExists("TotalWrites", stats.TotalWrites.ToString())
            SetValueIfExists("WriteSuccessRate", $"{stats.SuccessRate} %")
            SetValueIfExists("FailedWrites", stats.FailedWrites.ToString())

            SetValueIfExists("WriteAverageLatency", If(stats.AverageWriteLatency.HasValue, $"{Math.Round(stats.AverageWriteLatency.Value, 1)} ms", "N/A"))
            SetValueIfExists("LastWriteTime", If(stats.LastWriteTime.HasValue, stats.LastWriteTime.Value.ToString("HH:mm:ss"), "N/A"))

            SetValueIfExists("PendingWrites", stats.PendingWriteCount.ToString())

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Sub btnResetWriteStatistics_Click(sender As Object, e As EventArgs) Handles btnResetWriteStatistics.Click

        _writeStatisticsService.ResetStatistics()
        PopulateWriteStatistics()

    End Sub

    Private Sub PopulateAlarmStatistics()

        Try

            Dim stats As AlarmStatistics = _alarmStatisticsService.BuildStatistics()

            SetValueIfExists("TotalAlarms", stats.TotalAlarms.ToString())
            SetValueIfExists("ActiveAlarmsStat", stats.ActiveAlarms.ToString())
            SetValueIfExists("ClearedAlarms", stats.ClearedAlarms.ToString())
            SetValueIfExists("AcknowledgedAlarms", stats.AcknowledgedAlarms.ToString())

            SetValueIfExists("HighPriority", stats.HighPriorityAlarms.ToString())
            SetValueIfExists("MediumPriority", stats.MediumPriorityAlarms.ToString())
            SetValueIfExists("LowPriority", stats.LowPriorityAlarms.ToString())

            SetValueIfExists("AlarmRate", $"{stats.AlarmRate} /hour")

            SetValueIfExists("LastAlarmTime",
                If(stats.LastAlarmTime.HasValue, stats.LastAlarmTime.Value.ToString("HH:mm:ss"), "N/A"))

            SetValueIfExists("MostRecentAlarm",
                If(stats.MostRecentAlarm IsNot Nothing,
                   $"{stats.MostRecentAlarm.TagName} - {stats.MostRecentAlarm.Message} ({stats.MostRecentAlarm.Time:HH:mm:ss})",
                   "N/A"))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Sub PopulatePerformanceDashboard()

        Try

            Dim overview As SystemPerformanceOverview = _performanceDashboardService.BuildOverview()

            ApplyHealthTile("OverallHealth", overview.OverallHealth)
            ApplyHealthTile("CommHealth", overview.CommunicationHealth)
            ApplyHealthTile("PlcHealth", overview.PLCHealth)
            ApplyHealthTile("SystemHealthScore", overview.SystemHealth)
            ApplyHealthTile("PerformanceScore", overview.PerformanceScore)

            SetValueIfExists("PerfConnectedPlcs", overview.ConnectedPLCs.ToString())
            SetValueIfExists("PerfPollingPlcs", overview.PollingPLCs.ToString())
            SetValueIfExists("PerfReadSuccessRate", $"{overview.ReadSuccessRate} %")
            SetValueIfExists("PerfWriteSuccessRate", $"{overview.WriteSuccessRate} %")
            SetValueIfExists("PerfCommErrors", overview.CommunicationErrors.ToString())
            SetValueIfExists("PerfAlarmCount", overview.AlarmCount.ToString())

            SetValueIfExists("PerfCpuUsage", If(overview.CpuUsage.HasValue, $"{overview.CpuUsage.Value} %", "N/A"))
            SetValueIfExists("PerfMemoryUsage", If(overview.MemoryUsage.HasValue, $"{overview.MemoryUsage.Value} MB", "N/A"))
            SetValueIfExists("PerfUptime",
                If(overview.ApplicationUptime.HasValue, FormatDuration(overview.ApplicationUptime.Value), "N/A"))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    ' Sprint 15.7 status colors: 90-100% green, 70-89% yellow, below 70%
    ' red; N/A (Nothing) stays neutral gray rather than implying good or
    ' bad.
    Private Sub ApplyHealthTile(key As String, score As Double?)

        SetValueIfExists(key, If(score.HasValue, $"{score.Value}%", "N/A"), GetHealthColor(score))

    End Sub

    Private Function GetHealthColor(score As Double?) As Color

        If Not score.HasValue Then
            Return Color.DimGray
        End If

        If score.Value >= 90.0 Then
            Return Color.SeaGreen
        ElseIf score.Value >= 70.0 Then
            Return Color.Goldenrod
        Else
            Return Color.Firebrick
        End If

    End Function

    Private Sub btnResetAlarmStatistics_Click(sender As Object, e As EventArgs) Handles btnResetAlarmStatistics.Click

        _alarmStatisticsService.ResetStatistics()
        PopulateAlarmStatistics()

    End Sub

    Private Sub PopulateConnectionAnalytics()

        Try

            Dim analytics As ConnectionAnalytics = _connectionAnalyticsService.BuildAnalytics()

            SetValueIfExists("TotalPlcsAnalytics", analytics.TotalPLCs.ToString())
            SetValueIfExists("ConnectedPlcsAnalytics", analytics.ConnectedPLCs.ToString())
            SetValueIfExists("DisconnectedPlcsAnalytics", analytics.DisconnectedPLCs.ToString())
            SetValueIfExists("RecoveringPlcs", analytics.RecoveringPLCs.ToString())

            SetValueIfExists("ConnectionAttempts", analytics.TotalConnectionAttempts.ToString())
            SetValueIfExists("SuccessfulConnections", analytics.SuccessfulConnections.ToString())
            SetValueIfExists("FailedConnections", analytics.FailedConnections.ToString())
            SetValueIfExists("ConnectionSuccessRate", $"{analytics.ConnectionSuccessRate} %")

            SetValueIfExists("AverageConnectionDuration",
                If(analytics.AverageConnectionDuration.HasValue, FormatDuration(analytics.AverageConnectionDuration.Value), "N/A"))

            SetValueIfExists("LongestConnectionDuration",
                If(analytics.LongestConnectionDuration.HasValue, FormatDuration(analytics.LongestConnectionDuration.Value), "N/A"))

            SetValueIfExists("TotalConnectedTime",
                If(analytics.TotalConnectedTime.HasValue, FormatDuration(analytics.TotalConnectedTime.Value), "N/A"))

            SetValueIfExists("MostReliablePlc", If(analytics.MostReliablePLC, "N/A"))
            SetValueIfExists("LeastReliablePlc", If(analytics.LeastReliablePLC, "N/A"))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Function FormatDuration(duration As TimeSpan) As String

        If duration.TotalDays >= 1 Then
            Return $"{CInt(duration.TotalDays)}d {duration.Hours}h {duration.Minutes}m"
        End If

        Return $"{CInt(duration.TotalHours)}h {duration.Minutes}m {duration.Seconds}s"

    End Function

    Private Sub PopulateRuntimeStatistics()

        Try

            Dim stats As RuntimeStatistics = _runtimeStatisticsService.RefreshStatistics()

            SetValueIfExists("AppUptime",
                If(stats.ApplicationUptime.HasValue, FormatDuration(stats.ApplicationUptime.Value), "N/A"))

            SetValueIfExists("CpuUsage", If(stats.CpuUsage.HasValue, $"{stats.CpuUsage.Value} %", "N/A"))

            SetValueIfExists("ManagedMemory", If(stats.MemoryUsageMB.HasValue, $"{stats.MemoryUsageMB.Value} MB", "N/A"))
            SetValueIfExists("WorkingSet", If(stats.WorkingSetMB.HasValue, $"{stats.WorkingSetMB.Value} MB", "N/A"))
            SetValueIfExists("ThreadCount", If(stats.ThreadCount.HasValue, stats.ThreadCount.Value.ToString(), "N/A"))

            SetValueIfExists("RuntimeConnectedPlcs", stats.ConnectedPLCCount.ToString())
            SetValueIfExists("RuntimePollingPlcs", stats.PollingPLCCount.ToString())
            SetValueIfExists("RuntimePendingWrites", stats.PendingWriteCount.ToString())
            SetValueIfExists("RuntimeActiveAlarms", stats.ActiveAlarmCount.ToString())

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed: {ex.Message}", "DashboardControl")

        End Try

    End Sub

    Private Function FormatUptime(uptime As TimeSpan) As String

        If uptime.TotalDays >= 1 Then
            Return $"{CInt(uptime.TotalDays)}d {uptime.Hours}h {uptime.Minutes}m"
        End If

        Return $"{CInt(uptime.TotalHours)}h {uptime.Minutes}m {uptime.Seconds}s"

    End Function

End Class
