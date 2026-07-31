' Plain application-level description of a TIA Portal project. Contains
' no Siemens.Engineering type - this is what lets TIAProjectService.
' OpenProject()/CurrentProject hand project information to the UI layer
' without that layer ever seeing the underlying Siemens Project object.
Public Class TIAProjectInfo

    Public Property ProjectName As String

    Public Property ProjectPath As String

    Public Property ProjectVersion As String

    Public Property IsOpen As Boolean = False

End Class
