Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>
''' Sprint 25.4: Professional Report Print Service using built-in .NET printing framework.
''' Provides Print Preview (PrintPreviewDialog), Print Dialog (PrintDialog), Direct Print,
''' and Page Setup (PageSetupDialog) for all 6 report types:
''' Alarm History, Runtime Statistics, PLC Status, Tag Read History, Tag Write History, and Historical Analytics.
''' Implements multi-page GDI+ pagination, repeating table headers, KPI summaries, footers,
''' printer availability validation, and non-blocking asynchronous execution.
''' </summary>
Public Class PrintService

    Private ReadOnly _alarmRepository As AlarmRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository

    ' Printing State
    Private _currentOptions As PrintOptions
    Private _currentPageIndex As Integer = 1
    Private _currentRecordIndex As Integer = 0
    Private _reportEntries As New List(Of Object)()
    Private _summaryText As String = String.Empty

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
    ''' Validates whether any installed printer is available on the system.
    ''' </summary>
    Public Function IsPrinterAvailable() As Boolean

        Try
            Return PrinterSettings.InstalledPrinters.Count > 0
        Catch ex As Exception
            Return False
        End Try

    End Function

    ''' <summary>
    ''' Displays Page Setup Dialog to configure printer page settings.
    ''' </summary>
    Public Function ShowPageSetup(options As PrintOptions, owner As IWin32Window) As Boolean

        If options Is Nothing Then Return False

        Try
            Using dlg As New PageSetupDialog()
                Using printDoc As New PrintDocument()
                    printDoc.DefaultPageSettings.Landscape = options.Landscape
                    dlg.Document = printDoc

                    If dlg.ShowDialog(owner) = DialogResult.OK Then
                        options.Landscape = printDoc.DefaultPageSettings.Landscape
                        Return True
                    End If
                End Using
            End Using
            Return False
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "PrintService")
            Return False
        End Try

    End Function

    ''' <summary>
    ''' Displays Print Preview Dialog for the selected report.
    ''' </summary>
    Public Function ShowPrintPreview(options As PrintOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If options Is Nothing Then
            Return (False, "Print options cannot be null.")
        End If

        If Not IsPrinterAvailable() Then
            Return (False, "No installed printers were found on this system.")
        End If

        Try
            Using printDoc As PrintDocument = CreatePrintDocument(options)
                Using previewDlg As New PrintPreviewDialog()
                    previewDlg.Document = printDoc
                    previewDlg.Width = 900
                    previewDlg.Height = 700
                    previewDlg.StartPosition = FormStartPosition.CenterParent
                    previewDlg.ShowDialog(owner)
                    Return (True, String.Empty)
                End Using
            End Using
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "PrintService")
            Return (False, $"Print preview failed: {ex.Message}")
        End Try

    End Function

    ''' <summary>
    ''' Displays standard Print Dialog allowing the user to select printer and copies.
    ''' </summary>
    Public Function ShowPrintDialog(options As PrintOptions, owner As IWin32Window) As (Success As Boolean, ErrorMessage As String)

        If options Is Nothing Then
            Return (False, "Print options cannot be null.")
        End If

        If Not IsPrinterAvailable() Then
            Return (False, "No installed printers were found on this system.")
        End If

        Try
            Using printDoc As PrintDocument = CreatePrintDocument(options)
                Using printDlg As New PrintDialog()
                    printDlg.Document = printDoc
                    printDlg.UseEXDialog = True

                    If printDlg.ShowDialog(owner) = DialogResult.OK Then
                        printDoc.Print()
                        Return (True, String.Empty)
                    End If
                    Return (False, "Print canceled by user.")
                End Using
            End Using
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "PrintService")
            Return (False, $"Print dialog failed: {ex.Message}")
        End Try

    End Function

    ''' <summary>
    ''' Asynchronously prints directly to the default printer without showing dialogs.
    ''' </summary>
    Public Async Function PrintDirectAsync(options As PrintOptions) As Task(Of (Success As Boolean, ErrorMessage As String))

        If options Is Nothing Then
            Return (False, "Print options cannot be null.")
        End If

        If Not IsPrinterAvailable() Then
            Return (False, "No installed printers were found on this system.")
        End If

        Return Await Task.Run(
            Function()
                Try
                    Using printDoc As PrintDocument = CreatePrintDocument(options)
                        printDoc.Print()
                        Return (True, String.Empty)
                    End Using
                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "PrintService")
                    Return (False, $"Direct print failed: {ex.Message}")
                End Try
            End Function)

    End Function

    Public Function CreatePrintDocument(options As PrintOptions) As PrintDocument

        Dim printDoc As New PrintDocument()
        printDoc.DefaultPageSettings.Landscape = options.Landscape

        If Not String.IsNullOrWhiteSpace(options.PrinterName) Then
            printDoc.PrinterSettings.PrinterName = options.PrinterName
        End If

        AddHandler printDoc.BeginPrint, Sub(sender, e) OnBeginPrint(options)
        AddHandler printDoc.PrintPage, Sub(sender, e) OnPrintPage(e)
        AddHandler printDoc.EndPrint, Sub(sender, e) OnEndPrint()

        Return printDoc

    End Function

    Private Sub OnBeginPrint(options As PrintOptions)

        _currentOptions = options
        _currentPageIndex = 1
        _currentRecordIndex = 0
        _reportEntries.Clear()

        Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
        Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)

        Select Case options.ReportType
            Case PdfReportType.AlarmHistory
                Dim alarms = _alarmRepository.GetByDateRange(startDt, endDt)
                If options.MaxRecords > 0 AndAlso alarms.Count > options.MaxRecords Then
                    alarms = alarms.Take(options.MaxRecords).ToList()
                End If
                _reportEntries.AddRange(alarms)
                Dim activeCount = alarms.Where(Function(a) a.ClearedTime Is Nothing).Count()
                _summaryText = $"Total Alarms: {alarms.Count} | Active: {activeCount} | Cleared: {alarms.Count - activeCount}"

            Case PdfReportType.RuntimeStatistics
                Dim stats = _runtimeStatisticsRepository.GetByDateRange(startDt, endDt)
                If options.MaxRecords > 0 AndAlso stats.Count > options.MaxRecords Then
                    stats = stats.Take(options.MaxRecords).ToList()
                End If
                _reportEntries.AddRange(stats)
                Dim avgCpu = If(stats.Count > 0, Math.Round(stats.Where(Function(s) s.CpuUsage.HasValue).Select(Function(s) s.CpuUsage.Value).DefaultIfEmpty(0.0).Average(), 2), 0.0)
                _summaryText = $"Total Snapshots: {stats.Count} | Avg CPU Usage: {avgCpu}%"

            Case PdfReportType.PlcStatus
                Dim reportService As New PlcInformationReportService(_plcConnectionManager, _tagRepository, _connectionHistoryRepository, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)
                Dim reportOpts As New PlcInformationReportOptions With {
                    .StartDate = options.StartDate,
                    .EndDate = options.EndDate,
                    .MaxRecords = options.MaxRecords
                }
                Dim stats = reportService.CalculateStatistics(reportOpts)
                _reportEntries.AddRange(stats.PlcSummaries)
                _summaryText = $"Total PLCs: {stats.TotalPlcCount} | Connected: {stats.ConnectedPlcCount} | Rate: {stats.ConnectionRate}% | Total Tags: {stats.TotalConfiguredTags} (Enabled: {stats.EnabledTagsCount})"

            Case PdfReportType.TagReadHistory
                Dim reads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)
                If options.MaxRecords > 0 AndAlso reads.Count > options.MaxRecords Then
                    reads = reads.Take(options.MaxRecords).ToList()
                End If
                _reportEntries.AddRange(reads)
                Dim goodCount = reads.Where(Function(r) r.Quality = TagReadQuality.Good).Count()
                _summaryText = $"Total Reads: {reads.Count} | Good Quality: {goodCount}"

            Case PdfReportType.TagWriteHistory
                Dim writes = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)
                If options.MaxRecords > 0 AndAlso writes.Count > options.MaxRecords Then
                    writes = writes.Take(options.MaxRecords).ToList()
                End If
                _reportEntries.AddRange(writes)
                Dim succCount = writes.Where(Function(w) w.Success).Count()
                _summaryText = $"Total Writes: {writes.Count} | Successful: {succCount}"

            Case PdfReportType.HistoricalAnalytics
                Dim analytics = _historicalAnalyticsService.AnalyzeAllTagReads(startDt, endDt)
                _reportEntries.AddRange(analytics)
                _summaryText = $"Total Tag Types Analyzed: {analytics.Count}"

            Case PdfReportType.SystemHealth
                Dim healthService As New SystemHealthReportService(_runtimeStatisticsRepository, _connectionHistoryRepository, _alarmRepository, _plcConnectionManager, _historicalAnalyticsService, Nothing, Nothing, Nothing, Nothing, _plcConfigurationRepository)
                Dim healthOpts As New SystemHealthReportOptions With {
                    .StartDate = options.StartDate,
                    .EndDate = options.EndDate,
                    .MaxRecords = options.MaxRecords
                }
                Dim stats = healthService.CalculateStatistics(healthOpts)
                _reportEntries.AddRange(stats.CategorySummaries)
                _summaryText = $"Health Score: {stats.HealthScore:F2} / 100.00 | Status: {stats.HealthStatus} | Runtime: {stats.RuntimePerformanceScore:F2}% | Comm: {stats.CommunicationReliabilityScore:F2}% | PLC: {stats.PlcAvailabilityScore:F2}% | Alarm: {stats.AlarmConditionScore:F2}%"
        End Select

    End Sub

    Private Sub OnEndPrint()

        _reportEntries.Clear()
        _summaryText = String.Empty

    End Sub

    Private Sub OnPrintPage(e As PrintPageEventArgs)

        Dim g As Graphics = e.Graphics
        Dim bounds As Rectangle = e.MarginBounds

        Dim left As Single = bounds.Left
        Dim top As Single = bounds.Top
        Dim right As Single = bounds.Right
        Dim bottom As Single = bounds.Bottom
        Dim width As Single = bounds.Width

        ' Fonts
        Using companyFont As New Font("Arial", 9, FontStyle.Bold)
            Using titleFont As New Font("Arial", 16, FontStyle.Bold)
                Using metaFont As New Font("Arial", 8, FontStyle.Regular)
                    Using summaryFont As New Font("Arial", 9, FontStyle.Bold)
                        Using headerFont As New Font("Arial", 8, FontStyle.Bold)
                            Using dataFont As New Font("Arial", 8, FontStyle.Regular)
                                Using footerFont As New Font("Arial", 8, FontStyle.Regular)

                                    Dim y As Single = top

                                    ' 1. Header Metadata
                                    g.DrawString(_currentOptions.CompanyName, companyFont, Brushes.DarkSlateGray, left, y)
                                    y += 14

                                    Dim reportTitle As String = If(Not String.IsNullOrWhiteSpace(_currentOptions.Title), _currentOptions.Title, GetDefaultTitle(_currentOptions.ReportType))
                                    g.DrawString(reportTitle, titleFont, Brushes.Navy, left, y)
                                    y += 24

                                    g.DrawString($"Generation Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", metaFont, Brushes.DimGray, left, y)
                                    y += 12

                                    Dim dateRangeStr As String = "All Time"
                                    If _currentOptions.StartDate.HasValue AndAlso _currentOptions.EndDate.HasValue Then
                                        dateRangeStr = $"{_currentOptions.StartDate.Value:yyyy-MM-dd HH:mm} to {_currentOptions.EndDate.Value:yyyy-MM-dd HH:mm}"
                                    ElseIf _currentOptions.StartDate.HasValue Then
                                        dateRangeStr = $"From {_currentOptions.StartDate.Value:yyyy-MM-dd HH:mm}"
                                    ElseIf _currentOptions.EndDate.HasValue Then
                                        dateRangeStr = $"Until {_currentOptions.EndDate.Value:yyyy-MM-dd HH:mm}"
                                    End If
                                    g.DrawString($"Date Range: {dateRangeStr}", metaFont, Brushes.DimGray, left, y)
                                    y += 14

                                    ' Divider Line
                                    g.DrawLine(Pens.LightGray, left, y, right, y)
                                    y += 8

                                    ' 2. KPI Summary (Page 1 only)
                                    If _currentPageIndex = 1 AndAlso Not String.IsNullOrWhiteSpace(_summaryText) Then
                                        g.DrawString(_summaryText, summaryFont, Brushes.Black, left, y)
                                        y += 18
                                    End If

                                    ' 3. Table Headers
                                    Dim headers As String() = GetHeaders(_currentOptions.ReportType)
                                    Dim colWidths As Single() = GetColumnWidths(_currentOptions.ReportType, width)

                                    Dim headerRect As New RectangleF(left, y, width, 20)
                                    g.FillRectangle(Brushes.DarkSlateGray, headerRect)

                                    Dim curX As Single = left
                                    For i = 0 To headers.Length - 1
                                        Dim cellRect As New RectangleF(curX + 4, y + 3, colWidths(i) - 8, 14)
                                        g.DrawString(headers(i), headerFont, Brushes.White, cellRect)
                                        curX += colWidths(i)
                                    Next
                                    y += 22

                                    ' 4. Data Rows
                                    Dim rowHeight As Single = 18.0F

                                    While _currentRecordIndex < _reportEntries.Count
                                        If y + rowHeight > bottom - 30 Then
                                            ' Page Overflow -> HasMorePages
                                            e.HasMorePages = True
                                            _currentPageIndex += 1

                                            ' Draw Footer for current page
                                            DrawFooter(g, footerFont, left, bottom, width, reportTitle)
                                            Return
                                        End If

                                        Dim item = _reportEntries(_currentRecordIndex)
                                        Dim rowValues = GetRowValues(_currentOptions.ReportType, item)

                                        curX = left
                                        For col = 0 To Math.Min(rowValues.Length - 1, colWidths.Length - 1)
                                            Dim cellRect As New RectangleF(curX + 4, y + 2, colWidths(col) - 8, rowHeight - 4)
                                            g.DrawString(rowValues(col), dataFont, Brushes.Black, cellRect)
                                            curX += colWidths(col)
                                        Next

                                        g.DrawLine(Pens.Gainsboro, left, y + rowHeight, right, y + rowHeight)
                                        y += rowHeight
                                        _currentRecordIndex += 1
                                    End While

                                    ' Reached end of records
                                    e.HasMorePages = False
                                    DrawFooter(g, footerFont, left, bottom, width, reportTitle)

                                End Using
                            End Using
                        End Using
                    End Using
                End Using
            End Using
        End Using

    End Sub

    Private Sub DrawFooter(g As Graphics, font As Font, left As Single, bottom As Single, width As Single, reportTitle As String)

        Dim y As Single = bottom - 15
        g.DrawLine(Pens.LightGray, left, y, left + width, y)
        y += 4

        g.DrawString($"{_currentOptions.CompanyName} - {reportTitle}", font, Brushes.Gray, left, y)
        Dim pageStr As String = $"Page {_currentPageIndex}"
        Dim sz = g.MeasureString(pageStr, font)
        g.DrawString(pageStr, font, Brushes.Gray, left + width - sz.Width, y)

    End Sub

    Private Function GetDefaultTitle(type As PdfReportType) As String

        Select Case type
            Case PdfReportType.AlarmHistory : Return "Alarm History Print Report"
            Case PdfReportType.RuntimeStatistics : Return "Runtime Statistics Print Report"
            Case PdfReportType.PlcStatus : Return "PLC Status Print Report"
            Case PdfReportType.TagReadHistory : Return "Tag Read History Print Report"
            Case PdfReportType.TagWriteHistory : Return "Tag Write History Print Report"
            Case PdfReportType.HistoricalAnalytics : Return "Historical Analytics Print Report"
            Case Else : Return "System Print Report"
        End Select

    End Function

    Private Function GetHeaders(type As PdfReportType) As String()

        Select Case type
            Case PdfReportType.AlarmHistory
                Return New String() {"Raised Time", "Cleared Time", "Severity", "State", "Alarm Name", "Message"}
            Case PdfReportType.RuntimeStatistics
                Return New String() {"Timestamp", "CPU Usage (%)", "Memory (MB)", "Active Threads", "Connected PLCs", "Active Alarms"}
            Case PdfReportType.PlcStatus
                Return New String() {"PLC Name", "CPU Type", "IP Address", "Rack/Slot", "Firmware", "Connection Status", "Total Tags", "Enabled", "Disabled", "Last Connection Time"}
            Case PdfReportType.TagReadHistory
                Return New String() {"Timestamp", "Tag Name", "Address", "Value", "Quality", "Duration (ms)"}
            Case PdfReportType.TagWriteHistory
                Return New String() {"Timestamp", "Tag Name", "Address", "Previous Value", "New Value", "Status", "User"}
            Case PdfReportType.HistoricalAnalytics
                Return New String() {"Tag Name", "Total Reads", "Successful Reads", "Avg Duration (ms)", "Last Read Time"}
            Case PdfReportType.SystemHealth
                Return New String() {"Subsystem Category", "Weight (%)", "Score", "Status", "Metric Summary", "Details"}
            Case Else
                Return New String() {"Info"}
        End Select

    End Function

    Private Function GetColumnWidths(type As PdfReportType, totalWidth As Single) As Single()

        Select Case type
            Case PdfReportType.AlarmHistory
                Return New Single() {totalWidth * 0.16F, totalWidth * 0.16F, totalWidth * 0.10F, totalWidth * 0.10F, totalWidth * 0.18F, totalWidth * 0.30F}
            Case PdfReportType.RuntimeStatistics
                Return New Single() {totalWidth * 0.22F, totalWidth * 0.15F, totalWidth * 0.18F, totalWidth * 0.15F, totalWidth * 0.15F, totalWidth * 0.15F}
            Case PdfReportType.PlcStatus
                Return New Single() {totalWidth * 0.13F, totalWidth * 0.08F, totalWidth * 0.12F, totalWidth * 0.07F, totalWidth * 0.07F, totalWidth * 0.11F, totalWidth * 0.07F, totalWidth * 0.07F, totalWidth * 0.07F, totalWidth * 0.21F}
            Case PdfReportType.TagReadHistory
                Return New Single() {totalWidth * 0.20F, totalWidth * 0.22F, totalWidth * 0.18F, totalWidth * 0.16F, totalWidth * 0.12F, totalWidth * 0.12F}
            Case PdfReportType.TagWriteHistory
                Return New Single() {totalWidth * 0.16F, totalWidth * 0.18F, totalWidth * 0.15F, totalWidth * 0.13F, totalWidth * 0.13F, totalWidth * 0.10F, totalWidth * 0.15F}
            Case PdfReportType.HistoricalAnalytics
                Return New Single() {totalWidth * 0.25F, totalWidth * 0.18F, totalWidth * 0.18F, totalWidth * 0.18F, totalWidth * 0.21F}
            Case PdfReportType.SystemHealth
                Return New Single() {totalWidth * 0.22F, totalWidth * 0.10F, totalWidth * 0.12F, totalWidth * 0.12F, totalWidth * 0.22F, totalWidth * 0.22F}
            Case Else
                Return New Single() {totalWidth}
        End Select

    End Function

    Private Function GetRowValues(type As PdfReportType, item As Object) As String()

        Select Case type
            Case PdfReportType.AlarmHistory
                Dim a = CType(item, AlarmHistoryEntry)
                Return New String() {
                    a.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    If(a.ClearedTime.HasValue, a.ClearedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-"),
                    a.Severity.ToString(),
                    a.State.ToString(),
                    If(a.AlarmName, ""),
                    If(a.Message, "")
                }
            Case PdfReportType.RuntimeStatistics
                Dim s = CType(item, RuntimeStatistics)
                Return New String() {
                    s.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    If(s.CpuUsage.HasValue, $"{s.CpuUsage.Value:F2} %", "-"),
                    If(s.MemoryUsageMB.HasValue, $"{s.MemoryUsageMB.Value:F2} MB", "-"),
                    If(s.ThreadCount.HasValue, s.ThreadCount.Value.ToString(), "-"),
                    s.ConnectedPLCCount.ToString(),
                    s.ActiveAlarmCount.ToString()
                }
            Case PdfReportType.PlcStatus
                If TypeOf item Is PlcItemSummary Then
                    Dim s = CType(item, PlcItemSummary)
                    Return New String() {
                        If(s.Name, "PLC"),
                        If(s.CpuType, "-"),
                        If(s.IpAddress, "-"),
                        $"{s.Rack} / {s.Slot}",
                        If(s.FirmwareVersion, "V1.0"),
                        If(s.IsConnected, "Connected", "Disconnected"),
                        s.TotalTags.ToString(),
                        s.EnabledTags.ToString(),
                        s.DisabledTags.ToString(),
                        If(s.LastConnectionTime.HasValue, s.LastConnectionTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
                    }
                ElseIf TypeOf item Is PLCConnection Then
                    Dim c = CType(item, PLCConnection)
                    Dim cfg = c.Configuration
                    Return New String() {
                        If(cfg?.Name, "PLC"),
                        If(cfg?.CpuType, "-"),
                        If(cfg?.IPAddress, "-"),
                        If(cfg IsNot Nothing, $"{cfg.Rack} / {cfg.Slot}", "-"),
                        "V1.0",
                        If(c.IsConnected, "Connected", "Disconnected"),
                        "0",
                        "0",
                        "0",
                        If(c.ConnectedSince.HasValue, c.ConnectedSince.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
                    }
                Else
                    Return New String() {"-", "-", "-", "-", "-", "-", "-", "-", "-", "-"}
                End If
            Case PdfReportType.TagReadHistory
                Dim r = CType(item, TagReadHistoryEntry)
                Return New String() {
                    r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    If(r.TagName, ""),
                    If(r.Address, ""),
                    If(r.Value IsNot Nothing, r.Value.ToString(), ""),
                    r.Quality.ToString(),
                    r.ReadDurationMs.ToString()
                }
            Case PdfReportType.TagWriteHistory
                Dim w = CType(item, TagWriteHistoryEntry)
                Return New String() {
                    w.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    If(w.TagName, ""),
                    If(w.Address, ""),
                    If(w.PreviousValue IsNot Nothing, w.PreviousValue.ToString(), ""),
                    If(w.NewValue IsNot Nothing, w.NewValue.ToString(), ""),
                    If(w.Success, "Success", "Failed"),
                    If(w.Username, "")
                }
            Case PdfReportType.HistoricalAnalytics
                Dim tr = CType(item, TagReadAnalyticsResult)
                Return New String() {
                    If(tr.TagName, ""),
                    tr.TotalReadCount.ToString(),
                    tr.SuccessfulReadCount.ToString(),
                    If(tr.AverageReadDurationMs.HasValue, $"{tr.AverageReadDurationMs.Value:F2}", "-"),
                    If(tr.LastReadTime.HasValue, tr.LastReadTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "-")
                }
            Case PdfReportType.SystemHealth
                Dim cat = CType(item, SystemHealthCategorySummary)
                Return New String() {
                    If(cat.CategoryName, ""),
                    $"{cat.WeightPercent}%",
                    $"{cat.CategoryScore:F2}",
                    If(cat.HealthStatus, ""),
                    If(cat.MetricValueStr, ""),
                    If(cat.SummaryText, "")
                }
            Case Else
                Return New String() {"-"}
        End Select

    End Function

End Class
