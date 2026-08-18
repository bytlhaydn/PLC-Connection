' Shared "no records" placeholder for any DataGridView-driven page -
' before this, PLCMonitorControl was the only page in the app with any
' empty-state message at all (PopulateTagGrid/ResolveEmptyStateMessage);
' every other grid just rendered blank when there was nothing to show.
' Mirrors PLCMonitorControl's own approach exactly (a single placeholder
' row, message in the first column, gray italic text) rather than an
' overlay control, so it works with any grid regardless of column count
' and never fights DataGridView's own selection/paint pipeline.
Public Module GridEmptyState

    ''' <summary>
    ''' Call after a grid has been repopulated (Rows.Clear() then real rows
    ''' added, if any) - a no-op if the grid already has at least one row.
    ''' The placeholder row's Tag is left Nothing, the same "no real data
    ''' behind this row" signal every page's row-click/selection handler
    ''' already checks for real rows (Tag = the underlying entity).
    ''' messageColumnIndex defaults to the first column, but any grid whose
    ''' first column is a narrow image/status column (not a text column)
    ''' needs to pass the index of its first real text column instead -
    ''' setting .Value on an Image column's cell would either be invisible
    ''' or throw, depending on the column type.
    ''' </summary>
    Public Sub ShowIfEmpty(grid As DataGridView, message As String, Optional messageColumnIndex As Integer = 0)

        If grid.Rows.Count > 0 Then Return
        If grid.Columns.Count = 0 Then Return

        Dim rowIndex As Integer = grid.Rows.Add()
        Dim row As DataGridViewRow = grid.Rows(rowIndex)

        row.Cells(messageColumnIndex).Value = message
        row.DefaultCellStyle.ForeColor = Color.Gray
        row.DefaultCellStyle.Font = New Font(grid.Font, FontStyle.Italic)

    End Sub

End Module
