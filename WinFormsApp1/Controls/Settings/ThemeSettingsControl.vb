' Sprint 24.1: reads from and writes through ThemeSettingsService only;
' never touches ApplicationSettingsRepository or SQLite directly, and never
' recolors any OTHER screen itself - ThemeSettingsService.Save() already
' pushes onto ThemeService.Instance, which is the only class that actually
' walks other windows. This control's own preview swatch is themed
' directly (see UpdatePreview) so it can reflect a selection that has not
' been applied/saved yet - a plain live mockup, not something
' ThemeService.ApplyThemeToControl ever touches.
Public Class ThemeSettingsControl
    Implements ISettingsPage

    Private ReadOnly _themeSettingsService As ThemeSettingsService

    ' The most recently applied/loaded snapshot - what DiscardChanges()
    ' restores the form to.
    Private _lastAppliedSettings As ThemeSettings

    Private _isLoadingForm As Boolean

    Public Sub New(themeSettingsService As ThemeSettingsService)

        InitializeComponent()

        _themeSettingsService = themeSettingsService

        cboTheme.Items.Clear()
        For Each theme As AppTheme In [Enum].GetValues(Of AppTheme)()
            cboTheme.Items.Add(theme)
        Next
        cboTheme.DisplayMember = Nothing

        LoadIntoForm(_themeSettingsService.CurrentSettings)

    End Sub

    Private Sub LoadIntoForm(settings As ThemeSettings)

        _isLoadingForm = True

        Try

            cboTheme.SelectedItem = settings.Theme
            chkFollowSystemTheme.Checked = settings.FollowSystemTheme

        Finally

            _isLoadingForm = False

        End Try

        _lastAppliedSettings = settings
        ClearValidationDisplay()
        UpdatePreview()

    End Sub

    Private Function BuildSettingsFromForm() As ThemeSettings

        Return New ThemeSettings With {
            .Theme = If(TypeOf cboTheme.SelectedItem Is AppTheme, CType(cboTheme.SelectedItem, AppTheme), AppTheme.Light),
            .FollowSystemTheme = chkFollowSystemTheme.Checked
        }

    End Function

    Public Function ValidateChanges() As List(Of String) Implements ISettingsPage.ValidateChanges

        Dim errors As List(Of String) = _themeSettingsService.Validate(BuildSettingsFromForm())

        If errors.Count > 0 Then
            HighlightInvalid(errors)
        Else
            ClearValidationDisplay()
        End If

        Return errors

    End Function

    Public Sub ApplyChanges() Implements ISettingsPage.ApplyChanges

        Dim result = _themeSettingsService.Save(BuildSettingsFromForm())

        If result.Success Then

            _lastAppliedSettings = _themeSettingsService.CurrentSettings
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

    ' Picking a theme from the dropdown is a deliberate, explicit choice -
    ' "Always Follow System Theme" being left checked would silently
    ' override it (ResolveEffectiveTheme ignores the dropdown entirely
    ' whenever FollowSystemTheme is True), which is exactly what made a
    ' user's own Dark selection stay resolved to Light here. Unchecking it
    ' the moment the user touches the dropdown makes their selection
    ' actually take effect, without removing the checkbox for whoever
    ' really does want to follow the OS.
    Private Sub cboTheme_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTheme.SelectedIndexChanged

        If _isLoadingForm Then Return

        If chkFollowSystemTheme.Checked Then

            _isLoadingForm = True
            chkFollowSystemTheme.Checked = False
            _isLoadingForm = False

        End If

        UpdatePreview()

    End Sub

    Private Sub chkFollowSystemTheme_CheckedChanged(sender As Object, e As EventArgs) Handles chkFollowSystemTheme.CheckedChanged

        If _isLoadingForm Then Return
        UpdatePreview()

    End Sub

    ' "Theme Preview" - shows what the CURRENTLY SELECTED (not yet applied)
    ' combination of dropdown + checkbox would look like, by resolving it
    ' through the same ThemeService.ResolveEffectiveTheme/GetPalette logic
    ' that a real Save() would use, and painting a small mockup with those
    ' colors. Never touches any other control on screen - this is the only
    ' place in the app that reads a ThemePalette without going through
    ' ApplyTheme/ApplyThemeToControl.
    Private Sub UpdatePreview()

        Dim previewSettings As ThemeSettings = BuildSettingsFromForm()
        Dim effectiveTheme As AppTheme = ThemeService.Instance.ResolveEffectiveTheme(previewSettings)
        Dim palette As ThemePalette = ThemeService.Instance.GetPalette(effectiveTheme)

        lblPreviewResolved.Text = String.Format(
            LocalizationService.Instance.Translate(StringKeys.ThemePreviewFormat),
            GetThemeDisplayName(effectiveTheme))

        pnlPreviewBody.BackColor = palette.PanelBackColor
        pnlPreviewHeader.BackColor = palette.HeaderBackColor
        lblPreviewTitle.ForeColor = palette.HeaderForeColor
        lblPreviewText.ForeColor = palette.PanelForeColor
        lblPreviewMuted.ForeColor = palette.MutedForeColor
        ' The mockup button is deliberately given the same explicit
        ' PanelBackColor as its container - this preview swatch stands
        ' alone (it is never part of Application.OpenForms or a Form1/
        ' SettingsForm control tree), so it cannot rely on the ambient
        ' BackColor inheritance real, never-explicitly-colored buttons
        ' elsewhere in the app get "for free" from ThemeService's walk.
        btnPreviewButton.BackColor = palette.PanelBackColor
        btnPreviewButton.ForeColor = palette.PanelForeColor
        txtPreviewInput.BackColor = palette.InputBackColor
        txtPreviewInput.ForeColor = palette.InputForeColor

    End Sub

    ' Sprint 24.2B: mirrors LocalizationService.GetLanguageDisplayName's
    ' shape exactly, kept local to this one call site rather than added to
    ' ThemeService's public surface, since nothing else in the app needs a
    ' localized theme name.
    Private Shared Function GetThemeDisplayName(theme As AppTheme) As String

        Select Case theme

            Case AppTheme.Dark
                Return LocalizationService.Instance.Translate(StringKeys.ThemeNameDark)

            Case AppTheme.System
                Return LocalizationService.Instance.Translate(StringKeys.ThemeNameSystem)

            Case Else
                Return LocalizationService.Instance.Translate(StringKeys.ThemeNameLight)

        End Select

    End Function

    Private Sub HighlightInvalid(errors As List(Of String))

        Dim errorText As String = String.Join(" ", errors)

        cboTheme.BackColor = If(errorText.Contains("Theme"), Color.MistyRose, SystemColors.Window)

        lblValidationError.Text = errorText

    End Sub

    Private Sub ClearValidationDisplay()

        cboTheme.BackColor = SystemColors.Window
        lblValidationError.Text = String.Empty

    End Sub

End Class
