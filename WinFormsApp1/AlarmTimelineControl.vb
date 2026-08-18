' Sprint 18.5: pure visualization of AlarmTimelineService's own timeline -
' this class never generates a Raised/Cleared event, never sorts by
' anything other than reversing an already-sorted list for "Newest First,"
' and never touches AlarmHistoryService directly. Double-clicking a row
' opens AlarmDetailsForm (Sprint 18.4) via AlarmDetailsService.GetDetails()
' - the same read-only, enrich-on-demand path AlarmHistoryControl already
' uses, just resolved by AlarmId instead of an already-held
' AlarmHistoryEntry, since a timeline row only ever carries the lightweight
' AlarmTimelineEntry snapshot.
'
' Every AlarmTimelineEntry is immutable once created (unlike
' AlarmHistoryEntry, which transitions Active -> Cleared in place), so this
' control only ever adds rows - never updates or removes one.
Public Class AlarmTimelineControl

    Private ReadOnly _timelineService As AlarmTimelineService
    Private ReadOnly _detailsService As AlarmDetailsService

    ' Default "Oldest First," per spec - toggled by btnToggleSort.
    Private _sortNewestFirst As Boolean = False

    ' Prevents the same alarm occurrence from ever appearing twice in
    ' cboAlarmSelector, whether seeded at construction or added later by a
    ' live Raised event.
    Private ReadOnly _knownSelectorAlarmIds As New HashSet(Of Guid)

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - Total/Raised/Cleared come from a full
    ' AlarmTimelineService.GetTimeline() scan, Displayed is just the grid's
    ' own current row count, matching the same pattern AlarmHistoryControl's
    ' KPI bar already uses.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(timelineService As AlarmTimelineService, detailsService As AlarmDetailsService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _timelineService = timelineService
        _detailsService = detailsService

        InitializeGrid()
        BuildKpiBar()
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        ' "Generate the timeline only once" - a no-op if some earlier page
        ' visit (or another control sharing this service) already built it.
        _timelineService.BuildTimeline()

        PopulateAlarmSelector()
        RefreshGrid()

        AddHandler _timelineService.TimelineEventAdded, AddressOf TimelineService_TimelineEventAdded
        AddHandler Me.VisibleChanged, AddressOf AlarmTimelineControl_VisibleChanged

    End Sub

    ' btnToggleSort sits on its own colored background now (see
    ' AlarmTimelineControl.Designer.vb) - same fix every other colored-
    ' button page this session uses - so its icon is requested with an
    ' explicit white TintColor instead of IconService's default theme-
    ' foreground color, which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnToggleSort, IconType.ActionFilter, options)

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

        AddKpiTile(table, 0, "AlmTimeKpiTotal", "Total Events", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "AlmTimeKpiRaised", "Raised", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 2, "AlmTimeKpiCleared", "Cleared", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 3, "AlmTimeKpiDisplayed", "Displayed", Color.RoyalBlue, Color.FromArgb(235, 242, 255))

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

        Dim allEvents As IReadOnlyList(Of AlarmTimelineEntry) = _timelineService.GetTimeline()

        Dim raisedCount As Integer = 0
        Dim clearedCount As Integer = 0

        For Each timelineEntry As AlarmTimelineEntry In allEvents

            If timelineEntry.EventType = AlarmEventType.Raised Then
                raisedCount += 1
            ElseIf timelineEntry.EventType = AlarmEventType.Cleared Then
                clearedCount += 1
            End If

        Next

        SetKpiValue("Total Events", allEvents.Count.ToString())
        SetKpiValue("Raised", raisedCount.ToString())
        SetKpiValue("Cleared", clearedCount.ToString())
        SetKpiValue("Displayed", dgvTimeline.Rows.Count.ToString())

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub AlarmTimelineControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Alarm Timeline opened.", "AlarmTimelineControl")
        End If

    End Sub

    Private Sub InitializeGrid()

        dgvTimeline.AutoGenerateColumns = False
        dgvTimeline.AllowUserToAddRows = False
        dgvTimeline.AllowUserToDeleteRows = False
        dgvTimeline.ReadOnly = True
        dgvTimeline.MultiSelect = False
        dgvTimeline.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Professional/color polish pass: same modern grid styling already
        ' applied to every other redesigned grid this session - header
        ' color/font, taller rows, softer selection/grid-line colors. No
        ' column or data-binding behavior changes.
        dgvTimeline.EnableHeadersVisualStyles = False
        dgvTimeline.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvTimeline.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvTimeline.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvTimeline.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvTimeline.ColumnHeadersHeight = 36
        dgvTimeline.RowTemplate.Height = 32
        dgvTimeline.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvTimeline.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvTimeline.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvTimeline.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvTimeline.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Sub dgvTimeline_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTimeline.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvTimeline.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvTimeline_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTimeline.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvTimeline.Rows.Count Then

            Dim timelineEntry As AlarmTimelineEntry = TryCast(dgvTimeline.Rows(e.RowIndex).Tag, AlarmTimelineEntry)

            If timelineEntry IsNot Nothing Then
                ApplyRowColor(dgvTimeline.Rows(e.RowIndex), timelineEntry.EventType)
            End If

        End If

    End Sub

    ' Seeds cboAlarmSelector from every distinct alarm occurrence already in
    ' the timeline - only the Raised event of each AlarmId is used, so each
    ' occurrence contributes exactly one selector entry regardless of
    ' whether it has cleared yet.
    Private Sub PopulateAlarmSelector()

        Try

            cboAlarmSelector.Items.Clear()
            _knownSelectorAlarmIds.Clear()

            For Each timelineEntry As AlarmTimelineEntry In _timelineService.GetTimeline()

                If timelineEntry.EventType = AlarmEventType.Raised Then
                    AddSelectorItemIfNew(timelineEntry)
                End If

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm selector population failed: {ex.Message}", "AlarmTimelineControl")

        End Try

    End Sub

    Private Sub AddSelectorItemIfNew(timelineEntry As AlarmTimelineEntry)

        If _knownSelectorAlarmIds.Contains(timelineEntry.AlarmId) Then
            Return
        End If

        _knownSelectorAlarmIds.Add(timelineEntry.AlarmId)

        cboAlarmSelector.Items.Add(New AlarmSelectorItem With {
            .AlarmId = timelineEntry.AlarmId,
            .Display = $"{timelineEntry.Timestamp:HH:mm:ss} - {timelineEntry.TagName}"
        })

    End Sub

    Private Sub rbAllAlarms_CheckedChanged(sender As Object, e As EventArgs) Handles rbAllAlarms.CheckedChanged

        cboAlarmSelector.Enabled = rbSelectedAlarm.Checked
        RefreshGrid()

    End Sub

    Private Sub rbSelectedAlarm_CheckedChanged(sender As Object, e As EventArgs) Handles rbSelectedAlarm.CheckedChanged

        cboAlarmSelector.Enabled = rbSelectedAlarm.Checked
        RefreshGrid()

    End Sub

    Private Sub cboAlarmSelector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAlarmSelector.SelectedIndexChanged

        If rbSelectedAlarm.Checked Then
            RefreshGrid()
        End If

    End Sub

    Private Sub btnToggleSort_Click(sender As Object, e As EventArgs) Handles btnToggleSort.Click

        _sortNewestFirst = Not _sortNewestFirst

        Dim key As String = If(_sortNewestFirst, StringKeys.AlmTimeSortNewestFirst, StringKeys.AlmTimeSortOldestFirst)
        btnToggleSort.Tag = key
        btnToggleSort.Text = LocalizationService.Instance.Translate(key)

        RefreshGrid()

    End Sub

    ' Reuses the existing DataGridView - never recreated. Pulls either the
    ' full timeline (All Alarms) or just one occurrence's events (Selected
    ' Alarm) from AlarmTimelineService, both already Timestamp-ascending, so
    ' "Newest First" is only ever a Reverse() of an already-sorted copy,
    ' never a second sort.
    Private Sub RefreshGrid()

        ' Setting rbAllAlarms.Checked = True inside InitializeComponent()
        ' fires rbAllAlarms_CheckedChanged - and therefore this method -
        ' before the constructor has assigned _timelineService, which is
        ' the actual, longstanding cause of the "Timeline grid refresh
        ' failed: Object reference not set to an instance of an object."
        ' error logged on every startup. That first, premature call has
        ' nothing to render yet - RefreshGrid() runs again once construction
        ' finishes anyway - so it's simply skipped.
        If _timelineService Is Nothing Then
            Return
        End If

        Try

            dgvTimeline.Rows.Clear()

            Dim events As IReadOnlyList(Of AlarmTimelineEntry)

            If rbSelectedAlarm.Checked Then

                Dim selected As AlarmSelectorItem = TryCast(cboAlarmSelector.SelectedItem, AlarmSelectorItem)

                events = If(selected IsNot Nothing,
                            _timelineService.GetTimelineForAlarm(selected.AlarmId),
                            New List(Of AlarmTimelineEntry)().AsReadOnly())

            Else

                events = _timelineService.GetTimeline()

            End If

            Dim orderedEvents As IReadOnlyList(Of AlarmTimelineEntry) = events

            If _sortNewestFirst Then

                Dim reversed As New List(Of AlarmTimelineEntry)(events)
                reversed.Reverse()
                orderedEvents = reversed

            End If

            For Each timelineEntry As AlarmTimelineEntry In orderedEvents
                AddTimelineRow(timelineEntry, insertAtTop:=False)
            Next

            RefreshKpiBar()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Timeline grid refresh failed: {ex.Message}", "AlarmTimelineControl")

        End Try

    End Sub

    ' A brand-new live event (Sprint 18.5's incremental path, mirroring
    ' AlarmHistoryService.EntryAdded/EntryUpdated -> AlarmHistoryControl).
    ' Always grows the selector list for a new occurrence's Raised event
    ' (regardless of the current view mode), but only touches the grid
    ' itself when the event actually belongs in what's currently displayed.
    Private Sub TimelineService_TimelineEventAdded(timelineEntry As AlarmTimelineEntry)

        If InvokeRequired Then
            Invoke(Sub() TimelineService_TimelineEventAdded(timelineEntry))
            Return
        End If

        Try

            If timelineEntry.EventType = AlarmEventType.Raised Then
                AddSelectorItemIfNew(timelineEntry)
            End If

            Dim belongsInView As Boolean

            If rbSelectedAlarm.Checked Then

                Dim selected As AlarmSelectorItem = TryCast(cboAlarmSelector.SelectedItem, AlarmSelectorItem)
                belongsInView = selected IsNot Nothing AndAlso selected.AlarmId = timelineEntry.AlarmId

            Else

                belongsInView = True

            End If

            If belongsInView Then
                AddTimelineRow(timelineEntry, insertAtTop:=_sortNewestFirst)
            End If

            RefreshKpiBar()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Live timeline update failed: {ex.Message}", "AlarmTimelineControl")

        End Try

    End Sub

    ' Adds exactly one new grid row - never rebuilds or re-sorts any other
    ' row already on screen.
    Private Sub AddTimelineRow(timelineEntry As AlarmTimelineEntry, insertAtTop As Boolean)

        Try

            Dim rowIndex As Integer

            If insertAtTop Then

                dgvTimeline.Rows.Insert(0,
                    timelineEntry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    LocalizationService.Instance.TranslateAlarmEventType(timelineEntry.EventType),
                    LocalizationService.Instance.TranslateSeverity(timelineEntry.Severity),
                    timelineEntry.TagName,
                    timelineEntry.AlarmName,
                    timelineEntry.Description)

                rowIndex = 0

            Else

                rowIndex = dgvTimeline.Rows.Add(
                    timelineEntry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    LocalizationService.Instance.TranslateAlarmEventType(timelineEntry.EventType),
                    LocalizationService.Instance.TranslateSeverity(timelineEntry.Severity),
                    timelineEntry.TagName,
                    timelineEntry.AlarmName,
                    timelineEntry.Description)

            End If

            Dim row As DataGridViewRow = dgvTimeline.Rows(rowIndex)
            row.Tag = timelineEntry

            ApplyRowColor(row, timelineEntry.EventType)
            ApplySeverityColor(row, timelineEntry.Severity)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Timeline row add failed: {ex.Message}", "AlarmTimelineControl")

        End Try

    End Sub

    ' "Raised: Red. Cleared: Green." - the same softer, more professional
    ' tint AlarmHistoryControl already uses for its own Active/Cleared rows
    ' (replacing the original flat LightPink/LightGreen fill), so the two
    ' pages read consistently.
    Private Sub ApplyRowColor(row As DataGridViewRow, eventType As AlarmEventType)

        Select Case eventType

            Case AlarmEventType.Raised
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 241)

            Case AlarmEventType.Cleared
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 250, 242)

        End Select

    End Sub

    ' Reuses the same Severity color mapping AlarmDetailsForm already
    ' applies, on just the Severity cell so it doesn't fight the
    ' Raised/Cleared row background above.
    Private Sub ApplySeverityColor(row As DataGridViewRow, severity As AlarmSeverity)

        Dim severityColor As Color

        Select Case severity
            Case AlarmSeverity.Warning
                severityColor = Color.DarkOrange
            Case AlarmSeverity.Error
                severityColor = Color.Firebrick
            Case Else
                severityColor = Color.DimGray
        End Select

        row.Cells(colSeverity.Index).Style.ForeColor = severityColor
        row.Cells(colSeverity.Index).Style.Font = New Font(dgvTimeline.Font, FontStyle.Bold)

    End Sub

    ' "Double-clicking a Timeline entry opens AlarmDetailsForm."
    Private Sub dgvTimeline_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTimeline.CellDoubleClick

        If e.RowIndex < 0 Then
            Return
        End If

        Dim timelineEntry As AlarmTimelineEntry = TryCast(dgvTimeline.Rows(e.RowIndex).Tag, AlarmTimelineEntry)

        If timelineEntry Is Nothing Then
            Return
        End If

        OpenDetails(timelineEntry.AlarmId)

    End Sub

    ' A timeline row only ever carries the lightweight AlarmTimelineEntry
    ' snapshot, never the original AlarmHistoryEntry - so this goes through
    ' AlarmDetailsService.GetDetails(alarmId), which itself resolves the one
    ' matching entry via AlarmHistoryService.GetById() (O(1), never the
    ' full history).
    Private Sub OpenDetails(alarmId As Guid)

        Try

            Dim details As AlarmDetails = _detailsService.GetDetails(alarmId)

            If details Is Nothing Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgAlarmDetailsUnavailableEvent))
                Return

            End If

            Using detailsForm As New AlarmDetailsForm(details)
                detailsForm.ShowDialog(Me)
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm details open failed: {ex.Message}", "AlarmTimelineControl")

        End Try

    End Sub

    ' Backs cboAlarmSelector - ToString() is what the ComboBox actually
    ' displays (DropDownStyle = DropDownList, no DisplayMember set).
    Private Class AlarmSelectorItem

        Public Property AlarmId As Guid
        Public Property Display As String

        Public Overrides Function ToString() As String
            Return Display
        End Function

    End Class

End Class
