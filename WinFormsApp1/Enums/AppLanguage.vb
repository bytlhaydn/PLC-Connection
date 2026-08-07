' Sprint 24.2: the three language choices a user can select. System means
' "resolve to English or Turkish based on the current Windows UI culture" -
' LocalizationService is the only class that ever performs that
' resolution. Adding a future language means adding one more member here,
' one more resx satellite resource file, and one more branch in
' LocalizationService's culture resolution - persistence (the string name
' written to ApplicationSettings) needs no change.
Public Enum AppLanguage
    English
    Turkish
    System
End Enum
