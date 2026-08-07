Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 26.3: Professional Communication Report Service.
''' Calculates connection history statistics, success rates, recovery attempts, read/write operation metrics,
''' and latency statistics using existing repositories, and integrates with PDF, Excel, CSV, and Print export engines.
''' </summary>
Public Class CommunicationReportService

    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _pdfReportService As PdfReportService
    Private ReadOnly _excelReportService As ExcelReportService
    Private ReadOnly _csvExportService As CsvExportService
    Private ReadOnly _printService As PrintService

    Public Sub New(connectionHistoryRepository As ConnectionHistoryRepository,
                   tagReadHistoryRepository As TagReadHistoryRepository,
                   tagWriteHistoryRepository As TagWriteHistoryRepository,
                   historicalAnalyticsService As HistoricalAnalyticsService,
                   pdfReportService As PdfReportService,
                   excelReportService As ExcelReportService,
                   csvExportService As CsvExportService,
                   printService As PrintService)

        _connectionHistoryRepository = connectionHistoryRepository
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository
        _historicalAnalyticsService = historicalAnalyticsService
        _pdfReportService = pdfReportService
        _excelReportService = excelReportService
        _csvExportService = csvExportService
        _printService = printService

    End Sub

    ''' <summary>
    ''' Retrieves filtered PLC connection history events.
    ''' </summary>
    Public Function GetFilteredConnectionHistory(options As CommunicationReportOptions) As List(Of ConnectionHistoryEntry)

        If options Is Nothing Then Return New List(Of ConnectionHistoryEntry)()

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim list = _connectionHistoryRepository.GetByDateRange(startDt, endDt)
        Dim query = list.AsEnumerable()

        If options.EventTypeFilter.HasValue Then
            query = query.Where(Function(e) e.EventType = options.EventTypeFilter.Value)
        End If

        If Not String.IsNullOrWhiteSpace(options.PlcFilter) Then
            query = query.Where(Function(e) (e.IpAddress IsNot Nothing AndAlso e.IpAddress.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                                           (e.Reason IsNot Nothing AndAlso e.Reason.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                                           (e.ErrorMessage IsNot Nothing AndAlso e.ErrorMessage.IndexOf(options.PlcFilter, StringComparison.OrdinalIgnoreCase) >= 0))
        End If

        Dim filtered = query.ToList()

        If options.MaxRecords > 0 AndAlso filtered.Count > options.MaxRecords Then
            filtered = filtered.Take(options.MaxRecords).ToList()
        End If

        Return filtered

    End Function

    ''' <summary>
    ''' Calculates comprehensive communication, read/write operation, and latency statistics.
    ''' </summary>
    Public Function CalculateStatistics(options As CommunicationReportOptions) As CommunicationReportStatistics

        Dim stats As New CommunicationReportStatistics()

        If options Is Nothing Then Return stats

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        ' 1. Connection Event Statistics
        Dim events = GetFilteredConnectionHistory(options)
        stats.TotalEvents = events.Count

        If events.Count > 0 Then
            stats.ConnectedCount = events.Where(Function(e) e.EventType = ConnectionEventType.ConnectSuccess).Count()
            stats.DisconnectedCount = events.Where(Function(e) e.EventType = ConnectionEventType.Disconnect OrElse e.EventType = ConnectionEventType.ConnectionLost).Count()
            stats.ReconnectingCount = events.Where(Function(e) e.EventType = ConnectionEventType.ReconnectFailed).Count()
            stats.ReconnectedCount = events.Where(Function(e) e.EventType = ConnectionEventType.ReconnectSuccess).Count()
            stats.FailedCount = events.Where(Function(e) e.EventType = ConnectionEventType.ConnectFailed).Count()

            Dim successfulOps = stats.ConnectedCount + stats.ReconnectedCount
            stats.ConnectionSuccessRate = Math.Round((successfulOps / CDbl(stats.TotalEvents)) * 100.0, 2)
        Else
            stats.ConnectionSuccessRate = 100.0
        End If

        ' 2. Tag Read Statistics
        Dim reads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)
        stats.TotalReadOperations = reads.Count

        If reads.Count > 0 Then
            stats.GoodQualityReads = reads.Where(Function(r) r.Quality = TagReadQuality.Good).Count()
            stats.BadQualityReads = reads.Where(Function(r) r.Quality <> TagReadQuality.Good).Count()
            stats.AverageReadDurationMs = Math.Round(reads.Select(Function(r) CDbl(r.ReadDurationMs)).Average(), 2)
        End If

        ' 3. Tag Write Statistics
        Dim writes = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)
        stats.TotalWriteOperations = writes.Count

        If writes.Count > 0 Then
            stats.SuccessfulWrites = writes.Where(Function(w) w.Success).Count()
            stats.FailedWrites = writes.Where(Function(w) Not w.Success).Count()
            stats.AverageWriteDurationMs = Math.Round(writes.Select(Function(w) CDbl(w.WriteDurationMs)).Average(), 2)
        End If

        ' 4. Combined Latency Statistics
        Dim allDurations As New List(Of Double)()
        If reads.Count > 0 Then allDurations.AddRange(reads.Select(Function(r) CDbl(r.ReadDurationMs)))
        If writes.Count > 0 Then allDurations.AddRange(writes.Select(Function(w) CDbl(w.WriteDurationMs)))

        If allDurations.Count > 0 Then
            stats.AverageLatencyMs = Math.Round(allDurations.Average(), 2)
            stats.MaxLatencyMs = Math.Round(allDurations.Max(), 2)
        End If

        Return stats

    End Function

    ''' <summary>
    ''' Exports the Communication Report as a PDF document.
    ''' </summary>
    Public Async Function ExportToPdfAsync(options As CommunicationReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _pdfReportService Is Nothing Then Return (False, String.Empty, "PdfReportService is not initialized.")

        Dim pdfOpts As New PdfReportOptions With {
            .ReportType = PdfReportType.PlcStatus,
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
    ''' Exports the Communication Report as an Excel (.xlsx) workbook.
    ''' </summary>
    Public Async Function ExportToExcelAsync(options As CommunicationReportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _excelReportService Is Nothing Then Return (False, String.Empty, "ExcelReportService is not initialized.")

        Dim xlsOpts As New ExcelReportOptions With {
            .ReportType = PdfReportType.PlcStatus,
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
    ''' Exports the Communication Report as a CSV file.
    ''' </summary>
    Public Async Function ExportToCsvAsync(options As CommunicationReportOptions, Optional delimiter As String = ",") As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If _csvExportService Is Nothing Then Return (False, String.Empty, "CsvExportService is not initialized.")

        Dim csvOpts As New CsvExportOptions With {
            .ReportType = PdfReportType.PlcStatus,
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
    ''' Displays Print Preview for the Communication Report.
    ''' </summary>
    Public Function ShowPrintPreview(options As CommunicationReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.PlcStatus,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintPreview(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Displays Print Dialog for the Communication Report.
    ''' </summary>
    Public Function ShowPrintDialog(options As CommunicationReportOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.PlcStatus,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return _printService.ShowPrintDialog(pntOpts, owner)

    End Function

    ''' <summary>
    ''' Direct prints the Communication Report to the default printer.
    ''' </summary>
    Public Async Function PrintDirectAsync(options As CommunicationReportOptions) As Task(Of (Success As Boolean, ErrorMessage As String))

        If _printService Is Nothing Then Return (False, "PrintService is not initialized.")

        Dim pntOpts As New PrintOptions With {
            .ReportType = PdfReportType.PlcStatus,
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .Title = options.Title,
            .CompanyName = options.CompanyName,
            .MaxRecords = options.MaxRecords
        }

        Return Await _printService.PrintDirectAsync(pntOpts)

    End Function

End Class
