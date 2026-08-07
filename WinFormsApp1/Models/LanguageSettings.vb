' Sprint 24.2: configuration only - no translation logic lives here.
' LocalizationService is the only class that turns these two values into
' actual translated control text.
Public Class LanguageSettings

    Public Property SelectedLanguage As AppLanguage = AppLanguage.English

    ' When True, the effective language always follows the current Windows
    ' UI culture, regardless of SelectedLanguage - resolved once whenever
    ' the language is (re)applied (app startup, or a Settings Save), never
    ' continuously tracked while running (no polling, no timer - see
    ' LocalizationService), mirroring ThemeSettings.FollowSystemTheme.
    Public Property FollowSystemLanguage As Boolean = False

End Class
