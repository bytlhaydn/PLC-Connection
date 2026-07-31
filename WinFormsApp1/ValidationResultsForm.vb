' Display-only dialog (Sprint 12.3): shows the Errors collected by
' RepositoryValidator. No editing, no Add/Update/Delete calls, no
' reference to TagRepository at all - it only ever reads the list of
' ValidationError records it was given.
Public Class ValidationResultsForm

    Public Sub New(errors As IReadOnlyList(Of ValidationError))

        InitializeComponent()

        For Each err As ValidationError In errors

            dgvErrors.Rows.Add(err.TagName, err.Address, err.Message)

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
