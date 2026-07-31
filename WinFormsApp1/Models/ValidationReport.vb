' Outcome of a RepositoryValidator.Validate() call. TagManagerControl only
' reads these properties to build its summary MessageBox, and passes
' Errors straight through to ValidationResultsForm for display.
Public Class ValidationReport

    Public Property TotalTags As Integer = 0

    Public Property ValidTags As Integer = 0

    Public Property InvalidTags As Integer = 0

    Public Property Errors As New List(Of ValidationError)

End Class
