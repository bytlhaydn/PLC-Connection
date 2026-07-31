' Display-only dialog (Sprint 13.5): shows the DataBlocks collected by
' TIAProjectService.GetDataBlocks(). No editing, no deleting, no
' importing, and no Siemens API call of any kind - it only ever reads the
' list of TIADataBlockInfo records it was given.
Public Class DataBlockBrowserForm

    Public Sub New(dataBlocks As IReadOnlyList(Of TIADataBlockInfo))

        InitializeComponent()

        For Each dataBlock As TIADataBlockInfo In dataBlocks

            dgvDataBlocks.Rows.Add(
                dataBlock.Name,
                If(dataBlock.Number.HasValue, dataBlock.Number.Value.ToString(), ""),
                dataBlock.Type,
                If(dataBlock.IsInstanceDB, "Yes", "No"),
                If(dataBlock.IsSystemBlock, "Yes", "No"))

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
