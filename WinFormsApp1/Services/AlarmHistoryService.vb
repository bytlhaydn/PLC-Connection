' Sprint 18.1: stores every alarm occurrence, including ones already
' cleared - entirely separate from AlarmService's own activeAlarms
' dictionary, which only ever holds *currently active* alarms and forgets
' them the instant they clear. Never detects an alarm condition itself and
' never duplicates AlarmService's Bool/tag comparison logic - it only
' reacts to PLCService.AlarmRaised/AlarmCleared, the exact same relayed
' events AlarmControl and DashboardService already subscribe to
' ("Never create another alarm engine. Never duplicate alarm detection.").
'
' AlarmHistoryControl never touches _history or _openEntries directly - it
' only calls GetHistory()/ClearHistory()/Count() and reacts to EntryAdded/
' EntryUpdated, matching "AlarmHistoryService stores history only.
' AlarmHistoryControl is responsible only for displaying history."
Public Class AlarmHistoryService

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _history As New List(Of AlarmHistoryEntry)

    ' Correlates a Raised occurrence with its later Cleared event. Keyed by
    ' the exact PLCAlarm instance AlarmService raised - AlarmService.
    ' ClearAlarm() mutates and re-raises that same object (never a new one),
    ' so reference-equality lookup here is reliable regardless of how many
    ' alarms share a TagName over the application's lifetime. A
    ' Dictionary(Of PLCAlarm, ...) uses reference equality by default since
    ' PLCAlarm overrides neither Equals nor GetHashCode.
    Private ReadOnly _openEntries As New Dictionary(Of PLCAlarm, AlarmHistoryEntry)

    ' Sprint 18.4: O(1) lookup from an entry's own Id to itself, so
    ' AlarmDetailsService.GetDetails() can "Load only the selected alarm"
    ' without ever calling GetHistory() (an O(n) copy+reverse of the whole
    ' list) just to find one entry.
    Private ReadOnly _byId As New Dictionary(Of Guid, AlarmHistoryEntry)

    ' Raised exactly once per new history row - AlarmHistoryControl appends
    ' exactly one grid row in response, never reloading the whole grid.
    Public Event EntryAdded(entry As AlarmHistoryEntry)

    ' Raised exactly once per history row transitioning to Cleared -
    ' AlarmHistoryControl updates exactly the one matching row.
    Public Event EntryUpdated(entry As AlarmHistoryEntry)

    ' Sprint 19.2: lets a consumer that maintains its own running aggregates
    ' from EntryAdded/EntryUpdated (AlarmHistoryStatisticsService) know when
    ' those aggregates have gone stale because the underlying history was
    ' wiped, without EntryAdded/EntryUpdated themselves ever needing to mean
    ' anything other than "one alarm occurrence changed."
    Public Event HistoryCleared()

    Public Sub New(plcService As PLCService)

        _plcService = plcService

        AddHandler _plcService.AlarmRaised, AddressOf PlcService_AlarmRaised
        AddHandler _plcService.AlarmCleared, AddressOf PlcService_AlarmCleared

    End Sub

    Private Sub PlcService_AlarmRaised(alarm As PLCAlarm)

        RecordAlarmRaised(alarm)

    End Sub

    Private Sub PlcService_AlarmCleared(alarm As PLCAlarm)

        RecordAlarmCleared(alarm)

    End Sub

    ' Creates exactly one new AlarmHistoryEntry for this alarm occurrence -
    ' "Each alarm occurrence creates exactly one history record." If the
    ' same Tag alarms again later (a brand new PLCAlarm instance from
    ' AlarmService), this runs again and creates a second, independent
    ' entry - "The same alarm raised again later creates a new history
    ' entry."
    Public Sub RecordAlarmRaised(alarm As PLCAlarm)

        Try

            If alarm Is Nothing Then

                LoggingService.Instance.LogError("Alarm record failed - missing alarm.", "AlarmHistoryService")
                Return

            End If

            If String.IsNullOrWhiteSpace(alarm.TagName) Then

                LoggingService.Instance.LogWarning("Alarm record failed - missing Tag.", "AlarmHistoryService")
                Return

            End If

            Dim entry As New AlarmHistoryEntry With {
                .TagName = alarm.TagName,
                .AlarmName = alarm.TagName,
                .Severity = alarm.Severity,
                .Message = alarm.Message,
                .RaisedTime = alarm.Time,
                .ClearedTime = Nothing,
                .Duration = Nothing,
                .State = AlarmHistoryState.Active
            }

            entry.AlarmId = entry.Id

            _history.Add(entry)
            _openEntries(alarm) = entry
            _byId(entry.Id) = entry

            LoggingService.Instance.LogInfo($"Alarm recorded: {entry.TagName} ({entry.Severity}).", "AlarmHistoryService")

            RaiseEvent EntryAdded(entry)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm record failed: {ex.Message}", "AlarmHistoryService")

        End Try

    End Sub

    ' Updates the one existing AlarmHistoryEntry this alarm occurrence
    ' already created - never adds a second entry. An alarm cleared without
    ' a matching open entry (never recorded, or already cleared once before)
    ' is an "Unknown Alarm"/duplicate completion - logged and ignored rather
    ' than fabricating a RaisedTime it never actually had.
    Public Sub RecordAlarmCleared(alarm As PLCAlarm)

        Try

            If alarm Is Nothing Then

                LoggingService.Instance.LogError("Alarm clear record failed - missing alarm.", "AlarmHistoryService")
                Return

            End If

            Dim entry As AlarmHistoryEntry = Nothing

            If Not _openEntries.TryGetValue(alarm, entry) Then

                LoggingService.Instance.LogWarning($"Alarm clear ignored - unknown alarm or duplicate completion ({alarm.TagName}).", "AlarmHistoryService")
                Return

            End If

            Dim clearedTime As DateTime = If(alarm.ClearedTime.HasValue, alarm.ClearedTime.Value, DateTime.Now)

            If clearedTime < entry.RaisedTime Then

                LoggingService.Instance.LogWarning($"Invalid timestamps for {entry.TagName} - Cleared before Raised. Duration set to zero.", "AlarmHistoryService")
                clearedTime = entry.RaisedTime

            End If

            entry.ClearedTime = clearedTime
            entry.Duration = clearedTime - entry.RaisedTime
            entry.State = AlarmHistoryState.Cleared

            _openEntries.Remove(alarm)

            LoggingService.Instance.LogInfo($"Alarm cleared: {entry.TagName} (Duration: {entry.Duration}).", "AlarmHistoryService")

            RaiseEvent EntryUpdated(entry)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm clear record failed: {ex.Message}", "AlarmHistoryService")

        End Try

    End Sub

    ' Every history record, newest first - "Default sorting: Newest first."
    ' AlarmHistoryControl calls this once, to seed its grid; every record
    ' added afterward arrives incrementally via EntryAdded/EntryUpdated
    ' instead of a second call to this method.
    Public Function GetHistory() As IReadOnlyList(Of AlarmHistoryEntry)

        Dim result As New List(Of AlarmHistoryEntry)(_history)
        result.Reverse()
        Return result.AsReadOnly()

    End Function

    ' Sprint 18.4: retrieves exactly one entry by its own Id - never scans
    ' or copies the full history. Returns Nothing (never throws) for an
    ' unknown/stale Id, matching "Unknown Alarm" error handling elsewhere.
    Public Function GetById(id As Guid) As AlarmHistoryEntry

        Dim entry As AlarmHistoryEntry = Nothing
        _byId.TryGetValue(id, entry)
        Return entry

    End Function

    ' Sprint 19.1: the reverse direction of _openEntries - given the exact
    ' PLCAlarm instance a grid row (e.g. AlarmControl's dgvAlarms) already
    ' holds, finds its corresponding AlarmHistoryEntry (and therefore its
    ' AlarmId). Only ever finds a result for a still-open (Active) alarm,
    ' since _openEntries removes its entry the moment RecordAlarmCleared
    ' runs - which is exactly right for AlarmAcknowledgementService's own
    ' "Only Active alarms can be acknowledged" rule to fall out naturally
    ' from reusing this same dictionary, rather than a second Active-Alarm
    ' index anywhere else ("Never duplicate Active Alarms").
    Public Function GetEntryForAlarm(alarm As PLCAlarm) As AlarmHistoryEntry

        If alarm Is Nothing Then
            Return Nothing
        End If

        Dim entry As AlarmHistoryEntry = Nothing
        _openEntries.TryGetValue(alarm, entry)
        Return entry

    End Function

    ' Removes only historical records - AlarmService's own activeAlarms
    ' dictionary (and therefore the live Active Alarm list) is never
    ' referenced here at all, so it is structurally impossible for this to
    ' affect it. Any alarm still open at the moment history is cleared has
    ' its history row discarded along with everything else; if it clears
    ' afterward, RecordAlarmCleared harmlessly logs it as unknown (the
    ' occurrence's history was intentionally wiped) rather than crashing.
    Public Sub ClearHistory()

        Try

            _history.Clear()
            _openEntries.Clear()
            _byId.Clear()

            LoggingService.Instance.LogInfo("Alarm history cleared.", "AlarmHistoryService")

            RaiseEvent HistoryCleared()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm history clear failed: {ex.Message}", "AlarmHistoryService")

        End Try

    End Sub

    Public Function Count() As Integer

        Return _history.Count

    End Function

End Class
