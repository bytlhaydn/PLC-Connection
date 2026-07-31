' Display-only dialog (Sprint 13.6): shows the Members collected by
' TIAProjectService.GetDataBlockMembers(). No editing, no deleting, no
' importing, and no Siemens API call of any kind - it only ever reads the
' list of TIADataBlockMemberInfo records it was given.
Public Class DataBlockMemberBrowserForm

    Public Sub New(members As IReadOnlyList(Of TIADataBlockMemberInfo))

        InitializeComponent()

        For Each member As TIADataBlockMemberInfo In members

            dgvMembers.Rows.Add(
                member.DataBlockName,
                member.MemberName,
                member.DataType,
                member.Offset,
                member.Comment,
                If(member.IsArray, "Yes", "No"))

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
