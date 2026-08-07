Imports System.IO
Imports System.Text
Imports MigraDoc.DocumentObjectModel
Imports MigraDoc.DocumentObjectModel.Tables
Imports MigraDoc.Rendering

' Sprint 19.3: handles all Alarm export logic - CSV and PDF.
' AlarmHistoryControl only ever invokes ExportCsv()/ExportPdf() and shows
' the returned AlarmExportResult in a MessageBox; it never builds CSV text,
' a MigraDoc Document, or touches a file stream itself
' ("AlarmExportService performs all export operations").
'
' Reuses the exact data every other Alarm History consumer already reuses:
' - AlarmSearchService.GetCurrentResults() (added this sprint) supplies
'   exactly what AlarmHistoryControl's own grid currently shows - already
'   filtered (AlarmFilterService) and searched (AlarmSearchService), so
'   "export only the currently visible alarms" falls out of calling the
'   same read path the grid itself renders from, never a second pass over
'   AlarmHistoryService.GetHistory().
' - AlarmHistoryStatisticsService.BuildStatisticsFor(entries) (Sprint 19.4)
'   supplies the PDF header's Total/Active/Cleared/Acknowledged/Critical/
'   Warning/Information block, scoped to exactly the entries being
'   exported - reuses the exact same counting logic the live GetStatistics()
'   snapshot is built from, just applied to this export's own entries
'   instead of the whole history, so the header numbers can never disagree
'   with the table beneath them.
' - AlarmAcknowledgementService.IsAcknowledged() and
'   AlarmDetailsService.BuildDetails() (for PLC Name) supply the two pieces
'   of per-row information neither AlarmHistoryEntry nor the four
'   spec-named data sources carry on their own - reused rather than
'   re-deriving PLC Name resolution a third time (see BuildDetails()'s own
'   PLCConnectionManager/TagRepository fallback chain from Sprint 18.4).
'
' Never touches a PLC, PollingService, or WatchMonitoringService directly -
' every value exported already exists in already-cached state.
Public Class AlarmExportService

    Private ReadOnly _searchService As AlarmSearchService
    Private ReadOnly _statisticsService As AlarmHistoryStatisticsService
    Private ReadOnly _acknowledgementService As AlarmAcknowledgementService
    Private ReadOnly _detailsService As AlarmDetailsService

    Public Sub New(searchService As AlarmSearchService, statisticsService As AlarmHistoryStatisticsService,
                   acknowledgementService As AlarmAcknowledgementService, detailsService As AlarmDetailsService)

        _searchService = searchService
        _statisticsService = statisticsService
        _acknowledgementService = acknowledgementService
        _detailsService = detailsService

    End Sub

    ' Writes BuildCsv()'s own text to filePath as UTF-8. All CSV content
    ' generation happens in BuildCsv() - this method only owns the file
    ' write and the Success/ErrorMessage/ExportedRecords result.
    Public Function ExportCsv(filePath As String) As AlarmExportResult

        LoggingService.Instance.LogInfo($"CSV Export Started: {filePath}.", "AlarmExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(AlarmExportType.CSV, "Invalid export path.")
            End If

            Dim entries As IReadOnlyList(Of AlarmHistoryEntry) = _searchService.GetCurrentResults()

            If entries.Count = 0 Then
                Return Fail(AlarmExportType.CSV, "No visible records to export.")
            End If

            Dim csv As String = BuildCsv(entries)

            File.WriteAllText(filePath, csv, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))

            LoggingService.Instance.LogInfo($"CSV Export Completed: {filePath} ({entries.Count} records).", "AlarmExportService")

            Return New AlarmExportResult With {
                .Success = True,
                .ExportType = AlarmExportType.CSV,
                .ExportedRecords = entries.Count,
                .FilePath = filePath
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(AlarmExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(AlarmExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As Exception

            Return Fail(AlarmExportType.CSV, ex.Message)

        End Try

    End Function

    ' Builds the CSV text for exactly the entries handed to it - never
    ' re-queries AlarmSearchService/AlarmFilterService/AlarmHistoryService
    ' itself, so ExportCsv() stays the only place that decides which
    ' entries are "currently visible."
    Public Function BuildCsv(entries As IReadOnlyList(Of AlarmHistoryEntry)) As String

        Dim builder As New StringBuilder()
        builder.AppendLine("Timestamp,Cleared Time,Duration,Severity,State,Acknowledged,Tag Name,Alarm Name,Message,PLC Name")

        For Each entry As AlarmHistoryEntry In entries

            Dim plcName As String = ResolvePlcName(entry)
            Dim acknowledged As String = If(_acknowledgementService.IsAcknowledged(entry.AlarmId), "Yes", "No")

            builder.AppendLine(
                $"{entry.RaisedTime:yyyy-MM-dd HH:mm:ss},{FormatTime(entry.ClearedTime)},{FormatDuration(entry.Duration)},{entry.Severity},{entry.State},{acknowledged},{EscapeCsvField(entry.TagName)},{EscapeCsvField(entry.AlarmName)},{EscapeCsvField(entry.Message)},{EscapeCsvField(plcName)}")

        Next

        Return builder.ToString()

    End Function

    ' Renders BuildPdf()'s own MigraDoc Document to filePath. All document
    ' content/layout happens in BuildPdf() - this method only owns
    ' rendering, the file write, and the result. Pulls "currently visible"
    ' data via AlarmSearchService - the overload below is what
    ' AlarmReportService (Sprint 19.4) uses instead, for an explicit
    ' date-range-scoped entries list that has nothing to do with whatever
    ' AlarmHistoryControl currently shows.
    Public Function ExportPdf(filePath As String) As AlarmExportResult

        Return ExportPdf(_searchService.GetCurrentResults(), filePath)

    End Function

    ' Sprint 19.4: the same PDF export - rendering, file write, error
    ' handling - for an explicit entries list instead of "currently
    ' visible." AlarmReportService reuses this exact method for its own PDF
    ' export ("Reuse AlarmExportService for PDF generation. Do not
    ' duplicate PDF logic") rather than a second export routine.
    Public Function ExportPdf(entries As IReadOnlyList(Of AlarmHistoryEntry), filePath As String) As AlarmExportResult

        Return ExportPdf(entries, filePath, "Alarm History Export")

    End Function

    Public Function ExportPdf(entries As IReadOnlyList(Of AlarmHistoryEntry), filePath As String, title As String) As AlarmExportResult

        LoggingService.Instance.LogInfo($"PDF Export Started: {filePath}.", "AlarmExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(AlarmExportType.PDF, "Invalid export path.")
            End If

            If entries Is Nothing OrElse entries.Count = 0 Then
                Return Fail(AlarmExportType.PDF, "No visible records to export.")
            End If

            Dim document As Document = BuildPdf(entries, title)

            Dim renderer As New PdfDocumentRenderer() With {
                .Document = document
            }

            renderer.RenderDocument()
            renderer.PdfDocument.Save(filePath)

            LoggingService.Instance.LogInfo($"PDF Export Completed: {filePath} ({entries.Count} records).", "AlarmExportService")

            Return New AlarmExportResult With {
                .Success = True,
                .ExportType = AlarmExportType.PDF,
                .ExportedRecords = entries.Count,
                .FilePath = filePath
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(AlarmExportType.PDF, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(AlarmExportType.PDF, $"File access denied: {ex.Message}")

        Catch ex As Exception

            ' Covers "PDF Generation Failure" - anything MigraDoc/PdfSharp
            ' itself throws while laying out or rendering the document.
            Return Fail(AlarmExportType.PDF, $"PDF generation failed: {ex.Message}")

        End Try

    End Function

    ' Builds the MigraDoc Document for exactly the entries handed to it -
    ' Title / Generation Time / Export Time / Number of Records, a
    ' statistics summary scoped to those same entries (via
    ' AlarmHistoryStatisticsService.BuildStatisticsFor() - never the
    ' whole-history GetStatistics() snapshot, so the PDF's own numbers are
    ' always consistent with the table beneath them), then the Alarm Table.
    ' Table.Rows(0).HeadingFormat = True is what makes MigraDoc repeat the
    ' header row on every page the table flows onto, and each column's own
    ' fixed Width is what makes long Message text wrap automatically -
    ' both native to MigraDoc's layout engine, never hand-rolled pagination
    ' or wrap logic here.
    Public Function BuildPdf(entries As IReadOnlyList(Of AlarmHistoryEntry), Optional title As String = "Alarm History Export") As Document

        Dim generatedAt As DateTime = DateTime.Now

        Dim document As New Document()
        document.Info.Title = title

        Dim section As Section = document.AddSection()
        section.PageSetup.Orientation = Orientation.Landscape
        section.PageSetup.PageFormat = PageFormat.A4
        section.PageSetup.LeftMargin = Unit.FromMillimeter(12)
        section.PageSetup.RightMargin = Unit.FromMillimeter(12)

        Dim titleParagraph As Paragraph = section.AddParagraph(title)
        titleParagraph.Format.Font.Size = 18
        titleParagraph.Format.Font.Bold = True
        titleParagraph.Format.SpaceAfter = 6

        Dim infoParagraph As Paragraph = section.AddParagraph()
        infoParagraph.Format.Font.Size = 9
        infoParagraph.AddText($"Generation Time: {generatedAt:yyyy-MM-dd HH:mm:ss}")
        infoParagraph.AddLineBreak()
        infoParagraph.AddText($"Export Time: {generatedAt:yyyy-MM-dd HH:mm:ss}")
        infoParagraph.AddLineBreak()
        infoParagraph.AddText($"Number of Records: {entries.Count}")
        infoParagraph.Format.SpaceAfter = 8

        Dim stats As AlarmHistoryStatistics = _statisticsService.BuildStatisticsFor(entries)

        Dim statsParagraph As Paragraph = section.AddParagraph()
        statsParagraph.Format.Font.Size = 9
        statsParagraph.Format.SpaceAfter = 10
        statsParagraph.AddFormattedText("Statistics Summary", TextFormat.Bold)
        statsParagraph.AddLineBreak()
        statsParagraph.AddText($"Total Records: {stats.TotalAlarms}    Active: {stats.ActiveAlarms}    Cleared: {stats.ClearedAlarms}    Acknowledged: {stats.AcknowledgedAlarms}")
        statsParagraph.AddLineBreak()
        statsParagraph.AddText($"Critical: {stats.CriticalAlarms}    Warning: {stats.WarningAlarms}    Information: {stats.InformationAlarms}")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(28)) ' Timestamp
        table.AddColumn(Unit.FromMillimeter(28)) ' Cleared Time
        table.AddColumn(Unit.FromMillimeter(18)) ' Duration
        table.AddColumn(Unit.FromMillimeter(18)) ' Severity
        table.AddColumn(Unit.FromMillimeter(16)) ' State
        table.AddColumn(Unit.FromMillimeter(14)) ' Acknowledged
        table.AddColumn(Unit.FromMillimeter(24)) ' Tag Name
        table.AddColumn(Unit.FromMillimeter(24)) ' Alarm Name
        table.AddColumn(Unit.FromMillimeter(55)) ' Message
        table.AddColumn(Unit.FromMillimeter(22)) ' PLC Name

        Dim headerRow As Row = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Format.Font.Bold = True
        headerRow.Shading.Color = Colors.LightSteelBlue

        Dim headers As String() = {"Timestamp", "Cleared Time", "Duration", "Severity", "State", "Ack.", "Tag Name", "Alarm Name", "Message", "PLC Name"}

        For columnIndex As Integer = 0 To headers.Length - 1
            headerRow.Cells(columnIndex).AddParagraph(headers(columnIndex))
        Next

        For Each entry As AlarmHistoryEntry In entries

            Dim plcName As String = ResolvePlcName(entry)
            Dim acknowledged As String = If(_acknowledgementService.IsAcknowledged(entry.AlarmId), "Yes", "No")

            Dim row As Row = table.AddRow()
            row.Cells(0).AddParagraph(entry.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"))
            row.Cells(1).AddParagraph(FormatTime(entry.ClearedTime))
            row.Cells(2).AddParagraph(FormatDuration(entry.Duration))
            row.Cells(3).AddParagraph(entry.Severity.ToString())
            row.Cells(4).AddParagraph(entry.State.ToString())
            row.Cells(5).AddParagraph(acknowledged)
            row.Cells(6).AddParagraph(entry.TagName)
            row.Cells(7).AddParagraph(entry.AlarmName)
            row.Cells(8).AddParagraph(If(entry.Message, String.Empty))
            row.Cells(9).AddParagraph(plcName)

        Next

        Return document

    End Function

    ' Reuses AlarmDetailsService's own Tag/PLC resolution chain
    ' (TagRepository -> PLCConnectionManager, falling back to the Tag's
    ' cached PLCName, then "Unknown") rather than re-deriving it here -
    ' "Never duplicate Alarm History" extends to not duplicating the
    ' enrichment logic already built for it in Sprint 18.4.
    Private Function ResolvePlcName(entry As AlarmHistoryEntry) As String

        Dim details As AlarmDetails = _detailsService.BuildDetails(entry)
        Return If(details IsNot Nothing, details.PLCName, "Unknown")

    End Function

    Private Function FormatTime(time As DateTime?) As String

        Return If(time.HasValue, time.Value.ToString("yyyy-MM-dd HH:mm:ss"), "--")

    End Function

    Private Function FormatDuration(duration As TimeSpan?) As String

        Return If(duration.HasValue, duration.Value.ToString("hh\:mm\:ss"), "--")

    End Function

    Private Function Fail(exportType As AlarmExportType, errorMessage As String) As AlarmExportResult

        LoggingService.Instance.LogError($"Alarm Export Failed: {errorMessage}", "AlarmExportService")

        Return New AlarmExportResult With {
            .Success = False,
            .ExportType = exportType,
            .ErrorMessage = errorMessage
        }

    End Function

    Private Function EscapeCsvField(value As String) As String

        If value Is Nothing Then
            Return String.Empty
        End If

        If value.Contains(",") OrElse value.Contains(""""c) OrElse value.Contains(vbLf) Then
            Return """" & value.Replace("""", """""") & """"
        End If

        Return value

    End Function

End Class
