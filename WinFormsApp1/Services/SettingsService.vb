Imports System.IO
Imports System.Text.Json

Public Class SettingsService
    Public Function Load() As PLCSettings

        Dim filePath As String = "settings.json"

        If Not File.Exists(filePath) Then

            Dim defaultSettings As New PLCSettings With {
            .IpAddress = "192.168.1.10",
            .Rack = 0,
            .Slot = 1,
            .CpuType = "S71200",
            .PollingInterval = 1000
        }

            Save(defaultSettings)

            Return defaultSettings

        End If

        Dim json As String = File.ReadAllText(filePath)

        Return JsonSerializer.Deserialize(Of PLCSettings)(json)

    End Function

    Public Sub Save(settings As PLCSettings)

        Dim json As String = JsonSerializer.Serialize(
            settings,
            New JsonSerializerOptions With {
                .WriteIndented = True
            })

        File.WriteAllText("settings.json", json)

    End Sub



End Class
