Public Class PLCAlarm

    Public Property TagName As String

    Public Property OldValue As Object

    Public Property NewValue As Object

    Public Property Message As String

    Public Property Time As DateTime

    Public Property Severity As AlarmSeverity

    Public Property Status As AlarmStatus = AlarmStatus.Active

    Public Property ClearedTime As DateTime?

End Class
