Imports System.IO

''' <summary>
''' Sprint 25.1: Configuration options for PDF report generation.
''' </summary>
Public Class PdfReportOptions

    Public Property ReportType As PdfReportType = PdfReportType.AlarmHistory

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property OutputPath As String

    Public Property Title As String

    Public Property CompanyName As String = "PLC Connection & Automation System"

    Public Property FilterGroup As String

    Public Property MaxRecords As Integer = 5000

    Public Property OverwriteExisting As Boolean = False

    ''' <summary>
    ''' Returns a default timestamped filename if OutputPath is a directory or empty.
    ''' </summary>
    Public Function ResolveFilePath() As String

        Dim dir As String = OutputPath

        If String.IsNullOrWhiteSpace(dir) Then
            dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports")
        End If

        ' If path ends with .pdf, treat as file path
        If dir.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) Then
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
        Dim filename As String = $"Report_{ReportType}_{timestamp}.pdf"

        Return Path.Combine(dir, filename)

    End Function

End Class
