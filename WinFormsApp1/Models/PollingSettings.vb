' Sprint 23.2: configuration only - never touches PollingService or any
' live polling state itself. PollingSettingsService is the only class that
' turns these values into runtime behavior (via Form1, which owns the
' actual PollingService instance).
Public Class PollingSettings

    Public Property PollingEnabled As Boolean = True

    Public Property PollingIntervalMs As Integer = PollingSettingsService.DefaultIntervalMs

    Public Property AutoStartPolling As Boolean = True

    Public Property PauseWhenDisconnected As Boolean = True

End Class
