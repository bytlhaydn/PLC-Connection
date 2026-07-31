Public Class LogsControl

    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _settingsService As SettingsService

    Private _maxLogEntries As Integer = 1000

    Public Sub New(loggingService As LoggingService, settingsService As SettingsService)

        InitializeComponent()

        _loggingService = loggingService
        _settingsService = settingsService

        InitializeGrid()

        RefreshMaxEntriesFromSettings()

        AddHandler _loggingService.LogGenerated, AddressOf LoggingService_LogGenerated

        ' This page is Docked in/out of pnlContent rather than reconstructed
        ' per visit, so pick up a changed Maximum Log Entries setting each
        ' time the operator actually navigates back to it.
        AddHandler Me.VisibleChanged, AddressOf LogsControl_VisibleChanged

    End Sub

    Private Sub LogsControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            RefreshMaxEntriesFromSettings()
            TrimToMaxEntries()
        End If

    End Sub

    Private Sub RefreshMaxEntriesFromSettings()

        _maxLogEntries = Math.Max(1, _settingsService.Load().MaxLogEntries)

    End Sub

    Private Sub InitializeGrid()

        dgvLogs.AutoGenerateColumns = False

    End Sub

    Private Sub LoggingService_LogGenerated(entry As LogEntry)

        If InvokeRequired Then
            Invoke(Sub() LoggingService_LogGenerated(entry))
            Return
        End If

        AddLogRow(entry)

    End Sub

    Private Sub AddLogRow(entry As LogEntry)

        dgvLogs.Rows.Insert(
            0,
            entry.Time.ToString("HH:mm:ss"),
            entry.Severity.ToString(),
            entry.Source,
            entry.Message)

        ApplyRowColor(dgvLogs.Rows(0), entry.Severity)

        TrimToMaxEntries()

    End Sub

    Private Sub ApplyRowColor(row As DataGridViewRow, level As LogLevel)

        Select Case level

            Case LogLevel.Info
                row.DefaultCellStyle.BackColor = Color.White

            Case LogLevel.Warning
                row.DefaultCellStyle.BackColor = Color.Yellow

            Case LogLevel.Error, LogLevel.Critical
                row.DefaultCellStyle.BackColor = Color.LightPink

            Case Else
                row.DefaultCellStyle.BackColor = Color.White

        End Select

    End Sub

    Private Sub TrimToMaxEntries()

        ' Newest entries are inserted at index 0, so the oldest ones
        ' accumulate at the bottom of the grid once the cap is exceeded.
        While dgvLogs.Rows.Count > _maxLogEntries

            dgvLogs.Rows.RemoveAt(dgvLogs.Rows.Count - 1)

        End While

    End Sub

End Class
