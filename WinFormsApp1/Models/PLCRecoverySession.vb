' One active recovery attempt sequence, owned entirely by
' PLCRecoveryManager - one PLCRecoverySession per PLC, never shared.
Public Class PLCRecoverySession

    Public Property PLCId As Guid

    Public Property RecoveryAttempts As Integer = 0

    Public Property LastRecoveryTime As DateTime?

    Public Property IsRecovering As Boolean = False

    ' One of "Recovering", "Recovered", "Recovery Failed", "Recovery
    ' Stopped".
    Public Property LastRecoveryResult As String

End Class
