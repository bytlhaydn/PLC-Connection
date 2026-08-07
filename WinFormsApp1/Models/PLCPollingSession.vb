' One active polling session, owned entirely by PLCPollingManager. Each
' PLCPollingSession has its own dedicated PollingService instance -
' instances are never shared between two sessions, so stopping one PLC's
' polling can never affect another's.
Public Class PLCPollingSession

    Public Property PLCId As Guid

    Public Property PollingService As PollingService

    Public Property Interval As Integer = 1000

    Public Property IsRunning As Boolean = False

    Public Property StartedAt As DateTime?

End Class
