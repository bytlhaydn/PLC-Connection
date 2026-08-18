' Sprint 19.1: extended with Acknowledge / Acknowledge All, backed by
' AlarmAcknowledgementService. Acknowledgement is layered on top of this
' grid's existing rows - AddAlarmRow/MarkRowCleared and their Active/
' Cleared coloring are untouched; only a new "Acknowledged" cell and a
' handler reacting to AlarmAcknowledgementService.AcknowledgementChanged
' are added. Never acknowledges anything itself without going through the
' service, and never calls anything that would clear an alarm from here.
Public Class AlarmControl

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _settingsService As SettingsService
    Private ReadOnly _historyService As AlarmHistoryService
    Private ReadOnly _acknowledgementService As AlarmAcknowledgementService

    Private _lastAlarmTime As DateTime?
    Private _maxAlarmHistory As Integer = 500

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar), keyed the same way DashboardControl/DiagnosticsControl/
    ' PLCMonitorControl already key their own KPI dictionaries - no new
    ' counters, this only surfaces the fields already tracked below.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    ' Sprint 15.4 (Alarm Statistics): running counters updated incrementally
    ' as PlcService_AlarmRaised/PlcService_AlarmCleared already fire - never
    ' derived by rescanning dgvAlarms.Rows, so AlarmStatisticsService reads
    ' these instead of a second alarm-tracking mechanism. AlarmService
    ' itself only ever holds *currently active* alarms (they're removed
    ' entirely once cleared), so history-style totals like these can only
    ' live here, alongside the existing _lastAlarmTime field.
    Private _totalAlarmCount As Integer
    Private _clearedAlarmCount As Integer
    Private _highPriorityCount As Integer
    Private _mediumPriorityCount As Integer
    Private _lowPriorityCount As Integer
    Private _mostRecentAlarm As PLCAlarm

    Public Sub New(plcService As PLCService, settingsService As SettingsService, historyService As AlarmHistoryService, acknowledgementService As AlarmAcknowledgementService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _plcService = plcService
        _settingsService = settingsService
        _historyService = historyService
        _acknowledgementService = acknowledgementService

        InitializeGrid()
        BuildKpiBar()

        ' Sprint 31.3: this page is never disposed (docked/undocked, never
        ' reconstructed - see AlarmControl_VisibleChanged below), so a
        ' permanent ThemeChanged subscription for its one icon button is
        ' safe, matching how this page's other long-lived event handlers
        ' are never unsubscribed either.
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        RefreshMaxHistoryFromSettings()

        AddHandler _plcService.AlarmRaised, AddressOf PlcService_AlarmRaised
        AddHandler _plcService.AlarmCleared, AddressOf PlcService_AlarmCleared
        AddHandler _acknowledgementService.AcknowledgementChanged, AddressOf AcknowledgementService_AcknowledgementChanged

        ' This page is Docked in/out of pnlContent rather than reconstructed
        ' per visit, so pick up a changed Maximum Alarm History setting each
        ' time the operator navigates back to it.
        AddHandler Me.VisibleChanged, AddressOf AlarmControl_VisibleChanged

    End Sub

    ' Both buttons sit on colored (RoyalBlue/SeaGreen) backgrounds, so - same
    ' fix PLCMonitorControl.ApplyButtonIcons uses for its own colored
    ' Connect/Disconnect buttons - request an explicit white TintColor
    ' instead of IconService.ApplyToButton's default theme-foreground color,
    ' which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        btnAcknowledge.Image = IconService.Instance.GetIcon(IconType.AlarmAcknowledge, options)
        btnAcknowledge.ImageAlign = ContentAlignment.MiddleLeft
        btnAcknowledge.TextImageRelation = TextImageRelation.ImageBeforeText

        btnAcknowledgeAll.Image = IconService.Instance.GetIcon(IconType.AlarmCleared, options)
        btnAcknowledgeAll.ImageAlign = ContentAlignment.MiddleLeft
        btnAcknowledgeAll.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    ' Six tiles surfacing the counters already tracked by
    ' PlcService_AlarmRaised/PlcService_AlarmCleared below - no new
    ' statistics, purely a more visible presentation of
    ' TotalAlarmCount/ClearedAlarmCount/High-Medium-LowPriorityCount/
    ' LastAlarmTime than the old two plain labels gave.
    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 6,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 5
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / 6))
        Next

        AddKpiTile(table, 0, "AlmStatActive", "Active", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 1, "AlmStatCleared", "Cleared", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 2, "AlmStatCritical", "Critical", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 3, "AlmStatWarning", "Warning", Color.FromArgb(230, 126, 34), Color.FromArgb(255, 246, 235))
        AddKpiTile(table, 4, "AlmStatInformation", "Information", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 5, "AlmCtlLastAlarmCaption", "Last Alarm", Color.Black, Color.FromArgb(244, 245, 247))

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

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

    End Sub

    Private Sub AlarmControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            RefreshMaxHistoryFromSettings()
            TrimToMaxHistory()
        End If

    End Sub

    Private Sub RefreshMaxHistoryFromSettings()

        _maxAlarmHistory = Math.Max(1, _settingsService.Load().MaxAlarmHistory)

    End Sub

    Private Sub InitializeGrid()

        dgvAlarms.AutoGenerateColumns = False

        dgvAlarms.AllowUserToAddRows = False

        dgvAlarms.AllowUserToDeleteRows = False

        dgvAlarms.ReadOnly = True

        dgvAlarms.MultiSelect = False

        dgvAlarms.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        ' Professional/color polish pass: same modern grid styling already
        ' applied to PLCMonitorControl.dgvTags (SetupTagGrid) - header
        ' color/font, taller rows, softer selection/grid-line colors. No
        ' column, no data-binding behavior changes.
        dgvAlarms.EnableHeadersVisualStyles = False
        dgvAlarms.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvAlarms.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvAlarms.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvAlarms.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvAlarms.ColumnHeadersHeight = 36
        dgvAlarms.RowTemplate.Height = 32
        dgvAlarms.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvAlarms.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvAlarms.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvAlarms.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvAlarms.GridColor = Color.FromArgb(232, 232, 232)

        UpdateSummary()

    End Sub

    Private Sub dgvAlarms_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAlarms.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvAlarms.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvAlarms_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAlarms.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvAlarms.Rows.Count Then

            Dim alarm As PLCAlarm = TryCast(dgvAlarms.Rows(e.RowIndex).Tag, PLCAlarm)

            If alarm IsNot Nothing Then
                ApplyRowColor(dgvAlarms.Rows(e.RowIndex), alarm.Status)
            End If

        End If

    End Sub

    Private Sub PlcService_AlarmRaised(alarm As PLCAlarm)

        If InvokeRequired Then
            Invoke(Sub() PlcService_AlarmRaised(alarm))
            Return
        End If

        AddAlarmRow(alarm)

        _lastAlarmTime = alarm.Time

        _totalAlarmCount += 1
        _mostRecentAlarm = alarm

        Select Case alarm.Severity

            Case AlarmSeverity.Error
                _highPriorityCount += 1

            Case AlarmSeverity.Warning
                _mediumPriorityCount += 1

            Case Else
                _lowPriorityCount += 1

        End Select

        TrimToMaxHistory()

        UpdateSummary()

    End Sub

    Private Sub PlcService_AlarmCleared(alarm As PLCAlarm)

        If InvokeRequired Then
            Invoke(Sub() PlcService_AlarmCleared(alarm))
            Return
        End If

        MarkRowCleared(alarm)

        _clearedAlarmCount += 1

        TrimToMaxHistory()

        UpdateSummary()

    End Sub

    Private Sub AddAlarmRow(alarm As PLCAlarm)

        Dim rowIndex As Integer = dgvAlarms.Rows.Add(
            alarm.Time.ToString("HH:mm:ss"),
            LocalizationService.Instance.TranslateSeverity(alarm.Severity),
            LocalizationService.Instance.TranslateAlarmStatus(alarm.Status),
            alarm.TagName,
            alarm.Message,
            alarm.OldValue,
            alarm.NewValue,
            LocalizationService.Instance.Translate(StringKeys.BoolNo))

        Dim row As DataGridViewRow = dgvAlarms.Rows(rowIndex)

        ' Keep a reference to the exact alarm instance this row represents,
        ' so the matching AlarmCleared event updates this same row instead
        ' of creating a new one.
        row.Tag = alarm

        ApplyRowColor(row, alarm.Status)
        ApplySeverityColor(row, alarm.Severity)

        dgvAlarms.FirstDisplayedScrollingRowIndex = rowIndex

    End Sub

    Private Sub MarkRowCleared(alarm As PLCAlarm)

        For Each row As DataGridViewRow In dgvAlarms.Rows

            If ReferenceEquals(row.Tag, alarm) Then

                row.Cells("colStatus").Value = LocalizationService.Instance.TranslateAlarmStatus(alarm.Status)

                ApplyRowColor(row, alarm.Status)

                Exit For

            End If

        Next

    End Sub

    ' --------------------------------------------------------------
    ' Sprint 19.1: Alarm Acknowledgement
    ' --------------------------------------------------------------

    ' "If one alarm is selected, Acknowledge only that alarm."
    Private Sub btnAcknowledge_Click(sender As Object, e As EventArgs) Handles btnAcknowledge.Click

        If dgvAlarms.CurrentRow Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgSelectAlarmToAcknowledge))
            Return

        End If

        Dim alarm As PLCAlarm = TryCast(dgvAlarms.CurrentRow.Tag, PLCAlarm)

        If alarm Is Nothing Then
            Return
        End If

        ' GetEntryForAlarm() only ever finds a still-open (Active)
        ' occurrence - a selected row whose alarm has already cleared
        ' resolves to Nothing here, which is exactly "Alarm already
        ' cleared" without needing a separate check.
        Dim entry As AlarmHistoryEntry = _historyService.GetEntryForAlarm(alarm)

        If entry Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgAlarmAlreadyClearedCannotAck))
            Return

        End If

        If Not _acknowledgementService.Acknowledge(entry.AlarmId) Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgAlarmAlreadyAcknowledged))
        End If

    End Sub

    ' "Acknowledges every currently Active alarm."
    Private Sub btnAcknowledgeAll_Click(sender As Object, e As EventArgs) Handles btnAcknowledgeAll.Click

        If _plcService.ActiveAlarmCount = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgNoActiveAlarmsToAcknowledge))
            Return

        End If

        _acknowledgementService.AcknowledgeAll()

    End Sub

    ' Updates only the one row this acknowledgement belongs to - "Do not
    ' reload the complete alarm list." dgvAlarms rows are keyed by PLCAlarm
    ' reference (row.Tag), not by AlarmId, so the match is found by asking
    ' AlarmHistoryService for each row's own AlarmId and comparing - a scan
    ' bounded by _maxAlarmHistory (a few hundred rows at most), not the full
    ' Alarm History.
    Private Sub AcknowledgementService_AcknowledgementChanged(info As AlarmAcknowledgementInfo)

        If InvokeRequired Then
            Invoke(Sub() AcknowledgementService_AcknowledgementChanged(info))
            Return
        End If

        For Each row As DataGridViewRow In dgvAlarms.Rows

            Dim rowAlarm As PLCAlarm = TryCast(row.Tag, PLCAlarm)

            If rowAlarm Is Nothing Then
                Continue For
            End If

            Dim entry As AlarmHistoryEntry = _historyService.GetEntryForAlarm(rowAlarm)

            If entry Is Nothing OrElse entry.AlarmId <> info.AlarmId Then
                Continue For
            End If

            row.Cells("colAcknowledged").Value = LocalizationService.Instance.Translate(StringKeys.BoolYes)

            ' "Optionally change the row style... for acknowledged alarms" -
            ' italicizes the Acknowledged cell rather than touching the
            ' existing Active/Cleared row BackColor from ApplyRowColor.
            row.Cells("colAcknowledged").Style.Font = New Font(dgvAlarms.Font, FontStyle.Italic)
            row.Cells("colAcknowledged").Style.ForeColor = Color.DimGray

            Exit For

        Next

    End Sub

    ' Rows are added oldest-to-newest in insertion order (Rows.Add appends),
    ' so the oldest row is always at index 0. Active alarms must never be
    ' removed, so this walks forward from the oldest row and removes the
    ' first Cleared one it finds rather than assuming index 0 is safe to
    ' drop.
    Private Sub TrimToMaxHistory()

        While dgvAlarms.Rows.Count > _maxAlarmHistory

            Dim removedOne As Boolean = False

            For i As Integer = 0 To dgvAlarms.Rows.Count - 1

                Dim alarm As PLCAlarm = TryCast(dgvAlarms.Rows(i).Tag, PLCAlarm)

                If alarm IsNot Nothing AndAlso alarm.Status = AlarmStatus.Cleared Then

                    dgvAlarms.Rows.RemoveAt(i)
                    removedOne = True
                    Exit For

                End If

            Next

            If Not removedOne Then
                ' Every remaining row is Active - nothing left that is
                ' safe to remove, even though we're still over the cap.
                Exit While
            End If

        End While

    End Sub

    ' Softer, more professional tint than the original flat
    ' LightPink/LightGreen fill - status is still immediately readable at a
    ' glance, but the row no longer reads as a harsh highlighter block.
    Private Sub ApplyRowColor(row As DataGridViewRow, status As AlarmStatus)

        Select Case status

            Case AlarmStatus.Active
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 241)
                row.Cells("colStatus").Style.ForeColor = Color.Firebrick
                row.Cells("colStatus").Style.Font = New Font(dgvAlarms.Font, FontStyle.Bold)

            Case AlarmStatus.Cleared
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 250, 242)
                row.Cells("colStatus").Style.ForeColor = Color.SeaGreen
                row.Cells("colStatus").Style.Font = New Font(dgvAlarms.Font, FontStyle.Regular)

        End Select

    End Sub

    ' Colors the Severity cell from the alarm's own AlarmSeverity (not the
    ' localized display string), so this stays correct regardless of the
    ' active UI language.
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

        row.Cells("colSeverity").Style.ForeColor = color
        row.Cells("colSeverity").Style.Font = New Font(dgvAlarms.Font, FontStyle.Bold)

    End Sub

    Private Sub UpdateSummary()

        Dim activeCount As Integer = _plcService.ActiveAlarmCount

        ledAlarmStatus.State = If(activeCount > 0, LedState.CriticalRed, LedState.SuccessGreen)

        SetKpiValue("Active", activeCount.ToString())
        SetKpiValue("Cleared", _clearedAlarmCount.ToString())
        SetKpiValue("Critical", _highPriorityCount.ToString())
        SetKpiValue("Warning", _mediumPriorityCount.ToString())
        SetKpiValue("Information", _lowPriorityCount.ToString())
        SetKpiValue("Last Alarm", If(_lastAlarmTime.HasValue, _lastAlarmTime.Value.ToString("HH:mm:ss"), "--"))

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    ' Sprint 15.4 (Alarm Statistics): exposes the same counters/timestamp
    ' already tracked above, without a second copy of any of this state -
    ' AlarmStatisticsService reads these instead of rescanning dgvAlarms
    ' or re-deriving its own totals.
    Public ReadOnly Property TotalAlarmCount As Integer
        Get
            Return _totalAlarmCount
        End Get
    End Property

    Public ReadOnly Property ClearedAlarmCount As Integer
        Get
            Return _clearedAlarmCount
        End Get
    End Property

    Public ReadOnly Property HighPriorityAlarmCount As Integer
        Get
            Return _highPriorityCount
        End Get
    End Property

    Public ReadOnly Property MediumPriorityAlarmCount As Integer
        Get
            Return _mediumPriorityCount
        End Get
    End Property

    Public ReadOnly Property LowPriorityAlarmCount As Integer
        Get
            Return _lowPriorityCount
        End Get
    End Property

    Public ReadOnly Property MostRecentAlarm As PLCAlarm
        Get
            Return _mostRecentAlarm
        End Get
    End Property

    Public ReadOnly Property LastAlarmTime As DateTime?
        Get
            Return _lastAlarmTime
        End Get
    End Property

    ' Clears only the statistical counters above - never touches
    ' AlarmService's active alarms (no Clear/Acknowledge happens here) and
    ' never removes a row from dgvAlarms, which remains a separate,
    ' unrelated history display.
    Public Sub ResetAlarmStatistics()

        If InvokeRequired Then
            Invoke(Sub() ResetAlarmStatistics())
            Return
        End If

        _totalAlarmCount = 0
        _clearedAlarmCount = 0
        _highPriorityCount = 0
        _mediumPriorityCount = 0
        _lowPriorityCount = 0
        _mostRecentAlarm = Nothing
        _lastAlarmTime = Nothing

        UpdateSummary()

    End Sub

End Class
