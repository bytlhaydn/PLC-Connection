Imports System.IO
Imports System.Reflection

' TIA Openness Out-of-Process Host Task: a minimal, self-contained logger -
' this process cannot reference the main application's LoggingService (that
' class lives in the net10.0-windows project, which this net48 host cannot
' reference, and referencing it the other way around would pull WinForms/
' the whole main app into this host). Writes next to the host's own exe
' rather than assuming anything about the main application's own Logs
' folder location, so this stays a self-contained diagnostic aid for the
' host process specifically.
Public Class Logger

    Private Shared ReadOnly LockObj As New Object()

    Private Shared ReadOnly LogFilePath As String =
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "TiaOpennessHost.log")

    Public Shared Sub LogInfo(message As String, source As String)
        Write("Info", source, message)
    End Sub

    Public Shared Sub LogError(message As String, source As String)
        Write("Error", source, message)
    End Sub

    Private Shared Sub Write(level As String, source As String, message As String)

        Try

            SyncLock LockObj
                File.AppendAllText(LogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] ({source}) {message}{Environment.NewLine}")
            End SyncLock

        Catch
            ' Logging must never crash the host.
        End Try

    End Sub

End Class
