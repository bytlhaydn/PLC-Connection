Imports System.Diagnostics
Imports System.IO

' Sprint 19.4: pure presentation and orchestration - this class never
' calculates a single statistic or builds a PDF itself. Generate Report
' calls AlarmReportService (which itself reuses AlarmHistoryStatisticsService
' and AlarmFilterService); Export PDF/Print both call AlarmExportService's
' entries-based ExportPdf() overload (added this sprint) on the currently
' generated report's own Entries - never a second PDF pipeline.
'
' "Generate the report inside the application before exporting" - Generate
' Report only ever populates _currentReport and re-renders the on-screen
' preview (cards + Top 10 grid + Alarm Table grid); nothing is written to
' disk until the operator explicitly clicks Export PDF or Print.
Public Class AlarmReportControl

    Private ReadOnly _reportService As AlarmReportService
    Private ReadOnly _exportService As AlarmExportService
    Private ReadOnly _acknowledgementService As AlarmAcknowledgementService

    ' The most recently generated report - Export PDF/Print both act on
    ' this, never re-generating or re-querying Alarm History themselves.
    Private _currentReport As AlarmReport

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - same data-driven approach every other redesigned page's
    ' KPI row this session already uses. RenderReport still owns every one
    ' of these nine numbers; only how they're displayed changed.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(reportService As AlarmReportService, exportService As AlarmExportService, acknowledgementService As AlarmAcknowledgementService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _reportService = reportService
        _exportService = exportService
        _acknowledgementService = acknowledgementService

        InitializeGrids()
        InitializeReportTypeCombo()
        BuildKpiBar()

        ' Sprint 31.3: page is never disposed (docked/undocked like every
        ' other page), so a permanent ThemeChanged subscription is safe.
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        ' Set once here rather than via a Tag, since lblReportTitleValue/
        ' lblReportMetaValue are overwritten with the actual generated
        ' report's title/period text after Generate Report runs (see
        ' RenderReportPreview) - a Tag would make a later language switch
        ' incorrectly wipe a real, already-generated report's text back to
        ' this placeholder.
        lblReportTitleValue.Text = LocalizationService.Instance.Translate(StringKeys.AlmRptNoReportGenerated)
        lblReportMetaValue.Text = LocalizationService.Instance.Translate(StringKeys.AlmRptSelectTypeAndGenerate)

        AddHandler Me.VisibleChanged, AddressOf AlarmReportControl_VisibleChanged

    End Sub

    ' Every action button sits on its own colored background now (see
    ' AlarmReportControl.Designer.vb), so - same fix every other colored-
    ' button page this session uses - each icon is requested with an
    ' explicit white TintColor instead of IconService's default theme-
    ' foreground color, which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnGenerateReport, IconType.ReportDocument, options)
        ApplyButtonIcon(btnExportPdf, IconType.ReportExport, options)
        ApplyButtonIcon(btnPrint, IconType.ReportPrint, options)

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

    Private Sub AlarmReportControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Alarm Reports page opened.", "AlarmReportControl")
        End If

    End Sub

    Private Sub InitializeGrids()

        dgvTopAlarms.AutoGenerateColumns = False
        dgvTopAlarms.AllowUserToAddRows = False
        dgvTopAlarms.ReadOnly = True

        dgvAlarmTable.AutoGenerateColumns = False
        dgvAlarmTable.AllowUserToAddRows = False
        dgvAlarmTable.ReadOnly = True

        ' Professional/color polish pass: same modern grid styling already
        ' applied to every other redesigned grid this session - header
        ' color/font, taller rows, softer selection/grid-line colors. No
        ' column or data-binding behavior changes.
        For Each grid As DataGridView In {dgvTopAlarms, dgvAlarmTable}

            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            grid.ColumnHeadersHeight = 36
            grid.RowTemplate.Height = 32
            grid.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
            grid.DefaultCellStyle.SelectionForeColor = Color.Black
            grid.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
            grid.GridColor = Color.FromArgb(232, 232, 232)

        Next

    End Sub

    Private Sub dgvAlarmTable_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAlarmTable.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvAlarmTable.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvAlarmTable_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAlarmTable.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvAlarmTable.Rows.Count Then

            Dim entry As AlarmHistoryEntry = TryCast(dgvAlarmTable.Rows(e.RowIndex).Tag, AlarmHistoryEntry)

            If entry IsNot Nothing Then
                ApplyRowColor(dgvAlarmTable.Rows(e.RowIndex), entry.State)
            End If

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 2
        }

        For i As Integer = 0 To 4
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        AddKpiTile(table, 0, 0, "Total", "AlmRptTotal", "Total Alarms", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, 0, "Active", "AlmRptActive", "Active", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 2, 0, "Cleared", "AlmRptCleared", "Cleared", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 3, 0, "Acknowledged", "AlmRptAcknowledged", "Acknowledged", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 4, 0, "Critical", "AlmRptCritical", "Critical", Color.DarkRed, Color.FromArgb(255, 235, 235))

        AddKpiTile(table, 0, 1, "Warning", "AlmRptWarning", "Warning", Color.DarkOrange, Color.FromArgb(255, 247, 235))
        AddKpiTile(table, 1, 1, "Information", "AlmRptInformation", "Information", Color.DimGray, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 2, 1, "AvgDuration", "AlmRptAvgDuration", "Average Duration", Color.FromArgb(106, 27, 154), Color.FromArgb(248, 240, 255), 13.0F)
        AddKpiTile(table, 3, 1, "LongestDuration", "AlmRptLongestDuration", "Longest Duration", Color.Teal, Color.FromArgb(235, 250, 250), 13.0F)

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, row As Integer, kpiKey As String, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color, Optional valueFontSize As Single = 16.0F)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 4, 6, 4)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", valueFontSize, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoEllipsis = True
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 20,
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, row)
        _kpiValues(kpiKey) = valueLbl

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub InitializeReportTypeCombo()

        PopulateLocalizedCombo(cboReportType, {StringKeys.AlmRptTypeDaily, StringKeys.AlmRptTypeWeekly, StringKeys.AlmRptTypeMonthly, StringKeys.AlmRptTypeCustom})

        dtpStartDate.Value = DateTime.Today
        dtpEndDate.Value = DateTime.Now

    End Sub

    ' Only the Custom report type lets the operator pick Start/End Date
    ' directly - Daily/Weekly/Monthly compute their own period inside
    ' AlarmReportService.
    Private Sub cboReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReportType.SelectedIndexChanged

        Dim isCustom As Boolean = (GetSelectedReportType() = AlarmReportType.Custom)

        dtpStartDate.Enabled = isCustom
        dtpEndDate.Enabled = isCustom

    End Sub

    Private Function GetSelectedReportType() As AlarmReportType

        Select Case cboReportType.SelectedIndex
            Case 1
                Return AlarmReportType.Weekly
            Case 2
                Return AlarmReportType.Monthly
            Case 3
                Return AlarmReportType.Custom
            Case Else
                Return AlarmReportType.Daily
        End Select

    End Function

    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click

        Try

            Dim reportType As AlarmReportType = GetSelectedReportType()
            Dim report As AlarmReport

            If reportType = AlarmReportType.Custom Then

                ' "Invalid Date Range" - caught here too, before ever
                ' calling into the service, so the operator gets immediate
                ' feedback rather than a silently-empty report.
                If dtpStartDate.Value > dtpEndDate.Value Then

                    MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmRptStartBeforeEnd))
                    Return

                End If

                report = _reportService.GenerateCustom(dtpStartDate.Value, dtpEndDate.Value)

            Else

                report = _reportService.GenerateReport(reportType)

            End If

            _currentReport = report

            RenderReport(report)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Report generation failed: {ex.Message}", "AlarmReportControl")
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmRptGenerationFailed))

        End Try

    End Sub

    ' Renders the entire preview from report alone - Summary/Severity/
    ' Performance cards, the Top 10 grid, and the Alarm Table grid. "Users
    ' should be able to review the report first" - nothing here writes to
    ' disk.
    Private Sub RenderReport(report As AlarmReport)

        Try

            lblReportTitleValue.Text = report.Title

            Dim periodText As String = String.Format(
                LocalizationService.Instance.Translate(StringKeys.AlmRptPeriodFormat),
                report.GeneratedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                report.StartDate.ToString("yyyy-MM-dd HH:mm"),
                report.EndDate.ToString("yyyy-MM-dd HH:mm"))

            If report.Entries.Count = 0 Then
                periodText &= LocalizationService.Instance.Translate(StringKeys.AlmRptNoRecordsFound)
            End If

            lblReportMetaValue.Text = periodText

            SetKpiValue("Total", report.TotalAlarms.ToString())
            SetKpiValue("Active", report.ActiveAlarms.ToString())
            SetKpiValue("Cleared", report.ClearedAlarms.ToString())
            SetKpiValue("Acknowledged", report.AcknowledgedAlarms.ToString())
            SetKpiValue("Critical", report.CriticalAlarms.ToString())
            SetKpiValue("Warning", report.WarningAlarms.ToString())
            SetKpiValue("Information", report.InformationAlarms.ToString())

            SetKpiValue("AvgDuration", If(report.AverageDuration.HasValue, report.AverageDuration.Value.ToString("hh\:mm\:ss"), "N/A"))
            SetKpiValue("LongestDuration", If(report.LongestDuration.HasValue, report.LongestDuration.Value.ToString("hh\:mm\:ss"), "N/A"))

            dgvTopAlarms.Rows.Clear()

            For Each frequency As AlarmFrequencyInfo In report.TopAlarms
                dgvTopAlarms.Rows.Add(frequency.AlarmName, frequency.OccurrenceCount)
            Next

            dgvAlarmTable.Rows.Clear()

            For Each entry As AlarmHistoryEntry In report.Entries

                Dim acknowledged As String = If(_acknowledgementService.IsAcknowledged(entry.AlarmId), LocalizationService.Instance.Translate(StringKeys.BoolYes), LocalizationService.Instance.Translate(StringKeys.BoolNo))

                Dim rowIndex As Integer = dgvAlarmTable.Rows.Add(
                    entry.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    FormatTime(entry.ClearedTime),
                    FormatDuration(entry.Duration),
                    LocalizationService.Instance.TranslateSeverity(entry.Severity),
                    LocalizationService.Instance.TranslateAlarmHistoryState(entry.State),
                    acknowledged,
                    entry.TagName,
                    entry.AlarmName,
                    entry.Message)

                Dim row As DataGridViewRow = dgvAlarmTable.Rows(rowIndex)
                row.Tag = entry

                ApplyRowColor(row, entry.State)
                ApplySeverityColor(row, entry.Severity)

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Report preview render failed: {ex.Message}", "AlarmReportControl")

        End Try

    End Sub

    ' Same soft Active/Cleared row tint and Severity coloring
    ' AlarmHistoryControl's own grid already uses, so a generated report's
    ' preview reads consistently with the live Alarm History page - the
    ' report's Entries were never colored at all before this pass.
    Private Sub ApplyRowColor(row As DataGridViewRow, state As AlarmHistoryState)

        Select Case state

            Case AlarmHistoryState.Active
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 241)
                row.Cells(colRptState.Index).Style.ForeColor = Color.Firebrick
                row.Cells(colRptState.Index).Style.Font = New Font(dgvAlarmTable.Font, FontStyle.Bold)

            Case AlarmHistoryState.Cleared
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 250, 242)
                row.Cells(colRptState.Index).Style.ForeColor = Color.SeaGreen
                row.Cells(colRptState.Index).Style.Font = New Font(dgvAlarmTable.Font, FontStyle.Regular)

        End Select

    End Sub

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

        row.Cells(colRptSeverity.Index).Style.ForeColor = color
        row.Cells(colRptSeverity.Index).Style.Font = New Font(dgvAlarmTable.Font, FontStyle.Bold)

    End Sub

    ' "Reuse AlarmExportService for PDF generation. Do not duplicate PDF
    ' logic" - hands the report's own Entries and Title straight to the
    ' entries-based ExportPdf() overload (Sprint 19.4) rather than pulling
    ' from AlarmSearchService.GetCurrentResults() the way AlarmHistoryControl's
    ' own Export PDF button does.
    Private Sub btnExportPdf_Click(sender As Object, e As EventArgs) Handles btnExportPdf.Click

        If _currentReport Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmRptGenerateFirst))
            Return

        End If

        Try

            Using dialog As New SaveFileDialog()

                dialog.Filter = "PDF Files (*.pdf)|*.pdf"
                dialog.FileName = $"{SanitizeFileName(_currentReport.Title)}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Dim result As AlarmExportResult = _exportService.ExportPdf(_currentReport.Entries, dialog.FileName, _currentReport.Title)

                If result.Success Then

                    LoggingService.Instance.LogInfo($"Report exported: {dialog.FileName}.", "AlarmReportControl")

                    MessageBox.Show(
                        LocalizationService.Instance.Translate(StringKeys.AlmRptExportSuccess) & vbCrLf & vbCrLf &
                        String.Format(LocalizationService.Instance.Translate(StringKeys.AlmRptRecordsFormat), result.ExportedRecords) & vbCrLf &
                        String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), result.FilePath),
                        LocalizationService.Instance.Translate(StringKeys.AlmRptTitle),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

                Else

                    MessageBox.Show(
                        LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                        String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                        LocalizationService.Instance.Translate(StringKeys.AlmRptTitle),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                End If

            End Using

        Catch ex As Exception

            LoggingService.Instance.LogError($"Report export failed: {ex.Message}", "AlarmReportControl")

        End Try

    End Sub

    ' Reuses the exact same PDF (AlarmExportService.ExportPdf()) - saved to
    ' a temp file, then handed to the OS's own "print" shell verb, so
    ' printing itself is never a second, hand-rolled layout/rendering path.
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        If _currentReport Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.AlmRptGenerateFirst))
            Return

        End If

        Try

            Dim tempPath As String = Path.Combine(Path.GetTempPath(), $"{SanitizeFileName(_currentReport.Title)}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf")

            Dim result As AlarmExportResult = _exportService.ExportPdf(_currentReport.Entries, tempPath, _currentReport.Title)

            If Not result.Success Then

                MessageBox.Show(
                    LocalizationService.Instance.Translate(StringKeys.AlmRptPrintPrepFailed) & vbCrLf & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                    LocalizationService.Instance.Translate(StringKeys.AlmRptTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                Return

            End If

            LoggingService.Instance.LogInfo($"Report exported for printing: {tempPath}.", "AlarmReportControl")

            Dim startInfo As New ProcessStartInfo(tempPath) With {
                .UseShellExecute = True,
                .Verb = "print"
            }

            Process.Start(startInfo)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Print failed: {ex.Message}", "AlarmReportControl")

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.AlmRptPrintFailed),
                LocalizationService.Instance.Translate(StringKeys.AlmRptTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    Private Function SanitizeFileName(name As String) As String

        Dim safe As String = If(name, "AlarmReport")

        For Each invalidChar As Char In Path.GetInvalidFileNameChars()
            safe = safe.Replace(invalidChar, "_"c)
        Next

        Return safe.Replace(" ", "_")

    End Function

    Private Function FormatTime(time As DateTime?) As String

        Return If(time.HasValue, time.Value.ToString("yyyy-MM-dd HH:mm:ss"), "--")

    End Function

    Private Function FormatDuration(duration As TimeSpan?) As String

        Return If(duration.HasValue, duration.Value.ToString("hh\:mm\:ss"), "--")

    End Function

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
