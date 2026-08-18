Imports System.Windows.Forms.DataVisualization.Charting

' Sprint 17.1: Trend Chart Foundation. TrendControl is responsible only for
' visualization - every Trend Series/TrendPoint it displays comes from
' TrendService, and every Tag it lets the user pick comes from
' TagRepository.GetAll() (no manual address entry). No PLC, PollingService,
' or WatchMonitoringService reference exists anywhere in this file - the
' chart is seeded with a handful of placeholder TrendPoints purely to prove
' out rendering, matching "Do NOT implement live updating" and "Do NOT
' connect to PLCs/PollingService."
'
' Sprint 17.2: extended to multiple simultaneous Trend Series. Left panel
' lists Tags not yet on the chart (Available Tags); Right panel lists Tags
' already on it (Selected Trend Tags), each with a checkbox toggling
' Series.Visible without removing it. Each Series still maps to exactly one
' Chart Series object, keyed by TagId.ToString() so it can be looked up,
' updated, or removed individually - "Update only affected Series" means
' Add/Remove/visibility-toggle each touch exactly one Chart Series, never a
' full clear-and-rebuild of every Series already on screen. The Chart
' control itself (and its ChartArea/Legend) is created once in the Designer
' and never recreated - Remove All empties chtTrend.Series but leaves the
' Chart control and its configuration completely intact.
'
' Colors are never chosen here - TrendService (backed by TrendColorManager)
' already assigns/frees them as part of a Series' own lifecycle;
' ResolveDisplayColor() only decides whether to honor that assignment or
' substitute a flat neutral gray, per TrendDisplaySettings.AutoAssignColors.
'
' Sprint 17.3: adds Zoom/Pan/Auto Scale/Reset View, all driven by
' TrendNavigationService's TrendViewState - a chart-view concept entirely
' separate from the Trend data itself. ApplyViewState() is the one method
' that ever touches chtTrend.ChartAreas(0).AxisX/AxisY; nothing about Zoom,
' Pan, Auto Scale, or Reset View ever adds, removes, or re-populates a
' Chart Series - "Navigation changes only ChartArea AxisX and AxisY."
'
' Sprint 17.4: every TrendPoint read below now comes from
' TrendService.GetPoints(tagId) - a pass-through to TrendHistoryService's
' circular buffers - instead of a TrendSeries.Points list (removed from the
' model; storage now lives entirely in the History Buffer). This file
' still never references TrendHistoryService or TrendHistoryBuffer
' directly, matching "TrendControl must never access TrendHistoryBuffer
' directly."
'
' Sprint 17.5: subscribes to TrendEngine.TrendPointAdded - the only place
' this file ever reacts to a live value. TrendEngine_TrendPointAdded()
' appends exactly the one newest TrendPoint to the one affected Chart
' Series (AppendPointToChart) - it never re-reads the whole History Buffer
' and never rebuilds/clears any Chart Series, matching "append only the
' newest TrendPoint" and "never reload the complete chart." When Auto
' Scroll is enabled, the newest point's own timestamp (never a fresh
' DateTime.Now) is what slides the visible window forward via
' TrendNavigationService.FollowNewest().
'
' Sprint 17.6: adds selectable Time Range via TrendTimeRangeService.
' A ComboBox on the toolbar lets the user pick how much historical data is
' visible (30s/1m/5m/15m/30m/1h/Custom). When Custom is selected,
' DateTimePicker controls appear for explicit Start/End. "Reset To Live"
' returns to the newest incoming data and re-enables Auto Scroll. Every
' Trend Series shares the same visible time window. The History Buffer is
' never modified - only the visible chart portion changes.
'
' Sprint 17.7: adds Export CSV / Export PNG to the toolbar. All actual
' export logic (CSV text generation, file writing, Chart.SaveImage()) lives
' in TrendExportService - btnExportCsv_Click/btnExportPng_Click only show a
' SaveFileDialog, hand the chosen path (and, for PNG, the actual chtTrend
' Chart instance) to TrendExportService, and display the returned
' TrendExportResult in a MessageBox, matching "TrendControl only invokes
' export operations."
Public Class TrendControl

    Private ReadOnly _trendService As TrendService
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _navigationService As TrendNavigationService
    Private ReadOnly _trendEngine As TrendEngine
    Private ReadOnly _timeRangeService As TrendTimeRangeService
    Private ReadOnly _exportService As TrendExportService
    Private ReadOnly _displaySettings As New TrendDisplaySettings()

    ' Guards RefreshSelectedTagsList()'s own SetItemChecked calls from
    ' re-entering lstSelectedTags_ItemCheck as though the user had clicked
    ' each checkbox themselves.
    Private _suppressCheckEvent As Boolean = False

    ' Backs the chart's own drag-to-pan mouse handling.
    Private _isDragging As Boolean = False
    Private _dragStartX As Integer = 0

    ' Guards cboTimeRange_SelectedIndexChanged from re-entering during
    ' programmatic SelectedIndex changes (e.g. ResetToLive).
    Private _suppressTimeRangeEvent As Boolean = False

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - counts come straight from TrendService/
    ' TrendNavigationService/TrendEngine, refreshed alongside UpdateLegend()
    ' (both always change together, whenever a Series is added/removed/
    ' shown/hidden) and the Live/Auto Scroll toggles, never a second
    ' tracking mechanism.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(trendService As TrendService, tagRepository As TagRepository, navigationService As TrendNavigationService, trendEngine As TrendEngine, timeRangeService As TrendTimeRangeService, exportService As TrendExportService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _trendService = trendService
        _tagRepository = tagRepository
        _navigationService = navigationService
        _trendEngine = trendEngine
        _timeRangeService = timeRangeService
        _exportService = exportService

        InitializeChart()
        InitializeTimeRangeComboBox()
        BuildKpiBar()
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        pnlLegend.Visible = _displaySettings.ShowLegend

        ' TrendService now restores whichever Series survived from the
        ' last session (see TrendService.LoadPersistedSeries) - those
        ' already exist in _trendService.GetSeries() the moment this page
        ' is ever first constructed, but chtTrend itself always starts
        ' with zero Chart Series (only btnAddToTrend_Click ever called
        ' AddSeriesToChart before now). Without this, a restored Series
        ' would show up checked in "Selected Trend Tags" yet never
        ' actually draw a line until removed and re-added by hand.
        For Each existingSeries As TrendSeries In _trendService.GetSeries()
            AddSeriesToChart(existingSeries)
        Next

        PopulateAvailableTags()
        RefreshSelectedTagsList()
        UpdateLegend()
        UpdateAutoScaleButtonText()
        UpdateLiveButtonText()
        UpdateAutoScrollButtonText()
        ApplyTimeRangeToChart()
        RefreshKpiBar()

        ' This page is Docked in/out of pnlContent rather than reconstructed
        ' per visit (see Form1.LoadPage), so VisibleChanged - not the
        ' constructor - is what actually fires each time the operator
        ' navigates to this page, matching AlarmControl's own use of the
        ' same pattern.
        AddHandler Me.VisibleChanged, AddressOf TrendControl_VisibleChanged

        ' TrendEngine is started/stopped once for the whole application
        ' lifetime (Form1), not per page visit - this handler is what turns
        ' its already-running TrendPointAdded event into an actual chart
        ' update whenever this page happens to be looking at it.
        AddHandler _trendEngine.TrendPointAdded, AddressOf TrendEngine_TrendPointAdded

    End Sub

    Private Sub TrendControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Trend page opened.", "TrendControl")
        End If

    End Sub

    ' Every action button sits on its own colored background now (see
    ' TrendControl.Designer.vb), so - same fix every other colored-button
    ' page this session uses - each icon is requested with an explicit
    ' white TintColor instead of IconService's default theme-foreground
    ' color, which would be nearly invisible here. Only buttons with a
    ' clear matching glyph get one - Zoom/Pan/Auto Scale/Live/Auto Scroll
    ' already communicate their action through text alone.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnAddToTrend, IconType.ActionAdd, options)
        ApplyButtonIcon(btnRemoveTag, IconType.ActionDelete, options)
        ApplyButtonIcon(btnRemoveAllTags, IconType.ActionDelete, options)
        ApplyButtonIcon(btnResetView, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnResetToLive, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnExportCsv, IconType.ActionExport, options)
        ApplyButtonIcon(btnExportPng, IconType.ActionExport, options)

    End Sub

    Private Sub ApplyButtonIcon(btn As Button, iconType As IconType, options As IconOptions)

        btn.Image = IconService.Instance.GetIcon(iconType, options)
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 3
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next

        AddKpiTile(table, 0, "TrendKpiSeries", "Trend Series", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "TrendKpiVisible", "Visible", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 2, "TrendKpiLive", "Live", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 3, "TrendKpiAutoScroll", "Auto Scroll", Color.SeaGreen, Color.FromArgb(240, 250, 241))

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 0, 6, 0)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoEllipsis = True
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 22,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, 0)
        _kpiValues(captionFallback) = valueLbl

    End Sub

    Private Sub RefreshKpiBar()

        Dim allSeries As IReadOnlyList(Of TrendSeries) = _trendService.GetSeries()

        Dim visibleCount As Integer = 0

        For Each series As TrendSeries In allSeries

            If series.Visible Then
                visibleCount += 1
            End If

        Next

        SetKpiValue("Trend Series", allSeries.Count.ToString())
        SetKpiValue("Visible", visibleCount.ToString())

        Dim liveKey As String = If(_trendEngine.IsPaused, StringKeys.TrendLiveOff, StringKeys.TrendLiveOn)
        SetKpiValue("Live", LocalizationService.Instance.Translate(liveKey))
        SetKpiColor("Live", If(_trendEngine.IsPaused, Color.Gray, Color.SeaGreen))

        Dim autoScrollKey As String = If(_navigationService.State.AutoScrollEnabled, StringKeys.TrendAutoScrollOn, StringKeys.TrendAutoScrollOff)
        SetKpiValue("Auto Scroll", LocalizationService.Instance.Translate(autoScrollKey))
        SetKpiColor("Auto Scroll", If(_navigationService.State.AutoScrollEnabled, Color.RoyalBlue, Color.Gray))

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub SetKpiColor(key As String, color As Color)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.ForeColor = color
        End If

    End Sub

    ' Configures nothing beyond what the Designer already set up on
    ' chtTrend (ChartArea/Legend) - this sprint's Chart starts with zero
    ' Chart Series, since every Series now comes from a Tag the user
    ' explicitly adds. Wrapped in Try/Catch so a Chart initialization
    ' failure is logged and leaves an unusable-but-non-crashing chart
    ' rather than taking the whole page down.
    Private Sub InitializeChart()

        Try

            If chtTrend.ChartAreas.Count = 0 OrElse chtTrend.Legends.Count = 0 Then
                Throw New InvalidOperationException("Chart is missing its ChartArea or Legend.")
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart initialization failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Sprint 17.6: populates the Time Range ComboBox with the seven
    ' display names and selects "Last 1 Minute" as the default.
    Private Sub InitializeTimeRangeComboBox()

        Try

            _suppressTimeRangeEvent = True

            Dim itemKeys As String() = {
                StringKeys.TrendRangeLast30Seconds,
                StringKeys.TrendRangeLast1Minute,
                StringKeys.TrendRangeLast5Minutes,
                StringKeys.TrendRangeLast15Minutes,
                StringKeys.TrendRangeLast30Minutes,
                StringKeys.TrendRangeLast1Hour,
                StringKeys.TrendRangeCustom}

            cboTimeRange.Items.Clear()

            For Each itemKey As String In itemKeys
                cboTimeRange.Items.Add(LocalizationService.Instance.Translate(itemKey))
            Next

            cboTimeRange.Tag = itemKeys

            ' Default to "Last 1 Minute" (index 1).
            cboTimeRange.SelectedIndex = 1

        Catch ex As Exception

            LoggingService.Instance.LogError($"Time range ComboBox initialization failed: {ex.Message}", "TrendControl")

        Finally

            _suppressTimeRangeEvent = False

        End Try

    End Sub

    ' Only Tags not already on the chart are offered here - "Duplicate Tags
    ' are not allowed" is enforced first at this UI level (the same
    ' already-added-Tag-filtering convention Tag Picker uses elsewhere in
    ' this app), and again defensively inside TrendService.CreateSeries().
    Private Sub PopulateAvailableTags()

        Try

            Dim selectedTagIds As New HashSet(Of Guid)

            For Each series As TrendSeries In _trendService.GetSeries()
                selectedTagIds.Add(series.TagId)
            Next

            lstAvailableTags.Items.Clear()

            For Each tag As Tag In _tagRepository.GetAll()

                If Not selectedTagIds.Contains(tag.Id) Then
                    lstAvailableTags.Items.Add(tag)
                End If

            Next

            lstAvailableTags.DisplayMember = "Name"

        Catch ex As Exception

            LoggingService.Instance.LogError($"Available Tag list population failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Rebuilds the Right panel's checklist from TrendService.GetSeries() -
    ' CheckState mirrors each Series' own Visible flag. Suppressed while
    ' rebuilding so SetItemChecked doesn't re-fire ItemCheck as if the user
    ' had toggled every row by hand.
    Private Sub RefreshSelectedTagsList()

        Try

            _suppressCheckEvent = True

            lstSelectedTags.Items.Clear()

            For Each series As TrendSeries In _trendService.GetSeries()

                Dim index As Integer = lstSelectedTags.Items.Add(series)
                lstSelectedTags.SetItemChecked(index, series.Visible)

            Next

            lstSelectedTags.DisplayMember = "TagName"

        Catch ex As Exception

            LoggingService.Instance.LogError($"Selected Tag list refresh failed: {ex.Message}", "TrendControl")

        Finally

            _suppressCheckEvent = False

        End Try

    End Sub

    Private Sub btnAddToTrend_Click(sender As Object, e As EventArgs) Handles btnAddToTrend.Click

        Dim selectedTag As Tag = TryCast(lstAvailableTags.SelectedItem, Tag)

        If selectedTag Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TrendSelectTagToAdd))
            Return

        End If

        Dim series As TrendSeries = _trendService.CreateSeries(selectedTag.Id)

        If series Is Nothing Then

            MessageBox.Show(String.Format(LocalizationService.Instance.Translate(StringKeys.TrendCouldNotAddFormat), selectedTag.Name))
            Return

        End If

        ' A newly added Series starts genuinely empty - it used to be seeded
        ' with GenerateSamplePoints() (hardcoded fake values, confirmed
        ' never sourced from a PLC - "purely to verify the chart renders"
        ' from this feature's original Sprint 17.1 scaffolding), which was
        ' never removed once TrendEngine started feeding real live points
        ' in Sprint 17.5. That left every freshly added Tag showing a
        ' fabricated ~45-second history indistinguishable on screen from
        ' real data - confirmed against a real report of implausible
        ' "swinging" values for a Tag whose actual PLC behavior did not
        ' match. The chart now waits for TrendEngine's own first real
        ' TrendPointAdded event, exactly like every subsequent point
        ' already did. WatchTag is what actually makes that event ever
        ' fire for this Tag - see TrendEngine.WatchTag's own remarks.
        _trendEngine.WatchTag(selectedTag.Id)

        AddSeriesToChart(series)

        PopulateAvailableTags()
        RefreshSelectedTagsList()
        UpdateLegend()
        RefreshKpiBar()

        ' The very first Series establishes the initial full-range view;
        ' after that, adding another Tag never resets whatever Zoom/Pan the
        ' user already has - only the Y axis (if Auto Scale is on) reflects
        ' the newly added data.
        If Not _navigationService.State.VisibleStartTime.HasValue Then
            _navigationService.ResetView()
            UpdateAutoScaleButtonText()
        End If

        ApplyTimeRangeToChart()

    End Sub

    Private Sub btnRemoveTag_Click(sender As Object, e As EventArgs) Handles btnRemoveTag.Click

        Dim selectedSeries As TrendSeries = TryCast(lstSelectedTags.SelectedItem, TrendSeries)

        If selectedSeries Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TrendSelectSeriesToRemove))
            Return

        End If

        _trendService.RemoveSeries(selectedSeries.TagId)
        _trendEngine.UnwatchTag(selectedSeries.TagId)
        RemoveSeriesFromChart(selectedSeries.TagId)

        PopulateAvailableTags()
        RefreshSelectedTagsList()
        UpdateLegend()
        RefreshKpiBar()
        ApplyTimeRangeToChart()

    End Sub

    ' "Remove All: Remove every Trend Series. The Chart remains
    ' initialized." - chtTrend.Series ends up empty, but the Chart
    ' control, its ChartArea, and its Legend are never touched. The view
    ' itself resets too, since there's nothing left for a Zoom/Pan window
    ' to refer to.
    Private Sub btnRemoveAllTags_Click(sender As Object, e As EventArgs) Handles btnRemoveAllTags.Click

        If _trendService.GetSeries().Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TrendNoSeriesToRemove))
            Return

        End If

        ' Captured before RemoveAllSeries() empties the list - every one of
        ' these Tags needs UnwatchTag too, or WatchMonitoringService would
        ' keep reading them forever with nothing left to show them.
        Dim tagIdsToUnwatch As New List(Of Guid)

        For Each series As TrendSeries In _trendService.GetSeries()
            tagIdsToUnwatch.Add(series.TagId)
        Next

        _trendService.RemoveAllSeries()

        For Each tagId As Guid In tagIdsToUnwatch
            _trendEngine.UnwatchTag(tagId)
        Next

        Try
            chtTrend.Series.Clear()
        Catch ex As Exception
            LoggingService.Instance.LogError($"Chart clear failed: {ex.Message}", "TrendControl")
        End Try

        PopulateAvailableTags()
        RefreshSelectedTagsList()
        UpdateLegend()
        RefreshKpiBar()

        _navigationService.ResetView()
        UpdateAutoScaleButtonText()
        ApplyTimeRangeToChart()

    End Sub

    ' The user checking/unchecking a row - "Each Trend Series can be shown
    ' or hidden without removing it. Hidden Series remain loaded," so this
    ' only ever flips Series.Visible/Chart Series.Enabled, never touches
    ' Points or removes anything.
    Private Sub lstSelectedTags_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles lstSelectedTags.ItemCheck

        If _suppressCheckEvent Then
            Return
        End If

        Dim series As TrendSeries = TryCast(lstSelectedTags.Items(e.Index), TrendSeries)

        If series Is Nothing Then
            Return
        End If

        Dim newVisible As Boolean = (e.NewValue = CheckState.Checked)

        _trendService.SetVisibility(series.TagId, newVisible)
        UpdateSeriesVisibilityOnChart(series.TagId, newVisible)

        UpdateLegend()
        RefreshKpiBar()

        ' A newly hidden/shown Series can change what Auto Scale should fit
        ' the Y axis to, even though the X window itself never moves here.
        ApplyViewState()

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 17.3: Zoom / Pan / Auto Scale / Reset View
    ' --------------------------------------------------------------

    Private Sub btnZoomIn_Click(sender As Object, e As EventArgs) Handles btnZoomIn.Click

        _navigationService.ZoomIn()
        ApplyViewState()

    End Sub

    Private Sub btnZoomOut_Click(sender As Object, e As EventArgs) Handles btnZoomOut.Click

        _navigationService.ZoomOut()
        ApplyViewState()

    End Sub

    Private Sub btnPanLeft_Click(sender As Object, e As EventArgs) Handles btnPanLeft.Click

        _navigationService.PanLeft()
        ApplyViewState()

    End Sub

    Private Sub btnPanRight_Click(sender As Object, e As EventArgs) Handles btnPanRight.Click

        _navigationService.PanRight()
        ApplyViewState()

    End Sub

    Private Sub btnAutoScale_Click(sender As Object, e As EventArgs) Handles btnAutoScale.Click

        If _navigationService.State.AutoScaleEnabled Then
            _navigationService.DisableAutoScale()
        Else
            _navigationService.EnableAutoScale()
        End If

        UpdateAutoScaleButtonText()
        ApplyViewState()

    End Sub

    Private Sub btnResetView_Click(sender As Object, e As EventArgs) Handles btnResetView.Click

        _navigationService.ResetView()
        UpdateAutoScaleButtonText()
        ApplyViewState()

    End Sub

    ' Mouse Wheel Zoom - zooms around the current view's own center,
    ' exactly like the toolbar buttons.
    Private Sub chtTrend_MouseWheel(sender As Object, e As MouseEventArgs) Handles chtTrend.MouseWheel

        Try

            If e.Delta > 0 Then
                _navigationService.ZoomIn()
            Else
                _navigationService.ZoomOut()
            End If

            ApplyViewState()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Mouse wheel zoom failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Mouse Drag Pan - dragging the plot area to the right reveals earlier
    ' data (Pan Left); dragging left reveals later data (Pan Right),
    ' matching how dragging content around normally behaves.
    Private Sub chtTrend_MouseDown(sender As Object, e As MouseEventArgs) Handles chtTrend.MouseDown

        _isDragging = True
        _dragStartX = e.X

    End Sub

    Private Sub chtTrend_MouseMove(sender As Object, e As MouseEventArgs) Handles chtTrend.MouseMove

        If Not _isDragging Then
            Return
        End If

        Try

            Dim deltaX As Integer = e.X - _dragStartX

            ' A small dead zone avoids panning on an accidental single-pixel
            ' jitter click.
            If Math.Abs(deltaX) < 10 Then
                Return
            End If

            If deltaX < 0 Then
                _navigationService.PanRight()
            Else
                _navigationService.PanLeft()
            End If

            ApplyViewState()

            _dragStartX = e.X

        Catch ex As Exception

            LoggingService.Instance.LogError($"Mouse drag pan failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    Private Sub chtTrend_MouseUp(sender As Object, e As MouseEventArgs) Handles chtTrend.MouseUp

        _isDragging = False

    End Sub

    Private Sub UpdateAutoScaleButtonText()

        Dim key As String = If(_navigationService.State.AutoScaleEnabled, StringKeys.TrendAutoScaleOn, StringKeys.TrendAutoScaleOff)
        btnAutoScale.Tag = key
        btnAutoScale.Text = LocalizationService.Instance.Translate(key)

        ' Professional/color polish pass: the button's own color now
        ' reinforces On/Off, not just its text.
        btnAutoScale.BackColor = If(_navigationService.State.AutoScaleEnabled, Color.Teal, Color.Gray)

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 17.5: Real-Time Trend Engine
    ' --------------------------------------------------------------

    ' PollingService's own Timer runs on the UI thread (documented in
    ' WatchMonitoringService), so TrendEngine.ProcessIncomingValue and the
    ' TrendPointAdded event it raises are both already on the UI thread -
    ' no InvokeRequired/Invoke marshaling is needed here.
    Private Sub TrendEngine_TrendPointAdded(tagId As Guid)

        Try

            Dim points As IReadOnlyList(Of TrendPoint) = _trendService.GetPoints(tagId)

            If points.Count = 0 Then
                Return
            End If

            Dim newestPoint As TrendPoint = points(points.Count - 1)

            AppendPointToChart(tagId, newestPoint)

            If _navigationService.State.AutoScrollEnabled Then

                ' Sprint 17.6: slide the time range window forward so it
                ' stays current - RefreshCurrentRange() recomputes
                ' StartTime/EndTime based on "now" for preset ranges, and
                ' is a no-op for Custom ranges.
                _timeRangeService.RefreshCurrentRange()

                _navigationService.FollowNewest(newestPoint.Timestamp)

            End If

            ApplyViewState()

            LoggingService.Instance.LogInfo($"Chart updated ({tagId}).", "TrendControl")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Live chart update failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Appends exactly the one newest TrendPoint to the one Chart Series it
    ' belongs to - never re-adds any earlier Point, and never touches any
    ' other Series, matching "append only the newest TrendPoint."  A Tag
    ' with no matching Chart Series (not currently on this Trend Chart) is
    ' silently skipped - TrendEngine already filtered for "Missing Trend
    ' Series" before ever raising this event, so this is just a defensive
    ' second check.
    Private Sub AppendPointToChart(tagId As Guid, point As TrendPoint)

        Try

            Dim seriesName As String = tagId.ToString()

            If chtTrend.Series.IndexOf(seriesName) < 0 Then
                Return
            End If

            chtTrend.Series(seriesName).Points.AddXY(point.Timestamp, point.Value)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart point append failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' "Live: On/Off" toggles TrendEngine.Pause()/Resume() - the Engine
    ' stays subscribed to WatchMonitoringService either way (see
    ' TrendEngine.Pause's own comment), so toggling this is instantaneous
    ' and never re-subscribes/unsubscribes anything.
    Private Sub btnToggleLive_Click(sender As Object, e As EventArgs) Handles btnToggleLive.Click

        If _trendEngine.IsPaused Then
            _trendEngine.[Resume]()
        Else
            _trendEngine.Pause()
        End If

        UpdateLiveButtonText()
        RefreshKpiBar()

    End Sub

    Private Sub btnAutoScroll_Click(sender As Object, e As EventArgs) Handles btnAutoScroll.Click

        If _navigationService.State.AutoScrollEnabled Then
            _navigationService.DisableAutoScroll()
        Else
            _navigationService.EnableAutoScroll()
        End If

        UpdateAutoScrollButtonText()
        RefreshKpiBar()

    End Sub

    Private Sub UpdateLiveButtonText()

        Dim key As String = If(_trendEngine.IsPaused, StringKeys.TrendLiveOff, StringKeys.TrendLiveOn)
        btnToggleLive.Tag = key
        btnToggleLive.Text = LocalizationService.Instance.Translate(key)

        ' Professional/color polish pass: the button's own color now
        ' reinforces On/Off, not just its text.
        btnToggleLive.BackColor = If(_trendEngine.IsPaused, Color.Gray, Color.SeaGreen)

    End Sub

    Private Sub UpdateAutoScrollButtonText()

        Dim key As String = If(_navigationService.State.AutoScrollEnabled, StringKeys.TrendAutoScrollOn, StringKeys.TrendAutoScrollOff)
        btnAutoScroll.Tag = key
        btnAutoScroll.Text = LocalizationService.Instance.Translate(key)

        ' Professional/color polish pass: the button's own color now
        ' reinforces On/Off, not just its text.
        btnAutoScroll.BackColor = If(_navigationService.State.AutoScrollEnabled, Color.RoyalBlue, Color.Gray)

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 17.6: Time Range Selection
    ' --------------------------------------------------------------

    ' The user selected a time range from the ComboBox - maps the selected
    ' index to the TrendTimeRange enum, tells TrendTimeRangeService, shows
    ' or hides the Custom DateTimePickers, and redraws the visible portion.
    Private Sub cboTimeRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTimeRange.SelectedIndexChanged

        If _suppressTimeRangeEvent Then
            Return
        End If

        Try

            Dim selectedRange As TrendTimeRange = MapComboIndexToRange(cboTimeRange.SelectedIndex)

            _timeRangeService.SetRange(selectedRange)

            ' Show the Custom date pickers only when Custom is selected.
            Dim showCustom As Boolean = (selectedRange = TrendTimeRange.Custom)
            dtpCustomStart.Visible = showCustom
            dtpCustomEnd.Visible = showCustom
            btnApplyCustomRange.Visible = showCustom

            If selectedRange <> TrendTimeRange.Custom Then
                ApplyTimeRangeToChart()
                UpdateAutoScrollButtonText()
                RefreshKpiBar()
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Time range selection failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' The user clicked Apply after choosing Custom start/end times.
    Private Sub btnApplyCustomRange_Click(sender As Object, e As EventArgs) Handles btnApplyCustomRange.Click

        Try

            _timeRangeService.SetCustomRange(dtpCustomStart.Value, dtpCustomEnd.Value)
            ApplyTimeRangeToChart()
            UpdateAutoScrollButtonText()
            RefreshKpiBar()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Custom range apply failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' "Reset To Live" returns the chart to the newest incoming TrendPoints,
    ' re-enables Auto Scroll, and resets the ComboBox to "Last 1 Minute."
    Private Sub btnResetToLive_Click(sender As Object, e As EventArgs) Handles btnResetToLive.Click

        Try

            _timeRangeService.ResetToLive()

            ' Reset ComboBox without re-triggering the event handler.
            _suppressTimeRangeEvent = True
            cboTimeRange.SelectedIndex = 1
            _suppressTimeRangeEvent = False

            ' Hide Custom pickers.
            dtpCustomStart.Visible = False
            dtpCustomEnd.Visible = False
            btnApplyCustomRange.Visible = False

            ApplyTimeRangeToChart()
            UpdateAutoScrollButtonText()
            RefreshKpiBar()

        Catch ex As Exception

            _suppressTimeRangeEvent = False
            LoggingService.Instance.LogError($"Reset to live failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Maps a ComboBox index to the corresponding TrendTimeRange enum value.
    Private Function MapComboIndexToRange(index As Integer) As TrendTimeRange

        Select Case index
            Case 0
                Return TrendTimeRange.Last30Seconds
            Case 1
                Return TrendTimeRange.Last1Minute
            Case 2
                Return TrendTimeRange.Last5Minutes
            Case 3
                Return TrendTimeRange.Last15Minutes
            Case 4
                Return TrendTimeRange.Last30Minutes
            Case 5
                Return TrendTimeRange.Last1Hour
            Case 6
                Return TrendTimeRange.Custom
            Case Else
                Return TrendTimeRange.Last1Minute
        End Select

    End Function

    ' Reads the current TrendTimeWindow from TrendTimeRangeService and
    ' applies its StartTime/EndTime to TrendNavigationService's State,
    ' then calls ApplyViewState() to render the chart. This is the single
    ' point where the time range window is pushed into the navigation
    ' state - every Trend Series shares the same window because
    ' TrendViewState is a single shared instance.
    Private Sub ApplyTimeRangeToChart()

        Try

            Dim window As TrendTimeWindow = _timeRangeService.Window

            _navigationService.State.VisibleStartTime = window.StartTime
            _navigationService.State.VisibleEndTime = window.EndTime

            ApplyViewState()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Time range chart apply failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 17.7: Trend Export
    ' --------------------------------------------------------------

    ' Shows a SaveFileDialog defaulting to "Trend_yyyy-MM-dd.csv", then
    ' hands the chosen path straight to TrendExportService.ExportCsv() -
    ' this handler never builds CSV text or opens a file stream itself.
    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "CSV Files (*.csv)|*.csv"
                dialog.FileName = $"Trend_{DateTime.Now:yyyy-MM-dd}.csv"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Dim result As TrendExportResult = _exportService.ExportCsv(dialog.FileName)

                ShowExportResult(result)

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"CSV export dialog failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Shows a SaveFileDialog defaulting to "Trend_yyyy-MM-dd.png", then
    ' hands the chosen path AND the actual chtTrend Chart instance to
    ' TrendExportService.ExportChartImage() - it exports exactly what is
    ' currently on screen (Chart/Legend/Axis Labels/Gridlines), never a
    ' redrawn or reconstructed chart.
    Private Sub btnExportPng_Click(sender As Object, e As EventArgs) Handles btnExportPng.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "PNG Images (*.png)|*.png"
                dialog.FileName = $"Trend_{DateTime.Now:yyyy-MM-dd}.png"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Dim result As TrendExportResult = _exportService.ExportChartImage(chtTrend, dialog.FileName)

                ShowExportResult(result)

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"PNG export dialog failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' One shared result MessageBox for both export types.
    Private Sub ShowExportResult(result As TrendExportResult)

        If result.Success Then

            Dim details As String = If(result.ExportType = TrendExportType.CSV,
                String.Format(LocalizationService.Instance.Translate(StringKeys.TrendExportedPointsFormat), result.ExportedPoints) & vbCrLf & String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), result.FilePath),
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), result.FilePath))

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess) & vbCrLf & vbCrLf & details,
                LocalizationService.Instance.Translate(StringKeys.TrendExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                LocalizationService.Instance.Translate(StringKeys.TrendExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    ' The one method that ever touches ChartArea.AxisX/AxisY - reads
    ' TrendNavigationService.State and renders it, never adding, removing,
    ' or re-populating a Chart Series. Safe to call with an Empty Trend
    ' (VisibleStartTime/EndTime still Nothing) - the axes are simply left
    ' on Chart's own default auto-ranging in that case.
    Private Sub ApplyViewState()

        Try

            Dim state As TrendViewState = _navigationService.State
            Dim chartArea As ChartArea = chtTrend.ChartAreas(0)

            If state.VisibleStartTime.HasValue AndAlso state.VisibleEndTime.HasValue Then

                chartArea.AxisX.Minimum = state.VisibleStartTime.Value.ToOADate()
                chartArea.AxisX.Maximum = state.VisibleEndTime.Value.ToOADate()

            Else

                chartArea.AxisX.Minimum = Double.NaN
                chartArea.AxisX.Maximum = Double.NaN

            End If

            If state.AutoScaleEnabled Then
                ApplyAutoScaleY(chartArea, state)
            End If
            ' When Auto Scale is disabled, AxisY.Minimum/Maximum are left
            ' exactly as they already are - "the current Y axis remains
            ' fixed."

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart navigation render failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Fits AxisY to only the Points of currently Visible Series that fall
    ' within the current [VisibleStartTime, VisibleEndTime] window - a
    ' hidden Series, or a Point outside the window, never affects the
    ' range. Falls back to the Chart control's own default auto-ranging
    ' (Double.NaN) if nothing at all is currently visible, rather than
    ' forcing a meaningless fixed range.
    Private Sub ApplyAutoScaleY(chartArea As ChartArea, state As TrendViewState)

        Dim minValue As Double? = Nothing
        Dim maxValue As Double? = Nothing

        For Each series As TrendSeries In _trendService.GetSeries()

            If Not series.Visible Then
                Continue For
            End If

            For Each point As TrendPoint In _trendService.GetPoints(series.TagId)

                If state.VisibleStartTime.HasValue AndAlso point.Timestamp < state.VisibleStartTime.Value Then
                    Continue For
                End If

                If state.VisibleEndTime.HasValue AndAlso point.Timestamp > state.VisibleEndTime.Value Then
                    Continue For
                End If

                If Not minValue.HasValue OrElse point.Value < minValue.Value Then
                    minValue = point.Value
                End If

                If Not maxValue.HasValue OrElse point.Value > maxValue.Value Then
                    maxValue = point.Value
                End If

            Next

        Next

        If Not minValue.HasValue Then

            chartArea.AxisY.Minimum = Double.NaN
            chartArea.AxisY.Maximum = Double.NaN
            Return

        End If

        ' A little padding above/below so a flat or single-point series
        ' isn't drawn flush against the plot area's edges.
        Dim padding As Double = Math.Max(1.0, (maxValue.Value - minValue.Value) * 0.1)

        chartArea.AxisY.Minimum = minValue.Value - padding
        chartArea.AxisY.Maximum = maxValue.Value + padding

    End Sub

    ' Adds exactly one new Chart Series for a newly created TrendSeries -
    ' never touches any other Chart Series already on screen, matching
    ' "Update only affected Series."
    Private Sub AddSeriesToChart(series As TrendSeries)

        Try

            ' Hovering anywhere on the line shows the exact value at that
            ' point - the Chart control's built-in hit-testing resolves
            ' #VAL/#VALX to the nearest DataPoint automatically, so this
            ' needs no MouseMove handler.
            Dim chartSeries As New Series(series.TagId.ToString()) With {
                .ChartType = SeriesChartType.Line,
                .XValueType = ChartValueType.DateTime,
                .BorderWidth = _displaySettings.LineThickness,
                .Color = ResolveDisplayColor(series),
                .MarkerStyle = If(_displaySettings.ShowPoints, MarkerStyle.Circle, MarkerStyle.None),
                .MarkerSize = 6,
                .Enabled = series.Visible,
                .ToolTip = series.TagName & ": #VAL{0.##}" & vbCrLf & "#VALX{HH:mm:ss}"
            }

            For Each point As TrendPoint In _trendService.GetPoints(series.TagId)
                chartSeries.Points.AddXY(point.Timestamp, point.Value)
            Next

            chtTrend.Series.Add(chartSeries)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart series add failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' Removes exactly one Chart Series - every other Series already on the
    ' chart is left completely untouched.
    Private Sub RemoveSeriesFromChart(tagId As Guid)

        Try

            Dim seriesName As String = tagId.ToString()

            If chtTrend.Series.IndexOf(seriesName) >= 0 Then
                chtTrend.Series.Remove(chtTrend.Series(seriesName))
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart series removal failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' A single Enabled flip on one Chart Series - the cheapest possible
    ' update, never a rebuild of Points or any other Series.
    Private Sub UpdateSeriesVisibilityOnChart(tagId As Guid, visible As Boolean)

        Try

            Dim seriesName As String = tagId.ToString()

            If chtTrend.Series.IndexOf(seriesName) >= 0 Then
                chtTrend.Series(seriesName).Enabled = visible
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart series visibility update failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

    ' TrendColorManager (via TrendService) always assigns a real color to
    ' every Series regardless of this setting - AutoAssignColors only
    ' decides whether the Chart/Legend actually render it, or substitute a
    ' flat neutral gray instead (preparing for a future manual color picker
    ' that doesn't exist yet).
    Private Function ResolveDisplayColor(series As TrendSeries) As Color

        Return If(_displaySettings.AutoAssignColors, series.Color, Color.Gray)

    End Function

    ' Rebuilds the Bottom legend panel entirely from TrendService.GetSeries()
    ' - Series Color, Tag Name, and Visibility per Series, matching
    ' "Display Series Color, Tag Name, Visibility." An empty Series list
    ' renders a plain placeholder label instead of an empty panel, never
    ' crashing.
    Private Sub UpdateLegend()

        Try

            pnlLegendEntries.Controls.Clear()

            Dim allSeries As IReadOnlyList(Of TrendSeries) = _trendService.GetSeries()

            If allSeries.Count = 0 Then

                pnlLegendEntries.Controls.Add(New Label With {
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
                    .ForeColor = Color.Gray,
                    .Text = "No Trend Series.",
                    .Margin = New Padding(3, 10, 3, 3)
                })

                Return

            End If

            For Each series As TrendSeries In allSeries

                Dim swatchColor As Color = If(series.Visible, ResolveDisplayColor(series), Color.LightGray)

                pnlLegendEntries.Controls.Add(New Label With {
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
                    .ForeColor = swatchColor,
                    .Text = "■",
                    .Margin = New Padding(10, 6, 2, 3)
                })

                Dim nameText As String = If(series.Visible, series.TagName, $"{series.TagName} (Hidden)")

                pnlLegendEntries.Controls.Add(New Label With {
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 9.0F, If(series.Visible, FontStyle.Regular, FontStyle.Italic)),
                    .ForeColor = If(series.Visible, Color.DimGray, Color.Gray),
                    .Text = nameText,
                    .Margin = New Padding(0, 10, 10, 3)
                })

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Legend update failed: {ex.Message}", "TrendControl")

        End Try

    End Sub

End Class
