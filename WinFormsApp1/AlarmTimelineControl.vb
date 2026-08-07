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

    Public Sub New(timelineService As AlarmTimelineService, detailsService As AlarmDetailsService)

        InitializeComponent()

        _timelineService = timelineService
        _detailsService = detailsService

        InitializeGrid()

        ' "Generate the timeline only once" - a no-op if some earlier page
        ' visit (or another control sharing this service) already built it.
        _timelineService.BuildTimeline()

        PopulateAlarmSelector()
        RefreshGrid()

        AddHandler _timelineService.TimelineEventAdded, AddressOf TimelineService_TimelineEventAdded
        AddHandler Me.VisibleChanged, AddressOf AlarmTimelineControl_VisibleChanged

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

    ' "Raised: Red. Cleared: Green." - the same two colors
    ' AlarmHistoryControl already uses for Active/Cleared rows, reused here
    ' rather than introducing a second color scheme.
    Private Sub ApplyRowColor(row As DataGridViewRow, eventType As AlarmEventType)

        Select Case eventType

            Case AlarmEventType.Raised
                row.DefaultCellStyle.BackColor = Color.LightPink

            Case AlarmEventType.Cleared
                row.DefaultCellStyle.BackColor = Color.LightGreen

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
