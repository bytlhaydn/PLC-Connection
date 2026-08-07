' Sprint 16.4: manual, on-demand refresh for Watch Table. Never reads a
' PLC itself and never creates a timer/thread of its own - it only
' resolves which PLCs the requested Tags belong to and nudges each one's
' already-running PollingService via RequestImmediatePoll() (a method
' PollingService already exposed, unused until now). WatchMonitoringService
' is already subscribed to that same PollingService.PollRequested event
' since Sprint 16.2, so the resulting read - and every downstream effect
' (WatchMonitoringService's cache update, WatchHighlightService's
' comparison, WatchTableControl's per-row cell update) - runs through the
' exact same pipeline a regular timer tick already uses. Nothing about
' monitoring, comparison, or PLC reads is duplicated here.
'
' PLCService is therefore only reused transitively, through
' WatchMonitoringService's existing read path - WatchRefreshService itself
' never holds or calls a PLCService reference, matching "Never perform
' direct PLC communication" and "Do not duplicate monitoring logic."
Public Class WatchRefreshService

    Private ReadOnly _watchMonitoringService As WatchMonitoringService
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _watchListRepository As WatchListRepository
    Private ReadOnly _tagRepository As TagRepository

    Public Sub New(watchMonitoringService As WatchMonitoringService,
                   pollingManager As PLCPollingManager,
                   watchListRepository As WatchListRepository,
                   tagRepository As TagRepository)

        _watchMonitoringService = watchMonitoringService
        _pollingManager = pollingManager
        _watchListRepository = watchListRepository
        _tagRepository = tagRepository

    End Sub

    ' Nudges every PLC referenced by the given Watch List's Tags - PLCs
    ' referenced by any other Watch List are never touched.
    Public Sub RefreshSelectedWatchList(watchListId As Guid)

        Try

            LoggingService.Instance.LogInfo("Manual refresh started.", "WatchRefreshService")

            Dim tagIds As New List(Of Guid)

            For Each watchTag As WatchTag In _watchListRepository.GetTags(watchListId)
                tagIds.Add(watchTag.TagId)
            Next

            RequestImmediatePollForTags(tagIds)

            LoggingService.Instance.LogInfo("Manual refresh completed.", "WatchRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Manual refresh failed: {ex.Message}", "WatchRefreshService")

        End Try

    End Sub

    ' Nudges only the one PLC that the given Tag belongs to - every other
    ' Tag's PLC, even other Tags in the same Watch List, is left alone.
    Public Sub RefreshSelectedTag(tagId As Guid)

        Try

            RequestImmediatePollForTags(New List(Of Guid) From {tagId})

            LoggingService.Instance.LogInfo("Selected tag refreshed.", "WatchRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Manual refresh failed: {ex.Message}", "WatchRefreshService")

        End Try

    End Sub

    ' Nudges every PLC referenced by any Watch List's Tags, regardless of
    ' which one is currently selected in the UI - not wired to a button
    ' this sprint; kept for Sprint 16.5 (Automatic Refresh) to call on its
    ' own schedule without needing any change here.
    Public Sub RefreshAll()

        Try

            LoggingService.Instance.LogInfo("Manual refresh started.", "WatchRefreshService")

            Dim tagIds As New List(Of Guid)

            For Each watchList As WatchList In _watchListRepository.GetAll()

                For Each watchTag As WatchTag In _watchListRepository.GetTags(watchList.Id)
                    tagIds.Add(watchTag.TagId)
                Next

            Next

            RequestImmediatePollForTags(tagIds)

            LoggingService.Instance.LogInfo("Manual refresh completed.", "WatchRefreshService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Manual refresh failed: {ex.Message}", "WatchRefreshService")

        End Try

    End Sub

    ' Resolves the distinct PLCs referenced by the given Tags and requests
    ' an immediate poll from each one's already-running PollingService.
    ' A PLC with no running session (never started, or disconnected) is
    ' silently skipped - no exception, matching "Disconnected PLC: no
    ' exception should be thrown." PollingService.RequestImmediatePoll()
    ' already no-ops if that PLC's regular cycle is currently mid-flight,
    ' so this can never queue a second concurrent read for the same PLC;
    ' that in-flight cycle's own completion - through the same
    ' WatchMonitoringService.ValueUpdated path a regular tick already uses
    ' - is what "wait for its completion" resolves to, since actually
    ' blocking the UI thread until it finishes would freeze the app for an
    ' unbounded time, which is worse than simply letting it finish on its
    ' own moment later.
    Private Sub RequestImmediatePollForTags(tagIds As IEnumerable(Of Guid))

        Dim plcIds As New HashSet(Of Guid)

        For Each tagId As Guid In tagIds

            Dim tag As Tag = _tagRepository.GetById(tagId)

            If tag IsNot Nothing AndAlso tag.PLCId.HasValue Then
                plcIds.Add(tag.PLCId.Value)
            End If

        Next

        For Each plcId As Guid In plcIds

            Dim session As PLCPollingSession = _pollingManager.GetPolling(plcId)

            If session Is Nothing Then
                Continue For
            End If

            Try

                session.PollingService.RequestImmediatePoll()

            Catch ex As Exception

                LoggingService.Instance.LogError($"Manual refresh failed for PLC ({plcId}): {ex.Message}", "WatchRefreshService")

            End Try

        Next

    End Sub

End Class
