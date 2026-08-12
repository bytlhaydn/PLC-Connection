Imports S7.Net
Imports S7.Net.Types
Imports System.Diagnostics
Imports System.Net.NetworkInformation
Public Class PLCService

    Public ReadOnly alarmService As New AlarmService()


    Public Event AlarmRaised(alarm As PLCAlarm)

    Public Event Connected()
    Public Event Disconnected()
    Public Event TagWritten(tag As PLCTag)
    Public Event ReadCompleted()
    Public Event ErrorOccurred(message As String)
    Public Event AlarmCleared(alarm As PLCAlarm)
    Public Event TagChanged(change As TagChange)
    Public Event PingUpdated(ping As String)

    ' Sprint 22.2: raised once per tag, only for a tag that was just
    ' successfully read - never for one that failed (that tag's iteration
    ' never reaches this line; it throws instead, see ReadAllTags below).
    ' Distinct from TagChanged, which only fires when the new value differs
    ' from the old one and skips the very first read cycle entirely -
    ' TagRead fires for every successful read regardless of whether the
    ' value moved, which Tag Read History needs so it can apply its own,
    ' separate duplicate-value filtering policy rather than inheriting
    ' TagChanged's UI-oriented change-detection rules.
    Public Event TagRead(tag As PLCTag, readDurationMs As Long)

    ' Sprint 22.3: raised once per successful write, from WriteTag - never
    ' for a failed one (WriteTag's write call throws before this line is
    ' reached; see WriteTag below). A second, dedicated event rather than
    ' widening TagWritten's own signature - see the comment at WriteTag's
    ' RaiseEvent TagWriteCompleted call for why.
    Public Event TagWriteCompleted(tag As PLCTag, previousValue As Object, newValue As Object, writeDurationMs As Long)

    Public ReadOnly Property ActiveAlarmCount As Integer
        Get
            Return alarmService.ActiveAlarmCount
        End Get
    End Property

    ' Single source of truth for turning PLCSettings.CpuType (the string
    ' stored in settings.json, e.g. "S71200"/"S71500") into the S7.Net enum,
    ' so every real connection path (manual Connect, Auto Connect, Automatic
    ' Reconnect, Test Connection) agrees on the same mapping instead of each
    ' one hardcoding CpuType.S71200.
    Public Shared Function ParseCpuType(cpuTypeString As String) As CpuType

        If String.Equals(cpuTypeString, "S71500", StringComparison.OrdinalIgnoreCase) Then
            Return CpuType.S71500
        End If

        Return CpuType.S71200

    End Function

    Public Sub New()

        AddHandler alarmService.AlarmRaised,
        AddressOf AlarmService_AlarmRaised

        AddHandler alarmService.AlarmCleared,
        AddressOf AlarmService_AlarmCleared

        _pingTimer.Interval = 1000

        AddHandler _pingTimer.Tick,
               AddressOf PingTimer_Tick

    End Sub

    Private _plc As Plc

    ' S7.Net's Plc is not documented as safe for concurrent Read/Write/Open/
    ' Close calls. Polling runs on a background thread while manual Connect/
    ' Read/Write button clicks run on the UI thread, so without this lock
    ' two calls could interleave on the same TCP connection, desync the S7
    ' protocol, and leave one side blocked waiting for a response that
    ' never comes - which, if that side is the UI thread, is an indefinite
    ' UI freeze.
    Private ReadOnly _plcLock As New Object()

    Private _initialScanCompleted As Boolean = False
    Private firstReadCompleted As Boolean = False
    Private ReadOnly _pingTimer As New System.Windows.Forms.Timer()
    Private _keepAliveEnabled As Boolean = True

    Private _plcIp As String
    Private _cpuType As CpuType
    Private _lastLatencyMs As Long?

    ' Network quality statistics. Populated exclusively from the two
    ' measurement points that already existed (_pingTimer's ICMP ping, and
    ' the read-cycle Stopwatch in ReadAllTags) - no new timer, no new PLC
    ' or network call is introduced anywhere below. Reset once per
    ' successful Connect() so the numbers reflect the current session.
    Private _pingSuccessCount As Integer
    Private _pingFailureCount As Integer
    Private _pingSumMs As Long
    Private _pingMinMs As Long?
    Private _pingMaxMs As Long?
    Private _lastPingMs As Long?

    Private _latencySuccessCount As Integer
    Private _latencySumMs As Long
    Private _latencyMinMs As Long?
    Private _latencyMaxMs As Long?

    ' Caller-agnostic connection-attempt accounting: every single call to
    ' Connect(), from any caller, increments exactly one of these two -
    ' guaranteed accurate (unlike inferring outcomes from events after the
    ' fact) because it's updated at the one place that actually knows the
    ' result. Which *kind* of attempt it was (manual/auto-start/reconnect)
    ' is recorded via LastConnectReason for whoever handles the Connected
    ' event to categorize (DiagnosticsControl, in Sprint 10.4).
    Private _totalConnectionAttempts As Integer
    Private _successfulConnectionCount As Integer
    Private _failedConnectionCount As Integer
    Private _lastConnectReason As ConnectReason = ConnectReason.Manual

    Public ReadOnly Property IsConnected As Boolean



        Get
            Return _plc IsNot Nothing AndAlso _plc.IsConnected
        End Get
    End Property

    ' Display-only. Lets the Diagnostics status indicator show what it's
    ' actually connected to without duplicating this state anywhere else.
    Public ReadOnly Property IpAddress As String
        Get
            Return _plcIp
        End Get
    End Property

    Public ReadOnly Property CpuTypeDisplay As String
        Get
            Return If(_cpuType = CpuType.S71500, "S7-1500", "S7-1200")
        End Get
    End Property

    ' The rest of these are display-only too, all reading straight from the
    ' live S7.Net Plc object (or the flags already used to configure it) so
    ' there's exactly one source of truth - nothing here is stored twice.
    Public ReadOnly Property Rack As Integer?
        Get
            Return If(_plc IsNot Nothing, CType(_plc.Rack, Integer?), Nothing)
        End Get
    End Property

    Public ReadOnly Property Slot As Integer?
        Get
            Return If(_plc IsNot Nothing, CType(_plc.Slot, Integer?), Nothing)
        End Get
    End Property

    Public ReadOnly Property ReadTimeoutMs As Integer?
        Get
            Return If(_plc IsNot Nothing, CType(_plc.ReadTimeout, Integer?), Nothing)
        End Get
    End Property

    Public ReadOnly Property WriteTimeoutMs As Integer?
        Get
            Return If(_plc IsNot Nothing, CType(_plc.WriteTimeout, Integer?), Nothing)
        End Get
    End Property

    ' Sprint 23.3: applies independent read/write timeouts to the
    ' already-open S7.Net Plc instance directly - never closes/reopens the
    ' connection, never touches anything Connect() itself sets up
    ' (ReadTimeout/WriteTimeout are plain writable properties on Plc, and
    ' S7.Net applies them to the next read/write call, not to the
    ' connection handshake). A no-op while not connected, since there is no
    ' live _plc to update yet - the values Connect() seeds from
    ' ConnectionTimeoutMs are simply overwritten by this same method right
    ' after the next successful connect (see Form1.PlcService_Connected).
    Public Sub UpdateTimeouts(readTimeoutMs As Integer, writeTimeoutMs As Integer)

        SyncLock _plcLock

            If _plc Is Nothing Then
                Return
            End If

            _plc.ReadTimeout = readTimeoutMs
            _plc.WriteTimeout = writeTimeoutMs

        End SyncLock

    End Sub

    Public ReadOnly Property KeepAliveEnabled As Boolean
        Get
            Return _keepAliveEnabled
        End Get
    End Property

    ' Measured by timing the existing ReadAllTags cycle (see below) - not a
    ' separate probe, so this adds no new PLC communication.
    Public ReadOnly Property LastCommunicationLatencyMs As Long?
        Get
            Return _lastLatencyMs
        End Get
    End Property

    Public ReadOnly Property AverageLatencyMs As Double?
        Get
            Return If(_latencySuccessCount > 0,
                      CType(Math.Round(_latencySumMs / CDbl(_latencySuccessCount), 1), Double?),
                      Nothing)
        End Get
    End Property

    Public ReadOnly Property MinLatencyMs As Long?
        Get
            Return _latencyMinMs
        End Get
    End Property

    Public ReadOnly Property MaxLatencyMs As Long?
        Get
            Return _latencyMaxMs
        End Get
    End Property

    ' Numeric counterpart to the PingUpdated event (which only carries a
    ' pre-formatted display string) - same measurement, just also kept as a
    ' number so quality thresholds and statistics can use it.
    Public ReadOnly Property LastPingMs As Long?
        Get
            Return _lastPingMs
        End Get
    End Property

    Public ReadOnly Property AveragePingMs As Double?
        Get
            Return If(_pingSuccessCount > 0,
                      CType(Math.Round(_pingSumMs / CDbl(_pingSuccessCount), 1), Double?),
                      Nothing)
        End Get
    End Property

    Public ReadOnly Property MinPingMs As Long?
        Get
            Return _pingMinMs
        End Get
    End Property

    Public ReadOnly Property MaxPingMs As Long?
        Get
            Return _pingMaxMs
        End Get
    End Property

    Public ReadOnly Property PingSuccessCount As Integer
        Get
            Return _pingSuccessCount
        End Get
    End Property

    Public ReadOnly Property PingFailureCount As Integer
        Get
            Return _pingFailureCount
        End Get
    End Property

    ' failures / (successes + failures) * 100, i.e. the fraction of Keep
    ' Alive pings in this session that did not get a reply.
    Public ReadOnly Property PacketLossPercent As Double
        Get
            Dim total As Integer = _pingSuccessCount + _pingFailureCount

            If total = 0 Then
                Return 0
            End If

            Return Math.Round((_pingFailureCount / CDbl(total)) * 100.0, 1)

        End Get
    End Property

    Public ReadOnly Property TotalConnectionAttempts As Integer
        Get
            Return _totalConnectionAttempts
        End Get
    End Property

    Public ReadOnly Property SuccessfulConnectionCount As Integer
        Get
            Return _successfulConnectionCount
        End Get
    End Property

    Public ReadOnly Property FailedConnectionCount As Integer
        Get
            Return _failedConnectionCount
        End Get
    End Property

    ' Which kind of attempt the most recent Connect() call was - read by
    ' whoever handles the Connected event to attribute the success to the
    ' right counter (Manual / Automatic Startup / Automatic Reconnect).
    Public ReadOnly Property LastConnectReason As ConnectReason
        Get
            Return _lastConnectReason
        End Get
    End Property

    Public Function Connect(cpu As CpuType,
                                ip As String,
                                rack As Integer,
                                slot As Integer,
                                Optional timeoutMs As Integer = 5000,
                                Optional enableKeepAlive As Boolean = True,
                                Optional reason As ConnectReason = ConnectReason.Manual) As Boolean

        _totalConnectionAttempts += 1
        _lastConnectReason = reason

        Try

            _plc = New Plc(cpu, ip, rack, slot)
            _plc.ReadTimeout = timeoutMs
            _plc.WriteTimeout = timeoutMs
            _plcIp = ip
            _cpuType = cpu
            _keepAliveEnabled = enableKeepAlive

            SyncLock _plcLock
                _plc.Open()
            End SyncLock

            If _plc.IsConnected Then

                _successfulConnectionCount += 1

                ResetNetworkStatistics()

                If _keepAliveEnabled Then
                    _pingTimer.Start()
                End If

                RaiseEvent Connected()

            Else

                _failedConnectionCount += 1

                ' Open() returned without throwing, but the PLC never
                ' actually reported a connected state - this is just as
                ' real a connection failure as the exception case below,
                ' so it's reported the same way: raise ErrorOccurred and
                ' let the existing PlcService_ErrorOccurred handler forward
                ' it to RecordCommunicationError. No separate counter is
                ' introduced here.
                RaiseEvent ErrorOccurred("PLC connection failed: Open() completed without an exception, but the PLC did not report a connected state.")

            End If


            Return _plc.IsConnected

        Catch ex As Exception

            ' No MessageBox here: Connect() can now be invoked from a
            ' background thread (e.g. the Settings page's Test Connection),
            ' and a modal dialog from a non-UI thread is exactly the
            ' pattern that was previously found to stack unowned dialogs
            ' and freeze the app. Callers get the failure via the False
            ' return value and via ErrorOccurred (already logged by Form1).
            _failedConnectionCount += 1

            RaiseEvent ErrorOccurred(ex.Message)

            _plc = Nothing

            Return False

        End Try

    End Function

    Private Sub ResetNetworkStatistics()

        _pingSuccessCount = 0
        _pingFailureCount = 0
        _pingSumMs = 0
        _pingMinMs = Nothing
        _pingMaxMs = Nothing
        _lastPingMs = Nothing

        _latencySuccessCount = 0
        _latencySumMs = 0
        _latencyMinMs = Nothing
        _latencyMaxMs = Nothing
        _lastLatencyMs = Nothing

    End Sub

    Public Sub Disconnect()

        Try

            If _plc Is Nothing Then
                Return
            End If

            If _plc.IsConnected Then

                _pingTimer.Stop()

                SyncLock _plcLock
                    _plc.Close()
                End SyncLock

                RaiseEvent Disconnected()

            End If
            _initialScanCompleted = False
            _plc = Nothing

        Catch

            _plc = Nothing

        End Try

    End Sub

    Private Sub EnsureConnected()

        If Not IsConnected Then
            Throw New InvalidOperationException("PLC is not connected.")
        End If

    End Sub

    Public Function ReadInteger(address As String) As Short

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(address), Short)
        End SyncLock

    End Function

    Public Function ReadBoolean(address As String) As Boolean

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(address), Boolean)
        End SyncLock

    End Function

    Public Function ReadString(db As Integer,
                                   startByte As Integer,
                                   length As Integer) As String

        EnsureConnected()

        SyncLock _plcLock
            Return CType(
                    _plc.Read(
                        DataType.DataBlock,
                        db,
                        startByte,
                        VarType.String,
                        length),
                    String)
        End SyncLock

    End Function



    Public Function ReadTag(tag As PLCTag) As Object

        Select Case tag.DataType

            Case PLCTagDataType.IntegerType

                Return ReadInteger(tag.Address)

            Case PLCTagDataType.BooleanType

                Return ReadBoolean(tag.Address)

            Case PLCTagDataType.StringType

                Return ReadString(tag.DB.Value,
                                  tag.StartByte.Value,
                                  tag.Length.Value)

            Case Else

                Throw New NotSupportedException("Unsupported PLC tag type.")

        End Select

    End Function

    ''' <summary>
    ''' Overload for reading a Tag model instance directly from TagRepository.
    ''' </summary>
    ' Sprint 3.3: adds a REAL branch (previously absent - a Real-typed
    ' repository Tag was silently read as a 16-bit Integer through the Else
    ' branch below, garbage). Deliberately leaves BOOL and the Else
    ' fallback exactly as they already were - BatchReadService/
    ' RetryPolicyService also call this overload, and changing Else's
    ' behavior for the types they may already rely on is out of this
    ' sprint's scope.
    Public Function ReadTag(tag As Tag) As Object

        If tag Is Nothing Then Throw New ArgumentNullException(NameOf(tag))

        Dim dataTypeStr = If(tag.DataType, "").Trim().ToUpperInvariant()

        If dataTypeStr = "BOOL" Then

            Return ReadBoolean(tag.Address)

        ElseIf dataTypeStr = "REAL" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseDoubleWordAddress(tag.Address, db, startByte) Then
                Throw New NotSupportedException($"Unrecognized REAL address format: {tag.Address}")
            End If

            Return ReadReal(db, startByte)

        Else

            Return ReadInteger(tag.Address)

        End If

    End Function

    ' Sprint 3.3: read/write support for Real (32-bit IEEE754 float) tags -
    ' reuses S7.Net's own VarType.Real decoding (the same DataItem-based
    ' pattern ReadString/WriteString below already use for VarType.String),
    ' so no float byte-conversion logic is written here.
    Public Function ReadReal(db As Integer, startByte As Integer) As Single

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(DataType.DataBlock, db, startByte, VarType.Real, 1), Single)
        End SyncLock

    End Function

    Public Sub WriteReal(db As Integer, startByte As Integer, value As Single)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.Real,
                .Count = 1,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub

    ' Parses the flat "DB{n}.DBD{offset}" address S7AddressBuilder produces
    ' for Real/DInt tags (TiaOpenness.Contracts/Services/S7AddressBuilder.vb)
    ' back into its db number and byte offset - the one place this shape is
    ' parsed, so ReadTag(tag As Tag)/WriteTag(tag As Tag, value) never need
    ' their own copy of this parsing.
    Private Function TryParseDoubleWordAddress(address As String, ByRef db As Integer, ByRef startByte As Integer) As Boolean

        db = 0
        startByte = 0

        If String.IsNullOrWhiteSpace(address) Then
            Return False
        End If

        Dim parts() As String = address.Split("."c)

        If parts.Length <> 2 Then
            Return False
        End If

        If Not parts(0).StartsWith("DB", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        If Not parts(1).StartsWith("DBD", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Return Integer.TryParse(parts(0).Substring(2), db) AndAlso
               Integer.TryParse(parts(1).Substring(3), startByte)

    End Function



    Public Sub WriteTag(tag As PLCTag, value As Object)

        ' Sprint 22.3: captured before the write executes - WriteTag never
        ' updates tag.Value itself (only the next read cycle does), so
        ' tag.Value at this point is genuinely "what it was before this
        ' write," not a recalculation. Timing wraps only the same
        ' WriteInteger/WriteBoolean/WriteString call already being made,
        ' never an extra PLC round trip.
        Dim previousValue As Object = tag.Value
        Dim writeStopwatch As Stopwatch = Stopwatch.StartNew()

        Select Case tag.DataType

            Case PLCTagDataType.IntegerType

                WriteInteger(tag.Address, CShort(value))

            Case PLCTagDataType.BooleanType

                WriteBoolean(tag.Address, CBool(value))


            Case PLCTagDataType.StringType

                WriteString(tag.DB.Value,
                  tag.StartByte.Value,
                  tag.Length.Value,
                  CStr(value))


            Case Else

                Throw New NotSupportedException("Unsupported PLC tag type.")

        End Select

        writeStopwatch.Stop()

        RaiseEvent TagWritten(tag)

        ' Sprint 22.3: a second, dedicated event rather than extending
        ' TagWritten's own signature - TagWritten already has a subscriber
        ' (Form1's diagnostics counter) that only needs to know "a write
        ' happened," so its contract stays untouched. Only reached if every
        ' statement above completed without throwing - a failed write
        ' propagates its exception out of WriteTag immediately and never
        ' reaches either RaiseEvent.
        RaiseEvent TagWriteCompleted(tag, previousValue, value, writeStopwatch.ElapsedMilliseconds)

    End Sub

    ''' <summary>
    ''' Overload for writing a Tag model instance directly from TagRepository.
    ''' </summary>
    ' Sprint 3.3: same additive REAL branch as ReadTag(tag As Tag) above,
    ' same reasoning for leaving BOOL/Else untouched.
    Public Sub WriteTag(tag As Tag, value As Object)

        If tag Is Nothing Then Throw New ArgumentNullException(NameOf(tag))

        Dim dataTypeStr = If(tag.DataType, "").Trim().ToUpperInvariant()

        If dataTypeStr = "BOOL" Then

            WriteBoolean(tag.Address, Convert.ToBoolean(value))

        ElseIf dataTypeStr = "REAL" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseDoubleWordAddress(tag.Address, db, startByte) Then
                Throw New NotSupportedException($"Unrecognized REAL address format: {tag.Address}")
            End If

            WriteReal(db, startByte, Convert.ToSingle(value))

        Else

            WriteInteger(tag.Address, Convert.ToInt16(value))

        End If

    End Sub


    Public Sub ProcessWriteQueue(writeQueueService As WriteQueueService)

        If Not writeQueueService.HasItems Then
            Return
        End If

        Dim request As WriteRequest = writeQueueService.Dequeue()

        If request Is Nothing Then
            Return
        End If

        WriteTag(request.Tag, request.Value)

    End Sub


    Protected Overridable Sub OnAlarmRaised(alarm As PLCAlarm)

        RaiseEvent AlarmRaised(alarm)

    End Sub






    Public Sub WriteInteger(address As String, value As Short)

        EnsureConnected()

        SyncLock _plcLock
            _plc.Write(address, value)
        End SyncLock

    End Sub

    Public Sub WriteBoolean(address As String, value As Boolean)

        EnsureConnected()

        SyncLock _plcLock
            _plc.Write(address, value)
        End SyncLock

    End Sub

    Public Sub WriteString(db As Integer,
                               startByte As Integer,
                               length As Integer,
                               value As String)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.String,
                .Count = length,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub


    Public Sub ReadAllTags(tags As IEnumerable(Of PLCTag))

        ' Timing the existing read loop - not an extra PLC call - is how
        ' LastCommunicationLatencyMs is measured.
        Dim stopwatch As Stopwatch = Stopwatch.StartNew()

        For Each tag As PLCTag In tags

            Try

                Dim oldValue = tag.Value

                ' Sprint 22.2: per-tag timing for TagRead's readDurationMs -
                ' wraps only the same ReadTag(tag) call already being made,
                ' never an extra PLC round trip.
                Dim tagStopwatch As Stopwatch = Stopwatch.StartNew()
                Dim newValue = ReadTag(tag)
                tagStopwatch.Stop()

                tag.PreviousValue = oldValue
                tag.Value = newValue

                RaiseEvent TagRead(tag, tagStopwatch.ElapsedMilliseconds)

                If firstReadCompleted AndAlso Not Equals(oldValue, newValue) Then

                    Dim change As New TagChange With {
        .Time = System.DateTime.Now,
        .TagName = tag.Name,
        .OldValue = oldValue,
        .NewValue = newValue
    }

                    RaiseEvent TagChanged(change)

                End If

            Catch ex As Exception

                Throw New Exception($"Tag: {tag.Name} -> {ex.Message}")

            End Try

        Next

        stopwatch.Stop()

        Dim elapsedMs As Long = stopwatch.ElapsedMilliseconds
        _lastLatencyMs = elapsedMs
        _latencySuccessCount += 1
        _latencySumMs += elapsedMs
        _latencyMinMs = If(_latencyMinMs.HasValue, Math.Min(_latencyMinMs.Value, elapsedMs), elapsedMs)
        _latencyMaxMs = If(_latencyMaxMs.HasValue, Math.Max(_latencyMaxMs.Value, elapsedMs), elapsedMs)

        If Not firstReadCompleted Then

            firstReadCompleted = True

        End If

        ' Alarm evaluation is the caller's responsibility (ExecuteAlarmTask),
        ' so CheckForAlarms runs exactly once per read cycle instead of once
        ' here plus once more in the caller.

        RaiseEvent ReadCompleted()
    End Sub


    Private Sub RaiseAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = alarmService.CreateAlarm(tag)

        OnAlarmRaised(alarm)

    End Sub


    Private Sub AlarmService_AlarmRaised(alarm As PLCAlarm)

        RaiseEvent AlarmRaised(alarm)

    End Sub

    Private Sub AlarmService_AlarmCleared(alarm As PLCAlarm)

        RaiseEvent AlarmCleared(alarm)

    End Sub

    Private Async Sub PingTimer_Tick(sender As Object,
                           e As EventArgs)

        ' System.Windows.Forms.Timer.Tick always fires on the UI thread.
        ' Ping.Send() is a blocking network call with up to a 1000ms
        ' timeout, so calling it here used to stall the entire UI (menu,
        ' page switching, everything) for up to a full second, every
        ' second, whenever the PLC/network was slow to answer ICMP.
        ' SendPingAsync lets the UI thread keep pumping messages while
        ' the ping is in flight.

        Try

            If String.IsNullOrWhiteSpace(_plcIp) Then Return

            Using ping As New Ping()

                Dim reply As PingReply = Await ping.SendPingAsync(_plcIp, 1000)

                If reply.Status = IPStatus.Success Then

                    RecordPingSuccess(reply.RoundtripTime)
                    RaiseEvent PingUpdated($"{reply.RoundtripTime} ms")

                Else

                    RecordPingFailure()
                    RaiseEvent PingUpdated(reply.Status.ToString())

                End If

            End Using

        Catch

            RecordPingFailure()
            RaiseEvent PingUpdated("--")

        End Try

    End Sub

    Private Sub RecordPingSuccess(roundtripMs As Long)

        _pingSuccessCount += 1
        _pingSumMs += roundtripMs
        _lastPingMs = roundtripMs
        _pingMinMs = If(_pingMinMs.HasValue, Math.Min(_pingMinMs.Value, roundtripMs), roundtripMs)
        _pingMaxMs = If(_pingMaxMs.HasValue, Math.Max(_pingMaxMs.Value, roundtripMs), roundtripMs)

    End Sub

    Private Sub RecordPingFailure()

        _pingFailureCount += 1
        _lastPingMs = Nothing

    End Sub



End Class