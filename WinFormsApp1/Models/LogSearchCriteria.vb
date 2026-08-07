' Sprint 20.3: one set of search criteria for the Log Viewer. Purely a data
' holder - LogSearchService is the only thing that ever interprets these
' properties against a LogEntry.
Public Class LogSearchCriteria

    ' Partial-match text. Null/empty matches everything (equivalent to no
    ' search being active).
    Public Property SearchText As String

    ' Default False - Case Insensitive, per "Default: Case Insensitive."
    Public Property CaseSensitive As Boolean = False

    Public Property SearchField As LogSearchField = LogSearchField.All

End Class
