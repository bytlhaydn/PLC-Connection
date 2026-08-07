' Sprint 15.7: combines every statistics service built across Phase 15
' into one overall health/performance view. Introduces no new statistic
' and performs no PLC communication - it only calls the six existing
' BuildXxx()/BuildOverview()/BuildAnalytics() methods and folds their
' already-computed numbers into three health scores, an overall health
' average, and one weighted performance score. All scoring logic lives
' in the three private CalculateXxxHealth helpers, shared by both public
' methods, so BuildOverview() and CalculateOverallHealth() never compute
' the same formula two different ways.
Public Class PerformanceDashboardService

    Private ReadOnly _dashboardService As DashboardService
    Private ReadOnly _readStatisticsService As ReadStatisticsService
    Private ReadOnly _writeStatisticsService As WriteStatisticsService
    Private ReadOnly _alarmStatisticsService As AlarmStatisticsService
    Private ReadOnly _connectionAnalyticsService As ConnectionAnalyticsService
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService

    Public Sub New(dashboardService As DashboardService,
                   readStatisticsService As ReadStatisticsService,
                   writeStatisticsService As WriteStatisticsService,
                   alarmStatisticsService As AlarmStatisticsService,
                   connectionAnalyticsService As ConnectionAnalyticsService,
                   runtimeStatisticsService As RuntimeStatisticsService)

        _dashboardService = dashboardService
        _readStatisticsService = readStatisticsService
        _writeStatisticsService = writeStatisticsService
        _alarmStatisticsService = alarmStatisticsService
        _connectionAnalyticsService = connectionAnalyticsService
        _runtimeStatisticsService = runtimeStatisticsService

    End Sub

    Public Function BuildOverview() As SystemPerformanceOverview

        Dim overview As New SystemPerformanceOverview()

        Try

            Dim dashboard As DashboardOverview = _dashboardService.BuildOverview()
            Dim read As ReadStatistics = _readStatisticsService.BuildStatistics()
            Dim write As WriteStatistics = _writeStatisticsService.BuildStatistics()
            Dim alarm As AlarmStatistics = _alarmStatisticsService.BuildStatistics()
            Dim connection As ConnectionAnalytics = _connectionAnalyticsService.BuildAnalytics()
            Dim runtime As RuntimeStatistics = _runtimeStatisticsService.BuildStatistics()

            overview.ConnectedPLCs = dashboard.ConnectedPLCs
            overview.PollingPLCs = dashboard.PollingPLCs
            overview.ReadSuccessRate = read.SuccessRate
            overview.WriteSuccessRate = write.SuccessRate
            overview.AlarmCount = alarm.TotalAlarms
            overview.CommunicationErrors = dashboard.CommunicationErrors
            overview.CpuUsage = runtime.CpuUsage
            overview.MemoryUsage = runtime.WorkingSetMB
            overview.ApplicationUptime = runtime.ApplicationUptime

            Dim communicationHealth As Double = CalculateCommunicationHealth(read, write, dashboard)
            Dim plcHealth As Double? = CalculatePLCHealth(connection)
            Dim systemHealth As Double = CalculateSystemHealth(runtime)

            overview.CommunicationHealth = communicationHealth
            overview.PLCHealth = plcHealth
            overview.SystemHealth = systemHealth
            overview.OverallHealth = CombineOverallHealth(communicationHealth, plcHealth, systemHealth)
            overview.PerformanceScore = CalculatePerformanceScore(communicationHealth, plcHealth, systemHealth)

            LoggingService.Instance.LogInfo("Performance dashboard refreshed.", "PerformanceDashboardService")
            LoggingService.Instance.LogInfo("Performance calculation completed.", "PerformanceDashboardService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Performance dashboard build failed: {ex.Message}", "PerformanceDashboardService")

        End Try

        Return overview

    End Function

    ' Standalone entry point that only needs the Overall Health number -
    ' gathers the same six inputs BuildOverview() does and reuses the same
    ' three private Calculate*Health helpers, so this never computes
    ' health a second, different way.
    Public Function CalculateOverallHealth() As Double?

        Try

            Dim dashboard As DashboardOverview = _dashboardService.BuildOverview()
            Dim read As ReadStatistics = _readStatisticsService.BuildStatistics()
            Dim write As WriteStatistics = _writeStatisticsService.BuildStatistics()
            Dim connection As ConnectionAnalytics = _connectionAnalyticsService.BuildAnalytics()
            Dim runtime As RuntimeStatistics = _runtimeStatisticsService.BuildStatistics()

            Dim communicationHealth As Double = CalculateCommunicationHealth(read, write, dashboard)
            Dim plcHealth As Double? = CalculatePLCHealth(connection)
            Dim systemHealth As Double = CalculateSystemHealth(runtime)

            LoggingService.Instance.LogInfo("Performance calculation completed.", "PerformanceDashboardService")

            Return CombineOverallHealth(communicationHealth, plcHealth, systemHealth)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Performance dashboard build failed: {ex.Message}", "PerformanceDashboardService")
            Return Nothing

        End Try

    End Function

    ' Communication Health: the average of Read/Write success rate (both
    ' already computed by ReadStatisticsService/WriteStatisticsService),
    ' reduced by a penalty for accumulated communication errors (already
    ' counted by DashboardService/DiagnosticsControl) - 2 points per
    ' error, capped at a 50-point penalty so a handful of old errors can't
    ' alone zero out an otherwise-healthy system.
    Private Function CalculateCommunicationHealth(read As ReadStatistics, write As WriteStatistics, dashboard As DashboardOverview) As Double

        Dim averageSuccessRate As Double = (read.SuccessRate + write.SuccessRate) / 2.0
        Dim errorPenalty As Double = Math.Min(50.0, dashboard.CommunicationErrors * 2.0)

        Return Math.Round(Math.Max(0.0, Math.Min(100.0, averageSuccessRate - errorPenalty)), 1)

    End Function

    ' PLC Health: blends "what fraction of configured PLCs are connected
    ' right now" with ConnectionAnalyticsService's own ConnectionSuccessRate
    ' (never recomputed here), then applies a 10-point penalty per PLC
    ' currently undergoing recovery (an active instability signal).
    ' Nothing when no PLC is configured at all - there is nothing to score.
    Private Function CalculatePLCHealth(connection As ConnectionAnalytics) As Double?

        If connection.TotalPLCs = 0 Then
            Return Nothing
        End If

        Dim connectedRatio As Double = (connection.ConnectedPLCs / CDbl(connection.TotalPLCs)) * 100.0
        Dim recoveryPenalty As Double = connection.RecoveringPLCs * 10.0
        Dim blended As Double = (connectedRatio + connection.ConnectionSuccessRate) / 2.0

        Return Math.Round(Math.Max(0.0, Math.Min(100.0, blended - recoveryPenalty)), 1)

    End Function

    ' System Health: the average of three sub-scores derived from
    ' RuntimeStatisticsService's own numbers - lower CPU/memory usage
    ' scores higher, and uptime scores higher the longer the app has been
    ' running (capped once it reaches an hour). Any missing runtime value
    ' contributes a neutral 100 rather than skewing the average down for
    ' information that simply isn't available yet (e.g. CPU on the very
    ' first sample).
    Private Function CalculateSystemHealth(runtime As RuntimeStatistics) As Double

        Dim cpuScore As Double =
            If(runtime.CpuUsage.HasValue, Math.Max(0.0, 100.0 - runtime.CpuUsage.Value), 100.0)

        Dim memoryScore As Double =
            If(runtime.WorkingSetMB.HasValue,
               Math.Max(0.0, 100.0 - Math.Max(0.0, runtime.WorkingSetMB.Value - 512.0) / 15.36),
               100.0)

        Dim uptimeScore As Double =
            If(runtime.ApplicationUptime.HasValue,
               Math.Min(100.0, (runtime.ApplicationUptime.Value.TotalMinutes / 60.0) * 100.0),
               0.0)

        Return Math.Round((cpuScore + memoryScore + uptimeScore) / 3.0, 1)

    End Function

    ' Overall Health: the plain average of the three health scores -
    ' distinct from PerformanceScore's explicit weighting below. PLC
    ' Health is left out of the average entirely when there's no PLC
    ' configured, rather than treating "nothing configured" as 0%.
    Private Function CombineOverallHealth(communicationHealth As Double, plcHealth As Double?, systemHealth As Double) As Double

        Dim total As Double = communicationHealth + systemHealth
        Dim count As Integer = 2

        If plcHealth.HasValue Then
            total += plcHealth.Value
            count += 1
        End If

        Return Math.Round(total / count, 1)

    End Function

    ' Performance Score: Communication 40% / PLC 35% / System 25%, per the
    ' sprint's example weighting. When PLC Health is unavailable (no PLC
    ' configured), its weighted share is filled with the average of the
    ' other two scores instead of 0, so an empty PLC list doesn't drag an
    ' otherwise-healthy system's score down for something that was never
    ' measurable in the first place.
    Private Function CalculatePerformanceScore(communicationHealth As Double, plcHealth As Double?, systemHealth As Double) As Double

        Dim plcHealthForScore As Double = If(plcHealth, (communicationHealth + systemHealth) / 2.0)

        Return Math.Round(
            (communicationHealth * 0.40) + (plcHealthForScore * 0.35) + (systemHealth * 0.25), 1)

    End Function

End Class
