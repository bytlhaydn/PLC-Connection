Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports MigraDoc.DocumentObjectModel
Imports MigraDoc.DocumentObjectModel.Tables
Imports MigraDoc.Rendering

''' <summary>
''' Sprint 25.1: PDF Report Generation Service.
''' Asynchronously builds and renders PDF reports for Alarm History, Runtime Statistics,
''' PLC Status, Tag Read History, Tag Write History, and Historical Analytics using MigraDoc/PdfSharp.
''' Includes headers, footers with page numbers, KPI summaries, and formatted data tables.
''' </summary>
Public Class PdfReportService

    Private ReadOnly _alarmRepository As AlarmRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository

    Shared Sub New()
        Try
            If PdfSharp.Fonts.GlobalFontSettings.FontResolver Is Nothing Then
                PdfSharp.Fonts.GlobalFontSettings.FontResolver = New AppFontResolver()
            End If
        Catch ex As Exception
            ' FontResolver already initialized
        End Try
    End Sub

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
    ''' Asynchronously generates a PDF report based on the provided options.
    ''' Runs on a background task so UI and PLC monitoring are never blocked.
    ''' </summary>
    Public Async Function GenerateReportAsync(options As PdfReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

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
                    LoggingService.Instance.LogInfo($"Starting PDF report generation ({options.ReportType}): {targetPath}", "PdfReportService")

                    Dim doc As Document = BuildDocument(options)

                    Dim renderer As New PdfDocumentRenderer()
                    renderer.Document = doc
                    renderer.RenderDocument()

                    renderer.PdfDocument.Save(targetPath)

                    LoggingService.Instance.LogInfo($"PDF report generated successfully: {targetPath}", "PdfReportService")
                    Return (True, targetPath, String.Empty)

                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "PdfReportService")
                    Return (False, targetPath, $"PDF generation failed: {ex.Message}")
                End Try
            End Function)

    End Function

    Private Function BuildDocument(options As PdfReportOptions) As Document

        Dim doc As New Document()
        Dim reportTitle As String = If(Not String.IsNullOrWhiteSpace(options.Title), options.Title, GetDefaultTitle(options.ReportType))
        doc.Info.Title = reportTitle
        doc.Info.Author = options.CompanyName

        DefineStyles(doc)

        Dim section As Section = doc.AddSection()
        section.PageSetup.Orientation = Orientation.Landscape
        section.PageSetup.PageFormat = PageFormat.A4
        section.PageSetup.LeftMargin = Unit.FromMillimeter(12)
        section.PageSetup.RightMargin = Unit.FromMillimeter(12)
        section.PageSetup.TopMargin = Unit.FromMillimeter(15)
        section.PageSetup.BottomMargin = Unit.FromMillimeter(15)

        ' Header Content
        Dim companyPara As Paragraph = section.AddParagraph(options.CompanyName)
        companyPara.Format.Font.Size = 10
        companyPara.Format.Font.Bold = True
        companyPara.Format.Font.Color = Colors.DarkSlateGray

        Dim titlePara As Paragraph = section.AddParagraph(reportTitle)
        titlePara.Format.Font.Size = 18
        titlePara.Format.Font.Bold = True
        titlePara.Format.Font.Color = Colors.Navy
        titlePara.Format.SpaceAfter = 6

        Dim metaPara As Paragraph = section.AddParagraph()
        metaPara.Format.Font.Size = 9
        metaPara.Format.Font.Color = Colors.DimGray
        metaPara.AddText($"Generation Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        metaPara.AddLineBreak()

        Dim dateRangeStr As String = "All Time"
        If options.StartDate.HasValue AndAlso options.EndDate.HasValue Then
            dateRangeStr = $"{options.StartDate.Value:yyyy-MM-dd HH:mm} to {options.EndDate.Value:yyyy-MM-dd HH:mm}"
        ElseIf options.StartDate.HasValue Then
            dateRangeStr = $"From {options.StartDate.Value:yyyy-MM-dd HH:mm}"
        ElseIf options.EndDate.HasValue Then
            dateRangeStr = $"Until {options.EndDate.Value:yyyy-MM-dd HH:mm}"
        End If

        metaPara.AddText($"Selected Date Range: {dateRangeStr}")
        metaPara.Format.SpaceAfter = 12

        ' Populate report content per type
        Select Case options.ReportType
            Case PdfReportType.AlarmHistory
                BuildAlarmHistoryReport(section, options)
            Case PdfReportType.RuntimeStatistics
                BuildRuntimeStatisticsReport(section, options)
            Case PdfReportType.PlcStatus
                BuildPlcStatusReport(section, options)
            Case PdfReportType.TagReadHistory
                BuildTagReadHistoryReport(section, options)
            Case PdfReportType.TagWriteHistory
                BuildTagWriteHistoryReport(section, options)
            Case PdfReportType.HistoricalAnalytics
                BuildHistoricalAnalyticsReport(section, options)
            Case PdfReportType.SystemHealth
                BuildSystemHealthReport(section, options)
        End Select

        ' Footer Configuration (Page Numbers)
        Dim footer As HeaderFooter = section.Footers.Primary
        Dim footerPara As Paragraph = footer.AddParagraph()
        footerPara.Format.Font.Size = 8
        footerPara.Format.Font.Color = Colors.Gray

        footerPara.AddText($"{options.CompanyName}  |  {reportTitle}")
        footerPara.AddTab()
        footerPara.AddTab()
        footerPara.AddText("Page ")
        footerPara.AddPageField()
        footerPara.AddText(" of ")
        footerPara.AddNumPagesField()

        Return doc

    End Function

    Private Sub DefineStyles(doc As Document)

        Dim normalStyle = doc.Styles("Normal")
        normalStyle.Font.Name = "Arial"
        normalStyle.Font.Size = 9

        Dim headerStyle = doc.Styles.AddStyle("TableHeader", "Normal")
        headerStyle.Font.Bold = True
        headerStyle.Font.Color = Colors.White
        headerStyle.ParagraphFormat.Alignment = ParagraphAlignment.Left

    End Sub

    Private Function GetDefaultTitle(type As PdfReportType) As String

        Select Case type
            Case PdfReportType.AlarmHistory : Return "Alarm History Report"
            Case PdfReportType.RuntimeStatistics : Return "Runtime Statistics Report"
            Case PdfReportType.PlcStatus : Return "PLC System Status Report"
            Case PdfReportType.TagReadHistory : Return "Tag Read History Report"
            Case PdfReportType.TagWriteHistory : Return "Tag Write History Report"
            Case PdfReportType.HistoricalAnalytics : Return "Historical System Analytics Report"
            Case PdfReportType.SystemHealth : Return "System Health & Performance Report"
            Case Else : Return "System Activity Report"
        End Select

    End Function

    ' 1. Alarm History Report
    Private Sub BuildAlarmHistoryReport(section As Section, options As PdfReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim alarms = _alarmRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso alarms.Count > options.MaxRecords Then
            alarms = alarms.Take(options.MaxRecords).ToList()
        End If

        Dim activeCount As Integer = alarms.Where(Function(a) a.ClearedTime Is Nothing).Count()
        Dim clearedCount As Integer = alarms.Where(Function(a) a.ClearedTime IsNot Nothing).Count()
        Dim criticalCount As Integer = alarms.Where(Function(a) a.Severity = AlarmSeverity.Error).Count()
        Dim warningCount As Integer = alarms.Where(Function(a) a.Severity = AlarmSeverity.Warning).Count()

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Summary Statistics", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Alarms: {alarms.Count}    Active: {activeCount}    Cleared: {clearedCount}    Critical: {criticalCount}    Warning: {warningCount}")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(35)) ' Raised Time
        table.AddColumn(Unit.FromMillimeter(35)) ' Cleared Time
        table.AddColumn(Unit.FromMillimeter(25)) ' Severity
        table.AddColumn(Unit.FromMillimeter(25)) ' State
        table.AddColumn(Unit.FromMillimeter(45)) ' Alarm Name
        table.AddColumn(Unit.FromMillimeter(105)) ' Message

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Raised Time").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("Cleared Time").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Severity").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("State").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Alarm Name").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Message").Format.Font.Color = Colors.White

        For Each a In alarms
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(a.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"))
            row.Cells(1).AddParagraph(If(a.ClearedTime.HasValue, a.ClearedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-"))
            row.Cells(2).AddParagraph(a.Severity.ToString())
            row.Cells(3).AddParagraph(a.State.ToString())
            row.Cells(4).AddParagraph(If(a.AlarmName, ""))
            row.Cells(5).AddParagraph(If(a.Message, ""))
        Next

    End Sub

    ' 2. Runtime Statistics Report
    Private Sub BuildRuntimeStatisticsReport(section As Section, options As PdfReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim stats = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso stats.Count > options.MaxRecords Then
            stats = stats.Take(options.MaxRecords).ToList()
        End If

        Dim avgCpu As Double = If(stats.Count > 0, Math.Round(stats.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).DefaultIfEmpty(0.0).Average(), 2), 0.0)
        Dim avgMem As Double = If(stats.Count > 0, Math.Round(stats.Where(Function(s) s.MemoryUsageMB.HasValue).Select(Function(s) s.MemoryUsageMB.Value).DefaultIfEmpty(0.0).Average(), 2), 0.0)

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Runtime Health Summary", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Snapshots: {stats.Count}    Average CPU Usage: {avgCpu}%    Average Memory Usage: {avgMem} MB")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(45)) ' Timestamp
        table.AddColumn(Unit.FromMillimeter(40)) ' CPU Usage
        table.AddColumn(Unit.FromMillimeter(45)) ' Memory (MB)
        table.AddColumn(Unit.FromMillimeter(45)) ' Threads
        table.AddColumn(Unit.FromMillimeter(45)) ' Connected PLCs
        table.AddColumn(Unit.FromMillimeter(50)) ' Active Alarms

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Timestamp").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("CPU Usage (%)").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Memory (MB)").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Active Threads").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Connected PLCs").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Active Alarms").Format.Font.Color = Colors.White

        For Each s In stats
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(s.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))
            row.Cells(1).AddParagraph(If(s.CpuUsage.HasValue, $"{s.CpuUsage.Value:F2} %", "-"))
            row.Cells(2).AddParagraph(If(s.MemoryUsageMB.HasValue, $"{s.MemoryUsageMB.Value:F2} MB", "-"))
            row.Cells(3).AddParagraph(If(s.ThreadCount.HasValue, s.ThreadCount.Value.ToString(), "-"))
            row.Cells(4).AddParagraph(s.ConnectedPLCCount.ToString())
            row.Cells(5).AddParagraph(s.ActiveAlarmCount.ToString())
        Next

    End Sub

    ' 3. PLC Status Report
    Private Sub BuildPlcStatusReport(section As Section, options As PdfReportOptions)

        Dim reportService As New PlcInformationReportService(_plcConnectionManager, _tagRepository, _connectionHistoryRepository, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim reportOpts As New PlcInformationReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = reportService.CalculateStatistics(reportOpts)

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("PLC Hardware & Tag Inventory Summary", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Configured PLCs: {stats.TotalPlcCount}    Connected: {stats.ConnectedPlcCount}    Disconnected: {stats.DisconnectedPlcCount}    Connection Rate: {stats.ConnectionRate}%")
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Configured Tags: {stats.TotalConfiguredTags}    Enabled: {stats.EnabledTagsCount}    Disabled: {stats.DisabledTagsCount}")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(32)) ' PLC Name
        table.AddColumn(Unit.FromMillimeter(22)) ' CPU Type
        table.AddColumn(Unit.FromMillimeter(30)) ' IP Address
        table.AddColumn(Unit.FromMillimeter(20)) ' Rack / Slot
        table.AddColumn(Unit.FromMillimeter(20)) ' Firmware
        table.AddColumn(Unit.FromMillimeter(28)) ' Connection Status
        table.AddColumn(Unit.FromMillimeter(20)) ' Total Tags
        table.AddColumn(Unit.FromMillimeter(22)) ' Enabled Tags
        table.AddColumn(Unit.FromMillimeter(22)) ' Disabled Tags
        table.AddColumn(Unit.FromMillimeter(37)) ' Last Connection Time

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("PLC Name").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("CPU Type").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("IP Address").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Rack / Slot").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Firmware").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Connection Status").Format.Font.Color = Colors.White
        headerRow.Cells(6).AddParagraph("Total Tags").Format.Font.Color = Colors.White
        headerRow.Cells(7).AddParagraph("Enabled").Format.Font.Color = Colors.White
        headerRow.Cells(8).AddParagraph("Disabled").Format.Font.Color = Colors.White
        headerRow.Cells(9).AddParagraph("Last Connection Time").Format.Font.Color = Colors.White

        For Each item In stats.PlcSummaries
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(If(item.Name, "PLC"))
            row.Cells(1).AddParagraph(If(item.CpuType, "-"))
            row.Cells(2).AddParagraph(If(item.IpAddress, "-"))
            row.Cells(3).AddParagraph($"{item.Rack} / {item.Slot}")
            row.Cells(4).AddParagraph(If(item.FirmwareVersion, "V1.0"))
            row.Cells(5).AddParagraph(If(item.IsConnected, "Connected", "Disconnected"))
            row.Cells(6).AddParagraph(item.TotalTags.ToString())
            row.Cells(7).AddParagraph(item.EnabledTags.ToString())
            row.Cells(8).AddParagraph(item.DisabledTags.ToString())
            row.Cells(9).AddParagraph(If(item.LastConnectionTime.HasValue, item.LastConnectionTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-"))
        Next

    End Sub

    ' 4. Tag Read History Report
    Private Sub BuildTagReadHistoryReport(section As Section, options As PdfReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim reads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso reads.Count > options.MaxRecords Then
            reads = reads.Take(options.MaxRecords).ToList()
        End If

        Dim successCount As Integer = reads.Where(Function(r) r.Quality = TagReadQuality.Good).Count()
        Dim failCount As Integer = reads.Where(Function(r) r.Quality <> TagReadQuality.Good).Count()
        Dim successRate As Double = If(reads.Count > 0, Math.Round((successCount * 100.0) / reads.Count, 2), 0.0)

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Tag Read History Summary", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Read Ops: {reads.Count}    Good Quality: {successCount}    Fault/Bad: {failCount}    Success Rate: {successRate}%")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(45)) ' Timestamp
        table.AddColumn(Unit.FromMillimeter(55)) ' Tag Name
        table.AddColumn(Unit.FromMillimeter(45)) ' Address
        table.AddColumn(Unit.FromMillimeter(50)) ' Value
        table.AddColumn(Unit.FromMillimeter(35)) ' Quality
        table.AddColumn(Unit.FromMillimeter(40)) ' Duration (ms)

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Timestamp").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("Tag Name").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Address").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Value").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Quality").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Duration (ms)").Format.Font.Color = Colors.White

        For Each r In reads
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))
            row.Cells(1).AddParagraph(If(r.TagName, ""))
            row.Cells(2).AddParagraph(If(r.Address, ""))
            row.Cells(3).AddParagraph(If(r.Value IsNot Nothing, r.Value.ToString(), ""))
            row.Cells(4).AddParagraph(r.Quality.ToString())
            row.Cells(5).AddParagraph(r.ReadDurationMs.ToString())
        Next

    End Sub

    ' 5. Tag Write History Report
    Private Sub BuildTagWriteHistoryReport(section As Section, options As PdfReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim writes = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso writes.Count > options.MaxRecords Then
            writes = writes.Take(options.MaxRecords).ToList()
        End If

        Dim successCount As Integer = writes.Where(Function(w) w.Success).Count()
        Dim failCount As Integer = writes.Where(Function(w) Not w.Success).Count()

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Tag Write History Summary", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Total Write Ops: {writes.Count}    Successful: {successCount}    Failed: {failCount}")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(38)) ' Timestamp
        table.AddColumn(Unit.FromMillimeter(48)) ' Tag Name
        table.AddColumn(Unit.FromMillimeter(38)) ' Address
        table.AddColumn(Unit.FromMillimeter(38)) ' Previous Value
        table.AddColumn(Unit.FromMillimeter(38)) ' New Value
        table.AddColumn(Unit.FromMillimeter(28)) ' Status
        table.AddColumn(Unit.FromMillimeter(32)) ' User

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Timestamp").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("Tag Name").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Address").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Previous Value").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("New Value").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Status").Format.Font.Color = Colors.White
        headerRow.Cells(6).AddParagraph("User").Format.Font.Color = Colors.White

        For Each w In writes
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(w.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))
            row.Cells(1).AddParagraph(If(w.TagName, ""))
            row.Cells(2).AddParagraph(If(w.Address, ""))
            row.Cells(3).AddParagraph(If(w.PreviousValue IsNot Nothing, w.PreviousValue.ToString(), ""))
            row.Cells(4).AddParagraph(If(w.NewValue IsNot Nothing, w.NewValue.ToString(), ""))
            row.Cells(5).AddParagraph(If(w.Success, "Success", "Failed"))
            row.Cells(6).AddParagraph(If(w.Username, ""))
        Next

    End Sub

    ' 6. Historical Analytics Report
    Private Sub BuildHistoricalAnalyticsReport(section As Section, options As PdfReportOptions)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim runtimeResult = _historicalAnalyticsService.AnalyzeRuntimeHistory(startDt, endDt)
        Dim tagReads = _historicalAnalyticsService.AnalyzeAllTagReads(startDt, endDt)

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Historical Analytics Overview", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Runtime Samples: {runtimeResult.SampleCount}    Average CPU: {runtimeResult.AverageCpuUsage.GetValueOrDefault(0.0):F2}%    Average Memory: {runtimeResult.AverageMemoryUsageMB.GetValueOrDefault(0.0):F2} MB    Tag Types Analyzed: {tagReads.Count}")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(60)) ' Tag Name
        table.AddColumn(Unit.FromMillimeter(45)) ' Total Reads
        table.AddColumn(Unit.FromMillimeter(45)) ' Successful Reads
        table.AddColumn(Unit.FromMillimeter(45)) ' Avg Duration (ms)
        table.AddColumn(Unit.FromMillimeter(75)) ' Last Read Time

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Tag Name").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("Total Reads").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Successful Reads").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Avg Duration (ms)").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Last Read Time").Format.Font.Color = Colors.White

        For Each tr In tagReads
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(If(tr.TagName, ""))
            row.Cells(1).AddParagraph(tr.TotalReadCount.ToString())
            row.Cells(2).AddParagraph(tr.SuccessfulReadCount.ToString())
            row.Cells(3).AddParagraph(If(tr.AverageReadDurationMs.HasValue, $"{tr.AverageReadDurationMs.Value:F2}", "-"))
            row.Cells(4).AddParagraph(If(tr.LastReadTime.HasValue, tr.LastReadTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-"))
        Next

    End Sub

    ' 7. System Health Report
    Private Sub BuildSystemHealthReport(section As Section, options As PdfReportOptions)

        Dim healthService As New SystemHealthReportService(_runtimeStatisticsRepository, _connectionHistoryRepository, _alarmRepository, _plcConnectionManager, _historicalAnalyticsService, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim healthOpts As New SystemHealthReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = healthService.CalculateStatistics(healthOpts)

        Dim summaryPara As Paragraph = section.AddParagraph()
        summaryPara.Format.Font.Size = 9
        summaryPara.Format.SpaceAfter = 10
        summaryPara.AddFormattedText("Overall System Health Summary", TextFormat.Bold)
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Overall Health Score: {stats.HealthScore:F2} / 100.00    Health Status: {stats.HealthStatus}")
        summaryPara.AddLineBreak()
        summaryPara.AddText($"Runtime Score (30%): {stats.RuntimePerformanceScore:F2}%    Communication Score (30%): {stats.CommunicationReliabilityScore:F2}%    PLC Score (20%): {stats.PlcAvailabilityScore:F2}%    Alarm Score (20%): {stats.AlarmConditionScore:F2}%")

        Dim table As Table = section.AddTable()
        table.Borders.Width = 0.5
        table.Borders.Color = Colors.LightGray
        table.Format.Font.Size = 8

        table.AddColumn(Unit.FromMillimeter(45)) ' Subsystem Category
        table.AddColumn(Unit.FromMillimeter(25)) ' Weight
        table.AddColumn(Unit.FromMillimeter(30)) ' Score
        table.AddColumn(Unit.FromMillimeter(30)) ' Status
        table.AddColumn(Unit.FromMillimeter(65)) ' Metric Value
        table.AddColumn(Unit.FromMillimeter(75)) ' Details

        Dim headerRow = table.AddRow()
        headerRow.HeadingFormat = True
        headerRow.Shading.Color = Colors.DarkSlateGray
        headerRow.Cells(0).AddParagraph("Subsystem Category").Format.Font.Color = Colors.White
        headerRow.Cells(1).AddParagraph("Weight").Format.Font.Color = Colors.White
        headerRow.Cells(2).AddParagraph("Score").Format.Font.Color = Colors.White
        headerRow.Cells(3).AddParagraph("Status").Format.Font.Color = Colors.White
        headerRow.Cells(4).AddParagraph("Metric Summary").Format.Font.Color = Colors.White
        headerRow.Cells(5).AddParagraph("Details").Format.Font.Color = Colors.White

        For Each cat In stats.CategorySummaries
            Dim row = table.AddRow()
            row.Cells(0).AddParagraph(If(cat.CategoryName, ""))
            row.Cells(1).AddParagraph($"{cat.WeightPercent}%")
            row.Cells(2).AddParagraph($"{cat.CategoryScore:F2}")
            row.Cells(3).AddParagraph(If(cat.HealthStatus, ""))
            row.Cells(4).AddParagraph(If(cat.MetricValueStr, ""))
            row.Cells(5).AddParagraph(If(cat.SummaryText, ""))
        Next

    End Sub

End Class

Public Class AppFontResolver
    Implements PdfSharp.Fonts.IFontResolver

    Public Function ResolveTypeface(familyName As String, isBold As Boolean, isItalic As Boolean) As PdfSharp.Fonts.FontResolverInfo Implements PdfSharp.Fonts.IFontResolver.ResolveTypeface

        Dim name As String = If(familyName, "").ToLowerInvariant()
        Dim suffix As String = ""
        If isBold AndAlso isItalic Then
            suffix = "bi"
        ElseIf isBold Then
            suffix = "b"
        ElseIf isItalic Then
            suffix = "i"
        End If

        If name.Contains("courier") Then
            Return New PdfSharp.Fonts.FontResolverInfo("courier" & suffix)
        ElseIf name.Contains("times") Then
            Return New PdfSharp.Fonts.FontResolverInfo("times" & suffix)
        Else
            Return New PdfSharp.Fonts.FontResolverInfo("arial" & suffix)
        End If

    End Function

    Public Function GetFont(faceName As String) As Byte() Implements PdfSharp.Fonts.IFontResolver.GetFont

        Dim fontsDir As String = Environment.GetFolderPath(Environment.SpecialFolder.Fonts)
        Dim fname As String = If(faceName, "").ToLowerInvariant()

        Dim fileName As String
        Select Case fname
            Case "arialb" : fileName = "arialbd.ttf"
            Case "ariali" : fileName = "ariali.ttf"
            Case "arialbi" : fileName = "arialbi.ttf"
            Case "courier" : fileName = "cour.ttf"
            Case "courierb" : fileName = "courbd.ttf"
            Case "courieri" : fileName = "couri.ttf"
            Case "courierbi" : fileName = "courbi.ttf"
            Case "times" : fileName = "times.ttf"
            Case "timesb" : fileName = "timesbd.ttf"
            Case "timesi" : fileName = "timesi.ttf"
            Case "timesbi" : fileName = "timesbi.ttf"
            Case Else : fileName = "arial.ttf"
        End Select

        Dim fullPath As String = Path.Combine(fontsDir, fileName)
        If File.Exists(fullPath) Then
            Return File.ReadAllBytes(fullPath)
        End If

        Dim fallback As String = Path.Combine(fontsDir, "arial.ttf")
        If File.Exists(fallback) Then
            Return File.ReadAllBytes(fallback)
        End If

        Return Nothing

    End Function
End Class
