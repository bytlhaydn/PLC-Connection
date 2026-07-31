' Outcome of a DuplicateDetector.Detect() call. TagManagerControl only
' reads these properties to build its summary MessageBox, and passes
' Entries straight through to DuplicateResultsForm for display.
Public Class DuplicateReport

    Public Property DuplicateNameCount As Integer = 0

    Public Property DuplicateAddressCount As Integer = 0

    Public Property Entries As New List(Of DuplicateEntry)

End Class
