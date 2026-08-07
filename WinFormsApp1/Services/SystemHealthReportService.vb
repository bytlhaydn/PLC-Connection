Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 26.5: Professional System Health Report Service.
''' Calculates weighted overall Health Score (0-100), Health Status classification,
''' runtime performance, communication reliability, PLC availability, and alarm health.
''' Reuses existing repositories and analytics services without duplicating logic.
''' </summary>
Public Class SystemHealthReportService

    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository
    Private ReadOnly _alarmRepository As AlarmRepository
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _pdfReportService As PdfReportService
    Private ReadOnly _excelReportService As ExcelReportService
    Private ReadOnly _csvExportService As CsvExportService
    Private ReadOnly _printService As PrintService
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Public Sub New(runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   connectionHistoryRepository As ConnectionHistoryRepository,
                   alarmRepository As AlarmRepository,
                   plcConnectionManager As PLCConnectionManager,
                   historicalAnalyticsService As HistoricalAnalyticsService,
                   pdfReportService As PdfReportService,
                   excelReportService As ExcelReportService,
                   csvExportService As CsvExportService,
                   printService As PrintService,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing)

        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _connectionHistoryRepository = connectionHistoryRepository
        _alarmRepository = alarmRepository
        _plcConnectionManager = plcConnectionManager
        _historicalAnalyticsService = historicalAnalyticsService
        _pdfReportService = pdfReportService
        _excelReportService = excelReportService
        _csvExportService = csvExportService
        _printService = printService
        _plcConfigurationRepository = plcConfigurationRepository

    End Sub

    ''' <summary>
    ''' Calculates system health statistics, weighted sub-scores, overall health score (0-100), and status mapping.
    ''' Reuses existing repositories and handles empty datasets safely.
    ''' </summary>
    Public Function CalculateStatistics(options As SystemHealthReportOptions) As SystemHealthReportStatistics

        Dim stats As New SystemHealthReportStatistics()

        If options Is Nothing Then Return stats

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        ' 1. Runtime Performance (30% weight)
        If _runtimeStatisticsRepository IsNot Nothing Then
            Dim snapshots = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)
            stats.TotalSnapshots = snapshots.Count

            If snapshots.Count > 0 Then
                stats.AverageCpuUsage = Math.Round(snapshots.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).DefaultIfEmpty(0.0).Average(), 2)
                stats.MaxCpuUsage = Math.Round(snapshots.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).DefaultIfEmpty(0.0).Max(), 2)
                stats.AverageMemoryMB = Math.Round(snapshots.Where(Function(s) s.MemoryUsageMB.HasValue).Select(Function(s) s.MemoryUsageMB.Value).DefaultIfEmpty(0.0).Average(), 2)
                stats.MaxMemoryMB = Math.Round(snapshots.Where(Function(s) s.MemoryUsageMB.HasValue).Select(Function(s) s.MemoryUsageMB.Value).DefaultIfEmpty(0.0).Max(), 2)

                Dim cpuScore = Math.Max(0.0, 100.0 - stats.AverageCpuUsage)
                Dim memScore = If(stats.AverageMemoryMB <= 200.0, 100.0, Math.Max(0.0, 100.0 - ((stats.AverageMemoryMB - 200.0) / 5.0)))
                stats.RuntimePerformanceScore = Math.Round((cpuScore * 0.6) + (memScore * 0.4), 2)
            Else
                stats.RuntimePerformanceScore = 100.0
            End If
        Else
            stats.RuntimePerformanceScore = 100.0
        End If

        ' 2. Communication Reliability (30% weight)
        If _connectionHistoryRepository IsNot Nothing Then
            Dim events = _connectionHistoryRepository.GetByDateRange(startDt, endDt)

            ' Filter by PLC if option provided
            If Not String.IsNullOrWhiteSpace(options.PlcFilter) Then
                events = events.Where(Function(e) (e.IpAddress IsNot Nothing AndAlso e.IpAddress.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                                                 (e.Reason IsNot Nothing AndAlso e.Reason.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0)).ToList()
            End If

            stats.TotalHistoryEvents = events.Count

            If events.Count > 0 Then
                stats.SuccessfulConnects = events.Where(Function(e) e.EventType = ConnectionEventType.ConnectSuccess OrElse e.EventType = ConnectionEventType.ReconnectSuccess).Count()
                stats.FailedConnects = events.Where(Function(e) e.EventType = ConnectionEventType.ConnectFailed OrElse e.EventType = ConnectionEventType.ReconnectFailed).Count()
                stats.ReconnectedCount = events.Where(Function(e) e.EventType = ConnectionEventType.ReconnectSuccess).Count()

                stats.ConnectionSuccessRate = Math.Round((stats.SuccessfulConnects / CDbl(stats.TotalHistoryEvents)) * 100.0, 2)
                stats.CommunicationReliabilityScore = stats.ConnectionSuccessRate
            Else
                stats.ConnectionSuccessRate = 100.0
                stats.CommunicationReliabilityScore = 100.0
            End If
        Else
            stats.ConnectionSuccessRate = 100.0
            stats.CommunicationReliabilityScore = 100.0
        End If

        ' 3. PLC Availability (20% weight)
        Dim configs As New List(Of PLCConfiguration)()
        If _plcConfigurationRepository IsNot Nothing Then
            configs.AddRange(_plcConfigurationRepository.GetAll())
        End If

        If configs.Count = 0 AndAlso _plcConnectionManager IsNot Nothing Then
            For Each conn In _plcConnectionManager.GetAllConnections()
                If conn.Configuration IsNot Nothing Then configs.Add(conn.Configuration)
            Next
        End If

        If Not String.IsNullOrWhiteSpace(options.PlcFilter) Then
            configs = configs.Where(Function(c) (c.Name IsNot Nothing AndAlso c.Name.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                                                (c.IPAddress IsNot Nothing AndAlso c.IPAddress.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0)).ToList()
        End If

        stats.TotalPlcs = configs.Count
        If stats.TotalPlcs > 0 Then
            stats.ConnectedPlcs = configs.Where(Function(c) If(_plcConnectionManager IsNot Nothing, _plcConnectionManager.IsConnected(c.Id), c.IsConnected)).Count()
            stats.DisconnectedPlcs = stats.TotalPlcs - stats.ConnectedPlcs
            stats.PlcAvailabilityRate = Math.Round((stats.ConnectedPlcs / CDbl(stats.TotalPlcs)) * 100.0, 2)
            stats.PlcAvailabilityScore = stats.PlcAvailabilityRate
        Else
            stats.PlcAvailabilityRate = 100.0
            stats.PlcAvailabilityScore = 100.0
        End If

        ' 4. Alarm Condition (20% weight)
        If _alarmRepository IsNot Nothing Then
            Dim alarms = _alarmRepository.GetByDateRange(startDt, endDt)
            stats.TotalAlarms = alarms.Count
            stats.ActiveAlarmCount = alarms.Where(Function(a) a.ClearedTime Is Nothing).Count()
            stats.ClearedAlarmCount = stats.TotalAlarms - stats.ActiveAlarmCount
            stats.CriticalAlarmCount = alarms.Where(Function(a) a.Severity = AlarmSeverity.Error AndAlso a.ClearedTime Is Nothing).Count()

            If stats.TotalAlarms > 0 OrElse stats.ActiveAlarmCount > 0 Then
                Dim deduction = (stats.ActiveAlarmCount * 10.0) + (stats.CriticalAlarmCount * 20.0)
                stats.AlarmConditionScore = Math.Max(0.0, Math.Round(100.0 - deduction, 2))
            Else
                stats.AlarmConditionScore = 100.0
            End If
        Else
            stats.AlarmConditionScore = 100.0
        End If

        ' Calculate Weighted Overall Health Score (0 - 100)
        ' Weightings: Runtime 30%, Comm 30%, PLC 20%, Alarm 20%
        stats.HealthScore = Math.Round((stats.RuntimePerformanceScore * 0.30) +
                                       (stats.CommunicationReliabilityScore * 0.30) +
                                       (stats.PlcAvailabilityScore * 0.20) +
                                       (stats.AlarmConditionScore * 0.20), 2)

        stats.HealthStatus = SystemHealthReportStatistics.MapScoreToStatus(stats.HealthScore)

        ' Build Category Summaries
        stats.CategorySummaries.Add(New SystemHealthCategorySummary With {
            .CategoryName = "Runtime Performance",
            .WeightPercent = 30.0,
            .CategoryScore = stats.RuntimePerformanceScore,
            .HealthStatus = SystemHealthReportStatistics.MapScoreToStatus(stats.RuntimePerformanceScore),
            .MetricValueStr = $"Avg CPU: {stats.AverageCpuUsage}%, Avg Mem: {stats.AverageMemoryMB} MB",
            .SummaryText = $"Snapshots: {stats.TotalSnapshots}, Peak CPU: {stats.MaxCpuUsage}%"
        })

        stats.CategorySummaries.Add(New SystemHealthCategorySummary With {
            .CategoryName = "Communication Reliability",
            .WeightPercent = 30.0,
            .CategoryScore = stats.CommunicationReliabilityScore,
            .HealthStatus = SystemHealthReportStatistics.MapScoreToStatus(stats.CommunicationReliabilityScore),
            .MetricValueStr = $"Success Rate: {stats.ConnectionSuccessRate}%",
            .SummaryText = $"Events: {stats.TotalHistoryEvents}, Failures: {stats.FailedConnects}"
        })

        stats.CategorySummaries.Add(New SystemHealthCategorySummary With {
            .CategoryName = "PLC Availability",
            .WeightPercent = 20.0,
            .CategoryScore = stats.PlcAvailabilityScore,
            .HealthStatus = SystemHealthReportStatistics.MapScoreToStatus(stats.PlcAvailabilityScore),
            .MetricValueStr = $"Availability Rate: {stats.PlcAvailabilityRate}%",
            .SummaryText = $"Connected PLCs: {stats.ConnectedPlcs} / {stats.TotalPlcs}"
        })

        stats.CategorySummaries.Add(New SystemHealthCategorySummary With {
            .CategoryName = "Alarm Condition",
            .WeightPercent = 20.0,
            .CategoryScore = stats.AlarmConditionScore,
            .HealthStatus = SystemHealthReportStatistics.MapScoreToStatus(stats.AlarmConditionScore),
            .MetricValueStr = $"Active Alarms: {stats.ActiveAlarmCount}",
            .SummaryText = $"Total Alarms: {stats.TotalAlarms}, Critical Active: {stats.CriticalAlarmCount}"
        })

        ' Apply optional health score filter
        If options.MinHealthScore.HasValue Then
            stats.CategorySummaries = stats.CategorySummaries.Where(Function(c) c.CategoryScore >= options.MinHealthScore.Value).ToList()
        End If
        If options.MaxHealthScore.HasValue Then
            stats.CategorySummaries = stats.CategorySummaries.Where(Function(c) c.CategoryScore <= options.MaxHealthScore.Value).ToList()
        End If

        Return stats

    End Function

    ''' <summary>
    ''' Exports the System Health Report as a PDF document.
    ''' </summary>
    Public Async Function ExportToPdfAsync(options As SystemHealthReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _pdfReportService Is Nothing Then Return (False, String.Empty, "PdfReportService is not initialized.")

        Dim pdfOpts As New PdfReportOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .OutputPath = options.ResolveFilePath(".pdf"),
            .MaxRecords = options.MaxRecords,
            .OverwriteExisting = options.OverwriteExisting
        }

        Return Await _pdfReportService.GenerateReportAsync(pdfOpts)

    End Function

    ''' <summary>
    ''' Exports the System Health Report as an Excel (.xlsx) workbook.
    ''' </summary>
    Public Async Function ExportToExcelAsync(options As SystemHealthReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _excelReportService Is Nothing Then Return (False, String.Empty, "ExcelReportService is not initialized.")

        Dim xlsOpts As New ExcelReportOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .OutputPath = options.ResolveFilePath(".xlsx"),
            .MaxRecords = options.MaxRecords,
            .OverwriteExisting = options.OverwriteExisting
        }

        Return Await _excelReportService.GenerateReportAsync(xlsOpts)

    End Function

    ''' <summary>
    ''' Exports the System Health Report as a CSV file.
    ''' </summary>
    Public Async Function ExportToCsvAsync(options As SystemHealthReportOptions, Optional delimiter As String = ",") As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _csvExportService Is Nothing Then Return (False, String.Empty, "CsvExportService is not initialized.")

        Dim csvOpts As New CsvExportOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Delimiter = delimiter,
            .OutputPath = options.ResolveFilePath(".csv"),
            .MaxRecords = options.MaxRecords,
            .OverwriteExisting = options.OverwriteExisting
        }

        Return Await _csvExportService.GenerateExportAsync(csvOpts)

    End Function

    ''' <summary>
    ''' Displays Print Preview for the System Health Report.
    ''' </summary>
    Public Function ShowPrintPreview(options As SystemHealthReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintPreview(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Displays Print Dialog for the System Health Report.
    ''' </summary>
    Public Function ShowPrintDialog(options As SystemHealthReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintDialog(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Direct prints the System Health Report to the default printer.
    ''' </summary>
    Public Async Function PrintDirectAsync(options As SystemHealthReportOptions) As Task(Of (Success As Boolean, ErrorMessage As String))

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.SystemHealth,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return Await _printService.PrintDirectAsync(pntOpts)

    End Function

End Class
