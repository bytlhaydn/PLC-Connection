Imports System.Net
Imports System.Net.Mail

' Faz 3: one-way listener on AlarmService.AlarmRaised - AlarmService itself
' stays completely unaware this class exists (it never gets a reference
' back), exactly like AlarmAcknowledgementService/AlarmDetailsService/every
' other existing AlarmRaised subscriber Form1 already wires up. A send
' failure (bad credentials, SMTP host unreachable, etc.) only ever reaches
' LoggingService - it can never take down alarm processing itself, since
' AlarmService.RaiseEvent has no idea whether any subscriber's handler
' threw.
Public Class AlarmEmailNotificationService

    Private ReadOnly _emailSettingsService As EmailSettingsService

    Public Sub New(emailSettingsService As EmailSettingsService, alarmService As AlarmService)

        _emailSettingsService = emailSettingsService

        AddHandler alarmService.AlarmRaised, AddressOf OnAlarmRaised

    End Sub

    Private Sub OnAlarmRaised(alarm As PLCAlarm)

        Dim settings As EmailSettings = _emailSettingsService.CurrentSettings

        If Not settings.Enabled Then Return
        If alarm.Severity < settings.MinimumSeverity Then Return

        ' Never blocks the caller (AlarmService.CheckForAlarms, itself
        ' called from the polling loop) on network I/O - same reasoning as
        ' every other fire-and-forget notification path in this app.
        Task.Run(
            Sub()

                Try

                    SendAlarmEmail(settings, alarm)

                Catch ex As Exception

                    LoggingService.Instance.LogException(ex, "AlarmEmailNotificationService")

                End Try

            End Sub)

    End Sub

    Private Shared Sub SendAlarmEmail(settings As EmailSettings, alarm As PLCAlarm)

        Dim subject As String = $"[POLAR] {alarm.Severity} Alarm - {alarm.TagName}"

        Dim body As String =
            $"Tag         : {alarm.TagName}" & Environment.NewLine &
            $"Severity    : {alarm.Severity}" & Environment.NewLine &
            $"Time        : {alarm.Time:yyyy-MM-dd HH:mm:ss}" & Environment.NewLine &
            $"Old Value   : {alarm.OldValue}" & Environment.NewLine &
            $"New Value   : {alarm.NewValue}" & Environment.NewLine &
            $"Message     : {alarm.Message}"

        SendEmail(settings, subject, body)

    End Sub

    ' Shared by both the real alarm path above and EmailSettingsControl's
    ' "Send Test Email" button - a test send must exercise the exact same
    ' SMTP call the real alarm path uses, not a simplified stand-in, or a
    ' successful test would tell the operator nothing about whether real
    ' alarms will actually go out.
    Public Shared Sub SendEmail(settings As EmailSettings, subject As String, body As String)

        Using message As New MailMessage()

            message.From = New MailAddress(settings.FromAddress)
            message.Subject = subject
            message.Body = body

            For Each address As String In settings.ToAddresses
                message.To.Add(address)
            Next

            Using client As New SmtpClient(settings.SmtpHost, settings.SmtpPort)

                client.EnableSsl = settings.UseSsl

                If Not String.IsNullOrEmpty(settings.Username) Then
                    client.Credentials = New NetworkCredential(settings.Username, settings.Password)
                End If

                client.Send(message)

            End Using

        End Using

    End Sub

End Class
