Imports System.Diagnostics
Imports System.Linq

' Sprint 3.5 - Live Polling Engine: the one polling loop PLC Monitor's grid
' and Current Value now refresh from automatically, instead of only on a
' user's Read click. Reuses ReadEngine.ReadManyAsync for the actual reads -
' this class owns none of the read/validation logic itself, only the timer,
' the overlap guard, and the start/stop lifecycle.
'
' Sprint 3.5A - Polling Architecture Refinement: PLCMonitorControl no longer
' owns any of the following - they all moved in here instead.
'   Issue 1: the runtime value cache (_lastValues below - PLCMonitorControl's
'   old _lastReadValues dictionary is gone; RecordValue/TryGetLastValue are
'   its replacement, used by this page's own manual Read/Bulk Read/
'   Write-confirm paths, which are not part of polling and still need
'   somewhere to store/look up "the last known value of tag X" for
'   rendering).
'   Issue 2: the start/stop lifecycle decision - PLCMonitorControl no longer
'   calls Start()/Stop() (removed entirely) or computes its own "should I be
'   polling right now" condition; it only reports state changes through the
'   five NotifyXxx methods below, and ApplyContext is the one place that
'   decides what that means for the Timer.
'   Issue 3: change detection - DetectChanges below is the only place a poll
'   cycle's values are compared against the previous cycle; PollingCycleCompleted
'   now carries only the tags that actually changed.
'
' Deliberately holds no PLCService of its own - every NotifyXxx call takes
' the PLCService to poll through as a parameter, the same per-call
' resolution WriteEngine/ReadEngine already use, so this works unmodified
' for a single-PLC app today and a multi-PLC one tomorrow. Likewise takes a
' tagsProvider delegate rather than a fixed tag list, so it always reads
' whichever tags PLCMonitorControl currently has bound (e.g. after a Data
' Block switch) without needing to be told to restart.
'
' A System.Windows.Forms.Timer is used deliberately (not System.Threading.
' Timer/a Task.Delay loop) - its Tick always fires on the UI thread that
' created it, so PollingCycleCompleted can be raised straight into
' PLCMonitorControl's grid/label updates with no manual Invoke marshaling,
' the same reasoning that already governs this app's other UI timers.
Public Class PLCMonitorPollingService

    Public Const DefaultIntervalMs As Integer = 1000
    Public Const MinIntervalMs As Integer = 250
    Public Const MaxIntervalMs As Integer = 10000

    Public Event PollingStarted()
    Public Event PollingStopped()

    ' Sprint 3.5A, Issue 3: changedResults is only the tags whose value
    ' differs from this service's own previous snapshot (DetectChanges).
    ' tagsReadCount/failedReadCount are separate whole-cycle totals (still
    ' computed here, from the full ReadManyAsync result, before filtering)
    ' so status displays like "Tags Read"/"Failed Reads" keep the same
    ' meaning they had when the event carried every result.
    Public Event PollingCycleCompleted(changedResults As List(Of ReadResult), tagsReadCount As Integer, failedReadCount As Integer, durationMs As Long)

    Public Event PollingError(ex As Exception)

    Private _timer As System.Windows.Forms.Timer
    Private _plcService As PLCService
    Private _tagsProvider As Func(Of List(Of Tag))
    Private ReadOnly _readEngine As ReadEngine
    Private _cts As System.Threading.CancellationTokenSource

    ' Overlap guard - a Tick that lands while the previous cycle's
    ' ReadManyAsync is still awaiting is simply ignored, rather than
    ' starting a second concurrent read over the same PLC connection.
    Private _cycleInProgress As Boolean = False

    Private _pollIntervalMs As Integer = DefaultIntervalMs

    ' Diagnostic breadcrumb for "N failed" in the status bar: ReadEngine
    ' computes a real ErrorMessage per failed tag (address parsing rejected,
    ' PLC returned "address does not exist", datatype unsupported, not
    ' connected, ...), but until now nothing ever looked at it - Issue 3's
    ' PollingCycleCompleted only ever carried a bare failedReadCount, so the
    ' actual reasons were silently discarded every single cycle. Logs a
    ' grouped breakdown (reason -> count, with a few example tag names) the
    ' first time a cycle has failures and again whenever that breakdown's
    ' shape changes - never on every tick, or a default 1s poll interval
    ' would write an identical multi-line block to the log roughly once a
    ' second for as long as the same tags keep failing.
    Private _lastFailureSignature As String = ""

    ' Sprint 3.5A, Issue 1: the single runtime value cache for "the last
    ' known value of each tag," keyed by Tag.Id - both this service's own
    ' change detection (DetectChanges) and PLCMonitorControl's manual
    ' Read/Bulk Read/Write-confirm paths (RecordValue/TryGetLastValue) read
    ' from and write into this same dictionary, so there is exactly one
    ' cache in the app for this, not one per code path.
    Private ReadOnly _lastValues As New Dictionary(Of Guid, Object)

    Public Sub New(readEngine As ReadEngine)

        _readEngine = readEngine

    End Sub

    ' Clamped to [MinIntervalMs, MaxIntervalMs] on assignment, never on read -
    ' an out-of-range value passed in is silently pulled back into range
    ' rather than rejected, since this has no UI/settings surface yet to show
    ' a validation error against.
    Public Property PollInterval As Integer
        Get
            Return _pollIntervalMs
        End Get
        Set(value As Integer)

            _pollIntervalMs = Math.Max(MinIntervalMs, Math.Min(MaxIntervalMs, value))

            If _timer IsNot Nothing Then
                _timer.Interval = _pollIntervalMs
            End If

        End Set
    End Property

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _timer IsNot Nothing AndAlso _timer.Enabled
        End Get
    End Property

    ' ---------------------------------------------------------------
    ' Sprint 3.5A, Issue 1: the shared runtime value cache's public surface -
    ' PLCMonitorControl's manual Read/Bulk Read/Write-confirm paths are not
    ' part of polling, but still need to record a value they just read and
    ' later look it up for rendering (the grid, the Current Value textbox).
    ' Recording a value here does not raise PollingCycleCompleted or
    ' otherwise affect the polling loop - it only makes that value visible
    ' through the same cache DetectChanges compares against next cycle.
    ' ---------------------------------------------------------------

    Public Sub RecordValue(tagId As Guid, value As Object)

        _lastValues(tagId) = value

    End Sub

    Public Function TryGetLastValue(tagId As Guid, ByRef value As Object) As Boolean

        Return _lastValues.TryGetValue(tagId, value)

    End Function

    ' ---------------------------------------------------------------
    ' Sprint 3.5A, Issue 2: lifecycle notifications - PLCMonitorControl
    ' reports what changed on its side using this exact five-notification
    ' vocabulary; this service alone decides whether that means start, keep
    ' running unchanged, restart for a different PLCService, or stop. No
    ' caller outside this class ever starts or stops the Timer directly.
    ' ---------------------------------------------------------------

    ' "PLC selected" - a PLC was chosen/connected and should now be polled
    ' (if it has runtime tags). ApplyContext below is what actually decides.
    Public Sub NotifyPlcSelected(plcService As PLCService, tagsProvider As Func(Of List(Of Tag)))

        ApplyContext(plcService, tagsProvider)

    End Sub

    ' "Runtime tags changed" - the tag list this page has bound (PLC change,
    ' Data Block change, or a Tag Manager mutation) may be different now.
    Public Sub NotifyRuntimeTagsChanged(plcService As PLCService, tagsProvider As Func(Of List(Of Tag)))

        ApplyContext(plcService, tagsProvider)

    End Sub

    ' "Page became visible" - PLC Monitor is docked again; resume against
    ' whatever the current PLC/tag context is.
    Public Sub NotifyPageVisible(plcService As PLCService, tagsProvider As Func(Of List(Of Tag)))

        ApplyContext(plcService, tagsProvider)

    End Sub

    ' "PLC disconnected" - nothing left to poll against; always stops.
    Public Sub NotifyPlcDisconnected()

        StopInternal()

    End Sub

    ' "Page hidden" - PLC Monitor is undocked (this app's pages are never
    ' disposed, only docked/undocked - see PLCMonitorControl_VisibleChanged);
    ' always stops regardless of connection state.
    Public Sub NotifyPageHidden()

        StopInternal()

    End Sub

    ' The one place "should polling be running right now, and against which
    ' PLCService/tags" is actually decided. Every Notify* above that can
    ' plausibly mean "keep going" funnels through here, rather than each
    ' caller (or PLCMonitorControl) working out start/keep/restart itself -
    ' calling this repeatedly with the same still-valid context is cheap and
    ' idempotent (no duplicate Start/Stop events), which is what lets every
    ' NotifyXxx above share it safely.
    Private Sub ApplyContext(plcService As PLCService, tagsProvider As Func(Of List(Of Tag)))

        If plcService Is Nothing OrElse Not plcService.IsConnected Then
            StopInternal()
            Return
        End If

        If tagsProvider Is Nothing OrElse tagsProvider().Count = 0 Then
            StopInternal()
            Return
        End If

        If IsRunning AndAlso ReferenceEquals(_plcService, plcService) Then
            _tagsProvider = tagsProvider
            Return
        End If

        If IsRunning Then
            StopInternal()
        End If

        _plcService = plcService
        _tagsProvider = tagsProvider
        StartInternal()

    End Sub

    Private Sub StartInternal()

        _cts = New System.Threading.CancellationTokenSource()

        If _timer Is Nothing Then
            _timer = New System.Windows.Forms.Timer()
            AddHandler _timer.Tick, AddressOf OnTimerTick
        End If

        _timer.Interval = _pollIntervalMs
        _timer.Start()

        RaiseEvent PollingStarted()

    End Sub

    ' No Thread.Abort, no Thread.Sleep loop - this immediately halts the
    ' Timer (so no further tick is ever scheduled) and cancels the token an
    ' in-flight cycle is carrying. Cooperative only: the single blocking
    ' S7.Net call already inside an in-flight ReadManyAsync cannot be
    ' aborted mid-flight without a cancellable read all the way down into
    ' PLCService/ReadEngine, which this class must not modify. What this
    ' does guarantee is that an in-flight cycle's results are discarded
    ' (OnTimerTick checks the token before raising PollingCycleCompleted)
    ' and that the loop itself does not continue ticking.
    Private Sub StopInternal()

        If Not IsRunning Then Return

        _timer.Stop()

        If _cts IsNot Nothing Then
            _cts.Cancel()
            _cts.Dispose()
            _cts = Nothing
        End If

        RaiseEvent PollingStopped()

    End Sub

    Private Async Sub OnTimerTick(sender As Object, e As EventArgs)

        If _cycleInProgress Then
            Return
        End If

        Dim tags As List(Of Tag) = _tagsProvider()

        If tags Is Nothing OrElse tags.Count = 0 Then
            StopInternal()
            Return
        End If

        Dim token As System.Threading.CancellationToken = _cts.Token
        Dim plcService As PLCService = _plcService

        _cycleInProgress = True

        Dim stopwatch As Stopwatch = Stopwatch.StartNew()

        Try

            ' Sequential only - ReadManyAsync itself already reads one tag
            ' at a time, never Parallel.ForEach/Task.WhenAll.
            Dim results As List(Of ReadResult) = Await _readEngine.ReadManyAsync(plcService, tags)

            stopwatch.Stop()

            If Not token.IsCancellationRequested Then

                Dim failedCount As Integer = 0

                For Each result As ReadResult In results
                    If Not result.Success Then failedCount += 1
                Next

                LogFailureBreakdownIfChanged(results)

                Dim changed As List(Of ReadResult) = DetectChanges(results)

                RaiseEvent PollingCycleCompleted(changed, results.Count, failedCount, stopwatch.ElapsedMilliseconds)

            End If

        Catch ex As Exception

            ' A per-tag read failure is captured inside its own ReadResult by
            ' ReadEngine and never reaches this Catch - this only catches
            ' something unexpected in the polling plumbing itself, so one
            ' bad cycle still cannot stop the Timer.
            If Not token.IsCancellationRequested Then
                RaiseEvent PollingError(ex)
            End If

        Finally

            _cycleInProgress = False

        End Try

    End Sub

    ' Groups this cycle's failures by ErrorMessage (the same string
    ' ReadEngine.TryValidate/ReadAsync already produce per tag - "Datatype
    ' is not supported.", "Unrecognized ... address format", an S7 PLC's own
    ' rejection text, "PLC is not connected.", etc.) and writes one grouped
    ' block to the log, largest group first, with a few example tag
    ' names/addresses per group so the specific tags can be found in Tag
    ' Manager afterward. Compares against _lastFailureSignature so this only
    ' fires on the first occurrence of a given breakdown and again if it
    ' later changes shape (new reason appears, a reason's count moves,
    ' failures clear entirely) - not once per poll tick.
    Private Sub LogFailureBreakdownIfChanged(results As List(Of ReadResult))

        Dim groups = results.
            Where(Function(r) Not r.Success).
            GroupBy(Function(r) If(r.ErrorMessage, "(no error message)")).
            OrderByDescending(Function(g) g.Count()).
            ToList()

        Dim signature As String = String.Join("|", groups.Select(Function(g) $"{g.Key}:{g.Count()}"))

        If signature = _lastFailureSignature Then
            Return
        End If

        _lastFailureSignature = signature

        If groups.Count = 0 Then
            LoggingService.Instance.LogInfo("PLC Monitor polling: all previously failing tags are reading successfully again.", "PLCMonitorPollingService")
            Return
        End If

        Dim totalFailed As Integer = groups.Sum(Function(g) g.Count())
        Dim lines As New List(Of String) From {$"PLC Monitor polling: {totalFailed} tag(s) failed to read, grouped by reason:"}

        For Each g In groups

            Dim examples As String = String.Join(", ", g.Take(3).Select(Function(r) $"{r.Tag.Name} ({r.Tag.Address})"))
            Dim suffix As String = If(g.Count() > 3, $", +{g.Count() - 3} more", "")
            lines.Add($"  [{g.Count()}x] {g.Key} - e.g. {examples}{suffix}")

        Next

        LoggingService.Instance.LogWarning(String.Join(Environment.NewLine, lines), "PLCMonitorPollingService")

    End Sub

    ' Sprint 3.5A, Issue 3: change detection, moved here completely -
    ' PLCMonitorControl used to do this itself (Object.Equals against its
    ' own _lastReadValues) inside ApplyPollResults; that comparison and the
    ' cache it read from are both gone from PLCMonitorControl now. Every
    ' result updates _lastValues (so a tag that reads Nothing this cycle
    ' after being non-Nothing last cycle still counts as "changed" exactly
    ' once), but only the changed subset is returned for the event.
    Private Function DetectChanges(results As List(Of ReadResult)) As List(Of ReadResult)

        Dim changed As New List(Of ReadResult)

        For Each result As ReadResult In results

            Dim tag As Tag = result.Tag
            If tag Is Nothing Then Continue For

            Dim previousValue As Object = Nothing
            Dim hadPreviousValue As Boolean = _lastValues.TryGetValue(tag.Id, previousValue)
            Dim newValue As Object = If(result.Success, result.Value, Nothing)

            If hadPreviousValue AndAlso Object.Equals(previousValue, newValue) Then
                Continue For
            End If

            _lastValues(tag.Id) = newValue
            changed.Add(result)

        Next

        Return changed

    End Function

End Class
