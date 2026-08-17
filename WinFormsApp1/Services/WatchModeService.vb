' Sprint 16.7: coordinates the Watch Table's three operating modes without
' owning any monitoring, write, or PLC-communication logic of its own -
' every actual capability it grants or revokes is something Sprints
' 16.2-16.6 already built.
'
'   Normal  - the pre-16.7 baseline: WatchMonitoringService is only running
'             if the UI already started it, and editing is unrestricted
'             (WatchWriteService's own validation, unchanged since 16.6, is
'             the only gate).
'   Monitor - guarantees WatchMonitoringService.StartMonitoring() is
'             running for the active Watch List (reusing its existing
'             session - never a second one); WatchTableControl disables
'             editing entirely while this mode is active.
'   Force   - keeps monitoring running exactly like Monitor, but also
'             permits WatchWriteService.WriteValue() calls - gated, per
'             write attempt, by IsForceSupported() for that specific Tag's
'             PLC, since one Watch List can reference several PLCs and
'             only some of them (S7-1500) support TIA Portal's Force table
'             at all; a write to a Tag on an unsupported PLC is rejected
'             with "Force Mode is not supported for this PLC." before ever
'             reaching WatchWriteService - "vendor-specific hardware
'             forcing" (a continuous, cyclic value override at the CPU
'             itself) is explicitly out of scope, so entering Force Mode
'             here only ever enables the same one-shot WatchWriteService
'             write path Sprint 16.6 already built; "Forced" is purely a
'             Watch Table display concept marking which Tags were last
'             written while Force Mode was active.
Public Class WatchModeService

    Private ReadOnly _watchMonitoringService As WatchMonitoringService
    Private ReadOnly _watchWriteService As WatchWriteService
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _tiaProjectService As TIAProjectService
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _watchListRepository As WatchListRepository
    Private ReadOnly _tagRepository As TagRepository

    Private ReadOnly _state As New WatchModeState()
    Private ReadOnly _forcedTagIds As New HashSet(Of Guid)

    Public Sub New(watchMonitoringService As WatchMonitoringService,
                   watchWriteService As WatchWriteService,
                   connectionManager As PLCConnectionManager,
                   tiaProjectService As TIAProjectService,
                   pollingManager As PLCPollingManager,
                   watchListRepository As WatchListRepository,
                   tagRepository As TagRepository)

        _watchMonitoringService = watchMonitoringService
        _watchWriteService = watchWriteService
        _connectionManager = connectionManager
        _tiaProjectService = tiaProjectService
        _pollingManager = pollingManager
        _watchListRepository = watchListRepository
        _tagRepository = tagRepository

    End Sub

    ' Read-only snapshot WatchTableControl renders the mode selector,
    ' status bar, and "Forced" cells from.
    Public ReadOnly Property State As WatchModeState
        Get
            Return _state
        End Get
    End Property

    ' WatchMonitoringService only ever RIDES an already-running
    ' PLCPollingManager session for a Tag's PLC (SyncSubscriptions skips a
    ' PLC silently, with no error, if PLCPollingManager.GetPolling(plcId)
    ' returns Nothing) - it never starts one itself, since Sprint 16.2
    ' scoped that decision to whichever page/action already needed live
    ' per-PLC polling (originally just PLCManagerControl's own "Start
    ' Polling" button). Confirmed against a real repro: connecting a PLC
    ' from PLC Monitor's own Connect button (a completely separate,
    ' page-scoped PLCMonitorPollingService) never starts this, so entering
    ' Monitor/Force Mode produced no values at all until the operator
    ' separately visited PLC Manager and clicked Start Polling there - a
    ' non-obvious cross-page dependency nothing in the Watch Table UI hints
    ' at. This method removes that requirement: entering Monitor/Force Mode
    ' now starts polling itself for every PLC the Watch List's own Tags
    ' actually belong to. StartPolling() is already idempotent (a no-op,
    ' not an error, if that PLC is already being polled - see its own
    ' remarks), so this is always safe to call regardless of whether some
    ' other page already started it first, and a PLC that isn't currently
    ' connected is simply skipped (StartPolling returns False, logged, and
    ' WatchMonitoringService's own existing "no session for this PLC"
    ' handling already renders that PLC's Tags as whatever quality they
    ' were last seeded at - no new failure mode introduced here).
    Private Sub EnsurePollingStartedForWatchList(watchListId As Guid)

        Dim plcIds As New HashSet(Of Guid)

        For Each watchTag As WatchTag In _watchListRepository.GetTags(watchListId)

            Dim tag As Tag = _tagRepository.GetById(watchTag.TagId)

            If tag IsNot Nothing AndAlso tag.PLCId.HasValue Then
                plcIds.Add(tag.PLCId.Value)
            End If

        Next

        For Each plcId As Guid In plcIds
            _pollingManager.StartPolling(plcId)
        Next

    End Sub

    ' Starts continuous monitoring for the given Watch List by reusing
    ' WatchMonitoringService.StartMonitoring() exactly as WatchTableControl
    ' itself already calls it - never a second monitoring session, never a
    ' new PollingService subscription beyond what that method already
    ' manages.
    Public Sub EnterMonitorMode(watchListId As Guid)

        Try

            EnsurePollingStartedForWatchList(watchListId)
            _watchMonitoringService.StartMonitoring(watchListId)

            _state.CurrentMode = WatchOperatingMode.Monitor
            _state.MonitoringEnabled = True

            LoggingService.Instance.LogInfo("Entered Monitor Mode.", "WatchModeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Invalid state transition: {ex.Message}", "WatchModeService")

        End Try

    End Sub

    ' Stops monitoring and drops back to Normal Mode - the last displayed
    ' values remain wherever the grid last rendered them (WatchTableControl
    ' never clears the grid on its own here), matching how
    ' WatchMonitoringService.StopMonitoring() already leaves its own cache
    ' untouched.
    Public Sub ExitMonitorMode()

        Try

            _watchMonitoringService.StopMonitoring()

            _state.CurrentMode = WatchOperatingMode.Normal
            _state.MonitoringEnabled = False
            _state.ForceSupported = False

            ClearForcedTags()

            LoggingService.Instance.LogInfo("Exited Monitor Mode.", "WatchModeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Invalid state transition: {ex.Message}", "WatchModeService")

        End Try

    End Sub

    ' Force Mode still needs live values to force from/to, exactly like
    ' Monitor Mode, so this reuses the same StartMonitoring() call - a
    ' harmless no-op if monitoring is already running for this Watch List.
    ' Never checks IsForceSupported() itself: one Watch List can reference
    ' several PLCs, so "supported or not" is decided per write attempt
    ' (see WatchTableControl), not once for the whole table.
    Public Sub EnterForceMode(watchListId As Guid)

        Try

            EnsurePollingStartedForWatchList(watchListId)
            _watchMonitoringService.StartMonitoring(watchListId)

            _state.CurrentMode = WatchOperatingMode.Force
            _state.MonitoringEnabled = True

            LoggingService.Instance.LogInfo("Entered Force Mode.", "WatchModeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Invalid state transition: {ex.Message}", "WatchModeService")

        End Try

    End Sub

    ' Drops back to Monitor Mode - monitoring keeps running (the user was
    ' already watching values before forcing anything), only the write
    ' permission is revoked.
    Public Sub ExitForceMode()

        Try

            _state.CurrentMode = WatchOperatingMode.Monitor
            ClearForcedTags()

            LoggingService.Instance.LogInfo("Exited Force Mode.", "WatchModeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Invalid state transition: {ex.Message}", "WatchModeService")

        End Try

    End Sub

    ' Real Siemens hardware only exposes TIA Portal's Force table on the
    ' S7-1500 family - S7-1200 has no equivalent. PLCService.CpuTypeDisplay
    ' (already the authoritative S7-1200/S7-1500 signal used everywhere
    ' else in this app - Diagnostics, Settings) is the primary check; if a
    ' TIA Portal project happens to already be open and reports a PLC whose
    ' Name matches this connection's own PLCConfiguration.Name, its live
    ' on-device CpuType string refines that answer, but is never required -
    ' a disconnected PLC, or no TIA project open, still gets an honest
    ' answer from CpuTypeDisplay alone.
    Public Function IsForceSupported(plcId As Guid) As Boolean

        Try

            Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

            If connection Is Nothing OrElse Not connection.IsConnected Then

                LoggingService.Instance.LogWarning("Force not supported.", "WatchModeService")
                Return False

            End If

            Dim supported As Boolean = String.Equals(connection.PLCService.CpuTypeDisplay, "S7-1500", StringComparison.OrdinalIgnoreCase)

            If _tiaProjectService IsNot Nothing AndAlso _tiaProjectService.HasOpenProject Then

                Try

                    Dim report As TIAPlcReport = _tiaProjectService.GetPlcs()

                    If report IsNot Nothing Then

                        For Each plcInfo As TIAPlcInfo In report.Plcs

                            If String.Equals(plcInfo.Name, connection.Configuration.Name, StringComparison.OrdinalIgnoreCase) Then

                                supported = plcInfo.CpuType IsNot Nothing AndAlso plcInfo.CpuType.Contains("1500")
                                Exit For

                            End If

                        Next

                    End If

                Catch
                    ' No open project / enumeration failed - the
                    ' CpuTypeDisplay-based answer above is still valid.
                End Try

            End If

            _state.ForceSupported = supported

            If Not supported Then
                LoggingService.Instance.LogWarning("Force not supported.", "WatchModeService")
            End If

            Return supported

        Catch ex As Exception

            LoggingService.Instance.LogError($"Invalid state transition: {ex.Message}", "WatchModeService")
            Return False

        End Try

    End Function

    ' Marks a Tag as "Forced" - purely a Watch Table display concept
    ' (Sprint 16.7 explicitly excludes any continuous/cyclic hardware
    ' force). Cleared entirely on ExitForceMode()/ExitMonitorMode().
    Public Sub MarkForced(tagId As Guid)

        _forcedTagIds.Add(tagId)
        _state.ForcedTagCount = _forcedTagIds.Count

    End Sub

    Public Function IsForced(tagId As Guid) As Boolean

        Return _forcedTagIds.Contains(tagId)

    End Function

    Private Sub ClearForcedTags()

        _forcedTagIds.Clear()
        _state.ForcedTagCount = 0

    End Sub

End Class
