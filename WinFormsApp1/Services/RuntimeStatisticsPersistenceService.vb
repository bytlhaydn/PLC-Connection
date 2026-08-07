''' <summary>
''' Sprint 21.4: the passive bridge from RuntimeStatisticsService.
''' StatisticsGenerated to RuntimeStatisticsRepository.Save() - the exact
''' snapshot RuntimeStatisticsService already built (Sprint 15.6), stamped
''' with the moment it was observed and persisted, never recalculated here.
''' No timer of its own: BuildStatistics() already runs on the application's
''' existing update cycle (DashboardControl's live refresh, itself driven by
''' DashboardService.OverviewChanged, plus PerformanceDashboardService's own
''' calls) - this only reacts to whichever of those already happened.
'''
''' <para>
''' Sprint 22.1 (Runtime History): this is also the entire Runtime History
''' ingestion path. Every snapshot handed to RuntimeStatisticsRepository.
''' Save() here becomes exactly one Runtime History record - there is no
''' second subscription, second handler, or second repository anywhere else
''' feeding a "history" table. RuntimeStatisticsRepository is the single
''' source of truth for both current statistics and Runtime History, so this
''' one bridge is sufficient for both.
''' </para>
'''
''' <para>
''' Unlike Sprint 21.3's LogPersistenceService, no re-entrancy guard is
''' needed here: a database failure is reported via
''' LoggingService.Instance.LogException, which raises LoggingService's own
''' LogGenerated event - a completely different event this class does not
''' subscribe to, so there is no path back into this handler.
''' </para>
''' </summary>
Public Class RuntimeStatisticsPersistenceService

    Private ReadOnly _repository As RuntimeStatisticsRepository

    Public Sub New(runtimeStatisticsService As RuntimeStatisticsService, repository As RuntimeStatisticsRepository)

        _repository = repository

        AddHandler runtimeStatisticsService.StatisticsGenerated, AddressOf RuntimeStatisticsService_StatisticsGenerated

    End Sub

    Private Sub RuntimeStatisticsService_StatisticsGenerated(stats As RuntimeStatistics)

        Try

            stats.Timestamp = DateTime.UtcNow
            _repository.Save(stats)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "RuntimeStatisticsPersistenceService")

        End Try

    End Sub

End Class
