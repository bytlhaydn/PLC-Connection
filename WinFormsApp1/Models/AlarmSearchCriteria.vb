' Sprint 18.3: one set of search criteria for Alarm History. Purely a data
' holder - AlarmSearchService is the only thing that ever interprets these
' properties against an AlarmHistoryEntry.
Public Class AlarmSearchCriteria

    ' Partial-match text. Null/empty matches everything (equivalent to no
    ' search being active).
    Public Property SearchText As String

    ' Default False - Case Insensitive, per "Default: Case Insensitive."
    Public Property CaseSensitive As Boolean = False

    Public Property SearchFields As AlarmSearchField = AlarmSearchField.All

End Class
