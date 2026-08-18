' Sprint 16.1: Watch Table infrastructure - Watch List CRUD and Tag
' reference management. Every Tag shown here is looked up from
' TagRepository at render time (via WatchTag.TagId); nothing about a Tag
' is ever copied into a WatchTag or displayed from anywhere else.
'
' Sprint 16.2: Current Value/Quality/Timestamp are now backed by
' WatchMonitoringService's cache instead of hardcoded placeholders.
' PopulateWatchTable() (a full rebuild) only ever runs when the selected
' Watch List changes or its Tag membership changes; a live value arriving
' mid-session instead goes through the per-row update method (now
' RefreshRow, see Sprint 16.5), which updates just the one matching row's
' cells in place.
'
' Sprint 16.3: that same per-row update now also hands the new value to
' WatchHighlightService.UpdateValue(), which does the Previous/Current
' comparison, and applies the resulting Previous Value/Last Changed cells
' and Light Yellow highlight to the Current Value cell - never a full grid
' rebuild for a single value tick.
'
' Sprint 16.4: "Refresh"/"Refresh Selected" call WatchRefreshService to
' nudge the relevant PLC(s)' already-running polling, then immediately
' re-run the very same per-row update method a live tick would have used
' (now RefreshRow) so whatever's already cached shows up right away - no
' new comparison or rendering path, no grid rebuild.
'
' Sprint 16.5: WatchAutoRefreshService's RefreshTick event drives that same
' RefreshRow() method on a user-chosen UI cadence, entirely decoupled from
' PollingService's own interval. Pause()/Resume() bracket the one place a
' full grid rebuild still happens (PopulateWatchTable, on Watch List
' selection change) so an auto-refresh tick can never fire mid-rebuild.
'
' Sprint 16.6: the Current Value column is now the only editable column.
' Committing an edit (Enter, or the Apply button) calls WatchWriteService.
' WriteValue() for an immediate validate-and-enqueue result; the actual
' hardware success/failure arrives later through WriteWriteService.
' WriteCompleted, which either updates the row for real (success) or
' restores it from WatchMonitoringService's cache and shows the error
' (failure) - never leaving a rejected/unconfirmed value on screen.
'
' Sprint 16.7: WatchModeService's Operating Mode replaces the old
' "selecting any Watch List always starts monitoring" behavior. Normal Mode
' (the default) leaves monitoring stopped and editing unrestricted, exactly
' as Sprint 16.6 left it; Monitor Mode starts WatchMonitoringService for
' the selected Watch List and disables editing; Force Mode keeps monitoring
' running and re-enables editing, additionally gating each individual
' write attempt on WatchModeService.IsForceSupported() for that row's own
' PLC, since one Watch List can span PLCs that do and don't support it.
' "Forced" (Quality column, Orange) marks a Tag last written while Force
' Mode was active - purely a display concept, never a continuous/cyclic
' hardware override.
Public Class WatchTableControl

    Private ReadOnly _watchListRepository As WatchListRepository
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _watchMonitoringService As WatchMonitoringService
    Private ReadOnly _watchHighlightService As WatchHighlightService
    Private ReadOnly _watchRefreshService As WatchRefreshService
    Private ReadOnly _watchAutoRefreshService As WatchAutoRefreshService
    Private ReadOnly _watchWriteService As WatchWriteService
    Private ReadOnly _watchModeService As WatchModeService

    ' Guards against SetModeComboSilently()'s own assignment re-entering
    ' cmbOperatingMode_SelectedIndexChanged.
    Private _suppressModeComboEvent As Boolean = False

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - counts come straight from the same repositories/
    ' services already driving the grid, refreshed alongside them
    ' (RefreshWatchListsList/PopulateWatchTable), never a second tracking
    ' mechanism.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(watchListRepository As WatchListRepository,
                   tagRepository As TagRepository,
                   watchMonitoringService As WatchMonitoringService,
                   watchHighlightService As WatchHighlightService,
                   watchRefreshService As WatchRefreshService,
                   watchAutoRefreshService As WatchAutoRefreshService,
                   watchWriteService As WatchWriteService,
                   watchModeService As WatchModeService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _watchListRepository = watchListRepository
        _tagRepository = tagRepository
        _watchMonitoringService = watchMonitoringService
        _watchHighlightService = watchHighlightService
        _watchRefreshService = watchRefreshService
        _watchAutoRefreshService = watchAutoRefreshService
        _watchWriteService = watchWriteService
        _watchModeService = watchModeService

        lstWatchLists.DisplayMember = "Name"

        cmbRefreshInterval.Items.AddRange({"250 ms", "500 ms", "1000 ms", "2000 ms", "5000 ms"})
        cmbRefreshInterval.SelectedItem = "1000 ms"

        cmbOperatingMode.Items.AddRange({"Normal", "Monitor", "Force"})
        cmbOperatingMode.SelectedItem = "Normal"

        AddHandler _watchMonitoringService.ValueUpdated, AddressOf RefreshRow
        AddHandler _watchAutoRefreshService.RefreshTick, AddressOf WatchAutoRefreshService_RefreshTick
        AddHandler _watchWriteService.WriteCompleted, AddressOf WatchWriteService_WriteCompleted

        InitializeGrid()
        BuildKpiBar()
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        UpdateEditability()
        UpdateModeStatusBar()

        RefreshWatchListsList()

    End Sub

    ' Every action button sits on its own colored background now (see
    ' WatchTableControl.Designer.vb), so - same fix every other colored-
    ' button page this session uses - each icon is requested with an
    ' explicit white TintColor instead of IconService's default theme-
    ' foreground color, which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnNewWatchList, IconType.ActionAdd, options)
        ApplyButtonIcon(btnRenameWatchList, IconType.ActionEdit, options)
        ApplyButtonIcon(btnDeleteWatchList, IconType.ActionDelete, options)
        ApplyButtonIcon(btnAddTag, IconType.ActionAdd, options)
        ApplyButtonIcon(btnRemoveTag, IconType.ActionDelete, options)
        ApplyButtonIcon(btnRefresh, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnRefreshSelected, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnApply, IconType.ActionSave, options)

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
    ' Grid styling (professional/color polish pass) - header/font/
    ' selection styling only. Row-level colors (ApplyHighlight/
    ' ApplyForcedIndicator below) are semantic state, not chrome, and are
    ' deliberately left untouched.
    ' -----------------------------------------------------------------

    Private Sub InitializeGrid()

        dgvWatchTable.EnableHeadersVisualStyles = False
        dgvWatchTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvWatchTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvWatchTable.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvWatchTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvWatchTable.ColumnHeadersHeight = 36
        dgvWatchTable.RowTemplate.Height = 32
        dgvWatchTable.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvWatchTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvWatchTable.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvWatchTable.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvWatchTable.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Function RowZebraColor(rowIndex As Integer) As Color

        Return If(rowIndex Mod 2 = 0, Color.White, Color.FromArgb(247, 249, 252))

    End Function

    ' Only ever touches row.DefaultCellStyle - the Current Value/Quality
    ' cells' own per-cell Style (set by ApplyHighlight/ApplyForcedIndicator
    ' below) always wins over it, so a row that's actively highlighted
    ' yellow or marked Forced orange keeps showing that while hovered,
    ' exactly like it does normally.
    Private Sub dgvWatchTable_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWatchTable.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvWatchTable.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvWatchTable_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWatchTable.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvWatchTable.Rows.Count Then
            dgvWatchTable.Rows(e.RowIndex).DefaultCellStyle.BackColor = RowZebraColor(e.RowIndex)
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 2
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / 3))
        Next

        AddKpiTile(table, 0, "WatchKpiLists", "Watch Lists", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "WatchKpiTags", "Tags in List", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 2, "WatchKpiMode", "Operating Mode", Color.SeaGreen, Color.FromArgb(240, 250, 241))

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

        SetKpiValue("Watch Lists", _watchListRepository.GetAll().Count.ToString())

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        SetKpiValue("Tags in List", If(selectedWatchList Is Nothing, "-", _watchListRepository.GetTags(selectedWatchList.Id).Count.ToString()))
        SetKpiValue("Operating Mode", ModeToText(_watchModeService.State.CurrentMode))

        ' Mirrors pnlStatusBar's own mode coloring, so the KPI tile and the
        ' status bar always agree on which color means which mode.
        Dim modeLbl As Label = Nothing

        If _kpiValues.TryGetValue("Operating Mode", modeLbl) Then
            modeLbl.ForeColor = ModeStatusColor(_watchModeService.State.CurrentMode)
        End If

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    ' Reloads the Watch List list from the repository, trying to keep
    ' whichever Watch List was selected before (by Id, since WatchList
    ' objects returned by GetAll() are the same instances already held by
    ' the repository).
    Private Sub RefreshWatchListsList()

        Dim previouslySelected As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        lstWatchLists.Items.Clear()

        Dim indexToSelect As Integer = -1

        For Each watchList As WatchList In _watchListRepository.GetAll()

            Dim index As Integer = lstWatchLists.Items.Add(watchList)

            If previouslySelected IsNot Nothing AndAlso watchList.Id = previouslySelected.Id Then
                indexToSelect = index
            End If

        Next

        If indexToSelect >= 0 Then
            lstWatchLists.SelectedIndex = indexToSelect
        End If

        RefreshKpiBar()

    End Sub

    ' Selecting another Watch List re-syncs whichever Operating Mode is
    ' already active to the new list - Monitor/Force keep monitoring
    ' running (StartMonitoring re-syncs subscriptions from scratch every
    ' call, never restarting PollingService) but now tracking the new
    ' list's Tags; Normal Mode does nothing here at all, since monitoring
    ' was never running in the first place. Selecting nothing exits
    ' whatever mode was active.
    Private Sub lstWatchLists_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstWatchLists.SelectedIndexChanged

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            ExitAllModes()

        Else

            Select Case _watchModeService.State.CurrentMode

                Case WatchOperatingMode.Monitor
                    _watchModeService.EnterMonitorMode(selectedWatchList.Id)

                Case WatchOperatingMode.Force
                    _watchModeService.EnterForceMode(selectedWatchList.Id)

            End Select

        End If

        UpdateModeStatusBar()
        PopulateWatchTable()

    End Sub

    ' Full grid rebuild - only called when the selected Watch List changes
    ' or its Tag membership changes, never on every live value tick. Reads
    ' Current Value/Quality/Timestamp from WatchMonitoringService's cache
    ' and Previous Value/Last Changed/highlight from WatchHighlightService's
    ' cache - both already-collected, never triggers a PLC read itself.
    Private Sub PopulateWatchTable()

        ' Auto Refresh is paused for the duration of the rebuild - if it's
        ' not currently running this is a harmless no-op - so a tick can
        ' never fire against a grid that's mid-Rows.Clear().
        Dim wasAutoRefreshRunning As Boolean = _watchAutoRefreshService.IsRunning

        If wasAutoRefreshRunning Then
            _watchAutoRefreshService.Pause()
        End If

        dgvWatchTable.Rows.Clear()

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList IsNot Nothing Then

            Dim currentValues As IReadOnlyDictionary(Of Guid, WatchTagValue) = _watchMonitoringService.GetCurrentValues()

            For Each watchTag As WatchTag In _watchListRepository.GetTags(selectedWatchList.Id)

                Dim tag As Tag = _tagRepository.GetById(watchTag.TagId)
                Dim highlightState As WatchValueState = _watchHighlightService.GetHighlightState(watchTag.TagId)

                Dim rowIndex As Integer

                If tag Is Nothing Then

                    rowIndex = dgvWatchTable.Rows.Add("(Missing Tag)", "-", "-", "-", "---", "---", "Unknown", "---", "---")

                Else

                    Dim plcName As String = If(String.IsNullOrWhiteSpace(tag.PLCName), "-", tag.PLCName)

                    Dim value As WatchTagValue = Nothing
                    currentValues.TryGetValue(watchTag.TagId, value)

                    rowIndex = dgvWatchTable.Rows.Add(
                        tag.Name, plcName, tag.Address, tag.DataType,
                        FormatStateValue(highlightState, useCurrent:=False), FormatCurrentValue(value),
                        FormatQuality(value), FormatTimestamp(value), FormatLastChanged(highlightState))

                End If

                Dim row As DataGridViewRow = dgvWatchTable.Rows(rowIndex)

                row.Tag = watchTag

                ' Professional/color polish pass: alternating row tint for
                ' readability, same convention as every other grid this
                ' session - set before ApplyHighlight/ApplyForcedIndicator
                ' so their own per-cell "not active" fallback can read it
                ' back rather than hardcoding White.
                row.DefaultCellStyle.BackColor = RowZebraColor(rowIndex)

                ApplyHighlight(row, highlightState IsNot Nothing AndAlso highlightState.HasChanged)
                ApplyForcedIndicator(row, watchTag.TagId)

            Next

        End If

        GridEmptyState.ShowIfEmpty(dgvWatchTable, LocalizationService.Instance.Translate(StringKeys.WatchNoTags))

        If wasAutoRefreshRunning Then
            _watchAutoRefreshService.Resume()
        End If

        RefreshKpiBar()

    End Sub

    ' Updates only the one grid row whose WatchTag references the updated
    ' TagId - the rest of the grid is left completely untouched. Safe to
    ' touch dgvWatchTable directly here: WatchMonitoringService raises this
    ' from inside a PollingService.Tick handler, which - like every other
    ' System.Windows.Forms.Timer in this app - already runs on the UI
    ' thread, so no InvokeRequired/Invoke dance is needed.
    '
    ' Sprint 16.3: a value is only ever handed to WatchHighlightService
    ' while its Quality is "Good" - a Bad/Disconnected/Unknown reading is
    ' not a real PLC value change, so instead the existing highlight (if
    ' any) is simply cleared, per "Clear highlighting when the value
    ' cannot be determined." PreviousValue/CurrentValue inside
    ' WatchHighlightService are left untouched in that case, so the next
    ' Good reading is still compared against the last genuinely known value.
    ' Sprint 16.5: the one shared per-row update path - called by a live
    ' WatchMonitoringService.ValueUpdated tick, by "Refresh"/"Refresh
    ' Selected" (16.4), and by WatchAutoRefreshService.RefreshTick (16.5)
    ' alike. Each cell is only written when its formatted text actually
    ' differs from what the grid already shows, per "update only rows
    ' whose values changed."
    Private Sub RefreshRow(tagId As Guid)

        For Each row As DataGridViewRow In dgvWatchTable.Rows

            Dim watchTag As WatchTag = TryCast(row.Tag, WatchTag)

            If watchTag IsNot Nothing AndAlso watchTag.TagId = tagId Then

                Dim value As WatchTagValue = Nothing
                _watchMonitoringService.GetCurrentValues().TryGetValue(tagId, value)

                Dim highlightState As WatchValueState

                If value IsNot Nothing AndAlso value.Quality = "Good" Then
                    highlightState = _watchHighlightService.UpdateValue(tagId, value.CurrentValue)
                Else
                    _watchHighlightService.ResetHighlight(tagId)
                    highlightState = _watchHighlightService.GetHighlightState(tagId)
                End If

                SetCellIfChanged(row.Cells(colWatchPreviousValue.Index), FormatStateValue(highlightState, useCurrent:=False))
                SetCellIfChanged(row.Cells(colWatchCurrentValue.Index), FormatCurrentValue(value))
                SetCellIfChanged(row.Cells(colWatchQuality.Index), FormatQuality(value))
                SetCellIfChanged(row.Cells(colWatchTimestamp.Index), FormatTimestamp(value))
                SetCellIfChanged(row.Cells(colWatchLastChanged.Index), FormatLastChanged(highlightState))

                ApplyHighlight(row, highlightState IsNot Nothing AndAlso highlightState.HasChanged)
                ApplyForcedIndicator(row, tagId)

                Exit For

            End If

        Next

    End Sub

    ' Drops back to Normal Mode from whichever mode is currently active -
    ' the one place that decides how many WatchModeService Exit calls a
    ' given transition needs (Force needs both ExitForceMode() then
    ' ExitMonitorMode(); Monitor needs only ExitMonitorMode(); Normal needs
    ' none). Called when the selected Watch List is cleared/deleted and
    ' from the mode combo's own "Normal" selection.
    Private Sub ExitAllModes()

        Select Case _watchModeService.State.CurrentMode

            Case WatchOperatingMode.Force
                _watchModeService.ExitForceMode()
                _watchModeService.ExitMonitorMode()

            Case WatchOperatingMode.Monitor
                _watchModeService.ExitMonitorMode()

        End Select

        _watchHighlightService.ClearAllHighlights()

        SetModeComboSilently("Normal")
        UpdateEditability()
        UpdateModeStatusBar()

    End Sub

    ' Sets cmbOperatingMode's selection without re-entering
    ' cmbOperatingMode_SelectedIndexChanged - used whenever WatchModeService's
    ' state changes from somewhere other than the user directly picking a
    ' new item from that combo (e.g. ExitAllModes(), or reverting a rejected
    ' selection back to whatever mode was already active).
    Private Sub SetModeComboSilently(text As String)

        _suppressModeComboEvent = True

        Try
            cmbOperatingMode.SelectedItem = text
        Finally
            _suppressModeComboEvent = False
        End Try

    End Sub

    Private Function ModeToText(mode As WatchOperatingMode) As String

        Select Case mode

            Case WatchOperatingMode.Monitor
                Return "Monitor"

            Case WatchOperatingMode.Force
                Return "Force"

            Case Else
                Return "Normal"

        End Select

    End Function

    ' The user picking a new Operating Mode from the combo. Monitor/Force
    ' both require a Watch List to already be selected (there's nothing to
    ' monitor/force otherwise) - picking either with no Watch List selected
    ' shows an error and reverts the combo back to whatever mode was already
    ' active. Picking "Normal" always exits back down through ExitAllModes().
    Private Sub cmbOperatingMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOperatingMode.SelectedIndexChanged

        If _suppressModeComboEvent Then
            Return
        End If

        Dim selectedText As String = CStr(cmbOperatingMode.SelectedItem)
        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If (selectedText = "Monitor" OrElse selectedText = "Force") AndAlso selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectWatchListFirst))
            SetModeComboSilently(ModeToText(_watchModeService.State.CurrentMode))
            Return

        End If

        Select Case selectedText

            Case "Monitor"
                _watchModeService.EnterMonitorMode(selectedWatchList.Id)

            Case "Force"
                _watchModeService.EnterForceMode(selectedWatchList.Id)

            Case Else
                ExitAllModes()

        End Select

        UpdateEditability()
        UpdateModeStatusBar()
        PopulateWatchTable()

    End Sub

    ' Editing is only ever blocked entirely in Monitor Mode - Normal and
    ' Force Mode both leave the Current Value column editable (Force Mode's
    ' own per-write PLC gate happens later, inside ApplyEditedValue, not
    ' here).
    Private Sub UpdateEditability()

        colWatchCurrentValue.ReadOnly = (_watchModeService.State.CurrentMode = WatchOperatingMode.Monitor)

    End Sub

    Private Sub UpdateModeStatusBar()

        Dim modeText As String = ModeToText(_watchModeService.State.CurrentMode)

        If _watchModeService.State.CurrentMode = WatchOperatingMode.Force AndAlso _watchModeService.State.ForcedTagCount > 0 Then
            lblModeStatus.Text = $"Mode: {modeText} ({_watchModeService.State.ForcedTagCount} Forced)"
        Else
            lblModeStatus.Text = $"Mode: {modeText}"
        End If

        ' Professional/color polish pass: the status bar itself now
        ' reinforces which Operating Mode is active - Normal stays the
        ' original neutral DimGray, Monitor (read-only) turns RoyalBlue,
        ' Force (writes enabled, higher-risk) turns Firebrick. Purely
        ' visual - WatchModeService's own state is the only source of
        ' truth this reads from.
        pnlStatusBar.BackColor = ModeStatusColor(_watchModeService.State.CurrentMode)

        RefreshKpiBar()

    End Sub

    Private Shared Function ModeStatusColor(mode As WatchOperatingMode) As Color

        Select Case mode

            Case WatchOperatingMode.Monitor
                Return Color.RoyalBlue

            Case WatchOperatingMode.Force
                Return Color.Firebrick

            Case Else
                Return Color.DimGray

        End Select

    End Function

    Private Sub SetCellIfChanged(cell As DataGridViewCell, newValue As String)

        If Not Equals(cell.Value, newValue) Then
            cell.Value = newValue
        End If

    End Sub

    ' Fires on WatchAutoRefreshService's own UI cadence - re-renders every
    ' row currently in the grid from whatever WatchMonitoringService
    ' already has cached. Never triggers a PLC read: RefreshRow only reads
    ' GetCurrentValues(), the same cache a live tick or manual refresh
    ' already reads from.
    Private Sub WatchAutoRefreshService_RefreshTick()

        For Each row As DataGridViewRow In dgvWatchTable.Rows

            Dim watchTag As WatchTag = TryCast(row.Tag, WatchTag)

            If watchTag IsNot Nothing Then
                RefreshRow(watchTag.TagId)
            End If

        Next

        lblLastRefreshValue.Text = FormatLastRefresh()

    End Sub

    Private Function FormatLastRefresh() As String

        Dim lastRefresh As DateTime? = _watchAutoRefreshService.Settings.LastRefreshTime

        Return If(lastRefresh.HasValue, lastRefresh.Value.ToString("HH:mm:ss.fff"), "---")

    End Function

    Private Sub chkAutoRefresh_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoRefresh.CheckedChanged

        If chkAutoRefresh.Checked Then
            _watchAutoRefreshService.Start()
        Else
            _watchAutoRefreshService.Stop()
        End If

    End Sub

    ' Only ever changes WatchAutoRefreshService's own UI cadence - never
    ' PollingService's actual PLC polling interval, which this control has
    ' no access to change and never attempts to.
    Private Sub cmbRefreshInterval_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRefreshInterval.SelectedIndexChanged

        _watchAutoRefreshService.UpdateSettings(ParseIntervalMs(CStr(cmbRefreshInterval.SelectedItem)))

    End Sub

    Private Function ParseIntervalMs(text As String) As Integer

        Select Case text

            Case "250 ms"
                Return 250

            Case "500 ms"
                Return 500

            Case "2000 ms"
                Return 2000

            Case "5000 ms"
                Return 5000

            Case Else
                Return 1000

        End Select

    End Function

    ' Light Yellow on the Current Value cell while HasChanged is True,
    ' otherwise back to the row's own zebra/hover color (row.DefaultCellStyle,
    ' kept current by PopulateWatchTable/the hover handlers above) rather
    ' than a hardcoded White, so this cell blends back into its row instead
    ' of always resetting to plain white.
    Private Sub ApplyHighlight(row As DataGridViewRow, highlightStateHasChanged As Boolean)

        row.Cells(colWatchCurrentValue.Index).Style.BackColor =
            If(highlightStateHasChanged, Color.LightYellow, row.DefaultCellStyle.BackColor)

    End Sub

    ' Orange "Forced" overrides the Quality cell's normal Good/Bad/Unknown/
    ' Disconnected text for any Tag WatchModeService still remembers as
    ' forced - cleared entirely once the user exits Force/Monitor Mode, back
    ' to the row's own zebra/hover color rather than a hardcoded White.
    Private Sub ApplyForcedIndicator(row As DataGridViewRow, tagId As Guid)

        If _watchModeService.IsForced(tagId) Then

            SetCellIfChanged(row.Cells(colWatchQuality.Index), "Forced")
            row.Cells(colWatchQuality.Index).Style.BackColor = Color.Orange

        Else

            row.Cells(colWatchQuality.Index).Style.BackColor = row.DefaultCellStyle.BackColor

        End If

    End Sub

    Private Function FormatCurrentValue(value As WatchTagValue) As String

        Try

            If value Is Nothing OrElse value.Quality <> "Good" Then
                Return "---"
            End If

            Return If(value.CurrentValue Is Nothing, "---", value.CurrentValue.ToString())

        Catch
            Return "---"
        End Try

    End Function

    Private Function FormatQuality(value As WatchTagValue) As String

        Return If(value Is Nothing, "Unknown", value.Quality)

    End Function

    Private Function FormatTimestamp(value As WatchTagValue) As String

        If value Is Nothing OrElse Not value.Timestamp.HasValue Then
            Return "---"
        End If

        Return value.Timestamp.Value.ToString("HH:mm:ss.fff")

    End Function

    ' useCurrent:=False reads PreviousValue (used for the "Previous Value"
    ' column) - CurrentValue is never read through this helper since
    ' FormatCurrentValue already applies the Quality-aware "---" fallback
    ' that WatchHighlightService's own CurrentValue doesn't know about.
    Private Function FormatStateValue(state As WatchValueState, useCurrent As Boolean) As String

        Try

            If state Is Nothing Then
                Return "---"
            End If

            Dim raw As Object = If(useCurrent, state.CurrentValue, state.PreviousValue)

            Return If(raw Is Nothing, "---", raw.ToString())

        Catch
            Return "---"
        End Try

    End Function

    Private Function FormatLastChanged(state As WatchValueState) As String

        If state Is Nothing OrElse Not state.LastChangedTime.HasValue Then
            Return "---"
        End If

        Return state.LastChangedTime.Value.ToString("HH:mm:ss.fff")

    End Function

    Private Sub btnNewWatchList_Click(sender As Object, e As EventArgs) Handles btnNewWatchList.Click

        Using editor As New WatchListEditorForm(_watchListRepository)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _watchListRepository.Add(editor.ResultWatchList)

                LoggingService.Instance.LogInfo(
                    $"Watch List created: {editor.ResultWatchList.Name}.", "WatchTableControl")

                RefreshWatchListsList()

            End If

        End Using

    End Sub

    Private Sub btnRenameWatchList_Click(sender As Object, e As EventArgs) Handles btnRenameWatchList.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectListToRename))
            Return

        End If

        Using editor As New WatchListEditorForm(_watchListRepository)

            editor.LoadWatchList(selectedWatchList)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _watchListRepository.Update(editor.ResultWatchList)

                LoggingService.Instance.LogInfo(
                    $"Watch List renamed: {editor.ResultWatchList.Name}.", "WatchTableControl")

                RefreshWatchListsList()

            End If

        End Using

    End Sub

    Private Sub btnDeleteWatchList_Click(sender As Object, e As EventArgs) Handles btnDeleteWatchList.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectListToDelete))
            Return

        End If

        Dim confirm As DialogResult = MessageBox.Show(
            String.Format(LocalizationService.Instance.Translate(StringKeys.WatchConfirmDeleteFormat), selectedWatchList.Name),
            LocalizationService.Instance.Translate(StringKeys.WatchConfirmDeleteTitle), MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then
            Return
        End If

        _watchListRepository.Delete(selectedWatchList.Id)

        ' The Watch List being deleted is always the one currently
        ' selected - and therefore the only one Monitor/Force Mode could be
        ' tracking - so every mode exits and monitoring always stops here.
        ExitAllModes()

        LoggingService.Instance.LogInfo(
            $"Watch List deleted: {selectedWatchList.Name}.", "WatchTableControl")

        RefreshWatchListsList()
        PopulateWatchTable()

    End Sub

    Private Sub btnAddTag_Click(sender As Object, e As EventArgs) Handles btnAddTag.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectWatchListFirst))
            Return

        End If

        Dim existingTagIds As New List(Of Guid)

        For Each watchTag As WatchTag In _watchListRepository.GetTags(selectedWatchList.Id)
            existingTagIds.Add(watchTag.TagId)
        Next

        Using picker As New WatchTagPickerForm(_tagRepository, existingTagIds)

            If picker.ShowDialog(Me) = DialogResult.OK Then

                For Each tagId As Guid In picker.SelectedTagIds

                    _watchListRepository.AddTag(selectedWatchList.Id, tagId)

                    Dim tag As Tag = _tagRepository.GetById(tagId)
                    Dim tagName As String = If(tag Is Nothing, "(Missing Tag)", tag.Name)

                    LoggingService.Instance.LogInfo(
                        $"Tag added to Watch List: {tagName} -> {selectedWatchList.Name}.", "WatchTableControl")

                Next

                _watchMonitoringService.RefreshWatchList()
                PopulateWatchTable()

            End If

        End Using

    End Sub

    Private Sub btnRemoveTag_Click(sender As Object, e As EventArgs) Handles btnRemoveTag.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectWatchListFirst))
            Return

        End If

        If dgvWatchTable.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectTagToRemove))
            Return

        End If

        Dim selectedWatchTag As WatchTag = TryCast(dgvWatchTable.SelectedRows(0).Tag, WatchTag)

        If selectedWatchTag Is Nothing Then
            Return
        End If

        Dim tag As Tag = _tagRepository.GetById(selectedWatchTag.TagId)
        Dim tagName As String = If(tag Is Nothing, "(Missing Tag)", tag.Name)

        _watchListRepository.RemoveTag(selectedWatchTag.Id)

        LoggingService.Instance.LogInfo(
            $"Tag removed from Watch List: {tagName} -> {selectedWatchList.Name}.", "WatchTableControl")

        _watchMonitoringService.RefreshWatchList()
        PopulateWatchTable()

    End Sub

    ' "Refresh": nudges every PLC referenced by the selected Watch List via
    ' WatchRefreshService, then immediately re-renders every one of its
    ' rows from whatever WatchMonitoringService already has cached - the
    ' same per-row update a live tick uses, called once per Tag instead of
    ' waiting for the next tick to arrive on its own.
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectWatchListFirst))
            Return

        End If

        _watchRefreshService.RefreshSelectedWatchList(selectedWatchList.Id)

        For Each watchTag As WatchTag In _watchListRepository.GetTags(selectedWatchList.Id)
            RefreshRow(watchTag.TagId)
        Next

    End Sub

    ' "Refresh Selected": nudges only the one PLC the selected row's Tag
    ' belongs to, then re-renders only that one row - every other row (and
    ' every other PLC) is left completely untouched.
    Private Sub btnRefreshSelected_Click(sender As Object, e As EventArgs) Handles btnRefreshSelected.Click

        Dim selectedWatchList As WatchList = TryCast(lstWatchLists.SelectedItem, WatchList)

        If selectedWatchList Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectWatchListFirst))
            Return

        End If

        If dgvWatchTable.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectTagToRefresh))
            Return

        End If

        Dim selectedWatchTag As WatchTag = TryCast(dgvWatchTable.SelectedRows(0).Tag, WatchTag)

        If selectedWatchTag Is Nothing Then
            Return
        End If

        _watchRefreshService.RefreshSelectedTag(selectedWatchTag.TagId)

        RefreshRow(selectedWatchTag.TagId)

    End Sub

    ' Committing an edit on the Current Value column (Enter, Tab, clicking
    ' away) - every other column stays ReadOnly so this only ever fires for
    ' the one editable column.
    Private Sub dgvWatchTable_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWatchTable.CellEndEdit

        If e.ColumnIndex <> colWatchCurrentValue.Index Then
            Return
        End If

        ApplyEditedValue(e.RowIndex)

    End Sub

    ' "Apply": commits whatever's currently being typed (if the cell is
    ' still open for edit) and writes the selected row's Tag the same way
    ' pressing Enter already does.
    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        If dgvWatchTable.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchSelectTagToWrite))
            Return

        End If

        dgvWatchTable.EndEdit()

        ApplyEditedValue(dgvWatchTable.SelectedRows(0).Index)

    End Sub

    ' Reads whatever text is now committed in the Current Value cell and
    ' hands it to WatchWriteService.WriteValue() - this only reports back
    ' whether the value was valid enough to enqueue; the real hardware
    ' outcome arrives later through WatchWriteService_WriteCompleted.
    '
    ' Sprint 16.7: Monitor Mode blocks every write outright - the column is
    ' already ReadOnly then, but CellEndEdit/Apply can still be reached via
    ' a paste or the Apply button, so this is checked again here. Force Mode
    ' additionally requires IsForceSupported() for this specific Tag's own
    ' PLC before ever calling WatchWriteService - one Watch List can span
    ' several PLCs and only some of them may support Force at all. Normal
    ' Mode writes exactly as Sprint 16.6 left it.
    Private Sub ApplyEditedValue(rowIndex As Integer)

        If rowIndex < 0 OrElse rowIndex >= dgvWatchTable.Rows.Count Then
            Return
        End If

        Dim row As DataGridViewRow = dgvWatchTable.Rows(rowIndex)
        Dim watchTag As WatchTag = TryCast(row.Tag, WatchTag)

        If watchTag Is Nothing Then
            Return
        End If

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            RefreshRow(watchTag.TagId)
            Return
        End If

        If _watchModeService.State.CurrentMode = WatchOperatingMode.Monitor Then

            RefreshRow(watchTag.TagId)
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchEditingDisabledMonitorMode), LocalizationService.Instance.Translate(StringKeys.WatchMonitorModeTitle), MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return

        End If

        If _watchModeService.State.CurrentMode = WatchOperatingMode.Force Then

            Dim tagForPlcCheck As Tag = _tagRepository.GetById(watchTag.TagId)

            If tagForPlcCheck Is Nothing OrElse Not tagForPlcCheck.PLCId.HasValue OrElse
               Not _watchModeService.IsForceSupported(tagForPlcCheck.PLCId.Value) Then

                RefreshRow(watchTag.TagId)
                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.WatchForceModeNotSupported), LocalizationService.Instance.Translate(StringKeys.WatchForceModeTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return

            End If

        End If

        Dim inputValue As String = CStr(row.Cells(colWatchCurrentValue.Index).Value)

        Dim result As WatchWriteResult = _watchWriteService.WriteValue(watchTag.TagId, inputValue)

        If Not result.Success Then

            ' Never leave the rejected input on screen - restore whatever
            ' WatchMonitoringService still authoritatively has cached.
            RefreshRow(watchTag.TagId)

            MessageBox.Show(String.Format(LocalizationService.Instance.Translate(StringKeys.WatchWriteRejectedFormat), result.ErrorMessage), LocalizationService.Instance.Translate(StringKeys.WatchValidationFailedTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)

        ElseIf _watchModeService.State.CurrentMode = WatchOperatingMode.Force Then

            ' The synchronous half of the write succeeded (valid and
            ' enqueued) - mark it Forced right away for instant feedback;
            ' WatchWriteService_WriteCompleted re-applies this same
            ' indicator once the asynchronous hardware result lands so it's
            ' never clobbered by that later cell update.
            _watchModeService.MarkForced(watchTag.TagId)
            ApplyForcedIndicator(row, watchTag.TagId)
            UpdateModeStatusBar()

        End If

    End Sub

    ' Fires once a queued write is actually processed by an existing poll
    ' tick - success or failure. Runs on the UI thread (the same
    ' System.Windows.Forms.Timer tick every other event in this control
    ' already relies on), so touching the grid directly here is safe.
    Private Sub WatchWriteService_WriteCompleted(result As WatchWriteResult)

        Dim tag As Tag = _tagRepository.GetByName(result.TagName)

        If tag Is Nothing Then
            Return
        End If

        Dim targetRow As DataGridViewRow = Nothing

        For Each row As DataGridViewRow In dgvWatchTable.Rows

            Dim watchTag As WatchTag = TryCast(row.Tag, WatchTag)

            If watchTag IsNot Nothing AndAlso watchTag.TagId = tag.Id Then
                targetRow = row
                Exit For
            End If

        Next

        If targetRow Is Nothing Then
            Return
        End If

        If result.Success Then

            ' Reuses the exact same comparison WatchHighlightService
            ' already applies to every live/refreshed value - a
            ' successful write highlights exactly like a genuine change
            ' picked up from a poll tick would.
            Dim highlightState As WatchValueState = _watchHighlightService.UpdateValue(tag.Id, result.NewValue)

            SetCellIfChanged(targetRow.Cells(colWatchPreviousValue.Index), FormatStateValue(highlightState, useCurrent:=False))
            SetCellIfChanged(targetRow.Cells(colWatchCurrentValue.Index), If(result.NewValue Is Nothing, "---", result.NewValue.ToString()))
            SetCellIfChanged(targetRow.Cells(colWatchTimestamp.Index), result.Timestamp.ToString("HH:mm:ss.fff"))
            SetCellIfChanged(targetRow.Cells(colWatchLastChanged.Index), FormatLastChanged(highlightState))

            ApplyHighlight(targetRow, highlightState IsNot Nothing AndAlso highlightState.HasChanged)
            ApplyForcedIndicator(targetRow, tag.Id)

        Else

            ' Restore the last known-good cached value - never leave a
            ' value the PLC actually rejected sitting in the grid.
            RefreshRow(tag.Id)

            MessageBox.Show(String.Format(LocalizationService.Instance.Translate(StringKeys.WatchWriteFailedFormat), result.ErrorMessage), LocalizationService.Instance.Translate(StringKeys.WatchWriteFailedTitle), MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If

    End Sub

End Class
