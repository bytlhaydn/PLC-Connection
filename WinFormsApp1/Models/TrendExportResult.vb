' Sprint 17.7: outcome of a TrendExportService.ExportCsv()/ExportChartImage()
' call. TrendControl only reads these properties to build its one summary
' MessageBox - all actual export work happens inside TrendExportService.
Public Class TrendExportResult

    Public Property Success As Boolean = False

    ' Number of TrendPoint rows written - only meaningful for a CSV export;
    ' stays 0 for a PNG export (the chart image has no discrete "point
    ' count" of its own).
    Public Property ExportedPoints As Integer = 0

    Public Property FilePath As String

    Public Property ExportType As TrendExportType

    Public Property ErrorMessage As String

End Class
