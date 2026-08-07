' Sprint 23.3: reads from and writes through CommunicationSettingsService
' only; never touches ApplicationSettingsRepository, SQLite, or PLCService
' directly. Form1 is the only place that reacts to
' CommunicationSettingsService.SettingsChanged and applies a change to the
' live PLCService instance/connect logic, so this class never needs to
' know a PLC is even connected.
Public Class CommunicationSettingsControl
    Implements ISettingsPage

    Private ReadOnly _communicationSettingsService As CommunicationSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to.
    Private _lastAppliedSettings As CommunicationSettings

    Public Sub New(communicationSettingsService As CommunicationSettingsService)

        InitializeComponent()

        _communicationSettingsService = communicationSettingsService

        LoadIntoForm(_communicationSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As CommunicationSettings)

        numConnectionTimeout.Value = Clamp(settings.ConnectionTimeoutMs, numConnectionTimeout)
        numReadTimeout.Value = Clamp(settings.ReadTimeoutMs, numReadTimeout)
        numWriteTimeout.Value = Clamp(settings.WriteTimeoutMs, numWriteTimeout)
        numRetryCount.Value = Clamp(settings.RetryCount, numRetryCount)
        numRetryDelay.Value = Clamp(settings.RetryDelayMs, numRetryDelay)
        chkAutoReconnect.Checked = settings.AutoReconnect

        _lastAppliedSettings = settings
        ClearValidationDisplay()

    End Sub

    Private Shared Function Clamp(value As Integer, control As NumericUpDown) As Decimal

        Return Math.Clamp(value, CInt(control.Minimum), CInt(control.Maximum))

    End Function

    Private Function BuildSettingsFromForm() As CommunicationSettings

        Return New CommunicationSettings With {
            .ConnectionTimeoutMs = CInt(numConnectionTimeout.Value),
            .ReadTimeoutMs = CInt(numReadTimeout.Value),
            .WriteTimeoutMs = CInt(numWriteTimeout.Value),
            .RetryCount = CInt(numRetryCount.Value),
            .RetryDelayMs = CInt(numRetryDelay.Value),
            .AutoReconnect = chkAutoReconnect.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _communicationSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _communicationSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _communicationSettingsService.CurrentSettings
            ClearValidationDisplay()

        Else

            HighlightInvalid(result.Errors)

        End If

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    ' "Highlight invalid fields" - each NumericUpDown that fails validation
    ' turns MistyRose; AutoReconnect is a plain checkbox with no invalid
    ' state, so it is never highlighted.
    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        numConnectionTimeout.BackColor = If(errorText.Contains("Connection Timeout"), Color.MistyRose, SystemColors.Window)
        numReadTimeout.BackColor = If(errorText.Contains("Read Timeout"), Color.MistyRose, SystemColors.Window)
        numWriteTimeout.BackColor = If(errorText.Contains("Write Timeout"), Color.MistyRose, SystemColors.Window)
        numRetryCount.BackColor = If(errorText.Contains("Retry Count"), Color.MistyRose, SystemColors.Window)
        numRetryDelay.BackColor = If(errorText.Contains("Retry Delay"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        numConnectionTimeout.BackColor = SystemColors.Window
        numReadTimeout.BackColor = SystemColors.Window
        numWriteTimeout.BackColor = SystemColors.Window
        numRetryCount.BackColor = SystemColors.Window
        numRetryDelay.BackColor = SystemColors.Window

        lblValidationError.Text = String.Empty

    End Sub

End Class
