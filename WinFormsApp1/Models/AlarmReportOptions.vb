Imports System.IO

''' <summary>
''' Sprint 26.1: Configuration options for generating filtered Alarm Reports.
''' </summary>
Public Class AlarmReportOptions

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property SeverityFilter As AlarmSeverity?

    Public Property StateFilter As AlarmHistoryState?

    Public Property PlcFilter As String

    Public Property TagFilter As String

    Public Property Title As String = "Alarm System Comprehensive Report"

    Public Property CompanyName As String = "PLC Connection & Automation System"

    Public Property OutputPath As String

    Public Property MaxRecords As Integer = 10000

    Public Property OverwriteExisting As Boolean = False

    ''' <summary>
    ''' Resolves destination path for export formats.
    ''' </summary>
    Public Function ResolveFilePath(extension As String) As String

        Dim dir As String = OutputPath

        If String.IsNullOrWhiteSpace(dir) Then
            dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports")
        End If

        Dim ext As String = If(extension.StartsWith("."), extension, "." & extension)

        If dir.EndsWith(ext, StringComparison.OrdinalIgnoreCase) Then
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
        Dim filename As String = $"Report_AlarmReport_{timestamp}{ext}"

        Return Path.Combine(dir, filename)

    End Function

End Class
