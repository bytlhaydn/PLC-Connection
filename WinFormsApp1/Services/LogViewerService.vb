' Sprint 20.1: manages Log Viewer presentation state only - subscribes to
' LoggingService.LogGenerated (the exact event LoggingService already
' raises on every LogInfo/LogWarning/LogError/LogDebug/LogException call)
' and never itself writes a log file or constructs a LogEntry from
' scratch. "LoggingService remains the only source of log messages" - this
' class only ever reacts to what it's given.
'
' Pause()/Resume() implement "LoggingService continues recording logs"
' literally: AppendLog() always appends to the full backing _logs list
' regardless of pause state (so GetLogs() - and a future Sprint 20.2
' filter - never lose a single entry), and only the *notification* to the
' UI is withheld while paused, queued in _pausedQueue, and flushed as one
' batch via LogsFlushed when Resume() runs.
Public Class LogViewerService

    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _logs As New List(Of LogEntry)
    Private ReadOnly _pausedQueue As New List(Of LogEntry)

    Private _isPaused As Boolean = False

    ' Raised once per new log while not paused - LogViewerControl appends
    ' exactly one grid row in response, never reloading the whole grid.
    Public Event LogAppended(entry As LogEntry)

    ' Raised once on Resume(), carrying every log that arrived while
    ' paused - "When Resume is pressed, all queued logs appear
    ' immediately," as a single batch rather than one event per queued
    ' entry.
    Public Event LogsFlushed(entries As IReadOnlyList(Of LogEntry))

    Public Sub New(loggingService As LoggingService)

        _loggingService = loggingService

        AddHandler _loggingService.LogGenerated, AddressOf LoggingService_LogGenerated

    End Sub

    Public ReadOnly Property IsPaused As Boolean
        Get
            Return _isPaused
        End Get
    End Property

    Private Sub LoggingService_LogGenerated(entry As LogEntry)

        AppendLog(entry)

    End Sub

    ' The one place a LogEntry is ever added to this service's own state -
    ' called both by the live LogGenerated subscription above and directly
    ' available to any other caller that already has a LogEntry in hand.
    ' "Null log" is skipped rather than crashing or queuing a placeholder.
    Public Sub AppendLog(entry As LogEntry)

        Try

            If entry Is Nothing Then
                Return
            End If

            _logs.Add(entry)

            If _isPaused Then

                _pausedQueue.Add(entry)
                Return

            End If

            RaiseEvent LogAppended(entry)

        Catch ex As Exception

            ' Deliberately not routed through LoggingService here - this
            ' handler runs *inside* LoggingService's own LogGenerated
            ' event, so logging the failure would immediately re-enter
            ' this same method. "UI update failure" downstream (in
            ' LogViewerControl) is still caught and logged safely there.

        End Try

    End Sub

    ' Every log this service has ever received, oldest first ("Newest
    ' Last" chronological order) - the one-time seed LogViewerControl reads
    ' from at construction; every log afterward arrives incrementally via
    ' LogAppended/LogsFlushed instead of a second call to this method.
    Public Function GetLogs() As IReadOnlyList(Of LogEntry)

        Return _logs.AsReadOnly()

    End Function

    ' Removes only this viewer's own displayed/queued state - never calls
    ' anything on LoggingService, so log files and any other LogGenerated
    ' subscriber (e.g. the existing Logs page) are completely unaffected -
    ' "Never delete logs from LoggingService."
    Public Sub ClearViewer()

        Try

            _logs.Clear()
            _pausedQueue.Clear()

            LoggingService.Instance.LogInfo("Viewer cleared.", "LogViewerService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Viewer clear failed: {ex.Message}", "LogViewerService")

        End Try

    End Sub

    ' "Pause temporarily stops UI updates. LoggingService continues
    ' recording logs." - only ever flips _isPaused; AppendLog() above is
    ' what actually withholds the LogAppended notification once this is
    ' True.
    Public Sub Pause()

        Try

            If _isPaused Then
                Return
            End If

            _isPaused = True

            LoggingService.Instance.LogInfo("Viewer paused.", "LogViewerService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Viewer pause failed: {ex.Message}", "LogViewerService")

        End Try

    End Sub

    Public Sub [Resume]()

        Try

            If Not _isPaused Then
                Return
            End If

            _isPaused = False

            Dim queued As New List(Of LogEntry)(_pausedQueue)
            _pausedQueue.Clear()

            LoggingService.Instance.LogInfo("Viewer resumed.", "LogViewerService")

            If queued.Count > 0 Then
                RaiseEvent LogsFlushed(queued.AsReadOnly())
            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Viewer resume failed: {ex.Message}", "LogViewerService")

        End Try

    End Sub

End Class
