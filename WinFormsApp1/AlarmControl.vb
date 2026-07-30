Public Class AlarmControl

    Private ReadOnly _plcService As PLCService

    Public Sub New(plcService As PLCService)

        InitializeComponent()

        _plcService = plcService

        InitializeGrid()
    End Sub

    Private Sub InitializeGrid()

        dgvAlarms.AutoGenerateColumns = False

        dgvAlarms.AllowUserToAddRows = False

        dgvAlarms.AllowUserToDeleteRows = False

        dgvAlarms.ReadOnly = True

        dgvAlarms.MultiSelect = False

        dgvAlarms.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

    End Sub

    Private Sub AddAlarmRow(alarm As PLCAlarm)

        dgvAlarms.Rows.Add(
        alarm.Time.ToString("HH:mm:ss"),
        alarm.Severity.ToString(),
        alarm.TagName,
        alarm.OldValue,
        alarm.NewValue,
        "Active")

    End Sub


    Private Sub UpdateAlarmStatus(tagName As String)

        For Each row As DataGridViewRow In dgvAlarms.Rows

            If row.Cells("colTag").Value?.ToString() = tagName AndAlso
               row.Cells("colStatus").Value?.ToString() = "Active" Then

                row.Cells("colStatus").Value = "Inactive"

                Exit For

            End If

        Next

    End Sub


End Class