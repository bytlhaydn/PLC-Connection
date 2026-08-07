' Sprint 20.5: outcome of a LogExportService.ExportCsv()/ExportTxt()/
' ExportPdf() call. LogViewerControl only reads these properties to build
' its one summary MessageBox - all actual export work happens inside
' LogExportService.
Public Class LogExportResult

    Public Property Success As Boolean = False

    Public Property ExportType As LogExportType

    Public Property ExportedEntries As Integer = 0

    Public Property FilePath As String

    Public Property ErrorMessage As String

End Class
