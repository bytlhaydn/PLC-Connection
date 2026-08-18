Public Class EmailSettings

    Public Property Enabled As Boolean
    Public Property SmtpHost As String
    Public Property SmtpPort As Integer
    Public Property UseSsl As Boolean
    Public Property Username As String
    Public Property Password As String
    Public Property FromAddress As String
    Public Property ToAddresses As List(Of String) = New List(Of String)
    Public Property MinimumSeverity As AlarmSeverity

End Class
