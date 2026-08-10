' Sprint 24.2: reads from and writes through LanguageSettingsService only;
' never touches ApplicationSettingsRepository or SQLite directly, and
' never retranslates any OTHER screen itself - LanguageSettingsService.
' Save() already pushes onto LocalizationService.Instance, which is the
' only class that actually walks other windows. This control's own
' pnlHeader/lblPageTitle/lblPageDescription/lblLanguageCaption/
' chkFollowSystemLanguage carry a Tag (a StringKeys.* resource key), so
' they are retranslated automatically like any other tagged control the
' moment SettingsForm.ShowCategory shows this page or a language change
' broadcasts - this class never sets their .Text itself. The live preview
' label is the one exception, exactly like ThemeSettingsControl's preview
' swatch: it reflects a selection that has not been applied/saved yet, so
' it is translated directly here instead.
Public Class LanguageSettingsControl
    Implements ISettingsPage

    Private ReadOnly _languageSettingsService As LanguageSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to.
    Private _lastAppliedSettings As LanguageSettings

    Private _isLoadingForm As Boolean

    Public Sub New(languageSettingsService As LanguageSettingsService)

        InitializeComponent()

        _languageSettingsService = languageSettingsService

        cboLanguage.Items.Clear()
        For Each language As AppLanguage In [Enum].GetValues(Of AppLanguage)()
            cboLanguage.Items.Add(language)
        Next

        LoadIntoForm(_languageSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As LanguageSettings)

        _isLoadingForm = True

        Try

            cboLanguage.SelectedItem = settings.SelectedLanguage
            chkFollowSystemLanguage.Checked = settings.FollowSystemLanguage

        Finally

            _isLoadingForm = False

        End Try

        _lastAppliedSettings = settings
        ClearValidationDisplay()
        UpdatePreview()

    End Sub

    Private Function BuildSettingsFromForm() As LanguageSettings

        Return New LanguageSettings With {
            .SelectedLanguage = If(TypeOf cboLanguage.SelectedItem Is AppLanguage, CType(cboLanguage.SelectedItem, AppLanguage), AppLanguage.English),
            .FollowSystemLanguage = chkFollowSystemLanguage.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _languageSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _languageSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _languageSettingsService.CurrentSettings
            ClearValidationDisplay()

            If result.Errors.Count > 0 Then
                lblValidationError.Text = result.Errors(0)
            End If

        Else

            HighlightInvalid(result.Errors)

        End If

        UpdatePreview()

    End Sub

    Public Sub DiscardChanges() Implements ISettingsPage.DiscardChanges

        LoadIntoForm(_lastAppliedSettings)

    End Sub

    ' Same reasoning as ThemeSettingsControl.cboTheme_SelectedIndexChanged:
    ' picking a language is a deliberate choice that "Always Follow System
    ' Language" would otherwise silently override (ResolveEffectiveLanguage
    ' ignores the dropdown entirely whenever FollowSystemLanguage is True).
    Private Sub cboLanguage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLanguage.SelectedIndexChanged

        If _isLoadingForm Then Return

        If chkFollowSystemLanguage.Checked Then

            _isLoadingForm = True
            chkFollowSystemLanguage.Checked = False
            _isLoadingForm = False

        End If

        UpdatePreview()

    End Sub

    Private Sub chkFollowSystemLanguage_CheckedChanged(sender As Object, e As EventArgs) Handles chkFollowSystemLanguage.CheckedChanged

        If _isLoadingForm Then Return
        UpdatePreview()

    End Sub

    ' "Language Preview" - shows what the CURRENTLY SELECTED (not yet
    ' applied) combination of dropdown + checkbox would resolve to, using
    ' the same LocalizationService.ResolveEffectiveLanguage logic a real
    ' Save() would use. Uses the CURRENTLY ACTIVE language for the format
    ' string/display names (LocalizationService.Translate reads whatever
    ' language is presently applied, not the one being previewed) - this
    ' label previews WHICH language would become active, not what that
    ' language's own UI would look like.
    Private Sub UpdatePreview()

        Dim previewSettings As LanguageSettings = BuildSettingsFromForm()
        Dim effectiveLanguage As AppLanguage = LocalizationService.Instance.ResolveEffectiveLanguage(previewSettings)

        lblPreview.Text = String.Format(
            LocalizationService.Instance.Translate(StringKeys.LanguagePreviewFormat),
            LocalizationService.Instance.GetLanguageDisplayName(effectiveLanguage))

    End Sub

    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        cboLanguage.BackColor = If(errorText.Contains("Language"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        cboLanguage.BackColor = SystemColors.Window
        lblValidationError.Text = String.Empty

    End Sub

End Class
