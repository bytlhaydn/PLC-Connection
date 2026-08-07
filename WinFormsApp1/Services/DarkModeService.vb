''' <summary>
''' Sprint 32.1: the named, discoverable entry point for "Dark Mode"
''' specifically - deliberately thin. ThemeService remains the single
''' authority for palette computation, control recoloring, and broadcasting
''' to Application.OpenForms (see its own remarks); this class never
''' recomputes a color or re-walks a control tree itself. Its two jobs:
''' 1) a convenience facade over ThemeService for the "dark vs not dark"
'''    question specifically (IsDarkModeActive/EnableDarkMode/
'''    DisableDarkMode/ToggleDarkMode), and
''' 2) DarkModeOptions - policy toggles that ThemeService's own Chart/
'''    TabControl-header/ToolStrip handling consults before running, so
'''    "whether" (this class) stays separate from "how" (ThemeService).
'''
''' EnableDarkMode/DisableDarkMode change the RUNTIME theme immediately via
''' ThemeService.ApplyTheme - exactly like flipping the Theme Settings page
''' and clicking Save, except they do not persist to
''' ApplicationSettingsRepository (this class is a parameterless singleton
''' with no repository dependency, matching ThemeService/IconService's own
''' shape). Persisted theme changes remain ThemeSettingsControl's job via
''' ThemeSettingsService.Save(), unchanged by this sprint.
''' </summary>
Public Class DarkModeService

    Public Shared ReadOnly Instance As New DarkModeService()

    Private ReadOnly _options As New DarkModeOptions()
    Private _lastKnownIsDarkModeActive As Boolean

    ''' <summary>
    ''' Raised only when Dark Mode actually turns on or off - unlike
    ''' ThemeService.ThemeChanged (which fires for every theme change,
    ''' including Light-to-Light-via-System-resolution), this event is
    ''' de-duplicated to just the boolean transition a "dark mode" specific
    ''' consumer cares about.
    ''' </summary>
    Public Event DarkModeChanged(isDarkModeActive As Boolean)

    Private Sub New()

        _lastKnownIsDarkModeActive = (ThemeService.Instance.CurrentEffectiveTheme = AppTheme.Dark)

        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

    End Sub

    Public ReadOnly Property Options As DarkModeOptions
        Get
            Return _options
        End Get
    End Property

    Public Sub Initialize(Optional options As DarkModeOptions = Nothing)

        If options IsNot Nothing Then
            _options.EnableDarkModeForCharts = options.EnableDarkModeForCharts
            _options.EnableDarkModeForTabHeaders = options.EnableDarkModeForTabHeaders
            _options.EnableDarkModeForMenus = options.EnableDarkModeForMenus
            _options.EnableDarkModeForToolTips = options.EnableDarkModeForToolTips
        End If

    End Sub

    Public ReadOnly Property IsDarkModeActive As Boolean
        Get
            Return ThemeService.Instance.CurrentEffectiveTheme = AppTheme.Dark
        End Get
    End Property

    Public Function EnableDarkMode() As Boolean
        Return ThemeService.Instance.ApplyTheme(New ThemeSettings With {.Theme = AppTheme.Dark, .FollowSystemTheme = False})
    End Function

    Public Function DisableDarkMode() As Boolean
        Return ThemeService.Instance.ApplyTheme(New ThemeSettings With {.Theme = AppTheme.Light, .FollowSystemTheme = False})
    End Function

    Public Function ToggleDarkMode() As Boolean
        Return If(IsDarkModeActive, DisableDarkMode(), EnableDarkMode())
    End Function

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        Dim nowDark As Boolean = (effectiveTheme = AppTheme.Dark)

        If nowDark <> _lastKnownIsDarkModeActive Then
            _lastKnownIsDarkModeActive = nowDark
            RaiseEvent DarkModeChanged(nowDark)
        End If

    End Sub

End Class
