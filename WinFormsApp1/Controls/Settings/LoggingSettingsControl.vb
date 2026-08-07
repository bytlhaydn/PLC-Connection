' Sprint 23.4: reads from and writes through LoggingSettingsService only;
' never touches ApplicationSettingsRepository, SQLite, or LoggingService
' directly. Form1 is the only place that reacts to
' LoggingSettingsService.SettingsChanged and pushes a change onto the
' LoggingService.Instance singleton, so this class never needs to know
' logging is even active.
Public Class LoggingSettingsControl
    Implements ISettingsPage

    Private ReadOnly _loggingSettingsService As LoggingSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to.
    Private _lastAppliedSettings As LoggingSettings

    Public Sub New(loggingSettingsService As LoggingSettingsService)

        InitializeComponent()

        _loggingSettingsService = loggingSettingsService

        cboLogLevel.Items.Clear()
        For Each level As LogLevel In [Enum].GetValues(Of LogLevel)()
            cboLogLevel.Items.Add(level)
        Next

        LoadIntoForm(_loggingSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As LoggingSettings)

        chkFileLoggingEnabled.Checked = settings.FileLoggingEnabled
        cboLogLevel.SelectedItem = settings.LogLevel
        numMaxLogFileSize.Value = Math.Clamp(settings.MaxLogFileSizeMB, CInt(numMaxLogFileSize.Minimum), CInt(numMaxLogFileSize.Maximum))
        numMaxLogFiles.Value = Math.Clamp(settings.MaxLogFiles, CInt(numMaxLogFiles.Minimum), CInt(numMaxLogFiles.Maximum))
        chkAutoFlush.Checked = settings.AutoFlush

        _lastAppliedSettings = settings
        ClearValidationDisplay()

    End Sub

    Private Function BuildSettingsFromForm() As LoggingSettings

        Return New LoggingSettings With {
            .FileLoggingEnabled = chkFileLoggingEnabled.Checked,
            .LogLevel = If(TypeOf cboLogLevel.SelectedItem Is LogLevel, CType(cboLogLevel.SelectedItem, LogLevel), LogLevel.Trace),
            .MaxLogFileSizeMB = CInt(numMaxLogFileSize.Value),
            .MaxLogFiles = CInt(numMaxLogFiles.Value),
            .AutoFlush = chkAutoFlush.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _loggingSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _loggingSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _loggingSettingsService.CurrentSettings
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

        numMaxLogFileSize.BackColor = If(errorText.Contains("Log File Size"), Color.MistyRose, SystemColors.Window)
        numMaxLogFiles.BackColor = If(errorText.Contains("Log Files"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        numMaxLogFileSize.BackColor = SystemColors.Window
        numMaxLogFiles.BackColor = SystemColors.Window

        lblValidationError.Text = String.Empty

    End Sub

End Class
