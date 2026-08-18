Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks

''' <summary>
''' Sprint 25.3: Fast CSV Data Export Service.
''' Asynchronously streams CSV reports for Alarm History, Runtime Statistics, PLC Status,
''' Tag Read History, Tag Write History, and Historical Analytics.
''' Uses UTF-8 BOM encoding for seamless Excel/LibreOffice/Notepad compatibility,
''' supports configurable delimiters (comma, semicolon), quote escaping, and overwrite protection.
''' </summary>
Public Class CsvExportService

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
    ''' Asynchronously exports a CSV data report based on provided options.
    ''' Runs on a background task so UI and PLC monitoring are never blocked.
    ''' </summary>
    Public Async Function GenerateExportAsync(options As CsvExportOptions) As Task(Of (Success As Boolean, FilePath As String, ErrorMessage As String))

        If options Is Nothing Then
            Return (False, String.Empty, "Export options cannot be null.")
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
                    LoggingService.Instance.LogInfo($"Starting CSV data export ({options.ReportType}): {targetPath}", "CsvExportService")

                    Dim delimiter As String = If(String.IsNullOrEmpty(options.Delimiter), ",", options.Delimiter)
                    Dim encoding As New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True)

                    Using fs As New FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.Read)
                        Using writer As New StreamWriter(fs, encoding)

                            Select Case options.ReportType
                                Case PdfReportType.AlarmHistory
                                    ExportAlarmHistory(writer, options, delimiter)
                                Case PdfReportType.RuntimeStatistics
                                    ExportRuntimeStatistics(writer, options, delimiter)
                                Case PdfReportType.PlcStatus
                                    ExportPlcStatus(writer, options, delimiter)
                                Case PdfReportType.TagReadHistory
                                    ExportTagReadHistory(writer, options, delimiter)
                                Case PdfReportType.TagWriteHistory
                                    ExportTagWriteHistory(writer, options, delimiter)
                                Case PdfReportType.HistoricalAnalytics
                                    ExportHistoricalAnalytics(writer, options, delimiter)
                                Case PdfReportType.SystemHealth
                                    ExportSystemHealth(writer, options, delimiter)
                            End Select

                            writer.Flush()

                        End Using
                    End Using

                    LoggingService.Instance.LogInfo($"CSV data export completed successfully: {targetPath}", "CsvExportService")
                    Return (True, targetPath, String.Empty)

                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "CsvExportService")
                    Return (False, targetPath, $"CSV export failed: {ex.Message}")
                End Try
            End Function)

    End Function

    Private Function EscapeCsv(value As String, delimiter As String) As String

        If String.IsNullOrEmpty(value) Then Return ""

        If value.Contains(delimiter) OrElse value.Contains("""") OrElse value.Contains(vbCr) OrElse value.Contains(vbLf) Then
            Return """" & value.Replace("""", """""") & """"
        End If

        Return value

    End Function

    ' 1. Alarm History
    Private Sub ExportAlarmHistory(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim alarms = _alarmRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso alarms.Count > options.MaxRecords Then
            alarms = alarms.Take(options.MaxRecords).ToList()
        End If

        ' Header Row
        Dim headers = New String() {"Raised Time", "Cleared Time", "Severity", "State", "Alarm Name", "Message"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each a In alarms
            Dim fields = New String() {
                a.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"),
                If(a.ClearedTime.HasValue, a.ClearedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-"),
                a.Severity.ToString(),
                a.State.ToString(),
                If(a.AlarmName, ""),
                If(a.Message, "")
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 2. Runtime Statistics
    Private Sub ExportRuntimeStatistics(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim stats = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso stats.Count > options.MaxRecords Then
            stats = stats.Take(options.MaxRecords).ToList()
        End If

        Dim headers = New String() {"Timestamp", "CPU Usage (%)", "Memory (MB)", "Active Threads", "Connected PLCs", "Active Alarms"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each s In stats
            Dim fields = New String() {
                s.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                If(s.CpuUsage.HasValue, s.CpuUsage.Value.ToString("F2"), "0.00"),
                If(s.MemoryUsageMB.HasValue, s.MemoryUsageMB.Value.ToString("F2"), "0.00"),
                If(s.ThreadCount.HasValue, s.ThreadCount.Value.ToString(), "0"),
                s.ConnectedPLCCount.ToString(),
                s.ActiveAlarmCount.ToString()
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 3. PLC Status
    Private Sub ExportPlcStatus(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim reportService As New PlcInformationReportService(_plcConnectionManager, _tagRepository, _connectionHistoryRepository, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim reportOpts As New PlcInformationReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = reportService.CalculateStatistics(reportOpts)

        Dim headers = New String() {"PLC Name", "CPU Type", "IP Address", "Rack", "Slot", "Firmware", "Connection Status", "Total Tags", "Enabled Tags", "Disabled Tags", "Last Connection Time"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each item In stats.PlcSummaries
            Dim fields = New String() {
                If(item.Name, "PLC"),
                If(item.CpuType, "-"),
                If(item.IpAddress, "-"),
                item.Rack.ToString(),
                item.Slot.ToString(),
                If(item.FirmwareVersion, "V1.0"),
                If(item.IsConnected, "Connected", "Disconnected"),
                item.TotalTags.ToString(),
                item.EnabledTags.ToString(),
                item.DisabledTags.ToString(),
                If(item.LastConnectionTime.HasValue, item.LastConnectionTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 4. Tag Read History
    Private Sub ExportTagReadHistory(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim reads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso reads.Count > options.MaxRecords Then
            reads = reads.Take(options.MaxRecords).ToList()
        End If

        Dim headers = New String() {"Timestamp", "Tag Name", "Address", "Value", "Quality", "Duration (ms)"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each r In reads
            Dim fields = New String() {
                r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                If(r.TagName, ""),
                If(r.Address, ""),
                If(r.Value IsNot Nothing, r.Value.ToString(), ""),
                r.Quality.ToString(),
                r.ReadDurationMs.ToString()
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 5. Tag Write History
    Private Sub ExportTagWriteHistory(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
        Dim writes = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)

        If options.MaxRecords > 0 AndAlso writes.Count > options.MaxRecords Then
            writes = writes.Take(options.MaxRecords).ToList()
        End If

        Dim headers = New String() {"Timestamp", "Tag Name", "Address", "Previous Value", "New Value", "Status", "User"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each w In writes
            Dim fields = New String() {
                w.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                If(w.TagName, ""),
                If(w.Address, ""),
                If(w.PreviousValue IsNot Nothing, w.PreviousValue.ToString(), ""),
                If(w.NewValue IsNot Nothing, w.NewValue.ToString(), ""),
                If(w.Success, "Success", "Failed"),
                If(w.Username, "")
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 6. Historical Analytics
    Private Sub ExportHistoricalAnalytics(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Dim tagReads = _historicalAnalyticsService.AnalyzeAllTagReads(startDt, endDt)

        Dim headers = New String() {"Tag Name", "Total Reads", "Successful Reads", "Avg Duration (ms)", "Last Read Time"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each tr In tagReads
            Dim fields = New String() {
                If(tr.TagName, ""),
                tr.TotalReadCount.ToString(),
                tr.SuccessfulReadCount.ToString(),
                If(tr.AverageReadDurationMs.HasValue, tr.AverageReadDurationMs.Value.ToString("F2"), "-"),
                If(tr.LastReadTime.HasValue, tr.LastReadTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

    ' 7. System Health
    Private Sub ExportSystemHealth(writer As StreamWriter, options As CsvExportOptions, delimiter As String)

        Dim healthService As New SystemHealthReportService(_runtimeStatisticsRepository, _connectionHistoryRepository, _alarmRepository, _plcConnectionManager, _historicalAnalyticsService, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)

        Dim healthOpts As New SystemHealthReportOptions With {
            .StartDate = options.StartDate,
            .EndDate = options.EndDate,
            .MaxRecords = options.MaxRecords
        }

        Dim stats = healthService.CalculateStatistics(healthOpts)

        Dim headers = New String() {"Subsystem Category", "Weight (%)", "Score", "Health Status", "Metric Summary", "Details"}
        writer.WriteLine(String.Join(delimiter, headers.Select(Function(h) EscapeCsv(h, delimiter))))

        For Each cat In stats.CategorySummaries
            Dim fields = New String() {
                If(cat.CategoryName, ""),
                cat.WeightPercent.ToString("F1"),
                cat.CategoryScore.ToString("F2"),
                If(cat.HealthStatus, ""),
                If(cat.MetricValueStr, ""),
                If(cat.SummaryText, "")
            }
            writer.WriteLine(String.Join(delimiter, fields.Select(Function(f) EscapeCsv(f, delimiter))))
        Next

    End Sub

End Class
