Imports System.IO
Imports System.Text

Public Class LoggingService
    Public Shared ReadOnly Instance As New LoggingService()
    Private Sub New()

    End Sub
    Public Event LogGenerated(entry As LogEntry)

    Private Sub WriteLog(level As LogLevel, message As String, source As String)

        Dim log As New LogEntry With {
    .Time = DateTime.Now,
    .Severity = level,
    .Source = source,
    .Message = message
}
        WriteToFile(log)
        RaiseEvent LogGenerated(log)

    End Sub

    Public Sub LogInfo(message As String, Optional source As String = "System")
        WriteLog(LogLevel.Info, message, source)
    End Sub

    Public Sub LogWarning(message As String, Optional source As String = "System")
        WriteLog(LogLevel.Warning, message, source)
    End Sub

    Public Sub LogError(message As String, Optional source As String = "System")
        WriteLog(LogLevel.Error, message, source)
    End Sub

    Public Sub LogDebug(message As String, Optional source As String = "System")
        WriteLog(LogLevel.Debug, message, source)
    End Sub

    Private Sub WriteToFile(log As LogEntry)

        Try

            Dim logFolder As String =
                Path.Combine(Application.StartupPath, "Logs")

            If Not Directory.Exists(logFolder) Then
                Directory.CreateDirectory(logFolder)
            End If

            Dim fileName As String =
                $"{Date.Today:yyyy-MM-dd}.log"

            Dim filePath As String =
                Path.Combine(logFolder, fileName)

            Dim line As String =
                $"{log.Time:yyyy-MM-dd HH:mm:ss.fff} [{log.Severity}] ({log.Source}) {log.Message}"

            File.AppendAllText(
                filePath,
                line & Environment.NewLine,
                Encoding.UTF8)

        Catch



        End Try

    End Sub

    Public Sub StartNewSession()

        Try

            Dim logFolder As String =
            Path.Combine(Application.StartupPath, "Logs")

            If Not Directory.Exists(logFolder) Then
                Directory.CreateDirectory(logFolder)
            End If

            Dim fileName As String =
            $"{Date.Today:yyyy-MM-dd}.log"

            Dim filePath As String =
            Path.Combine(logFolder, fileName)

            Dim header As String =
            Environment.NewLine &
            New String("="c, 60) & Environment.NewLine &
            $"Application Started : {DateTime.Now:yyyy-MM-dd HH:mm:ss}" & Environment.NewLine &
            New String("="c, 60) & Environment.NewLine

            File.AppendAllText(
            filePath,
            header,
            Encoding.UTF8)

        Catch


        End Try

    End Sub

    Public Sub LogException(ex As Exception, Optional source As String = "System")

        Dim sb As New StringBuilder()

        sb.AppendLine("========== EXCEPTION ==========")
        sb.AppendLine($"Time        : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}")
        sb.AppendLine($"Message     : {ex.Message}")
        sb.AppendLine($"Source      : {ex.Source}")
        sb.AppendLine($"Target      : {ex.TargetSite}")
        sb.AppendLine($"Stack Trace :")
        sb.AppendLine(ex.StackTrace)
        sb.AppendLine("================================")

        LogError(sb.ToString(), source)

    End Sub

End Class
