Imports System.IO
Imports System.Text
Imports MigraDoc.DocumentObjectModel
Imports MigraDoc.DocumentObjectModel.Tables
Imports MigraDoc.Rendering

' Sprint 20.5: handles all Log export logic - CSV, TXT, and PDF.
' LogViewerControl only ever invokes ExportCsv()/ExportTxt()/ExportPdf()
' and shows the returned LogExportResult in a MessageBox; it never builds
' export content or touches a file stream itself ("LogExportService
' performs all export operations").
'
' Reuses the exact data every other Log Viewer consumer already reuses:
' LogSearchService.GetCurrentResults() (added this sprint, mirroring
' AlarmSearchService's own equivalent from Sprint 19.3) supplies exactly
' what LogViewerControl's own grid currently shows - already filtered
' (LogFilterService) and searched (LogSearchService) - so "export only the
' currently visible logs" falls out of calling the same read path the grid
' itself renders from, never a second pass over LogViewerService.GetLogs()
' and never a read from LogFileService's own daily files on disk ("Do not
' export directly from disk").
'
' Never touches a PLC, PollingService, or any live device state - every
' value exported already exists in already-cached LogEntry objects.
Public Class LogExportService

    Private ReadOnly _searchService As LogSearchService

    Public Sub New(searchService As LogSearchService)

        _searchService = searchService

    End Sub

    ' Writes BuildCsv()'s own text to filePath as UTF-8. All CSV content
    ' generation happens in BuildCsv() - this method only owns the file
    ' write and the Success/ErrorMessage/ExportedEntries result.
    Public Function ExportCsv(filePath As String) As LogExportResult

        LoggingService.Instance.LogInfo($"CSV Export Started: {filePath}.", "LogExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(LogExportType.CSV, "Invalid export path.")
            End If

            Dim entries As IReadOnlyList(Of LogEntry) = _searchService.GetCurrentResults()

            If entries.Count = 0 Then
                Return Fail(LogExportType.CSV, "The Log Viewer is empty - nothing to export.")
            End If

            Dim csv As String = BuildCsv(entries)

            File.WriteAllText(filePath, csv, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))

            LoggingService.Instance.LogInfo($"CSV Export Completed: {filePath} ({entries.Count} entries).", "LogExportService")

            Return New LogExportResult With {
                .Success = True,
                .ExportType = LogExportType.CSV,
                .ExportedEntries = entries.Count,
                .FilePath = filePath
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(LogExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(LogExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As Exception

            Return Fail(LogExportType.CSV, ex.Message)

        End Try

    End Function

    ' "Columns: Timestamp, Level, Source, Message, Thread ID."
    Public Function BuildCsv(entries As IReadOnlyList(Of LogEntry)) As String

        Dim builder As New StringBuilder()
        builder.AppendLine("Timestamp,Level,Source,Message,Thread ID")

        For Each entry As LogEntry In entries

            builder.AppendLine(
                $"{entry.Time:yyyy-MM-dd HH:mm:ss.fff},{entry.Severity},{EscapeCsvField(entry.Source)},{EscapeCsvField(entry.Message)},{entry.ThreadId}")

        Next

        Return builder.ToString()

    End Function

    Public Function ExportTxt(filePath As String) As LogExportResult

        LoggingService.Instance.LogInfo($"TXT Export Started: {filePath}.", "LogExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(LogExportType.TXT, "Invalid export path.")
            End If

            Dim entries As IReadOnlyList(Of LogEntry) = _searchService.GetCurrentResults()

            If entries.Count = 0 Then
                Return Fail(LogExportType.TXT, "The Log Viewer is empty - nothing to export.")
            End If

            Dim txt As String = BuildTxt(entries)

            File.WriteAllText(filePath, txt, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))

            LoggingService.Instance.LogInfo($"TXT Export Completed: {filePath} ({entries.Count} entries).", "LogExportService")

            Return New LogExportResult With {
                .Success = True,
                .ExportType = LogExportType.TXT,
                .ExportedEntries = entries.Count,
                .FilePath = filePath
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(LogExportType.TXT, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(LogExportType.TXT, $"File access denied: {ex.Message}")

        Catch ex As Exception

            Return Fail(LogExportType.TXT, ex.Message)

        End Try

    End Function

    ' "Readable plain-text format... 2026-08-04 10:42:18 / [Information] /
    ' [PLCService] / PLC Connected Successfully" - each field on its own
    ' line, one blank line between entries, matching the spec's own
    ' example literally.
    Public Function BuildTxt(entries As IReadOnlyList(Of LogEntry)) As String

        Dim builder As New StringBuilder()

        For Each entry As LogEntry In entries

            builder.AppendLine(entry.Time.ToString("yyyy-MM-dd HH:mm:ss"))
            builder.AppendLine($"[{entry.Severity}]")
            builder.AppendLine($"[{entry.Source}]")
            builder.AppendLine(entry.Message)
            builder.AppendLine()

        Next

        Return builder.ToString()

    End Function

    Public Function ExportPdf(filePath As String) As LogExportResult

        LoggingService.Instance.LogInfo($"PDF Export Started: {filePath}.", "LogExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(LogExportType.PDF, "Invalid export path.")
            End If

            Dim entries As IReadOnlyList(Of LogEntry) = _searchService.GetCurrentResults()

            If entries.Count = 0 Then
                Return Fail(LogExportType.PDF, "The Log Viewer is empty - nothing to export.")
            End If

            Dim document As Document = BuildPdf(entries)

            Dim renderer As New PdfDocumentRenderer() With {
                .Document = document
            }

            renderer.RenderDocument()
            renderer.PdfDocument.Save(filePath)

            LoggingService.Instance.LogInfo($"PDF Export Completed: {filePath} ({entries.Count} entries).", "LogExportService")

            Return New LogExportResult With {
                .Success = True,
                .ExportType = LogExportType.PDF,
                .ExportedEntries = entries.Count,
                .FilePath = filePath
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(LogExportType.PDF, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(LogExportType.PDF, $"File access denied: {ex.Message}")

        Catch ex As Exception

            ' Covers "PDF Generation Failure" - anything MigraDoc/PdfSharp
            ' itself throws while laying out or rendering the document.
            Return Fail(LogExportType.PDF, $"PDF generation failed: {ex.Message}")

        End Try

    End Function

    ' "Title / Generation Date / Export Time / Total Records / Log Table."
    ' Table.Rows(0).HeadingFormat = True repeats the header row on every
    ' page the table flows onto, and each column's fixed Width makes long
    ' Message text wrap automatically - both native to MigraDoc's layout
    ' engine, the same pattern AlarmExportService.BuildPdf() (Sprint 19.3)
    ' already established, reused here rather than a second PDF
    ' implementation.
    Public Function BuildPdf(entries As IReadOnlyList(Of LogEntry)) As Document

        Dim generatedAt As DateTime = DateTime.Now

        Dim document As New Document()
        document.Info.Title = "Log Export"

        Dim section As Section = document.AddSection()
        section.PageSetup.Orientation = Orientation.Landscape
        section.PageSetup.PageFormat = PageFormat.A4
        section.PageSetup.LeftMargin = Unit.FromMillimeter(12)
        section.PageSetup.RightMargin = Unit.FromMillimeter(12)

        Dim titleParagraph As Paragraph = section.AddParagraph("Log Export")
        titleParagraph.Format.Font.Size = 18
        titleParagraph.Format.Font.Bold = True
        titleParagraph.Format.SpaceAfter = 6

        Dim infoParagraph As Paragraph = section.AddParagraph()
        infoParagraph.Format.Font.Size = 9
        infoParagraph.AddText($"Generation Date: {generatedAt:yyyy-MM-dd}")
        infoParagraph.AddLineBreak()
        infoParagraph.AddText($"Export Time: {generatedAt:yyyy-MM-dd HH:mm:ss}")
        infoParagraph.AddLineBreak()
        infoParagraph.AddText($"Total Records: {entries.Count}")
        infoParagraph.Format.SpaceAfter = 10

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(32)) ' Timestamp
        table.AddColumn(Unit.FromMillimeter(22)) ' Level
        table.AddColumn(Unit.FromMillimeter(35)) ' Source
        table.AddColumn(Unit.FromMillimeter(140)) ' Message
        table.AddColumn(Unit.FromMillimeter(20)) ' Thread ID

        Dim headerRow As Row = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Format.Font.Bold = True
        headerRow.Shading.Color = Colors.LightSteelBlue

        Dim headers As String() = {"Timestamp", "Level", "Source", "Message", "Thread"}

        For columnIndex As Integer = 0 To headers.Length - 1
            headerRow.Cells(columnIndex).AddParagraph(headers(columnIndex))
        Next

        For Each entry As LogEntry In entries

            Dim row As Row = table.AddRow()
            row.Cells(0).AddParagraph(entry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff"))
            row.Cells(1).AddParagraph(entry.Severity.ToString())
            row.Cells(2).AddParagraph(If(entry.Source, String.Empty))
            row.Cells(3).AddParagraph(If(entry.Message, String.Empty))
            row.Cells(4).AddParagraph(entry.ThreadId.ToString())

        Next

        Return document

    End Function

    Private Function Fail(exportType As LogExportType, errorMessage As String) As LogExportResult

        LoggingService.Instance.LogError($"Export Failed: {errorMessage}", "LogExportService")

        Return New LogExportResult With {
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
