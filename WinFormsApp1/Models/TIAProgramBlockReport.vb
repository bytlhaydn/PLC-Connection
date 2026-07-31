' Outcome of a TIAProjectService.GetProgramBlocks() call. SettingsControl
' only reads these properties to build its summary MessageBox, and passes
' Blocks straight through to ProgramBlockBrowserForm for display.
Public Class TIAProgramBlockReport

    Public Property BlockCount As Integer = 0

    Public Property DataBlockCount As Integer = 0

    Public Property FunctionBlockCount As Integer = 0

    Public Property FunctionCount As Integer = 0

    Public Property OrganizationBlockCount As Integer = 0

    Public Property Blocks As New List(Of TIAProgramBlockInfo)

End Class
