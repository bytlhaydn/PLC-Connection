' Sprint 20.3: searches Log Viewer logs for display only - never touches
' LoggingService or LogViewerService's own storage, and never keeps a
' second copy of it. Search() always starts from LogFilterService.
' GetFilteredLogs() (the currently filtered view, itself sourced from
' LogViewerService.GetLogs()) - "Search is always applied to the currently
' filtered logs" / "Filtering -> Searching -> Display."
Public Class LogSearchService

    Private ReadOnly _filterService As LogFilterService

    ' Nothing = no search active - Search results then equal whatever is
    ' currently filtered, untouched.
    Private _currentCriteria As LogSearchCriteria

    Public Sub New(filterService As LogFilterService)

        _filterService = filterService

    End Sub

    Public ReadOnly Property IsSearchActive As Boolean
        Get
            Return _currentCriteria IsNot Nothing AndAlso Not String.IsNullOrEmpty(_currentCriteria.SearchText)
        End Get
    End Property

    ' Stores criteria as the active search and returns the currently
    ' filtered logs narrowed down to matches - "Searching must never
    ' modify LoggingService," so this only ever reads through
    ' LogFilterService and returns a new list; LogViewerService/
    ' LogFilterService's own state is never written to here.
    Public Function Search(criteria As LogSearchCriteria) As IReadOnlyList(Of LogEntry)

        Try

            If criteria Is Nothing Then

                LoggingService.Instance.LogWarning("Log search failed - missing search criteria.", "LogSearchService")
                Return ClearSearch()

            End If

            _currentCriteria = criteria

            LoggingService.Instance.LogInfo($"Log search started: ""{criteria.SearchText}"" ({criteria.SearchField}).", "LogSearchService")

            Return ApplySearch(_filterService.GetFilteredLogs(), criteria)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log search failed: {ex.Message}", "LogSearchService")
            Return New List(Of LogEntry)().AsReadOnly()

        End Try

    End Function

    ' Removes only the search criteria - "Existing filters remain active,"
    ' so this returns straight to LogFilterService.GetFilteredLogs() rather
    ' than clearing any filter state.
    Public Function ClearSearch() As IReadOnlyList(Of LogEntry)

        _currentCriteria = Nothing

        LoggingService.Instance.LogInfo("Log search cleared.", "LogSearchService")

        Return _filterService.GetFilteredLogs()

    End Function

    ' Sprint 20.5: the currently visible result set (filtered, and
    ' searched if a search is active), without changing _currentCriteria
    ' or LogFilterService's own state - "Export only the logs currently
    ' visible inside LogViewer. If filtering or searching is active,
    ' export only the visible logs." LogExportService is the only
    ' consumer; LogViewerControl's own grid never calls this (it already
    ' gets the same data through Search()/ClearSearch() as the user
    ' types).
    Public Function GetCurrentResults() As IReadOnlyList(Of LogEntry)

        Dim filtered As IReadOnlyList(Of LogEntry) = _filterService.GetFilteredLogs()

        If Not IsSearchActive Then
            Return filtered
        End If

        Return ApplySearch(filtered, _currentCriteria)

    End Function

    ' Whether entry matches the currently active search - used both to
    ' decide whether a single live log currently belongs in the
    ' search-narrowed view, and as the signal LogViewerControl uses to
    ' visually mark that row as a search match. Always True when no search
    ' is active - "nothing to highlight against" is not the same as
    ' "nothing matches."
    Public Function HighlightMatches(entry As LogEntry) As Boolean

        If Not IsSearchActive Then
            Return True
        End If

        Return Matches(entry, _currentCriteria)

    End Function

    ' One linear pass, one result list - never more than one intermediate
    ' collection, and the same LogEntry references are reused throughout
    ' ("Never duplicate log collections. Reuse existing LogEntry objects.").
    Private Function ApplySearch(source As IReadOnlyList(Of LogEntry), criteria As LogSearchCriteria) As IReadOnlyList(Of LogEntry)

        If String.IsNullOrEmpty(criteria.SearchText) Then
            Return source
        End If

        Dim result As New List(Of LogEntry)

        For Each entry As LogEntry In source

            If Matches(entry, criteria) Then
                result.Add(entry)
            End If

        Next

        Return result.AsReadOnly()

    End Function

    ' Partial, substring match - "PLC" matches "PLCService", "PLC
    ' Connected", "PLC Disconnected" - via String.IndexOf(...,
    ' comparison) >= 0 rather than equality. Case Insensitive by default
    ' (OrdinalIgnoreCase); Ordinal when CaseSensitive is set. "Null search
    ' text" always matches (nothing to filter out) rather than crashing.
    Private Function Matches(entry As LogEntry, criteria As LogSearchCriteria) As Boolean

        If entry Is Nothing OrElse String.IsNullOrEmpty(criteria.SearchText) Then
            Return True
        End If

        Dim comparison As StringComparison = If(criteria.CaseSensitive, StringComparison.Ordinal, StringComparison.OrdinalIgnoreCase)
        Dim text As String = criteria.SearchText

        Select Case criteria.SearchField

            Case LogSearchField.Message
                Return FieldContains(entry.Message, text, comparison)

            Case LogSearchField.Source
                Return FieldContains(entry.Source, text, comparison)

            Case LogSearchField.Level
                Return FieldContains(entry.Severity.ToString(), text, comparison)

            Case LogSearchField.All
                Return FieldContains(entry.Message, text, comparison) OrElse
                       FieldContains(entry.Source, text, comparison) OrElse
                       FieldContains(entry.Severity.ToString(), text, comparison)

            Case Else

                ' "Invalid search field" - never crash, fall back to the
                ' most permissive (All Fields) search instead of rejecting
                ' every entry outright.
                LoggingService.Instance.LogWarning($"Invalid search field ({criteria.SearchField}) - falling back to All Fields.", "LogSearchService")

                Return FieldContains(entry.Message, text, comparison) OrElse
                       FieldContains(entry.Source, text, comparison) OrElse
                       FieldContains(entry.Severity.ToString(), text, comparison)

        End Select

    End Function

    Private Function FieldContains(fieldValue As String, searchText As String, comparison As StringComparison) As Boolean

        If fieldValue Is Nothing Then
            Return False
        End If

        Return fieldValue.IndexOf(searchText, comparison) >= 0

    End Function

End Class
