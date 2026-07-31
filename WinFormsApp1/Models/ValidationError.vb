' One TagValidator failure found while validating an existing Tag already
' stored in TagRepository. Purely a display record - RepositoryValidator
' never acts on these beyond collecting them into a ValidationReport.
Public Class ValidationError

    Public Property TagName As String

    Public Property Address As String

    Public Property Message As String

End Class
