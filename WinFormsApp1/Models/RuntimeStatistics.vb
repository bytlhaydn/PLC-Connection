''' <summary>
''' Sprint 15.6: a read-only snapshot of the application's own runtime
''' health, built fresh by RuntimeStatisticsService.BuildStatistics() every
''' call from System.Diagnostics.Process plus the same managers/services
''' every other Dashboard panel already reuses - nothing here is stored or
''' computed by a second, independent mechanism.
'''
''' <para>
''' Sprint 22.1 (Runtime History): this same class is also the Runtime
''' History record model. A row RuntimeStatisticsRepository reads back from
''' the RuntimeStatistics table is a RuntimeStatistics instance identical in
''' shape to the one BuildStatistics() produces live - there is no separate
''' RuntimeHistoryEntry model, by design, since one would only duplicate
''' every property below.
''' </para>
''' </summary>
Public Class RuntimeStatistics

    ' Sprint 21.4: when this particular snapshot was captured (UTC) - set
    ' by RuntimeStatisticsPersistenceService right before it persists the
    ' snapshot, not by BuildStatistics() itself. Unused by any pre-existing
    ' consumer (DashboardControl/PerformanceDashboardService never read
    ' this property), so adding it changes no existing behavior - the same
    ' "extend the existing model with one new property" precedent Sprint
    ' 20.1 used for LogEntry.ThreadId, rather than a second, competing
    ' statistics model.
    Public Property Timestamp As DateTime

    Public Property ApplicationStartTime As DateTime?

    Public Property ApplicationUptime As TimeSpan?

    ' Percentage (0-100). Nothing on the very first sample, since CPU
    ' usage is a delta between two Process.TotalProcessorTime readings.
    Public Property CpuUsage As Double?

    ' Managed memory (GC.GetTotalMemory), in megabytes.
    Public Property MemoryUsageMB As Double?

    Public Property WorkingSetMB As Double?

    Public Property ThreadCount As Integer?

    Public Property ConnectedPLCCount As Integer

    Public Property PollingPLCCount As Integer

    Public Property PendingWriteCount As Integer

    Public Property ActiveAlarmCount As Integer

End Class
