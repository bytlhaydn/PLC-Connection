Imports System.Globalization

' Sprint 23.3: loads/validates/saves communication configuration through
' ApplicationSettingsRepository's generic key/value store - the same
' repository PollingSettingsService (Sprint 23.2) already uses, no
' communication-specific SQL lives here or anywhere outside the
' repository. Never touches PLCService or any other live runtime state
' directly; Form1 is the only place that reacts to SettingsChanged and
' actually applies a change to the running PLCService instance/connect
' logic. No UI logic here either - Validate() returns plain strings a
' caller can display however it likes.
Public Class CommunicationSettingsService

    Private Const KeyConnectionTimeoutMs As String = "Communication.ConnectionTimeoutMs"
    Private Const KeyReadTimeoutMs As String = "Communication.ReadTimeoutMs"
    Private Const KeyWriteTimeoutMs As String = "Communication.WriteTimeoutMs"
    Private Const KeyRetryCount As String = "Communication.RetryCount"
    Private Const KeyRetryDelayMs As String = "Communication.RetryDelayMs"
    Private Const KeyAutoReconnect As String = "Communication.AutoReconnect"

    Public Const MinConnectionTimeoutMs As Integer = 1000
    Public Const MaxConnectionTimeoutMs As Integer = 60000
    Public Const DefaultConnectionTimeoutMs As Integer = 5000

    Public Const MinReadTimeoutMs As Integer = 100
    Public Const MaxReadTimeoutMs As Integer = 30000
    Public Const DefaultReadTimeoutMs As Integer = 3000

    Public Const MinWriteTimeoutMs As Integer = 100
    Public Const MaxWriteTimeoutMs As Integer = 30000
    Public Const DefaultWriteTimeoutMs As Integer = 3000

    Public Const MinRetryCount As Integer = 0
    Public Const MaxRetryCount As Integer = 10
    Public Const DefaultRetryCount As Integer = 3

    Public Const MinRetryDelayMs As Integer = 100
    Public Const MaxRetryDelayMs As Integer = 10000
    Public Const DefaultRetryDelayMs As Integer = 1000

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As CommunicationSettings

    ' Raised only after a successful Save() - Form1 subscribes once and
    ' applies whatever changed to the live PLCService instance/connect
    ' logic. Never raised for a load, and never raised when Save() fails
    ' validation or persistence.
    Public Event SettingsChanged(settings As CommunicationSettings)

    ' "Load once during startup" - the constructor is that one load;
    ' CurrentSettings afterward is always this cached instance, never a
    ' fresh query.
    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As CommunicationSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As CommunicationSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If settings.ConnectionTimeoutMs < MinConnectionTimeoutMs OrElse settings.ConnectionTimeoutMs > MaxConnectionTimeoutMs Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrConnectionTimeout), MinConnectionTimeoutMs, MaxConnectionTimeoutMs))
        End If

        If settings.ReadTimeoutMs < MinReadTimeoutMs OrElse settings.ReadTimeoutMs > MaxReadTimeoutMs Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrReadTimeout), MinReadTimeoutMs, MaxReadTimeoutMs))
        End If

        If settings.WriteTimeoutMs < MinWriteTimeoutMs OrElse settings.WriteTimeoutMs > MaxWriteTimeoutMs Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrWriteTimeout), MinWriteTimeoutMs, MaxWriteTimeoutMs))
        End If

        If settings.RetryCount < MinRetryCount OrElse settings.RetryCount > MaxRetryCount Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrRetryCount), MinRetryCount, MaxRetryCount))
        End If

        If settings.RetryDelayMs < MinRetryDelayMs OrElse settings.RetryDelayMs > MaxRetryDelayMs Then
            errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.ValErrRetryDelay), MinRetryDelayMs, MaxRetryDelayMs))
        End If

        Return errors

    End Function

    ' Validates first - "invalid settings must never be saved, never be
    ' applied." Only writes the keys whose value actually changed ("save
    ' only changed values"), and only updates CurrentSettings/raises
    ' SettingsChanged if every write succeeded, so a partial database
    ' failure can never leave a subscriber applying a mix of old and new
    ' values ("keep previous runtime values").
    Public Function Save(settings As CommunicationSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeyConnectionTimeoutMs, settings.ConnectionTimeoutMs, _currentSettings.ConnectionTimeoutMs) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyReadTimeoutMs, settings.ReadTimeoutMs, _currentSettings.ReadTimeoutMs) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyWriteTimeoutMs, settings.WriteTimeoutMs, _currentSettings.WriteTimeoutMs) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyRetryCount, settings.RetryCount, _currentSettings.RetryCount) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyRetryDelayMs, settings.RetryDelayMs, _currentSettings.RetryDelayMs) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyAutoReconnect, settings.AutoReconnect.ToString(CultureInfo.InvariantCulture), _currentSettings.AutoReconnect.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "CommunicationSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As Integer, oldValue As Integer) As Boolean

        Return SaveIfChanged(key, newValue.ToString(CultureInfo.InvariantCulture), oldValue.ToString(CultureInfo.InvariantCulture))

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As CommunicationSettings

        Try

            Return New CommunicationSettings With {
                .ConnectionTimeoutMs = ParseInteger(_repository.GetValue(KeyConnectionTimeoutMs), DefaultConnectionTimeoutMs),
                .ReadTimeoutMs = ParseInteger(_repository.GetValue(KeyReadTimeoutMs), DefaultReadTimeoutMs),
                .WriteTimeoutMs = ParseInteger(_repository.GetValue(KeyWriteTimeoutMs), DefaultWriteTimeoutMs),
                .RetryCount = ParseInteger(_repository.GetValue(KeyRetryCount), DefaultRetryCount),
                .RetryDelayMs = ParseInteger(_repository.GetValue(KeyRetryDelayMs), DefaultRetryDelayMs),
                .AutoReconnect = ParseBoolean(_repository.GetValue(KeyAutoReconnect), True)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "CommunicationSettingsService")
            Return New CommunicationSettings()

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
