Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text

' Faz 3: same ApplicationSettingsRepository key/value store every other
' *SettingsService (Communication/Polling/Logging/...) already uses - no
' Email-specific SQL anywhere in this class. The SMTP password is the one
' field here that can't be stored as plain text like the rest; rather than
' invent a new encryption scheme, it is protected with the OS-provided
' DPAPI (ProtectedData.Protect/Unprotect, DataProtectionScope.LocalMachine
' so it can be read back regardless of which Windows account is logged in
' on this same plant-floor workstation) - the standard .NET-native answer
' for "a secret needs to be readable again later on this machine."
Public Class EmailSettingsService

    Private Const KeyEnabled As String = "Email.Enabled"
    Private Const KeySmtpHost As String = "Email.SmtpHost"
    Private Const KeySmtpPort As String = "Email.SmtpPort"
    Private Const KeyUseSsl As String = "Email.UseSsl"
    Private Const KeyUsername As String = "Email.Username"
    Private Const KeyPasswordProtected As String = "Email.PasswordProtected"
    Private Const KeyFromAddress As String = "Email.FromAddress"
    Private Const KeyToAddresses As String = "Email.ToAddresses"
    Private Const KeyMinimumSeverity As String = "Email.MinimumSeverity"

    Public Const DefaultSmtpPort As Integer = 587

    Private ReadOnly _repository As ApplicationSettingsRepository
    Private _currentSettings As EmailSettings

    ' Raised only after a successful Save() - AlarmEmailNotificationService
    ' subscribes once (Form1) and always reads CurrentSettings fresh on
    ' every alarm anyway, so this event exists purely so a settings UI can
    ' confirm a save actually went through, matching every sibling
    ' *SettingsService's own SettingsChanged.
    Public Event SettingsChanged(settings As EmailSettings)

    Public Sub New(repository As ApplicationSettingsRepository)

        _repository = repository
        _currentSettings = LoadFromRepository()

    End Sub

    Public ReadOnly Property CurrentSettings As EmailSettings
        Get
            Return _currentSettings
        End Get
    End Property

    Public Function Validate(settings As EmailSettings) As List(Of String)

        Dim errors As New List(Of String)

        If settings Is Nothing Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.ValErrSettingsEmpty))
            Return errors
        End If

        ' Not enabled: nothing else needs to be filled in yet - the
        ' operator may be filling this page in gradually before flipping
        ' Enabled on.
        If Not settings.Enabled Then
            Return errors
        End If

        If String.IsNullOrWhiteSpace(settings.SmtpHost) Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.EmailErrHostRequired))
        End If

        If settings.SmtpPort <= 0 OrElse settings.SmtpPort > 65535 Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.EmailErrPortRange))
        End If

        If String.IsNullOrWhiteSpace(settings.FromAddress) OrElse Not IsValidEmail(settings.FromAddress) Then
            errors.Add(LocalizationService.Instance.Translate(StringKeys.EmailErrFromInvalid))
        End If

        If settings.ToAddresses Is Nothing OrElse settings.ToAddresses.Count = 0 Then

            errors.Add(LocalizationService.Instance.Translate(StringKeys.EmailErrToRequired))

        Else

            For Each address As String In settings.ToAddresses

                If Not IsValidEmail(address) Then
                    errors.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.EmailErrToInvalidFormat), address))
                End If

            Next

        End If

        Return errors

    End Function

    Public Function Save(settings As EmailSettings) As (Success As Boolean, Errors As List(Of String))

        Dim validationErrors As List(Of String) = Validate(settings)

        If validationErrors.Count > 0 Then
            Return (False, validationErrors)
        End If

        Try

            Dim allSucceeded As Boolean = True

            allSucceeded = SaveIfChanged(KeyEnabled, settings.Enabled.ToString(CultureInfo.InvariantCulture), _currentSettings.Enabled.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeySmtpHost, settings.SmtpHost, _currentSettings.SmtpHost) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeySmtpPort, settings.SmtpPort.ToString(CultureInfo.InvariantCulture), _currentSettings.SmtpPort.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyUseSsl, settings.UseSsl.ToString(CultureInfo.InvariantCulture), _currentSettings.UseSsl.ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyUsername, settings.Username, _currentSettings.Username) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyFromAddress, settings.FromAddress, _currentSettings.FromAddress) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyToAddresses, String.Join(";", settings.ToAddresses), String.Join(";", _currentSettings.ToAddresses)) AndAlso allSucceeded
            allSucceeded = SaveIfChanged(KeyMinimumSeverity, CInt(settings.MinimumSeverity).ToString(CultureInfo.InvariantCulture), CInt(_currentSettings.MinimumSeverity).ToString(CultureInfo.InvariantCulture)) AndAlso allSucceeded

            ' Only re-protects and re-saves the password when it actually
            ' changed - EmailSettingsControl always round-trips the same
            ' plaintext back in (it can't reasonably re-display the
            ' encrypted form), so comparing against _currentSettings.
            ' Password (also plaintext, in memory only) is what keeps an
            ' unchanged password from being re-encrypted (and its DPAPI
            ' entropy needlessly refreshed) on every single Save().
            If settings.Password <> _currentSettings.Password Then
                allSucceeded = _repository.SetValue(KeyPasswordProtected, ProtectPassword(settings.Password)) AndAlso allSucceeded
            End If

            If Not allSucceeded Then
                Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})
            End If

            _currentSettings = settings

            RaiseEvent SettingsChanged(_currentSettings)

            Return (True, New List(Of String))

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "EmailSettingsService")
            Return (False, New List(Of String) From {LocalizationService.Instance.Translate(StringKeys.ValErrSaveFailed)})

        End Try

    End Function

    Private Function SaveIfChanged(key As String, newValue As String, oldValue As String) As Boolean

        If newValue = oldValue Then
            Return True
        End If

        Return _repository.SetValue(key, newValue)

    End Function

    Private Function LoadFromRepository() As EmailSettings

        Try

            Dim toAddressesRaw As String = _repository.GetValue(KeyToAddresses)

            Dim toAddresses As List(Of String) =
                If(String.IsNullOrWhiteSpace(toAddressesRaw),
                   New List(Of String),
                   toAddressesRaw.Split(";"c).
                       Select(Function(a) a.Trim()).
                       Where(Function(a) a.Length > 0).
                       ToList())

            Return New EmailSettings With {
                .Enabled = ParseBoolean(_repository.GetValue(KeyEnabled), False),
                .SmtpHost = If(_repository.GetValue(KeySmtpHost), String.Empty),
                .SmtpPort = ParseInteger(_repository.GetValue(KeySmtpPort), DefaultSmtpPort),
                .UseSsl = ParseBoolean(_repository.GetValue(KeyUseSsl), True),
                .Username = If(_repository.GetValue(KeyUsername), String.Empty),
                .Password = UnprotectPassword(_repository.GetValue(KeyPasswordProtected)),
                .FromAddress = If(_repository.GetValue(KeyFromAddress), String.Empty),
                .ToAddresses = toAddresses,
                .MinimumSeverity = CType(ParseInteger(_repository.GetValue(KeyMinimumSeverity), CInt(AlarmSeverity.Warning)), AlarmSeverity)
            }

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "EmailSettingsService")
            Return New EmailSettings()

        End Try

    End Function

    ' LocalMachine (not CurrentUser) scope - this app is expected to run
    ' under whichever Windows account happens to be logged in on a given
    ' shift on a shared plant-floor workstation, and the protected SMTP
    ' password must still unprotect correctly regardless of which one that
    ' is.
    Private Shared Function ProtectPassword(plainPassword As String) As String

        If String.IsNullOrEmpty(plainPassword) Then
            Return String.Empty
        End If

        Dim protectedBytes As Byte() = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(plainPassword),
            Nothing,
            DataProtectionScope.LocalMachine)

        Return Convert.ToBase64String(protectedBytes)

    End Function

    ' Never throws back out to LoadFromRepository's caller - a password
    ' that fails to unprotect (corrupted value, or the database was copied
    ' from a different machine where DPAPI can't reverse it) is treated
    ' exactly like "no password saved yet," not a load failure that would
    ' take down the whole settings load.
    Private Shared Function UnprotectPassword(protectedBase64 As String) As String

        If String.IsNullOrEmpty(protectedBase64) Then
            Return String.Empty
        End If

        Try

            Dim plainBytes As Byte() = ProtectedData.Unprotect(
                Convert.FromBase64String(protectedBase64),
                Nothing,
                DataProtectionScope.LocalMachine)

            Return Encoding.UTF8.GetString(plainBytes)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "EmailSettingsService")
            Return String.Empty

        End Try

    End Function

    Private Shared Function IsValidEmail(address As String) As Boolean

        If String.IsNullOrWhiteSpace(address) Then
            Return False
        End If

        Try
            Dim parsed As New Net.Mail.MailAddress(address.Trim())
            Return parsed.Address = address.Trim()
        Catch
            Return False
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
