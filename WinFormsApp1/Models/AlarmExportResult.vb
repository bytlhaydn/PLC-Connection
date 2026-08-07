' Sprint 19.3: outcome of an AlarmExportService.ExportCsv()/ExportPdf()
' call. AlarmHistoryControl only reads these properties to build its one
' summary MessageBox - all actual export work happens inside
' AlarmExportService.
Public Class AlarmExportResult

    Public Property Success As Boolean = False

    Public Property ExportType As AlarmExportType

    Public Property ExportedRecords As Integer = 0

    Public Property FilePath As String

    Public Property ErrorMessage As String

End Class
