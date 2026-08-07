' Sprint 23.2: the first functional Settings page beyond General - reads
' from and writes through PollingSettingsService only; never touches
' ApplicationSettingsRepository, SQLite, or PollingService directly. Form1
' is the only place that reacts to PollingSettingsService.SettingsChanged
' and applies a change to the live PollingService instance, so this class
' never needs to know polling is even running.
Public Class PollingSettingsControl
    Implements ISettingsPage

    Private ReadOnly _pollingSettingsService As PollingSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to. Never mutated by the form controls themselves,
    ' only replaced wholesale after a successful ApplyChanges().
    Private _lastAppliedSettings As PollingSettings

    Public Sub New(pollingSettingsService As PollingSettingsService)

        InitializeComponent()

        _pollingSettingsService = pollingSettingsService

        LoadIntoForm(_pollingSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As PollingSettings)

        chkPollingEnabled.Checked = settings.PollingEnabled
        numPollingInterval.Value = Math.Clamp(settings.PollingIntervalMs, CInt(numPollingInterval.Minimum), CInt(numPollingInterval.Maximum))
        chkAutoStartPolling.Checked = settings.AutoStartPolling
        chkPauseWhenDisconnected.Checked = settings.PauseWhenDisconnected

        _lastAppliedSettings = settings
        ClearValidationDisplay()

    End Sub

    Private Function BuildSettingsFromForm() As PollingSettings

        Return New PollingSettings With {
            .PollingEnabled = chkPollingEnabled.Checked,
            .PollingIntervalMs = CInt(numPollingInterval.Value),
            .AutoStartPolling = chkAutoStartPolling.Checked,
            .PauseWhenDisconnected = chkPauseWhenDisconnected.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _pollingSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _pollingSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _pollingSettingsService.CurrentSettings
            ClearValidationDisplay()

        Else

            HighlightInvalid(result.Errors)

        End If

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    ' "Highlight invalid fields" - the interval field is the only one that
    ' can currently fail validation (the three checkboxes have no invalid
    ' state), so highlighting is scoped to it rather than a generic
    ' per-field mapping this sprint doesn't need yet.
    Private Sub HighlightInvalid(errors As List(Of String))

        numPollingInterval.BackColor = Color.MistyRose
        lblValidationError.Text = String.Join(" ", errors)

    End Sub

    Private Sub ClearValidationDisplay()

        numPollingInterval.BackColor = SystemColors.Window
        lblValidationError.Text = String.Empty

    End Sub

End Class
