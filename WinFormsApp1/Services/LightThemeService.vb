''' <summary>
''' Sprint 32.2: the named, discoverable entry point for "Light Theme"
''' specifically - deliberately thin, mirroring DarkModeService's exact
''' shape from Sprint 32.1 (their inverse relationship is intentional, not
''' duplicated logic: neither class computes a single color itself).
''' ThemeService remains the single authority for palette computation,
''' control recoloring, and broadcasting to Application.OpenForms; this
''' class never recomputes a color or re-walks a control tree itself. Its
''' two jobs:
''' 1) a convenience facade over ThemeService for the "light vs not light"
'''    question specifically (IsLightModeActive/EnableLightMode/
'''    DisableLightMode/ToggleLightMode), and
''' 2) LightThemeOptions - policy toggles that ThemeService's own hover/
'''    pressed-button and disabled-control-dimming handling consults
'''    before running, so "whether" (this class) stays separate from "how"
'''    (ThemeService).
'''
''' EnableLightMode/DisableLightMode change the RUNTIME theme immediately
''' via ThemeService.ApplyTheme - exactly like flipping the Theme Settings
''' page and clicking Save, except they do not persist to
''' ApplicationSettingsRepository (this class is a parameterless singleton
''' with no repository dependency, matching ThemeService/DarkModeService's
''' own shape). Persisted theme changes remain ThemeSettingsControl's job
''' via ThemeSettingsService.Save(), unchanged by this sprint.
''' </summary>
Public Class LightThemeService

    Public Shared ReadOnly Instance As New LightThemeService()

    Private ReadOnly _options As New LightThemeOptions()
    Private _lastKnownIsLightModeActive As Boolean

    ''' <summary>
    ''' Raised only when Light Mode actually turns on or off - unlike
    ''' ThemeService.ThemeChanged (which fires for every theme change),
    ''' this event is de-duplicated to just the boolean transition a
    ''' "light theme" specific consumer cares about.
    ''' </summary>
    Public Event LightModeChanged(isLightModeActive As Boolean)

    Private Sub New()

        _lastKnownIsLightModeActive = (ThemeService.Instance.CurrentEffectiveTheme <> AppTheme.Dark)

        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

    End Sub

    Public ReadOnly Property Options As LightThemeOptions
        Get
            Return _options
        End Get
    End Property

    Public Sub Initialize(Optional options As LightThemeOptions = Nothing)

        If options IsNot Nothing Then
            _options.EnableHoverPressedStyling = options.EnableHoverPressedStyling
            _options.EnableDisabledStateDimming = options.EnableDisabledStateDimming
        End If

    End Sub

    ''' <summary>
    ''' True whenever the effective theme is not Dark - AppTheme.System is
    ''' always pre-resolved by ThemeService.CurrentEffectiveTheme (never
    ''' returned as-is), so this is equivalent to "= AppTheme.Light" in
    ''' practice, expressed as the logical inverse of
    ''' DarkModeService.IsDarkModeActive.
    ''' </summary>
    Public ReadOnly Property IsLightModeActive As Boolean
        Get
            Return ThemeService.Instance.CurrentEffectiveTheme <> AppTheme.Dark
        End Get
    End Property

    Public Function EnableLightMode() As Boolean
        Return ThemeService.Instance.ApplyTheme(New ThemeSettings With {.Theme = AppTheme.Light, .FollowSystemTheme = False})
    End Function

    Public Function DisableLightMode() As Boolean
        Return ThemeService.Instance.ApplyTheme(New ThemeSettings With {.Theme = AppTheme.Dark, .FollowSystemTheme = False})
    End Function

    Public Function ToggleLightMode() As Boolean
        Return If(IsLightModeActive, DisableLightMode(), EnableLightMode())
    End Function

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        Dim nowLight As Boolean = (effectiveTheme <> AppTheme.Dark)

        If nowLight <> _lastKnownIsLightModeActive Then
            _lastKnownIsLightModeActive = nowLight
            RaiseEvent LightModeChanged(nowLight)
        End If

    End Sub

End Class
