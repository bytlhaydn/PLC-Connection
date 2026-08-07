' Sprint 15.2: aggregates the PLC read counters/latency figures
' DiagnosticsControl has tracked since Sprint 10.8 into one ReadStatistics
' snapshot. Owns no counters of its own, performs no PLC reads, and starts
' no Stopwatch - every number is read from what DiagnosticsControl (fed by
' PLCService.LastCommunicationLatencyMs) already computed for its own Read
' Performance panel. PLCConnectionManager/PLCPollingManager are accepted
' here too, unused by BuildStatistics() itself this sprint, so Sprint
' 15.3 (Write Statistics) can reuse this same constructor shape without
' changing it.
Public Class ReadStatisticsService

    Private ReadOnly _diagnosticsControl As DiagnosticsControl
    Private ReadOnly _plcService As PLCService
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager

    Public Sub New(diagnosticsControl As DiagnosticsControl,
                   plcService As PLCService,
                   connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager)

        _diagnosticsControl = diagnosticsControl
        _plcService = plcService
        _connectionManager = connectionManager
        _pollingManager = pollingManager

    End Sub

    Public Function BuildStatistics() As ReadStatistics

        Dim stats As New ReadStatistics()

        Try

            If _diagnosticsControl Is Nothing Then

                LoggingService.Instance.LogError(
                    "Statistics build failed - read statistics unavailable (no DiagnosticsControl).", "ReadStatisticsService")

                Return stats

            End If

            stats.SuccessfulReads = _diagnosticsControl.ReadSuccessCount
            stats.FailedReads = _diagnosticsControl.ReadFailureCount
            stats.TotalReads = stats.SuccessfulReads + stats.FailedReads

            stats.SuccessRate =
                If(stats.TotalReads > 0,
                   Math.Round((stats.SuccessfulReads / CDbl(stats.TotalReads)) * 100.0, 1),
                   0.0)

            stats.CurrentReadLatency = _diagnosticsControl.CurrentReadLatencyMs
            stats.AverageReadLatency = _diagnosticsControl.AverageReadLatencyMs
            stats.MinimumReadLatency = _diagnosticsControl.MinimumReadLatencyMs
            stats.MaximumReadLatency = _diagnosticsControl.MaximumReadLatencyMs
            stats.LastReadTime = _diagnosticsControl.LastReadTime

            LoggingService.Instance.LogInfo("Read statistics refreshed.", "ReadStatisticsService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed: {ex.Message}", "ReadStatisticsService")

        End Try

        Return stats

    End Function

    ' Clears only DiagnosticsControl's read counters/latency figures -
    ' never reconnects a PLC and never restarts polling.
    Public Sub ResetStatistics()

        Try

            If _diagnosticsControl Is Nothing Then
                Return
            End If

            _diagnosticsControl.ResetReadStatistics()

            LoggingService.Instance.LogInfo("Read statistics reset.", "ReadStatisticsService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Read statistics reset failed: {ex.Message}", "ReadStatisticsService")

        End Try

    End Sub

End Class
