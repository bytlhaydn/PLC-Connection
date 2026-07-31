Public Class PLCSettings

    ' -- PLC Connection --

    Public Property IpAddress As String

    Public Property Rack As Integer

    Public Property Slot As Integer

    Public Property CpuType As String

    Public Property PollingInterval As Integer

    Public Property CommunicationTimeoutMs As Integer = 3000

    Public Property AutoConnectOnStartup As Boolean = False

    Public Property ReconnectAutomatically As Boolean = False

    ' -- Communication --

    Public Property PingBeforeConnecting As Boolean = True

    Public Property MaxReconnectAttempts As Integer = 3

    Public Property ReconnectDelaySeconds As Integer = 5

    Public Property EnableKeepAlive As Boolean = True

    ' -- Application --

    Public Property MaxLogEntries As Integer = 1000

    Public Property MaxAlarmHistory As Integer = 500

    Public Property ConfirmBeforeDisconnect As Boolean = True

    ' Property initializers above double as the defaults for both a
    ' fresh "Restore Defaults" and for any settings.json written before
    ' these fields existed - System.Text.Json leaves a missing property at
    ' whatever value its own initializer already gave it, so SettingsService
    ' needs no changes to support older files.

End Class
