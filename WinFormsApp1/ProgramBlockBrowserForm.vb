' Display-only dialog (Sprint 13.4): shows the Blocks collected by
' TIAProjectService.GetProgramBlocks(). No editing, no deleting, no
' importing, and no Siemens API call of any kind - it only ever reads the
' list of TIAProgramBlockInfo records it was given.
Public Class ProgramBlockBrowserForm

    Public Sub New(blocks As IReadOnlyList(Of TIAProgramBlockInfo))

        InitializeComponent()

        For Each block As TIAProgramBlockInfo In blocks

            dgvBlocks.Rows.Add(
                block.Name,
                block.BlockType,
                block.ProgrammingLanguage,
                If(block.IsSystemBlock, "Yes", "No"))

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
