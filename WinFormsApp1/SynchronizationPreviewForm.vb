' Display-only dialog (Sprint 13.8): shows the Entries collected by
' TIASynchronizationService.Compare(). No editing, no importing, no
' deleting, and no Siemens API call of any kind - it only ever reads the
' list of TIASynchronizationEntry records it was given.
Public Class SynchronizationPreviewForm

    Public Sub New(entries As IReadOnlyList(Of TIASynchronizationEntry))

        InitializeComponent()

        For Each entry As TIASynchronizationEntry In entries

            dgvEntries.Rows.Add(
                entry.TagName,
                entry.Address,
                entry.Status.ToString(),
                entry.Description)

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
