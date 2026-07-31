Imports S7.Net

Public Class AlarmService

    Public Event AlarmRaised(alarm As PLCAlarm)
    Public Event AlarmCleared(alarm As PLCAlarm)

    Private ReadOnly activeAlarms As New Dictionary(Of String, PLCAlarm)

    ' CheckForAlarms can be invoked from more than one thread at the same
    ' time (background polling cycle vs. a manual Read/Write triggered from
    ' the UI), and activeAlarms is a plain Dictionary, so every access to it
    ' must be serialized to avoid corrupting alarm state or losing a Clear.
    Private ReadOnly activeAlarmsLock As New Object()

    Public ReadOnly Property CurrentAlarms As IReadOnlyCollection(Of PLCAlarm)
        Get
            SyncLock activeAlarmsLock
                Return New List(Of PLCAlarm)(activeAlarms.Values)
            End SyncLock
        End Get
    End Property

    Public ReadOnly Property ActiveAlarmCount As Integer
        Get
            SyncLock activeAlarmsLock
                Return activeAlarms.Count
            End SyncLock
        End Get
    End Property

    Private ReadOnly severityRules As New Dictionary(Of String, AlarmSeverity) From {
        {"HatNo", AlarmSeverity.Info},
        {"IstNo", AlarmSeverity.Info},
        {"PCBaslangicIstNo", AlarmSeverity.Info},
        {"SeriNo", AlarmSeverity.Info},
        {"TipKodu", AlarmSeverity.Info},
        {"IsEmri", AlarmSeverity.Warning},
        {"RfidVar", AlarmSeverity.Info},
        {"Harici", AlarmSeverity.Warning},
        {"OtoCalismaIzni", AlarmSeverity.Warning},
        {"PaletVar", AlarmSeverity.Warning}
    }

    Private ReadOnly messageRules As New Dictionary(Of String, String) From {
        {"PaletVar", "No pallet detected."},
        {"OtoCalismaIzni", "Automatic operation is not permitted."},
        {"Harici", "External mode is active."},
        {"RfidVar", "RFID tag not detected."}
    }

    Public Function DetermineSeverity(tag As PLCTag) As AlarmSeverity

        Dim severity As AlarmSeverity

        If severityRules.TryGetValue(tag.Name, severity) Then
            Return severity
        End If

        Return AlarmSeverity.Info

    End Function

    Private Function DetermineMessage(tag As PLCTag) As String

        Dim message As String = String.Empty

        If messageRules.TryGetValue(tag.Name, message) Then
            Return message
        End If

        Return $"Alarm detected for tag '{tag.Name}'."

    End Function

    Public Function CreateAlarm(tag As PLCTag) As PLCAlarm

        Return New PLCAlarm With {
            .TagName = tag.Name,
            .Message = DetermineMessage(tag),
            .OldValue = tag.PreviousValue,
            .NewValue = tag.Value,
            .Time = DateTime.Now,
            .Severity = DetermineSeverity(tag),
            .Status = AlarmStatus.Active,
            .ClearedTime = Nothing
        }

    End Function

    Private Sub RaiseAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = Nothing

        SyncLock activeAlarmsLock

            If activeAlarms.ContainsKey(tag.Name) Then
                Return
            End If

            alarm = CreateAlarm(tag)

            activeAlarms.Add(tag.Name, alarm)

        End SyncLock

        OnAlarmRaised(alarm)

    End Sub

    Private Sub ClearAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = Nothing

        SyncLock activeAlarmsLock

            If Not activeAlarms.ContainsKey(tag.Name) Then
                Return
            End If

            alarm = activeAlarms(tag.Name)

            activeAlarms.Remove(tag.Name)

        End SyncLock

        alarm.Status = AlarmStatus.Cleared
        alarm.ClearedTime = DateTime.Now

        OnAlarmCleared(alarm)

    End Sub

    Private Function IsAlarmCondition(tag As PLCTag) As Boolean

        If Not TypeOf tag.Value Is Boolean Then
            Return False
        End If

        Dim value As Boolean = DirectCast(tag.Value, Boolean)

        Select Case tag.Name

            Case "PaletVar"
                Return Not value

            Case "OtoCalismaIzni"
                Return Not value

            Case "Harici"
                Return value

            Case "RfidVar"
                Return Not value

            Case Else
                Return False

        End Select

    End Function



    Public Sub CheckForAlarms(tags As IEnumerable(Of PLCTag))

        For Each tag As PLCTag In tags

            ' İlk okuma ise alarm üretme
            If tag.PreviousValue Is Nothing Then

                tag.PreviousValue = tag.Value
                Continue For

            End If

            If Equals(tag.PreviousValue, tag.Value) Then
                Continue For
            End If

            If IsAlarmCondition(tag) Then
                RaiseAlarm(tag)
            Else
                ClearAlarm(tag)
            End If

        Next

    End Sub

    Protected Overridable Sub OnAlarmRaised(alarm As PLCAlarm)

        RaiseEvent AlarmRaised(alarm)

    End Sub

    Protected Overridable Sub OnAlarmCleared(alarm As PLCAlarm)

        RaiseEvent AlarmCleared(alarm)

    End Sub

End Class