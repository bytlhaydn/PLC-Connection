Imports System.Globalization

' Sprint 23.2: loads/validates/saves polling configuration through
' ApplicationSettingsRepository's generic key/value store - no polling-
' specific SQL lives here or anywhere outside the repository. Never touches
' PollingService or any other live runtime state directly; Form1 is the
' only place that reacts to SettingsChanged and actually applies a change
' to the running PollingService instance, keeping this class's own
' responsibility limited to "load, validate, save, expose current
' settings," exactly as the spec frames it. No UI logic here either -
' Validate() returns plain strings a caller can display however it likes.
Public Class PollingSettingsService

    Private Const KeyPollingEnabled As String = "Polling.PollingEnabled"
    Private Const KeyPollingIntervalMs As String = "Polling.PollingIntervalMs"
    Private Const KeyAutoStartPolling As String = "Polling.AutoStartPolling"
    Private Const KeyPauseWhenDisconnected As String = "Polling.PauseWhenDisconnected"

    Public Const MinIntervalMs As Integer = 250
    Public Const MaxIntervalMs As Integer = 10000
    Public Const DefaultIntervalMs As Integer = 1000

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As PollingSettings

    ' Raised only after a successful Save() - Form1 subscribes once and
    ' applies whatever changed to the live PollingService instance. Never
    ' raised for a load, and never raised when Save() fails validation or
    ' persistence, so a subscriber never needs to guess whether a given
    ' firing represents a real, saved change.
    Public Event SettingsChanged(settings As PollingSettings)

    ' "Load settings only once during startup" - the constructor is that
    ' one load; CurrentSettings afterward is always this cached instance,
    ' never a fresh query.
    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As PollingSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As PollingSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If settings.PollingIntervalMs < MinIntervalMs OrElse settings.PollingIntervalMs > MaxIntervalMs Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrPollingInterval), MinIntervalMs, MaxIntervalMs))
        End If

        Return errors

    End Function

    ' Validates first - "invalid values must never be saved." Only writes
    ' the keys whose value actually changed ("save only changed values"),
    ' and only updates CurrentSettings/raises SettingsChanged if every
    ' write succeeded, so a partial database failure can never leave a
    ' subscriber applying a mix of old and new values.
    Public Function Save(settings As PollingSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeyPollingEnabled, settings.PollingEnabled.ToString(CultureInfo.InvariantCulture), _currentSettings.PollingEnabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyPollingIntervalMs, settings.PollingIntervalMs.ToString(CultureInfo.InvariantCulture), _currentSettings.PollingIntervalMs.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyAutoStartPolling, settings.AutoStartPolling.ToString(CultureInfo.InvariantCulture), _currentSettings.AutoStartPolling.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyPauseWhenDisconnected, settings.PauseWhenDisconnected.ToString(CultureInfo.InvariantCulture), _currentSettings.PauseWhenDisconnected.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "PollingSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As PollingSettings

        Try

            Return New PollingSettings With {
                .PollingEnabled = ParseBoolean(_repository.GetValue(KeyPollingEnabled), True),
                .PollingIntervalMs = ParseInteger(_repository.GetValue(KeyPollingIntervalMs), DefaultIntervalMs),
                .AutoStartPolling = ParseBoolean(_repository.GetValue(KeyAutoStartPolling), True),
                .PauseWhenDisconnected = ParseBoolean(_repository.GetValue(KeyPauseWhenDisconnected), True)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "PollingSettingsService")
            Return New PollingSettings()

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
