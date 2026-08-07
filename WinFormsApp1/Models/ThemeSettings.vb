' Sprint 24.1: configuration only - no theming logic lives here. ThemeService
' is the only class that turns these two values into actual control colors.
Public Class ThemeSettings

    Public Property Theme As AppTheme = AppTheme.Light

    ' When True, the effective theme always follows the current Windows
    ' light/dark setting, regardless of Theme - resolved once whenever the
    ' theme is (re)applied (app startup, or a Settings Save), never
    ' continuously tracked while running (no polling, no timer - see
    ' ThemeService).
    Public Property FollowSystemTheme As Boolean = False

End Class
