Imports System.IO

''' <summary>
''' Sprint 24.3: strongly-typed data model holding backup configuration settings.
''' Saved to / loaded from ApplicationSettingsRepository keys:
''' - Backup.Enabled
''' - Backup.Directory
''' - Backup.MaxBackupCount
''' - Backup.BackupOnExit
''' </summary>
Public Class BackupSettings

    Public Property Enabled As Boolean = True

    Public Property Directory As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups")

    Public Property MaxBackupCount As Integer = 10

    Public Property BackupOnExit As Boolean = True

End Class
