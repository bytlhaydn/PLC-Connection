Imports System.IO

''' <summary>
''' Sprint 25.3: Configuration options for CSV data export.
''' </summary>
Public Class CsvExportOptions

    Public Property ReportType As PdfReportType = PdfReportType.AlarmHistory

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property OutputPath As String

    Public Property Delimiter As String = ","

    Public Property MaxRecords As Integer = 50000

    Public Property OverwriteExisting As Boolean = False

    ''' <summary>
    ''' Returns a default timestamped .csv filename if OutputPath is a directory or empty.
    ''' </summary>
    Public Function ResolveFilePath() As String

        Dim dir As String = OutputPath

        If String.IsNullOrWhiteSpace(dir) Then
            dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports")
        End If

        If dir.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) Then
            Dim folderPath = Path.GetDirectoryName(dir)
            If Not String.IsNullOrWhiteSpace(folderPath) AndAlso Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If
            Return dir
        End If

        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
        Dim filename As String = $"Report_{ReportType}_{timestamp}.csv"

        Return Path.Combine(dir, filename)

    End Function

End Class
