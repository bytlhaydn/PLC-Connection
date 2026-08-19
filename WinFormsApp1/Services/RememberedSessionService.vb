Imports System.IO

' "Oturumu açık tut" - persists which user last chose to skip the login
' prompt across app restarts, as a plain username in a small marker file
' next to the database (same Data\ folder / Application.StartupPath
' convention SQLiteConnectionFactory/PLCConfigurationRepository already
' use). Deliberately stores only the username, never a password or token -
' Form1.AuthenticateUser() re-resolves the User fresh from UserRepository
' on every startup, so a deactivated/deleted account or a pending
' MustChangePassword is caught the same way a real login would catch it,
' never bypassed.
Public Class RememberedSessionService

    Public Shared ReadOnly Instance As New RememberedSessionService()

    Private ReadOnly _filePath As String

    Private Sub New()
        _filePath = Path.Combine(Application.StartupPath, "Data", "remembered_session.txt")
    End Sub

    Public Sub Remember(username As String)

        Try

            Dim folder As String = Path.GetDirectoryName(_filePath)

            If Not String.IsNullOrEmpty(folder) AndAlso Not Directory.Exists(folder) Then
                Directory.CreateDirectory(folder)
            End If

            File.WriteAllText(_filePath, username)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "RememberedSessionService")

        End Try

    End Sub

    ' Logging out (LblLogout_Click) always calls this before re-showing
    ' LoginForm - "Oturumu açık tut" means "don't ask me again next time I
    ' OPEN the app," not "an explicit Log Out silently logs me back in."
    Public Sub Forget()

        Try

            If File.Exists(_filePath) Then
                File.Delete(_filePath)
            End If

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "RememberedSessionService")

        End Try

    End Sub

    Public Function TryGetRememberedUsername(ByRef username As String) As Boolean

        username = Nothing

        Try

            If Not File.Exists(_filePath) Then
                Return False
            End If

            Dim content As String = File.ReadAllText(_filePath).Trim()

            If String.IsNullOrEmpty(content) Then
                Return False
            End If

            username = content
            Return True

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "RememberedSessionService")
            Return False

        End Try

    End Function

End Class
