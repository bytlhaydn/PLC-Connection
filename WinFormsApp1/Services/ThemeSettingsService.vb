' Sprint 24.1: loads/validates/saves theme configuration through
' ApplicationSettingsRepository's generic key/value store - the same
' repository every other Settings service already uses, no theme-specific
' SQL lives here or anywhere outside the repository. Never touches
' ThemeService.Instance directly on Load - Form1 applies the loaded theme
' once at startup, matching every other settings service's contract, but
' DOES push straight onto ThemeService.Instance on a successful Save() (see
' remarks on Save below) so "apply theme immediately" holds even before
' Form1's own SettingsChanged handler runs.
Public Class ThemeSettingsService

    Private Const KeySelectedTheme As String = "Theme.SelectedTheme"
    Private Const KeyFollowSystemTheme As String = "Theme.FollowSystemTheme"

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As ThemeSettings

    ' Raised only after a successful Save() - carries the same settings
    ' ThemeService.Instance has already been asked to apply by the time
    ' subscribers see this event.
    Public Event SettingsChanged(settings As ThemeSettings)

    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As ThemeSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As ThemeSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors

        End If

        If Not [Enum].IsDefined(GetType(AppTheme), settings.Theme) Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrTheme))
        End If

        Return errors

    End Function

    ' Validates first - invalid values are never saved, never applied. Only
    ' updates CurrentSettings/pushes onto ThemeService/raises SettingsChanged
    ' if the write succeeded, so a database failure ("keep current theme,
    ' log the exception, inform the user") never leaves the running app
    ' half-switched to a theme that failed to persist.
    Public Function Save(settings As ThemeSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeySelectedTheme, settings.Theme.ToString(), _currentSettings.Theme.ToString()) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyFollowSystemTheme, settings.FollowSystemTheme.ToString(Globalization.CultureInfo.InvariantCulture), _currentSettings.FollowSystemTheme.ToString(Globalization.CultureInfo.InvariantCulture)) AndAlso allSucceeded

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            ' "Apply theme immediately" - ThemeService is the single
            ' authority for actually recoloring every open window; pushed
            ' here (not left to a caller) so Save() alone is guaranteed to
            ' apply, matching "theme failures: revert to the previous
            ' theme, never leave the application partially themed."
            If Not ThemeService.Instance.ApplyTheme(_currentSettings) Then
                Return (True, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrThemeApplyFailed)})
            End If

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ThemeSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As ThemeSettings

        Try

            Return New ThemeSettings With {
                .Theme = ParseTheme(_repository.GetValue(KeySelectedTheme), AppTheme.Light),
                .FollowSystemTheme = ParseBoolean(_repository.GetValue(KeyFollowSystemTheme), False)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ThemeSettingsService")
            Return New ThemeSettings()

        End Try

    End Function

    Private Shared Function ParseBoolean(raw As String, defaultValue As Boolean) As Boolean

        Dim result As Boolean

        If raw IsNot Nothing AndAlso Boolean.TryParse(raw, result) Then
            Return result
        End If

        Return defaultValue

    End Function

    Private Shared Function ParseTheme(raw As String, defaultValue As AppTheme) As AppTheme

        Dim result As AppTheme

        If raw IsNot Nothing AndAlso [Enum].TryParse(Of AppTheme)(raw, result) AndAlso [Enum].IsDefined(GetType(AppTheme), result) Then
            Return result
        End If

        Return defaultValue

    End Function

End Class
