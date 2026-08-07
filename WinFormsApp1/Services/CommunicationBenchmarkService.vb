Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 30.3: Comprehensive Communication Benchmark Service.
''' Measures read throughput (ops/sec, tags/sec), write throughput (ops/sec, tags/sec),
''' round-trip latency (min/avg/max ms), and calculates a deterministic Benchmark Score (0-100)
''' using existing BatchReadService and BatchWriteService infrastructure under controlled conditions.
''' </summary>
Public Class CommunicationBenchmarkService

    Private ReadOnly _batchReadService As BatchReadService
    Private ReadOnly _batchWriteService As BatchWriteService
    Private ReadOnly _communicationDiagnosticsService As CommunicationDiagnosticsService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository

    Public Sub New(batchReadService As BatchReadService,
                   batchWriteService As BatchWriteService,
                   plcConnectionManager As PLCConnectionManager,
                   Optional communicationDiagnosticsService As CommunicationDiagnosticsService = Nothing,
                   Optional tagRepository As TagRepository = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing,
                   Optional runtimeStatisticsRepository As RuntimeStatisticsRepository = Nothing)

        _batchReadService = batchReadService
        _batchWriteService = batchWriteService
        _plcConnectionManager = plcConnectionManager
        _communicationDiagnosticsService = communicationDiagnosticsService
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _runtimeStatisticsRepository = runtimeStatisticsRepository

    End Sub

    ''' <summary>
    ''' Executes communication benchmark analysis asynchronously over configured iteration passes.
    ''' Measures read/write throughput and round-trip latency over existing active PLC connections without interrupting polling.
    ''' </summary>
    Public Async Function ExecuteBenchmarkAsync(options As CommunicationBenchmarkOptions) As Task(Of CommunicationBenchmarkResult)

        Return Await Task.Run(
            Async Function()
                Dim result As New CommunicationBenchmarkResult()

                If options Is Nothing Then
                    result.ErrorMessage = "Communication benchmark options cannot be null."
                    Return result
                End If

                If _batchReadService Is Nothing OrElse _batchWriteService Is Nothing Then
                    result.ErrorMessage = "BatchReadService or BatchWriteService is not initialized."
                    Return result
                End If

                Dim iterations As Integer = Math.Min(Math.Max(1, options.Iterations), 1000)
                Dim batchSize As Integer = Math.Min(Math.Max(1, options.BatchSize), 500)

                result.IterationsRequested = iterations
                result.BatchSize = batchSize

                Dim overallSw As Stopwatch = Stopwatch.StartNew()

                ' 1. Determine target PLC configurations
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

                ' 2. Execute benchmark for each target PLC
                For Each cfg In configs

                    If options.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("Communication benchmark cancelled by user request.", "CommunicationBenchmarkService")
                        Exit For
                    End If

                    Dim plcItem As New PlcBenchmarkItem With {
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

                    If Not plcItem.IsConnected Then
                        plcItem.PlcBenchmarkScore = 0.0
                        plcItem.PlcBenchmarkStatus = "Critical"
                        result.PlcItems.Add(plcItem)
                        Continue For
                    End If

                    ' Determine tags for benchmarking
                    Dim plcTags As New List(Of Tag)()
                    If _tagRepository IsNot Nothing Then
                        plcTags = _tagRepository.GetAll().Where(Function(t) t.Enabled AndAlso ((t.PLCId.HasValue AndAlso t.PLCId.Value = cfg.Id) OrElse String.Equals(t.PLCName, cfg.Name, StringComparison.OrdinalIgnoreCase))).ToList()
                    End If

                    If plcTags.Count > batchSize Then
                        plcTags = plcTags.Take(batchSize).ToList()
                    End If

                    If plcTags.Count = 0 Then
                        plcTags.Add(New Tag With {.Name = "BenchTag_1", .Address = "DB1.DBD0", .DataType = "INT", .Enabled = True})
                    End If

                    Dim roundTripDurations As New List(Of Double)()
                    Dim readTagsCount As Integer = 0
                    Dim writeTagsCount As Integer = 0

                    ' Read Benchmark Passes
                    Dim readSw As Stopwatch = Stopwatch.StartNew()
                    For i = 1 To iterations
                        If options.CancellationToken.IsCancellationRequested Then Exit For
                        Dim passSw = Stopwatch.StartNew()
                        Try
                            Dim readReq As New BatchReadRequest With {
                                .SelectedTags = plcTags,
                                .MaxBatchSize = batchSize,
                                .CancellationToken = options.CancellationToken
                            }
                            Dim readRes = Await _batchReadService.ExecuteBatchReadAsync(readReq)
                            passSw.Stop()
                            plcItem.ReadIterationsCompleted += 1
                            readTagsCount += readRes.TotalRequestedCount
                            roundTripDurations.Add(CDbl(readRes.TotalBatchDurationMs))
                        Catch ex As Exception
                            passSw.Stop()
                        End Try
                    Next
                    readSw.Stop()

                    ' Write Benchmark Passes
                    Dim writeSw As Stopwatch = Stopwatch.StartNew()
                    Dim writeItems As New List(Of BatchWriteItem)()
                    For Each t In plcTags
                        writeItems.Add(New BatchWriteItem(t, 1))
                    Next

                    For i = 1 To iterations
                        If options.CancellationToken.IsCancellationRequested Then Exit For
                        Dim passSw = Stopwatch.StartNew()
                        Try
                            Dim writeReq As New BatchWriteRequest With {
                                .Items = writeItems,
                                .MaxBatchSize = batchSize,
                                .CancellationToken = options.CancellationToken
                            }
                            Dim writeRes = Await _batchWriteService.ExecuteBatchWriteAsync(writeReq)
                            passSw.Stop()
                            plcItem.WriteIterationsCompleted += 1
                            writeTagsCount += writeRes.TotalRequestedCount
                            roundTripDurations.Add(CDbl(writeRes.TotalBatchDurationMs))
                        Catch ex As Exception
                            passSw.Stop()
                        End Try
                    Next
                    writeSw.Stop()

                    ' Calculate Throughput Metrics
                    Dim readTotalSec = Math.Max(0.001, readSw.ElapsedMilliseconds / 1000.0)
                    Dim writeTotalSec = Math.Max(0.001, writeSw.ElapsedMilliseconds / 1000.0)

                    plcItem.ReadOpsPerSec = Math.Round(plcItem.ReadIterationsCompleted / readTotalSec, 2)
                    plcItem.ReadTagsPerSec = Math.Round(readTagsCount / readTotalSec, 2)
                    plcItem.WriteOpsPerSec = Math.Round(plcItem.WriteIterationsCompleted / writeTotalSec, 2)
                    plcItem.WriteTagsPerSec = Math.Round(writeTagsCount / writeTotalSec, 2)

                    If roundTripDurations.Count > 0 Then
                        plcItem.MinRoundTripMs = Math.Round(roundTripDurations.Min(), 2)
                        plcItem.AvgRoundTripMs = Math.Round(roundTripDurations.Average(), 2)
                        plcItem.MaxRoundTripMs = Math.Round(roundTripDurations.Max(), 2)
                    End If

                    ' Deterministic Benchmark Score Calculation (0-100)
                    ' Weightings: 30% Read Throughput (vs 25 ops/s), 30% Write Throughput (vs 25 ops/s), 40% Round-trip Latency (vs 50ms)
                    Dim readTpScore = Math.Min(100.0, Math.Round((plcItem.ReadOpsPerSec / 25.0) * 100.0, 2))
                    Dim writeTpScore = Math.Min(100.0, Math.Round((plcItem.WriteOpsPerSec / 25.0) * 100.0, 2))
                    Dim latScore = If(plcItem.AvgRoundTripMs <= 0.0, 100.0, Math.Max(0.0, Math.Round(100.0 - (plcItem.AvgRoundTripMs / 2.0), 2)))

                    plcItem.PlcBenchmarkScore = Math.Round((readTpScore * 0.30) + (writeTpScore * 0.30) + (latScore * 0.40), 2)
                    plcItem.PlcBenchmarkStatus = CommunicationBenchmarkResult.MapScoreToStatus(plcItem.PlcBenchmarkScore)

                    result.PlcItems.Add(plcItem)

                Next

                overallSw.Stop()
                result.TotalDurationMs = overallSw.ElapsedMilliseconds
                result.TotalIterationsExecuted = result.PlcItems.Sum(Function(i) i.ReadIterationsCompleted + i.WriteIterationsCompleted)

                If result.PlcItems.Count > 0 Then
                    result.OverallReadOpsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.ReadOpsPerSec), 2)
                    result.OverallReadTagsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.ReadTagsPerSec), 2)
                    result.OverallWriteOpsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.WriteOpsPerSec), 2)
                    result.OverallWriteTagsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.WriteTagsPerSec), 2)

                    result.OverallAvgRoundTripMs = Math.Round(result.PlcItems.Where(Function(i) i.AvgRoundTripMs > 0).Select(Function(i) i.AvgRoundTripMs).DefaultIfEmpty(0.0).Average(), 2)
                    result.OverallMinRoundTripMs = Math.Round(result.PlcItems.Where(Function(i) i.MinRoundTripMs > 0).Select(Function(i) i.MinRoundTripMs).DefaultIfEmpty(0.0).Min(), 2)
                    result.OverallMaxRoundTripMs = Math.Round(result.PlcItems.Select(Function(i) i.MaxRoundTripMs).DefaultIfEmpty(0.0).Max(), 2)
                    result.OverallBenchmarkScore = Math.Round(result.PlcItems.Average(Function(i) i.PlcBenchmarkScore), 2)
                Else
                    result.OverallBenchmarkScore = 100.0
                End If

                result.OverallBenchmarkStatus = CommunicationBenchmarkResult.MapScoreToStatus(result.OverallBenchmarkScore)
                result.SummaryText = $"Communication Benchmark ({iterations} iterations, batch {batchSize}) completed: Read {result.OverallReadOpsPerSec} ops/sec, Write {result.OverallWriteOpsPerSec} ops/sec, Latency {result.OverallAvgRoundTripMs} ms, Score: {result.OverallBenchmarkScore:F2} ({result.OverallBenchmarkStatus})."

                LoggingService.Instance.LogInfo($"Communication Benchmark completed: {result.SummaryText}", "CommunicationBenchmarkService")

                Return result

            End Function)

    End Function

End Class
