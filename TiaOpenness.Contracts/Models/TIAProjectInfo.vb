' Plain description of a TIA Portal project. Contains no Siemens.Engineering
' type - this is what lets OpenProject()/CurrentProject hand project
' information across the TiaOpennessHost IPC boundary and to the UI layer
' without either ever seeing the underlying Siemens Project object.
Public Class TIAProjectInfo

    Public Property ProjectName As String

    Public Property ProjectPath As String

    Public Property ProjectVersion As String

    Public Property IsOpen As Boolean = False

End Class
