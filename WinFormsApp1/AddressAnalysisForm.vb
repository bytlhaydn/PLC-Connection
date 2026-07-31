' Display-only dialog (Sprint 12.5): shows the Entries collected by
' AddressAnalyzer. No editing, no address correction, no reference to
' TagRepository at all - it only ever reads the list of
' AddressAnalysisEntry records it was given.
Public Class AddressAnalysisForm

    Public Sub New(entries As IReadOnlyList(Of AddressAnalysisEntry))

        InitializeComponent()

        For Each entry As AddressAnalysisEntry In entries

            dgvAreas.Rows.Add(entry.Area, entry.Count)

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
