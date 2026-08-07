' Sprint 18.2: filters Alarm History for display only - never touches
' AlarmHistoryService's own storage. GetFilteredHistory() always starts
' from AlarmHistoryService.GetHistory() (the single source of truth) and
' returns a new list of matches; AlarmHistoryService's internal List and
' Dictionary are never read or written directly, and never duplicated a
' second time anywhere else - "AlarmHistoryService remains the single
' source of truth."
Public Class AlarmFilterService

    Private ReadOnly _historyService As AlarmHistoryService

    ' Nothing = no filter active - GetFilteredHistory() then returns the
    ' complete, unfiltered history untouched.
    Private _currentFilter As AlarmFilter

    Public Sub New(historyService As AlarmHistoryService)

        _historyService = historyService

    End Sub

    Public ReadOnly Property CurrentFilter As AlarmFilter
        Get
            Return _currentFilter
        End Get
    End Property

    Public ReadOnly Property IsFilterActive As Boolean
        Get
            Return _currentFilter IsNot Nothing
        End Get
    End Property

    ' Validates and stores filter as the active filter - "Filtering must
    ' never modify AlarmHistoryService," so this only ever assigns a private
    ' field here. An invalid date range (Start after End) is rejected
    ' outright - the previous filter (if any) stays active rather than being
    ' silently replaced by something nonsensical.
    Public Sub ApplyFilter(filter As AlarmFilter)

        Try

            If filter Is Nothing Then

                LoggingService.Instance.LogWarning("Alarm filter apply failed - filter is missing.", "AlarmFilterService")
                Return

            End If

            If filter.StartDate.HasValue AndAlso filter.EndDate.HasValue AndAlso filter.StartDate.Value > filter.EndDate.Value Then

                LoggingService.Instance.LogWarning("Alarm filter apply failed - invalid date range (Start Date is after End Date).", "AlarmFilterService")
                Return

            End If

            _currentFilter = filter

            LoggingService.Instance.LogInfo("Alarm filter applied.", "AlarmFilterService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm filter apply failed: {ex.Message}", "AlarmFilterService")

        End Try

    End Sub

    ' Resets to "no filter" - GetFilteredHistory() goes back to returning
    ' the complete Alarm History.
    Public Sub ClearFilter()

        _currentFilter = Nothing

        LoggingService.Instance.LogInfo("Alarm filter cleared.", "AlarmFilterService")

    End Sub

    ' Returns only the entries matching the current filter, newest first -
    ' AlarmHistoryService.GetHistory() already returns newest-first, and
    ' filtering (a single linear pass) never reorders it, so "Keep the
    ' existing Newest First sorting after filtering" falls out for free.
    ' One pass, one result list - no per-property intermediate collections.
    Public Function GetFilteredHistory() As IReadOnlyList(Of AlarmHistoryEntry)

        Try

            Dim allHistory As IReadOnlyList(Of AlarmHistoryEntry) = _historyService.GetHistory()

            If _currentFilter Is Nothing Then
                Return allHistory
            End If

            Dim result As New List(Of AlarmHistoryEntry)

            For Each entry As AlarmHistoryEntry In allHistory

                If Matches(entry, _currentFilter) Then
                    result.Add(entry)
                End If

            Next

            Return result.AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm filter evaluation failed: {ex.Message}", "AlarmFilterService")
            Return New List(Of AlarmHistoryEntry)().AsReadOnly()

        End Try

    End Function

    ' Sprint 19.4: a stateless variant of GetFilteredHistory() - filters an
    ' arbitrary supplied entries list against an arbitrary supplied filter,
    ' without ever touching _currentFilter or requiring the caller to go
    ' through ApplyFilter() first. AlarmReportService uses this to scope a
    ' report to [StartDate, EndDate] without disturbing whatever filter
    ' AlarmHistoryControl's own page currently has active - two callers
    ' sharing one AlarmFilterService instance must never see each other's
    ' filtering as a side effect.
    Public Function ApplyFilterTo(entries As IReadOnlyList(Of AlarmHistoryEntry), filter As AlarmFilter) As IReadOnlyList(Of AlarmHistoryEntry)

        Try

            If filter Is Nothing Then
                Return entries
            End If

            Dim result As New List(Of AlarmHistoryEntry)

            For Each entry As AlarmHistoryEntry In entries

                If Matches(entry, filter) Then
                    result.Add(entry)
                End If

            Next

            Return result.AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm filter evaluation failed: {ex.Message}", "AlarmFilterService")
            Return New List(Of AlarmHistoryEntry)().AsReadOnly()

        End Try

    End Function

    ' Lets AlarmHistoryControl decide, for one single incoming live entry,
    ' whether it belongs in the currently filtered view - reuses the exact
    ' same Matches() predicate GetFilteredHistory() uses, so a live update
    ' can never disagree with what a fresh GetFilteredHistory() call would
    ' say. Not one of the three named methods, but necessary so the grid's
    ' incremental single-row updates (Sprint 18.1) stay correct once a
    ' filter is active, without duplicating this matching logic in the UI.
    Public Function MatchesCurrentFilter(entry As AlarmHistoryEntry) As Boolean

        Return _currentFilter Is Nothing OrElse Matches(entry, _currentFilter)

    End Function

    ' Every selected filter must match - AND logic, matching "Severity =
    ' Critical AND State = Active AND Tag = Motor1." Missing/Nothing
    ' criteria are skipped rather than compared, so an all-Nothing filter
    ' matches everything.
    Private Function Matches(entry As AlarmHistoryEntry, filter As AlarmFilter) As Boolean

        If entry Is Nothing Then
            Return False
        End If

        If filter.Severity.HasValue AndAlso entry.Severity <> filter.Severity.Value Then
            Return False
        End If

        If filter.State.HasValue AndAlso entry.State <> filter.State.Value Then
            Return False
        End If

        If filter.ShowActiveOnly AndAlso entry.State <> AlarmHistoryState.Active Then
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(filter.TagName) AndAlso
           Not String.Equals(entry.TagName, filter.TagName, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        ' Date Range: an entry matches if EITHER its Raised Date or its
        ' Cleared Date falls inside [StartDate, EndDate] - covers both
        ' "Raised Date" and "Cleared Date" filtering (still-open entries
        ' with no ClearedTime simply never satisfy the Cleared-Date half).
        If filter.StartDate.HasValue OrElse filter.EndDate.HasValue Then

            Dim raisedInRange As Boolean = IsInRange(entry.RaisedTime, filter.StartDate, filter.EndDate)
            Dim clearedInRange As Boolean = entry.ClearedTime.HasValue AndAlso IsInRange(entry.ClearedTime.Value, filter.StartDate, filter.EndDate)

            If Not raisedInRange AndAlso Not clearedInRange Then
                Return False
            End If

        End If

        Return True

    End Function

    Private Function IsInRange(time As DateTime, startDate As DateTime?, endDate As DateTime?) As Boolean

        If startDate.HasValue AndAlso time < startDate.Value Then
            Return False
        End If

        If endDate.HasValue AndAlso time > endDate.Value Then
            Return False
        End If

        Return True

    End Function

End Class
