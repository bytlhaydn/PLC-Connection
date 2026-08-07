' Sprint 24.1: the three theme choices a user can select. System means
' "resolve to Light or Dark based on the current Windows setting" -
' ThemeService is the only class that ever performs that resolution.
' Adding a future theme (e.g. HighContrast) means adding one more member
' here and one more ThemePalette in ThemeService - persistence (the string
' name written to ApplicationSettings) needs no change.
Public Enum AppTheme
    Light
    Dark
    System
End Enum
