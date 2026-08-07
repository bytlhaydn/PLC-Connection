Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 28.3: Comprehensive Performance Profiler Service.
''' Analyzes CPU %, Memory MB, Working Set, Thread Counts, read/write operation latency, and detects slow operations & bottlenecks.
''' Calculates a deterministic Performance Score (0-100) using existing history repositories without opening new PLC connections.
''' </summary>
Public Class PerformanceProfilerService

    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _historicalAnalyticsService As HistoricalAnalyticsService
    Private ReadOnly _communicationDiagnosticsService As CommunicationDiagnosticsService
    Private ReadOnly _systemBenchmarkService As SystemBenchmarkService
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Public Sub New(runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   historicalAnalyticsService As HistoricalAnalyticsService,
                   Optional communicationDiagnosticsService As CommunicationDiagnosticsService = Nothing,
                   Optional systemBenchmarkService As SystemBenchmarkService = Nothing,
                   Optional tagReadHistoryRepository As TagReadHistoryRepository = Nothing,
                   Optional tagWriteHistoryRepository As TagWriteHistoryRepository = Nothing,
                   Optional plcConnectionManager As PLCConnectionManager = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing)

        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _historicalAnalyticsService = historicalAnalyticsService
        _communicationDiagnosticsService = communicationDiagnosticsService
        _systemBenchmarkService = systemBenchmarkService
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository
        _plcConnectionManager = plcConnectionManager
        _plcConfigurationRepository = plcConfigurationRepository

    End Sub

    ''' <summary>
    ''' Executes performance profiling asynchronously.
    ''' Reuses materialized statistics without opening extra connections or interrupting PLC polling.
    ''' </summary>
    Public Async Function ExecuteProfilingAsync(options As PerformanceProfilerOptions) As Task(Of PerformanceProfilerResult)

        Return Await Task.Run(
            Function()
                Dim result As New PerformanceProfilerResult()

                If options Is Nothing Then
                    result.ErrorMessage = "Profiling options cannot be null."
                    Return result
                End If

                Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
                Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
                result.StartDate = startDt
                result.EndDate = endDt
                result.SlowOperationThresholdMs = If(options.SlowOperationThresholdMs > 0, options.SlowOperationThresholdMs, 500)

                ' 1. Analyze runtime resource statistics (CPU, Memory, Working Set, Threads)
                If _historicalAnalyticsService IsNot Nothing Then
                    Dim analytics = _historicalAnalyticsService.AnalyzeRuntimeHistory(startDt, endDt)
                    result.TotalRuntimeSnapshots = analytics.SampleCount
                    result.AverageCpuUsage = Math.Round(analytics.AverageCpuUsage.GetValueOrDefault(0.0), 2)
                    result.PeakCpuUsage = Math.Round(analytics.MaxCpuUsage.GetValueOrDefault(0.0), 2)
                    result.AverageMemoryMB = Math.Round(analytics.AverageMemoryUsageMB.GetValueOrDefault(0.0), 2)
                    result.PeakMemoryMB = Math.Round(analytics.MaxMemoryUsageMB.GetValueOrDefault(0.0), 2)
                    result.AverageWorkingSetMB = Math.Round(analytics.AverageWorkingSetMB.GetValueOrDefault(0.0), 2)
                    result.PeakWorkingSetMB = Math.Round(analytics.PeakWorkingSetMB.GetValueOrDefault(0.0), 2)
                    result.AverageThreadCount = Math.Round(analytics.AverageThreadCount.GetValueOrDefault(0.0), 2)
                    result.PeakThreadCount = analytics.PeakThreadCount.GetValueOrDefault(0)
                End If

                ' 2. Fetch tag read and write operation histories
                Dim allReads As New List(Of TagReadHistoryEntry)()
                If _tagReadHistoryRepository IsNot Nothing Then
                    allReads = _tagReadHistoryRepository.GetByDateRange(startDt, endDt)
                End If

                Dim allWrites As New List(Of TagWriteHistoryEntry)()
                If _tagWriteHistoryRepository IsNot Nothing Then
                    allWrites = _tagWriteHistoryRepository.GetByDateRange(startDt, endDt)
                End If

                ' Apply max record truncation if specified
                If options.MaxRecords > 0 Then
                    If allReads.Count > options.MaxRecords Then allReads = allReads.Take(options.MaxRecords).ToList()
                    If allWrites.Count > options.MaxRecords Then allWrites = allWrites.Take(options.MaxRecords).ToList()
                End If

                result.TotalReadsProfiled = allReads.Count
                result.TotalWritesProfiled = allWrites.Count

                ' 3. Combined Latency & Slow Operations Profiling
                Dim durations As New List(Of Double)()
                If allReads.Count > 0 Then durations.AddRange(allReads.Select(Function(r) CDbl(r.ReadDurationMs)))
                If allWrites.Count > 0 Then durations.AddRange(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)))

                If durations.Count > 0 Then
                    result.AverageLatencyMs = Math.Round(durations.Average(), 2)
                    result.MinLatencyMs = Math.Round(durations.Min(), 2)
                    result.MaxLatencyMs = Math.Round(durations.Max(), 2)
                End If

                Dim slowReadCount = allReads.Where(Function(r) r.ReadDurationMs > result.SlowOperationThresholdMs).Count()
                Dim slowWriteCount = allWrites.Where(Function(w) w.WriteDurationMs > result.SlowOperationThresholdMs).Count()
                result.SlowOperationCount = slowReadCount + slowWriteCount

                ' 4. Bottleneck Detection
                If result.AverageCpuUsage > 75.0 Then
                    result.IdentifiedBottlenecks.Add("High Average CPU Usage (>75%)")
                End If
                If result.PeakCpuUsage > 90.0 Then
                    result.IdentifiedBottlenecks.Add("High Peak CPU Spike (>90%)")
                End If
                If result.AverageMemoryMB > 250.0 Then
                    result.IdentifiedBottlenecks.Add("Elevated Memory Footprint (>250 MB)")
                End If
                If result.AverageLatencyMs > 250.0 Then
                    result.IdentifiedBottlenecks.Add("High Operation Latency (>250 ms)")
                End If
                If result.SlowOperationCount > 0 Then
                    result.IdentifiedBottlenecks.Add($"Detected {result.SlowOperationCount} slow operations exceeding {result.SlowOperationThresholdMs} ms threshold.")
                End If
                If result.AverageThreadCount > 40.0 Then
                    result.IdentifiedBottlenecks.Add("High Active Thread Count (>40 threads)")
                End If

                If result.IdentifiedBottlenecks.Count = 0 Then
                    result.IdentifiedBottlenecks.Add("No critical performance bottlenecks identified.")
                End If

                ' 5. Per-PLC Performance Summary
                Dim configs As New List(Of PLCConfiguration)()
                If _plcConfigurationRepository IsNot Nothing Then
                    configs.AddRange(_plcConfigurationRepository.GetAll())
                End If

                If configs.Count = 0 AndAlso _plcConnectionManager IsNot Nothing Then
                    For Each conn In _plcConnectionManager.GetAllConnections()
                        If conn.Configuration IsNot Nothing Then configs.Add(conn.Configuration)
                    Next
                End If

                If Not String.IsNullOrWhiteSpace(options.PlcName) Then
                    configs = configs.Where(Function(c) c.Name IsNot Nothing AndAlso c.Name.IndexOf(options.PlcName, StringComparison.OrdinalIgnoreCase) >= 0).ToList()
                End If
                If options.PlcId.HasValue Then
                    configs = configs.Where(Function(c) c.Id = options.PlcId.Value).ToList()
                End If

                For Each cfg In configs

                    If options.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("Performance profiling cancelled by user request.", "PerformanceProfilerService")
                        Exit For
                    End If

                    Dim plcItem As New PlcPerformanceProfile With {
                        .PlcId = cfg.Id,
                        .PlcName = If(cfg.Name, "PLC"),
                        .IpAddress = If(cfg.IPAddress, "-")
                    }

                    Dim liveConn As PLCConnection = Nothing
                    If _plcConnectionManager IsNot Nothing Then
                        liveConn = _plcConnectionManager.GetConnection(cfg.Id)
                    End If

                    If liveConn IsNot Nothing Then
                        plcItem.IsConnected = liveConn.IsConnected
                    Else
                        plcItem.IsConnected = cfg.IsConnected
                    End If

                    plcItem.TotalReads = allReads.Count
                    If allReads.Count > 0 Then
                        plcItem.AverageReadMs = Math.Round(allReads.Select(Function(r) CDbl(r.ReadDurationMs)).Average(), 2)
                        plcItem.PeakReadMs = Math.Round(allReads.Select(Function(r) CDbl(r.ReadDurationMs)).Max(), 2)
                    End If

                    plcItem.TotalWrites = allWrites.Count
                    If allWrites.Count > 0 Then
                        plcItem.AverageWriteMs = Math.Round(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)).Average(), 2)
                        plcItem.PeakWriteMs = Math.Round(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)).Max(), 2)
                    End If

                    Dim plcDurations As New List(Of Double)()
                    If plcItem.TotalReads > 0 Then plcDurations.AddRange(allReads.Select(Function(r) CDbl(r.ReadDurationMs)))
                    If plcItem.TotalWrites > 0 Then plcDurations.AddRange(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)))

                    If plcDurations.Count > 0 Then
                        plcItem.AverageLatencyMs = Math.Round(plcDurations.Average(), 2)
                    End If

                    plcItem.SlowOperationCount = allReads.Where(Function(r) r.ReadDurationMs > result.SlowOperationThresholdMs).Count() +
                                                 allWrites.Where(Function(w) w.WriteDurationMs > result.SlowOperationThresholdMs).Count()

                    ' Per-PLC Performance Score (0-100)
                    Dim pCpuScore = Math.Max(0.0, 100.0 - result.AverageCpuUsage)
                    Dim pLatScore = Math.Max(0.0, 100.0 - (plcItem.AverageLatencyMs / 5.0))
                    Dim pDeduction = plcItem.SlowOperationCount * 2.0
                    plcItem.PerformanceScore = Math.Max(0.0, Math.Round((pCpuScore * 0.5) + (pLatScore * 0.5) - pDeduction, 2))
                    plcItem.PerformanceStatus = PerformanceProfilerResult.MapScoreToStatus(plcItem.PerformanceScore)

                    result.PlcProfiles.Add(plcItem)

                Next

                ' 6. Deterministic Overall Performance Score Calculation (0-100)
                ' Weightings: 30% Resource Health, 40% Latency & Bottlenecks, 30% Thread & Operational Health
                Dim cpuScore = Math.Max(0.0, 100.0 - result.AverageCpuUsage)
                Dim memScore = If(result.AverageMemoryMB <= 200.0, 100.0, Math.Max(0.0, 100.0 - ((result.AverageMemoryMB - 200.0) / 5.0)))
                Dim resourceScore = Math.Round((cpuScore * 0.5) + (memScore * 0.5), 2)

                Dim latScore = Math.Max(0.0, 100.0 - (result.AverageLatencyMs / 5.0))
                Dim slowDeduction = result.SlowOperationCount * 2.0
                Dim latBottleneckScore = Math.Max(0.0, Math.Round(latScore - slowDeduction, 2))

                Dim threadScore = If(result.AverageThreadCount <= 25.0, 100.0, Math.Max(0.0, Math.Round(100.0 - (result.AverageThreadCount - 25.0) * 2.0, 2)))

                result.OverallPerformanceScore = Math.Round((resourceScore * 0.30) + (latBottleneckScore * 0.40) + (threadScore * 0.30), 2)
                result.OverallPerformanceStatus = PerformanceProfilerResult.MapScoreToStatus(result.OverallPerformanceScore)

                LoggingService.Instance.LogInfo($"Performance Profiler session completed: Score: {result.OverallPerformanceScore:F2} ({result.OverallPerformanceStatus}), Avg CPU: {result.AverageCpuUsage}%, Avg Mem: {result.AverageMemoryMB} MB, Avg Latency: {result.AverageLatencyMs} ms, Slow Ops: {result.SlowOperationCount}.", "PerformanceProfilerService")

                Return result

            End Function)

    End Function

End Class
