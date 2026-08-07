Imports System.IO

' Sprint 20.4: manages persistent daily log file *metadata* only - it never
' writes log content to disk itself. LoggingService.WriteToFile() (private,
' unmodified - LoggingService is in this sprint's own DO NOT MODIFY list)
' already persists every log to Logs\{yyyy-MM-dd}.log on every LogInfo/
' LogWarning/LogError/LogDebug/LogException call: same dedicated Logs
' folder, same daily-rotation-by-filename pattern (recomputed fresh on
' every write, so a new calendar day naturally means a new file with no
' "close the old handle" step needed), same append mode via
' File.AppendAllText (opens, writes, and closes in one call - no lingering
' handle). If LogFileService also wrote that same content to that same
' file, every line would appear twice.
'
' So this class only ever *observes* LoggingService.LogGenerated (the same
' event LogViewerService/LogFilterService/every other consumer already
' subscribes to) to track which day is "current," how many entries have
' been seen today, and to expose file-system-backed queries
' (GetDailyLogFiles()/GetCurrentLogFile()) - "No additional logging
' pipeline." The one piece of actual file I/O this class performs is
' CreateNewLogFile()'s File.Create() "touch" (so today's file reliably
' exists even before LoggingService's first write of the day), immediately
' disposed - never a lingering handle.
Public Class LogFileService

    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _logFolder As String

    Private _currentDate As DateTime
    Private _entryCount As Integer = 0
    Private _isInitialized As Boolean = False

    ' Raised only when the tracked day actually changes - lets
    ' LogViewerControl refresh its "Current Log File" display live, without
    ' polling or a Timer.
    Public Event DailyLogSwitched(fileInfo As LogFileInfo)

    Public Sub New(loggingService As LoggingService)

        _loggingService = loggingService
        _logFolder = Path.Combine(Application.StartupPath, "Logs")

        AddHandler _loggingService.LogGenerated, AddressOf LoggingService_LogGenerated

    End Sub

    Public ReadOnly Property LogFolder As String
        Get
            Return _logFolder
        End Get
    End Property

    Private Sub LoggingService_LogGenerated(entry As LogEntry)

        WriteLog(entry)

    End Sub

    ' "During application startup, initialize LogFileService. Create
    ' today's log file if necessary." Called once, explicitly, from Form1 -
    ' idempotent, so an accidental second call is a safe no-op.
    Public Sub Initialize()

        Try

            If _isInitialized Then
                Return
            End If

            EnsureLogDirectoryExists()

            _currentDate = DateTime.Today

            CreateNewLogFile()

            ' A one-time read, only at startup - accounts for entries a
            ' previous session already wrote to today's file (the app was
            ' closed and reopened the same day), so EntryCount stays
            ' accurate without ever re-reading the file on every write
            ' afterward.
            _entryCount = CountLines(GetLogFilePath(_currentDate))

            _isInitialized = True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log Viewer file service initialization failed: {ex.Message}", "LogFileService")

        End Try

    End Sub

    ' The one method every observed LogEntry passes through - detects a day
    ' switch (comparing the entry's own timestamp, not just DateTime.Now,
    ' so this stays correct even for a log generated right at midnight) and
    ' otherwise only increments an in-memory counter. O(1) in the common
    ' case - never touches disk itself except on the rare (at most
    ' once-per-day) switch.
    Public Sub WriteLog(entry As LogEntry)

        Try

            If entry Is Nothing OrElse Not _isInitialized Then
                Return
            End If

            If entry.Time.Date <> _currentDate Then

                ' Update the tracked date *before* logging the switch
                ' itself - the LogInfo() call below re-enters this same
                ' WriteLog() method (via LogGenerated), and it must see
                ' the already-updated _currentDate so that re-entrant call
                ' does not detect a second "switch."
                _currentDate = entry.Time.Date

                CreateNewLogFile()
                _entryCount = 0

                LoggingService.Instance.LogInfo($"Daily log switched: {GetLogFileName(_currentDate)}.", "LogFileService")

                RaiseEvent DailyLogSwitched(GetCurrentLogFile())

            End If

            _entryCount += 1

        Catch ex As Exception

            ' Deliberately not routed through LoggingService here - this
            ' runs inside LoggingService's own LogGenerated event, so a
            ' persistent failure here would otherwise re-trigger itself on
            ' every subsequent log. "Never crash" / "Continue running even
            ' if file writing fails" - LoggingService's own writing
            ' (unaffected by anything in this class) keeps working
            ' regardless.

        End Try

    End Sub

    ' Every *.log file currently in the Logs folder, read fresh from the
    ' file system - never a cached list that could go stale.
    Public Function GetDailyLogFiles() As IReadOnlyList(Of LogFileInfo)

        Try

            If Not Directory.Exists(_logFolder) Then
                Return New List(Of LogFileInfo)().AsReadOnly()
            End If

            Dim result As New List(Of LogFileInfo)

            For Each filePath As String In Directory.GetFiles(_logFolder, "*.log")

                Dim info As New FileInfo(filePath)

                result.Add(New LogFileInfo With {
                    .FileName = info.Name,
                    .FilePath = info.FullName,
                    .CreatedDate = ParseDateFromFileName(info.Name, info.CreationTime),
                    .Size = info.Length,
                    .EntryCount = If(String.Equals(info.Name, GetLogFileName(_currentDate), StringComparison.OrdinalIgnoreCase),
                                      _entryCount,
                                      CountLines(filePath))
                })

            Next

            Return result.AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Daily log file list failed: {ex.Message}", "LogFileService")
            Return New List(Of LogFileInfo)().AsReadOnly()

        End Try

    End Function

    ' Today's file specifically - the in-memory _entryCount (kept accurate
    ' by WriteLog()) is used directly rather than re-reading the file, so
    ' this stays cheap even at 100,000+ entries for the day.
    Public Function GetCurrentLogFile() As LogFileInfo

        Try

            Dim path As String = GetLogFilePath(_currentDate)
            Dim info As New FileInfo(path)

            Return New LogFileInfo With {
                .FileName = GetLogFileName(_currentDate),
                .FilePath = path,
                .CreatedDate = _currentDate,
                .Size = If(info.Exists, info.Length, 0),
                .EntryCount = _entryCount
            }

        Catch ex As Exception

            LoggingService.Instance.LogError($"Current log file lookup failed: {ex.Message}", "LogFileService")

            Return New LogFileInfo With {
                .FileName = GetLogFileName(_currentDate),
                .CreatedDate = _currentDate
            }

        End Try

    End Function

    ' Ensures today's file exists ("Append Mode: never overwrite an
    ' existing log file") - a no-op if it's already there. File.Create()
    ' is immediately closed via Using, so this never holds the file open
    ' any longer than the single create call itself - "Immediately release
    ' file handles after writing. Prevent file locking." Returns True only
    ' when a new file was actually created, so callers can log "Daily log
    ' file created" exactly once per file rather than on every check.
    Public Function CreateNewLogFile() As Boolean

        Try

            Dim path As String = GetLogFilePath(_currentDate)

            If File.Exists(path) Then
                Return False
            End If

            Using stream As FileStream = File.Create(path)
            End Using

            LoggingService.Instance.LogInfo($"Daily log file created: {GetLogFileName(_currentDate)}.", "LogFileService")

            Return True

        Catch ex As Exception

            ' "Directory creation failed / File access denied / Disk full /
            ' Invalid file path" - never crash. LoggingService's own
            ' writing continues regardless of whether this "touch" ever
            ' succeeds (AppendAllText creates the file itself if missing).
            LoggingService.Instance.LogError($"Daily log file creation failed: {ex.Message}", "LogFileService")
            Return False

        End Try

    End Function

    Private Sub EnsureLogDirectoryExists()

        Try

            If Not Directory.Exists(_logFolder) Then
                Directory.CreateDirectory(_logFolder)
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Log directory creation failed: {ex.Message}", "LogFileService")

        End Try

    End Sub

    Private Function GetLogFilePath(logDate As DateTime) As String

        Return Path.Combine(_logFolder, GetLogFileName(logDate))

    End Function

    Private Function GetLogFileName(logDate As DateTime) As String

        Return $"{logDate:yyyy-MM-dd}.log"

    End Function

    ' "2026-08-04.log" -> 2026-08-04. Falls back to the file's own
    ' CreationTime for any file that doesn't follow this naming pattern
    ' (never crashes on an unexpected file in the Logs folder).
    Private Function ParseDateFromFileName(fileName As String, fallback As DateTime) As DateTime

        Dim datePart As String = Path.GetFileNameWithoutExtension(fileName)
        Dim parsed As DateTime

        If DateTime.TryParseExact(datePart, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, parsed) Then
            Return parsed
        End If

        Return fallback

    End Function

    ' Only ever called for a historical (not-today) file - never on the
    ' per-write hot path, and only when GetDailyLogFiles() is explicitly
    ' requested by the UI, not on any timer or per-entry call.
    Private Function CountLines(path As String) As Integer

        Try

            If Not File.Exists(path) Then
                Return 0
            End If

            Dim count As Integer = 0

            For Each line As String In File.ReadLines(path)
                count += 1
            Next

            Return count

        Catch ex As Exception

            Return 0

        End Try

    End Function

End Class
