' Display-only dialog (Sprint 12.4): shows the Entries collected by
' DuplicateDetector. No editing, no merge/delete/rename calls, no
' reference to TagRepository at all - it only ever reads the list of
' DuplicateEntry records it was given.
Public Class DuplicateResultsForm

    Public Sub New(entries As IReadOnlyList(Of DuplicateEntry))

        InitializeComponent()

        For Each entry As DuplicateEntry In entries

            dgvDuplicates.Rows.Add(entry.DuplicateType.ToString(), entry.TagName, entry.Address, entry.Occurrences)

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
