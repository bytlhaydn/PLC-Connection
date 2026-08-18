' Sprint 18.1: displays every alarm occurrence AlarmHistoryService has
' recorded, including cleared ones - entirely separate from AlarmControl,
' which continues to show only the live Active Alarm list. This class only
' ever reads AlarmHistoryService.GetHistory()/reacts to its EntryAdded/
' EntryUpdated events and renders rows - it never detects an alarm
' condition itself and never touches PLCService/AlarmService directly,
' matching "AlarmHistoryControl is responsible only for displaying
' history."
'
' A new row is always inserted at index 0 (never appended at the bottom),
' so the grid stays "Newest first" without ever re-sorting or rebinding -
' the one-time initial load from GetHistory() (already newest-first) is
' added in that same order, so newest still ends up on top.
'
' Sprint 18.2: extended with a filter toolbar (Severity/State/Tag/Date
' Range) backed by AlarmFilterService. This class never filters anything
' itself - it only builds an AlarmFilter from the toolbar's current
' selections, hands it to AlarmFilterService, and renders whatever
' GetFilteredHistory() returns. Live EntryAdded/EntryUpdated events now
' also consult AlarmFilterService.MatchesCurrentFilter() so the grid never
' shows a row that would not appear in a fresh filtered result.
'
' Sprint 18.3: extended with a live Search toolbar (text/field/case
' sensitivity) backed by AlarmSearchService, which itself always searches
' through AlarmFilterService.GetFilteredHistory() - "Filtering -> Searching
' -> Display." RefreshGrid() (renamed from RefreshGridFromFilter) is now
' the single method that renders the grid from
' AlarmSearchService.Search()/ClearSearch()'s own return value, so Apply/
' Clear Filter and every search-toolbar change all funnel through the same
' rendering path. BelongsInCurrentView() combines both AlarmFilterService
' and AlarmSearchService's per-entry checks for the live EntryAdded/
' EntryUpdated handlers.
'
' Sprint 18.4: Details button + double-click open AlarmDetailsForm, a
' separate read-only dialog - the grid itself ("GRID: AlarmHistoryControl
' remains unchanged") gains no new columns, sorting, or data pipeline;
' OpenDetails() only reads row.Tag (already the exact AlarmHistoryEntry
' AddHistoryRow stored there back in Sprint 18.1) and hands it straight to
' AlarmDetailsService.BuildDetails() - never a second AlarmId lookup.
' Sprint 19.1: also displays Acknowledged / Acknowledged By / Acknowledged
' Time - reads AlarmAcknowledgementService.GetAcknowledgement() when a row
' is first added, and reacts to AcknowledgementChanged afterward to update
' exactly one row via the same _rowsByEntry O(1) lookup Sprint 18.1 already
' maintains (resolving the event's AlarmId back to its AlarmHistoryEntry
' via AlarmHistoryService.GetById() first). Never acknowledges anything
' itself - that only ever happens from AlarmControl.
'
' Sprint 19.3: Export CSV / Export PDF toolbar buttons - both only ever
' show a SaveFileDialog and hand the chosen path to AlarmExportService,
' which itself pulls "currently visible" data via AlarmSearchService.
' GetCurrentResults() rather than this control gathering its own grid rows
' - so exporting is correct regardless of how it's implemented here, and
' this class never builds CSV/PDF content itself.
Public Class AlarmHistoryControl

    Private ReadOnly _alarmHistoryService As AlarmHistoryService
    Private ReadOnly _filterService As AlarmFilterService
    Private ReadOnly _searchService As AlarmSearchService
    Private ReadOnly _detailsService As AlarmDetailsService
    Private ReadOnly _acknowledgementService As AlarmAcknowledgementService
    Private ReadOnly _exportService As AlarmExportService
    Private ReadOnly _tagRepository As TagRepository

    ' O(1) lookup from an AlarmHistoryEntry to its own grid row, so a Clear
    ' event only ever updates the exact row it belongs to - never a linear
    ' scan across up to 100,000 rows.
    Private ReadOnly _rowsByEntry As New Dictionary(Of AlarmHistoryEntry, DataGridViewRow)

    ' Guards cboDateRange_SelectedIndexChanged from re-entering during
    ' programmatic SelectedIndex changes (e.g. Clear Filter).
    Private _suppressFilterEvent As Boolean = False

    ' Guards the search toolbar's own programmatic resets (Clear Search)
    ' from re-triggering txtSearch_TextChanged/cboSearchField_SelectedIndexChanged.
    Private _suppressSearchEvent As Boolean = False

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - Total/Active/Cleared come from a full
    ' AlarmHistoryService.GetHistory() scan (the same O(n) cost this file's
    ' own Filter/Search services already pay on every keystroke), Displayed
    ' is just the grid's own current row count - no second tracking
    ' mechanism.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(alarmHistoryService As AlarmHistoryService, filterService As AlarmFilterService, searchService As AlarmSearchService, detailsService As AlarmDetailsService, acknowledgementService As AlarmAcknowledgementService, exportService As AlarmExportService, tagRepository As TagRepository)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _alarmHistoryService = alarmHistoryService
        _filterService = filterService
        _searchService = searchService
        _detailsService = detailsService
        _acknowledgementService = acknowledgementService
        _exportService = exportService
        _tagRepository = tagRepository

        InitializeGrid()
        InitializeFilterToolbar()
        InitializeSearchToolbar()
        BuildKpiBar()
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        RefreshGrid()

        AddHandler _alarmHistoryService.EntryAdded, AddressOf AlarmHistoryService_EntryAdded
        AddHandler _alarmHistoryService.EntryUpdated, AddressOf AlarmHistoryService_EntryUpdated
        AddHandler _acknowledgementService.AcknowledgementChanged, AddressOf AcknowledgementService_AcknowledgementChanged

        AddHandler Me.VisibleChanged, AddressOf AlarmHistoryControl_VisibleChanged

    End Sub

    ' Every action button sits on its own colored background now (see
    ' AlarmHistoryControl.Designer.vb), so - same fix every other colored-
    ' button page this session uses - each icon is requested with an
    ' explicit white TintColor instead of IconService's default theme-
    ' foreground color, which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnClearHistory, IconType.ActionDelete, options)
        ApplyButtonIcon(btnDetails, IconType.StatusInfo, options)
        ApplyButtonIcon(btnExportCsv, IconType.ActionExport, options)
        ApplyButtonIcon(btnExportPdf, IconType.ActionExport, options)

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

        AddKpiTile(table, 0, "AlmHistKpiTotal", "Total", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "AlmHistKpiActive", "Active", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 2, "AlmHistKpiCleared", "Cleared", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 3, "AlmHistKpiDisplayed", "Displayed", Color.RoyalBlue, Color.FromArgb(235, 242, 255))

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
            .TextAlign = ContentAlignment.MiddleCenter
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

        Dim allEntries As IReadOnlyList(Of AlarmHistoryEntry) = _alarmHistoryService.GetHistory()

        Dim activeCount As Integer = 0
        Dim clearedCount As Integer = 0

        For Each entry As AlarmHistoryEntry In allEntries

            If entry.State = AlarmHistoryState.Active Then
                activeCount += 1
            Else
                clearedCount += 1
            End If

        Next

        SetKpiValue("Total", allEntries.Count.ToString())
        SetKpiValue("Active", activeCount.ToString())
        SetKpiValue("Cleared", clearedCount.ToString())
        SetKpiValue("Displayed", dgvHistory.Rows.Count.ToString())

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub AlarmHistoryControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Alarm History page opened.", "AlarmHistoryControl")
        End If

    End Sub

    Private Sub InitializeGrid()

        dgvHistory.AutoGenerateColumns = False
        dgvHistory.AllowUserToAddRows = False
        dgvHistory.AllowUserToDeleteRows = False
        dgvHistory.ReadOnly = True
        dgvHistory.MultiSelect = False
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Professional/color polish pass: same modern grid styling already
        ' applied to AlarmControl.dgvAlarms/every other grid this session -
        ' header color/font, taller rows, softer selection/grid-line
        ' colors. No column or data-binding behavior changes.
        dgvHistory.EnableHeadersVisualStyles = False
        dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvHistory.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvHistory.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvHistory.ColumnHeadersHeight = 36
        dgvHistory.RowTemplate.Height = 32
        dgvHistory.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvHistory.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvHistory.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvHistory.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Sub dgvHistory_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvHistory.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvHistory_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvHistory.Rows.Count Then

            Dim entry As AlarmHistoryEntry = TryCast(dgvHistory.Rows(e.RowIndex).Tag, AlarmHistoryEntry)

            If entry IsNot Nothing Then
                ApplyRowColor(dgvHistory.Rows(e.RowIndex), entry.State)
            End If

        End If

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 18.2: Alarm Filtering
    ' --------------------------------------------------------------

    Private Sub InitializeFilterToolbar()

        Try

            _suppressFilterEvent = True

            PopulateLocalizedCombo(cboSeverity, {StringKeys.AlmHistSevAll, StringKeys.AlmHistSevInformation, StringKeys.AlmHistSevWarning, StringKeys.AlmHistSevAlarm, StringKeys.AlmHistSevCritical})

            PopulateLocalizedCombo(cboState, {StringKeys.AlmHistStateAll, StringKeys.AlmHistStateActive, StringKeys.AlmHistStateCleared})

            ' cboTag mixes one static caption ("All Tags") with live Tag
            ' names read from the repository - Tag names are user/PLC
            ' configuration data, never translated, so this combo is
            ' deliberately left out of the key-array Tag mechanism used
            ' for the other filter combos above/below.
            cboTag.Items.Clear()
            cboTag.Items.Add("All Tags")

            For Each tag As Tag In _tagRepository.GetAll()
                cboTag.Items.Add(tag.Name)
            Next

            cboTag.SelectedIndex = 0

            PopulateLocalizedCombo(cboDateRange, {StringKeys.AlmHistDateAllTime, StringKeys.AlmHistDateToday, StringKeys.AlmHistDateLast24Hours, StringKeys.AlmHistDateLast7Days, StringKeys.AlmHistDateLast30Days, StringKeys.AlmHistDateCustomRange})

            dtpStartDate.Enabled = False
            dtpEndDate.Enabled = False

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm filter toolbar initialization failed: {ex.Message}", "AlarmHistoryControl")

        Finally

            _suppressFilterEvent = False

        End Try

    End Sub

    ' Presets compute Start/End immediately so the DateTimePickers always
    ' show the resolved window even though only "Custom Range" lets the
    ' operator edit them directly.
    Private Sub cboDateRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDateRange.SelectedIndexChanged

        If _suppressFilterEvent Then
            Return
        End If

        Dim isCustom As Boolean = (cboDateRange.SelectedIndex = 5)

        dtpStartDate.Enabled = isCustom
        dtpEndDate.Enabled = isCustom

        Dim now As DateTime = DateTime.Now

        Select Case cboDateRange.SelectedIndex

            Case 1 ' Today
                dtpStartDate.Value = DateTime.Today
                dtpEndDate.Value = now

            Case 2 ' Last 24 Hours
                dtpStartDate.Value = now.AddHours(-24)
                dtpEndDate.Value = now

            Case 3 ' Last 7 Days
                dtpStartDate.Value = now.AddDays(-7)
                dtpEndDate.Value = now

            Case 4 ' Last 30 Days
                dtpStartDate.Value = now.AddDays(-30)
                dtpEndDate.Value = now

        End Select

    End Sub

    ' Builds one AlarmFilter from every currently selected toolbar control
    ' and applies it - "Applies every selected filter... Multiple filters
    ' use AND logic," which AlarmFilterService.Matches() itself enforces;
    ' this method only ever reads ComboBox/DateTimePicker state.
    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click

        Try

            Dim filter As New AlarmFilter With {
                .Severity = GetSelectedSeverity(),
                .State = GetSelectedState(),
                .TagName = GetSelectedTagName(),
                .ShowActiveOnly = (cboState.SelectedIndex = 1)
            }

            ' "All Time" (index 0) leaves both bounds Nothing - no date
            ' constraint at all.
            If cboDateRange.SelectedIndex <> 0 Then
                filter.StartDate = dtpStartDate.Value
                filter.EndDate = dtpEndDate.Value
            End If

            _filterService.ApplyFilter(filter)

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Apply filter failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' Resets every toolbar control back to "no constraint" and returns the
    ' grid to the complete Alarm History.
    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click

        Try

            _suppressFilterEvent = True

            cboSeverity.SelectedIndex = 0
            cboState.SelectedIndex = 0
            cboTag.SelectedIndex = 0
            cboDateRange.SelectedIndex = 0
            dtpStartDate.Enabled = False
            dtpEndDate.Enabled = False

            _filterService.ClearFilter()

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Clear filter failed: {ex.Message}", "AlarmHistoryControl")

        Finally

            _suppressFilterEvent = False

        End Try

    End Sub

    Private Function GetSelectedSeverity() As AlarmSeverity?

        Select Case cboSeverity.SelectedIndex
            Case 1
                Return AlarmSeverity.Info
            Case 2
                Return AlarmSeverity.Warning
            Case 3, 4 ' "Alarm" and "Critical" both map to the only elevated
                      ' severity AlarmService's detection rules currently
                      ' ever assign - see AlarmFilter.Severity's own comment.
                Return AlarmSeverity.Error
            Case Else
                Return Nothing
        End Select

    End Function

    Private Function GetSelectedState() As AlarmHistoryState?

        Select Case cboState.SelectedIndex
            Case 1
                Return AlarmHistoryState.Active
            Case 2
                Return AlarmHistoryState.Cleared
            Case Else
                Return Nothing
        End Select

    End Function

    Private Function GetSelectedTagName() As String

        If cboTag.SelectedIndex <= 0 Then
            Return Nothing
        End If

        Return CStr(cboTag.SelectedItem)

    End Function

    ' --------------------------------------------------------------
    ' Sprint 18.3: Alarm Search
    ' --------------------------------------------------------------

    Private Sub InitializeSearchToolbar()

        Try

            _suppressSearchEvent = True

            PopulateLocalizedCombo(cboSearchField, {StringKeys.AlmHistSearchAllFields, StringKeys.AlmHistSearchTagName, StringKeys.AlmHistSearchAlarmName, StringKeys.AlmHistSearchMessage})

            chkCaseSensitive.Checked = False
            txtSearch.Clear()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Search toolbar initialization failed: {ex.Message}", "AlarmHistoryControl")

        Finally

            _suppressSearchEvent = False

        End Try

    End Sub

    ' "Searching begins automatically as the user types. No Search button
    ' required."
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

        If _suppressSearchEvent Then
            Return
        End If

        RefreshGrid()

    End Sub

    Private Sub cboSearchField_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSearchField.SelectedIndexChanged

        If _suppressSearchEvent Then
            Return
        End If

        RefreshGrid()

    End Sub

    Private Sub chkCaseSensitive_CheckedChanged(sender As Object, e As EventArgs) Handles chkCaseSensitive.CheckedChanged

        If _suppressSearchEvent Then
            Return
        End If

        RefreshGrid()

    End Sub

    ' "Clear Search removes only the search criteria. Existing filters
    ' remain active" - _filterService is never touched here. Clearing
    ' txtSearch is enough on its own for RefreshGrid() to call
    ' AlarmSearchService.ClearSearch() below, so this only resets the UI.
    Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click

        Try

            _suppressSearchEvent = True

            txtSearch.Clear()
            cboSearchField.SelectedIndex = 0
            chkCaseSensitive.Checked = False

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Clear search failed: {ex.Message}", "AlarmHistoryControl")

        Finally

            _suppressSearchEvent = False

        End Try

    End Sub

    Private Function GetSelectedSearchField() As AlarmSearchField

        Select Case cboSearchField.SelectedIndex
            Case 1
                Return AlarmSearchField.TagName
            Case 2
                Return AlarmSearchField.AlarmName
            Case 3
                Return AlarmSearchField.Message
            Case Else
                Return AlarmSearchField.All
        End Select

    End Function

    ' Reuses the existing DataGridView instance and existing row-rendering
    ' code (AddHistoryRow) - never recreated. The single method every
    ' filter change AND every search-toolbar change funnels through: reads
    ' the search toolbar's current state (an empty box is treated as
    ' AlarmSearchService.ClearSearch(), never a criteria object with empty
    ' text, so IsSearchActive stays accurate for highlighting), and renders
    ' exactly what AlarmSearchService returns - which itself always starts
    ' from AlarmFilterService.GetFilteredHistory() - "Search is always
    ' applied to the currently filtered Alarm History." Both are already
    ' newest-first, and adding in that order (never Insert(0) here)
    ' preserves it without any extra sorting step, matching "Keep the
    ' existing Newest First sorting after filtering."
    Private Sub RefreshGrid()

        Try

            Dim entries As IReadOnlyList(Of AlarmHistoryEntry)

            If String.IsNullOrEmpty(txtSearch.Text) Then

                entries = _searchService.ClearSearch()

            Else

                Dim criteria As New AlarmSearchCriteria With {
                    .SearchText = txtSearch.Text,
                    .CaseSensitive = chkCaseSensitive.Checked,
                    .SearchFields = GetSelectedSearchField()
                }

                entries = _searchService.Search(criteria)

            End If

            dgvHistory.Rows.Clear()
            _rowsByEntry.Clear()

            For Each entry As AlarmHistoryEntry In entries
                AddHistoryRow(entry, insertAtTop:=False)
            Next

            RefreshKpiBar()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm History grid refresh failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' Whether entry currently belongs in the displayed view - both the
    ' active Filter AND (if a search is active) the active Search must
    ' agree, used by the live EntryAdded/EntryUpdated handlers below.
    Private Function BelongsInCurrentView(entry As AlarmHistoryEntry) As Boolean

        If Not _filterService.MatchesCurrentFilter(entry) Then
            Return False
        End If

        Return _searchService.HighlightMatches(entry)

    End Function

    ' PollingService's Timer (and therefore AlarmService's own alarm
    ' detection) already runs on the UI thread elsewhere in this app, but
    ' this guard is kept anyway - the same defensive pattern AlarmControl's
    ' own PlcService_AlarmRaised/AlarmCleared handlers already use.
    Private Sub AlarmHistoryService_EntryAdded(entry As AlarmHistoryEntry)

        If InvokeRequired Then
            Invoke(Sub() AlarmHistoryService_EntryAdded(entry))
            Return
        End If

        ' A filter and/or search is active and this new occurrence doesn't
        ' match (e.g. State = Cleared is selected, or the search text isn't
        ' found in it) - still recorded in AlarmHistoryService, just not
        ' shown in the current view. Either way, Total/Active/Cleared (and,
        ' if the row was actually added, Displayed) need to reflect it, so
        ' RefreshKpiBar() always runs before returning.
        If Not BelongsInCurrentView(entry) Then
            RefreshKpiBar()
            Return
        End If

        AddHistoryRow(entry, insertAtTop:=True)

        RefreshKpiBar()

    End Sub

    Private Sub AlarmHistoryService_EntryUpdated(entry As AlarmHistoryEntry)

        If InvokeRequired Then
            Invoke(Sub() AlarmHistoryService_EntryUpdated(entry))
            Return
        End If

        Dim row As DataGridViewRow = Nothing
        Dim hasRow As Boolean = _rowsByEntry.TryGetValue(entry, row)
        Dim matchesNow As Boolean = BelongsInCurrentView(entry)

        If hasRow AndAlso matchesNow Then

            ' Still belongs in the current view - update the one row in
            ' place, exactly as Sprint 18.1 already did.
            row.Cells(colClearedTime.Index).Value = FormatTime(entry.ClearedTime)
            row.Cells(colDuration.Index).Value = FormatDuration(entry.Duration)
            row.Cells(colState.Index).Value = LocalizationService.Instance.TranslateAlarmHistoryState(entry.State)

            ApplyRowColor(row, entry.State)
            ApplySearchHighlight(row)

        ElseIf hasRow AndAlso Not matchesNow Then

            ' Clearing moved it out of the current filter (e.g. State =
            ' Active is selected) - remove the row rather than leave a now
            ' non-matching entry on screen.
            dgvHistory.Rows.Remove(row)
            _rowsByEntry.Remove(entry)

        ElseIf Not hasRow AndAlso matchesNow Then

            ' Wasn't shown while Active (e.g. State = Cleared is selected)
            ' but now matches - add it fresh, reflecting its Cleared state.
            AddHistoryRow(entry, insertAtTop:=True)

        End If

        RefreshKpiBar()

    End Sub

    ' Adds exactly one new grid row for entry - never rebuilds or re-sorts
    ' any other row already on screen. insertAtTop distinguishes the
    ' one-time bulk load (already in the correct newest-first order, so
    ' plain Add is enough) from a live EntryAdded (which must jump to index
    ' 0 to stay ahead of every already-displayed, older row).
    Private Sub AddHistoryRow(entry As AlarmHistoryEntry, insertAtTop As Boolean)

        Try

            Dim rowIndex As Integer
            Dim acknowledgement As AlarmAcknowledgementInfo = _acknowledgementService.GetAcknowledgement(entry.AlarmId)

            If insertAtTop Then

                dgvHistory.Rows.Insert(0,
                    FormatTime(entry.RaisedTime),
                    FormatTime(entry.ClearedTime),
                    FormatDuration(entry.Duration),
                    LocalizationService.Instance.TranslateSeverity(entry.Severity),
                    entry.TagName,
                    entry.AlarmName,
                    entry.Message,
                    LocalizationService.Instance.TranslateAlarmHistoryState(entry.State),
                    FormatAcknowledged(acknowledgement),
                    acknowledgement.AcknowledgedBy,
                    FormatTime(acknowledgement.AcknowledgedTime))

                rowIndex = 0

            Else

                rowIndex = dgvHistory.Rows.Add(
                    FormatTime(entry.RaisedTime),
                    FormatTime(entry.ClearedTime),
                    FormatDuration(entry.Duration),
                    LocalizationService.Instance.TranslateSeverity(entry.Severity),
                    entry.TagName,
                    entry.AlarmName,
                    entry.Message,
                    LocalizationService.Instance.TranslateAlarmHistoryState(entry.State),
                    FormatAcknowledged(acknowledgement),
                    acknowledgement.AcknowledgedBy,
                    FormatTime(acknowledgement.AcknowledgedTime))

            End If

            Dim row As DataGridViewRow = dgvHistory.Rows(rowIndex)
            row.Tag = entry

            _rowsByEntry(entry) = row

            ApplyRowColor(row, entry.State)
            ApplySeverityColor(row, entry.Severity)
            ApplySearchHighlight(row)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm history row add failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' Softer, more professional tint than the original flat
    ' LightPink/LightGreen fill - matches AlarmControl's own Active/
    ' Cleared row treatment for the same live alarm state, so the two
    ' pages read consistently.
    Private Sub ApplyRowColor(row As DataGridViewRow, state As AlarmHistoryState)

        Select Case state

            Case AlarmHistoryState.Active
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 241)
                row.Cells(colState.Index).Style.ForeColor = Color.Firebrick
                row.Cells(colState.Index).Style.Font = New Font(dgvHistory.Font, FontStyle.Bold)

            Case AlarmHistoryState.Cleared
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 250, 242)
                row.Cells(colState.Index).Style.ForeColor = Color.SeaGreen
                row.Cells(colState.Index).Style.Font = New Font(dgvHistory.Font, FontStyle.Regular)

        End Select

    End Sub

    ' Colors the Severity cell from the entry's own AlarmSeverity (never
    ' the already-localized display string), so this stays correct
    ' regardless of the active UI language.
    Private Sub ApplySeverityColor(row As DataGridViewRow, severity As AlarmSeverity)

        Dim color As Color

        Select Case severity

            Case AlarmSeverity.Error
                color = Color.Firebrick

            Case AlarmSeverity.Warning
                color = Color.FromArgb(230, 126, 34)

            Case Else
                color = Color.RoyalBlue

        End Select

        row.Cells(colSeverity.Index).Style.ForeColor = color
        row.Cells(colSeverity.Index).Style.Font = New Font(dgvHistory.Font, FontStyle.Bold)

    End Sub

    ' "Highlight matching rows" - every row ever added to this grid while a
    ' search is active is, by construction, already a match (RefreshGrid()/
    ' BelongsInCurrentView() only ever let matches reach AddHistoryRow), so
    ' marking it Bold whenever a search is active is a correct, cheap
    ' per-row signal without needing to re-check AlarmSearchService here.
    ' Never touches BackColor, so the Active/Cleared color coding from
    ' ApplyRowColor stays meaningful alongside it. Text itself, and
    ' therefore Alarm History, is never modified.
    Private Sub ApplySearchHighlight(row As DataGridViewRow)

        row.DefaultCellStyle.Font = If(_searchService.IsSearchActive, New Font(dgvHistory.Font, FontStyle.Bold), Nothing)

    End Sub

    Private Function FormatTime(time As DateTime?) As String

        Return If(time.HasValue, time.Value.ToString("yyyy-MM-dd HH:mm:ss"), "--")

    End Function

    Private Function FormatDuration(duration As TimeSpan?) As String

        Return If(duration.HasValue, duration.Value.ToString("hh\:mm\:ss"), "--")

    End Function

    ' "Display Yes or No."
    Private Function FormatAcknowledged(acknowledgement As AlarmAcknowledgementInfo) As String

        Return If(acknowledgement.Acknowledged = AlarmAcknowledgementState.Acknowledged, LocalizationService.Instance.Translate(StringKeys.BoolYes), LocalizationService.Instance.Translate(StringKeys.BoolNo))

    End Function

    ' Updates only the one row this acknowledgement belongs to - resolves
    ' the event's AlarmId back to its AlarmHistoryEntry via
    ' AlarmHistoryService.GetById() (O(1)), then reuses the same
    ' _rowsByEntry O(1) lookup Sprint 18.1 already maintains. "When an alarm
    ' is cleared, its acknowledgement information must remain available
    ' inside Alarm History" holds automatically here - this row is never
    ' removed when the alarm clears (only EntryUpdated's own in-place
    ' update touches its State/ClearedTime/Duration cells), so whatever
    ' this handler already wrote into the Acknowledged cells stays exactly
    ' as it was.
    Private Sub AcknowledgementService_AcknowledgementChanged(info As AlarmAcknowledgementInfo)

        If InvokeRequired Then
            Invoke(Sub() AcknowledgementService_AcknowledgementChanged(info))
            Return
        End If

        Dim entry As AlarmHistoryEntry = _alarmHistoryService.GetById(info.AlarmId)

        If entry Is Nothing Then
            Return
        End If

        Dim row As DataGridViewRow = Nothing

        If Not _rowsByEntry.TryGetValue(entry, row) Then
            Return
        End If

        row.Cells(colAcknowledged.Index).Value = FormatAcknowledged(info)
        row.Cells(colAcknowledgedBy.Index).Value = info.AcknowledgedBy
        row.Cells(colAcknowledgedTime.Index).Value = FormatTime(info.AcknowledgedTime)

    End Sub

    ' Removes only AlarmHistoryService's stored records (and this grid's own
    ' display of them) - never touches AlarmService's active alarms or
    ' AlarmControl, matching "It must never affect AlarmService or Active
    ' Alarms."
    Private Sub btnClearHistory_Click(sender As Object, e As EventArgs) Handles btnClearHistory.Click

        If _alarmHistoryService.Count() = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmHistNoHistoryToClear))
            Return

        End If

        Dim confirm As DialogResult = MessageBox.Show(
            LocalizationService.Instance.Translate(StringKeys.AlmHistClearHistoryWarning) & vbCrLf & vbCrLf &
            LocalizationService.Instance.Translate(StringKeys.AlmHistClearHistoryContinue),
            LocalizationService.Instance.Translate(StringKeys.AlmHistClearHistoryTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then
            Return
        End If

        Try

            _alarmHistoryService.ClearHistory()

            dgvHistory.Rows.Clear()
            _rowsByEntry.Clear()

            RefreshKpiBar()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm History clear failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 18.4: Alarm Details
    ' --------------------------------------------------------------

    Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click

        If dgvHistory.CurrentRow Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmHistSelectRow))
            Return

        End If

        OpenDetails(dgvHistory.CurrentRow)

    End Sub

    ' "Double-clicking an Alarm History row... opens AlarmDetailsForm."
    ' CellDoubleClick's own RowIndex/ColumnIndex are ignored beyond the
    ' RowIndex >= 0 guard (a double-click on the column header has
    ' RowIndex = -1) - any cell in the row opens the same details.
    Private Sub dgvHistory_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellDoubleClick

        If e.RowIndex < 0 Then
            Return
        End If

        OpenDetails(dgvHistory.Rows(e.RowIndex))

    End Sub

    ' Reads the AlarmHistoryEntry already stored in row.Tag (set once, back
    ' in AddHistoryRow) and hands it straight to
    ' AlarmDetailsService.BuildDetails() - "Load only the selected alarm,"
    ' never AlarmHistoryService.GetHistory() or GetById() again, since this
    ' control already holds the exact entry object.
    Private Sub OpenDetails(row As DataGridViewRow)

        Try

            Dim entry As AlarmHistoryEntry = TryCast(row.Tag, AlarmHistoryEntry)

            If entry Is Nothing Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmHistDetailsUnavailableRow))
                Return

            End If

            Dim details As AlarmDetails = _detailsService.BuildDetails(entry)

            If details Is Nothing Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmHistDetailsCouldNotBeBuilt))
                Return

            End If

            Using detailsForm As New AlarmDetailsForm(details)
                detailsForm.ShowDialog(Me)
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm details open failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 19.3: Alarm Export
    ' --------------------------------------------------------------

    ' Shows a SaveFileDialog defaulting to "AlarmHistory_yyyyMMdd_HHmm.csv",
    ' then hands the chosen path straight to AlarmExportService.ExportCsv()
    ' - this handler never builds CSV text or opens a file stream itself.
    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "CSV Files (*.csv)|*.csv"
                dialog.FileName = $"AlarmHistory_{DateTime.Now:yyyyMMdd_HHmm}.csv"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Dim result As AlarmExportResult = _exportService.ExportCsv(dialog.FileName)

                ShowExportResult(result)

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"CSV export dialog failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    Private Sub btnExportPdf_Click(sender As Object, e As EventArgs) Handles btnExportPdf.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "PDF Files (*.pdf)|*.pdf"
                dialog.FileName = $"AlarmHistory_{DateTime.Now:yyyyMMdd_HHmm}.pdf"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Dim result As AlarmExportResult = _exportService.ExportPdf(dialog.FileName)

                ShowExportResult(result)

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"PDF export dialog failed: {ex.Message}", "AlarmHistoryControl")

        End Try

    End Sub

    ' One shared result MessageBox for both export types.
    Private Sub ShowExportResult(result As AlarmExportResult)

        If result.Success Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgExportedRecordsFormat), result.ExportedRecords) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), result.FilePath),
                LocalizationService.Instance.Translate(StringKeys.AlmHistExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                LocalizationService.Instance.Translate(StringKeys.AlmHistExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    ' Sprint 24.2B: populates a ComboBox entirely from resource keys, in
    ' the CURRENT active language, and tags it with the same key array so
    ' LocalizationService.ApplyToControl can re-populate it (preserving
    ' SelectedIndex) on a later language change. Only ever used for combos
    ' whose selection is read back via SelectedIndex, never SelectedItem
    ' text - see the remarks on ApplyToControl's ComboBox branch.
    Private Shared Sub PopulateLocalizedCombo(combo As ComboBox, itemKeys As String())

        combo.Items.Clear()

        For Each itemKey As String In itemKeys
            combo.Items.Add(LocalizationService.Instance.Translate(itemKey))
        Next

        combo.Tag = itemKeys
        combo.SelectedIndex = 0

    End Sub

End Class
