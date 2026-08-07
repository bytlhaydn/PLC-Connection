Imports System.IO

''' <summary>
''' Sprint 24.3: Backup management settings page implementing ISettingsPage.
''' Integrates with BackupService for loading, validating, applying, and
''' performing backups. Includes folder browsing, manual backup trigger,
''' retention settings, and backup history DataGridView display.
''' </summary>
Public Class BackupSettingsControl
    Implements ISettingsPage

    Private ReadOnly _backupService As BackupService
    Private _lastAppliedSettings As BackupSettings

    Public Sub New(backupService As BackupService)

        InitializeComponent()

        _backupService = backupService

        LoadIntoForm(_backupService.CurrentSettings)
        RefreshBackupHistory()

    End Sub

    Private Sub LoadIntoForm(settings As BackupSettings)

        chkEnabled.Checked = settings.Enabled
        chkBackupOnExit.Checked = settings.BackupOnExit
        txtDirectory.Text = settings.Directory
        numMaxCount.Value = Math.Clamp(settings.MaxBackupCount, numMaxCount.Minimum, numMaxCount.Maximum)

        _lastAppliedSettings = settings
        ClearValidationDisplay()

    End Sub

    Private Function BuildSettingsFromForm() As BackupSettings

        Return New BackupSettings With {
            .Enabled = chkEnabled.Checked,
            .BackupOnExit = chkBackupOnExit.Checked,
            .Directory = txtDirectory.Text.Trim(),
            .MaxBackupCount = CInt(numMaxCount.Value)
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _backupService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _backupService.Save(BuildSettingsFromForm())

        If result.Success Then
            _lastAppliedSettings = _backupService.CurrentSettings
            ClearValidationDisplay()
            RefreshBackupHistory()
        Else
            HighlightInvalid(result.Errors)
        End If

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    Private Sub btnBrowseDirectory_Click(sender As Object, e As EventArgs) Handles btnBrowseDirectory.Click

        If Directory.Exists(txtDirectory.Text.Trim()) Then
            fbdBrowse.SelectedPath = txtDirectory.Text.Trim()
        End If

        If fbdBrowse.ShowDialog() = DialogResult.OK Then
            txtDirectory.Text = fbdBrowse.SelectedPath
        End If

    End Sub

    Private Async Sub btnPerformBackup_Click(sender As Object, e As EventArgs) Handles btnPerformBackup.Click

        Dim errors As List(Of String) = ValidateChanges()
        If errors.Count > 0 Then
            lblStatus.Text = errors(0)
            lblStatus.ForeColor = Color.Firebrick
            Return
        End If

        ' Apply settings first if modified
        ApplyChanges()

        btnPerformBackup.Enabled = False
        lblStatus.Text = LocalizationService.Instance.Translate(StringKeys.StatusTesting)
        lblStatus.ForeColor = SystemColors.ControlText

        Dim result As (Success As Boolean, BackupPath As String, ErrorMessage As String) = (False, "", "")

        Await Task.Run(
            Sub()
                result = _backupService.PerformBackup("ManualUI")
            End Sub)

        btnPerformBackup.Enabled = True

        If result.Success Then
            lblStatus.Text = LocalizationService.Instance.Translate(StringKeys.BackupMsgSuccess)
            lblStatus.ForeColor = Color.SeaGreen
            RefreshBackupHistory()
        Else
            lblStatus.Text = String.Format(LocalizationService.Instance.Translate(StringKeys.BackupMsgFailed), result.ErrorMessage)
            lblStatus.ForeColor = Color.Firebrick
        End If

    End Sub

    Private _lastHistoryList As New List(Of BackupItem)()

    Private Sub btnRefreshHistory_Click(sender As Object, e As EventArgs) Handles btnRefreshHistory.Click

        RefreshBackupHistory()

    End Sub

    Public Sub RefreshBackupHistory()

        dgvHistory.Rows.Clear()

        _lastHistoryList = _backupService.GetBackupHistory()
        For Each item In _lastHistoryList
            Dim rowIndex As Integer = dgvHistory.Rows.Add(item.Name, item.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"), item.FormattedSize)
            dgvHistory.Rows(rowIndex).Tag = item.Path
        Next

    End Sub

    Private Sub btnRestoreBackup_Click(sender As Object, e As EventArgs) Handles btnRestoreBackup.Click

        If dgvHistory.SelectedRows.Count = 0 Then
            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.BackupMsgInvalidBackup),
                LocalizationService.Instance.Translate(StringKeys.CatBackup),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow = dgvHistory.SelectedRows(0)
        Dim selectedPath As String = TryCast(selectedRow.Tag, String)
        Dim selectedName As String = CStr(selectedRow.Cells(0).Value)

        If String.IsNullOrWhiteSpace(selectedPath) OrElse Not Directory.Exists(selectedPath) Then
            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.BackupMsgInvalidBackup),
                LocalizationService.Instance.Translate(StringKeys.CatBackup),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            Return
        End If

        ' 1. Validate backup folder first. Reject if invalid.
        Dim valResult = _backupService.ValidateBackupFolder(selectedPath)
        If Not valResult.IsValid Then
            MessageBox.Show(
                $"{LocalizationService.Instance.Translate(StringKeys.BackupMsgInvalidBackup)}{Environment.NewLine}{valResult.ErrorMessage}",
                LocalizationService.Instance.Translate(StringKeys.CatBackup),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            Return
        End If

        ' 2. Confirm restore with Warning prompt
        Dim confirmFormat As String = LocalizationService.Instance.Translate(StringKeys.BackupMsgConfirmRestore)
        Dim confirmMsg As String = String.Format(confirmFormat, selectedName)

        Dim confirmRes As DialogResult = MessageBox.Show(
            confirmMsg,
            LocalizationService.Instance.Translate(StringKeys.CatBackup),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirmRes <> DialogResult.Yes Then
            Return
        End If

        ' 3. Find main form reference to safely stop runtime services
        Dim mainForm As Form1 = Application.OpenForms.OfType(Of Form1)().FirstOrDefault()
        Dim stopAction As Action = If(mainForm IsNot Nothing, Sub() mainForm.StopAllRuntimeServices(), Nothing)

        btnRestoreBackup.Enabled = False
        lblStatus.Text = LocalizationService.Instance.Translate(StringKeys.StatusTesting)

        Dim result = _backupService.PerformRestore(selectedPath, stopAction)

        btnRestoreBackup.Enabled = True

        If result.Success Then
            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.BackupMsgRestoreSuccess),
                LocalizationService.Instance.Translate(StringKeys.CatBackup),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            Application.Restart()
            Environment.Exit(0)
        Else
            Dim failFormat As String = LocalizationService.Instance.Translate(StringKeys.BackupMsgRestoreFailed)
            lblStatus.Text = String.Format(failFormat, result.ErrorMessage)
            lblStatus.ForeColor = Color.Firebrick
        End If

    End Sub

    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        txtDirectory.BackColor = If(errorText.Contains("directory"), Color.MistyRose, SystemColors.Window)
        numMaxCount.BackColor = If(errorText.Contains("count"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        txtDirectory.BackColor = SystemColors.Window
        numMaxCount.BackColor = SystemColors.Window

        lblValidationError.Text = String.Empty

    End Sub

End Class
