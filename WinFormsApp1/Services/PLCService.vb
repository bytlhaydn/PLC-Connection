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

        ' Scalar arrays (e.g. "Array[1..22] of Byte") - Sprint 4.4B's own
        ' address generation (FlatTagLayoutInput.ArrayDataTypeParser) already
        ' produces a real base address for these as a single repository Tag;
        ' this is the read-side counterpart, checked first since the plain
        ' scalar branches below can never match this DataType text anyway.
        Dim arrayDeclaration As ArrayTypeDeclaration = ArrayTypeDeclaration.TryParse(tag.DataType)

        If arrayDeclaration IsNot Nothing Then
            Return ReadArrayTag(tag.Address, arrayDeclaration)
        End If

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

        ElseIf dataTypeStr = "BYTE" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBB", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized BYTE address format: {tag.Address}")
            End If

            Return ReadByte(db, startByte)

        ElseIf dataTypeStr = "WORD" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBW", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized WORD address format: {tag.Address}")
            End If

            Return ReadWord(db, startByte)

        ElseIf dataTypeStr = "DWORD" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBD", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized DWORD address format: {tag.Address}")
            End If

            Return ReadDWord(db, startByte)

        ElseIf dataTypeStr = "DINT" OrElse dataTypeStr = "TIME" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBD", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized {dataTypeStr} address format: {tag.Address}")
            End If

            Return ReadDInt(db, startByte)

        ElseIf StringDeclaredLengthPattern.IsMatch(dataTypeStr) Then

            Dim declaredLength As Integer = Integer.Parse(StringDeclaredLengthPattern.Match(dataTypeStr).Groups(1).Value)
            Dim db As Integer
            Dim startByte As Integer

            ' PlcAddressFormatter formats DBString identically to DBB - a
            ' STRING has no distinct address mnemonic in the S7 protocol,
            ' only a plain starting byte plus a side-channel declared
            ' length (see that class's own remarks).
            If Not TryParseFixedWidthAddress(tag.Address, "DBB", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized STRING address format: {tag.Address}")
            End If

            Return ReadString(db, startByte, declaredLength)

        Else

            Return ReadInteger(tag.Address)

        End If

    End Function

    ' Dispatches a scalar-array Tag's base address + element type to the
    ' matching typed array read. Returns whatever S7.Net's own Read(...)
    ' hands back for that VarType at Count>1 - confirmed against the
    ' installed S7netplus 0.20.0 assembly's own array-shaped helpers
    ' (S7.Net.Types.Word/DWord/Int/DInt/Real.ToArray(Byte()) returning
    ' UShort()/UInteger()/Short()/Integer()/Single(), S7.Net.Types.Bit.
    ' ToBitArray(Byte(), Int32) returning a BitArray sized to an exact bit
    ' count) rather than guessed - a raw VarType.Byte read at Count>1 is
    ' already just the raw Byte() response. PLCMonitorControl.FormatTagValue
    ' turns any of these into a comma-joined display string.
    Private Function ReadArrayTag(address As String, declaration As ArrayTypeDeclaration) As Object

        Dim elementTypeUpper As String = declaration.ElementType.Trim().ToUpperInvariant()
        Dim db As Integer
        Dim startByte As Integer

        Select Case elementTypeUpper

            Case "BOOL"

                Dim bitOffset As Integer

                If Not TryParseBitAddress(address, db, startByte, bitOffset) Then
                    Throw New NotSupportedException($"Unrecognized BOOL array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.Bit, declaration.ElementCount, CByte(bitOffset))

            Case "BYTE"

                If Not TryParseFixedWidthAddress(address, "DBB", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized BYTE array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.Byte, declaration.ElementCount)

            Case "WORD"

                If Not TryParseFixedWidthAddress(address, "DBW", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized WORD array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.Word, declaration.ElementCount)

            Case "INT"

                If Not TryParseFixedWidthAddress(address, "DBW", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized INT array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.Int, declaration.ElementCount)

            Case "DWORD"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized DWORD array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.DWord, declaration.ElementCount)

            Case "DINT", "TIME"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized {elementTypeUpper} array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.DInt, declaration.ElementCount)

            Case "REAL"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized REAL array address format: {address}")
                End If

                Return ReadArrayValues(db, startByte, VarType.Real, declaration.ElementCount)

            Case Else

                ' STRING arrays (e.g. "Array[1..5] of String[13]") and any
                ' STRUCT/UDT element type deliberately not implemented here -
                ' each STRING element has its own declared-length address
                ' arithmetic this class has never needed before, and this
                ' project's own address-generation tests (Sprint 4.4B) treat
                ' it as a distinct case from a plain scalar array. Not
                ' guessed at; add explicitly if a real STRING array tag
                ' needs reading.
                Throw New NotSupportedException($"Array element type '{declaration.ElementType}' is not supported.")

        End Select

    End Function

    Private Function ReadArrayValues(db As Integer, startByte As Integer, varType As VarType, count As Integer, Optional bitAdr As Byte = 0) As Object

        EnsureConnected()

        SyncLock _plcLock
            Return _plc.Read(DataType.DataBlock, db, startByte, varType, count, bitAdr)
        End SyncLock

    End Function

    ' Parses the "DB{n}.DBX{byte}.{bit}" shape PlcAddressFormatter produces
    ' for a Bool array's base address (its first element's own bit position -
    ' see FlatTagLayoutInput's remarks on how the array's base address is
    ' associated back to its one repository Tag). TryParseFixedWidthAddress
    ' above cannot parse this: it assumes exactly two dot-separated parts,
    ' and a bit address has three ("DB310", "DBX2708", "2").
    ' Friend (not Private) + AssemblyInfo.vb's InternalsVisibleTo, purely so
    ' Plc_connection.Tests can call these directly - no behavior change for
    ' any existing caller, all of which are still inside this same class.
    Friend Function TryParseBitAddress(address As String, ByRef db As Integer, ByRef startByte As Integer, ByRef bitOffset As Integer) As Boolean

        db = 0
        startByte = 0
        bitOffset = 0

        If String.IsNullOrWhiteSpace(address) Then
            Return False
        End If

        Dim parts() As String = address.Split("."c)

        If parts.Length <> 3 Then
            Return False
        End If

        If Not parts(0).StartsWith("DB", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        If Not parts(1).StartsWith("DBX", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Return Integer.TryParse(parts(0).Substring(2), db) AndAlso
               Integer.TryParse(parts(1).Substring(3), startByte) AndAlso
               Integer.TryParse(parts(2), bitOffset)

    End Function

    ' Recognizes Siemens' "Array[lower..upper] of ElementType" declared-type
    ' text - the exact same pattern/reasoning as FlatTagLayoutInput's own
    ' (private, address-generation-side) ArrayDataTypeParser, duplicated
    ' here per this project's established convention for small self-
    ' contained regexes (see StringDeclaredLengthPattern's own comment)
    ' rather than exposing that address-generation-internal class to the
    ' runtime read/write layer.
    Private Class ArrayTypeDeclaration

        Private Shared ReadOnly Pattern As New Text.RegularExpressions.Regex(
            "^\s*ARRAY\s*\[\s*(-?\d+)\s*\.\.\s*(-?\d+)\s*\]\s*OF\s+(.+?)\s*$",
            Text.RegularExpressions.RegexOptions.IgnoreCase Or Text.RegularExpressions.RegexOptions.CultureInvariant Or Text.RegularExpressions.RegexOptions.Compiled)

        Public ReadOnly Property ElementCount As Integer
        Public ReadOnly Property ElementType As String

        Public Sub New(elementCount As Integer, elementType As String)
            Me.ElementCount = elementCount
            Me.ElementType = elementType
        End Sub

        Public Shared Function TryParse(dataTypeText As String) As ArrayTypeDeclaration

            If String.IsNullOrWhiteSpace(dataTypeText) Then Return Nothing

            Dim match As Text.RegularExpressions.Match = Pattern.Match(dataTypeText)
            If Not match.Success Then Return Nothing

            Dim lowerBound As Integer
            Dim upperBound As Integer

            If Not Integer.TryParse(match.Groups(1).Value, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, lowerBound) Then Return Nothing
            If Not Integer.TryParse(match.Groups(2).Value, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, upperBound) Then Return Nothing
            If upperBound < lowerBound Then Return Nothing

            Return New ArrayTypeDeclaration(upperBound - lowerBound + 1, match.Groups(3).Value)

        End Function

    End Class

    ' Matches the "String[13]"-shaped Datatype text TIA Export XML/
    ' TagRepository use for STRING members - same pattern/culture-invariant
    ' reasoning as PrimitiveTypeResolver's own StringLengthPattern (a
    ' Turkish-locale 'I' is not the uppercase of 'i', so a non-culture-
    ' invariant "STRING" would silently fail to match "String[13]" here).
    Private Shared ReadOnly StringDeclaredLengthPattern As New Text.RegularExpressions.Regex(
        "^STRING\[(\d+)\]$",
        Text.RegularExpressions.RegexOptions.IgnoreCase Or Text.RegularExpressions.RegexOptions.CultureInvariant Or Text.RegularExpressions.RegexOptions.Compiled)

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

    ' Byte/Word/DWord/DInt read support, added alongside TIME so ReadTag(tag
    ' As Tag) can dispatch every primitive PrimitiveTypeResolver recognizes
    ' (except LREAL, which PlcAddressFormatter never produces an address
    ' string for - see its own remarks). Return types match S7.Net's own
    ' VarType decoding exactly (confirmed against the installed S7netplus
    ' 0.20.0 package's S7.Net.Types.Word/DWord/Int/DInt.FromByteArray return
    ' types, not guessed): Byte->Byte, Word->UShort, DWord->UInteger,
    ' DInt->Integer.
    Public Function ReadByte(db As Integer, startByte As Integer) As Byte

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(DataType.DataBlock, db, startByte, VarType.Byte, 1), Byte)
        End SyncLock

    End Function

    Public Function ReadWord(db As Integer, startByte As Integer) As UShort

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(DataType.DataBlock, db, startByte, VarType.Word, 1), UShort)
        End SyncLock

    End Function

    Public Function ReadDWord(db As Integer, startByte As Integer) As UInteger

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(DataType.DataBlock, db, startByte, VarType.DWord, 1), UInteger)
        End SyncLock

    End Function

    ' Also used for TIME: Siemens documents TIME's storage as byte-for-byte
    ' identical to DInt (32-bit, milliseconds) - see PrimitiveTypeResolver's
    ' own TIME Case for the source - so reading it as a DInt and reporting
    ' the raw millisecond count is correct, not an approximation.
    Public Function ReadDInt(db As Integer, startByte As Integer) As Integer

        EnsureConnected()

        SyncLock _plcLock
            Return CType(_plc.Read(DataType.DataBlock, db, startByte, VarType.DInt, 1), Integer)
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

    ' Byte/Word/DWord/DInt write support, the write-side counterpart of
    ' ReadByte/ReadWord/ReadDWord/ReadDInt above. DataItem.Value's expected
    ' CLR type per VarType is confirmed against the installed S7netplus
    ' 0.20.0 package's own S7.Net.Types.Word/DWord/Int/DInt/Byte.
    ' ToByteArray parameter types, not guessed: Byte->Byte, Word->UShort,
    ' DWord->UInteger, DInt->Integer - exactly what ReadByte/ReadWord/
    ' ReadDWord/ReadDInt already return, so a value just read back can be
    ' written unchanged.
    Public Sub WriteByte(db As Integer, startByte As Integer, value As Byte)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.Byte,
                .Count = 1,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub

    Public Sub WriteWord(db As Integer, startByte As Integer, value As UShort)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.Word,
                .Count = 1,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub

    Public Sub WriteDWord(db As Integer, startByte As Integer, value As UInteger)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.DWord,
                .Count = 1,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub

    ' Also used for TIME - same DInt-equivalent storage rationale as
    ' ReadDInt above.
    Public Sub WriteDInt(db As Integer, startByte As Integer, value As Integer)

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = VarType.DInt,
                .Count = 1,
                .Value = value
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

    End Sub

    ' Parses the flat "DB{n}.DBx{offset}" address S7AddressBuilder/
    ' PlcAddressFormatter produce (TiaOpenness.Contracts/Services/
    ' S7AddressBuilder.vb) back into its db number and byte offset, for
    ' whichever fixed-width suffix (DBB/DBW/DBD) the caller's type actually
    ' uses on the wire - the one place this shape is parsed, so ReadTag(tag
    ' As Tag)/WriteTag(tag As Tag, value) never need their own copy of this
    ' parsing.
    Friend Function TryParseFixedWidthAddress(address As String, suffix As String, ByRef db As Integer, ByRef startByte As Integer) As Boolean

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

        If Not parts(1).StartsWith(suffix, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Return Integer.TryParse(parts(0).Substring(2), db) AndAlso
               Integer.TryParse(parts(1).Substring(suffix.Length), startByte)

    End Function

    ' REAL's own pre-existing name, kept so its call sites below did not
    ' need to change - now just the DBD case of TryParseFixedWidthAddress.
    Friend Function TryParseDoubleWordAddress(address As String, ByRef db As Integer, ByRef startByte As Integer) As Boolean
        Return TryParseFixedWidthAddress(address, "DBD", db, startByte)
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
    ' Sprint 3.3: additive REAL branch. Byte/Word/DWord/DInt/Time/String[n]
    ' branches added alongside ReadTag(tag As Tag)'s own - same dispatch
    ' shape, same TryParseFixedWidthAddress/StringDeclaredLengthPattern
    ' reused from there rather than duplicated. Scalar-array branch (Array[
    ' lower..upper] of ElementType) added alongside ReadArrayTag's own - see
    ' WriteArrayTag's remarks for why Bool arrays are written one bit at a
    ' time while every other element type is a single batched write.
    Public Sub WriteTag(tag As Tag, value As Object)

        If tag Is Nothing Then Throw New ArgumentNullException(NameOf(tag))

        Dim arrayDeclaration As ArrayTypeDeclaration = ArrayTypeDeclaration.TryParse(tag.DataType)

        If arrayDeclaration IsNot Nothing Then
            WriteArrayTag(tag.Address, arrayDeclaration, value)
            Return
        End If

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

        ElseIf dataTypeStr = "BYTE" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBB", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized BYTE address format: {tag.Address}")
            End If

            WriteByte(db, startByte, Convert.ToByte(value))

        ElseIf dataTypeStr = "WORD" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBW", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized WORD address format: {tag.Address}")
            End If

            WriteWord(db, startByte, Convert.ToUInt16(value))

        ElseIf dataTypeStr = "DWORD" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBD", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized DWORD address format: {tag.Address}")
            End If

            WriteDWord(db, startByte, Convert.ToUInt32(value))

        ElseIf dataTypeStr = "DINT" OrElse dataTypeStr = "TIME" Then

            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBD", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized {dataTypeStr} address format: {tag.Address}")
            End If

            WriteDInt(db, startByte, Convert.ToInt32(value))

        ElseIf StringDeclaredLengthPattern.IsMatch(dataTypeStr) Then

            Dim declaredLength As Integer = Integer.Parse(StringDeclaredLengthPattern.Match(dataTypeStr).Groups(1).Value)
            Dim db As Integer
            Dim startByte As Integer

            If Not TryParseFixedWidthAddress(tag.Address, "DBB", db, startByte) Then
                Throw New NotSupportedException($"Unrecognized STRING address format: {tag.Address}")
            End If

            WriteString(db, startByte, declaredLength, Convert.ToString(value))

        Else

            WriteInteger(tag.Address, Convert.ToInt16(value))

        End If

    End Sub

    ' Dispatches a scalar-array Tag's base address + element type to the
    ' matching typed array write. BOOL arrays are written one bit at a time
    ' (via the same string-address WriteBoolean this class already uses for
    ' a scalar Bool) because S7.Net's own Bit helper (S7.Net.Types.Bit) has
    ' no array/batch-write counterpart to its read-side ToBitArray - only
    ' single-bit write paths exist internally (WriteBitAsync/
    ' WriteBitWithASingleRequestAsync, confirmed present in the installed
    ' S7netplus 0.20.0 assembly's own method names) - writing N consecutive
    ' bits as one PLC request is not something this library does. Every
    ' other element type IS written as one batched request, the same
    ' DataItem pattern WriteReal/WriteByte/etc. already use for a single
    ' value, just with Count>1 and an array Value.
    Private Sub WriteArrayTag(address As String, declaration As ArrayTypeDeclaration, value As Object)

        Dim elementTypeUpper As String = declaration.ElementType.Trim().ToUpperInvariant()
        Dim db As Integer
        Dim startByte As Integer

        Select Case elementTypeUpper

            Case "BOOL"

                Dim bitOffset As Integer

                If Not TryParseBitAddress(address, db, startByte, bitOffset) Then
                    Throw New NotSupportedException($"Unrecognized BOOL array address format: {address}")
                End If

                Dim boolValues As Boolean() = DirectCast(value, Boolean())

                If boolValues.Length <> declaration.ElementCount Then
                    Throw New ArgumentException($"Expected {declaration.ElementCount} values, got {boolValues.Length}.")
                End If

                ' Absolute bit position (byte*8 + bit) so element i simply
                ' advances by i bits from the array's own first-element bit,
                ' correctly rolling into the next byte whenever an element
                ' would otherwise land on bit 8 - matching how TIA lays 30+
                ' consecutive bits across as many bytes as it takes.
                Dim baseBitPosition As Integer = startByte * 8 + bitOffset

                For i As Integer = 0 To boolValues.Length - 1

                    Dim absoluteBitPosition As Integer = baseBitPosition + i
                    Dim elementByte As Integer = absoluteBitPosition \ 8
                    Dim elementBit As Integer = absoluteBitPosition Mod 8

                    WriteBoolean($"DB{db}.DBX{elementByte}.{elementBit}", boolValues(i))

                Next

            Case "BYTE"

                If Not TryParseFixedWidthAddress(address, "DBB", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized BYTE array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.Byte, declaration.ElementCount, DirectCast(value, Byte()))

            Case "WORD"

                If Not TryParseFixedWidthAddress(address, "DBW", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized WORD array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.Word, declaration.ElementCount, DirectCast(value, UShort()))

            Case "INT"

                If Not TryParseFixedWidthAddress(address, "DBW", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized INT array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.Int, declaration.ElementCount, DirectCast(value, Short()))

            Case "DWORD"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized DWORD array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.DWord, declaration.ElementCount, DirectCast(value, UInteger()))

            Case "DINT", "TIME"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized {elementTypeUpper} array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.DInt, declaration.ElementCount, DirectCast(value, Integer()))

            Case "REAL"

                If Not TryParseFixedWidthAddress(address, "DBD", db, startByte) Then
                    Throw New NotSupportedException($"Unrecognized REAL array address format: {address}")
                End If

                WriteArrayValues(db, startByte, VarType.Real, declaration.ElementCount, DirectCast(value, Single()))

            Case Else

                ' Same not-yet-implemented case as ReadArrayTag - see its
                ' own remarks (STRING array elements need per-element
                ' declared-length address arithmetic this class has never
                ' needed before).
                Throw New NotSupportedException($"Array element type '{declaration.ElementType}' is not supported.")

        End Select

    End Sub

    Private Sub WriteArrayValues(db As Integer, startByte As Integer, varType As VarType, count As Integer, values As Array)

        If values.Length <> count Then
            Throw New ArgumentException($"Expected {count} values, got {values.Length}.")
        End If

        EnsureConnected()

        Dim data As New DataItem With {
                .DataType = DataType.DataBlock,
                .DB = db,
                .StartByteAdr = startByte,
                .VarType = varType,
                .Count = count,
                .Value = values
            }

        SyncLock _plcLock
            _plc.Write(data)
        End SyncLock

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