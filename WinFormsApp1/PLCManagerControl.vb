' PLC Manager page (Sprint 14.2, extended through Sprint 14.6). Structured
' the same way TagManagerControl was in Sprint 11.1: a single grid
' populated from a repository via one PopulatePlcList() method, and a
' bottom button row with every action already present. Add/Edit/Delete/
' Connect/Disconnect/Start Polling/Stop Polling are all wired now.
Public Class PLCManagerControl

    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _statusService As PLCStatusService
    Private ReadOnly _recoveryManager As PLCRecoveryManager

    Public Sub New(plcConfigurationRepository As PLCConfigurationRepository,
                    connectionManager As PLCConnectionManager,
                    pollingManager As PLCPollingManager,
                    statusService As PLCStatusService,
                    recoveryManager As PLCRecoveryManager)

        InitializeComponent()

        _plcConfigurationRepository = plcConfigurationRepository
        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _statusService = statusService
        _recoveryManager = recoveryManager

        PopulatePlcList()

    End Sub

    ' Manual population from PLCConfigurationRepository - no DataBinding,
    ' matching TagManagerControl's own PopulateFromRepository(). Reused
    ' as-is after every Add/Edit/Delete/Connect/Disconnect/Start Polling/
    ' Stop Polling; no second refresh method exists. The Connection and
    ' Polling columns are read live from PLCConnectionManager/
    ' PLCPollingManager each time this runs, so neither is ever stale.
    Private Sub PopulatePlcList()

        dgvPlcs.Rows.Clear()

        For Each config As PLCConfiguration In _plcConfigurationRepository.GetAll()

            Dim session As PLCPollingSession = _pollingManager.GetPolling(config.Id)

            Dim pollingStatusText As String = If(_pollingManager.IsPolling(config.Id), LocalizationService.Instance.Translate(StringKeys.StatusRunning), LocalizationService.Instance.Translate(StringKeys.StatusStopped))
            Dim intervalText As String = If(session IsNot Nothing, $"{session.Interval} ms", "--")

            Dim rowIndex As Integer = dgvPlcs.Rows.Add(
                config.Name,
                config.IPAddress,
                config.Rack,
                config.Slot,
                config.CpuType,
                config.Description,
                If(config.Enabled, LocalizationService.Instance.Translate(StringKeys.StatusEnabled), LocalizationService.Instance.Translate(StringKeys.StatusDisabled)),
                If(_connectionManager.IsConnected(config.Id), LocalizationService.Instance.Translate(StringKeys.StatusConnected), LocalizationService.Instance.Translate(StringKeys.StatusDisconnected)),
                pollingStatusText,
                intervalText)

            dgvPlcs.Rows(rowIndex).Tag = config

        Next

    End Sub

    Private Sub btnAddPlc_Click(sender As Object, e As EventArgs) Handles btnAddPlc.Click

        Using editor As New PLCEditorForm(_plcConfigurationRepository)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _plcConfigurationRepository.Add(editor.ResultConfiguration)

                LoggingService.Instance.LogInfo(
                    $"PLC configuration added: {editor.ResultConfiguration.Name} ({editor.ResultConfiguration.IPAddress}).",
                    "PLCConfigurationRepository")

                PopulatePlcList()

            End If

        End Using

    End Sub

    Private Sub btnEditPlc_Click(sender As Object, e As EventArgs) Handles btnEditPlc.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedConfig As PLCConfiguration = TryCast(dgvPlcs.SelectedRows(0).Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        Using editor As New PLCEditorForm(_plcConfigurationRepository)

            editor.LoadConfiguration(selectedConfig)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _plcConfigurationRepository.Update(editor.ResultConfiguration)

                LoggingService.Instance.LogInfo(
                    $"PLC configuration updated: {editor.ResultConfiguration.Name} ({editor.ResultConfiguration.IPAddress}).",
                    "PLCConfigurationRepository")

                PopulatePlcList()

            End If

        End Using

    End Sub

    ' Shares the "no selection" check with btnEditPlc_Click's pattern
    ' (same message, same early Return) rather than inventing a second
    ' selection-checking approach.
    Private Sub btnDeletePlc_Click(sender As Object, e As EventArgs) Handles btnDeletePlc.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedConfig As PLCConfiguration = TryCast(dgvPlcs.SelectedRows(0).Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        ' IsConnected is always False until Sprint 14.5 (Connect Multiple
        ' PLCs) starts setting it - this check is already correct and
        ' complete for that future sprint without touching this method.
        If selectedConfig.IsConnected Then

            LoggingService.Instance.LogWarning(
                $"Delete failed: '{selectedConfig.Name}' is currently connected.", "PLCConfigurationRepository")

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.PlcMgrPlcCurrentlyConnected) & vbCrLf & vbCrLf &
                LocalizationService.Instance.Translate(StringKeys.PlcMgrDisconnectBeforeDeleting),
                LocalizationService.Instance.Translate(StringKeys.PlcMgrDeletePlcTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        Dim confirm As DialogResult = MessageBox.Show(
            String.Format(LocalizationService.Instance.Translate(StringKeys.PlcMgrConfirmDeleteFormat), selectedConfig.Name),
            LocalizationService.Instance.Translate(StringKeys.PlcMgrDeletePlcTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirm = DialogResult.No Then

            LoggingService.Instance.LogInfo($"PLC deletion cancelled: {selectedConfig.Name}.", "PLCConfigurationRepository")
            Return

        End If

        _plcConfigurationRepository.Delete(selectedConfig.Id)

        LoggingService.Instance.LogInfo(
            $"PLC configuration deleted: {selectedConfig.Name} ({selectedConfig.IPAddress}).", "PLCConfigurationRepository")

        PopulatePlcList()

    End Sub

    ' Shares the same "no selection" check as Edit/Delete rather than
    ' inventing a fourth selection-checking approach.
    Private Sub btnConnectPlc_Click(sender As Object, e As EventArgs) Handles btnConnectPlc.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedRow As DataGridViewRow = dgvPlcs.SelectedRows(0)
        Dim selectedConfig As PLCConfiguration = TryCast(selectedRow.Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        ' PLCConnectionManager.Connect() is synchronous (matching how
        ' Form1's own manual Connect button already calls PLCService.
        ' Connect() directly on the UI thread), so this row is briefly
        ' shown as "Connecting..." and repainted before the blocking call,
        ' giving the user visible feedback without introducing polling or
        ' a background thread.
        selectedRow.Cells(colPlcConnection.Index).Value = LocalizationService.Instance.Translate(StringKeys.StatusConnecting)
        dgvPlcs.Refresh()

        Dim connected As Boolean = _connectionManager.Connect(selectedConfig.Id)

        If Not connected Then

            MessageBox.Show(
                String.Format(LocalizationService.Instance.Translate(StringKeys.PlcMgrFailedToConnectFormat), selectedConfig.Name),
                LocalizationService.Instance.Translate(StringKeys.PlcMgrConnectPlcTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

        PopulatePlcList()

    End Sub

    Private Sub btnDisconnectPlc_Click(sender As Object, e As EventArgs) Handles btnDisconnectPlc.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedConfig As PLCConfiguration = TryCast(dgvPlcs.SelectedRows(0).Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        ' A manual, deliberate disconnect should not be immediately undone
        ' by an in-progress auto-recovery attempt for the same PLC.
        _recoveryManager.StopRecovery(selectedConfig.Id)

        _connectionManager.Disconnect(selectedConfig.Id)

        PopulatePlcList()

    End Sub

    ' The connected check happens here too (in addition to inside
    ' PLCPollingManager.StartPolling itself) purely to show the specific,
    ' required message for this exact scenario - PLCPollingManager remains
    ' the actual authority that refuses to start polling for a
    ' disconnected PLC regardless of what this handler does.
    Private Sub btnStartPolling_Click(sender As Object, e As EventArgs) Handles btnStartPolling.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedConfig As PLCConfiguration = TryCast(dgvPlcs.SelectedRows(0).Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        If Not _connectionManager.IsConnected(selectedConfig.Id) Then

            MessageBox.Show(
                String.Format(LocalizationService.Instance.Translate(StringKeys.PlcMgrNotConnectedFormat), selectedConfig.Name) & vbCrLf & vbCrLf &
                LocalizationService.Instance.Translate(StringKeys.PlcMgrConnectBeforePolling),
                LocalizationService.Instance.Translate(StringKeys.PlcMgrStartPollingTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        Dim started As Boolean = _pollingManager.StartPolling(selectedConfig.Id)

        If Not started Then

            MessageBox.Show(
                String.Format(LocalizationService.Instance.Translate(StringKeys.PlcMgrFailedToStartPollingFormat), selectedConfig.Name),
                LocalizationService.Instance.Translate(StringKeys.PlcMgrStartPollingTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

        PopulatePlcList()

    End Sub

    Private Sub btnStopPolling_Click(sender As Object, e As EventArgs) Handles btnStopPolling.Click

        If dgvPlcs.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.PlcMgrSelectPlc))
            Return

        End If

        Dim selectedConfig As PLCConfiguration = TryCast(dgvPlcs.SelectedRows(0).Tag, PLCConfiguration)

        If selectedConfig Is Nothing Then
            Return
        End If

        _pollingManager.StopPolling(selectedConfig.Id)

        PopulatePlcList()

    End Sub

    ' Sprint 14.8: opens the read-only status dashboard - PLCStatusService
    ' only ever reads PLCConnectionManager/PLCPollingManager/TagRepository,
    ' so opening this dialog never connects/disconnects or starts/stops
    ' polling for any PLC.
    Private Sub btnPlcStatus_Click(sender As Object, e As EventArgs) Handles btnPlcStatus.Click

        Using dashboard As New PLCStatusDashboardForm(_statusService, _recoveryManager)

            dashboard.ShowDialog(Me)

        End Using

    End Sub

End Class
