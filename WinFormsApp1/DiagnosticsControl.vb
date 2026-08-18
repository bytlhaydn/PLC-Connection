Imports S7.Net
Imports System.IO
Imports System.Net.Sockets

Public Class DiagnosticsControl

    ' Dashboard live-update bug fix: raised at the exact points the read/
    ' write/communication-error counters below already change (never a
    ' second copy of any of them) - DashboardService subscribes to these so
    ' the Dashboard can refresh itself the moment DiagnosticsControl's own
    ' state changes, instead of only on a manual Refresh click.
    Public Event ReadStatisticsChanged()
    Public Event WriteStatisticsChanged()
    Public Event CommunicationErrorChanged()

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _connectionTimer As New Timer()

    ' UI Optimization Task: CPU/Memory/Thread figures for the new
    ' Performance card. RuntimeStatisticsService itself is unchanged and
    ' already used identically by DashboardControl - this is the same
    ' read-only snapshot, just also displayed here.
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService

    Private _connectionStart As DateTime?
    Private _currentState As ConnectionState = ConnectionState.Disconnected
    Private _qualityColor As Color = Color.Gray
    Private _healthBadgeColor As Color = Color.Gray

    ' Connection Statistics (Sprint 10.4) - runtime-only, never persisted,
    ' reset when the app restarts. Every counter below is incremented from
    ' exactly one place, at the moment the real event it represents occurs,
    ' so nothing can be counted twice - see the Sprint 10.4 summary for the
    ' full mapping of event -> counter.
    Private _manualConnectCount As Integer
    Private _automaticStartupConnectCount As Integer
    Private _automaticReconnectCount As Integer
    Private _manualDisconnectCount As Integer
    Private _connectionLossCount As Integer

    Private _totalConnectedTimeTicks As Long
    Private _longestConnectionDuration As TimeSpan = TimeSpan.Zero
    Private _completedSessionCount As Integer
    Private _lastDisconnectTime As DateTime?

    ' Communication Errors (Sprint 10.7) - runtime-only counters fed by
    ' exceptions/events that already exist in the read cycle, write cycle,
    ' connect attempts and automatic reconnect sequence. No new PLC
    ' communication, timer, or exception handler is added anywhere - every
    ' RecordCommunicationError call below sits inside a Catch block or
    ' failure branch that was already there before this sprint.
    Private _readErrorCount As Integer
    Private _writeErrorCount As Integer
    Private _timeoutErrorCount As Integer
    Private _connectionErrorCount As Integer
    Private _reconnectFailureCount As Integer
    Private _protocolErrorCount As Integer

    Private _lastErrorType As CommErrorType?
    Private _lastErrorTime As DateTime?
    Private _lastErrorMessage As String

    ' Read/Write Performance (Sprint 10.8) - runtime-only, fed exclusively
    ' by the existing ReadAllTags() Stopwatch (already measuring
    ' Communication Latency - see PLCService.LastCommunicationLatencyMs)
    ' and a Stopwatch wrapped around the existing queued-write execution in
    ' Form1.PollingService_PollRequested. No new PLC read, write, timer, or
    ' background thread is introduced anywhere below. Average is kept as a
    ' running sum + sample count (like AverageLatencyMs/AveragePingMs
    ' already do), never by rescanning historical samples.
    Private _readSuccessCount As Integer
    Private _readFailureCount As Integer
    Private _currentReadTimeMs As Long?
    Private _minReadTimeMs As Long?
    Private _maxReadTimeMs As Long?
    Private _readTimeSumMs As Long
    Private _readTimeSampleCount As Integer

    ' Sprint 15.2 (Read Statistics): the DateTime UpdateLastRead() was
    ' already computing and formatting into the Last Read label, now also
    ' kept here so ReadStatisticsService can reuse the exact same timestamp
    ' instead of the app tracking "last successful read" a second time.
    Private _lastReadTime As DateTime?

    Private _writeSuccessCount As Integer
    Private _writeFailureCount As Integer
    Private _currentWriteTimeMs As Long?
    Private _minWriteTimeMs As Long?
    Private _maxWriteTimeMs As Long?
    Private _writeTimeSumMs As Long
    Private _writeTimeSampleCount As Integer

    ' Sprint 15.3 (Write Statistics): mirrors _lastReadTime.
    Private _lastWriteTime As DateTime?

    ' UI Optimization Task: every value/progress-bar control the new layout
    ' builds is looked up by a short key instead of a dedicated Designer.vb
    ' field - see BuildLayout()/AddInfoRow()/AddKpiCard()/AddProgressRow().
    Private ReadOnly _values As New Dictionary(Of String, Label)
    Private ReadOnly _progressBars As New Dictionary(Of String, ProgressBar)
    Private _warningsContainer As Panel
    Private _advancedContent As Panel
    Private _advancedToggle As Label
    ' Visual polish pass: expanded by default now - the collapsed default
    ' from the original "keep the primary screen focused" design left the
    ' page looking sparse (Health/Communication/Performance/Warnings alone
    ' don't fill a modern 1080p+ window), and every one of these 6 cards is
    ' real, already-tracked data the operator can act on, not filler.
    Private _advancedExpanded As Boolean = True
    Private _healthAccentBar As Control

    Public Sub New(
        plcService As PLCService,
        pollingService As PollingService,
        loggingService As LoggingService,
        runtimeStatisticsService As RuntimeStatisticsService)

        InitializeComponent()

        GradientBackground.Apply(pnlContent, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _plcService = plcService
        _pollingService = pollingService
        _loggingService = loggingService
        _runtimeStatisticsService = runtimeStatisticsService

        BuildLayout()

        AddHandler pnlStatusLed.Paint, AddressOf StatusLed_Paint
        AddHandler pnlQualityLed.Paint, AddressOf QualityLed_Paint

        ' Initial UI
        SetState(ConnectionState.Disconnected, Nothing)
        UpdateAlarmStatus(False, 0)
        UpdateHealthStatus()

        UpdatePing("--")

        UpdateLastRead(Nothing)
        UpdateLastWrite(Nothing)
        UpdateLastComm(Nothing)
        UpdateLatency(Nothing)
        UpdateConnectedSince(Nothing)
        UpdatePlcInformation()
        RefreshConnectionStatisticsDisplay()
        RefreshCommunicationErrorsDisplay()
        RefreshReadWritePerformanceDisplay()
        RefreshPerformanceCard()

        UpdatePolling(_pollingService.Interval)

        UpdateConnectionTime(TimeSpan.Zero)
        _connectionTimer.Interval = 1000
        AddHandler _connectionTimer.Tick, AddressOf ConnectionTimer_Tick

    End Sub

    ' -----------------------------------------------------------------
    ' Layout construction (UI Optimization Task)
    ' -----------------------------------------------------------------

    Private Sub BuildLayout()

        pnlContent.Controls.Add(BuildAdvancedSection())
        pnlContent.Controls.Add(BuildAdvancedToggle())
        pnlContent.Controls.Add(BuildWarningsCard())
        pnlContent.Controls.Add(BuildMiddleRow())
        pnlContent.Controls.Add(BuildHealthCard())

    End Sub

    Private Function CreateCardShell(height As Integer) As Panel

        Return New Panel() With {
            .Dock = DockStyle.Top,
            .BackColor = Color.White,
            .Height = height,
            .Margin = New Padding(0, 0, 0, 16),
            .Padding = New Padding(0),
            .BorderStyle = BorderStyle.FixedSingle
        }

    End Function

    ' Optimization pass: a colored left accent bar on every card, plus a
    ' thin border (set in CreateCardShell), so cards read as clearly
    ' separate surfaces on the page instead of blending into each other -
    ' always added LAST, after every other Dock-based child, since docked
    ' children stack with the most-recently-added one claiming its edge
    ' first/outermost; adding the accent last is what makes it span the
    ' card's full height instead of only the strip below the title.
    Private Sub FinalizeCard(card As Panel, accentColor As Color)

        Dim accent As New Panel() With {
            .Dock = DockStyle.Left,
            .Width = 5,
            .BackColor = accentColor
        }

        card.Controls.Add(accent)

    End Sub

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

    ' A fixed-height Dock=Top strip for the title, used instead of
    ' CreateCardTitle (an absolute-positioned Label) wherever the rest of
    ' the card's content is ALSO Dock=Top - two Dock=Top siblings correctly
    ' stack without overlapping, but a Dock=Top content region has no way
    ' to know to leave room for an absolute-positioned title floating on
    ' top of it, and (since the content was added after the title) would
    ' paint over it.
    Private Function AddCardHeader(card As Panel, title As String, Optional icon As IconType? = Nothing) As Panel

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

        card.Controls.Add(header)

        Return header

    End Function

    ' 1. System Health card - the single most important thing on the page:
    ' a large LED (StatusLed_Paint, reused/repurposed below) plus five
    ' short facts. Nothing here computes anything new - RefreshHealthBadge/
    ' SetState/RefreshPollingStatus/UpdateLastComm (all pre-existing) feed
    ' these same Labels via the _values dictionary.
    Private Function BuildHealthCard() As Panel

        Dim card As Panel = CreateCardShell(190)
        card.Controls.Add(CreateCardTitle("System Health", hasIcon:=True))
        AddTitleIcon(card, IconType.KpiSystemHealth, New Point(16, 12))

        pnlStatusLed.Location = New Point(20, 50)
        pnlStatusLed.Size = New Size(56, 56)
        card.Controls.Add(pnlStatusLed)

        Dim badge As New Label() With {
            .Location = New Point(90, 50),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.Gray,
            .Text = "OFFLINE"
        }
        card.Controls.Add(badge)
        _values("HealthBadge") = badge

        Dim y As Integer = 120
        Dim colWidth As Integer = 300

        AddInfoRowInline(card, 20, y, "Connection Status", "ConnStatus")
        AddInfoRowInline(card, 20 + colWidth, y, "PLC Status", "PlcStatus")
        AddInfoRowInline(card, 20 + colWidth * 2, y, "Polling Status", "PollingStatusMain")
        AddInfoRowInline(card, 20 + colWidth * 3, y, "Last Communication", "LastCommMain")

        FinalizeCard(card, Color.Gray)
        _healthAccentBar = card.Controls(card.Controls.Count - 1)

        Return card

    End Function

    ' A caption-above-value pair placed at a fixed X/Y (used for the
    ' horizontally arranged Health card facts, as opposed to
    ' AddInfoRow's vertically stacked rows used everywhere else).
    Private Sub AddInfoRowInline(parent As Control, x As Integer, y As Integer, caption As String, key As String)

        Dim captionLbl As New Label() With {
            .Text = caption,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Location = New Point(x, y + 18),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.Black
        }

        parent.Controls.Add(captionLbl)
        parent.Controls.Add(valueLbl)
        _values(key) = valueLbl

    End Sub

    ' 2/3. Communication + Performance side by side, 50/50 - reflows to one
    ' above the other automatically once the page gets too narrow for both
    ' (TableLayoutPanel with percentage columns, the same responsive
    ' approach already used for PLCMonitorControl's Read/Write split).
    Private Function BuildMiddleRow() As TableLayoutPanel

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 190,
            .ColumnCount = 2,
            .RowCount = 1,
            .Margin = New Padding(0, 0, 0, 16)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        table.Controls.Add(BuildCommunicationCard(), 0, 0)
        table.Controls.Add(BuildPerformanceCard(), 1, 0)

        Return table

    End Function

    Private Function BuildCommunicationCard() As Panel

        Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(0, 0, 8, 0), .BorderStyle = BorderStyle.FixedSingle}

        ' Dock=Top (not Anchor+guessed Size) - a Dock=Fill card's real
        ' Width isn't resolved yet at the point this code runs, so an
        ' Anchor=Right/guessed-Size control here would establish its
        ' stretch baseline against the wrong (default ~100-200px) width and
        ' end up misplaced once real layout resolves.
        Dim row As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 110,
            .Padding = New Padding(15, 0, 15, 0),
            .ColumnCount = 4,
            .RowCount = 1
        }
        For i As Integer = 0 To 3
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        row.Controls.Add(AddKpiCard("Avg Latency", "AvgLatencyKpi", AppColors.Primary, IconType.KpiThroughput), 0, 0)
        row.Controls.Add(AddKpiCard("Read Success", "ReadSuccessKpi", Color.SeaGreen, IconType.ActionSearch), 1, 0)
        row.Controls.Add(AddKpiCard("Write Success", "WriteSuccessKpi", Color.SeaGreen, IconType.ActionSave), 2, 0)
        row.Controls.Add(AddKpiCard("Comm Errors", "CommErrorsKpi", AppColors.Danger, IconType.StatusError), 3, 0)

        card.Controls.Add(row)

        ' Added after row (Dock=Top stacking: most-recently-added claims
        ' its edge first/outermost), so the header ends up above the tiles
        ' instead of underneath them.
        AddCardHeader(card, "Communication", IconType.SettingsCommunication)
        FinalizeCard(card, AppColors.Primary)

        Return card

    End Function

    Private Function AddKpiCard(caption As String, key As String, accentColor As Color, Optional icon As IconType? = Nothing) As Panel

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
            .Font = New Font("Segoe UI", 18.0F, FontStyle.Bold),
            .ForeColor = accentColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoEllipsis = True
        }

        mini.Controls.Add(valueLbl)
        mini.Controls.Add(captionLbl)
        mini.Controls.Add(topStripe)

        If icon.HasValue Then

            Dim pic As New PictureBox() With {
                .Image = IconService.Instance.GetIcon(icon.Value, New IconOptions With {.Size = 16, .TintColor = accentColor}),
                .Dock = DockStyle.Top,
                .Height = 24,
                .SizeMode = PictureBoxSizeMode.CenterImage,
                .BackColor = Color.Transparent
            }
            mini.Controls.Add(pic)

        End If

        _values(key) = valueLbl

        Return mini

    End Function

    Private Function BuildPerformanceCard() As Panel

        Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(8, 0, 0, 0), .BorderStyle = BorderStyle.FixedSingle}
        card.Controls.Add(CreateCardTitle("Performance", hasIcon:=True))
        AddTitleIcon(card, IconType.KpiThroughput, New Point(16, 12))

        Dim y As Integer = 56
        y = AddProgressRow(card, y, "CPU Usage", "Cpu")
        y = AddProgressRow(card, y, "Memory Usage", "Memory")
        AddInfoRowCompact(card, y, "Active Threads", "Threads")
        AddInfoRowCompact(card, y, "Polling Frequency", "PollingFreq", 300)

        FinalizeCard(card, Color.SeaGreen)

        Return card

    End Function

    ' Caption + value + a horizontal ProgressBar underneath. The value
    ' label sits at a fixed left-anchored offset rather than being
    ' right-aligned via Anchor=Right against a guessed card width (a
    ' Dock=Fill card's real Width isn't resolved yet at the point this
    ' code runs, so that would have established the wrong stretch
    ' baseline). The ProgressBar itself still stretches correctly since
    ' its Anchor=Left+Right recomputes fully on every real layout pass
    ' rather than depending on a remembered initial delta.
    Private Function AddProgressRow(parent As Control, y As Integer, caption As String, key As String) As Integer

        Dim captionLbl As New Label() With {
            .Text = caption,
            .Location = New Point(20, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Location = New Point(160, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        }

        ' Anchor=Left only (no Right) - same reasoning as valueLbl above:
        ' Anchor=Right/stretch against a not-yet-resolved Dock=Fill card
        ' width establishes the wrong baseline and can make the bar end up
        ' far too wide or too narrow once real layout resolves.
        Dim bar As New ProgressBar() With {
            .Location = New Point(20, y + 18),
            .Size = New Size(500, 14),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left,
            .Minimum = 0,
            .Maximum = 100,
            .Value = 0
        }

        parent.Controls.Add(captionLbl)
        parent.Controls.Add(valueLbl)
        parent.Controls.Add(bar)

        _values(key & "Text") = valueLbl
        _progressBars(key) = bar

        Return y + 44

    End Function

    Private Sub AddInfoRowCompact(parent As Control, y As Integer, caption As String, key As String, Optional xOffset As Integer = 20)

        Dim captionLbl As New Label() With {
            .Text = caption & " :",
            .Location = New Point(xOffset, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray
        }

        Dim valueLbl As New Label() With {
            .Text = "--",
            .Location = New Point(xOffset + 120, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        }

        parent.Controls.Add(captionLbl)
        parent.Controls.Add(valueLbl)
        _values(key) = valueLbl

    End Sub

    ' 4. Warnings & Active Problems - rebuilt from scratch on every refresh
    ' (RefreshWarningsPanel), only ever showing CURRENT conditions, never a
    ' history log.
    Private Function BuildWarningsCard() As Panel

        Dim card As New Panel() With {.Dock = DockStyle.Top, .BackColor = Color.White, .Height = 100, .Margin = New Padding(0, 0, 0, 16), .BorderStyle = BorderStyle.FixedSingle}
        card.Controls.Add(CreateCardTitle("Warnings && Active Problems", hasIcon:=True))
        AddTitleIcon(card, IconType.AlarmBell, New Point(16, 12))

        ' Anchor=Left only (no Right/guessed Size) - see AddProgressRow's
        ' comment for why. The warning rows inside are all AutoSize Labels
        ' that never need the container itself to stretch.
        Dim container As New Panel() With {
            .Location = New Point(20, 50),
            .Size = New Size(1180, 44),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left
        }
        card.Controls.Add(container)
        _warningsContainer = container

        FinalizeCard(card, Color.DarkOrange)

        Return card

    End Function

    ' Advanced Diagnostics - collapsed by default so the primary screen
    ' stays focused on Health/Communication/Performance/Warnings; every
    ' technical figure the old page displayed is still here, just one click
    ' away instead of competing for attention on the main view.
    Private Function BuildAdvancedToggle() As Label

        Dim toggle As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 40,
            .BackColor = Color.White,
            .Text = "  ▼  Advanced Diagnostics",
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = AppColors.Primary,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Cursor = Cursors.Hand,
            .Margin = New Padding(0, 0, 0, 16)
        }
        AddHandler toggle.Click, AddressOf AdvancedToggle_Click
        _advancedToggle = toggle

        Return toggle

    End Function

    Private Sub AdvancedToggle_Click(sender As Object, e As EventArgs)

        _advancedExpanded = Not _advancedExpanded
        _advancedContent.Visible = _advancedExpanded
        _advancedToggle.Text = If(_advancedExpanded, "  ▼  Advanced Diagnostics", "  ▶  Advanced Diagnostics")

    End Sub

    ' Optimization pass: the 6 Advanced cards used to stack one under the
    ' other (a long vertical scroll) - now arranged 2-up in a grid so
    ' related pairs sit side by side and the section reads left-to-right,
    ' top-to-bottom like the primary cards above it, reusing far less
    ' vertical space.
    Private Function BuildAdvancedSection() As Panel

        Dim outer As New Panel() With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Visible = True,
            .Margin = New Padding(0)
        }
        _advancedContent = outer

        Dim grid As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 2,
            .RowCount = 3
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        For i As Integer = 0 To 2
            grid.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next

        AddGridCard(grid, BuildGeneralNetworkCard(), 0, 0)
        AddGridCard(grid, BuildConnectionStatisticsCard(), 1, 0)
        AddGridCard(grid, BuildNetworkQualityCard(), 0, 1)
        AddGridCard(grid, BuildCommunicationErrorsDetailCard(), 1, 1)
        AddGridCard(grid, BuildReadPerformanceDetailCard(), 0, 2)
        AddGridCard(grid, BuildWritePerformanceDetailCard(), 1, 2)

        outer.Controls.Add(grid)

        Return outer

    End Function

    Private Sub AddGridCard(grid As TableLayoutPanel, card As Panel, col As Integer, row As Integer)

        card.Dock = DockStyle.Top
        card.Margin = New Padding(If(col = 0, 0, 8), 0, If(col = 0, 8, 0), 16)

        grid.Controls.Add(card, col, row)

    End Sub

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

    Private Function BuildGeneralNetworkCard() As Panel

        Dim rows As String()() = {
            New String() {"CPU Type", "CpuType"},
            New String() {"PLC Family", "PlcFamily"},
            New String() {"IP Address", "IpAddress"},
            New String() {"Rack", "Rack"},
            New String() {"Slot", "Slot"},
            New String() {"Communication Timeout", "CommTimeout"},
            New String() {"Keep-Alive Enabled", "KeepAlive"},
            New String() {"Read Timeout", "ReadTimeout"},
            New String() {"Write Timeout", "WriteTimeout"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("General && Network", hasIcon:=True))
        AddTitleIcon(card, IconType.PlcDevice, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, Color.SlateGray)

        Return card

    End Function

    Private Function BuildConnectionStatisticsCard() As Panel

        Dim rows As String()() = {
            New String() {"Total Connection Attempts", "TotalAttempts"},
            New String() {"Successful Connections", "SuccessfulConn"},
            New String() {"Failed Connections", "FailedConn"},
            New String() {"Automatic Reconnects", "AutoReconnectCount"},
            New String() {"Manual Connects", "ManualConnectCount"},
            New String() {"Manual Disconnects", "ManualDisconnectCount"},
            New String() {"Connection Losses", "ConnectionLossCount"},
            New String() {"Connected Since", "ConnectedSince"},
            New String() {"Current Session Duration", "ConnectionTime"},
            New String() {"Current Session Uptime", "SessionUptime"},
            New String() {"Total Connected Time", "TotalConnectedTime"},
            New String() {"Longest Connection Duration", "LongestConnDuration"},
            New String() {"Average Connection Duration", "AvgConnDuration"},
            New String() {"Last Disconnect Time", "LastDisconnectTime"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Connection Statistics", hasIcon:=True))
        AddTitleIcon(card, IconType.ReportChart, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, Color.SlateGray)

        Return card

    End Function

    Private Function BuildNetworkQualityCard() As Panel

        Dim card As Panel = CreateCardShell(260)
        card.Controls.Add(CreateCardTitle("Network Quality", hasIcon:=True))
        AddTitleIcon(card, IconType.SettingsCommunication, New Point(16, 12))

        pnlQualityLed.Location = New Point(20, 54)
        pnlQualityLed.Size = New Size(22, 22)
        card.Controls.Add(pnlQualityLed)

        Dim qualityValue As New Label() With {
            .Location = New Point(52, 52),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Color.Gray,
            .Text = "OFFLINE"
        }
        card.Controls.Add(qualityValue)
        _values("NetworkQuality") = qualityValue

        Dim qualityDesc As New Label() With {
            .Location = New Point(52, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray,
            .Text = ""
        }
        card.Controls.Add(qualityDesc)
        _values("NetworkQualityDesc") = qualityDesc

        Dim rows As String()() = {
            New String() {"Current Ping", "CurrentPing"},
            New String() {"Average Ping", "AvgPing"},
            New String() {"Minimum Ping", "MinPing"},
            New String() {"Maximum Ping", "MaxPing"},
            New String() {"Current Latency", "CurrentLatency"},
            New String() {"Average Latency", "AvgLatency"},
            New String() {"Packet Loss", "PacketLoss"}
        }

        Dim y As Integer = 108
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, AppColors.Primary)

        Return card

    End Function

    Private Function BuildCommunicationErrorsDetailCard() As Panel

        Dim rows As String()() = {
            New String() {"Total Communication Errors", "TotalCommErrors"},
            New String() {"Read Errors", "ReadErrors"},
            New String() {"Write Errors", "WriteErrors"},
            New String() {"Timeout Errors", "TimeoutErrors"},
            New String() {"Connection Errors", "ConnectionErrors"},
            New String() {"Reconnect Failures", "ReconnectFailures"},
            New String() {"Protocol Errors", "ProtocolErrors"},
            New String() {"Last Error Type", "LastErrorType"},
            New String() {"Last Error Time", "LastErrorTime"},
            New String() {"Last Error Message", "LastErrorMessage"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Communication Errors (Detail)", hasIcon:=True))
        AddTitleIcon(card, IconType.StatusError, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, AppColors.Danger)

        Return card

    End Function

    ' Split into two same-sized cards (Read / Write) instead of one tall
    ' combined card, so they pair up cleanly as their own grid row.
    Private Function BuildReadPerformanceDetailCard() As Panel

        Dim rows As String()() = {
            New String() {"Total Read Operations", "TotalReadOps"},
            New String() {"Successful Reads", "SuccessfulReads"},
            New String() {"Failed Reads", "FailedReads"},
            New String() {"Average Read Time", "AvgReadTime"},
            New String() {"Minimum Read Time", "MinReadTime"},
            New String() {"Maximum Read Time", "MaxReadTime"},
            New String() {"Current Read Time", "CurrentReadTime"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Read Performance", hasIcon:=True))
        AddTitleIcon(card, IconType.ActionSearch, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, AppColors.Primary)

        Return card

    End Function

    Private Function BuildWritePerformanceDetailCard() As Panel

        Dim rows As String()() = {
            New String() {"Total Write Operations", "TotalWriteOps"},
            New String() {"Successful Writes", "SuccessfulWrites"},
            New String() {"Failed Writes", "FailedWrites"},
            New String() {"Average Write Time", "AvgWriteTime"},
            New String() {"Minimum Write Time", "MinWriteTime"},
            New String() {"Maximum Write Time", "MaxWriteTime"},
            New String() {"Current Write Time", "CurrentWriteTime"}
        }

        Dim card As Panel = CreateCardShell(50 + rows.Length * 26 + 10)
        card.Controls.Add(CreateCardTitle("Write Performance", hasIcon:=True))
        AddTitleIcon(card, IconType.ActionSave, New Point(16, 12))

        Dim y As Integer = 50
        For Each r As String() In rows
            y = AddInfoRow(card, y, r(0), r(1))
        Next

        FinalizeCard(card, Color.FromArgb(230, 126, 34))

        Return card

    End Function

    ' -----------------------------------------------------------------
    ' Connection state machine (from Sprint 10.1 - unchanged logic, just
    ' also refreshes the General/Network/Connection fields added here)
    ' -----------------------------------------------------------------

    Public Sub PLCConnecting()

        If InvokeRequired Then
            Invoke(Sub() PLCConnecting())
            Return
        End If

        SetState(ConnectionState.Connecting, "Attempting to establish connection...")
        UpdatePlcInformation()

    End Sub

    Public Sub PLCReconnecting()

        If InvokeRequired Then
            Invoke(Sub() PLCReconnecting())
            Return
        End If

        SetState(ConnectionState.Reconnecting, "Connection lost - attempting automatic reconnect...")

    End Sub

    Public Sub PLCFault(reason As String)

        If InvokeRequired Then
            Invoke(Sub() PLCFault(reason))
            Return
        End If

        SetState(ConnectionState.Fault, reason)
        UpdateHealthStatus()

        ' Only a Fault where a session was genuinely active represents an
        ' unexpected loss of an established connection - a Fault raised by
        ' a failed connect/reconnect attempt never had a session to lose,
        ' so _connectionStart is already Nothing there and this is skipped.
        If _connectionStart.HasValue Then
            _connectionLossCount += 1
        End If

        StopConnectionTimer()
        RefreshConnectionStatisticsDisplay()
        RefreshWarningsPanel()

    End Sub

    Public Sub PLCConnected()

        If InvokeRequired Then
            Invoke(Sub() PLCConnected())
            Return
        End If

        SetState(ConnectionState.Connected, Nothing)
        UpdatePlcInformation()
        UpdateHealthStatus()
        StartConnectionTimer()

    End Sub

    ' For recovery from a transient read failure where PLCService.IsConnected
    ' never actually dropped (so no real Disconnect/Connect cycle happened) -
    ' moves the indicator back to Connected without resetting the
    ' connection duration timer or "Connected Since", unlike PLCConnected().
    Public Sub PLCCommunicationRestored()

        If InvokeRequired Then
            Invoke(Sub() PLCCommunicationRestored())
            Return
        End If

        SetState(ConnectionState.Connected, Nothing)
        UpdateHealthStatus()

    End Sub

    Public Sub PLCDisconnected()

        If InvokeRequired Then
            Invoke(Sub() PLCDisconnected())
            Return
        End If

        SetState(ConnectionState.Disconnected, Nothing)
        UpdateHealthStatus()

        ' PLCDisconnected only ever fires from an explicit PLCService.Disconnect()
        ' call (button click or app close) - there is no code path that raises
        ' it for an unexpected loss, so every occurrence here is a genuine
        ' manual disconnect.
        _manualDisconnectCount += 1

        StopConnectionTimer()
        RefreshConnectionStatisticsDisplay()
        RefreshWarningsPanel()

    End Sub

    ' Called once per successful Connect() (see PLCConnected below), so each
    ' completed attempt is attributed to exactly one of these three counters.
    Public Sub RecordConnectionSuccess(reason As ConnectReason)

        If InvokeRequired Then
            Invoke(Sub() RecordConnectionSuccess(reason))
            Return
        End If

        Select Case reason

            Case ConnectReason.Manual
                _manualConnectCount += 1

            Case ConnectReason.AutomaticStartup
                _automaticStartupConnectCount += 1

            Case ConnectReason.AutomaticReconnect
                _automaticReconnectCount += 1

        End Select

        RefreshConnectionStatisticsDisplay()
        RefreshWarningsPanel()

    End Sub

    Private Sub SetState(state As ConnectionState, detail As String)

        _currentState = state

        SetValueIfExists("ConnStatus", state.ToString().ToUpperInvariant(), GetStateColor(state))

        pnlStatusLed.Invalidate()

        RefreshPollingStatus()
        RefreshNetworkQuality()
        RefreshHealthBadge()
        UpdatePlcStatusSummary()

    End Sub

    Private Function GetStateColor(state As ConnectionState) As Color

        Select Case state

            Case ConnectionState.Connected
                Return Color.Green

            Case ConnectionState.Connecting
                Return Color.RoyalBlue

            Case ConnectionState.Reconnecting
                Return Color.Orange

            Case ConnectionState.Fault
                Return Color.Red

            Case Else ' Disconnected
                Return Color.Gray

        End Select

    End Function

    Private Sub StatusLed_Paint(sender As Object, e As PaintEventArgs)

        Dim bounds As New Rectangle(2, 2, pnlStatusLed.Width - 5, pnlStatusLed.Height - 5)

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        Using brush As New SolidBrush(_healthBadgeColor)
            e.Graphics.FillEllipse(brush, bounds)
        End Using

        Using pen As New Pen(Color.DimGray, 2)
            e.Graphics.DrawEllipse(pen, bounds)
        End Using

    End Sub

    ' A compact "connected to <ip>" / "not connected" summary for the
    ' Health card's PLC Status fact - purely a different phrasing of
    ' PLCService's own already-tracked IsConnected/IpAddress, no new state.
    Private Sub UpdatePlcStatusSummary()

        If _plcService.IsConnected AndAlso Not String.IsNullOrEmpty(_plcService.IpAddress) Then
            SetValueIfExists("PlcStatus", $"Online ({_plcService.IpAddress})", Color.SeaGreen)
        Else
            SetValueIfExists("PlcStatus", "Offline", Color.Gray)
        End If

    End Sub

    ' Overall Health Score - Green/Yellow/Red per this task's spec, derived
    ' purely from state/counters that already exist (_currentState,
    ' PLCService.ActiveAlarmCount) - no new health calculation, just a
    ' single combined traffic-light view of numbers already being tracked.
    Private Sub RefreshHealthBadge()

        Dim color As Color
        Dim text As String

        If _currentState = ConnectionState.Fault Then

            color = Color.Firebrick
            text = "CRITICAL"

        ElseIf _plcService.ActiveAlarmCount > 0 OrElse _currentState = ConnectionState.Reconnecting Then

            color = Color.Orange
            text = "WARNING"

        ElseIf _currentState = ConnectionState.Connected Then

            color = Color.SeaGreen
            text = "HEALTHY"

        Else

            color = Color.Gray
            text = "OFFLINE"

        End If

        _healthBadgeColor = color

        If _healthAccentBar IsNot Nothing Then
            _healthAccentBar.BackColor = color
        End If

        SetValueIfExists("HealthBadge", text, color)

        pnlStatusLed.Invalidate()
        RefreshWarningsPanel()

    End Sub

    Private Sub SetValueIfExists(key As String, text As String, Optional color As Color? = Nothing)

        Dim lbl As Label = Nothing

        If _values.TryGetValue(key, lbl) Then

            lbl.Text = text

            If color.HasValue Then
                lbl.ForeColor = color.Value
            End If

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Polling status - derived from PollingService.IsRunning and
    ' PLCService.IsConnected rather than adding a new concept to
    ' PollingService itself: Stopped = timer not running, Running = timer
    ' running and actually connected, Paused = timer running but currently
    ' not connected (e.g. mid-reconnect).
    ' -----------------------------------------------------------------

    Public Sub PollingStarted()

        If InvokeRequired Then
            Invoke(Sub() PollingStarted())
            Return
        End If

        RefreshPollingStatus()

    End Sub

    Public Sub PollingStopped()

        If InvokeRequired Then
            Invoke(Sub() PollingStopped())
            Return
        End If

        RefreshPollingStatus()

    End Sub

    Private Sub RefreshPollingStatus()

        If Not _pollingService.IsRunning Then

            SetValueIfExists("PollingStatusMain", LocalizationService.Instance.Translate(StringKeys.StatusStopped), Color.Gray)

        ElseIf _plcService.IsConnected Then

            SetValueIfExists("PollingStatusMain", LocalizationService.Instance.Translate(StringKeys.StatusRunning), Color.Green)

        Else

            SetValueIfExists("PollingStatusMain", LocalizationService.Instance.Translate(StringKeys.StatusPaused), Color.Orange)

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Network Quality - reuses PLCService's ping/latency statistics
    ' (themselves fed by the existing Keep Alive ping timer and the
    ' existing ReadAllTags Stopwatch, see PLCService.vb). No new PLC
    ' communication or timer was added to produce any of these numbers.
    ' -----------------------------------------------------------------

    Private Sub RefreshNetworkStats()

        SetValueIfExists("CurrentPing", If(_plcService.LastPingMs.HasValue, $"{_plcService.LastPingMs.Value} ms", "--"))
        SetValueIfExists("AvgPing", If(_plcService.AveragePingMs.HasValue, $"{_plcService.AveragePingMs.Value} ms", "--"))
        SetValueIfExists("MinPing", If(_plcService.MinPingMs.HasValue, $"{_plcService.MinPingMs.Value} ms", "--"))
        SetValueIfExists("MaxPing", If(_plcService.MaxPingMs.HasValue, $"{_plcService.MaxPingMs.Value} ms", "--"))

        SetValueIfExists("CurrentLatency", If(_plcService.LastCommunicationLatencyMs.HasValue, $"{_plcService.LastCommunicationLatencyMs.Value} ms", "--"))
        SetValueIfExists("AvgLatency", If(_plcService.AverageLatencyMs.HasValue, $"{_plcService.AverageLatencyMs.Value} ms", "--"))
        SetValueIfExists("AvgLatencyKpi", If(_plcService.AverageLatencyMs.HasValue, $"{_plcService.AverageLatencyMs.Value} ms", "--"))

        Dim totalPings As Integer = _plcService.PingSuccessCount + _plcService.PingFailureCount

        SetValueIfExists("PacketLoss",
            If(totalPings > 0,
               $"{_plcService.PacketLossPercent}% ({_plcService.PingFailureCount}/{totalPings})",
               "--"))

    End Sub

    ' Thresholds (industrial LAN, 1s polling cycle - a segment this fast and
    ' clean only exists on a healthy local Ethernet run to the PLC):
    '   Excellent : ping <  5 ms, latency <  20 ms, 0% packet loss
    '   Good      : ping < 20 ms, latency <  50 ms, packet loss <= 2%
    '   Fair      : ping < 50 ms, latency < 100 ms, packet loss <= 5%
    '   Poor      : connected but worse than Fair on any measure
    '   Offline   : PLCService.IsConnected = False
    Private Sub RefreshNetworkQuality()

        RefreshNetworkStats()

        Dim quality As String
        Dim description As String
        Dim color As Color

        If Not _plcService.IsConnected Then

            quality = "OFFLINE"
            description = "PLC not connected."
            color = Color.Gray

        Else

            Dim ping As Long? = _plcService.LastPingMs
            Dim latency As Long? = _plcService.LastCommunicationLatencyMs
            Dim packetLoss As Double = _plcService.PacketLossPercent

            If Not ping.HasValue OrElse Not latency.HasValue Then

                quality = "GOOD"
                description = "Waiting for first measurement..."
                color = Color.LightGreen

            ElseIf ping.Value < 5 AndAlso latency.Value < 20 AndAlso packetLoss = 0 Then

                quality = "EXCELLENT"
                description = "Stable Ethernet communication."
                color = Color.Green

            ElseIf ping.Value < 20 AndAlso latency.Value < 50 AndAlso packetLoss <= 2 Then

                quality = "GOOD"
                description = "Good communication quality."
                color = Color.LightGreen

            ElseIf ping.Value < 50 AndAlso latency.Value < 100 AndAlso packetLoss <= 5 Then

                quality = "FAIR"
                description = "Acceptable but degraded communication."
                color = Color.Orange

            Else

                quality = "POOR"
                description = "High latency or packet loss detected."
                color = Color.Red

            End If

        End If

        SetValueIfExists("NetworkQuality", quality, color)
        SetValueIfExists("NetworkQualityDesc", description)

        _qualityColor = color
        pnlQualityLed.Invalidate()

    End Sub

    Private Sub QualityLed_Paint(sender As Object, e As PaintEventArgs)

        Dim bounds As New Rectangle(2, 2, pnlQualityLed.Width - 5, pnlQualityLed.Height - 5)

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        Using brush As New SolidBrush(_qualityColor)
            e.Graphics.FillEllipse(brush, bounds)
        End Using

        Using pen As New Pen(Color.DimGray, 2)
            e.Graphics.DrawEllipse(pen, bounds)
        End Using

    End Sub

    ' -----------------------------------------------------------------
    ' PLC Information - General / Network groups. Everything here reads
    ' straight from PLCService (which itself reads straight from the live
    ' S7.Net Plc object) - nothing is fetched or stored a second time.
    ' -----------------------------------------------------------------

    Private Sub UpdatePlcInformation()

        If String.IsNullOrEmpty(_plcService.IpAddress) Then

            SetValueIfExists("CpuType", "--")
            SetValueIfExists("PlcFamily", "--")
            SetValueIfExists("IpAddress", "--")
            SetValueIfExists("Rack", "--")
            SetValueIfExists("Slot", "--")
            SetValueIfExists("CommTimeout", "--")
            SetValueIfExists("KeepAlive", "--")
            SetValueIfExists("ReadTimeout", "--")
            SetValueIfExists("WriteTimeout", "--")

        Else

            SetValueIfExists("CpuType", _plcService.CpuTypeDisplay)
            SetValueIfExists("PlcFamily", $"SIMATIC {_plcService.CpuTypeDisplay}")
            SetValueIfExists("IpAddress", _plcService.IpAddress)
            SetValueIfExists("Rack", If(_plcService.Rack.HasValue, _plcService.Rack.Value.ToString(), "--"))
            SetValueIfExists("Slot", If(_plcService.Slot.HasValue, _plcService.Slot.Value.ToString(), "--"))
            SetValueIfExists("KeepAlive", If(_plcService.KeepAliveEnabled, "Yes", "No"))

            Dim readTimeoutText As String = If(_plcService.ReadTimeoutMs.HasValue, $"{_plcService.ReadTimeoutMs.Value} ms", "--")

            SetValueIfExists("ReadTimeout", readTimeoutText)
            SetValueIfExists("WriteTimeout", If(_plcService.WriteTimeoutMs.HasValue, $"{_plcService.WriteTimeoutMs.Value} ms", "--"))

            ' Read and Write timeout are always configured to the same value
            ' (see PLCService.Connect), so this is the same number, just
            ' under the label the Network group asks for.
            SetValueIfExists("CommTimeout", readTimeoutText)

        End If

        UpdatePlcStatusSummary()

    End Sub

    ' -----------------------------------------------------------------
    ' Connection group - Connected Since / Last Communication / Last Read /
    ' Last Write / Latency. All values are pushed here by events that
    ' already exist (PLCReadCompleted / PLCTagWritten / PLCConnected), no
    ' new timer or polling was added to produce them.
    ' -----------------------------------------------------------------

    Public Sub PLCReadCompleted()

        If InvokeRequired Then
            Invoke(Sub() PLCReadCompleted())
            Return
        End If

        Dim now As DateTime = DateTime.Now

        UpdateLastRead(now)
        UpdateLastComm(now)
        UpdateLatency(_plcService.LastCommunicationLatencyMs)
        RefreshNetworkQuality()

        ' Same measurement already fetched above for the Latency field - not
        ' a second Stopwatch or a second read, just also feeding the Read
        ' Performance panel with the value ReadAllTags() already computed.
        If _plcService.LastCommunicationLatencyMs.HasValue Then
            RecordReadSuccess(_plcService.LastCommunicationLatencyMs.Value)
        End If

    End Sub

    Public Sub PLCTagWritten()

        If InvokeRequired Then
            Invoke(Sub() PLCTagWritten())
            Return
        End If

        Dim now As DateTime = DateTime.Now

        UpdateLastWrite(now)
        UpdateLastComm(now)

    End Sub

    Private Sub UpdateLastRead(lastRead As DateTime?)

        _lastReadTime = lastRead

    End Sub

    Private Sub UpdateLastWrite(lastWrite As DateTime?)

        _lastWriteTime = lastWrite

    End Sub

    Private Sub UpdateLastComm(lastComm As DateTime?)

        Dim text As String = If(lastComm.HasValue, lastComm.Value.ToString("HH:mm:ss"), "--")

        SetValueIfExists("LastCommMain", text)

    End Sub

    Private Sub UpdateLatency(latencyMs As Long?)

        ' No standalone display target - Communication card's Avg Latency
        ' KPI (RefreshNetworkStats) and the Advanced "Network Quality" rows
        ' already cover current/average latency; kept as its own method to
        ' preserve PLCReadCompleted's exact original call sequence.

    End Sub

    Private Sub UpdateConnectedSince(startTime As DateTime?)

        SetValueIfExists("ConnectedSince", If(startTime.HasValue, startTime.Value.ToString("HH:mm:ss"), "--"))

    End Sub

    ' -----------------------------------------------------------------
    ' System Health / Alarms (unchanged behavior from Sprint 10.1)
    ' -----------------------------------------------------------------

    Private Sub UpdateAlarmStatus(isAlarm As Boolean,
                                  activeAlarmCount As Integer)

        ' The raw ALARM/NORMAL + count are folded into the Warnings panel
        ' (RefreshHealthBadge -> RefreshWarningsPanel) instead of their own
        ' dedicated Labels - "Active Warnings" in that panel already covers
        ' this, per the task's "remove duplicate/low-value stats from the
        ' main screen."

    End Sub

    ' System Health reflects the current active alarm count, not just the
    ' connection state, so it stays in sync every time an alarm is raised
    ' or cleared - no reconnect/refresh required.
    Private Sub UpdateHealthStatus()

        RefreshHealthBadge()

    End Sub

    Private Sub UpdatePing(ping As String)

        ' Superseded on-screen by RefreshNetworkStats' Current Ping row
        ' (Advanced > Network Quality) - kept as a method (no-op) so every
        ' existing call site below still compiles unchanged.

    End Sub

    Private Sub UpdatePolling(interval As Integer)

        SetValueIfExists("PollingFreq", $"{interval} ms")

    End Sub

    Private Sub UpdateConnectionTime(connectionTime As TimeSpan)

        SetValueIfExists("ConnectionTime", connectionTime.ToString("hh\:mm\:ss"))

    End Sub

    Public Sub StartConnectionTimer()

        _connectionStart = DateTime.Now

        UpdateConnectionTime(TimeSpan.Zero)
        UpdateSessionUptime(TimeSpan.Zero)
        UpdateConnectedSince(_connectionStart)

        _connectionTimer.Start()

    End Sub

    Public Sub StopConnectionTimer()

        _connectionTimer.Stop()

        ' Fold the just-ended session into the running totals. Guarded by
        ' _connectionStart.HasValue so a Stop that follows a failed connect
        ' attempt (no session was ever active) does not fabricate a
        ' completed session out of nothing - see PLCFault/PLCDisconnected.
        If _connectionStart.HasValue Then

            Dim sessionDuration As TimeSpan = DateTime.Now - _connectionStart.Value

            _totalConnectedTimeTicks += sessionDuration.Ticks
            _completedSessionCount += 1

            If sessionDuration > _longestConnectionDuration Then
                _longestConnectionDuration = sessionDuration
            End If

            _lastDisconnectTime = DateTime.Now

        End If

        UpdateConnectionTime(TimeSpan.Zero)
        UpdateConnectedSince(Nothing)
        UpdateSessionUptime(TimeSpan.Zero)

        _connectionStart = Nothing

        RefreshConnectionStatisticsDisplay()

    End Sub

    Private Sub ConnectionTimer_Tick(sender As Object,
                                     e As EventArgs)

        If _connectionStart.HasValue Then

            Dim elapsed As TimeSpan = DateTime.Now - _connectionStart.Value

            UpdateConnectionTime(elapsed)
            UpdateSessionUptime(elapsed)

        End If

        RefreshPerformanceCard()

    End Sub

    ' -----------------------------------------------------------------
    ' Connection Statistics (Sprint 10.4). Current Session Uptime reuses
    ' the exact same _connectionTimer tick that already drove Connection
    ' Duration (Sprint 10.1/10.2) - no second timer. Total/Longest/Average
    ' Connection Duration are derived from the running totals folded in by
    ' StopConnectionTimer above, each time a session genuinely ends.
    ' Nothing here is persisted to SettingsService; it all resets to zero
    ' on the next application start, per the sprint's Reset Behavior.
    ' -----------------------------------------------------------------

    Private Sub UpdateSessionUptime(uptime As TimeSpan)

        SetValueIfExists("SessionUptime", uptime.ToString("hh\:mm\:ss"))

    End Sub

    Private Sub RefreshConnectionStatisticsDisplay()

        SetValueIfExists("TotalAttempts", _plcService.TotalConnectionAttempts.ToString())
        SetValueIfExists("SuccessfulConn", _plcService.SuccessfulConnectionCount.ToString())
        SetValueIfExists("FailedConn", _plcService.FailedConnectionCount.ToString())

        SetValueIfExists("AutoReconnectCount", _automaticReconnectCount.ToString())
        SetValueIfExists("ManualConnectCount", _manualConnectCount.ToString())
        SetValueIfExists("ManualDisconnectCount", _manualDisconnectCount.ToString())
        SetValueIfExists("ConnectionLossCount", _connectionLossCount.ToString())

        SetValueIfExists("TotalConnectedTime", New TimeSpan(_totalConnectedTimeTicks).ToString("hh\:mm\:ss"))

        SetValueIfExists("LongestConnDuration", _longestConnectionDuration.ToString("hh\:mm\:ss"))

        SetValueIfExists("AvgConnDuration",
            If(_completedSessionCount > 0,
               TimeSpan.FromTicks(_totalConnectedTimeTicks \ _completedSessionCount).ToString("hh\:mm\:ss"),
               "00:00:00"))

        SetValueIfExists("LastDisconnectTime",
            If(_lastDisconnectTime.HasValue, _lastDisconnectTime.Value.ToString("HH:mm:ss"), "--"))

    End Sub

    ' -----------------------------------------------------------------
    ' Communication Errors (Sprint 10.7). Two entry points:
    '   - RecordCommunicationError(ex, isWriteContext) is called from a
    '     Catch block that already exists (read cycle, write cycle) and
    '     classifies the real exception it caught.
    '   - RecordCommunicationError(category, message) is called from a
    '     call site that already knows exactly what happened without
    '     needing classification (a failed Connect() via ErrorOccurred,
    '     or the automatic-reconnect sequence giving up).
    ' Neither overload adds a new Catch, timer, or PLC call - both are
    ' invoked from exception handlers / failure branches that were already
    ' present in Form1 before this sprint.
    ' -----------------------------------------------------------------

    Public Sub RecordCommunicationError(ex As Exception, isWriteContext As Boolean)

        If InvokeRequired Then
            Invoke(Sub() RecordCommunicationError(ex, isWriteContext))
            Return
        End If

        Dim category As CommErrorType = ClassifyError(ex, isWriteContext)

        ApplyCommunicationError(category, If(ex?.Message, "Unknown error."))

    End Sub

    Public Sub RecordCommunicationError(category As CommErrorType, errorMessage As String)

        If InvokeRequired Then
            Invoke(Sub() RecordCommunicationError(category, errorMessage))
            Return
        End If

        ApplyCommunicationError(category, errorMessage)

    End Sub

    ' Every caught exception is classified into exactly one of the six
    ' buckets below, in this priority order, so Total Communication Errors
    ' always equals the sum of the six counters (no exception is ever
    ' double-counted into two buckets):
    '   1. Message mentions "timeout"       -> Timeout
    '   2. Message mentions "not connected" -> Connection Lost (an
    '      established session dropped mid read/write - EnsureConnected's
    '      own exception wording)
    '   3. Exception type is a real socket/IO fault (SocketException /
    '      IOException, both genuinely thrown by the underlying TCP layer
    '      S7.Net sits on) -> Communication Exception (protocol/transport
    '      level fault, not an application-level read/write error)
    '   4. Otherwise -> Read Error or Write Error, based on which cycle
    '      the exception was caught in.
    Private Function ClassifyError(ex As Exception, isWriteContext As Boolean) As CommErrorType

        Dim msg As String = If(ex IsNot Nothing, ex.Message, "").ToLowerInvariant()

        If msg.Contains("timeout") Then
            Return CommErrorType.Timeout
        End If

        If msg.Contains("not connected") Then
            Return CommErrorType.ConnectionLost
        End If

        If TypeOf ex Is SocketException OrElse TypeOf ex Is IOException Then
            Return CommErrorType.CommunicationException
        End If

        Return If(isWriteContext, CommErrorType.WriteError, CommErrorType.ReadError)

    End Function

    Private Sub ApplyCommunicationError(category As CommErrorType, errorMessage As String)

        Select Case category

            Case CommErrorType.ReadError
                _readErrorCount += 1

            Case CommErrorType.WriteError
                _writeErrorCount += 1

            Case CommErrorType.Timeout
                _timeoutErrorCount += 1

            Case CommErrorType.ConnectionLost
                _connectionErrorCount += 1

            Case CommErrorType.ReconnectFailed
                _reconnectFailureCount += 1

            Case CommErrorType.CommunicationException
                _protocolErrorCount += 1

        End Select

        _lastErrorType = category
        _lastErrorTime = DateTime.Now
        _lastErrorMessage = errorMessage

        RefreshCommunicationErrorsDisplay()
        RefreshWarningsPanel()

        RaiseEvent CommunicationErrorChanged()

    End Sub

    Private Function GetErrorTypeDisplay(category As CommErrorType) As String

        Select Case category

            Case CommErrorType.ReadError
                Return "Read Error"

            Case CommErrorType.WriteError
                Return "Write Error"

            Case CommErrorType.Timeout
                Return "Timeout"

            Case CommErrorType.ConnectionLost
                Return "Connection Lost"

            Case CommErrorType.ReconnectFailed
                Return "Reconnect Failed"

            Case Else ' CommunicationException
                Return "Communication Exception"

        End Select

    End Function

    ' Sprint 15.1 (Dashboard Overview): exposes the same total already
    ' displayed, without a second summation living anywhere else -
    ' DashboardService reads this instead of re-deriving its own
    ' communication-error count from the six private counters.
    Public ReadOnly Property TotalCommunicationErrors As Integer
        Get
            Return _readErrorCount + _writeErrorCount + _timeoutErrorCount +
                   _connectionErrorCount + _reconnectFailureCount + _protocolErrorCount
        End Get
    End Property

    Private Sub RefreshCommunicationErrorsDisplay()

        SetValueIfExists("TotalCommErrors", TotalCommunicationErrors.ToString())
        SetValueIfExists("CommErrorsKpi", TotalCommunicationErrors.ToString())
        SetValueIfExists("ReadErrors", _readErrorCount.ToString())
        SetValueIfExists("WriteErrors", _writeErrorCount.ToString())
        SetValueIfExists("TimeoutErrors", _timeoutErrorCount.ToString())
        SetValueIfExists("ConnectionErrors", _connectionErrorCount.ToString())
        SetValueIfExists("ReconnectFailures", _reconnectFailureCount.ToString())
        SetValueIfExists("ProtocolErrors", _protocolErrorCount.ToString())

        SetValueIfExists("LastErrorType",
            If(_lastErrorType.HasValue, GetErrorTypeDisplay(_lastErrorType.Value), "--"))

        SetValueIfExists("LastErrorTime",
            If(_lastErrorTime.HasValue, _lastErrorTime.Value.ToString("HH:mm:ss"), "--"))

        SetValueIfExists("LastErrorMessage", If(_lastErrorMessage, "--"))

    End Sub

    ' -----------------------------------------------------------------
    ' Read/Write Performance (Sprint 10.8). Four entry points, one per
    ' real outcome of the two existing communication operations:
    '   - RecordReadSuccess is called from PLCReadCompleted (above), fed by
    '     the value ReadAllTags()'s own Stopwatch already produced.
    '   - RecordReadFailure is called from Form1's existing read-failure
    '     catch sites (the polling-cycle ReadPLCData catch, and
    '     PLCMonitorControl's ReadFailed event) - the same places that
    '     already call RecordCommunicationError.
    '   - RecordWriteSuccess/RecordWriteFailure are called from Form1's
    '     PollingService_PollRequested, wrapped around the existing
    '     ProcessWriteQueue call (the one and only place a queued write is
    '     actually executed against the PLC).
    ' Only successful operations feed Current/Min/Max/Average, matching
    ' how AverageLatencyMs already only updates on a successful ReadAllTags
    ' cycle - a failure has no meaningful duration to fold into a
    ' performance average.
    ' -----------------------------------------------------------------

    ' Sprint 15.2 (Read Statistics): clears only the read counters/latency
    ' figures above (and the label text that mirrors them) - never touches
    ' any connection, polling, or recovery state. ReadStatisticsService.
    ' ResetStatistics() delegates to this rather than keeping a second copy
    ' of these fields to reset on its own.
    Public Sub ResetReadStatistics()

        If InvokeRequired Then
            Invoke(Sub() ResetReadStatistics())
            Return
        End If

        _readSuccessCount = 0
        _readFailureCount = 0
        _currentReadTimeMs = Nothing
        _minReadTimeMs = Nothing
        _maxReadTimeMs = Nothing
        _readTimeSumMs = 0
        _readTimeSampleCount = 0
        _lastReadTime = Nothing

        RefreshReadWritePerformanceDisplay()
        UpdateLastRead(Nothing)

        RaiseEvent ReadStatisticsChanged()

    End Sub

    Public Sub RecordReadSuccess(elapsedMs As Long)

        If InvokeRequired Then
            Invoke(Sub() RecordReadSuccess(elapsedMs))
            Return
        End If

        _readSuccessCount += 1
        _currentReadTimeMs = elapsedMs
        _minReadTimeMs = If(_minReadTimeMs.HasValue, Math.Min(_minReadTimeMs.Value, elapsedMs), elapsedMs)
        _maxReadTimeMs = If(_maxReadTimeMs.HasValue, Math.Max(_maxReadTimeMs.Value, elapsedMs), elapsedMs)
        _readTimeSumMs += elapsedMs
        _readTimeSampleCount += 1

        RefreshReadWritePerformanceDisplay()

        RaiseEvent ReadStatisticsChanged()

    End Sub

    Public Sub RecordReadFailure()

        If InvokeRequired Then
            Invoke(Sub() RecordReadFailure())
            Return
        End If

        _readFailureCount += 1

        RefreshReadWritePerformanceDisplay()

        RaiseEvent ReadStatisticsChanged()

    End Sub

    Public Sub RecordWriteSuccess(elapsedMs As Long)

        If InvokeRequired Then
            Invoke(Sub() RecordWriteSuccess(elapsedMs))
            Return
        End If

        _writeSuccessCount += 1
        _currentWriteTimeMs = elapsedMs
        _minWriteTimeMs = If(_minWriteTimeMs.HasValue, Math.Min(_minWriteTimeMs.Value, elapsedMs), elapsedMs)
        _maxWriteTimeMs = If(_maxWriteTimeMs.HasValue, Math.Max(_maxWriteTimeMs.Value, elapsedMs), elapsedMs)
        _writeTimeSumMs += elapsedMs
        _writeTimeSampleCount += 1

        RefreshReadWritePerformanceDisplay()

        RaiseEvent WriteStatisticsChanged()

    End Sub

    Public Sub RecordWriteFailure()

        If InvokeRequired Then
            Invoke(Sub() RecordWriteFailure())
            Return
        End If

        _writeFailureCount += 1

        RefreshReadWritePerformanceDisplay()

        RaiseEvent WriteStatisticsChanged()

    End Sub

    ' Sprint 15.2 (Read Statistics): exposes the same read counters/latency
    ' figures the labels below already display, without a second copy of
    ' any of these calculations - ReadStatisticsService reads these
    ' instead of re-deriving its own totals/average from the private
    ' fields directly.
    Public ReadOnly Property ReadSuccessCount As Integer
        Get
            Return _readSuccessCount
        End Get
    End Property

    Public ReadOnly Property ReadFailureCount As Integer
        Get
            Return _readFailureCount
        End Get
    End Property

    Public ReadOnly Property CurrentReadLatencyMs As Long?
        Get
            Return _currentReadTimeMs
        End Get
    End Property

    Public ReadOnly Property MinimumReadLatencyMs As Long?
        Get
            Return _minReadTimeMs
        End Get
    End Property

    Public ReadOnly Property MaximumReadLatencyMs As Long?
        Get
            Return _maxReadTimeMs
        End Get
    End Property

    Public ReadOnly Property AverageReadLatencyMs As Double?
        Get
            Return If(_readTimeSampleCount > 0,
                      CType(_readTimeSumMs / CDbl(_readTimeSampleCount), Double?),
                      Nothing)
        End Get
    End Property

    Public ReadOnly Property LastReadTime As DateTime?
        Get
            Return _lastReadTime
        End Get
    End Property

    ' Percentage helpers (0-100, 0 when there are no operations yet) - the
    ' same SuccessfulX/TotalX formula ReadStatisticsService/
    ' WriteStatisticsService already apply externally from these same
    ' counters, kept here too only so the Communication card's KPI tiles
    ' don't need a second class in the middle to read one number from.
    Public ReadOnly Property ReadSuccessRatePercent As Double
        Get
            Dim total As Integer = _readSuccessCount + _readFailureCount
            Return If(total > 0, Math.Round((_readSuccessCount / CDbl(total)) * 100.0, 1), 0.0)
        End Get
    End Property

    Public ReadOnly Property WriteSuccessRatePercent As Double
        Get
            Dim total As Integer = _writeSuccessCount + _writeFailureCount
            Return If(total > 0, Math.Round((_writeSuccessCount / CDbl(total)) * 100.0, 1), 0.0)
        End Get
    End Property

    Private Sub RefreshReadWritePerformanceDisplay()

        Dim totalReads As Integer = _readSuccessCount + _readFailureCount

        SetValueIfExists("TotalReadOps", totalReads.ToString())
        SetValueIfExists("SuccessfulReads", _readSuccessCount.ToString())
        SetValueIfExists("FailedReads", _readFailureCount.ToString())

        SetValueIfExists("AvgReadTime",
            If(AverageReadLatencyMs.HasValue, $"{Math.Round(AverageReadLatencyMs.Value, 1)} ms", "--"))

        SetValueIfExists("MinReadTime", If(MinimumReadLatencyMs.HasValue, $"{MinimumReadLatencyMs.Value} ms", "--"))
        SetValueIfExists("MaxReadTime", If(MaximumReadLatencyMs.HasValue, $"{MaximumReadLatencyMs.Value} ms", "--"))
        SetValueIfExists("CurrentReadTime", If(CurrentReadLatencyMs.HasValue, $"{CurrentReadLatencyMs.Value} ms", "--"))

        Dim totalWrites As Integer = _writeSuccessCount + _writeFailureCount

        SetValueIfExists("TotalWriteOps", totalWrites.ToString())
        SetValueIfExists("SuccessfulWrites", _writeSuccessCount.ToString())
        SetValueIfExists("FailedWrites", _writeFailureCount.ToString())

        SetValueIfExists("AvgWriteTime",
            If(AverageWriteLatencyMs.HasValue, $"{Math.Round(AverageWriteLatencyMs.Value, 1)} ms", "--"))

        SetValueIfExists("MinWriteTime", If(MinimumWriteLatencyMs.HasValue, $"{MinimumWriteLatencyMs.Value} ms", "--"))
        SetValueIfExists("MaxWriteTime", If(MaximumWriteLatencyMs.HasValue, $"{MaximumWriteLatencyMs.Value} ms", "--"))
        SetValueIfExists("CurrentWriteTime", If(CurrentWriteLatencyMs.HasValue, $"{CurrentWriteLatencyMs.Value} ms", "--"))

        SetValueIfExists("ReadSuccessKpi", $"{ReadSuccessRatePercent} %")
        SetValueIfExists("WriteSuccessKpi", $"{WriteSuccessRatePercent} %")

    End Sub

    ' Sprint 15.3 (Write Statistics): exposes the same write counters/
    ' latency figures the labels above already display, without a second
    ' copy of any of these calculations - WriteStatisticsService reads
    ' these instead of re-deriving its own totals/average.
    Public ReadOnly Property WriteSuccessCount As Integer
        Get
            Return _writeSuccessCount
        End Get
    End Property

    Public ReadOnly Property WriteFailureCount As Integer
        Get
            Return _writeFailureCount
        End Get
    End Property

    Public ReadOnly Property CurrentWriteLatencyMs As Long?
        Get
            Return _currentWriteTimeMs
        End Get
    End Property

    Public ReadOnly Property MinimumWriteLatencyMs As Long?
        Get
            Return _minWriteTimeMs
        End Get
    End Property

    Public ReadOnly Property MaximumWriteLatencyMs As Long?
        Get
            Return _maxWriteTimeMs
        End Get
    End Property

    Public ReadOnly Property AverageWriteLatencyMs As Double?
        Get
            Return If(_writeTimeSampleCount > 0,
                      CType(_writeTimeSumMs / CDbl(_writeTimeSampleCount), Double?),
                      Nothing)
        End Get
    End Property

    Public ReadOnly Property LastWriteTime As DateTime?
        Get
            Return _lastWriteTime
        End Get
    End Property

    ' Clears only the write counters/latency figures above (and the label
    ' text that mirrors them) - never touches the write queue, any
    ' connection, or polling state. WriteStatisticsService.ResetStatistics()
    ' delegates to this rather than keeping a second copy of these fields.
    Public Sub ResetWriteStatistics()

        If InvokeRequired Then
            Invoke(Sub() ResetWriteStatistics())
            Return
        End If

        _writeSuccessCount = 0
        _writeFailureCount = 0
        _currentWriteTimeMs = Nothing
        _minWriteTimeMs = Nothing
        _maxWriteTimeMs = Nothing
        _writeTimeSumMs = 0
        _writeTimeSampleCount = 0
        _lastWriteTime = Nothing

        RefreshReadWritePerformanceDisplay()
        UpdateLastWrite(Nothing)

        RaiseEvent WriteStatisticsChanged()

    End Sub

    Public Sub AlarmRaised()

        If InvokeRequired Then
            Invoke(Sub() AlarmRaised())
            Return
        End If

        UpdateAlarmStatus(True,
                      _plcService.ActiveAlarmCount)

        UpdateHealthStatus()

    End Sub

    Public Sub AlarmCleared()

        If InvokeRequired Then
            Invoke(Sub() AlarmCleared())
            Return
        End If

        UpdateAlarmStatus(
        _plcService.ActiveAlarmCount > 0,
        _plcService.ActiveAlarmCount)

        UpdateHealthStatus()

    End Sub

    Public Sub UpdatePingValue(ping As String)

        If InvokeRequired Then
            Invoke(Sub() UpdatePingValue(ping))
            Return
        End If

        UpdatePing(ping)
        RefreshNetworkQuality()

    End Sub

    Public Sub UpdatePollingInterval(interval As Integer)

        If InvokeRequired Then
            Invoke(Sub() UpdatePollingInterval(interval))
            Return
        End If

        UpdatePolling(interval)

    End Sub

    ' -----------------------------------------------------------------
    ' Warnings & Active Problems (UI Optimization Task) - rebuilt from
    ' scratch every time something that could change it changes (state
    ' transitions, alarms, new communication errors, connection stat
    ' changes). Only ever reflects CURRENT conditions, never a history log,
    ' per this task's "hide historical information from the main page."
    ' -----------------------------------------------------------------

    Private Sub RefreshWarningsPanel()

        If _warningsContainer Is Nothing Then Return

        _warningsContainer.SuspendLayout()
        _warningsContainer.Controls.Clear()

        Dim y As Integer = 0
        Dim any As Boolean = False

        If _plcService.ActiveAlarmCount > 0 Then
            y = AddWarningRow(y, $"{_plcService.ActiveAlarmCount} active alarm(s).", Color.Firebrick)
            any = True
        End If

        If _currentState = ConnectionState.Fault Then
            y = AddWarningRow(y, "PLC connection fault.", Color.Firebrick)
            any = True
        ElseIf _currentState = ConnectionState.Reconnecting Then
            y = AddWarningRow(y, "Connection lost - automatic reconnect in progress.", Color.Orange)
            any = True
        End If

        If _lastErrorType.HasValue AndAlso _lastErrorTime.HasValue AndAlso
           (DateTime.Now - _lastErrorTime.Value).TotalMinutes < 5 Then

            y = AddWarningRow(y, $"Communication problem: {GetErrorTypeDisplay(_lastErrorType.Value)} ({_lastErrorMessage}).", Color.Orange)
            any = True

        End If

        If _connectionLossCount > 0 Then
            y = AddWarningRow(y, $"{_connectionLossCount} connection loss(es) this session.", Color.Orange)
            any = True
        End If

        If _automaticReconnectCount > 0 Then
            y = AddWarningRow(y, $"{_automaticReconnectCount} automatic retry/reconnect event(s) this session.", Color.RoyalBlue)
            any = True
        End If

        If Not any Then
            y = AddWarningRow(y, "No active problems - system operating normally.", Color.SeaGreen)
        End If

        _warningsContainer.Parent.Height = Math.Max(100, y + 60)
        _warningsContainer.Height = y

        _warningsContainer.ResumeLayout(True)

    End Sub

    Private Function AddWarningRow(y As Integer, text As String, color As Color) As Integer

        Dim dot As New Label() With {
            .Text = "●",
            .Location = New Point(0, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = color
        }

        ' MaximumSize forces real word-wrap instead of the label silently
        ' growing past the container's own 1180px width (see BuildWarningsCard) -
        ' a long communication-error message (S7.Net/socket exception text,
        ' sometimes itself multi-line) used to run off the card's right edge
        ' or get clipped at the bottom because the fixed "+24" below assumed
        ' every row was exactly one line tall.
        Dim messageLbl As New Label() With {
            .Text = text,
            .Location = New Point(18, y),
            .AutoSize = True,
            .MaximumSize = New Size(1140, 0),
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = Color.Black
        }

        _warningsContainer.Controls.Add(dot)
        _warningsContainer.Controls.Add(messageLbl)

        ' messageLbl.Height already reflects however many lines the
        ' MaximumSize wrap actually produced, once its Text/MaximumSize are
        ' both set (both are, above) - using it instead of a flat 24
        ' constant is what lets RefreshWarningsPanel's own
        ' "_warningsContainer.Parent.Height = Math.Max(100, y + 60)" size the
        ' card tall enough for wrapped text instead of clipping it.
        Return y + Math.Max(24, messageLbl.Height + 8)

    End Function

    ' -----------------------------------------------------------------
    ' Performance card (UI Optimization Task) - CPU/Memory/Threads come
    ' from RuntimeStatisticsService (already used identically by
    ' DashboardControl), refreshed on the same 1-second tick the
    ' connection timer already runs on - no new timer added.
    ' -----------------------------------------------------------------

    Private Sub RefreshPerformanceCard()

        Try

            Dim stats As RuntimeStatistics = _runtimeStatisticsService.RefreshStatistics()

            If stats.CpuUsage.HasValue Then

                Dim cpuPercent As Integer = CInt(Math.Round(Math.Min(100.0, Math.Max(0.0, stats.CpuUsage.Value))))
                SetProgressBar("Cpu", cpuPercent, $"{Math.Round(stats.CpuUsage.Value, 1)} %")

            Else

                SetProgressBar("Cpu", 0, "--")

            End If

            If stats.WorkingSetMB.HasValue Then

                ' No fixed "100%" ceiling exists for memory, so the bar
                ' scales against a 512 MB reference span purely for a
                ' visual fill level - the exact MB figure next to it is the
                ' real, unrounded number.
                Dim memPercent As Integer = CInt(Math.Round(Math.Min(100.0, (stats.WorkingSetMB.Value / 512.0) * 100.0)))
                SetProgressBar("Memory", memPercent, $"{Math.Round(stats.WorkingSetMB.Value, 1)} MB")

            Else

                SetProgressBar("Memory", 0, "--")

            End If

            SetValueIfExists("Threads", If(stats.ThreadCount.HasValue, stats.ThreadCount.Value.ToString(), "--"))

        Catch ex As Exception

            _loggingService.LogError($"Performance card refresh failed: {ex.Message}", "DiagnosticsControl")

        End Try

    End Sub

    Private Sub SetProgressBar(key As String, percent As Integer, text As String)

        Dim bar As ProgressBar = Nothing

        If _progressBars.TryGetValue(key, bar) Then
            bar.Value = Math.Max(bar.Minimum, Math.Min(bar.Maximum, percent))
        End If

        SetValueIfExists(key & "Text", text)

    End Sub

End Class
