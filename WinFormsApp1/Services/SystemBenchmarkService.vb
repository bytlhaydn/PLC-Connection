Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 28.2: Comprehensive System Benchmark Service.
''' Measures PLC read/write throughput (Tags/sec), batch operation latency (ms),
''' and calculates a deterministic overall Benchmark Score (0-100) using existing BatchReadService and BatchWriteService.
''' </summary>
Public Class SystemBenchmarkService

    Private ReadOnly _batchReadService As BatchReadService
    Private ReadOnly _batchWriteService As BatchWriteService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository

    Public Sub New(batchReadService As BatchReadService,
                   batchWriteService As BatchWriteService,
                   plcConnectionManager As PLCConnectionManager,
                   tagRepository As TagRepository,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing,
                   Optional runtimeStatisticsRepository As RuntimeStatisticsRepository = Nothing)

        _batchReadService = batchReadService
        _batchWriteService = batchWriteService
        _plcConnectionManager = plcConnectionManager
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _runtimeStatisticsRepository = runtimeStatisticsRepository

    End Sub

    ''' <summary>
    ''' Executes system throughput and latency benchmarks asynchronously.
    ''' Reuses BatchReadService and BatchWriteService over existing PLC connections without interrupting polling.
    ''' </summary>
    Public Async Function ExecuteBenchmarkAsync(options As SystemBenchmarkOptions) As Task(Of SystemBenchmarkResult)

        Return Await Task.Run(
            Function()
                Dim result As New SystemBenchmarkResult()

                If options Is Nothing Then
                    result.ErrorMessage = "Benchmark options cannot be null."
                    Return result
                End If

                If _batchReadService Is Nothing OrElse _batchWriteService Is Nothing Then
                    result.ErrorMessage = "BatchReadService or BatchWriteService is not initialized."
                    Return result
                End If

                Dim iterations As Integer = Math.Min(Math.Max(1, options.Iterations), If(options.MaxIterationCount > 0, options.MaxIterationCount, 50))
                Dim batchSize As Integer = Math.Min(Math.Max(1, options.BatchSize), If(options.MaxBatchSize > 0, options.MaxBatchSize, 500))

                Dim systemStopwatch As Stopwatch = Stopwatch.StartNew()

                ' 1. Determine target PLC list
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

                ' 2. Execute benchmark iterations per PLC
                For Each cfg In configs

                    If options.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("System benchmark cancelled by user request.", "SystemBenchmarkService")
                        Exit For
                    End If

                    Dim plcRes As New PlcBenchmarkResult With {
                        .PlcId = cfg.Id,
                        .PlcName = If(cfg.Name, "PLC"),
                        .IpAddress = If(cfg.IPAddress, "-")
                    }

                    ' Verify connection state
                    Dim liveConn As PLCConnection = Nothing
                    If _plcConnectionManager IsNot Nothing Then
                        liveConn = _plcConnectionManager.GetConnection(cfg.Id)
                    End If

                    If liveConn IsNot Nothing Then
                        plcRes.IsConnected = liveConn.IsConnected
                    Else
                        plcRes.IsConnected = cfg.IsConnected
                    End If

                    If Not plcRes.IsConnected Then
                        plcRes.BenchmarkScore = 0.0
                        plcRes.BenchmarkStatus = "Critical"
                        result.PlcResults.Add(plcRes)
                        Continue For
                    End If

                    ' Determine tags to benchmark for this PLC
                    Dim plcTags As New List(Of Tag)()
                    If _tagRepository IsNot Nothing Then
                        plcTags = _tagRepository.GetAll().Where(Function(t) t.Enabled AndAlso ((t.PLCId.HasValue AndAlso t.PLCId.Value = cfg.Id) OrElse String.Equals(t.PLCName, cfg.Name, StringComparison.OrdinalIgnoreCase))).ToList()

                        If plcTags.Count = 0 Then
                            plcTags = _tagRepository.GetAll().Where(Function(t) t.Enabled).ToList()
                        End If
                    End If

                    If plcTags.Count > batchSize Then
                        plcTags = plcTags.Take(batchSize).ToList()
                    End If

                    If plcTags.Count = 0 Then
                        ' Create fallback benchmark tag for timing execution if none in repository
                        plcTags.Add(New Tag With {.Name = "BenchTag_1", .Address = "DB1.DBD0", .DataType = "INT", .Enabled = True})
                    End If

                    ' Read Throughput Benchmark
                    Dim readDurations As New List(Of Double)()
                    For iter = 1 To iterations

                        If options.CancellationToken.IsCancellationRequested Then
                            result.IsCancelled = True
                            Exit For
                        End If

                        Dim readReq As New BatchReadRequest With {
                            .SelectedTags = plcTags,
                            .MaxBatchSize = batchSize,
                            .CancellationToken = options.CancellationToken
                        }

                        Dim readBatchRes = _batchReadService.ExecuteBatchReadAsync(readReq).GetAwaiter().GetResult()
                        plcRes.ReadTotalTags += readBatchRes.TotalRequestedCount
                        plcRes.ReadSuccessfulTags += readBatchRes.SuccessfulCount
                        plcRes.ReadFailedTags += readBatchRes.FailedCount
                        plcRes.ReadTotalDurationMs += readBatchRes.TotalBatchDurationMs

                        readDurations.AddRange(readBatchRes.TagResults.Where(Function(r) r.IsSuccess).Select(Function(r) CDbl(r.ReadDurationMs)))

                    Next

                    If plcRes.ReadTotalDurationMs > 0 Then
                        plcRes.ReadThroughputTagsPerSec = Math.Round((plcRes.ReadSuccessfulTags / (plcRes.ReadTotalDurationMs / 1000.0)), 2)
                    Else
                        plcRes.ReadThroughputTagsPerSec = 0.0
                    End If

                    If readDurations.Count > 0 Then
                        plcRes.ReadAvgLatencyMs = Math.Round(readDurations.Average(), 2)
                    End If

                    ' Write Throughput Benchmark
                    Dim writeItems As New List(Of BatchWriteItem)()
                    For Each t In plcTags
                        writeItems.Add(New BatchWriteItem(t, 1))
                    Next

                    Dim writeDurations As New List(Of Double)()
                    For iter = 1 To iterations

                        If options.CancellationToken.IsCancellationRequested Then
                            result.IsCancelled = True
                            Exit For
                        End If

                        Dim writeReq As New BatchWriteRequest With {
                            .Items = writeItems,
                            .MaxBatchSize = batchSize,
                            .CancellationToken = options.CancellationToken
                        }

                        Dim writeBatchRes = _batchWriteService.ExecuteBatchWriteAsync(writeReq).GetAwaiter().GetResult()
                        plcRes.WriteTotalTags += writeBatchRes.TotalRequestedCount
                        plcRes.WriteSuccessfulTags += writeBatchRes.SuccessfulCount
                        plcRes.WriteFailedTags += writeBatchRes.FailedCount
                        plcRes.WriteTotalDurationMs += writeBatchRes.TotalBatchDurationMs

                        writeDurations.AddRange(writeBatchRes.TagResults.Where(Function(r) r.IsSuccess).Select(Function(r) CDbl(r.WriteDurationMs)))

                    Next

                    If plcRes.WriteTotalDurationMs > 0 Then
                        plcRes.WriteThroughputTagsPerSec = Math.Round((plcRes.WriteSuccessfulTags / (plcRes.WriteTotalDurationMs / 1000.0)), 2)
                    Else
                        plcRes.WriteThroughputTagsPerSec = 0.0
                    End If

                    If writeDurations.Count > 0 Then
                        plcRes.WriteAvgLatencyMs = Math.Round(writeDurations.Average(), 2)
                    End If

                    ' Combined Latency Statistics
                    Dim allDurations As New List(Of Double)()
                    allDurations.AddRange(readDurations)
                    allDurations.AddRange(writeDurations)

                    If allDurations.Count > 0 Then
                        plcRes.AverageLatencyMs = Math.Round(allDurations.Average(), 2)
                        plcRes.MinLatencyMs = Math.Round(allDurations.Min(), 2)
                        plcRes.MaxLatencyMs = Math.Round(allDurations.Max(), 2)
                    End If

                    ' Deterministic Benchmark Score Calculation (0-100)
                    ' Weightings: 40% Read Throughput (vs 100 T/s), 30% Write Throughput (vs 50 T/s), 30% Latency (vs 100ms)
                    Dim readScore = Math.Min(100.0, Math.Round((plcRes.ReadThroughputTagsPerSec / 100.0) * 100.0, 2))
                    Dim writeScore = Math.Min(100.0, Math.Round((plcRes.WriteThroughputTagsPerSec / 50.0) * 100.0, 2))
                    Dim latScore = If(plcRes.AverageLatencyMs <= 0.0, 100.0, Math.Max(0.0, Math.Round(100.0 - (plcRes.AverageLatencyMs / 2.0), 2)))

                    plcRes.BenchmarkScore = Math.Round((readScore * 0.40) + (writeScore * 0.30) + (latScore * 0.30), 2)
                    plcRes.BenchmarkStatus = SystemBenchmarkResult.MapScoreToStatus(plcRes.BenchmarkScore)

                    result.PlcResults.Add(plcRes)

                Next

                systemStopwatch.Stop()
                result.TotalBenchmarkDurationMs = systemStopwatch.ElapsedMilliseconds
                result.TotalPlcsBenchmarked = result.PlcResults.Count
                result.TotalReadTagsProcessed = result.PlcResults.Sum(Function(r) r.ReadTotalTags)
                result.TotalWriteTagsProcessed = result.PlcResults.Sum(Function(r) r.WriteTotalTags)

                If result.TotalPlcsBenchmarked > 0 Then
                    result.OverallReadThroughputTagsPerSec = Math.Round(result.PlcResults.Average(Function(r) r.ReadThroughputTagsPerSec), 2)
                    result.OverallWriteThroughputTagsPerSec = Math.Round(result.PlcResults.Average(Function(r) r.WriteThroughputTagsPerSec), 2)
                    result.OverallAverageLatencyMs = Math.Round(result.PlcResults.Where(Function(r) r.AverageLatencyMs > 0).Select(Function(r) r.AverageLatencyMs).DefaultIfEmpty(0.0).Average(), 2)
                    result.OverallMinLatencyMs = Math.Round(result.PlcResults.Where(Function(r) r.MinLatencyMs > 0).Select(Function(r) r.MinLatencyMs).DefaultIfEmpty(0.0).Min(), 2)
                    result.OverallMaxLatencyMs = Math.Round(result.PlcResults.Select(Function(r) r.MaxLatencyMs).DefaultIfEmpty(0.0).Max(), 2)
                    result.OverallBenchmarkScore = Math.Round(result.PlcResults.Average(Function(r) r.BenchmarkScore), 2)
                Else
                    result.OverallBenchmarkScore = 100.0
                End If

                result.OverallBenchmarkStatus = SystemBenchmarkResult.MapScoreToStatus(result.OverallBenchmarkScore)

                LoggingService.Instance.LogInfo($"System Benchmark completed: {result.TotalPlcsBenchmarked} PLCs benchmarked, Score: {result.OverallBenchmarkScore:F2} ({result.OverallBenchmarkStatus}), Read Throughput: {result.OverallReadThroughputTagsPerSec} T/s, Write Throughput: {result.OverallWriteThroughputTagsPerSec} T/s in {result.TotalBenchmarkDurationMs} ms.", "SystemBenchmarkService")

                Return result

            End Function)

    End Function

End Class
