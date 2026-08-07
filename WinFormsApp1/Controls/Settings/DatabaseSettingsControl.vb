' Sprint 23.5: reads from and writes through DatabaseSettingsService only;
' never touches ApplicationSettingsRepository, SQLite, DatabaseManager, or
' any retention repository directly. Database Path is always display-only -
' BuildSettingsFromForm() never reads it back off the label, so there is no
' path for this control to accidentally "save" a database path.
Public Class DatabaseSettingsControl
    Implements ISettingsPage

    Private ReadOnly _databaseSettingsService As DatabaseSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to.
    Private _lastAppliedSettings As DatabaseSettings

    Public Sub New(databaseSettingsService As DatabaseSettingsService)

        InitializeComponent()

        _databaseSettingsService = databaseSettingsService

        LoadIntoForm(_databaseSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As DatabaseSettings)

        lblDatabasePathValue.Text = settings.DatabasePath

        chkAutomaticCleanupEnabled.Checked = settings.AutomaticCleanupEnabled

        numMaxRuntimeHistoryRecords.Value = Clamp(settings.MaxRuntimeHistoryRecords, numMaxRuntimeHistoryRecords)
        numMaxTagReadHistoryRecords.Value = Clamp(settings.MaxTagReadHistoryRecords, numMaxTagReadHistoryRecords)
        numMaxTagWriteHistoryRecords.Value = Clamp(settings.MaxTagWriteHistoryRecords, numMaxTagWriteHistoryRecords)

        chkWalModeEnabled.Checked = settings.WalModeEnabled
        chkForeignKeysEnabled.Checked = settings.ForeignKeysEnabled

        _lastAppliedSettings = settings
        ClearValidationDisplay()

    End Sub

    Private Shared Function Clamp(value As Integer, control As NumericUpDown) As Decimal

        Return Math.Clamp(value, CInt(control.Minimum), CInt(control.Maximum))

    End Function

    Private Function BuildSettingsFromForm() As DatabaseSettings

        Return New DatabaseSettings With {
            .DatabasePath = _lastAppliedSettings.DatabasePath,
            .AutomaticCleanupEnabled = chkAutomaticCleanupEnabled.Checked,
            .MaxRuntimeHistoryRecords = CInt(numMaxRuntimeHistoryRecords.Value),
            .MaxTagReadHistoryRecords = CInt(numMaxTagReadHistoryRecords.Value),
            .MaxTagWriteHistoryRecords = CInt(numMaxTagWriteHistoryRecords.Value),
            .WalModeEnabled = chkWalModeEnabled.Checked,
            .ForeignKeysEnabled = chkForeignKeysEnabled.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _databaseSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _databaseSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _databaseSettingsService.CurrentSettings
            lblDatabasePathValue.Text = _lastAppliedSettings.DatabasePath
            ClearValidationDisplay()

        Else

            HighlightInvalid(result.Errors)

        End If

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        numMaxRuntimeHistoryRecords.BackColor = If(errorText.Contains("Runtime History"), Color.MistyRose, SystemColors.Window)
        numMaxTagReadHistoryRecords.BackColor = If(errorText.Contains("Tag Read History"), Color.MistyRose, SystemColors.Window)
        numMaxTagWriteHistoryRecords.BackColor = If(errorText.Contains("Tag Write History"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        numMaxRuntimeHistoryRecords.BackColor = SystemColors.Window
        numMaxTagReadHistoryRecords.BackColor = SystemColors.Window
        numMaxTagWriteHistoryRecords.BackColor = SystemColors.Window

        lblValidationError.Text = String.Empty

    End Sub

End Class
