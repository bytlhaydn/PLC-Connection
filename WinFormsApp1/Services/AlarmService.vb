Imports S7.Net

Public Class AlarmService

    Public Event AlarmRaised(alarm As PLCAlarm)
    Public Function DetermineSeverity(tag As PLCTag) As AlarmSeverity

        Select Case tag.Name

            Case "HatNo"
                Return AlarmSeverity.Info

            Case "IstNo"
                Return AlarmSeverity.Info

            Case "PCBaslangicIstNo"
                Return AlarmSeverity.Info

            Case "SeriNo"
                Return AlarmSeverity.Info

            Case "TipKodu"
                Return AlarmSeverity.Info

            Case "IsEmri"
                Return AlarmSeverity.Warning

            Case "RfidVar"
                Return AlarmSeverity.Info

            Case "Harici"
                Return AlarmSeverity.Warning

            Case "OtoCalismaIzni"
                Return AlarmSeverity.Warning

            Case "PaletVar"
                Return AlarmSeverity.Warning

            Case Else
                Return AlarmSeverity.Info

        End Select

    End Function


    Public Function CreateAlarm(tag As PLCTag) As PLCAlarm

        Return New PLCAlarm With {
        .TagName = tag.Name,
        .OldValue = tag.PreviousValue,
        .NewValue = tag.Value,
        .Time = System.DateTime.Now,
        .Severity = DetermineSeverity(tag)
    }

    End Function

    Private Sub RaiseAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = CreateAlarm(tag)

        OnAlarmRaised(alarm)

    End Sub



    Public Sub CheckForAlarms(tags As IEnumerable(Of PLCTag))

        For Each tag As PLCTag In tags

            If tag.PreviousValue IsNot Nothing AndAlso
   Not Equals(tag.PreviousValue, tag.Value) Then

                RaiseAlarm(tag)

            End If

        Next

    End Sub

    Protected Overridable Sub OnAlarmRaised(alarm As PLCAlarm)

        RaiseEvent AlarmRaised(alarm)

    End Sub



End Class
