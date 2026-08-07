Imports System.Diagnostics

' Sprint 15.6: aggregates the application's own runtime health into one
' RuntimeStatistics snapshot. Owns no PLC-related state and performs no
' PLC communication - everything here comes from System.Diagnostics.
' Process (CPU/memory/threads/start time) or from managers/services every
' other Dashboard panel already reuses (PLCConnectionManager/
' PLCPollingManager/WriteQueueService/PLCService's ActiveAlarmCount).
Public Class RuntimeStatisticsService

    ' Sprint 21.4: fires exactly once per snapshot BuildStatistics() itself
    ' produces (RefreshStatistics() is the same method under another name),
    ' regardless of which caller triggered it - DashboardControl's own
    ' refresh cycle or PerformanceDashboardService. Added purely as a
    ' notification hook: nothing about what BuildStatistics() computes or
    ' returns changes, and nothing subscribes here except
    ' RuntimeStatisticsPersistenceService, which only observes - it never
    ' calculates a statistic itself.
    Public Event StatisticsGenerated(stats As RuntimeStatistics)

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _writeQueueService As WriteQueueService
    Private ReadOnly _plcService As PLCService

    ' CPU usage is a delta between two Process.TotalProcessorTime samples,
    ' not a single instantaneous value .NET exposes directly - these two
    ' fields are just "the previous sample," overwritten on every
    ' BuildStatistics() call. This is not a Timer: nothing here runs on
    ' its own, it only advances the next time the dashboard is refreshed.
    Private _lastSampleTime As DateTime?
    Private _lastTotalProcessorTime As TimeSpan?

    Public Sub New(connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   writeQueueService As WriteQueueService,
                   plcService As PLCService)

        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _writeQueueService = writeQueueService
        _plcService = plcService

    End Sub

    Public Function BuildStatistics() As RuntimeStatistics

        Dim stats As New RuntimeStatistics()

        Try

            Dim process As Process = Process.GetCurrentProcess()

            stats.ApplicationStartTime = process.StartTime
            stats.ApplicationUptime = DateTime.Now - process.StartTime

            stats.CpuUsage = SampleCpuUsage(process)

            stats.MemoryUsageMB = Math.Round(GC.GetTotalMemory(False) / 1024.0 / 1024.0, 2)
            stats.WorkingSetMB = Math.Round(process.WorkingSet64 / 1024.0 / 1024.0, 2)
            stats.ThreadCount = process.Threads.Count

        Catch ex As Exception

            LoggingService.Instance.LogError(
                $"Runtime statistics build failed - process information unavailable: {ex.Message}", "RuntimeStatisticsService")

        End Try

        Try

            stats.ConnectedPLCCount = If(_connectionManager IsNot Nothing, _connectionManager.ConnectionCount(), 0)
            stats.PollingPLCCount = If(_pollingManager IsNot Nothing, _pollingManager.GetPollingSessions().Count, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError(
                $"Runtime statistics build failed - PLC manager information unavailable: {ex.Message}", "RuntimeStatisticsService")

        End Try

        Try

            stats.PendingWriteCount = If(_writeQueueService IsNot Nothing, _writeQueueService.Count, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Runtime statistics build failed - write queue unavailable: {ex.Message}", "RuntimeStatisticsService")

        End Try

        Try

            stats.ActiveAlarmCount = If(_plcService IsNot Nothing, _plcService.ActiveAlarmCount, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Runtime statistics build failed - alarm information unavailable: {ex.Message}", "RuntimeStatisticsService")

        End Try

        LoggingService.Instance.LogInfo("Runtime statistics refreshed.", "RuntimeStatisticsService")

        RaiseEvent StatisticsGenerated(stats)

        Return stats

    End Function

    ' Produces the exact same snapshot as BuildStatistics() - provided as
    ' the named "refresh" entry point the dashboard's Refresh button uses,
    ' so both public methods the sprint asks for exist without a second,
    ' divergent calculation path.
    Public Function RefreshStatistics() As RuntimeStatistics

        Return BuildStatistics()

    End Function

    ' Returns Nothing on the very first call (no prior sample to compare
    ' against) - this is the honest "cannot be obtained yet" case, not a
    ' failure.
    Private Function SampleCpuUsage(process As Process) As Double?

        Dim now As DateTime = DateTime.Now
        Dim currentCpuTime As TimeSpan = process.TotalProcessorTime

        Dim usage As Double? = Nothing

        If _lastSampleTime.HasValue Then

            Dim wallClockMs As Double = (now - _lastSampleTime.Value).TotalMilliseconds
            Dim cpuMs As Double = (currentCpuTime - _lastTotalProcessorTime.Value).TotalMilliseconds

            If wallClockMs > 0 Then

                usage = Math.Round(Math.Max(0.0, cpuMs / (Environment.ProcessorCount * wallClockMs)) * 100.0, 1)

            End If

        End If

        _lastSampleTime = now
        _lastTotalProcessorTime = currentCpuTime

        Return usage

    End Function

End Class
