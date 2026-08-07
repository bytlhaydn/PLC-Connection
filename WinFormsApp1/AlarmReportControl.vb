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

    Public Sub New(reportService As AlarmReportService, exportService As AlarmExportService, acknowledgementService As AlarmAcknowledgementService)

        InitializeComponent()

        _reportService = reportService
        _exportService = exportService
        _acknowledgementService = acknowledgementService

        InitializeGrids()
        InitializeReportTypeCombo()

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

    Private Sub ApplyIcons()

        Dim dpiScale As Single = Me.DeviceDpi / 96.0F
        IconService.Instance.ApplyToButton(btnGenerateReport, IconType.ReportDocument, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnExportPdf, IconType.ReportExport, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnPrint, IconType.ReportPrint, IconSize.Size20, dpiScale)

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

            lblTotalValue.Text = report.TotalAlarms.ToString()
            lblActiveValue.Text = report.ActiveAlarms.ToString()
            lblClearedValue.Text = report.ClearedAlarms.ToString()
            lblAcknowledgedValue.Text = report.AcknowledgedAlarms.ToString()
            lblCriticalValue.Text = report.CriticalAlarms.ToString()
            lblWarningValue.Text = report.WarningAlarms.ToString()
            lblInformationValue.Text = report.InformationAlarms.ToString()

            lblAvgDurationValue.Text = If(report.AverageDuration.HasValue, report.AverageDuration.Value.ToString("hh\:mm\:ss"), "N/A")
            lblLongestDurationValue.Text = If(report.LongestDuration.HasValue, report.LongestDuration.Value.ToString("hh\:mm\:ss"), "N/A")

            dgvTopAlarms.Rows.Clear()

            For Each frequency As AlarmFrequencyInfo In report.TopAlarms
                dgvTopAlarms.Rows.Add(frequency.AlarmName, frequency.OccurrenceCount)
            Next

            dgvAlarmTable.Rows.Clear()

            For Each entry As AlarmHistoryEntry In report.Entries

                Dim acknowledged As String = If(_acknowledgementService.IsAcknowledged(entry.AlarmId), LocalizationService.Instance.Translate(StringKeys.BoolYes), LocalizationService.Instance.Translate(StringKeys.BoolNo))

                dgvAlarmTable.Rows.Add(
                    entry.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    FormatTime(entry.ClearedTime),
                    FormatDuration(entry.Duration),
                    LocalizationService.Instance.TranslateSeverity(entry.Severity),
                    LocalizationService.Instance.TranslateAlarmHistoryState(entry.State),
                    acknowledged,
                    entry.TagName,
                    entry.AlarmName,
                    entry.Message)

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Report preview render failed: {ex.Message}", "AlarmReportControl")

        End Try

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
