Imports S7.Net
Imports S7.Net.Types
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

    Public ReadOnly Property ActiveAlarmCount As Integer
        Get
            Return alarmService.ActiveAlarmCount
        End Get
    End Property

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

    Private _initialScanCompleted As Boolean = False
    Private firstReadCompleted As Boolean = False
    Private ReadOnly _pingTimer As New System.Windows.Forms.Timer()

    Private _plcIp As String

    Public ReadOnly Property IsConnected As Boolean



        Get
            Return _plc IsNot Nothing AndAlso _plc.IsConnected
        End Get
    End Property

    Public Function Connect(cpu As CpuType,
                                ip As String,
                                rack As Integer,
                                slot As Integer) As Boolean

        Try

            _plc = New Plc(cpu, ip, rack, slot)
            _plcIp = ip

            _plc.Open()

            If _plc.IsConnected Then

                _pingTimer.Start()

                RaiseEvent Connected()

            End If


            Return _plc.IsConnected

        Catch ex As Exception

            RaiseEvent ErrorOccurred(ex.Message)


            MessageBox.Show(ex.ToString())

            _plc = Nothing

            Return False

        End Try

    End Function

    Public Sub Disconnect()

        Try

            If _plc Is Nothing Then
                Return
            End If

            If _plc.IsConnected Then

                _pingTimer.Stop()

                _plc.Close()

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

        Return CType(_plc.Read(address), Short)

    End Function

    Public Function ReadBoolean(address As String) As Boolean

        EnsureConnected()

        Return CType(_plc.Read(address), Boolean)

    End Function

    Public Function ReadString(db As Integer,
                                   startByte As Integer,
                                   length As Integer) As String

        EnsureConnected()

        Return CType(
                _plc.Read(
                    DataType.DataBlock,
                    db,
                    startByte,
                    VarType.String,
                    length),
                String)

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



    Public Sub WriteTag(tag As PLCTag, value As Object)
        MessageBox.Show(
    $"Writing : {tag.Name} = {value}")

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
        RaiseEvent TagWritten(tag)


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

        _plc.Write(address, value)

    End Sub

    Public Sub WriteBoolean(address As String, value As Boolean)

        EnsureConnected()

        _plc.Write(address, value)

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

        _plc.Write(data)

    End Sub


    Public Sub ReadAllTags(tags As IEnumerable(Of PLCTag))

        For Each tag As PLCTag In tags

            Try

                Dim oldValue = tag.Value

                Dim newValue = ReadTag(tag)

                tag.PreviousValue = oldValue
                tag.Value = newValue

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

        If Not firstReadCompleted Then

            firstReadCompleted = True

        Else

            alarmService.CheckForAlarms(tags)

        End If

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

    Private Sub PingTimer_Tick(sender As Object,
                           e As EventArgs)

        Try

            If String.IsNullOrWhiteSpace(_plcIp) Then Return

            Using ping As New Ping()

                Dim reply As PingReply = ping.Send(_plcIp, 1000)

                If reply.Status = IPStatus.Success Then

                    RaiseEvent PingUpdated($"{reply.RoundtripTime} ms")

                Else

                    RaiseEvent PingUpdated(reply.Status.ToString())

                End If

            End Using

        Catch

            RaiseEvent PingUpdated("--")

        End Try

    End Sub



End Class