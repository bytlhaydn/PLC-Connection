' Sprint 23.5: configuration only - no database logic lives here.
' DatabasePath is always populated from DatabaseManager.DatabasePath (never
' persisted, never editable) to avoid configuration drift between this
' model and the actual connection factory.
Public Class DatabaseSettings

    Public Property DatabasePath As String

    Public Property AutomaticCleanupEnabled As Boolean = True

    Public Property MaxRuntimeHistoryRecords As Integer = DatabaseSettingsService.DefaultMaxRuntimeHistoryRecords

    Public Property MaxTagReadHistoryRecords As Integer = DatabaseSettingsService.DefaultMaxTagReadHistoryRecords

    Public Property MaxTagWriteHistoryRecords As Integer = DatabaseSettingsService.DefaultMaxTagWriteHistoryRecords

    Public Property WalModeEnabled As Boolean = True

    Public Property ForeignKeysEnabled As Boolean = True

End Class
