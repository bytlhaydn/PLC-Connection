Public Class LogEntry

    Public Property Time As DateTime

    Public Property Severity As LogLevel

    Public Property Source As String

    Public Property Message As String

    ' Sprint 20.1: the managed thread that generated this log - LoggingService.
    ' WriteLog() is the only place that ever sets this (Environment.
    ' CurrentManagedThreadId), captured at the exact moment of logging so it
    ' reflects whichever thread (UI or a background polling/recovery task)
    ' actually produced the message.
    Public Property ThreadId As Integer

End Class
