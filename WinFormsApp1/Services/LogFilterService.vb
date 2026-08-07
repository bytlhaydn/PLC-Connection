' Sprint 20.2: filters Log Viewer logs for display only - never touches
' LoggingService or LogViewerService's own storage. GetFilteredLogs()
' always starts from LogViewerService.GetLogs() (the single source of
' truth for "everything the viewer has ever received," itself never a
' second copy of LoggingService's own log stream) and returns a new list
' of matches - "LoggingService always keeps the complete history."
Public Class LogFilterService

    Private ReadOnly _logViewerService As LogViewerService

    ' Nothing = no filter active - GetFilteredLogs() then returns the
    ' complete, unfiltered log list untouched.
    Private _currentFilter As LogFilter

    Public Sub New(logViewerService As LogViewerService)

        _logViewerService = logViewerService

    End Sub

    Public ReadOnly Property CurrentFilter As LogFilter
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
    ' never remove logs," so this only ever assigns a private field here.
    ' An invalid time range (Start after End) is rejected outright - the
    ' previous filter (if any) stays active rather than being silently
    ' replaced by something nonsensical.
    Public Sub ApplyFilter(filter As LogFilter)

        Try

            If filter Is Nothing Then

                LoggingService.Instance.LogWarning("Log filter apply failed - filter is missing.", "LogFilterService")
                Return

            End If

            If filter.StartTime.HasValue AndAlso filter.EndTime.HasValue AndAlso filter.StartTime.Value > filter.EndTime.Value Then

                LoggingService.Instance.LogWarning("Log filter apply failed - invalid time range (Start Time is after End Time).", "LogFilterService")
                Return

            End If

            _currentFilter = filter

            LoggingService.Instance.LogInfo("Log filter applied.", "LogFilterService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log filter apply failed: {ex.Message}", "LogFilterService")

        End Try

    End Sub

    ' Resets to "no filter" - "Clear Filter restores the complete Log
    ' Viewer."
    Public Sub ClearFilter()

        _currentFilter = Nothing

        LoggingService.Instance.LogInfo("Log filter cleared.", "LogFilterService")

    End Sub

    ' Returns only the logs matching the current filter, oldest first -
    ' LogViewerService.GetLogs() is already oldest-first ("Newest Last"),
    ' and filtering (a single linear pass) never reorders it. One pass, one
    ' result list holding the same LogEntry references - "Reuse existing
    ' LogEntry objects," never a copy of the objects themselves.
    Public Function GetFilteredLogs() As IReadOnlyList(Of LogEntry)

        Try

            Dim allLogs As IReadOnlyList(Of LogEntry) = _logViewerService.GetLogs()

            If _currentFilter Is Nothing Then
                Return allLogs
            End If

            Dim result As New List(Of LogEntry)

            For Each entry As LogEntry In allLogs

                If Matches(entry, _currentFilter) Then
                    result.Add(entry)
                End If

            Next

            Return result.AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log filter evaluation failed: {ex.Message}", "LogFilterService")
            Return New List(Of LogEntry)().AsReadOnly()

        End Try

    End Function

    ' Lets LogViewerControl decide, for one single incoming live log,
    ' whether it currently belongs in the filtered view - reuses the exact
    ' same Matches() predicate GetFilteredLogs() uses, so a live update can
    ' never disagree with what a fresh GetFilteredLogs() call would say.
    ' "New incoming log entries must automatically appear only if they
    ' satisfy the active filter."
    Public Function MatchesCurrentFilter(entry As LogEntry) As Boolean

        Return _currentFilter Is Nothing OrElse Matches(entry, _currentFilter)

    End Function

    ' Every selected filter must match - AND logic. Missing/Nothing
    ' criteria (Source, StartTime, EndTime, MinimumLevel) are skipped
    ' rather than compared, so an all-default filter matches everything.
    Private Function Matches(entry As LogEntry, filter As LogFilter) As Boolean

        If entry Is Nothing Then
            Return False
        End If

        If Not LevelAllowed(entry.Severity, filter) Then
            Return False
        End If

        If filter.MinimumLevel.HasValue AndAlso CInt(entry.Severity) < CInt(filter.MinimumLevel.Value) Then
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(filter.Source) AndAlso
           Not String.Equals(entry.Source, filter.Source, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        If filter.StartTime.HasValue AndAlso entry.Time < filter.StartTime.Value Then
            Return False
        End If

        If filter.EndTime.HasValue AndAlso entry.Time > filter.EndTime.Value Then
            Return False
        End If

        Return True

    End Function

    ' The five Show* flags - "Allow selecting multiple levels
    ' simultaneously." An unrecognized level (e.g. Trace, which LogLevel
    ' defines but no Show* flag names) is never silently hidden - "Unknown
    ' level" always passes this check rather than being dropped by a level
    ' this filter has no opinion about.
    Private Function LevelAllowed(level As LogLevel, filter As LogFilter) As Boolean

        Select Case level

            Case LogLevel.Info
                Return filter.ShowInformation

            Case LogLevel.Warning
                Return filter.ShowWarning

            Case LogLevel.Error
                Return filter.ShowError

            Case LogLevel.Critical
                Return filter.ShowCritical

            Case LogLevel.Debug
                Return filter.ShowDebug

            Case Else
                Return True

        End Select

    End Function

End Class
