Imports System.IO
Imports System.Text
Imports System.Windows.Forms.DataVisualization.Charting

' Sprint 17.7: handles all Trend export logic - CSV and PNG. TrendControl
' only ever invokes ExportCsv()/ExportChartImage() and shows the returned
' TrendExportResult in a MessageBox; it never builds CSV text or touches a
' file stream itself ("TrendExportService handles all export logic.
' TrendControl only invokes export operations").
'
' Reuses the existing Trend data exactly as it already exists:
' - TrendService.GetSeries()/GetPoints() (itself a pass-through to
'   TrendHistoryService's circular buffers) supplies every TrendPoint -
'   never a second copy of the History Buffer, never a regenerated point.
' - TrendTimeRangeService.GetVisiblePoints() supplies the same time-window
'   filtering TrendControl's own chart rendering already uses, so "export
'   only the currently visible Trend data" and "export only the currently
'   selected Time Range" both fall out of calling the exact same method the
'   chart itself calls to decide what to draw.
' - TagRepository.GetById() supplies each Tag's DataType for the CSV's
'   "Data Type" column - never a second Tag store.
' - The Chart control itself (chtTrend) is passed in by TrendControl for
'   PNG export - this class never constructs or redraws a Chart; it only
'   calls Chart.SaveImage() on the exact instance the operator is already
'   looking at.
'
' Never touches a PLC, PollingService, or WatchMonitoringService - every
' value exported already exists in the History Buffer from some earlier
' polling cycle.
Public Class TrendExportService

    Private ReadOnly _trendService As TrendService
    Private ReadOnly _timeRangeService As TrendTimeRangeService
    Private ReadOnly _tagRepository As TagRepository

    Public Sub New(trendService As TrendService, timeRangeService As TrendTimeRangeService, tagRepository As TagRepository)

        _trendService = trendService
        _timeRangeService = timeRangeService
        _tagRepository = tagRepository

    End Sub

    ' Writes BuildCsv()'s own text to filePath as UTF-8. All CSV content
    ' generation happens in BuildCsv() - this method only owns the file
    ' write and the Success/ErrorMessage/ExportedPoints result.
    Public Function ExportCsv(filePath As String) As TrendExportResult

        LoggingService.Instance.LogInfo($"CSV export started: {filePath}.", "TrendExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(TrendExportType.CSV, "Invalid export path.")
            End If

            Dim visibleSeries As List(Of TrendSeries) = GetVisibleSeries()

            If visibleSeries.Count = 0 Then
                Return Fail(TrendExportType.CSV, "No visible Trend data to export.")
            End If

            Dim csv As String = BuildCsv()

            ' BuildCsv() always writes exactly one header row - more than
            ' one line means at least one TrendPoint row was written too.
            Dim rowCount As Integer = csv.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries).Length - 1

            If rowCount <= 0 Then
                Return Fail(TrendExportType.CSV, "No visible Trend data to export.")
            End If

            File.WriteAllText(filePath, csv, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))

            LoggingService.Instance.LogInfo($"CSV export completed: {filePath} ({rowCount} points).", "TrendExportService")

            Return New TrendExportResult With {
                .Success = True,
                .ExportedPoints = rowCount,
                .FilePath = filePath,
                .ExportType = TrendExportType.CSV
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(TrendExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(TrendExportType.CSV, $"File access denied: {ex.Message}")

        Catch ex As Exception

            Return Fail(TrendExportType.CSV, ex.Message)

        End Try

    End Function

    ' Builds the CSV text for every currently visible Trend Series, within
    ' the currently selected Time Range only - never the full History
    ' Buffer, and never a hidden Series.
    Public Function BuildCsv() As String

        Dim rows As New List(Of (Timestamp As DateTime, TagName As String, Value As Double, DataType As String, SeriesName As String))

        For Each series As TrendSeries In GetVisibleSeries()

            Dim allPoints As IReadOnlyList(Of TrendPoint) = _trendService.GetPoints(series.TagId)
            Dim visiblePoints As List(Of TrendPoint) = _timeRangeService.GetVisiblePoints(series.TagId, allPoints)

            Dim tag As Tag = _tagRepository.GetById(series.TagId)
            Dim dataType As String = If(tag IsNot Nothing, tag.DataType, "Unknown")

            For Each point As TrendPoint In visiblePoints

                rows.Add((point.Timestamp, series.TagName, point.Value, dataType, series.TagId.ToString()))

            Next

        Next

        ' Chronological across every Series combined, rather than grouped
        ' by Series - a natural reading order for a multi-Tag Trend export.
        rows.Sort(Function(a, b) a.Timestamp.CompareTo(b.Timestamp))

        Dim builder As New StringBuilder()
        builder.AppendLine("Timestamp,Tag Name,Value,Data Type,Series Name")

        For Each row In rows

            builder.AppendLine(
                $"{row.Timestamp:yyyy-MM-dd HH:mm:ss.fff},{EscapeCsvField(row.TagName)},{row.Value.ToString(Globalization.CultureInfo.InvariantCulture)},{EscapeCsvField(row.DataType)},{row.SeriesName}")

        Next

        Return builder.ToString()

    End Function

    ' Exports the Chart control exactly as currently displayed - Chart,
    ' Legend, Axis Labels, and Gridlines are all already part of chart's own
    ' rendering, so SaveChartImage() (a thin wrapper around
    ' Chart.SaveImage()) reproduces all four without any extra drawing
    ' code. Never redraws or reconfigures the chart first - "Do not redraw
    ' the chart. Export exactly the current visualization."
    Public Function ExportChartImage(chart As Chart, filePath As String) As TrendExportResult

        LoggingService.Instance.LogInfo($"PNG export started: {filePath}.", "TrendExportService")

        Try

            If String.IsNullOrWhiteSpace(filePath) Then
                Return Fail(TrendExportType.PNG, "Invalid export path.")
            End If

            If chart Is Nothing OrElse chart.ChartAreas.Count = 0 Then
                Return Fail(TrendExportType.PNG, "Chart unavailable.")
            End If

            Dim visibleSeriesCount As Integer = 0

            For Each chartSeries As Series In chart.Series
                If chartSeries.Enabled Then
                    visibleSeriesCount += 1
                End If
            Next

            If visibleSeriesCount = 0 Then
                Return Fail(TrendExportType.PNG, "No visible Trend data to export.")
            End If

            SaveChartImage(chart, filePath)

            LoggingService.Instance.LogInfo($"PNG export completed: {filePath}.", "TrendExportService")

            Return New TrendExportResult With {
                .Success = True,
                .ExportedPoints = 0,
                .FilePath = filePath,
                .ExportType = TrendExportType.PNG
            }

        Catch ex As UnauthorizedAccessException

            Return Fail(TrendExportType.PNG, $"File access denied: {ex.Message}")

        Catch ex As IOException

            Return Fail(TrendExportType.PNG, $"File access denied: {ex.Message}")

        Catch ex As Exception

            Return Fail(TrendExportType.PNG, ex.Message)

        End Try

    End Function

    ' The one call that ever writes the chart image - reuses
    ' Chart.SaveImage() directly (ChartImageFormat.Png), matching "Reuse
    ' Chart.SaveImage(). Do not redraw the chart."
    Public Sub SaveChartImage(chart As Chart, filePath As String)

        chart.SaveImage(filePath, ChartImageFormat.Png)

    End Sub

    ' Only currently Visible Series count for either export - "Hidden
    ' Series are not exported."
    Private Function GetVisibleSeries() As List(Of TrendSeries)

        Dim result As New List(Of TrendSeries)

        For Each series As TrendSeries In _trendService.GetSeries()

            If series.Visible Then
                result.Add(series)
            End If

        Next

        Return result

    End Function

    ' Wraps a value that itself might contain a comma or quote in double
    ' quotes (doubling any embedded quote) - Tag Name/Data Type are
    ' free-text fields elsewhere in the app and are never guaranteed to be
    ' comma-free.
    Private Function EscapeCsvField(value As String) As String

        If value Is Nothing Then
            Return String.Empty
        End If

        If value.Contains(",") OrElse value.Contains(""""c) OrElse value.Contains(vbLf) Then
            Return """" & value.Replace("""", """""") & """"
        End If

        Return value

    End Function

    Private Function Fail(exportType As TrendExportType, errorMessage As String) As TrendExportResult

        LoggingService.Instance.LogError($"Export failed: {errorMessage}", "TrendExportService")

        Return New TrendExportResult With {
            .Success = False,
            .ExportedPoints = 0,
            .ExportType = exportType,
            .ErrorMessage = errorMessage
        }

    End Function

End Class
