Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 28.1: Comprehensive Communication Diagnostics Service.
''' Analyzes PLC connection quality, latency, reliability, timeouts, and read/write quality.
''' Calculates a deterministic Health Score (0-100) using existing history repositories without opening new PLC connections.
''' </summary>
Public Class CommunicationDiagnosticsService

    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _connectionHistoryRepository As ConnectionHistoryRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository
    Private ReadOnly _communicationReportService As CommunicationReportService
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Public Sub New(plcConnectionManager As PLCConnectionManager,
                   connectionHistoryRepository As ConnectionHistoryRepository,
                   tagReadHistoryRepository As TagReadHistoryRepository,
                   tagWriteHistoryRepository As TagWriteHistoryRepository,
                   Optional communicationReportService As CommunicationReportService = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing)

        _plcConnectionManager = plcConnectionManager
        _connectionHistoryRepository = connectionHistoryRepository
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository
        _communicationReportService = communicationReportService
        _plcConfigurationRepository = plcConfigurationRepository

    End Sub

    ''' <summary>
    ''' Executes communication diagnostics asynchronously.
    ''' Reuses materialized repository statistics without interrupting PLC polling or opening extra connections.
    ''' </summary>
    Public Async Function ExecuteDiagnosticsAsync(options As CommunicationDiagnosticsOptions) As Task(Of CommunicationDiagnosticsResult)

        Return Await Task.Run(
            Function()
                Dim result As New CommunicationDiagnosticsResult()

                If options Is Nothing Then
                    result.ErrorMessage = "Diagnostics options cannot be null."
                    Return result
                End If

                Dim startDt = options.StartDate.GetValueOrDefault(DateTime.MinValue)
                Dim endDt = options.EndDate.GetValueOrDefault(DateTime.MaxValue)
                result.StartDate = startDt
                result.EndDate = endDt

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

                ' 2. Fetch materialized histories
                Dim allHistory As New List(Of ConnectionHistoryEntry)()
                If _connectionHistoryRepository IsNot Nothing Then
                    allHistory = _connectionHistoryRepository.GetByDateRange(startDt, endDt)
                End If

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
                    If allHistory.Count > options.MaxRecords Then allHistory = allHistory.Take(options.MaxRecords).ToList()
                    If allReads.Count > options.MaxRecords Then allReads = allReads.Take(options.MaxRecords).ToList()
                    If allWrites.Count > options.MaxRecords Then allWrites = allWrites.Take(options.MaxRecords).ToList()
                End If

                ' 3. Analyze per-PLC communication health
                For Each cfg In configs

                    If options.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("Communication diagnostics cancelled by user request.", "CommunicationDiagnosticsService")
                        Exit For
                    End If

                    Dim item As New PlcCommunicationHealthItem With {
                        .PlcId = cfg.Id,
                        .PlcName = If(cfg.Name, "PLC"),
                        .IpAddress = If(cfg.IPAddress, "-")
                    }

                    ' Match live connection state
                    Dim liveConn As PLCConnection = Nothing
                    If _plcConnectionManager IsNot Nothing Then
                        liveConn = _plcConnectionManager.GetConnection(cfg.Id)
                    End If

                    If liveConn IsNot Nothing Then
                        item.IsConnected = liveConn.IsConnected
                        item.ConnectedSince = liveConn.ConnectedSince
                    Else
                        item.IsConnected = cfg.IsConnected
                    End If

                    ' Filter events for this PLC
                    Dim plcEvents = allHistory.Where(Function(e) (e.IpAddress IsNot Nothing AndAlso String.Equals(e.IpAddress, cfg.IPAddress, StringComparison.OrdinalIgnoreCase)) OrElse
                                                                 (e.Reason IsNot Nothing AndAlso e.Reason.IndexOf(cfg.Name, StringComparison.OrdinalIgnoreCase) >= 0)).ToList()

                    item.TotalEvents = plcEvents.Count
                    If plcEvents.Count > 0 Then
                        item.ConnectSuccesses = plcEvents.Where(Function(e) e.EventType = ConnectionEventType.ConnectSuccess).Count()
                        item.ConnectFailures = plcEvents.Where(Function(e) e.EventType = ConnectionEventType.ConnectFailed).Count()
                        item.Disconnects = plcEvents.Where(Function(e) e.EventType = ConnectionEventType.Disconnect OrElse e.EventType = ConnectionEventType.ConnectionLost).Count()
                        item.ReconnectSuccesses = plcEvents.Where(Function(e) e.EventType = ConnectionEventType.ReconnectSuccess).Count()
                        item.ReconnectFailures = plcEvents.Where(Function(e) e.EventType = ConnectionEventType.ReconnectFailed).Count()
                        item.Timeouts = plcEvents.Where(Function(e) (e.ErrorMessage IsNot Nothing AndAlso e.ErrorMessage.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0) OrElse e.EventType = ConnectionEventType.ConnectFailed).Count()

                        Dim successfulOps = item.ConnectSuccesses + item.ReconnectSuccesses
                        item.ConnectionSuccessRate = Math.Round((successfulOps / CDbl(item.TotalEvents)) * 100.0, 2)
                    Else
                        item.ConnectionSuccessRate = 100.0
                    End If

                    ' Read & Write Operation Statistics
                    item.TotalReads = allReads.Count
                    If item.TotalReads > 0 Then
                        item.GoodReads = allReads.Where(Function(r) r.Quality = TagReadQuality.Good).Count()
                        item.BadReads = item.TotalReads - item.GoodReads
                        item.AverageReadDurationMs = Math.Round(allReads.Select(Function(r) CDbl(r.ReadDurationMs)).Average(), 2)
                    End If

                    item.TotalWrites = allWrites.Count
                    If item.TotalWrites > 0 Then
                        item.SuccessfulWrites = allWrites.Where(Function(w) w.Success).Count()
                        item.FailedWrites = item.TotalWrites - item.SuccessfulWrites
                        item.AverageWriteDurationMs = Math.Round(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)).Average(), 2)
                    End If

                    ' Combined Latency Statistics
                    Dim durations As New List(Of Double)()
                    If item.TotalReads > 0 Then durations.AddRange(allReads.Select(Function(r) CDbl(r.ReadDurationMs)))
                    If item.TotalWrites > 0 Then durations.AddRange(allWrites.Select(Function(w) CDbl(w.WriteDurationMs)))

                    If liveConn IsNot Nothing AndAlso liveConn.PLCService IsNot Nothing AndAlso liveConn.PLCService.LastCommunicationLatencyMs.HasValue Then
                        durations.Add(CDbl(liveConn.PLCService.LastCommunicationLatencyMs.Value))
                    End If

                    If durations.Count > 0 Then
                        item.AverageLatencyMs = Math.Round(durations.Average(), 2)
                        item.MinLatencyMs = Math.Round(durations.Min(), 2)
                        item.MaxLatencyMs = Math.Round(durations.Max(), 2)
                    End If

                    ' Deterministic Health Score Calculation (0-100)
                    ' Weightings: 40% Connection Success Rate, 30% Latency Health, 30% Operation Quality Rate
                    Dim connScore = item.ConnectionSuccessRate
                    Dim latScore = If(item.AverageLatencyMs <= 0.0, 100.0, Math.Max(0.0, 100.0 - (item.AverageLatencyMs / 5.0)))

                    Dim totalOps = item.TotalReads + item.TotalWrites
                    Dim goodOps = item.GoodReads + item.SuccessfulWrites
                    Dim qualScore = If(totalOps > 0, Math.Round((goodOps / CDbl(totalOps)) * 100.0, 2), 100.0)

                    item.HealthScore = Math.Round((connScore * 0.40) + (latScore * 0.30) + (qualScore * 0.30), 2)
                    item.HealthStatus = CommunicationDiagnosticsResult.MapScoreToStatus(item.HealthScore)

                    result.PlcHealthItems.Add(item)

                Next

                ' 4. Aggregate system-wide diagnostics
                result.TotalPlcsAnalyzed = result.PlcHealthItems.Count
                result.ConnectedPlcsCount = result.PlcHealthItems.Where(Function(i) i.IsConnected).Count()
                result.DisconnectedPlcsCount = result.TotalPlcsAnalyzed - result.ConnectedPlcsCount

                If result.TotalPlcsAnalyzed > 0 Then
                    result.OverallConnectionSuccessRate = Math.Round(result.PlcHealthItems.Average(Function(i) i.ConnectionSuccessRate), 2)
                    result.OverallAverageLatencyMs = Math.Round(result.PlcHealthItems.Where(Function(i) i.AverageLatencyMs > 0).Select(Function(i) i.AverageLatencyMs).DefaultIfEmpty(0.0).Average(), 2)
                    result.OverallMinLatencyMs = Math.Round(result.PlcHealthItems.Where(Function(i) i.MinLatencyMs > 0).Select(Function(i) i.MinLatencyMs).DefaultIfEmpty(0.0).Min(), 2)
                    result.OverallMaxLatencyMs = Math.Round(result.PlcHealthItems.Select(Function(i) i.MaxLatencyMs).DefaultIfEmpty(0.0).Max(), 2)
                    result.OverallHealthScore = Math.Round(result.PlcHealthItems.Average(Function(i) i.HealthScore), 2)
                Else
                    result.OverallConnectionSuccessRate = 100.0
                    result.OverallHealthScore = 100.0
                End If

                result.OverallHealthStatus = CommunicationDiagnosticsResult.MapScoreToStatus(result.OverallHealthScore)
                result.TotalReadOperations = allReads.Count
                result.TotalWriteOperations = allWrites.Count
                result.TotalTimeouts = result.PlcHealthItems.Sum(Function(i) i.Timeouts)
                result.TotalDisconnects = result.PlcHealthItems.Sum(Function(i) i.Disconnects)
                result.TotalErrorEvents = result.PlcHealthItems.Sum(Function(i) i.ConnectFailures + i.ReconnectFailures + i.FailedWrites + i.BadReads)

                LoggingService.Instance.LogInfo($"Communication Diagnostics completed: {result.TotalPlcsAnalyzed} PLCs analyzed, Health Score: {result.OverallHealthScore:F2} ({result.OverallHealthStatus}), Success Rate: {result.OverallConnectionSuccessRate}% in {result.OverallAverageLatencyMs} ms avg latency.", "CommunicationDiagnosticsService")

                Return result

            End Function)

    End Function

End Class
