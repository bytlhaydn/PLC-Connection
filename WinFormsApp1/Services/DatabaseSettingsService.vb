Imports System.Globalization

' Sprint 23.5: loads/validates/saves database configuration through
' ApplicationSettingsRepository's generic key/value store - the same
' repository Polling/Communication/Logging settings already use, no
' database-specific SQL lives here or anywhere outside the repository (and
' the three retention repositories' own already-existing SQL).
'
' Unlike Polling/Communication/Logging, this service does not need Form1 to
' react to SettingsChanged and push values onto a runtime target: it is
' constructed with direct references to the three retention repositories
' whose behavior it configures (RuntimeStatisticsRepository,
' TagReadHistoryRepository, TagWriteHistoryRepository), so it applies
' AutomaticCleanupEnabled/retention-limit changes to them itself, both at
' load time and again after every successful Save() - "immediately update,
' no application restart" is satisfied without any Form1-level wiring.
'
' WAL Mode and Foreign Keys are the exception: the spec requires storing the
' preference immediately while leaving already-open SQLite connections (and
' the current session's future connections) completely unchanged, with the
' new preference only taking effect "the next time the application starts."
' SQLiteConnectionFactory's PRAGMA statements remain exactly as Sprint 21.1
' left them - unconditionally ON - so this sprint deliberately never wires
' WalModeEnabled/ForeignKeysEnabled into the connection factory. They are
' persisted and displayed only.
Public Class DatabaseSettingsService

    Private Const KeyAutomaticCleanupEnabled As String = "Database.AutomaticCleanupEnabled"
    Private Const KeyMaxRuntimeHistoryRecords As String = "Database.MaxRuntimeHistoryRecords"
    Private Const KeyMaxTagReadHistoryRecords As String = "Database.MaxTagReadHistoryRecords"
    Private Const KeyMaxTagWriteHistoryRecords As String = "Database.MaxTagWriteHistoryRecords"
    Private Const KeyWalModeEnabled As String = "Database.WalModeEnabled"
    Private Const KeyForeignKeysEnabled As String = "Database.ForeignKeysEnabled"

    Public Const MinHistoryRecords As Integer = 1000
    Public Const MaxHistoryRecordsLimit As Integer = 1000000

    Public Const DefaultMaxRuntimeHistoryRecords As Integer = 100000
    Public Const DefaultMaxTagReadHistoryRecords As Integer = 500000
    Public Const DefaultMaxTagWriteHistoryRecords As Integer = 500000

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private ReadOnly _databaseManager As DatabaseManager
    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository

    Private _currentSettings As DatabaseSettings

    ' Raised only after a successful Save(). Nothing currently subscribes to
    ' this from Form1 - AutomaticCleanupEnabled/retention limits are applied
    ' internally by Save() itself (see ApplyRetentionSettings below), and
    ' WAL/ForeignKeys are deliberately never applied to a live connection
    ' this session. Still raised, matching every other settings service's
    ' contract, in case a future page (e.g. a live status indicator) wants
    ' to react to a database settings change.
    Public Event SettingsChanged(settings As DatabaseSettings)

    Public Sub New(repository As ApplicationSettingsRepository,
                   databaseManager As DatabaseManager,
                   runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   tagReadHistoryRepository As TagReadHistoryRepository,
                   tagWriteHistoryRepository As TagWriteHistoryRepository)

        _repository = repository
        _databaseManager = databaseManager
        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository

        _currentSettings = LoadFromRepository()

        ' A previous session's persisted retention/cleanup preferences must
        ' take effect immediately on this startup too, not only after the
        ' next Save() - otherwise a restart would silently revert to each
        ' repository's own constructor defaults.
        ApplyRetentionSettings(_currentSettings)

    End Sub

    Public ReadOnly Property CurrentSettings As DatabaseSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As DatabaseSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If settings.MaxRuntimeHistoryRecords < MinHistoryRecords OrElse settings.MaxRuntimeHistoryRecords > MaxHistoryRecordsLimit Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrMaxRuntimeHistory), MinHistoryRecords, MaxHistoryRecordsLimit))
        End If

        If settings.MaxTagReadHistoryRecords < MinHistoryRecords OrElse settings.MaxTagReadHistoryRecords > MaxHistoryRecordsLimit Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrMaxTagReadHistory), MinHistoryRecords, MaxHistoryRecordsLimit))
        End If

        If settings.MaxTagWriteHistoryRecords < MinHistoryRecords OrElse settings.MaxTagWriteHistoryRecords > MaxHistoryRecordsLimit Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrMaxTagWriteHistory), MinHistoryRecords, MaxHistoryRecordsLimit))
        End If

        Return errors

    End Function

    ' Validates first - invalid values are never saved, never applied.
    ' DatabasePath is never written (read-only, sourced from
    ' DatabaseManager) regardless of what the caller's settings object
    ' contains. Only updates CurrentSettings/applies runtime changes/raises
    ' SettingsChanged if every write succeeded, so a partial database
    ' failure can never leave the retention repositories running a mix of
    ' old and new limits.
    Public Function Save(settings As DatabaseSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeyAutomaticCleanupEnabled, settings.AutomaticCleanupEnabled.ToString(CultureInfo.InvariantCulture), _currentSettings.AutomaticCleanupEnabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMaxRuntimeHistoryRecords, settings.MaxRuntimeHistoryRecords, _currentSettings.MaxRuntimeHistoryRecords) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMaxTagReadHistoryRecords, settings.MaxTagReadHistoryRecords, _currentSettings.MaxTagReadHistoryRecords) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMaxTagWriteHistoryRecords, settings.MaxTagWriteHistoryRecords, _currentSettings.MaxTagWriteHistoryRecords) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyWalModeEnabled, settings.WalModeEnabled.ToString(CultureInfo.InvariantCulture), _currentSettings.WalModeEnabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyForeignKeysEnabled, settings.ForeignKeysEnabled.ToString(CultureInfo.InvariantCulture), _currentSettings.ForeignKeysEnabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            settings.DatabasePath = _databaseManager.DatabasePath
            _currentSettings = settings

            ApplyRetentionSettings(_currentSettings)

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "DatabaseSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    ' "Immediately update RuntimeStatisticsRepository / TagReadHistoryRepository
    ' / TagWriteHistoryRepository - future inserts must use the new limits,
    ' no application restart" and "enable or disable automatic cleanup
    ' immediately" - both satisfied by pushing straight onto the same
    ' repository instances Form1 already uses for every insert, never
    ' recreating them.
    Private Sub ApplyRetentionSettings(settings As DatabaseSettings)

        _runtimeStatisticsRepository.MaxHistoryRecords = settings.MaxRuntimeHistoryRecords
        _runtimeStatisticsRepository.AutomaticCleanupEnabled = settings.AutomaticCleanupEnabled

        _tagReadHistoryRepository.MaxHistoryRecords = settings.MaxTagReadHistoryRecords
        _tagReadHistoryRepository.AutomaticCleanupEnabled = settings.AutomaticCleanupEnabled

        _tagWriteHistoryRepository.MaxHistoryRecords = settings.MaxTagWriteHistoryRecords
        _tagWriteHistoryRepository.AutomaticCleanupEnabled = settings.AutomaticCleanupEnabled

    End Sub

    Private Function SaveIfChanged(key As String, newValue As Integer, oldValue As Integer) As Boolean

        Return SaveIfChanged(key, newValue.ToString(CultureInfo.InvariantCulture), oldValue.ToString(CultureInfo.InvariantCulture))

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As DatabaseSettings

        Try

            Return New DatabaseSettings With {
                .DatabasePath = _databaseManager.DatabasePath,
                .AutomaticCleanupEnabled = ParseBoolean(_repository.GetValue(KeyAutomaticCleanupEnabled), True),
                .MaxRuntimeHistoryRecords = ParseInteger(_repository.GetValue(KeyMaxRuntimeHistoryRecords), DefaultMaxRuntimeHistoryRecords),
                .MaxTagReadHistoryRecords = ParseInteger(_repository.GetValue(KeyMaxTagReadHistoryRecords), DefaultMaxTagReadHistoryRecords),
                .MaxTagWriteHistoryRecords = ParseInteger(_repository.GetValue(KeyMaxTagWriteHistoryRecords), DefaultMaxTagWriteHistoryRecords),
                .WalModeEnabled = ParseBoolean(_repository.GetValue(KeyWalModeEnabled), True),
                .ForeignKeysEnabled = ParseBoolean(_repository.GetValue(KeyForeignKeysEnabled), True)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "DatabaseSettingsService")
            Return New DatabaseSettings With {.DatabasePath = _databaseManager.DatabasePath}

        End Try

    End Function

    Private Shared Function ParseBoolean(raw As String, defaultValue As Boolean) As Boolean

        Dim result As Boolean

        If raw IsNot Nothing AndAlso Boolean.TryParse(raw, result) Then
            Return result
        End If

        Return defaultValue

    End Function

    Private Shared Function ParseInteger(raw As String, defaultValue As Integer) As Integer

        Dim result As Integer

        If raw IsNot Nothing AndAlso Integer.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, result) Then
            Return result
        End If

        Return defaultValue

    End Function

End Class
