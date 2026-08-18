' Faz 3: reads from and writes through EmailSettingsService only. Still
' implements ISettingsPage (kept for the same Validate/Apply/Discard
' contract, and so nothing else needs to know this isn't hosted inside
' SettingsControl anymore), but now that this is its own top-level nav
' page (Form1.btnEmailNotifications) rather than a Settings category, it
' owns its own Apply footer (pnlFooter/btnSaveEmailSettings) instead of
' relying on SettingsControl's shared one - see btnSaveEmailSettings_Click.
Public Class EmailSettingsControl
    Implements ISettingsPage

    Private ReadOnly _emailSettingsService As EmailSettingsService

    Private _lastAppliedSettings As EmailSettings

    Public Sub New(emailSettingsService As EmailSettingsService)

        InitializeComponent()

        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _emailSettingsService = emailSettingsService

        cmbMinimumSeverity.Items.Clear()
        cmbMinimumSeverity.Items.AddRange([Enum].GetNames(GetType(AlarmSeverity)))

        LoadIntoForm(_emailSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As EmailSettings)

        chkEnabled.Checked = settings.Enabled
        txtSmtpHost.Text = settings.SmtpHost
        numSmtpPort.Value = Math.Clamp(settings.SmtpPort, CInt(numSmtpPort.Minimum), CInt(numSmtpPort.Maximum))
        chkUseSsl.Checked = settings.UseSsl
        txtUsername.Text = settings.Username
        txtPassword.Text = settings.Password
        txtFromAddress.Text = settings.FromAddress
        txtToAddresses.Text = String.Join("; ", settings.ToAddresses)
        cmbMinimumSeverity.SelectedIndex = CInt(settings.MinimumSeverity)

        _lastAppliedSettings = settings
        ClearValidationDisplay()
        lblTestResult.Text = String.Empty

    End Sub

    Private Function BuildSettingsFromForm() As EmailSettings

        Return New EmailSettings With {
            .Enabled = chkEnabled.Checked,
            .SmtpHost = txtSmtpHost.Text.Trim(),
            .SmtpPort = CInt(numSmtpPort.Value),
            .UseSsl = chkUseSsl.Checked,
            .Username = txtUsername.Text.Trim(),
            .Password = txtPassword.Text,
            .FromAddress = txtFromAddress.Text.Trim(),
            .ToAddresses = txtToAddresses.Text.
                Split(";"c, ","c).
                Select(Function(a) a.Trim()).
                Where(Function(a) a.Length > 0).
                ToList(),
            .MinimumSeverity = CType(Math.Max(0, cmbMinimumSeverity.SelectedIndex), AlarmSeverity)
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _emailSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _emailSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _emailSettingsService.CurrentSettings
            ClearValidationDisplay()

        Else

            HighlightInvalid(result.Errors)

        End If

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    ' Mirrors SettingsControl.btnCategoryApply_Click's exact validate-then-
    ' apply shape - the only difference is where the result is shown:
    ' ValidateChanges() already paints per-field errors into
    ' lblValidationError via HighlightInvalid, so this only needs to add a
    ' success confirmation on top of that.
    Private Sub btnSaveEmailSettings_Click(sender As Object, e As EventArgs) Handles btnSaveEmailSettings.Click

        Dim errors As List(Of String) = ValidateChanges()

        If errors.Count > 0 Then
            lblSaveStatus.Text = String.Empty
            Return
        End If

        ApplyChanges()

        lblSaveStatus.ForeColor = Color.SeaGreen
        lblSaveStatus.Text = LocalizationService.Instance.Translate(StringKeys.StatusSuccessfulPrefix) & LocalizationService.Instance.Translate(StringKeys.NavEmail)

    End Sub

    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        txtSmtpHost.BackColor = If(errorText.Contains(LocalizationService.Instance.Translate(StringKeys.EmailErrHostRequired)), Color.MistyRose, SystemColors.Window)
        numSmtpPort.BackColor = If(errorText.Contains(LocalizationService.Instance.Translate(StringKeys.EmailErrPortRange)), Color.MistyRose, SystemColors.Window)
        txtFromAddress.BackColor = If(errorText.Contains(LocalizationService.Instance.Translate(StringKeys.EmailErrFromInvalid)), Color.MistyRose, SystemColors.Window)
        txtToAddresses.BackColor = If(errorText.Contains(LocalizationService.Instance.Translate(StringKeys.EmailErrToRequired)) OrElse errorText.Contains("recipient"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        txtSmtpHost.BackColor = SystemColors.Window
        numSmtpPort.BackColor = SystemColors.Window
        txtFromAddress.BackColor = SystemColors.Window
        txtToAddresses.BackColor = SystemColors.Window

        lblValidationError.Text = String.Empty

    End Sub

    ' Exercises the exact same AlarmEmailNotificationService.SendEmail the
    ' real alarm path uses (see that class's own remarks) - always runs
    ' off the UI thread, using whatever is currently typed in the form
    ' (not the last-saved settings), so an operator can verify SMTP
    ' credentials before ever clicking Save.
    Private Async Sub btnSendTestEmail_Click(sender As Object, e As EventArgs) Handles btnSendTestEmail.Click

        Dim settings As EmailSettings = BuildSettingsFromForm()

        If String.IsNullOrWhiteSpace(settings.SmtpHost) OrElse
           String.IsNullOrWhiteSpace(settings.FromAddress) OrElse
           settings.ToAddresses.Count = 0 Then

            lblTestResult.ForeColor = Color.Firebrick
            lblTestResult.Text = LocalizationService.Instance.Translate(StringKeys.EmailTestMissingFields)
            Return

        End If

        btnSendTestEmail.Enabled = False
        lblTestResult.ForeColor = SystemColors.ControlText
        lblTestResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusTesting)

        Dim success As Boolean = False
        Dim errorMessage As String = String.Empty

        Await Task.Run(
            Sub()

                Try

                    AlarmEmailNotificationService.SendEmail(
                        settings,
                        LocalizationService.Instance.Translate(StringKeys.EmailTestSubject),
                        LocalizationService.Instance.Translate(StringKeys.EmailTestBody))

                    success = True

                Catch ex As Exception

                    success = False
                    errorMessage = ex.Message

                End Try

            End Sub)

        btnSendTestEmail.Enabled = True

        If success Then
            lblTestResult.ForeColor = Color.SeaGreen
            lblTestResult.Text = LocalizationService.Instance.Translate(StringKeys.EmailTestSuccess)
        Else
            lblTestResult.ForeColor = Color.Firebrick
            lblTestResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusFailurePrefix) & errorMessage
        End If

    End Sub

End Class
