Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 26.2: Professional Runtime Statistics Report Service.
''' Calculates CPU, Memory, Working Set, Thread Count, Active Alarms, Connected PLCs, and Uptime analytics,
''' reuses HistoricalAnalyticsService, and integrates with PDF, Excel, CSV, and Print export engines.
''' </summary>
Public Class RuntimeReportService

    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _pdfReportService As PdfReportService
    Private ReadOnly _excelReportService As ExcelReportService
    Private ReadOnly _csvExportService As CsvExportService
    Private ReadOnly _printService As PrintService

    Public Sub New(runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   historicalAnalyticsService As HistoricalAnalyticsService,
                   pdfReportService As PdfReportService,
                   excelReportService As ExcelReportService,
                   csvExportService As CsvExportService,
                   printService As PrintService)

        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _historicalAnalyticsService = historicalAnalyticsService
        _pdfReportService = pdfReportService
        _excelReportService = excelReportService
        _csvExportService = csvExportService
        _printService = printService

    End Sub

    ''' <summary>
    ''' Retrieves runtime statistics entries for the configured date range.
    ''' </summary>
    Public Function GetFilteredStats(options As RuntimeReportOptions) As List(Of RuntimeStatistics)

        If options Is Nothing Then Return New List(Of RuntimeStatistics)()

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim list = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso list.Count > options.MaxRecords Then
            list = list.Take(options.MaxRecords).ToList()
        End If

        Return list

    End Function

    ''' <summary>
    ''' Computes comprehensive performance and runtime analytics from a list of statistics entries.
    ''' </summary>
    Public Function CalculateStatistics(filteredStats As List(Of RuntimeStatistics)) As RuntimeReportStatistics

        Dim stats As New RuntimeReportStatistics()

        If filteredStats Is Nothing OrElse filteredStats.Count = 0 Then
            Return stats
        End If

        stats.SampleCount = filteredStats.Count
        stats.FirstSampleTime = filteredStats.Min(Function(s) s.Timestamp)
        stats.LastSampleTime = filteredStats.Max(Function(s) s.Timestamp)

        If stats.FirstSampleTime.HasValue AndAlso stats.LastSampleTime.HasValue AndAlso stats.LastSampleTime.Value >= stats.FirstSampleTime.Value Then
            stats.UptimeDuration = stats.LastSampleTime.Value - stats.FirstSampleTime.Value
        End If

        ' CPU Usage (%)
        Dim cpuList = filteredStats.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).ToList()
        If cpuList.Count > 0 Then
            stats.AverageCpuUsage = Math.Round(cpuList.Average(), 2)
            stats.MaxCpuUsage = Math.Round(cpuList.Max(), 2)
            stats.MinCpuUsage = Math.Round(cpuList.Min(), 2)
        End If

        ' Memory Usage (MB)
        Dim memList = filteredStats.Where(Function(s) s.MemoryUsageMB.HasValue).Select(Function(s) s.MemoryUsageMB.Value).ToList()
        If memList.Count > 0 Then
            stats.AverageMemoryMB = Math.Round(memList.Average(), 2)
            stats.MaxMemoryMB = Math.Round(memList.Max(), 2)
            stats.MinMemoryMB = Math.Round(memList.Min(), 2)
        End If

        ' Working Set (MB)
        Dim wsList = filteredStats.Where(Function(s) s.WorkingSetMB.HasValue).Select(Function(s) s.WorkingSetMB.Value).ToList()
        If wsList.Count > 0 Then
            stats.AverageWorkingSetMB = Math.Round(wsList.Average(), 2)
            stats.MaxWorkingSetMB = Math.Round(wsList.Max(), 2)
            stats.MinWorkingSetMB = Math.Round(wsList.Min(), 2)
        End If

        ' Thread Count
        Dim thList = filteredStats.Where(Function(s) s.ThreadCount.HasValue).Select(Function(s) CDbl(s.ThreadCount.Value)).ToList()
        If thList.Count > 0 Then
            stats.AverageThreadCount = Math.Round(thList.Average(), 2)
            stats.MaxThreadCount = thList.Max()
            stats.MinThreadCount = thList.Min()
        End If

        ' Active Alarms
        Dim almList = filteredStats.Select(Function(s) CDbl(s.ActiveAlarmCount)).ToList()
        If almList.Count > 0 Then
            stats.AverageActiveAlarms = Math.Round(almList.Average(), 2)
            stats.MaxActiveAlarms = almList.Max()
            stats.MinActiveAlarms = almList.Min()
        End If

        ' Connected PLCs
        Dim plcList = filteredStats.Select(Function(s) CDbl(s.ConnectedPLCCount)).ToList()
        If plcList.Count > 0 Then
            stats.AverageConnectedPLCs = Math.Round(plcList.Average(), 2)
            stats.MaxConnectedPLCs = plcList.Max()
        End If

        Return stats

    End Function

    ''' <summary>
    ''' Exports the Runtime Statistics Report as a PDF document.
    ''' </summary>
    Public Async Function ExportToPdfAsync(options As RuntimeReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _pdfReportService Is Nothing Then Return (False, String.Empty, "PdfReportService is not initialized.")

        Dim pdfOpts As New PdfReportOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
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
    ''' Exports the Runtime Statistics Report as an Excel (.xlsx) workbook.
    ''' </summary>
    Public Async Function ExportToExcelAsync(options As RuntimeReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _excelReportService Is Nothing Then Return (False, String.Empty, "ExcelReportService is not initialized.")

        Dim xlsOpts As New ExcelReportOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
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
    ''' Exports the Runtime Statistics Report as a CSV file.
    ''' </summary>
    Public Async Function ExportToCsvAsync(options As RuntimeReportOptions, Optional delimiter As String = ",") As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _csvExportService Is Nothing Then Return (False, String.Empty, "CsvExportService is not initialized.")

        Dim csvOpts As New CsvExportOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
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
    ''' Displays Print Preview for the Runtime Statistics Report.
    ''' </summary>
    Public Function ShowPrintPreview(options As RuntimeReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintPreview(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Displays Print Dialog for the Runtime Statistics Report.
    ''' </summary>
    Public Function ShowPrintDialog(options As RuntimeReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintDialog(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Direct prints the Runtime Statistics Report to the default printer.
    ''' </summary>
    Public Async Function PrintDirectAsync(options As RuntimeReportOptions) As Task(Of (Success As Boolean, ErrorMessage As String))

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.RuntimeStatistics,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return Await _printService.PrintDirectAsync(pntOpts)

    End Function

End Class
