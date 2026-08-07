Imports System.Diagnostics

' Sprint 20.1: pure visualization of LogViewerService's own state - this
' class never subscribes to LoggingService directly and never decides
' whether a log "counts" as displayable; it only renders LogEntry objects
' LogViewerService hands it, once at construction (GetLogs()) and
' incrementally afterward (LogAppended/LogsFlushed).
'
' LoggingService.LogGenerated (and therefore LogViewerService.LogAppended/
' LogsFlushed) can fire from a background thread - PLCRecoveryManager
' reconnects from its own Task.Run, for one example already established
' elsewhere in this app - so every handler below marshals via
' InvokeRequired/BeginInvoke before touching dgvLogViewer.
'
' Sprint 20.2: extended with a filter toolbar (Level/Source/Time Range)
' backed by LogFilterService. This class never filters anything itself -
' it only builds a LogFilter from the toolbar's current selections, hands
' it to LogFilterService, and renders whatever GetFilteredLogs() returns.
' Live LogAppended/LogsFlushed events now also consult LogFilterService.
' MatchesCurrentFilter() so the grid never shows a row that would not
' appear in a fresh filtered result - "New incoming log entries must
' automatically appear only if they satisfy the active filter."
'
' Sprint 20.3: extended with a live Search toolbar (text/field/case
' sensitivity) backed by LogSearchService, which itself always searches
' through LogFilterService.GetFilteredLogs() - "Filtering -> Searching ->
' Display." RefreshGrid() is the single method that renders the grid from
' LogSearchService.Search()/ClearSearch()'s own return value, so Apply/
' Clear Filter and every search-toolbar change all funnel through the same
' rendering path. BelongsInCurrentView() combines both LogFilterService
' and LogSearchService's per-entry checks for the live LogAppended/
' LogsFlushed handlers.
'
' Sprint 20.4: Open Log Folder / Current Log File toolbar controls, backed
' by LogFileService. This class never writes or manages log files itself -
' it only asks LogFileService for GetCurrentLogFile()'s display name and
' opens LogFileService.LogFolder in Explorer.
'
' Sprint 20.5: Export CSV/TXT/PDF toolbar buttons - all three only ever
' show a SaveFileDialog and hand the chosen path to LogExportService,
' which itself pulls "currently visible" data via LogSearchService.
' GetCurrentResults() rather than this control gathering its own grid rows
' - so exporting is correct regardless of how it's implemented here, and
' this class never builds CSV/TXT/PDF content itself.
Public Class LogViewerControl

    Private ReadOnly _logViewerService As LogViewerService
    Private ReadOnly _filterService As LogFilterService
    Private ReadOnly _searchService As LogSearchService
    Private ReadOnly _fileService As LogFileService
    Private ReadOnly _exportService As LogExportService

    ' Guards cboTimeRange_SelectedIndexChanged/cboSource from re-entering
    ' during programmatic resets (Clear Filter).
    Private _suppressFilterEvent As Boolean = False

    ' Guards the search toolbar's own programmatic resets (Clear Search)
    ' from re-triggering txtSearch_TextChanged/cboSearchField_SelectedIndexChanged.
    Private _suppressSearchEvent As Boolean = False

    Public Sub New(logViewerService As LogViewerService, filterService As LogFilterService, searchService As LogSearchService, fileService As LogFileService, exportService As LogExportService)

        InitializeComponent()

        _logViewerService = logViewerService
        _filterService = filterService
        _searchService = searchService
        _fileService = fileService
        _exportService = exportService

        InitializeGrid()
        InitializeFilterToolbar()
        InitializeSearchToolbar()
        RefreshGrid()
        UpdateCurrentLogFileDisplay(_fileService.GetCurrentLogFile())

        AddHandler _logViewerService.LogAppended, AddressOf LogViewerService_LogAppended
        AddHandler _logViewerService.LogsFlushed, AddressOf LogViewerService_LogsFlushed
        AddHandler _fileService.DailyLogSwitched, AddressOf FileService_DailyLogSwitched

        AddHandler Me.VisibleChanged, AddressOf LogViewerControl_VisibleChanged

    End Sub

    Private Sub LogViewerControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Log Viewer opened.", "LogViewerControl")
        End If

    End Sub

    Private Sub InitializeGrid()

        dgvLogViewer.AutoGenerateColumns = False
        dgvLogViewer.AllowUserToAddRows = False
        dgvLogViewer.AllowUserToDeleteRows = False
        dgvLogViewer.ReadOnly = True
        dgvLogViewer.MultiSelect = False
        dgvLogViewer.SelectionMode = DataGridViewSelectionMode.FullRowSelect

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 20.2: Log Filtering
    ' --------------------------------------------------------------

    Private Sub InitializeFilterToolbar()

        Try

            _suppressFilterEvent = True

            ' cboSource mixes one static caption ("All Sources") with live
            ' log source names - those are application/component names,
            ' not UI chrome, so this combo deliberately stays outside the
            ' key-array Tag mechanism used below for the other filters.
            cboSource.Items.Clear()
            cboSource.Items.Add("All Sources")

            For Each source As String In DistinctSources()
                cboSource.Items.Add(source)
            Next

            cboSource.SelectedIndex = 0

            PopulateLocalizedCombo(cboTimeRange, {StringKeys.LogViewTimeAllTime, StringKeys.LogViewTimeLastMinute, StringKeys.LogViewTimeLast5Minutes, StringKeys.LogViewTimeLastHour, StringKeys.LogViewTimeToday, StringKeys.LogViewTimeCustomRange})

            dtpStartTime.Enabled = False
            dtpEndTime.Enabled = False

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log filter toolbar initialization failed: {ex.Message}", "LogViewerControl")

        Finally

            _suppressFilterEvent = False

        End Try

    End Sub

    ' "The source list should be populated dynamically from the available
    ' log entries" - scans whatever LogViewerService currently holds,
    ' never a fixed hard-coded list of the seven example sources named in
    ' the spec.
    Private Function DistinctSources() As IReadOnlyList(Of String)

        Dim seen As New HashSet(Of String)
        Dim result As New List(Of String)

        For Each entry As LogEntry In _logViewerService.GetLogs()

            If String.IsNullOrWhiteSpace(entry.Source) Then
                Continue For
            End If

            If seen.Add(entry.Source) Then
                result.Add(entry.Source)
            End If

        Next

        result.Sort(StringComparer.OrdinalIgnoreCase)

        Return result

    End Function

    ' Adds a newly-seen Source to cboSource on the fly, if it isn't already
    ' there - keeps the dynamically-populated list growing as new sources
    ' start logging, without ever rebuilding the whole ComboBox.
    Private Sub AddSourceIfNew(source As String)

        If String.IsNullOrWhiteSpace(source) Then
            Return
        End If

        For Each item As Object In cboSource.Items

            If String.Equals(CStr(item), source, StringComparison.OrdinalIgnoreCase) Then
                Return
            End If

        Next

        cboSource.Items.Add(source)

    End Sub

    Private Sub cboTimeRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTimeRange.SelectedIndexChanged

        If _suppressFilterEvent Then
            Return
        End If

        Dim isCustom As Boolean = (cboTimeRange.SelectedIndex = 5)

        dtpStartTime.Enabled = isCustom
        dtpEndTime.Enabled = isCustom

        Dim now As DateTime = DateTime.Now

        Select Case cboTimeRange.SelectedIndex

            Case 1 ' Last Minute
                dtpStartTime.Value = now.AddMinutes(-1)
                dtpEndTime.Value = now

            Case 2 ' Last 5 Minutes
                dtpStartTime.Value = now.AddMinutes(-5)
                dtpEndTime.Value = now

            Case 3 ' Last Hour
                dtpStartTime.Value = now.AddHours(-1)
                dtpEndTime.Value = now

            Case 4 ' Today
                dtpStartTime.Value = DateTime.Today
                dtpEndTime.Value = now

        End Select

    End Sub

    ' Builds one LogFilter from every currently selected toolbar control
    ' and applies it.
    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click

        Try

            Dim filter As New LogFilter With {
                .ShowInformation = chkShowInfo.Checked,
                .ShowWarning = chkShowWarning.Checked,
                .ShowError = chkShowError.Checked,
                .ShowCritical = chkShowCritical.Checked,
                .ShowDebug = chkShowDebug.Checked,
                .Source = GetSelectedSource()
            }

            ' "All Time" (index 0) leaves both bounds Nothing - no time
            ' constraint at all.
            If cboTimeRange.SelectedIndex <> 0 Then
                filter.StartTime = dtpStartTime.Value
                filter.EndTime = dtpEndTime.Value
            End If

            _filterService.ApplyFilter(filter)

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Apply filter failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click

        Try

            _suppressFilterEvent = True

            chkShowInfo.Checked = True
            chkShowWarning.Checked = True
            chkShowError.Checked = True
            chkShowCritical.Checked = True
            chkShowDebug.Checked = True
            cboSource.SelectedIndex = 0
            cboTimeRange.SelectedIndex = 0
            dtpStartTime.Enabled = False
            dtpEndTime.Enabled = False

            _filterService.ClearFilter()

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Clear filter failed: {ex.Message}", "LogViewerControl")

        Finally

            _suppressFilterEvent = False

        End Try

    End Sub

    Private Function GetSelectedSource() As String

        If cboSource.SelectedIndex <= 0 Then
            Return Nothing
        End If

        Return CStr(cboSource.SelectedItem)

    End Function

    ' --------------------------------------------------------------
    ' Sprint 20.3: Log Search
    ' --------------------------------------------------------------

    Private Sub InitializeSearchToolbar()

        Try

            _suppressSearchEvent = True

            PopulateLocalizedCombo(cboSearchField, {StringKeys.LogViewSearchAllFields, StringKeys.LogViewSearchMessage, StringKeys.LogViewSearchSource, StringKeys.LogViewSearchLevel})

            chkCaseSensitive.Checked = False
            txtSearch.Clear()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Search toolbar initialization failed: {ex.Message}", "LogViewerControl")

        Finally

            _suppressSearchEvent = False

        End Try

    End Sub

    ' "Searching starts automatically while the user types. No Search
    ' button."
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
    ' LogSearchService.ClearSearch() below, so this only resets the UI.
    Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click

        Try

            _suppressSearchEvent = True

            txtSearch.Clear()
            cboSearchField.SelectedIndex = 0
            chkCaseSensitive.Checked = False

            RefreshGrid()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Clear search failed: {ex.Message}", "LogViewerControl")

        Finally

            _suppressSearchEvent = False

        End Try

    End Sub

    Private Function GetSelectedSearchField() As LogSearchField

        Select Case cboSearchField.SelectedIndex
            Case 1
                Return LogSearchField.Message
            Case 2
                Return LogSearchField.Source
            Case 3
                Return LogSearchField.Level
            Case Else
                Return LogSearchField.All
        End Select

    End Function

    ' Reuses the existing DataGridView instance and existing row-rendering
    ' code (AddLogRow) - never recreated. The single method every filter
    ' change AND every search-toolbar change funnels through: reads the
    ' search toolbar's current state (an empty box is treated as
    ' LogSearchService.ClearSearch(), never a criteria object with empty
    ' text, so IsSearchActive stays accurate for highlighting), and renders
    ' exactly what LogSearchService returns - which itself always starts
    ' from LogFilterService.GetFilteredLogs() - "Search is always applied
    ' to the currently filtered logs." Both are already oldest-first, and
    ' adding in that order preserves "Newest Last" without any extra
    ' sorting step.
    Private Sub RefreshGrid()

        Try

            Dim entries As IReadOnlyList(Of LogEntry)

            If String.IsNullOrEmpty(txtSearch.Text) Then

                entries = _searchService.ClearSearch()

            Else

                Dim criteria As New LogSearchCriteria With {
                    .SearchText = txtSearch.Text,
                    .CaseSensitive = chkCaseSensitive.Checked,
                    .SearchField = GetSelectedSearchField()
                }

                entries = _searchService.Search(criteria)

            End If

            dgvLogViewer.Rows.Clear()

            For Each entry As LogEntry In entries
                AddLogRow(entry)
            Next

            ApplyAutoScroll()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log Viewer grid refresh failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' Whether entry currently belongs in the displayed view - both the
    ' active Filter AND (if a search is active) the active Search must
    ' agree, used by the live LogAppended/LogsFlushed handlers below.
    Private Function BelongsInCurrentView(entry As LogEntry) As Boolean

        If Not _filterService.MatchesCurrentFilter(entry) Then
            Return False
        End If

        Return _searchService.HighlightMatches(entry)

    End Function

    Private Sub LogViewerService_LogAppended(entry As LogEntry)

        If InvokeRequired Then
            BeginInvoke(Sub() LogViewerService_LogAppended(entry))
            Return
        End If

        Try

            If entry IsNot Nothing Then
                AddSourceIfNew(entry.Source)
            End If

            ' A filter and/or search is active and this new log doesn't
            ' match (e.g. Level unchecked, or the search text isn't found
            ' in it) - still recorded in LogViewerService, just not shown
            ' in the current view.
            If Not BelongsInCurrentView(entry) Then
                Return
            End If

            AddLogRow(entry)
            ApplyAutoScroll()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log Viewer update failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' "When Resume is pressed, all queued logs appear immediately" - added
    ' as one batch (SuspendLayout/ResumeLayout around the loop) rather than
    ' one grid redraw per queued entry. Each queued entry is still checked
    ' against the active filter and search individually, exactly like a
    ' live LogAppended would be.
    Private Sub LogViewerService_LogsFlushed(entries As IReadOnlyList(Of LogEntry))

        If InvokeRequired Then
            BeginInvoke(Sub() LogViewerService_LogsFlushed(entries))
            Return
        End If

        Try

            dgvLogViewer.SuspendLayout()

            Try

                For Each entry As LogEntry In entries

                    If entry IsNot Nothing Then
                        AddSourceIfNew(entry.Source)
                    End If

                    If BelongsInCurrentView(entry) Then
                        AddLogRow(entry)
                    End If

                Next

            Finally

                dgvLogViewer.ResumeLayout()

            End Try

            ApplyAutoScroll()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log Viewer flush failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' Adds exactly one new grid row for entry - never rebuilds or re-sorts
    ' any other row already on screen ("Append only the newest row. Never
    ' recreate the DataGridView.").
    Private Sub AddLogRow(entry As LogEntry)

        Try

            If entry Is Nothing Then
                Return
            End If

            Dim rowIndex As Integer = dgvLogViewer.Rows.Add(
                entry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                entry.Severity.ToString(),
                entry.Source,
                entry.Message,
                entry.ThreadId.ToString())

            ApplyRowColor(dgvLogViewer.Rows(rowIndex), entry.Severity)
            ApplySearchHighlight(dgvLogViewer.Rows(rowIndex))

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log row add failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' "Highlight matching rows" - every row ever added to this grid while a
    ' search is active is, by construction, already a match (RefreshGrid()/
    ' BelongsInCurrentView() only ever let matches reach AddLogRow), so
    ' marking it Bold whenever a search is active is a correct, cheap
    ' per-row signal without needing to re-check LogSearchService here.
    ' Never touches ForeColor, so ApplyRowColor's own Level coloring stays
    ' meaningful alongside it. Log data itself is never modified.
    Private Sub ApplySearchHighlight(row As DataGridViewRow)

        row.DefaultCellStyle.Font = If(_searchService.IsSearchActive, New Font(dgvLogViewer.Font, FontStyle.Bold), Nothing)

    End Sub

    ' "Information: Default, Warning: Orange, Error: Red, Critical: Dark
    ' Red, Debug: Gray." An unrecognized level (e.g. Trace, or any future
    ' addition to LogLevel) is left at the grid's own default color rather
    ' than crashing - "Unknown level."
    Private Sub ApplyRowColor(row As DataGridViewRow, level As LogLevel)

        Select Case level

            Case LogLevel.Warning
                row.DefaultCellStyle.ForeColor = Color.Orange

            Case LogLevel.Error
                row.DefaultCellStyle.ForeColor = Color.Red

            Case LogLevel.Critical
                row.DefaultCellStyle.ForeColor = Color.DarkRed

            Case LogLevel.Debug
                row.DefaultCellStyle.ForeColor = Color.Gray

        End Select

    End Sub

    ' "When enabled, automatically scroll to the newest log. When
    ' disabled, keep the current scroll position." Newest is always the
    ' last row (Rows.Add only ever appends), so this always scrolls to the
    ' bottom, never re-sorts anything.
    Private Sub ApplyAutoScroll()

        Try

            If chkAutoScroll.Checked AndAlso dgvLogViewer.Rows.Count > 0 Then
                dgvLogViewer.FirstDisplayedScrollingRowIndex = dgvLogViewer.Rows.Count - 1
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Auto Scroll failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    Private Sub chkAutoScroll_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoScroll.CheckedChanged

        ApplyAutoScroll()

    End Sub

    Private Sub btnPause_Click(sender As Object, e As EventArgs) Handles btnPause.Click

        _logViewerService.Pause()

        btnPause.Enabled = False
        btnResume.Enabled = True

    End Sub

    Private Sub btnResume_Click(sender As Object, e As EventArgs) Handles btnResume.Click

        _logViewerService.[Resume]()

        btnResume.Enabled = False
        btnPause.Enabled = True

    End Sub

    ' "Clear removes only the viewer contents. Never delete logs from
    ' LoggingService" - ClearViewer() itself never touches LoggingService;
    ' this handler only additionally clears the grid's own rows to match.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        Try

            _logViewerService.ClearViewer()
            dgvLogViewer.Rows.Clear()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log Viewer clear failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 20.4: Daily Log Files
    ' --------------------------------------------------------------

    ' "Open the application's Logs directory using Windows Explorer."
    Private Sub btnOpenLogFolder_Click(sender As Object, e As EventArgs) Handles btnOpenLogFolder.Click

        Try

            If Not IO.Directory.Exists(_fileService.LogFolder) Then
                IO.Directory.CreateDirectory(_fileService.LogFolder)
            End If

            Process.Start(New ProcessStartInfo(_fileService.LogFolder) With {.UseShellExecute = True})

            LoggingService.Instance.LogInfo($"Log file opened: {_fileService.LogFolder}.", "LogViewerControl")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Open Log Folder failed: {ex.Message}", "LogViewerControl")

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.LogViewFolderOpenFailed))

        End Try

    End Sub

    ' Raised by LogFileService only when the calendar day actually changes
    ' - keeps "Current Log File" accurate live, without polling.
    Private Sub FileService_DailyLogSwitched(fileInfo As LogFileInfo)

        If InvokeRequired Then
            BeginInvoke(Sub() FileService_DailyLogSwitched(fileInfo))
            Return
        End If

        UpdateCurrentLogFileDisplay(fileInfo)

    End Sub

    Private Sub UpdateCurrentLogFileDisplay(fileInfo As LogFileInfo)

        Try

            lblCurrentLogFileValue.Text = If(fileInfo IsNot Nothing, fileInfo.FileName, "--")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Current Log File display update failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 20.5: Log Export
    ' --------------------------------------------------------------

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "CSV Files (*.csv)|*.csv"
                dialog.FileName = $"Logs_{DateTime.Now:yyyyMMdd_HHmm}.csv"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                ShowExportResult(_exportService.ExportCsv(dialog.FileName))

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"CSV export dialog failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    Private Sub btnExportTxt_Click(sender As Object, e As EventArgs) Handles btnExportTxt.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "Text Files (*.txt)|*.txt"
                dialog.FileName = $"Logs_{DateTime.Now:yyyyMMdd_HHmm}.txt"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                ShowExportResult(_exportService.ExportTxt(dialog.FileName))

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"TXT export dialog failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    Private Sub btnExportPdf_Click(sender As Object, e As EventArgs) Handles btnExportPdf.Click

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "PDF Files (*.pdf)|*.pdf"
                dialog.FileName = $"Logs_{DateTime.Now:yyyyMMdd_HHmm}.pdf"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                ShowExportResult(_exportService.ExportPdf(dialog.FileName))

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"PDF export dialog failed: {ex.Message}", "LogViewerControl")

        End Try

    End Sub

    ' One shared result MessageBox for all three export types.
    Private Sub ShowExportResult(result As LogExportResult)

        If result.Success Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.LogViewExportedEntriesFormat), result.ExportedEntries) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), result.FilePath),
                LocalizationService.Instance.Translate(StringKeys.LogViewExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                LocalizationService.Instance.Translate(StringKeys.LogViewExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    ' Sprint 24.2B: see AlarmHistoryControl's identical helper for the full
    ' rationale - populates a ComboBox from resource keys in the current
    ' language and tags it for later re-population on a language change.
    Private Shared Sub PopulateLocalizedCombo(combo As ComboBox, itemKeys As String())

        combo.Items.Clear()

        For Each itemKey As String In itemKeys
            combo.Items.Add(LocalizationService.Instance.Translate(itemKey))
        Next

        combo.Tag = itemKeys
        combo.SelectedIndex = 0

    End Sub

End Class
