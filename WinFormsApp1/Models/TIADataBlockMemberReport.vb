' Outcome of a TIAProjectService.GetDataBlockMembers() call.
' SettingsControl only reads these properties to build its summary
' MessageBox, and passes Members straight through to
' DataBlockMemberBrowserForm for display. DataBlockCount is the number of
' Data Blocks examined; MemberCount is the number of leaf members found
' across all of them (nested struct members count individually, arrays
' count once each - never expanded into elements).
Public Class TIADataBlockMemberReport

    Public Property DataBlockCount As Integer = 0

    Public Property MemberCount As Integer = 0

    Public Property Members As New List(Of TIADataBlockMemberInfo)

End Class
