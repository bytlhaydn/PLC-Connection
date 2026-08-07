' Sprint 21.2: the passive bridge from AlarmHistoryService's in-memory
' EntryAdded/EntryUpdated events to AlarmRepository.Save()/UpdateCleared().
' Reuses the exact AlarmHistoryEntry AlarmHistoryService already builds
' (Sprint 18.1) - same Id, same AlarmId, same duplicate-active-alarm
' protection AlarmService.RaiseAlarm() already guarantees upstream - so
' nothing here re-derives alarm fields or re-detects alarm conditions.
' Never touches AlarmHistoryService's own in-memory _history, never affects
' AlarmService's detection logic or PollingService's cycle: this class only
' ever reacts, after the fact, to an event AlarmHistoryService already
' raised for its own (unrelated) UI-facing purpose.
'
' Every handler is wrapped in Try/Catch - EntryAdded/EntryUpdated are
' multicast events with other subscribers (e.g. AlarmHistoryControl's own
' grid update); an unhandled exception here would stop the invocation list
' partway through and could prevent a later subscriber from ever running.
' A database failure must never do that ("Database failures must never
' stop PLC monitoring... never crash the UI").
Public Class AlarmPersistenceService

    Private ReadOnly _alarmHistoryService As AlarmHistoryService
    Private ReadOnly _alarmRepository As AlarmRepository

    Public Sub New(alarmHistoryService As AlarmHistoryService, alarmRepository As AlarmRepository)

        _alarmHistoryService = alarmHistoryService
        _alarmRepository = alarmRepository

        AddHandler _alarmHistoryService.EntryAdded, AddressOf AlarmHistoryService_EntryAdded
        AddHandler _alarmHistoryService.EntryUpdated, AddressOf AlarmHistoryService_EntryUpdated

    End Sub

    Private Sub AlarmHistoryService_EntryAdded(entry As AlarmHistoryEntry)

        Try

            _alarmRepository.Save(entry)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmPersistenceService")

        End Try

    End Sub

    Private Sub AlarmHistoryService_EntryUpdated(entry As AlarmHistoryEntry)

        Try

            _alarmRepository.UpdateCleared(entry)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmPersistenceService")

        End Try

    End Sub

End Class
