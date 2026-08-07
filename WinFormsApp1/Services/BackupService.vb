Imports System.IO
Imports Microsoft.Data.Sqlite

''' <summary>
''' Sprint 24.3: Centralized Backup Management Service.
''' Handles backup configuration persistence via ApplicationSettingsRepository,
''' manual backup execution, exit-triggered automatic backups, online SQLite
''' database backup, settings file copy, retention limit enforcement, and
''' backup history retrieval.
''' </summary>
Public Class BackupService

    Public Const KeyEnabled As String = "Backup.Enabled"
    Public Const KeyDirectory As String = "Backup.Directory"
    Public Const KeyMaxBackupCount As String = "Backup.MaxBackupCount"
    Public Const KeyBackupOnExit As String = "Backup.BackupOnExit"

    Private ReadOnly _applicationSettingsRepository As ApplicationSettingsRepository
    Private ReadOnly _databaseManager As DatabaseManager
    Private _currentSettings As BackupSettings

    Public Event SettingsChanged As EventHandler

    Public ReadOnly Property CurrentSettings As BackupSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Sub New(applicationSettingsRepository As ApplicationSettingsRepository, databaseManager As DatabaseManager)

        _applicationSettingsRepository = applicationSettingsRepository
        _databaseManager = databaseManager

        _currentSettings = LoadSettings()

    End Sub

    ''' <summary>
    ''' Loads backup settings from ApplicationSettingsRepository, falling back
    ''' to default BackupSettings values if keys are not present.
    ''' </summary>
    Public Function LoadSettings() As BackupSettings

        Dim settings As New BackupSettings()

        Dim enabledRaw As String = _applicationSettingsRepository.GetValue(KeyEnabled)
        If enabledRaw IsNot Nothing Then
            Dim enabledVal As Boolean
            If Boolean.TryParse(enabledRaw, enabledVal) Then
                settings.Enabled = enabledVal
            End If
        End If

        Dim dirRaw As String = _applicationSettingsRepository.GetValue(KeyDirectory)
        If Not String.IsNullOrWhiteSpace(dirRaw) Then
            settings.Directory = dirRaw.Trim()
        End If

        Dim maxRaw As String = _applicationSettingsRepository.GetValue(KeyMaxBackupCount)
        If maxRaw IsNot Nothing Then
            Dim maxVal As Integer
            If Integer.TryParse(maxRaw, maxVal) Then
                settings.MaxBackupCount = Math.Clamp(maxVal, 1, 100)
            End If
        End If

        Dim exitRaw As String = _applicationSettingsRepository.GetValue(KeyBackupOnExit)
        If exitRaw IsNot Nothing Then
            Dim exitVal As Boolean
            If Boolean.TryParse(exitRaw, exitVal) Then
                settings.BackupOnExit = exitVal
            End If
        End If

        Return settings

    End Function

    ''' <summary>
    ''' Validates backup settings without saving. Returns a list of error messages.
    ''' </summary>
    Public Function Validate(settings As BackupSettings) As List(Of String)

        Dim errors As New List(Of String)()

        If settings Is Nothing Then
            errors.Add("Backup settings cannot be empty.")
            Return errors
        End If

        If String.IsNullOrWhiteSpace(settings.Directory) Then
            errors.Add("Backup directory path cannot be empty.")
        Else
            Try
                Dim fullPath As String = Path.GetFullPath(settings.Directory)
            Catch ex As Exception
                errors.Add($"Invalid backup directory path: {ex.Message}")
            End Try
        End If

        If settings.MaxBackupCount < 1 OrElse settings.MaxBackupCount > 100 Then
            errors.Add("Maximum backup count must be between 1 and 100.")
        End If

        Return errors

    End Function

    ''' <summary>
    ''' Validates and saves backup settings to ApplicationSettingsRepository.
    ''' </summary>
    Public Function Save(settings As BackupSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)
        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try
            _applicationSettingsRepository.SetValue(KeyEnabled, settings.Enabled.ToString())
            _applicationSettingsRepository.SetValue(KeyDirectory, settings.Directory)
            _applicationSettingsRepository.SetValue(KeyMaxBackupCount, settings.MaxBackupCount.ToString())
            _applicationSettingsRepository.SetValue(KeyBackupOnExit, settings.BackupOnExit.ToString())

            _currentSettings = settings

            If Not Directory.Exists(settings.Directory) Then
                Directory.CreateDirectory(settings.Directory)
            End If

            EnforceBackupLimit()

            RaiseEvent SettingsChanged(Me, EventArgs.Empty)
            LoggingService.Instance.LogInfo("Backup settings saved successfully.", "BackupService")

            Return (True, New List(Of String)())

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
            Return (False, New List(Of String) From {$"Failed to save backup settings: {ex.Message}"})
        End Try

    End Function

    ''' <summary>
    ''' Performs an application backup (database + settings) into a timestamped directory.
    ''' Never throws exceptions; returns success status and details.
    ''' </summary>
    Public Function PerformBackup(Optional reason As String = "Manual") As (Success As Boolean, BackupPath As String, ErrorMessage As String)

        Try
            Dim baseDir As String = _currentSettings.Directory
            If String.IsNullOrWhiteSpace(baseDir) Then
                baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups")
            End If

            If Not Directory.Exists(baseDir) Then
                Directory.CreateDirectory(baseDir)
            End If

            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim folderName As String = $"Backup_{timestamp}"
            Dim targetFolder As String = Path.Combine(baseDir, folderName)

            If Directory.Exists(targetFolder) Then
                folderName = $"Backup_{timestamp}_{DateTime.Now.Millisecond}"
                targetFolder = Path.Combine(baseDir, folderName)
            End If

            Directory.CreateDirectory(targetFolder)

            ' 1. SQLite Database Backup (Online VACUUM INTO for minimum lock time)
            Dim dbSuccess As Boolean = BackupDatabase(targetFolder)

            ' 2. Settings File Backup
            BackupSettingsFile(targetFolder)

            ' 3. Enforce retention limit
            EnforceBackupLimit()

            LoggingService.Instance.LogInfo($"Backup created successfully ({reason}): {targetFolder}", "BackupService")
            Return (True, targetFolder, String.Empty)

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
            Return (False, String.Empty, ex.Message)
        End Try

    End Function

    ''' <summary>
    ''' Executes automatic backup on application exit if Enabled and BackupOnExit are set.
    ''' Safe call that never interrupts exit flow.
    ''' </summary>
    Public Sub PerformBackupOnExit()

        If _currentSettings IsNot Nothing AndAlso _currentSettings.Enabled AndAlso _currentSettings.BackupOnExit Then
            PerformBackup("ApplicationExit")
        End If

    End Sub

    ''' <summary>
    ''' Retrieves the list of existing backups from the configured backup directory.
    ''' </summary>
    Public Function GetBackupHistory() As List(Of BackupItem)

        Dim history As New List(Of BackupItem)()

        Try
            Dim baseDir As String = _currentSettings.Directory
            If Not Directory.Exists(baseDir) Then
                Return history
            End If

            Dim dirs = Directory.GetDirectories(baseDir, "Backup_*")
            For Each d In dirs
                Dim dirInfo As New DirectoryInfo(d)
                Dim files = dirInfo.GetFiles("*.*", SearchOption.AllDirectories)
                Dim totalBytes As Long = 0
                For Each f In files
                    totalBytes += f.Length
                Next

                history.Add(New BackupItem With {
                    .Name = dirInfo.Name,
                    .Path = dirInfo.FullName,
                    .CreatedDate = dirInfo.CreationTime,
                    .SizeBytes = totalBytes
                })
            Next

            ' Return newest first
            Return history.OrderByDescending(Function(x) x.CreatedDate).ToList()

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
            Return history
        End Try

    End Function

    ''' <summary>
    ''' Deletes the oldest backups when count exceeds MaxBackupCount.
    ''' </summary>
    Public Sub EnforceBackupLimit()

        Try
            Dim history = GetBackupHistory()
            Dim maxCount As Integer = Math.Max(1, _currentSettings.MaxBackupCount)

            If history.Count > maxCount Then
                Dim toDelete = history.Skip(maxCount).ToList()
                For Each item In toDelete
                    If Directory.Exists(item.Path) Then
                        Directory.Delete(item.Path, recursive:=True)
                        LoggingService.Instance.LogInfo($"Pruned old backup: {item.Name}", "BackupService")
                    End If
                Next
            End If

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
        End Try

    End Sub

    Private Function BackupDatabase(targetFolder As String) As Boolean

        Dim targetDbPath As String = Path.Combine(targetFolder, "plc_data.db")

        Try
            ' Non-blocking SQLite online backup using VACUUM INTO
            Using conn As SqliteConnection = _databaseManager.CreateConnection()
                Using cmd As SqliteCommand = conn.CreateCommand()
                    cmd.CommandText = "VACUUM INTO $targetPath;"
                    cmd.Parameters.AddWithValue("$targetPath", targetDbPath)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True

        Catch ex As Exception
            ' Fallback to file copy if SQLite VACUUM INTO is not supported or fails
            Try
                Dim sourceDb As String = _databaseManager.DatabasePath
                If File.Exists(sourceDb) Then
                    File.Copy(sourceDb, targetDbPath, overwrite:=True)
                    Return True
                End If
            Catch copyEx As Exception
                LoggingService.Instance.LogException(copyEx, "BackupService")
            End Try

            Return False
        End Try

    End Function

    Private Sub BackupSettingsFile(targetFolder As String)

        Try
            Dim baseAppDir As String = AppDomain.CurrentDomain.BaseDirectory

            ' Check settings.json
            Dim settingsFile As String = Path.Combine(baseAppDir, "settings.json")
            If File.Exists(settingsFile) Then
                File.Copy(settingsFile, Path.Combine(targetFolder, "settings.json"), overwrite:=True)
            End If

            ' Check appsettings.json
            Dim appSettingsFile As String = Path.Combine(baseAppDir, "appsettings.json")
            If File.Exists(appSettingsFile) Then
                File.Copy(appSettingsFile, Path.Combine(targetFolder, "appsettings.json"), overwrite:=True)
            End If

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
        End Try

    End Sub

    ''' <summary>
    ''' Validates a backup folder before attempting a restore.
    ''' Checks folder existence, SQLite database existence, non-zero file size,
    ''' and SQLite header magic bytes ("SQLite format 3").
    ''' Returns (IsValid, ErrorMessage).
    ''' </summary>
    Public Function ValidateBackupFolder(backupFolderPath As String) As (IsValid As Boolean, ErrorMessage As String)

        If String.IsNullOrWhiteSpace(backupFolderPath) OrElse Not Directory.Exists(backupFolderPath) Then
            Return (False, "Backup directory does not exist.")
        End If

        Dim dbPath As String = Path.Combine(backupFolderPath, "plc_data.db")
        If Not File.Exists(dbPath) Then
            Dim altDbPath As String = Path.Combine(backupFolderPath, "plc_monitor.db")
            If File.Exists(altDbPath) Then
                dbPath = altDbPath
            Else
                Return (False, "Backup does not contain a database file (plc_data.db).")
            End If
        End If

        Dim fileInfo As New FileInfo(dbPath)
        If fileInfo.Length < 100 Then
            Return (False, "Backup database file is empty or corrupted.")
        End If

        Try
            ' Check SQLite header magic bytes: "SQLite format 3" (16 bytes)
            Using fs As New FileStream(dbPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Dim header(15) As Byte
                Dim bytesRead As Integer = fs.Read(header, 0, 16)
                If bytesRead < 16 Then
                    Return (False, "Backup database header is invalid.")
                End If
                Dim headerStr As String = System.Text.Encoding.ASCII.GetString(header)
                If Not headerStr.StartsWith("SQLite format 3") Then
                    Return (False, "Database file is not a valid SQLite database.")
                End If
            End Using

            Return (True, String.Empty)

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
            Return (False, $"Backup validation error: {ex.Message}")
        End Try

    End Function

    ''' <summary>
    ''' Restores application database and settings from a validated backup folder.
    ''' Never overwrites files if validation fails.
    ''' </summary>
    Public Function PerformRestore(backupFolderPath As String, stopRuntimeAction As Action) As (Success As Boolean, ErrorMessage As String)

        ' 1. Validate backup folder first. NEVER overwrite if invalid.
        Dim valResult = ValidateBackupFolder(backupFolderPath)
        If Not valResult.IsValid Then
            Return (False, valResult.ErrorMessage)
        End If

        Try
            LoggingService.Instance.LogInfo($"Initiating restore from: {backupFolderPath}", "BackupService")

            ' 2. Safely stop active runtime services (PLC polling, background workers)
            If stopRuntimeAction IsNot Nothing Then
                Try
                    stopRuntimeAction.Invoke()
                Catch stopEx As Exception
                    LoggingService.Instance.LogException(stopEx, "BackupService")
                End Try
            End If

            ' Release SQLite connection pools to unlock database file
            SqliteConnection.ClearAllPools()
            GC.Collect()
            GC.WaitForPendingFinalizers()

            ' 3. Restore Database
            Dim sourceDbPath As String = Path.Combine(backupFolderPath, "plc_data.db")
            If Not File.Exists(sourceDbPath) Then
                sourceDbPath = Path.Combine(backupFolderPath, "plc_monitor.db")
            End If

            Dim activeDbPath As String = _databaseManager.DatabasePath
            Dim activeDbFolder As String = Path.GetDirectoryName(activeDbPath)
            If Not Directory.Exists(activeDbFolder) Then
                Directory.CreateDirectory(activeDbFolder)
            End If

            File.Copy(sourceDbPath, activeDbPath, overwrite:=True)

            ' 4. Restore Settings Files if present
            Dim baseAppDir As String = AppDomain.CurrentDomain.BaseDirectory

            Dim backupSettingsJson As String = Path.Combine(backupFolderPath, "settings.json")
            If File.Exists(backupSettingsJson) Then
                File.Copy(backupSettingsJson, Path.Combine(baseAppDir, "settings.json"), overwrite:=True)
            End If

            Dim backupAppSettingsJson As String = Path.Combine(backupFolderPath, "appsettings.json")
            If File.Exists(backupAppSettingsJson) Then
                File.Copy(backupAppSettingsJson, Path.Combine(baseAppDir, "appsettings.json"), overwrite:=True)
            End If

            LoggingService.Instance.LogInfo($"Restore completed successfully from: {backupFolderPath}", "BackupService")
            Return (True, String.Empty)

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "BackupService")
            Return (False, $"Restore failed: {ex.Message}")
        End Try

    End Function

End Class
