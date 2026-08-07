' Sprint 24.2: loads/validates/saves language configuration through
' ApplicationSettingsRepository's generic key/value store - the same
' repository every other Settings service already uses, no
' language-specific SQL lives here or anywhere outside the repository.
' Mirrors ThemeSettingsService exactly, including pushing the new settings
' onto LocalizationService.Instance directly from Save() (rather than
' leaving that to a Form1-level SettingsChanged handler), so "apply
' language immediately" holds the moment Save() returns.
Public Class LanguageSettingsService

    Private Const KeySelectedLanguage As String = "Language.SelectedLanguage"
    Private Const KeyFollowSystemLanguage As String = "Language.FollowSystemLanguage"

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As LanguageSettings

    ' Raised only after a successful Save() - carries the same settings
    ' LocalizationService.Instance has already been asked to apply by the
    ' time subscribers see this event.
    Public Event SettingsChanged(settings As LanguageSettings)

    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As LanguageSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As LanguageSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If Not [Enum].IsDefined(GetType(AppLanguage), settings.SelectedLanguage) Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrLanguage))
        End If

        Return errors

    End Function

    ' Validates first - invalid values are never saved, never applied. Only
    ' updates CurrentSettings/pushes onto LocalizationService/raises
    ' SettingsChanged if the write succeeded, so a database failure ("keep
    ' previous language, inform the user") never leaves the running app
    ' half-switched to a language that failed to persist.
    Public Function Save(settings As LanguageSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeySelectedLanguage, settings.SelectedLanguage.ToString(), _currentSettings.SelectedLanguage.ToString()) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyFollowSystemLanguage, settings.FollowSystemLanguage.ToString(Globalization.CultureInfo.InvariantCulture), _currentSettings.FollowSystemLanguage.ToString(Globalization.CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            ' "Apply language immediately" - LocalizationService is the
            ' single authority for actually retranslating every open
            ' window; pushed here (not left to a caller) so Save() alone
            ' is guaranteed to apply.
            If Not LocalizationService.Instance.ApplyLanguage(_currentSettings) Then
                Return (True, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrLanguageApplyFailed)})
            End If

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LanguageSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As LanguageSettings

        Try

            Return New LanguageSettings With {
                .SelectedLanguage = ParseLanguage(_repository.GetValue(KeySelectedLanguage), AppLanguage.English),
                .FollowSystemLanguage = ParseBoolean(_repository.GetValue(KeyFollowSystemLanguage), False)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LanguageSettingsService")
            Return New LanguageSettings()

        End Try

    End Function

    Private Shared Function ParseBoolean(raw As String, defaultValue As Boolean) As Boolean

        Dim result As Boolean

        If raw IsNot Nothing AndAlso Boolean.TryParse(raw, result) Then
            Return result
        End If

        Return defaultValue

    End Function

    Private Shared Function ParseLanguage(raw As String, defaultValue As AppLanguage) As AppLanguage

        Dim result As AppLanguage

        If raw IsNot Nothing AndAlso [Enum].TryParse(Of AppLanguage)(raw, result) AndAlso [Enum].IsDefined(GetType(AppLanguage), result) Then
            Return result
        End If

        Return defaultValue

    End Function

End Class
