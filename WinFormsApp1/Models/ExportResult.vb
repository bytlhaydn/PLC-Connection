' Outcome of a CsvTagExporter.Export() call. TagManagerControl only reads
' these properties to build its one summary MessageBox.
Public Class ExportResult

    Public Property ExportedCount As Integer = 0

    Public Property FilePath As String

    Public Property Success As Boolean = False

    Public Property ErrorMessage As String

End Class
