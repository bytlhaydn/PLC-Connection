Public Class AlarmControl

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _settingsService As SettingsService

    Private lastAlarmTime As DateTime?
    Private _maxAlarmHistory As Integer = 500

    Public Sub New(plcService As PLCService, settingsService As SettingsService)

        InitializeComponent()

        _plcService = plcService
        _settingsService = settingsService

        InitializeGrid()

        RefreshMaxHistoryFromSettings()

        AddHandler _plcService.AlarmRaised, AddressOf PlcService_AlarmRaised
        AddHandler _plcService.AlarmCleared, AddressOf PlcService_AlarmCleared

        ' This page is Docked in/out of pnlContent rather than reconstructed
        ' per visit, so pick up a changed Maximum Alarm History setting each
        ' time the operator navigates back to it.
        AddHandler Me.VisibleChanged, AddressOf AlarmControl_VisibleChanged

    End Sub

    Private Sub AlarmControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            RefreshMaxHistoryFromSettings()
            TrimToMaxHistory()
        End If

    End Sub

    Private Sub RefreshMaxHistoryFromSettings()

        _maxAlarmHistory = Math.Max(1, _settingsService.Load().MaxAlarmHistory)

    End Sub

    Private Sub InitializeGrid()

        dgvAlarms.AutoGenerateColumns = False

        dgvAlarms.AllowUserToAddRows = False

        dgvAlarms.AllowUserToDeleteRows = False

        dgvAlarms.ReadOnly = True

        dgvAlarms.MultiSelect = False

        dgvAlarms.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        UpdateSummary()

    End Sub

    Private Sub PlcService_AlarmRaised(alarm As PLCAlarm)

        If InvokeRequired Then
            Invoke(Sub() PlcService_AlarmRaised(alarm))
            Return
        End If

        AddAlarmRow(alarm)

        lastAlarmTime = alarm.Time

        TrimToMaxHistory()

        UpdateSummary()

    End Sub

    Private Sub PlcService_AlarmCleared(alarm As PLCAlarm)

        If InvokeRequired Then
            Invoke(Sub() PlcService_AlarmCleared(alarm))
            Return
        End If

        MarkRowCleared(alarm)

        TrimToMaxHistory()

        UpdateSummary()

    End Sub

    Private Sub AddAlarmRow(alarm As PLCAlarm)

        Dim rowIndex As Integer = dgvAlarms.Rows.Add(
            alarm.Time.ToString("HH:mm:ss"),
            alarm.Severity.ToString(),
            alarm.Status.ToString(),
            alarm.TagName,
            alarm.Message,
            alarm.OldValue,
            alarm.NewValue)

        Dim row As DataGridViewRow = dgvAlarms.Rows(rowIndex)

        ' Keep a reference to the exact alarm instance this row represents,
        ' so the matching AlarmCleared event updates this same row instead
        ' of creating a new one.
        row.Tag = alarm

        ApplyRowColor(row, alarm.Status)

        dgvAlarms.FirstDisplayedScrollingRowIndex = rowIndex

    End Sub

    Private Sub MarkRowCleared(alarm As PLCAlarm)

        For Each row As DataGridViewRow In dgvAlarms.Rows

            If ReferenceEquals(row.Tag, alarm) Then

                row.Cells("colStatus").Value = alarm.Status.ToString()

                ApplyRowColor(row, alarm.Status)

                Exit For

            End If

        Next

    End Sub

    ' Rows are added oldest-to-newest in insertion order (Rows.Add appends),
    ' so the oldest row is always at index 0. Active alarms must never be
    ' removed, so this walks forward from the oldest row and removes the
    ' first Cleared one it finds rather than assuming index 0 is safe to
    ' drop.
    Private Sub TrimToMaxHistory()

        While dgvAlarms.Rows.Count > _maxAlarmHistory

            Dim removedOne As Boolean = False

            For i As Integer = 0 To dgvAlarms.Rows.Count - 1

                Dim alarm As PLCAlarm = TryCast(dgvAlarms.Rows(i).Tag, PLCAlarm)

                If alarm IsNot Nothing AndAlso alarm.Status = AlarmStatus.Cleared Then

                    dgvAlarms.Rows.RemoveAt(i)
                    removedOne = True
                    Exit For

                End If

            Next

            If Not removedOne Then
                ' Every remaining row is Active - nothing left that is
                ' safe to remove, even though we're still over the cap.
                Exit While
            End If

        End While

    End Sub

    Private Sub ApplyRowColor(row As DataGridViewRow, status As AlarmStatus)

        Select Case status

            Case AlarmStatus.Active
                row.DefaultCellStyle.BackColor = Color.LightPink

            Case AlarmStatus.Cleared
                row.DefaultCellStyle.BackColor = Color.LightGreen

        End Select

    End Sub

    Private Sub UpdateSummary()

        lblActiveAlarmCountValue.Text = _plcService.ActiveAlarmCount.ToString()

        lblLastAlarmTimeValue.Text =
            If(lastAlarmTime.HasValue, lastAlarmTime.Value.ToString("HH:mm:ss"), "--")

    End Sub

End Class
