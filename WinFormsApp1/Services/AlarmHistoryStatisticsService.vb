' Sprint 19.2: calculates Alarm History statistics only - never detects,
' raises, clears, or acknowledges an alarm itself, and never stores a
' second copy of Alarm History (every count is a running Integer/Dictionary
' entry, never a list of AlarmHistoryEntry objects).
'
' "Generate the timeline only once" from Sprint 18.5 (Alarm Timeline) is
' mirrored exactly here: BuildStatistics() does the one full O(n) pass over
' AlarmHistoryService.GetHistory() and is guarded so a second call is a
' no-op. After that, this class subscribes to AlarmHistoryService.
' EntryAdded/EntryUpdated/HistoryCleared and AlarmAcknowledgementService.
' AcknowledgementChanged - the exact events already raised elsewhere in
' this app - and RefreshStatistics() applies an O(1) adjustment per event
' rather than ever rescanning the full history again ("Avoid recalculating
' everything unnecessarily. Only update values affected by the latest
' alarm event."). No Timer, no polling anywhere in this class.
Public Class AlarmHistoryStatisticsService

    Private ReadOnly _historyService As AlarmHistoryService
    Private ReadOnly _acknowledgementService As AlarmAcknowledgementService
    Private ReadOnly _alarmService As AlarmService

    Private ReadOnly _stats As New AlarmHistoryStatistics()
    Private _isBuilt As Boolean = False

    ' Running aggregates that make RefreshStatistics()'s per-event update
    ' O(1) - never rebuilt except inside BuildStatistics()'s one full pass.
    Private _clearedDurationTotalTicks As Long = 0
    Private _clearedCount As Integer = 0
    Private _longestDuration As TimeSpan?
    Private ReadOnly _occurrenceCountByAlarmName As New Dictionary(Of String, Integer)

    ' Raised once per published update (after the initial BuildStatistics()
    ' and after every subsequent RefreshStatistics()) - AlarmStatisticsControl
    ' redraws its cards/charts from the same _stats snapshot rather than
    ' ever calling back into GetStatistics() on a timer.
    Public Event StatisticsUpdated(stats As AlarmHistoryStatistics)

    Public Sub New(historyService As AlarmHistoryService, acknowledgementService As AlarmAcknowledgementService, alarmService As AlarmService)

        _historyService = historyService
        _acknowledgementService = acknowledgementService
        _alarmService = alarmService

        AddHandler _historyService.EntryAdded, AddressOf HistoryService_EntryAdded
        AddHandler _historyService.EntryUpdated, AddressOf HistoryService_EntryUpdated
        AddHandler _historyService.HistoryCleared, AddressOf HistoryService_HistoryCleared
        AddHandler _acknowledgementService.AcknowledgementChanged, AddressOf AcknowledgementService_AcknowledgementChanged

    End Sub

    ' The one full generation pass - "No Alarm History" (an empty
    ' GetHistory()) resolves to all-zero counts and Nothing durations/
    ' MostFrequentAlarm rather than an error. A second call is a safe
    ' no-op.
    Public Sub BuildStatistics()

        Try

            If _isBuilt Then

                LoggingService.Instance.LogInfo("Statistics already calculated - build skipped.", "AlarmHistoryStatisticsService")
                Return

            End If

            Dim allEntries As IReadOnlyList(Of AlarmHistoryEntry) = _historyService.GetHistory()

            RecomputeFromScratch(allEntries)

            _isBuilt = True

            LoggingService.Instance.LogInfo($"Statistics calculated ({_stats.TotalAlarms} alarms).", "AlarmHistoryStatisticsService")

            RaiseEvent StatisticsUpdated(_stats)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics calculation failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

    ' Finalizes the derived fields that depend on more than one running
    ' counter (UnacknowledgedAlarms, AverageAlarmDuration,
    ' LongestAlarmDuration) from whatever the running aggregates currently
    ' hold, then publishes the result - called once by BuildStatistics()
    ' and once per live event afterward. Idempotent and O(1), so calling it
    ' an extra time is always harmless.
    Public Sub RefreshStatistics()

        Try

            _stats.UnacknowledgedAlarms = _stats.TotalAlarms - _stats.AcknowledgedAlarms

            _stats.AverageAlarmDuration = If(_clearedCount > 0,
                New TimeSpan(_clearedDurationTotalTicks \ _clearedCount),
                CType(Nothing, TimeSpan?))

            _stats.LongestAlarmDuration = _longestDuration

            LoggingService.Instance.LogInfo("Statistics updated.", "AlarmHistoryStatisticsService")

            RaiseEvent StatisticsUpdated(_stats)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics refresh failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

    ' The current snapshot - auto-builds on first call so a caller can
    ' never observe an all-zero AlarmHistoryStatistics just because
    ' BuildStatistics() wasn't called first.
    Public Function GetStatistics() As AlarmHistoryStatistics

        If Not _isBuilt Then
            BuildStatistics()
        End If

        Return _stats

    End Function

    ' Uses only Cleared alarms with a valid Duration - "Active alarms are
    ' excluded" and "Invalid Duration" (a Cleared entry somehow missing its
    ' Duration) is skipped rather than crashing on a Nullable dereference.
    ' Nothing (-> "N/A" in the UI) when there are no Cleared alarms at all.
    Public Function CalculateAverageDuration(entries As IReadOnlyList(Of AlarmHistoryEntry)) As TimeSpan?

        Try

            Dim totalTicks As Long = 0
            Dim count As Integer = 0

            For Each entry As AlarmHistoryEntry In entries

                If entry.State = AlarmHistoryState.Cleared AndAlso entry.Duration.HasValue Then
                    totalTicks += entry.Duration.Value.Ticks
                    count += 1
                End If

            Next

            If count = 0 Then
                Return Nothing
            End If

            Return New TimeSpan(totalTicks \ count)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Average duration calculation failed: {ex.Message}", "AlarmHistoryStatisticsService")
            Return Nothing

        End Try

    End Function

    Public Function CalculateLongestDuration(entries As IReadOnlyList(Of AlarmHistoryEntry)) As TimeSpan?

        Try

            Dim longest As TimeSpan? = Nothing

            For Each entry As AlarmHistoryEntry In entries

                If entry.State = AlarmHistoryState.Cleared AndAlso entry.Duration.HasValue Then

                    If Not longest.HasValue OrElse entry.Duration.Value > longest.Value Then
                        longest = entry.Duration.Value
                    End If

                End If

            Next

            Return longest

        Catch ex As Exception

            LoggingService.Instance.LogError($"Longest duration calculation failed: {ex.Message}", "AlarmHistoryStatisticsService")
            Return Nothing

        End Try

    End Function

    ' Counts occurrences per AlarmName across every entry (Active and
    ' Cleared both count as an occurrence) and returns the single highest -
    ' a thin wrapper around FindTopFrequentAlarms(entries, 1). "No Alarm
    ' History" resolves to an AlarmFrequencyInfo reporting "N/A"/0 rather
    ' than Nothing, so the UI never needs a null-check.
    Public Function FindMostFrequentAlarm(entries As IReadOnlyList(Of AlarmHistoryEntry)) As AlarmFrequencyInfo

        Dim top As IReadOnlyList(Of AlarmFrequencyInfo) = FindTopFrequentAlarms(entries, 1)

        If top.Count > 0 Then
            Return top(0)
        End If

        Return New AlarmFrequencyInfo With {.AlarmName = "N/A", .OccurrenceCount = 0}

    End Function

    ' Sprint 19.4: every distinct AlarmName's occurrence count within
    ' entries, highest first, capped at topCount - "Top 10 Most Frequent
    ' Alarms" for AlarmReport, and the one real counting/sorting routine
    ' FindMostFrequentAlarm() itself now reuses (topCount:=1) rather than
    ' duplicating the same grouping logic a second time.
    Public Function FindTopFrequentAlarms(entries As IReadOnlyList(Of AlarmHistoryEntry), topCount As Integer) As IReadOnlyList(Of AlarmFrequencyInfo)

        Try

            Dim counts As New Dictionary(Of String, Integer)

            For Each entry As AlarmHistoryEntry In entries

                If entry Is Nothing OrElse String.IsNullOrWhiteSpace(entry.AlarmName) Then
                    Continue For
                End If

                If Not counts.ContainsKey(entry.AlarmName) Then
                    counts(entry.AlarmName) = 0
                End If

                counts(entry.AlarmName) += 1

            Next

            Dim result As New List(Of AlarmFrequencyInfo)

            For Each pair As KeyValuePair(Of String, Integer) In counts
                result.Add(New AlarmFrequencyInfo With {.AlarmName = pair.Key, .OccurrenceCount = pair.Value})
            Next

            result.Sort(Function(a, b) b.OccurrenceCount.CompareTo(a.OccurrenceCount))

            If topCount >= 0 AndAlso result.Count > topCount Then
                Return result.GetRange(0, topCount).AsReadOnly()
            End If

            Return result.AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm frequency calculation failed: {ex.Message}", "AlarmHistoryStatisticsService")
            Return New List(Of AlarmFrequencyInfo)().AsReadOnly()

        End Try

    End Function

    ' Sprint 19.4: a pure, stateless calculation - the exact same
    ' counting/severity/duration/frequency logic RecomputeFromScratch()
    ' uses for the live whole-history snapshot, applied instead to an
    ' arbitrary (typically date-range-scoped) entries list. Never touches
    ' _stats or any running aggregate - AlarmReportService.BuildSummary()
    ' is the only other place that calls this, so a Report's own numbers
    ' can never drift from - or be confused with - the live snapshot
    ' GetStatistics() returns.
    Public Function BuildStatisticsFor(entries As IReadOnlyList(Of AlarmHistoryEntry)) As AlarmHistoryStatistics

        Dim stats As New AlarmHistoryStatistics()
        Dim clearedEntries As New List(Of AlarmHistoryEntry)

        For Each entry As AlarmHistoryEntry In entries

            If entry Is Nothing Then
                Continue For
            End If

            stats.TotalAlarms += 1

            If entry.State = AlarmHistoryState.Active Then
                stats.ActiveAlarms += 1
            Else
                stats.ClearedAlarms += 1
                clearedEntries.Add(entry)
            End If

            ApplySeverityCount(stats, entry.Severity)

            If _acknowledgementService.IsAcknowledged(entry.AlarmId) Then
                stats.AcknowledgedAlarms += 1
            End If

        Next

        stats.UnacknowledgedAlarms = stats.TotalAlarms - stats.AcknowledgedAlarms
        stats.AverageAlarmDuration = CalculateAverageDuration(clearedEntries)
        stats.LongestAlarmDuration = CalculateLongestDuration(clearedEntries)
        stats.MostFrequentAlarm = FindMostFrequentAlarm(entries)

        Return stats

    End Function

    ' Every distinct AlarmName's occurrence count, highest first - backs
    ' AlarmStatisticsControl's Alarm Frequency Bar Chart. Not one of the six
    ' named methods, but the Bar Chart cannot be built from a single
    ' MostFrequentAlarm value alone; this reuses the exact same running
    ' _occurrenceCountByAlarmName index RefreshStatistics()'s own
    ' MostFrequentAlarm tracking already maintains; a defensive copy, never
    ' the live Dictionary itself.
    Public Function GetAlarmFrequencyBreakdown() As IReadOnlyList(Of AlarmFrequencyInfo)

        Dim result As New List(Of AlarmFrequencyInfo)

        For Each pair As KeyValuePair(Of String, Integer) In _occurrenceCountByAlarmName
            result.Add(New AlarmFrequencyInfo With {.AlarmName = pair.Key, .OccurrenceCount = pair.Value})
        Next

        result.Sort(Function(a, b) b.OccurrenceCount.CompareTo(a.OccurrenceCount))

        Return result.AsReadOnly()

    End Function

    ' Sprint 19.4: the counting itself is now delegated entirely to
    ' BuildStatisticsFor() (the same pure calculation AlarmReportService
    ' uses) - this method's only remaining job is to copy that result into
    ' the live _stats snapshot and separately seed the running aggregates
    ' RefreshStatistics()'s O(1) incremental path depends on afterward.
    Private Sub RecomputeFromScratch(allEntries As IReadOnlyList(Of AlarmHistoryEntry))

        Dim fresh As AlarmHistoryStatistics = BuildStatisticsFor(allEntries)

        _stats.TotalAlarms = fresh.TotalAlarms
        _stats.ActiveAlarms = fresh.ActiveAlarms
        _stats.ClearedAlarms = fresh.ClearedAlarms
        _stats.AcknowledgedAlarms = fresh.AcknowledgedAlarms
        _stats.CriticalAlarms = fresh.CriticalAlarms
        _stats.WarningAlarms = fresh.WarningAlarms
        _stats.InformationAlarms = fresh.InformationAlarms
        _stats.MostFrequentAlarm = fresh.MostFrequentAlarm

        _occurrenceCountByAlarmName.Clear()
        _clearedDurationTotalTicks = 0
        _clearedCount = 0
        _longestDuration = fresh.LongestAlarmDuration

        For Each entry As AlarmHistoryEntry In allEntries

            If entry Is Nothing Then
                Continue For
            End If

            IncrementFrequency(entry.AlarmName)

            If entry.State = AlarmHistoryState.Cleared AndAlso entry.Duration.HasValue Then
                _clearedDurationTotalTicks += entry.Duration.Value.Ticks
                _clearedCount += 1
            End If

        Next

        ' Finalizes UnacknowledgedAlarms/AverageAlarmDuration from the
        ' aggregates just seeded above (mathematically identical to what
        ' BuildStatisticsFor() already computed independently) and
        ' publishes.
        RefreshStatistics()

    End Sub

    Private Sub ApplySeverityCount(stats As AlarmHistoryStatistics, severity As AlarmSeverity)

        Select Case severity

            Case AlarmSeverity.Info
                stats.InformationAlarms += 1

            Case AlarmSeverity.Warning
                stats.WarningAlarms += 1

            Case AlarmSeverity.Error
                stats.CriticalAlarms += 1

            Case Else

                ' "Unknown Severity" - AlarmSeverity is a closed 3-value
                ' enum today, so this should never happen, but logged and
                ' skipped rather than crashing if it ever did.
                LoggingService.Instance.LogWarning($"Unknown alarm severity ({severity}).", "AlarmHistoryStatisticsService")

        End Select

    End Sub

    Private Sub IncrementFrequency(alarmName As String)

        If String.IsNullOrWhiteSpace(alarmName) Then
            Return
        End If

        If Not _occurrenceCountByAlarmName.ContainsKey(alarmName) Then
            _occurrenceCountByAlarmName(alarmName) = 0
        End If

        _occurrenceCountByAlarmName(alarmName) += 1

    End Sub

    ' "Alarm Raised" - one new occurrence. Updates every counter this one
    ' event alone can affect (Total/Active/severity/frequency), then
    ' RefreshStatistics() finalizes the fields that depend on more than one
    ' counter and publishes.
    Private Sub HistoryService_EntryAdded(entry As AlarmHistoryEntry)

        Try

            If Not _isBuilt OrElse entry Is Nothing Then
                Return
            End If

            _stats.TotalAlarms += 1
            _stats.ActiveAlarms += 1

            ApplySeverityCount(_stats, entry.Severity)
            IncrementFrequency(entry.AlarmName)

            If _occurrenceCountByAlarmName(entry.AlarmName) > If(_stats.MostFrequentAlarm?.OccurrenceCount, 0) Then
                _stats.MostFrequentAlarm = New AlarmFrequencyInfo With {.AlarmName = entry.AlarmName, .OccurrenceCount = _occurrenceCountByAlarmName(entry.AlarmName)}
            End If

            RefreshStatistics()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics update failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

    ' "Alarm Cleared" - moves one alarm from Active to Cleared and folds its
    ' now-known Duration into the running average/longest.
    Private Sub HistoryService_EntryUpdated(entry As AlarmHistoryEntry)

        Try

            If Not _isBuilt OrElse entry Is Nothing Then
                Return
            End If

            If entry.State <> AlarmHistoryState.Cleared OrElse Not entry.Duration.HasValue Then
                Return
            End If

            _stats.ActiveAlarms -= 1
            _stats.ClearedAlarms += 1

            _clearedDurationTotalTicks += entry.Duration.Value.Ticks
            _clearedCount += 1

            If Not _longestDuration.HasValue OrElse entry.Duration.Value > _longestDuration.Value Then
                _longestDuration = entry.Duration.Value
            End If

            RefreshStatistics()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics update failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

    ' "Alarm Acknowledged."
    Private Sub AcknowledgementService_AcknowledgementChanged(info As AlarmAcknowledgementInfo)

        Try

            If Not _isBuilt OrElse info Is Nothing Then
                Return
            End If

            If info.Acknowledged <> AlarmAcknowledgementState.Acknowledged Then
                Return
            End If

            _stats.AcknowledgedAlarms += 1

            RefreshStatistics()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics update failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

    ' Alarm History was wiped (AlarmHistoryControl's own Clear History) - a
    ' rare, explicit, user-triggered action, so a full O(n) rebuild here
    ' (over whatever remains, i.e. nothing) is not a performance concern the
    ' way a per-alarm-event rebuild would be.
    Private Sub HistoryService_HistoryCleared()

        Try

            _isBuilt = False
            BuildStatistics()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics rebuild after history clear failed: {ex.Message}", "AlarmHistoryStatisticsService")

        End Try

    End Sub

End Class
