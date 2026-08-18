Imports System.IO
Imports System.Linq
Imports System.Text

' Sprint 23.4: FileLoggingEnabled/MinimumLevel/MaxLogFileSizeMB/
' MaxLogFiles/AutoFlush are plain mutable properties on this existing
' singleton, pushed into by LoggingSettingsService (via Form1) at startup
' and again on every SettingsChanged - "update LoggingService immediately,
' do not recreate it" is satisfied structurally, since Instance is never
' replaced, only configured. Defaults (log everything, file logging on,
' 20MB/10 files, auto-flush on) exactly preserve this class's pre-Sprint
' 23.4 behavior for any code path that runs before LoggingSettingsService
' has loaded (or if it never does).
'
' Level filtering and FileLoggingEnabled only ever gate WriteToFile - the
' LogGenerated event (which drives the live Log Viewer and the Sprint
' 21.3 SQLite Log History pipeline, both explicitly out of scope this
' sprint) always still fires for every entry, unfiltered. This sprint is
' about the log FILE specifically, not the live event stream.
Public Class LoggingService
    Public Shared ReadOnly Instance As New LoggingService()
    Private Sub New()

    End Sub
    Public Event LogGenerated(entry As LogEntry)

    Private ReadOnly _fileWriteLock As New Object()

    Public Property FileLoggingEnabled As Boolean = True

    Public Property MinimumLevel As LogLevel = LogLevel.Trace

    Public Property MaxLogFileSizeMB As Integer = 20

    Public Property MaxLogFiles As Integer = 10

    ' True: forces an OS-level fsync after every write (stronger
    ' durability, the default). False: a normal buffered write, left to
    ' the OS's own write-behind cache - faster, and only at risk of losing
    ' the very last few lines in a true crash/power-loss scenario.
    Public Property AutoFlush As Boolean = True

    Private Sub WriteLog(level As LogLevel, message As String, source As String)

        Dim log As New LogEntry With {
    .Time = DateTime.Now,
    .Severity = level,
    .Source = source,
    .Message = message,
    .ThreadId = Environment.CurrentManagedThreadId
}
        If CInt(level) >= CInt(MinimumLevel) Then
            WriteToFile(log)
        End If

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

        If Not FileLoggingEnabled Then
            Return
        End If

        Try

            SyncLock _fileWriteLock

                Dim logFolder As String =
                    Path.Combine(Application.StartupPath, "Logs")

                If Not Directory.Exists(logFolder) Then
                    Directory.CreateDirectory(logFolder)
                End If

                Dim resolved = ResolveActiveLogFilePath(logFolder)

                Dim line As String =
                    $"{log.Time:yyyy-MM-dd HH:mm:ss.fff} [{log.Severity}] ({log.Source}) {log.Message}"

                WriteLineToFile(resolved.FilePath, line)

                ' Retention is enforced only right after a rotation ("apply
                ' the limit during the next rotation cycle"), and only
                ' after the new file has actually been written - so the
                ' count EnforceRetention sees is the true, final file count
                ' for this write, not one short of it. Checking before the
                ' write left the count exactly one over the limit each
                ' time, which never self-corrected.
                If resolved.Rotated Then
                    EnforceRetention(logFolder)
                End If

            End SyncLock

        Catch



        End Try

    End Sub

    ' Which sequence file today's log is currently on, and its resolved
    ' path - tracked as in-memory state, deliberately never re-derived by
    ' scanning which files currently exist on disk. Re-deriving "are we
    ' rotated" from File.Exists() checks breaks the moment retention
    ' deletes the plain "{date}.log" file (which happens naturally once
    ' enough rotations have occurred): the next call would see it missing,
    ' wrongly conclude "no rotation needed yet," and silently recreate a
    ' fresh {date}.log - undoing the rotation instead of continuing it.
    ' Tracking our own decision in memory instead means retention deleting
    ' old files on disk can never confuse which file is currently active.
    Private _activeLogDate As Date?
    Private _activeLogSequence As Integer = 1
    Private _activeLogFilePath As String

    ' Returns today's active log file path. If the current one has reached
    ' MaxLogFileSizeMB, rolls over to the next sequentially-numbered file
    ' for today ("2026-08-05.log" -> "2026-08-05_2.log" -> ...); Rotated
    ' tells the caller whether that happened, so retention is only ever
    ' considered at that exact moment. A new calendar day always resets
    ' back to sequence 1, matching the plain one-file-per-day convention
    ' whenever no size-based rotation is needed.
    Private Function ResolveActiveLogFilePath(logFolder As String) As (FilePath As String, Rotated As Boolean)

        Dim today As Date = Date.Today

        If _activeLogDate Is Nothing OrElse _activeLogDate.Value <> today Then

            _activeLogDate = today
            _activeLogSequence = 1
            _activeLogFilePath = BuildLogFilePath(logFolder, today, _activeLogSequence)

            Return (_activeLogFilePath, False)

        End If

        If File.Exists(_activeLogFilePath) AndAlso ExceedsMaxSize(_activeLogFilePath) Then

            _activeLogSequence += 1
            _activeLogFilePath = BuildLogFilePath(logFolder, today, _activeLogSequence)

            Return (_activeLogFilePath, True)

        End If

        Return (_activeLogFilePath, False)

    End Function

    Private Shared Function BuildLogFilePath(logFolder As String, forDate As Date, sequence As Integer) As String

        Dim baseName As String = $"{forDate:yyyy-MM-dd}"
        Dim fileName As String = If(sequence <= 1, $"{baseName}.log", $"{baseName}_{sequence}.log")

        Return Path.Combine(logFolder, fileName)

    End Function

    Private Function ExceedsMaxSize(filePath As String) As Boolean

        Dim info As New FileInfo(filePath)
        Return info.Length >= CLng(MaxLogFileSizeMB) * 1024L * 1024L

    End Function

    ' Keeps only the newest MaxLogFiles files (by last-write time), never
    ' called outside of ResolveActiveLogFilePath's own rotation moment.
    Private Sub EnforceRetention(logFolder As String)

        Try

            Dim logFiles As List(Of FileInfo) =
                New DirectoryInfo(logFolder).
                GetFiles("*.log").
                OrderByDescending(Function(f) f.LastWriteTimeUtc).
                ToList()

            For i As Integer = MaxLogFiles To logFiles.Count - 1
                logFiles(i).Delete()
            Next

        Catch



        End Try

    End Sub

    Private Sub WriteLineToFile(filePath As String, line As String)

        Using stream As New FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read)
            Using writer As New StreamWriter(stream, Encoding.UTF8)

                writer.WriteLine(line)
                writer.Flush()

                If AutoFlush Then
                    stream.Flush(flushToDisk:=True)
                End If

            End Using
        End Using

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
        sb.AppendLine($"Type        : {ex.GetType().FullName}")
        sb.AppendLine($"Message     : {ex.Message}")
        sb.AppendLine($"Source      : {ex.Source}")
        sb.AppendLine($"Target      : {ex.TargetSite}")
        sb.AppendLine($"Stack Trace :")
        sb.AppendLine(ex.StackTrace)

        ' A wrapper exception's own Message/StackTrace (e.g. VB's Application
        ' Framework wrapping whatever New Form1() actually threw) can hide the
        ' real cause entirely - confirmed against a real report where every
        ' logged entry stopped at "Create__Instance__[T]" with no trace of
        ' anything inside Form1's own constructor. Walking InnerException
        ' recursively is the only way this method can ever show the actual
        ' root exception instead of just its outermost wrapper.
        Dim inner As Exception = ex.InnerException
        Dim depth As Integer = 1

        While inner IsNot Nothing

            sb.AppendLine($"---------- INNER EXCEPTION ({depth}) ----------")
            sb.AppendLine($"Type        : {inner.GetType().FullName}")
            sb.AppendLine($"Message     : {inner.Message}")
            sb.AppendLine($"Source      : {inner.Source}")
            sb.AppendLine($"Target      : {inner.TargetSite}")
            sb.AppendLine($"Stack Trace :")
            sb.AppendLine(inner.StackTrace)

            inner = inner.InnerException
            depth += 1

        End While

        sb.AppendLine("================================")

        LogError(sb.ToString(), source)

    End Sub

End Class
