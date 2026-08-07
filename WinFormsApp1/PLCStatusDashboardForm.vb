' Sprint 14.8: read-only dashboard over PLCStatusService.BuildStatusReport().
' "Refresh Status" only re-runs the report and repopulates the grid/summary
' labels - it never reconnects a PLC or restarts/stops polling, since
' PLCStatusService itself never touches PLCConnectionManager/
' PLCPollingManager beyond reading their current state.
Public Class PLCStatusDashboardForm

    Private ReadOnly _statusService As PLCStatusService

    ' Sprint 14.9: recovery info is combined with PLCStatusService's report
    ' purely at render time - PLCStatusInfo/PLCStatusReport (Sprint 14.8)
    ' are left untouched, so this is the only place the two read-only
    ' sources are joined.
    Private ReadOnly _recoveryManager As PLCRecoveryManager

    Public Sub New(statusService As PLCStatusService, recoveryManager As PLCRecoveryManager)

        InitializeComponent()

        _statusService = statusService
        _recoveryManager = recoveryManager

        PopulateStatus()

    End Sub

    Private Sub PopulateStatus()

        Try

            Dim report As PLCStatusReport = _statusService.BuildStatusReport()

            dgvStatus.Rows.Clear()

            For Each status As PLCStatusInfo In report.Statuses

                Dim recoverySession As PLCRecoverySession = _recoveryManager.GetRecoverySession(status.PLCId)

                Dim recoveryText As String = If(recoverySession Is Nothing, "N/A",
                    If(recoverySession.IsRecovering, "Recovering", recoverySession.LastRecoveryResult))

                Dim attemptsText As String = If(recoverySession Is Nothing, "N/A", recoverySession.RecoveryAttempts.ToString())

                Dim lastRecoveryText As String = If(recoverySession IsNot Nothing AndAlso recoverySession.LastRecoveryTime.HasValue,
                    recoverySession.LastRecoveryTime.Value.ToString("g"), "N/A")

                dgvStatus.Rows.Add(
                    status.PLCName,
                    status.ConnectionStatus,
                    status.PollingStatus,
                    $"{status.AssignedTagCount} / {status.TagCount}",
                    If(status.PollingInterval.HasValue, $"{status.PollingInterval.Value} ms", "N/A"),
                    If(status.Uptime.HasValue, FormatUptime(status.Uptime.Value), "N/A"),
                    If(status.LastReadTime.HasValue, status.LastReadTime.Value.ToString("g"), "N/A"),
                    If(status.LastWriteTime.HasValue, status.LastWriteTime.Value.ToString("g"), "N/A"),
                    If(String.IsNullOrEmpty(status.LastError), "N/A", status.LastError),
                    recoveryText,
                    attemptsText,
                    lastRecoveryText)

            Next

            lblTotalSummary.Text = $"Total PLCs: {report.PLCCount}"
            lblConnectedSummary.Text = $"Connected: {report.ConnectedCount}"
            lblDisconnectedSummary.Text = $"Disconnected: {report.DisconnectedCount}"
            lblPollingSummary.Text = $"Polling: {report.PollingCount}"
            lblFaultSummary.Text = $"Fault: {report.FaultCount}"

            LoggingService.Instance.LogInfo("Status refresh completed.", "PLCStatusDashboardForm")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Status refresh failed: {ex.Message}", "PLCStatusDashboardForm")

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.PlcDashRefreshFailed) & vbCrLf & vbCrLf & ex.Message,
                LocalizationService.Instance.Translate(StringKeys.PlcDashRefreshStatusTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    Private Function FormatUptime(uptime As TimeSpan) As String

        Return $"{CInt(uptime.TotalHours)}h {uptime.Minutes}m {uptime.Seconds}s"

    End Function

    Private Sub btnRefreshStatus_Click(sender As Object, e As EventArgs) Handles btnRefreshStatus.Click

        PopulateStatus()

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
