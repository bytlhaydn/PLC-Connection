Imports System
Imports System.Collections.Concurrent
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 30.1: Comprehensive Stress Testing Service.
''' Evaluates application stability, throughput (ops/sec, tags/sec), and communication reliability under high-load
''' batch read and write workloads using existing BatchReadService and BatchWriteService infrastructure.
''' </summary>
Public Class StressTestingService

    Private ReadOnly _batchReadService As BatchReadService
    Private ReadOnly _batchWriteService As BatchWriteService
    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _communicationDiagnosticsService As CommunicationDiagnosticsService
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository

    Public Sub New(batchReadService As BatchReadService,
                   batchWriteService As BatchWriteService,
                   plcConnectionManager As PLCConnectionManager,
                   tagRepository As TagRepository,
                   Optional communicationDiagnosticsService As CommunicationDiagnosticsService = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing,
                   Optional runtimeStatisticsRepository As RuntimeStatisticsRepository = Nothing)

        _batchReadService = batchReadService
        _batchWriteService = batchWriteService
        _plcConnectionManager = plcConnectionManager
        _tagRepository = tagRepository
        _communicationDiagnosticsService = communicationDiagnosticsService
        _plcConfigurationRepository = plcConfigurationRepository
        _runtimeStatisticsRepository = runtimeStatisticsRepository

    End Sub

    ''' <summary>
    ''' Executes high-load stress testing asynchronously over configured concurrent workers for a target duration.
    ''' Reuses BatchReadService and BatchWriteService over existing active PLC connections without interrupting polling.
    ''' </summary>
    Public Async Function ExecuteStressTestAsync(options As StressTestOptions) As Task(Of StressTestResult)

        Dim result As New StressTestResult()

        If options Is Nothing Then
            result.ErrorMessage = "Stress test options cannot be null."
            Return result
        End If

        If _batchReadService Is Nothing OrElse _batchWriteService Is Nothing Then
            result.ErrorMessage = "BatchReadService or BatchWriteService is not initialized."
            Return result
        End If

        Dim workers As Integer = Math.Min(Math.Max(1, options.ConcurrentWorkers), 32)
        Dim durationSec As Integer = Math.Min(Math.Max(1, options.TestDurationSeconds), 300)
        Dim batchSize As Integer = Math.Min(Math.Max(1, options.BatchSize), 500)
        Dim workload As String = If(String.IsNullOrWhiteSpace(options.WorkloadType), "Mixed", options.WorkloadType)

        result.WorkloadType = workload
        result.ConcurrentWorkers = workers
        result.TestDurationSeconds = durationSec

        Dim overallSw As Stopwatch = Stopwatch.StartNew()

        ' 1. Determine target PLC configuration list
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

        ' 2. Execute stress test workload per PLC
        For Each cfg In configs

            If options.CancellationToken.IsCancellationRequested Then
                result.IsCancelled = True
                LoggingService.Instance.LogInfo("Stress testing cancelled by user request.", "StressTestingService")
                Exit For
            End If

            Dim plcItem As New PlcStressTestItem With {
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
                plcItem.StressScore = 0.0
                plcItem.StressStatus = "Critical"
                result.PlcItems.Add(plcItem)
                Continue For
            End If

            ' Determine tag list to stress test for this PLC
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
                plcTags.Add(New Tag With {.Name = "StressTag_1", .Address = "DB1.DBD0", .DataType = "INT", .Enabled = True})
            End If

            ' Setup thread-safe counters for worker tasks
            Dim totalOps As Integer = 0
            Dim succOps As Integer = 0
            Dim failOps As Integer = 0
            Dim totalTags As Integer = 0
            Dim latencies As New ConcurrentBag(Of Double)()

            Using ctsWorker = CancellationTokenSource.CreateLinkedTokenSource(options.CancellationToken)
                ctsWorker.CancelAfter(TimeSpan.FromSeconds(durationSec))

                Dim workerTasks As New List(Of Task)()
                For w = 1 To workers
                    workerTasks.Add(Task.Run(
                        Async Function()
                            Dim opIndex As Integer = 0
                            While Not ctsWorker.Token.IsCancellationRequested
                                opIndex += 1
                                Dim doRead = (workload.Equals("ReadOnly", StringComparison.OrdinalIgnoreCase)) OrElse
                                             (workload.Equals("Mixed", StringComparison.OrdinalIgnoreCase) AndAlso opIndex Mod 2 = 1)
                                Dim swOp = Stopwatch.StartNew()
                                Try
                                    If doRead Then
                                        Dim readReq As New BatchReadRequest With {
                                            .SelectedTags = plcTags,
                                            .MaxBatchSize = batchSize,
                                            .CancellationToken = ctsWorker.Token
                                        }
                                        Dim readBatchRes = Await _batchReadService.ExecuteBatchReadAsync(readReq)
                                        swOp.Stop()
                                        Interlocked.Increment(totalOps)
                                        Interlocked.Add(totalTags, readBatchRes.TotalRequestedCount)
                                        If readBatchRes.SuccessfulCount > 0 Then
                                            Interlocked.Increment(succOps)
                                        Else
                                            Interlocked.Increment(failOps)
                                        End If
                                        latencies.Add(CDbl(readBatchRes.TotalBatchDurationMs))
                                    Else
                                        Dim writeItems As New List(Of BatchWriteItem)()
                                        For Each t In plcTags
                                            writeItems.Add(New BatchWriteItem(t, 1))
                                        Next
                                        Dim writeReq As New BatchWriteRequest With {
                                            .Items = writeItems,
                                            .MaxBatchSize = batchSize,
                                            .CancellationToken = ctsWorker.Token
                                        }
                                        Dim writeBatchRes = Await _batchWriteService.ExecuteBatchWriteAsync(writeReq)
                                        swOp.Stop()
                                        Interlocked.Increment(totalOps)
                                        Interlocked.Add(totalTags, writeBatchRes.TotalRequestedCount)
                                        If writeBatchRes.SuccessfulCount > 0 Then
                                            Interlocked.Increment(succOps)
                                        Else
                                            Interlocked.Increment(failOps)
                                        End If
                                        latencies.Add(CDbl(writeBatchRes.TotalBatchDurationMs))
                                    End If
                                Catch ex As Exception
                                    swOp.Stop()
                                    Interlocked.Increment(totalOps)
                                    Interlocked.Increment(failOps)
                                End Try
                            End While
                        End Function))
                Next

                Try
                    Await Task.WhenAll(workerTasks)
                Catch exCancel As Exception
                    ' Expected when CancelAfter triggers
                End Try
            End Using

            ' Aggregate PLC stress test metrics
            plcItem.TotalOperations = totalOps
            plcItem.SuccessfulOps = succOps
            plcItem.FailedOps = failOps
            plcItem.TotalTagsProcessed = totalTags
            plcItem.OperationsPerSec = Math.Round(totalOps / CDbl(durationSec), 2)
            plcItem.TagsPerSec = Math.Round(totalTags / CDbl(durationSec), 2)

            If latencies.Count > 0 Then
                plcItem.MinLatencyMs = Math.Round(latencies.Min(), 2)
                plcItem.AvgLatencyMs = Math.Round(latencies.Average(), 2)
                plcItem.MaxLatencyMs = Math.Round(latencies.Max(), 2)
            End If

            ' Deterministic Stress Test Score Calculation (0-100)
            ' Weightings: 50% Operation Success Rate, 25% Operations/sec Throughput (vs 20 ops/s), 25% Latency (vs 100ms)
            Dim succRate = If(totalOps > 0, (succOps / CDbl(totalOps)) * 100.0, 100.0)
            Dim tpScore = Math.Min(100.0, Math.Round((plcItem.OperationsPerSec / 20.0) * 100.0, 2))
            Dim latScore = If(plcItem.AvgLatencyMs <= 0.0, 100.0, Math.Max(0.0, Math.Round(100.0 - (plcItem.AvgLatencyMs / 5.0), 2)))

            plcItem.StressScore = Math.Round((succRate * 0.50) + (tpScore * 0.25) + (latScore * 0.25), 2)
            plcItem.StressStatus = StressTestResult.MapScoreToStatus(plcItem.StressScore)

            result.PlcItems.Add(plcItem)

        Next

        overallSw.Stop()
        result.TotalDurationMs = overallSw.ElapsedMilliseconds
        result.TotalOperationsExecuted = result.PlcItems.Sum(Function(i) i.TotalOperations)
        result.TotalSuccessfulOps = result.PlcItems.Sum(Function(i) i.SuccessfulOps)
        result.TotalFailedOps = result.PlcItems.Sum(Function(i) i.FailedOps)
        result.TotalTagsProcessed = result.PlcItems.Sum(Function(i) i.TotalTagsProcessed)

        If result.PlcItems.Count > 0 Then
            result.OverallOperationsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.OperationsPerSec), 2)
            result.OverallTagsPerSec = Math.Round(result.PlcItems.Average(Function(i) i.TagsPerSec), 2)
            result.OverallAvgLatencyMs = Math.Round(result.PlcItems.Where(Function(i) i.AvgLatencyMs > 0).Select(Function(i) i.AvgLatencyMs).DefaultIfEmpty(0.0).Average(), 2)
            result.OverallMinLatencyMs = Math.Round(result.PlcItems.Where(Function(i) i.MinLatencyMs > 0).Select(Function(i) i.MinLatencyMs).DefaultIfEmpty(0.0).Min(), 2)
            result.OverallMaxLatencyMs = Math.Round(result.PlcItems.Select(Function(i) i.MaxLatencyMs).DefaultIfEmpty(0.0).Max(), 2)
            result.OverallStressScore = Math.Round(result.PlcItems.Average(Function(i) i.StressScore), 2)
        Else
            result.OverallStressScore = 100.0
        End If

        result.OverallStressStatus = StressTestResult.MapScoreToStatus(result.OverallStressScore)
        result.SummaryText = $"Stress Test ({workload}, {workers} workers, {durationSec}s) completed: {result.TotalOperationsExecuted} ops ({result.OverallOperationsPerSec} ops/sec, {result.OverallTagsPerSec} tags/sec), Score: {result.OverallStressScore:F2} ({result.OverallStressStatus})."

        LoggingService.Instance.LogInfo($"Stress Testing completed: {result.SummaryText}", "StressTestingService")

        Return result

    End Function

End Class
