Imports System.IO
Imports System.Text.Json

Public Class SettingsService
    Public Function Load() As PLCSettings

        Dim filePath As String = "settings.json"

        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("settings.json bulunamadı.")
        End If

        Dim json As String = File.ReadAllText(filePath)

        Return JsonSerializer.Deserialize(Of PLCSettings)(json)

    End Function



End Class
