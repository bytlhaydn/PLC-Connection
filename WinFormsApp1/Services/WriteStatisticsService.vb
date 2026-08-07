' Sprint 15.3: aggregates the PLC write counters/latency figures
' DiagnosticsControl has tracked since Sprint 10.8, plus the live queue
' length WriteQueueService already tracks, into one WriteStatistics
' snapshot. Owns no counters of its own, performs no PLC writes, and
' starts no Stopwatch - every number is read from what DiagnosticsControl
' (fed by the existing ProcessWriteQueue timing) or WriteQueueService
' already computed. PLCConnectionManager/PLCPollingManager are accepted
' here too, unused by BuildStatistics() itself this sprint, matching
' ReadStatisticsService's own constructor shape so Sprint 15.4 (Alarm
' Statistics) can follow the same pattern.
Public Class WriteStatisticsService

    Private ReadOnly _diagnosticsControl As DiagnosticsControl
    Private ReadOnly _plcService As PLCService
    Private ReadOnly _writeQueueService As WriteQueueService
    Private ReadOnly _pollingManager As PLCPollingManager

    Public Sub New(diagnosticsControl As DiagnosticsControl,
                   plcService As PLCService,
                   writeQueueService As WriteQueueService,
                   pollingManager As PLCPollingManager)

        _diagnosticsControl = diagnosticsControl
        _plcService = plcService
        _writeQueueService = writeQueueService
        _pollingManager = pollingManager

    End Sub

    Public Function BuildStatistics() As WriteStatistics

        Dim stats As New WriteStatistics()

        Try

            If _diagnosticsControl Is Nothing Then

                LoggingService.Instance.LogError(
                    "Statistics build failed - write statistics unavailable (no DiagnosticsControl).", "WriteStatisticsService")

                Return stats

            End If

            stats.SuccessfulWrites = _diagnosticsControl.WriteSuccessCount
            stats.FailedWrites = _diagnosticsControl.WriteFailureCount
            stats.TotalWrites = stats.SuccessfulWrites + stats.FailedWrites

            stats.SuccessRate =
                If(stats.TotalWrites > 0,
                   Math.Round((stats.SuccessfulWrites / CDbl(stats.TotalWrites)) * 100.0, 1),
                   0.0)

            stats.CurrentWriteLatency = _diagnosticsControl.CurrentWriteLatencyMs
            stats.AverageWriteLatency = _diagnosticsControl.AverageWriteLatencyMs
            stats.MinimumWriteLatency = _diagnosticsControl.MinimumWriteLatencyMs
            stats.MaximumWriteLatency = _diagnosticsControl.MaximumWriteLatencyMs
            stats.LastWriteTime = _diagnosticsControl.LastWriteTime

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed: {ex.Message}", "WriteStatisticsService")

        End Try

        Try

            ' Reuses WriteQueueService's own thread-safe Count - never a
            ' separately tracked/recalculated pending count.
            stats.PendingWriteCount = If(_writeQueueService IsNot Nothing, _writeQueueService.Count, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed - write queue unavailable: {ex.Message}", "WriteStatisticsService")

        End Try

        LoggingService.Instance.LogInfo("Write statistics refreshed.", "WriteStatisticsService")

        Return stats

    End Function

    ' Clears only DiagnosticsControl's write counters/latency figures -
    ' never clears the write queue and never reconnects a PLC.
    Public Sub ResetStatistics()

        Try

            If _diagnosticsControl Is Nothing Then
                Return
            End If

            _diagnosticsControl.ResetWriteStatistics()

            LoggingService.Instance.LogInfo("Write statistics reset.", "WriteStatisticsService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Write statistics reset failed: {ex.Message}", "WriteStatisticsService")

        End Try

    End Sub

End Class
