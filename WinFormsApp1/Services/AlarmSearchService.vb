' Sprint 18.3: searches Alarm History for display only - never touches
' AlarmHistoryService's own storage, and never keeps a second copy of it.
' Search() always starts from AlarmFilterService.GetFilteredHistory() (the
' currently filtered view, itself sourced from AlarmHistoryService.
' GetHistory()) - "Search is always applied to the currently filtered
' Alarm History" / "Filtering -> Searching -> Display."
Public Class AlarmSearchService

    Private ReadOnly _filterService As AlarmFilterService

    ' Nothing = no search active - Search results then equal whatever is
    ' currently filtered, untouched.
    Private _currentCriteria As AlarmSearchCriteria

    Public Sub New(filterService As AlarmFilterService)

        _filterService = filterService

    End Sub

    Public ReadOnly Property IsSearchActive As Boolean
        Get
            Return _currentCriteria IsNot Nothing AndAlso Not String.IsNullOrEmpty(_currentCriteria.SearchText)
        End Get
    End Property

    ' Stores criteria as the active search and returns the currently
    ' filtered history narrowed down to matches - "Searching must never
    ' modify Alarm History," so this only ever reads through
    ' AlarmFilterService and returns a new list; AlarmHistoryService/
    ' AlarmFilterService's own state is never written to here.
    Public Function Search(criteria As AlarmSearchCriteria) As IReadOnlyList(Of AlarmHistoryEntry)

        Try

            If criteria Is Nothing Then

                LoggingService.Instance.LogWarning("Alarm search failed - missing search criteria.", "AlarmSearchService")
                Return ClearSearch()

            End If

            _currentCriteria = criteria

            LoggingService.Instance.LogInfo($"Alarm search started: ""{criteria.SearchText}"" ({criteria.SearchFields}).", "AlarmSearchService")

            Return ApplySearch(_filterService.GetFilteredHistory(), criteria)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm search failed: {ex.Message}", "AlarmSearchService")
            Return New List(Of AlarmHistoryEntry)().AsReadOnly()

        End Try

    End Function

    ' Removes only the search criteria - "Existing filters remain active,"
    ' so this returns straight to AlarmFilterService.GetFilteredHistory()
    ' rather than clearing any filter state.
    Public Function ClearSearch() As IReadOnlyList(Of AlarmHistoryEntry)

        _currentCriteria = Nothing

        LoggingService.Instance.LogInfo("Alarm search cleared.", "AlarmSearchService")

        Return _filterService.GetFilteredHistory()

    End Function

    ' Sprint 19.3: the currently visible result set (filtered, and searched
    ' if a search is active), without changing _currentCriteria or
    ' AlarmFilterService's own state - "Export only the alarms currently
    ' visible inside AlarmHistoryControl. If filtering or searching is
    ' active, export only the filtered results." AlarmExportService is the
    ' only consumer; AlarmHistoryControl's own grid never calls this (it
    ' already gets the same data through Search()/ClearSearch() as the user
    ' types).
    Public Function GetCurrentResults() As IReadOnlyList(Of AlarmHistoryEntry)

        Dim filtered As IReadOnlyList(Of AlarmHistoryEntry) = _filterService.GetFilteredHistory()

        If Not IsSearchActive Then
            Return filtered
        End If

        Return ApplySearch(filtered, _currentCriteria)

    End Function

    ' Whether entry matches the currently active search - used both to
    ' decide whether a single live entry (Sprint 18.1's EntryAdded/
    ' EntryUpdated) currently belongs in the search-narrowed view, and as
    ' the signal AlarmHistoryControl uses to visually mark that row as a
    ' search match. Always True when no search is active - "nothing to
    ' highlight against" is not the same as "nothing matches."
    Public Function HighlightMatches(entry As AlarmHistoryEntry) As Boolean

        If Not IsSearchActive Then
            Return True
        End If

        Return Matches(entry, _currentCriteria)

    End Function

    ' One linear pass, one result list - never more than one intermediate
    ' collection, regardless of how many fields SearchFields.All checks.
    Private Function ApplySearch(source As IReadOnlyList(Of AlarmHistoryEntry), criteria As AlarmSearchCriteria) As IReadOnlyList(Of AlarmHistoryEntry)

        If String.IsNullOrEmpty(criteria.SearchText) Then
            Return source
        End If

        Dim result As New List(Of AlarmHistoryEntry)

        For Each entry As AlarmHistoryEntry In source

            If Matches(entry, criteria) Then
                result.Add(entry)
            End If

        Next

        Return result.AsReadOnly()

    End Function

    ' Partial, substring match - "Motor" matches "Motor1", "Main Motor",
    ' "Motor_Run" - via String.IndexOf(..., comparison) >= 0 rather than
    ' equality. Case Insensitive by default (OrdinalIgnoreCase); Ordinal
    ' when CaseSensitive is set.
    Private Function Matches(entry As AlarmHistoryEntry, criteria As AlarmSearchCriteria) As Boolean

        If entry Is Nothing OrElse String.IsNullOrEmpty(criteria.SearchText) Then
            Return True
        End If

        Dim comparison As StringComparison = If(criteria.CaseSensitive, StringComparison.Ordinal, StringComparison.OrdinalIgnoreCase)
        Dim text As String = criteria.SearchText

        Select Case criteria.SearchFields

            Case AlarmSearchField.TagName
                Return FieldContains(entry.TagName, text, comparison)

            Case AlarmSearchField.AlarmName
                Return FieldContains(entry.AlarmName, text, comparison)

            Case AlarmSearchField.Message
                Return FieldContains(entry.Message, text, comparison)

            Case AlarmSearchField.All
                Return FieldContains(entry.TagName, text, comparison) OrElse
                       FieldContains(entry.AlarmName, text, comparison) OrElse
                       FieldContains(entry.Message, text, comparison)

            Case Else

                ' Invalid/unrecognized search field - never crash, fall
                ' back to the most permissive (All Fields) search instead
                ' of rejecting every entry outright.
                LoggingService.Instance.LogWarning($"Invalid search field ({criteria.SearchFields}) - falling back to All Fields.", "AlarmSearchService")

                Return FieldContains(entry.TagName, text, comparison) OrElse
                       FieldContains(entry.AlarmName, text, comparison) OrElse
                       FieldContains(entry.Message, text, comparison)

        End Select

    End Function

    Private Function FieldContains(fieldValue As String, searchText As String, comparison As StringComparison) As Boolean

        If fieldValue Is Nothing Then
            Return False
        End If

        Return fieldValue.IndexOf(searchText, comparison) >= 0

    End Function

End Class
