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

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - counts come straight from the same repository/managers
    ' PopulatePlcList() already reads, refreshed alongside it, never a
    ' second tracking mechanism.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(plcConfigurationRepository As PLCConfigurationRepository,
                    connectionManager As PLCConnectionManager,
                    pollingManager As PLCPollingManager,
                    statusService As PLCStatusService,
                    recoveryManager As PLCRecoveryManager)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _plcConfigurationRepository = plcConfigurationRepository
        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _statusService = statusService
        _recoveryManager = recoveryManager

        InitializeGrid()
        BuildKpiBar()
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        ' PLC Monitor / PLC Manager Connection Sync fix: refreshes the grid
        ' whenever this same PLCConnectionManager reports a Connect/
        ' Disconnect from anywhere - PLC Monitor's own Connect/Disconnect
        ' buttons (via PLCConnectionManager.RegisterExternalConnection/
        ' Disconnect), the recovery watchdog, or this page's own buttons -
        ' instead of only refreshing reactively after this page's own clicks.
        AddHandler _connectionManager.Connected, AddressOf ConnectionManager_Connected
        AddHandler _connectionManager.Disconnected, AddressOf ConnectionManager_Disconnected

        PopulatePlcList()

    End Sub

    Private Sub ConnectionManager_Connected(plcId As Guid)

        If InvokeRequired Then
            Invoke(Sub() ConnectionManager_Connected(plcId))
            Return
        End If

        PopulatePlcList()

    End Sub

    Private Sub ConnectionManager_Disconnected(plcId As Guid)

        If InvokeRequired Then
            Invoke(Sub() ConnectionManager_Disconnected(plcId))
            Return
        End If

        PopulatePlcList()

    End Sub

    ' Every action button sits on its own colored background now (see
    ' PLCManagerControl.Designer.vb), so - same fix every other colored-
    ' button page this session uses - each icon is requested with an
    ' explicit white TintColor instead of IconService's default theme-
    ' foreground color, which would be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnAddPlc, IconType.ActionAdd, options)
        ApplyButtonIcon(btnEditPlc, IconType.ActionEdit, options)
        ApplyButtonIcon(btnDeletePlc, IconType.ActionDelete, options)
        ApplyButtonIcon(btnConnectPlc, IconType.PlcConnect, options)
        ApplyButtonIcon(btnDisconnectPlc, IconType.PlcDisconnect, options)
        ApplyButtonIcon(btnStartPolling, IconType.ActionPlay, options)
        ApplyButtonIcon(btnStopPolling, IconType.ActionStop, options)
        ApplyButtonIcon(btnPlcStatus, IconType.StatusInfo, options)

    End Sub

    Private Sub ApplyButtonIcon(btn As Button, iconType As IconType, options As IconOptions)

        btn.Image = IconService.Instance.GetIcon(iconType, options)
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

    End Sub

    ' -----------------------------------------------------------------
    ' Grid styling (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub InitializeGrid()

        dgvPlcs.EnableHeadersVisualStyles = False
        dgvPlcs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvPlcs.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvPlcs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvPlcs.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvPlcs.ColumnHeadersHeight = 36
        dgvPlcs.RowTemplate.Height = 32
        dgvPlcs.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvPlcs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvPlcs.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvPlcs.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvPlcs.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Function RowZebraColor(rowIndex As Integer) As Color

        Return If(rowIndex Mod 2 = 0, Color.White, Color.FromArgb(247, 249, 252))

    End Function

    Private Sub dgvPlcs_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPlcs.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvPlcs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvPlcs_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPlcs.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvPlcs.Rows.Count Then
            dgvPlcs.Rows(e.RowIndex).DefaultCellStyle.BackColor = RowZebraColor(e.RowIndex)
        End If

    End Sub

    ' Colors the Enabled/Connection/Polling cells from the underlying
    ' PLCConfiguration/manager state (never from the already-localized
    ' display string), so this stays correct regardless of the active UI
    ' language.
    Private Sub ApplyRowStyle(row As DataGridViewRow, rowIndex As Integer, config As PLCConfiguration)

        row.DefaultCellStyle.BackColor = RowZebraColor(rowIndex)

        row.Cells(colPlcStatus.Index).Style.ForeColor = If(config.Enabled, Color.SeaGreen, Color.Gray)
        row.Cells(colPlcStatus.Index).Style.Font = New Font(dgvPlcs.Font, If(config.Enabled, FontStyle.Bold, FontStyle.Italic))

        row.Cells(colPlcConnection.Index).Style.ForeColor = If(_connectionManager.IsConnected(config.Id), Color.SeaGreen, Color.Firebrick)
        row.Cells(colPlcConnection.Index).Style.Font = New Font(dgvPlcs.Font, FontStyle.Bold)

        Dim isPolling As Boolean = _pollingManager.IsPolling(config.Id)
        row.Cells(colPlcPollingStatus.Index).Style.ForeColor = If(isPolling, Color.RoyalBlue, Color.Gray)
        row.Cells(colPlcPollingStatus.Index).Style.Font = New Font(dgvPlcs.Font, If(isPolling, FontStyle.Bold, FontStyle.Regular))

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 3
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next

        AddKpiTile(table, 0, "PlcMgrKpiTotal", "Total PLCs", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "PlcMgrKpiConnected", "Connected", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 2, "PlcMgrKpiDisconnected", "Disconnected", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 3, "PlcMgrKpiPolling", "Polling Active", Color.RoyalBlue, Color.FromArgb(235, 242, 255))

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 0, 6, 0)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 22,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, 0)
        _kpiValues(captionFallback) = valueLbl

    End Sub

    Private Sub RefreshKpiBar()

        Dim allConfigs As IReadOnlyList(Of PLCConfiguration) = _plcConfigurationRepository.GetAll()

        Dim total As Integer = allConfigs.Count
        Dim connectedCount As Integer = 0
        Dim pollingCount As Integer = 0

        For Each config As PLCConfiguration In allConfigs

            If _connectionManager.IsConnected(config.Id) Then
                connectedCount += 1
            End If

            If _pollingManager.IsPolling(config.Id) Then
                pollingCount += 1
            End If

        Next

        SetKpiValue("Total PLCs", total.ToString())
        SetKpiValue("Connected", connectedCount.ToString())
        SetKpiValue("Disconnected", (total - connectedCount).ToString())
        SetKpiValue("Polling Active", pollingCount.ToString())

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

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

            ApplyRowStyle(dgvPlcs.Rows(rowIndex), rowIndex, config)

        Next

        RefreshKpiBar()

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
