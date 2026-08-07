' Sprint 23.3: configuration only - never touches PLCService or any live
' connection state itself. CommunicationSettingsService is the only class
' that turns these values into runtime behavior (via Form1, which owns the
' actual PLCService instance).
Public Class CommunicationSettings

    Public Property ConnectionTimeoutMs As Integer = CommunicationSettingsService.DefaultConnectionTimeoutMs

    Public Property ReadTimeoutMs As Integer = CommunicationSettingsService.DefaultReadTimeoutMs

    Public Property WriteTimeoutMs As Integer = CommunicationSettingsService.DefaultWriteTimeoutMs

    Public Property RetryCount As Integer = CommunicationSettingsService.DefaultRetryCount

    Public Property RetryDelayMs As Integer = CommunicationSettingsService.DefaultRetryDelayMs

    Public Property AutoReconnect As Boolean = True

End Class
