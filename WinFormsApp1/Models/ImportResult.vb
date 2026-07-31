' Outcome of a CsvTagImporter.Import() call. TagManagerControl only reads
' these three properties to build its one summary MessageBox - it never
' inspects individual rows itself.
Public Class ImportResult

    Public Property ImportedCount As Integer = 0

    Public Property SkippedCount As Integer = 0

    Public Property Errors As New List(Of String)

End Class
