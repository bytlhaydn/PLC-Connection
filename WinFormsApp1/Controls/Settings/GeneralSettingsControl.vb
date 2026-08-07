Imports System.IO
Imports System.Reflection

' Sprint 23.1: the only functional Settings page this sprint - display
' only, "Do not allow editing yet." Every value shown here is read from a
' source that already exists elsewhere in the app (DatabaseManager.
' DatabasePath from Sprint 21.1, LogFileService.LogFolder from Sprint
' 20.4, My.Application.Info, the executing assembly) - nothing is
' recalculated or duplicated, and nothing here writes to any of those
' sources.
Public Class GeneralSettingsControl

    Public Sub New(databaseManager As DatabaseManager, logFileService As LogFileService)

        InitializeComponent()

        PopulateFields(databaseManager, logFileService)

    End Sub

    Private Sub PopulateFields(databaseManager As DatabaseManager, logFileService As LogFileService)

        Try

            lblAppNameValue.Text = My.Application.Info.ProductName
            lblAppVersionValue.Text = My.Application.Info.Version.ToString()
            lblBuildInfoValue.Text = BuildBuildInfo()

            lblDatabasePathValue.Text = If(databaseManager IsNot Nothing, databaseManager.DatabasePath, "N/A")
            lblLogFolderValue.Text = If(logFileService IsNot Nothing, logFileService.LogFolder, "N/A")

            ' SettingsService itself reads/writes the plain relative path
            ' "settings.json" (resolved against the current working
            ' directory) - GetFullPath mirrors that exact resolution rather
            ' than assuming it lives under Application.StartupPath, so this
            ' always matches what SettingsService would actually use.
            lblConfigFileValue.Text = Path.GetFullPath("settings.json")

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "GeneralSettingsControl")

        End Try

    End Sub

    Private Shared Function BuildBuildInfo() As String

        Dim assembly As Assembly = Assembly.GetExecutingAssembly()
        Dim buildDate As DateTime = File.GetLastWriteTime(assembly.Location)

#If DEBUG Then
        Dim configuration As String = "Debug"
#Else
        Dim configuration As String = "Release"
#End If

        Return $"{configuration} build, {buildDate:yyyy-MM-dd HH:mm}"

    End Function

End Class
