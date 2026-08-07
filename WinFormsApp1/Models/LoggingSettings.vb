' Sprint 23.4: configuration only - never touches LoggingService or any
' live logging state itself. LoggingSettingsService is the only class
' that turns these values into runtime behavior (via Form1, which pushes
' them onto the existing LoggingService.Instance singleton).
'
' LogLevel reuses the existing Enums\LogLevel.vb (Trace/Debug/Info/
' Warning/Error/Critical), already used throughout LoggingService/
' LogEntry/LogRepository/LogFilterService - a second, duplicate LogLevel
' enum in the same project would not even compile (VB does not allow two
' types named LogLevel in the same namespace). The spec's own wording
' says "Information" where this codebase's existing enum member is
' "Info" - kept as "Info" rather than renamed, since renaming would touch
' every existing LogInfo()/LogFilterService/LogViewerControl call site for
' a purely cosmetic difference with identical meaning.
Public Class LoggingSettings

    Public Property FileLoggingEnabled As Boolean = True

    Public Property LogLevel As LogLevel = LogLevel.Trace

    Public Property MaxLogFileSizeMB As Integer = LoggingSettingsService.DefaultMaxLogFileSizeMB

    Public Property MaxLogFiles As Integer = LoggingSettingsService.DefaultMaxLogFiles

    Public Property AutoFlush As Boolean = True

End Class
