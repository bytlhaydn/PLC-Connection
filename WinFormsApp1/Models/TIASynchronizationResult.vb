' Outcome of a TIASynchronizationService.ExecuteSynchronization() call.
' SettingsControl only reads these properties to build its summary
' MessageBox. Messages carries one line per Invalid-skip or per
' unexpected per-member failure - not one line per success, to stay
' focused exactly like CsvTagImporter's Errors list.
Public Class TIASynchronizationResult

    Public Property AddedCount As Integer = 0

    Public Property UpdatedCount As Integer = 0

    Public Property SkippedCount As Integer = 0

    Public Property FailedCount As Integer = 0

    Public Property Messages As New List(Of String)

End Class
