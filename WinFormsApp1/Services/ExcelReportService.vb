Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports ClosedXML.Excel

''' <summary>
''' Sprint 25.2: Excel Report Export Service using ClosedXML.
''' Asynchronously builds and exports rich Excel (.xlsx) workbooks for Alarm History,
''' Runtime Statistics, PLC Status, Tag Read History, Tag Write History, and Historical Analytics.
''' Workbooks include metadata headers, KPI summary sections, formatted Excel tables,
''' frozen header rows, and auto-adjusted column widths.
''' </summary>
Public Class ExcelReportService

    Private ReadOnly _alarmRepository As AlarmRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository

    Public Sub New(alarmRepository As AlarmRepository,
                   runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   tagReadHistoryRepository As TagReadHistoryRepository,
                   tagWriteHistoryRepository As TagWriteHistoryRepository,
                   historicalAnalyticsService As HistoricalAnalyticsService,
                   plcConnectionManager As PLCConnectionManager,
                   Optional tagRepository As TagRepository = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing,
                   Optional connectionHistoryRepository As ConnectionHistoryRepository = Nothing)

        _alarmRepository = alarmRepository
        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository
        _historicalAnalyticsService = historicalAnalyticsService
        _plcConnectionManager = plcConnectionManager
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _connectionHistoryRepository = connectionHistoryRepository

    End Sub

    ''' <summary>
    ''' Asynchronously generates an Excel (.xlsx) report based on provided options.
    ''' Runs on a background task so UI and PLC polling are never blocked.
    ''' </summary>
    Public Async Function GenerateReportAsync(options As ExcelReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If options Is Nothing Then
            Return (False, String.Empty, "Report options cannot be null.")
        End If

        Dim targetPath As String
        Try
            targetPath = options.ResolveFilePath()
        Catch ex As Exception
            Return (False, String.Empty, $"Invalid output path: {ex.Message}")
        End Try

        If File.Exists(targetPath) AndAlso Not options.OverwriteExisting Then
            Return (False, targetPath, "Target file already exists. Overwrite confirmation required.")
        End If

        Return Await Task.Run(
            Function()
                Try
                    LoggingService.Instance.LogInfo($"Starting Excel report generation ({options.ReportType}): {targetPath}", "ExcelReportService")

                    Using workbook As New XLWorkbook()
                        BuildWorkbook(workbook, options)
                        workbook.SaveAs(targetPath)
                    End Using

                    LoggingService.Instance.LogInfo($"Excel report generated successfully: {targetPath}", "ExcelReportService")
                    Return (True, targetPath, String.Empty)

                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "ExcelReportService")
                    Return (False, targetPath, $"Excel export failed: {ex.Message}")
                End Try
            End Function)

    End Function

    Private Sub BuildWorkbook(workbook As XLWorkbook, options As ExcelReportOptions)

        Dim reportTitle As String = If(Not String.IsNullOrWhiteSpace(options.Title), options.Title, GetDefaultTitle(options.ReportType))
        Dim sheetName As String = CleanSheetName(reportTitle)

        Dim ws = workbook.Worksheets.Add(sheetName)

        ' Header Metadata Section
        ws.Cell(1, 1).Value = options.CompanyName
        ws.Cell(1, 1).Style.Font.Bold = True
        ws.Cell(1, 1).Style.Font.FontSize = 10
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.DarkGray

        ws.Cell(2, 1).Value = reportTitle
        ws.Cell(2, 1).Style.Font.Bold = True
        ws.Cell(2, 1).Style.Font.FontSize = 16
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.Navy

        ws.Cell(3, 1).Value = $"Generation Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
        ws.Cell(3, 1).Style.Font.FontSize = 9
        ws.Cell(3, 1).Style.Font.FontColor = XLColor.DimGray

        Dim dateRangeStr As String = "All Time"
        If options.StartDate.HasValue AndAlso options.EndDate.HasValue Then
            dateRangeStr = $"{options.StartDate.Value:yyyy-MM-dd HH:mm} to {options.EndDate.Value:yyyy-MM-dd HH:mm}"
        ElseIf options.StartDate.HasValue Then
            dateRangeStr = $"From {options.StartDate.Value:yyyy-MM-dd HH:mm}"
        ElseIf options.EndDate.HasValue Then
            dateRangeStr = $"Until {options.EndDate.Value:yyyy-MM-dd HH:mm}"
        End If

        ws.Cell(4, 1).Value = $"Selected Date Range: {dateRangeStr}"
        ws.Cell(4, 1).Style.Font.FontSize = 9
        ws.Cell(4, 1).Style.Font.FontColor = XLColor.DimGray

        ' Build content per report type
        Select Case options.ReportType
            Case PdfReportType.AlarmHistory
                BuildAlarmHistorySheet(ws, options)
            Case PdfReportType.RuntimeStatistics
                BuildRuntimeStatisticsSheet(ws, options)
            Case PdfReportType.PlcStatus
                BuildPlcStatusSheet(ws, options)
            Case PdfReportType.TagReadHistory
                BuildTagReadHistorySheet(ws, options)
            Case PdfReportType.TagWriteHistory
                BuildTagWriteHistorySheet(ws, options)
            Case PdfReportType.HistoricalAnalytics
                BuildHistoricalAnalyticsSheet(ws, options)
            Case PdfReportType.SystemHealth
                BuildSystemHealthSheet(ws, options)
        End Select

        ' Adjust columns to content
        ws.Columns().AdjustToContents()

    End Sub

    Private Function CleanSheetName(name As String) As String

        If String.IsNullOrWhiteSpace(name) Then Return "Report"
        Dim clean = name.Replace(":", "").Replace("\", "").Replace("/", "").Replace("?", "").Replace("*", "").Replace("[", "").Replace("]", "")
        If clean.Length > 30 Then clean = clean.Substring(0, 30)
        Return clean

    End Function

    Private Function GetDefaultTitle(type As PdfReportType) As String

        Select Case type
            Case PdfReportType.AlarmHistory : Return "Alarm History"
            Case PdfReportType.RuntimeStatistics : Return "Runtime Statistics"
            Case PdfReportType.PlcStatus : Return "PLC Status"
            Case PdfReportType.TagReadHistory : Return "Tag Read History"
            Case PdfReportType.TagWriteHistory : Return "Tag Write History"
            Case PdfReportType.HistoricalAnalytics : Return "Historical Analytics"
            Case PdfReportType.SystemHealth : Return "System Health"
            Case Else : Return "System Report"
        End Select

    End Function

    ' 1. Alarm History Sheet
    Private Sub BuildAlarmHistorySheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim alarms = _alarmRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso alarms.Count > options.MaxRecords Then
            alarms = alarms.Take(options.MaxRecords).ToList()
        End If

        Dim activeCount As Integer = alarms.Where(Function(a) a.ClearedTime Is Nothing).Count()
        Dim clearedCount As Integer = alarms.Where(Function(a) a.ClearedTime IsNot Nothing).Count()

        ' KPI Summary
        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Total Alarms: {alarms.Count} | Active: {activeCount} | Cleared: {clearedCount}"
        ws.Cell(7, 1).Style.Font.FontSize = 9

        ' Table Headers (Row 9)
        Dim headerRow = 9
        Dim headers = New String() {"Raised Time", "Cleared Time", "Severity", "State", "Alarm Name", "Message"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        ' Data Rows
        Dim currentRow = headerRow + 1
        For Each a In alarms
            ws.Cell(currentRow, 1).Value = a.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss")
            ws.Cell(currentRow, 2).Value = If(a.ClearedTime.HasValue, a.ClearedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
            ws.Cell(currentRow, 3).Value = a.Severity.ToString()
            ws.Cell(currentRow, 4).Value = a.State.ToString()
            ws.Cell(currentRow, 5).Value = If(a.AlarmName, "")
            ws.Cell(currentRow, 6).Value = If(a.Message, "")
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("AlarmHistoryTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 2. Runtime Statistics Sheet
    Private Sub BuildRuntimeStatisticsSheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim stats = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso stats.Count > options.MaxRecords Then
            stats = stats.Take(options.MaxRecords).ToList()
        End If

        Dim avgCpu As Double = If(stats.Count > 0, Math.Round(stats.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).DefaultIfEmpty(0.0).Average(), 2), 0.0)
        Dim avgMem As Double = If(stats.Count > 0, Math.Round(stats.Where(Function(s) s.MemoryUsageMB.HasValue).Select(Function(s) s.MemoryUsageMB.Value).DefaultIfEmpty(0.0).Average(), 2), 0.0)

        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Total Snapshots: {stats.Count} | Avg CPU: {avgCpu}% | Avg Memory: {avgMem} MB"
        ws.Cell(7, 1).Style.Font.FontSize = 9

        Dim headerRow = 9
        Dim headers = New String() {"Timestamp", "CPU Usage (%)", "Memory (MB)", "Active Threads", "Connected PLCs", "Active Alarms"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each s In stats
            ws.Cell(currentRow, 1).Value = s.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
            ws.Cell(currentRow, 2).Value = If(s.CpuUsage.HasValue, s.CpuUsage.Value, 0.0)
            ws.Cell(currentRow, 3).Value = If(s.MemoryUsageMB.HasValue, s.MemoryUsageMB.Value, 0.0)
            ws.Cell(currentRow, 4).Value = If(s.ThreadCount.HasValue, s.ThreadCount.Value, 0)
            ws.Cell(currentRow, 5).Value = s.ConnectedPLCCount
            ws.Cell(currentRow, 6).Value = s.ActiveAlarmCount
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("RuntimeStatsTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 3. PLC Status Sheet
    Private Sub BuildPlcStatusSheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim reportService As New PlcInformationReportService(_plcConnectionManager, _tagRepository, _connectionHistoryRepository, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim reportOpts As New PlcInformationReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = reportService.CalculateStatistics(reportOpts)

        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Total Configured PLCs: {stats.TotalPlcCount} | Connected: {stats.ConnectedPlcCount} | Disconnected: {stats.DisconnectedPlcCount} | Connection Rate: {stats.ConnectionRate}%"
        ws.Cell(7, 1).Style.Font.FontSize = 9
        ws.Cell(8, 1).Value = $"Total Configured Tags: {stats.TotalConfiguredTags} | Enabled: {stats.EnabledTagsCount} | Disabled: {stats.DisabledTagsCount}"
        ws.Cell(8, 1).Style.Font.FontSize = 9

        Dim headerRow = 10
        Dim headers = New String() {"PLC Name", "CPU Type", "IP Address", "Rack", "Slot", "Firmware", "Connection Status", "Total Tags", "Enabled Tags", "Disabled Tags", "Last Connection Time"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each item In stats.PlcSummaries
            ws.Cell(currentRow, 1).Value = If(item.Name, "PLC")
            ws.Cell(currentRow, 2).Value = If(item.CpuType, "-")
            ws.Cell(currentRow, 3).Value = If(item.IpAddress, "-")
            ws.Cell(currentRow, 4).Value = item.Rack
            ws.Cell(currentRow, 5).Value = item.Slot
            ws.Cell(currentRow, 6).Value = If(item.FirmwareVersion, "V1.0")
            ws.Cell(currentRow, 7).Value = If(item.IsConnected, "Connected", "Disconnected")
            ws.Cell(currentRow, 8).Value = item.TotalTags
            ws.Cell(currentRow, 9).Value = item.EnabledTags
            ws.Cell(currentRow, 10).Value = item.DisabledTags
            ws.Cell(currentRow, 11).Value = If(item.LastConnectionTime.HasValue, item.LastConnectionTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("PlcStatusTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 4. Tag Read History Sheet
    Private Sub BuildTagReadHistorySheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim reads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso reads.Count > options.MaxRecords Then
            reads = reads.Take(options.MaxRecords).ToList()
        End If

        Dim successCount As Integer = reads.Where(Function(r) r.Quality = TagReadQuality.Good).Count()

        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Total Read Ops: {reads.Count} | Good Quality: {successCount}"
        ws.Cell(7, 1).Style.Font.FontSize = 9

        Dim headerRow = 9
        Dim headers = New String() {"Timestamp", "Tag Name", "Address", "Value", "Quality", "Duration (ms)"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each r In reads
            ws.Cell(currentRow, 1).Value = r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
            ws.Cell(currentRow, 2).Value = If(r.TagName, "")
            ws.Cell(currentRow, 3).Value = If(r.Address, "")
            ws.Cell(currentRow, 4).Value = If(r.Value IsNot Nothing, r.Value.ToString(), "")
            ws.Cell(currentRow, 5).Value = r.Quality.ToString()
            ws.Cell(currentRow, 6).Value = r.ReadDurationMs
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("TagReadTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 5. Tag Write History Sheet
    Private Sub BuildTagWriteHistorySheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim writes = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso writes.Count > options.MaxRecords Then
            writes = writes.Take(options.MaxRecords).ToList()
        End If

        Dim successCount As Integer = writes.Where(Function(w) w.Success).Count()

        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Total Write Ops: {writes.Count} | Successful: {successCount}"
        ws.Cell(7, 1).Style.Font.FontSize = 9

        Dim headerRow = 9
        Dim headers = New String() {"Timestamp", "Tag Name", "Address", "Previous Value", "New Value", "Status", "User"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each w In writes
            ws.Cell(currentRow, 1).Value = w.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
            ws.Cell(currentRow, 2).Value = If(w.TagName, "")
            ws.Cell(currentRow, 3).Value = If(w.Address, "")
            ws.Cell(currentRow, 4).Value = If(w.PreviousValue IsNot Nothing, w.PreviousValue.ToString(), "")
            ws.Cell(currentRow, 5).Value = If(w.NewValue IsNot Nothing, w.NewValue.ToString(), "")
            ws.Cell(currentRow, 6).Value = If(w.Success, "Success", "Failed")
            ws.Cell(currentRow, 7).Value = If(w.Username, "")
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("TagWriteTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 6. Historical Analytics Sheet
    Private Sub BuildHistoricalAnalyticsSheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim runtimeResult = _historicalAnalyticsService.AnalyzeRuntimeHistory(startDt, endDt)
        Dim tagReads = _historicalAnalyticsService.AnalyzeAllTagReads(startDt, endDt)

        ws.Cell(6, 1).Value = "SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Runtime Samples: {runtimeResult.SampleCount} | Avg CPU: {runtimeResult.AverageCpuUsage.GetValueOrDefault(0.0):F2}% | Tag Types Analyzed: {tagReads.Count}"
        ws.Cell(7, 1).Style.Font.FontSize = 9

        Dim headerRow = 9
        Dim headers = New String() {"Tag Name", "Total Reads", "Successful Reads", "Avg Duration (ms)", "Last Read Time"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each tr In tagReads
            ws.Cell(currentRow, 1).Value = If(tr.TagName, "")
            ws.Cell(currentRow, 2).Value = tr.TotalReadCount
            ws.Cell(currentRow, 3).Value = tr.SuccessfulReadCount
            ws.Cell(currentRow, 4).Value = If(tr.AverageReadDurationMs.HasValue, Math.Round(tr.AverageReadDurationMs.Value, 2), 0.0)
            ws.Cell(currentRow, 5).Value = If(tr.LastReadTime.HasValue, tr.LastReadTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("HistoricalAnalyticsTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

    ' 7. System Health Sheet
    Private Sub BuildSystemHealthSheet(ws As IXLWorksheet, options As ExcelReportOptions)

        Dim healthService As New SystemHealthReportService(_runtimeStatisticsRepository, _connectionHistoryRepository, _alarmRepository, _plcConnectionManager, _historicalAnalyticsService, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim healthOpts As New SystemHealthReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = healthService.CalculateStatistics(healthOpts)

        ws.Cell(6, 1).Value = "OVERALL SYSTEM HEALTH SUMMARY"
        ws.Cell(6, 1).Style.Font.Bold = True
        ws.Cell(6, 1).Style.Font.FontSize = 10
        ws.Cell(7, 1).Value = $"Health Score: {stats.HealthScore:F2} / 100.00 | Status: {stats.HealthStatus}"
        ws.Cell(7, 1).Style.Font.FontSize = 9
        ws.Cell(8, 1).Value = $"Runtime (30%): {stats.RuntimePerformanceScore:F2}% | Comm (30%): {stats.CommunicationReliabilityScore:F2}% | PLC (20%): {stats.PlcAvailabilityScore:F2}% | Alarm (20%): {stats.AlarmConditionScore:F2}%"
        ws.Cell(8, 1).Style.Font.FontSize = 9

        Dim headerRow = 10
        Dim headers = New String() {"Subsystem Category", "Weight (%)", "Score", "Health Status", "Metric Summary", "Details"}

        For col = 0 To headers.Length - 1
            ws.Cell(headerRow, col + 1).Value = headers(col)
        Next

        Dim currentRow = headerRow + 1
        For Each cat In stats.CategorySummaries
            ws.Cell(currentRow, 1).Value = If(cat.CategoryName, "")
            ws.Cell(currentRow, 2).Value = cat.WeightPercent
            ws.Cell(currentRow, 3).Value = cat.CategoryScore
            ws.Cell(currentRow, 4).Value = If(cat.HealthStatus, "")
            ws.Cell(currentRow, 5).Value = If(cat.MetricValueStr, "")
            ws.Cell(currentRow, 6).Value = If(cat.SummaryText, "")
            currentRow += 1
        Next

        Dim lastRow = Math.Max(headerRow + 1, currentRow - 1)
        Dim range = ws.Range(headerRow, 1, lastRow, headers.Length)
        Dim table = range.CreateTable("SystemHealthTable")
        table.Theme = XLTableTheme.TableStyleMedium2

        ws.SheetView.FreezeRows(headerRow)

    End Sub

End Class
