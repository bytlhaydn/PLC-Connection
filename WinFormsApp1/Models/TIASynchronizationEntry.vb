' One comparison result for a single Data Block member candidate, built
' entirely from plain data (no Siemens.Engineering type). Description
' explains the Status in human terms (e.g. which fields changed, or why
' the entry is Invalid).
Public Class TIASynchronizationEntry

    Public Property TagName As String

    Public Property Address As String

    Public Property Status As TIASynchronizationStatus

    Public Property Description As String

End Class
