Imports System.IO

' Loads the app's branding image (LoginForm's brand panel, Form1's sidebar
' title) from Resources\Images\AppLogo.jpeg, copied next to the built exe
' by Plc_connection.vbproj's own Content/CopyToOutputDirectory entry - the
' same "copy alongside the exe, load back by relative path" convention
' TIAProjectService.GetHostExecutablePath() already uses for
' TiaOpennessHost.exe. Every caller gets its own independent Image
' instance (fresh MemoryStream per call) so nothing shares - or has to
' remember to Dispose - one process-wide singleton Image.
Public Class AppLogoProvider

    Private Const RelativePath As String = "Resources\Images\AppLogo.jpeg"

    ' Nothing if the file is missing or fails to load - every caller (both
    ' LoginForm's brand badge and Form1's sidebar title) already has its
    ' own fallback for that case, so a missing asset never crashes the app.
    Public Shared Function TryLoad() As Image

        Try

            Dim fullPath As String = Path.Combine(AppContext.BaseDirectory, RelativePath)

            If Not File.Exists(fullPath) Then
                Return Nothing
            End If

            ' Image.FromStream copies the pixel data into memory and keeps
            ' no reference to the MemoryStream once loaded - unlike
            ' Image.FromFile(fullPath), which keeps the source file locked
            ' for the returned Image's entire lifetime.
            Using stream As New MemoryStream(File.ReadAllBytes(fullPath))
                Return Image.FromStream(stream)
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AppLogoProvider")
            Return Nothing

        End Try

    End Function

    ' Title bar / taskbar / Alt-Tab icon - Plc_connection.vbproj's own
    ' <ApplicationIcon> already embeds Resources\AppIcon.ico into the
    ' compiled exe's Win32 resources at build time (that alone is what
    ' Explorer/a pinned taskbar shortcut shows before the app is even
    ' running), but a running Form still shows WinForms' own default icon
    ' unless something sets Form.Icon explicitly - ExtractAssociatedIcon
    ' pulls the same already-embedded icon back out of the running exe, so
    ' there is no second file to keep in sync with AppIcon.ico.
    Public Shared Function TryLoadAppIcon() As Icon

        Try

            Return Icon.ExtractAssociatedIcon(Application.ExecutablePath)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AppLogoProvider")
            Return Nothing

        End Try

    End Function

End Class
