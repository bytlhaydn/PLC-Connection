Imports System.Globalization

' Sprint 23.4: loads/validates/saves logging configuration through
' ApplicationSettingsRepository's generic key/value store - the same
' repository PollingSettingsService (23.2) and CommunicationSettingsService
' (23.3) already use, no logging-specific SQL lives here or anywhere
' outside the repository. Never touches LoggingService directly; Form1 is
' the only place that reacts to SettingsChanged and pushes a change onto
' the LoggingService.Instance singleton. No UI logic here either -
' Validate() returns plain strings a caller can display however it likes.
Public Class LoggingSettingsService

    Private Const KeyFileLoggingEnabled As String = "Logging.FileLoggingEnabled"
    Private Const KeyLogLevel As String = "Logging.LogLevel"
    Private Const KeyMaxLogFileSizeMB As String = "Logging.MaxLogFileSizeMB"
    Private Const KeyMaxLogFiles As String = "Logging.MaxLogFiles"
    Private Const KeyAutoFlush As String = "Logging.AutoFlush"

    Public Const MinMaxLogFileSizeMB As Integer = 1
    Public Const MaxMaxLogFileSizeMB As Integer = 500
    Public Const DefaultMaxLogFileSizeMB As Integer = 20

    Public Const MinMaxLogFiles As Integer = 1
    Public Const MaxMaxLogFiles As Integer = 100
    Public Const DefaultMaxLogFiles As Integer = 10

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As LoggingSettings

    ' Raised only after a successful Save() - Form1 subscribes once and
    ' pushes whatever changed onto LoggingService.Instance. Never raised
    ' for a load, and never raised when Save() fails validation or
    ' persistence.
    Public Event SettingsChanged(settings As LoggingSettings)

    ' "Load once during startup" - the constructor is that one load;
    ' CurrentSettings afterward is always this cached instance, never a
    ' fresh query.
    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As LoggingSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As LoggingSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If Not [Enum].IsDefined(GetType(LogLevel), settings.LogLevel) Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrLogLevel))
        End If

        If settings.MaxLogFileSizeMB < MinMaxLogFileSizeMB OrElse settings.MaxLogFileSizeMB > MaxMaxLogFileSizeMB Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrMaxLogFileSize), MinMaxLogFileSizeMB, MaxMaxLogFileSizeMB))
        End If

        If settings.MaxLogFiles < MinMaxLogFiles OrElse settings.MaxLogFiles > MaxMaxLogFiles Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrMaxLogFiles), MinMaxLogFiles, MaxMaxLogFiles))
        End If

        Return errors

    End Function

    ' Validates first - "invalid values must never be saved, never be
    ' applied." Only writes the keys whose value actually changed, and
    ' only updates CurrentSettings/raises SettingsChanged if every write
    ' succeeded, so a partial database failure can never leave a
    ' subscriber applying a mix of old and new values ("keep current
    ' runtime settings").
    Public Function Save(settings As LoggingSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeyFileLoggingEnabled, settings.FileLoggingEnabled.ToString(CultureInfo.InvariantCulture), _currentSettings.FileLoggingEnabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyLogLevel, settings.LogLevel.ToString(), _currentSettings.LogLevel.ToString()) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMaxLogFileSizeMB, settings.MaxLogFileSizeMB.ToString(CultureInfo.InvariantCulture), _currentSettings.MaxLogFileSizeMB.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMaxLogFiles, settings.MaxLogFiles.ToString(CultureInfo.InvariantCulture), _currentSettings.MaxLogFiles.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyAutoFlush, settings.AutoFlush.ToString(CultureInfo.InvariantCulture), _currentSettings.AutoFlush.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LoggingSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As LoggingSettings

        Try

            Return New LoggingSettings With {
                .FileLoggingEnabled = ParseBoolean(_repository.GetValue(KeyFileLoggingEnabled), True),
                .LogLevel = ParseLogLevel(_repository.GetValue(KeyLogLevel), LogLevel.Trace),
                .MaxLogFileSizeMB = ParseInteger(_repository.GetValue(KeyMaxLogFileSizeMB), DefaultMaxLogFileSizeMB),
                .MaxLogFiles = ParseInteger(_repository.GetValue(KeyMaxLogFiles), DefaultMaxLogFiles),
                .AutoFlush = ParseBoolean(_repository.GetValue(KeyAutoFlush), True)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LoggingSettingsService")
            Return New LoggingSettings()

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

    Private Shared Function ParseLogLevel(raw As String, defaultValue As LogLevel) As LogLevel

        Dim result As LogLevel

        If raw IsNot Nothing AndAlso [Enum].TryParse(Of LogLevel)(raw, result) AndAlso [Enum].IsDefined(GetType(LogLevel), result) Then
            Return result
        End If

        Return defaultValue

    End Function

End Class
