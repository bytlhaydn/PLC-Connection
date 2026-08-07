Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 26.1: Professional Alarm Report Service.
''' Combines multi-criteria alarm filtering (Date range, Severity, Alarm State, PLC, Tag),
''' statistics calculation (Active/Cleared counts, Severity distribution, Alarm duration metrics, Top alarm sources),
''' UI snapshot generation for AlarmReportControl, and integrates with PDF, Excel, CSV, and Print export engines.
''' </summary>
Public Class AlarmReportService

    Private ReadOnly _alarmRepository As AlarmRepository
    Private ReadOnly _pdfReportService As PdfReportService
    Private ReadOnly _excelReportService As ExcelReportService
    Private ReadOnly _csvExportService As CsvExportService
    Private ReadOnly _printService As PrintService

    Public Sub New(alarmRepository As AlarmRepository,
                   pdfReportService As PdfReportService,
                   excelReportService As ExcelReportService,
                   csvExportService As CsvExportService,
                   printService As PrintService)

        _alarmRepository = alarmRepository
        _pdfReportService = pdfReportService
        _excelReportService = excelReportService
        _csvExportService = csvExportService
        _printService = printService

    End Sub

    ''' <summary>
    ''' Retrieves and filters alarm history entries based on multi-criteria options.
    ''' </summary>
    Public Function GetFilteredAlarms(options As AlarmReportOptions) As List(Of AlarmHistoryEntry)

        If options Is Nothing Then Return New List(Of AlarmHistoryEntry)()

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim list = _alarmRepository.GetByDateRange(startDt, endDt)
        Dim query = list.AsEnumerable()

        If options.SeverityFilter.HasValue Then
            query = query.Where(Function(a) a.Severity = options.SeverityFilter.Value)
        End If

        If options.StateFilter.HasValue Then
            query = query.Where(Function(a) a.State = options.StateFilter.Value)
        End If

        If Not String.IsNullOrWhiteSpace(options.TagFilter) Then
            query = query.Where(Function(a) a.TagName IsNot Nothing AndAlso a.TagName.IndexOf(options.TagFilter, StringComparison.OrdinalIgnoreCase) >= 0)
        End If

        If Not String.IsNullOrWhiteSpace(options.PlcFilter) Then
            query = query.Where(Function(a) (a.TagName IsNot Nothing AndAlso a.TagName.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0) OrElse (a.Message IsNot Nothing AndAlso a.Message.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0))
        End If

        Dim filtered = query.ToList()

        If options.MaxRecords > 0 AndAlso filtered.Count > options.MaxRecords Then
            filtered = filtered.Take(options.MaxRecords).ToList()
        End If

        Return filtered

    End Function

    ''' <summary>
    ''' Calculates comprehensive alarm statistics from a list of alarm entries.
    ''' </summary>
    Public Function CalculateStatistics(filteredAlarms As List(Of AlarmHistoryEntry)) As AlarmReportStatistics

        Dim stats As New AlarmReportStatistics()

        If filteredAlarms Is Nothing OrElse filteredAlarms.Count = 0 Then
            Return stats
        End If

        stats.TotalAlarms = filteredAlarms.Count
        stats.ActiveAlarms = filteredAlarms.Where(Function(a) a.ClearedTime Is Nothing).Count()
        stats.ClearedAlarms = filteredAlarms.Where(Function(a) a.ClearedTime IsNot Nothing).Count()

        ' Severity breakdown
        stats.InfoCount = filteredAlarms.Where(Function(a) a.Severity = AlarmSeverity.Info).Count()
        stats.WarningCount = filteredAlarms.Where(Function(a) a.Severity = AlarmSeverity.Warning).Count()
        stats.ErrorCount = filteredAlarms.Where(Function(a) a.Severity = AlarmSeverity.Error).Count()

        ' Duration Statistics for cleared alarms
        Dim clearedWithDuration = filteredAlarms.Where(Function(a) a.ClearedTime.HasValue AndAlso a.ClearedTime.Value >= a.RaisedTime).ToList()

        If clearedWithDuration.Count > 0 Then
            Dim durations = clearedWithDuration.Select(Function(a) (a.ClearedTime.Value - a.RaisedTime).TotalMinutes).ToList()
            stats.AverageDurationMinutes = Math.Round(durations.Average(), 2)
            stats.MaxDurationMinutes = Math.Round(durations.Max(), 2)
            stats.MinDurationMinutes = Math.Round(durations.Min(), 2)
        End If

        ' Top Alarm Sources
        Dim topGroups = filteredAlarms.GroupBy(Function(a) If(Not String.IsNullOrWhiteSpace(a.TagName), a.TagName, "Unknown")) _
                                      .Select(Function(g) New KeyValuePair(Of String, Integer)(g.Key, g.Count())) _
                                      .OrderByDescending(Function(kv) kv.Value) _
                                      .Take(5) _
                                      .ToList()

        stats.TopSources.AddRange(topGroups)

        Return stats

    End Function

    ''' <summary>
    ''' Generates an AlarmReport snapshot object for UI display in AlarmReportControl.
    ''' </summary>
    Public Function GenerateReport(reportType As AlarmReportType) As AlarmReport

        Dim now = DateTime.Now
        Dim startDt As DateTime
        Dim endDt As DateTime = now

        Select Case reportType
            Case AlarmReportType.Daily
                startDt = now.Date
            Case AlarmReportType.Weekly
                startDt = now.Date.AddDays(-7)
            Case AlarmReportType.Monthly
                startDt = now.Date.AddMonths(-1)
            Case Else
                startDt = now.Date.AddDays(-1)
        End Select

        Return GenerateCustom(startDt, endDt, reportType)

    End Function

    ''' <summary>
    ''' Generates a custom date-range AlarmReport snapshot object for UI display in AlarmReportControl.
    ''' </summary>
    Public Function GenerateCustom(startDate As DateTime, endDate As DateTime, Optional reportType As AlarmReportType = AlarmReportType.Custom) As AlarmReport

        Dim opts As New AlarmReportOptions With {
            .StartDate = startDate,
            .EndDate = endDate
        }

        Dim entries = GetFilteredAlarms(opts)
        Dim stats = CalculateStatistics(entries)

        Dim report As New AlarmReport With {
            .Title = $"Alarm Report ({reportType})",
            .GeneratedAt = DateTime.Now,
            .StartDate = startDate,
            .EndDate = endDate,
            .TotalAlarms = stats.TotalAlarms,
            .ActiveAlarms = stats.ActiveAlarms,
            .ClearedAlarms = stats.ClearedAlarms,
            .InformationAlarms = stats.InfoCount,
            .WarningAlarms = stats.WarningCount,
            .CriticalAlarms = stats.ErrorCount,
            .ReportType = reportType,
            .Entries = entries.AsReadOnly()
        }

        If stats.AverageDurationMinutes > 0 Then
            report.AverageDuration = TimeSpan.FromMinutes(stats.AverageDurationMinutes)
        End If

        If stats.MaxDurationMinutes > 0 Then
            report.LongestDuration = TimeSpan.FromMinutes(stats.MaxDurationMinutes)
        End If

        Dim topList = stats.TopSources.Select(Function(kv) New AlarmFrequencyInfo With {.AlarmName = kv.Key, .OccurrenceCount = kv.Value}).ToList()
        report.TopAlarms = topList.AsReadOnly()

        Return report

    End Function

    ''' <summary>
    ''' Exports the filtered Alarm Report as a PDF document.
    ''' </summary>
    Public Async Function ExportToPdfAsync(options As AlarmReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _pdfReportService Is Nothing Then Return (False, String.Empty, "PdfReportService is not initialized.")

        Dim pdfOpts As New PdfReportOptions With {
            .ReportType = PdfReportType.AlarmHistory,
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
    ''' Exports the filtered Alarm Report as an Excel (.xlsx) workbook.
    ''' </summary>
    Public Async Function ExportToExcelAsync(options As AlarmReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _excelReportService Is Nothing Then Return (False, String.Empty, "ExcelReportService is not initialized.")

        Dim xlsOpts As New ExcelReportOptions With {
            .ReportType = PdfReportType.AlarmHistory,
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
    ''' Exports the filtered Alarm Report as a CSV file.
    ''' </summary>
    Public Async Function ExportToCsvAsync(options As AlarmReportOptions, Optional delimiter As String = ",") As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _csvExportService Is Nothing Then Return (False, String.Empty, "CsvExportService is not initialized.")

        Dim csvOpts As New CsvExportOptions With {
            .ReportType = PdfReportType.AlarmHistory,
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
    ''' Displays Print Preview for the filtered Alarm Report.
    ''' </summary>
    Public Function ShowPrintPreview(options As AlarmReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.AlarmHistory,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintPreview(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Displays Print Dialog for the filtered Alarm Report.
    ''' </summary>
    Public Function ShowPrintDialog(options As AlarmReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.AlarmHistory,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintDialog(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Direct prints the filtered Alarm Report to the default printer.
    ''' </summary>
    Public Async Function PrintDirectAsync(options As AlarmReportOptions) As Task(Of (Success As Boolean, ErrorMessage As String))

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.AlarmHistory,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return Await _printService.PrintDirectAsync(pntOpts)

    End Function

End Class
