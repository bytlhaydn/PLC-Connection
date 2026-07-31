Public Class TagManagerControl

    Private ReadOnly _tagRepository As TagRepository

    Public Sub New(tagRepository As TagRepository)

        InitializeComponent()

        _tagRepository = tagRepository

        SetupFilterComboBoxes()

        PopulateFromRepository()

    End Sub

    ' Populates the three filter ComboBoxes once, at construction. Group's
    ' item list is derived from the repository's current contents; Data
    ' Type and Status are the fixed lists the sprint specifies. Setting
    ' SelectedIndex fires each combo's SelectedIndexChanged, which calls
    ' PopulateFromRepository() a couple of extra times during startup -
    ' harmless with a handful of sample rows, and far simpler than
    ' suppressing events during setup.
    Private Sub SetupFilterComboBoxes()

        cmbFilterGroup.Items.Add("All Groups")

        For Each groupName As String In _tagRepository.GetDistinctGroups()
            cmbFilterGroup.Items.Add(groupName)
        Next

        cmbFilterGroup.SelectedIndex = 0

        cmbFilterDataType.Items.AddRange({"All Types", "Bool", "Int", "DInt", "Real", "String"})
        cmbFilterDataType.SelectedIndex = 0

        cmbFilterStatus.Items.AddRange({"All", "Enabled", "Disabled"})
        cmbFilterStatus.SelectedIndex = 0

    End Sub

    ' Manual population from TagRepository - no DataBinding, per Sprint
    ' 11.2/11.6. Reads the current search text and the three filter
    ' ComboBoxes each time it runs, so every existing caller (Add/Edit/
    ' Enable/Disable, as well as the new search/filter event handlers
    ' below) automatically displays results consistent with whatever
    ' filter is currently active, without needing its own parameters or a
    ' second population method. When every filter is at its "no filter"
    ' position (empty search, "All Groups", "All Types", "All"),
    ' GetFiltered returns the entire repository.
    Private Sub PopulateFromRepository()

        dgvTags.Rows.Clear()

        Dim searchText As String = txtSearch.Text.Trim()

        Dim group As String =
            If(cmbFilterGroup.SelectedIndex > 0, CStr(cmbFilterGroup.SelectedItem), Nothing)

        Dim dataType As String =
            If(cmbFilterDataType.SelectedIndex > 0, CStr(cmbFilterDataType.SelectedItem), Nothing)

        Dim enabledFilter As Boolean? = Nothing

        Select Case cmbFilterStatus.SelectedIndex
            Case 1
                enabledFilter = True
            Case 2
                enabledFilter = False
        End Select

        For Each tag As Tag In _tagRepository.GetFiltered(searchText, group, dataType, enabledFilter)

            Dim rowIndex As Integer = dgvTags.Rows.Add(
                tag.Name,
                tag.Address,
                tag.DataType,
                tag.Group,
                tag.Description,
                If(tag.Enabled, "🟢 Enabled", "⚪ Disabled"))

            ' Keep a direct reference to the underlying Tag on its row so
            ' Edit Tag can identify the selected tag unambiguously - names
            ' aren't guaranteed unique (no validation yet), so matching by
            ' displayed text would be unreliable.
            dgvTags.Rows(rowIndex).Tag = tag

        Next

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

        PopulateFromRepository()

    End Sub

    ' Was enabled but never wired to anything (Sprint 11.6 made search/
    ' filter live-update automatically, so no Refresh logic existed yet).
    ' Needed now that a tag can be added to the repository from outside
    ' this control entirely - SettingsControl's "Import from TIA" button
    ' (Sprint 13.7) - so the grid has an explicit way to pick up tags
    ' added elsewhere without the user having to touch search/filter.
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

        PopulateFromRepository()

    End Sub

    Private Sub cmbFilterGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterGroup.SelectedIndexChanged

        PopulateFromRepository()

    End Sub

    Private Sub cmbFilterDataType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterDataType.SelectedIndexChanged

        PopulateFromRepository()

    End Sub

    Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged

        PopulateFromRepository()

    End Sub

    Private Sub btnAddTag_Click(sender As Object, e As EventArgs) Handles btnAddTag.Click

        Using editor As New TagEditorForm(_tagRepository)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _tagRepository.Add(editor.ResultTag)

                ' Reuse the existing population method rather than
                ' recreating TagManagerControl - the grid just re-reads
                ' whatever the repository now holds.
                PopulateFromRepository()

            End If

        End Using

    End Sub

    Private Sub btnEditTag_Click(sender As Object, e As EventArgs) Handles btnEditTag.Click

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show("Please select a tag to edit.")
            Return

        End If

        Dim selectedTag As Tag = TryCast(dgvTags.SelectedRows(0).Tag, Tag)

        If selectedTag Is Nothing Then
            Return
        End If

        Using editor As New TagEditorForm(_tagRepository)

            editor.LoadTag(selectedTag)

            If editor.ShowDialog(Me) = DialogResult.OK Then

                _tagRepository.Update(editor.ResultTag)
                PopulateFromRepository()

            End If

        End Using

    End Sub

    Private Sub btnEnableTag_Click(sender As Object, e As EventArgs) Handles btnEnableTag.Click

        SetSelectedTagEnabled(True)

    End Sub

    Private Sub btnDisableTag_Click(sender As Object, e As EventArgs) Handles btnDisableTag.Click

        SetSelectedTagEnabled(False)

    End Sub

    ' Shared by Enable and Disable so the selection check, repository call
    ' dispatch, and grid refresh only exist once.
    Private Sub SetSelectedTagEnabled(enabled As Boolean)

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show("Please select a tag.")
            Return

        End If

        Dim selectedTag As Tag = TryCast(dgvTags.SelectedRows(0).Tag, Tag)

        If selectedTag Is Nothing Then
            Return
        End If

        If enabled Then
            _tagRepository.Enable(selectedTag.Id)
        Else
            _tagRepository.Disable(selectedTag.Id)
        End If

        PopulateFromRepository()

    End Sub

    Private Sub btnImportTags_Click(sender As Object, e As EventArgs) Handles btnImportTags.Click

        Using dialog As New OpenFileDialog()

            dialog.Filter = "CSV Files (*.csv)|*.csv"

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            ' All CSV reading/parsing/validation happens inside
            ' CsvTagImporter - this handler only triggers it and displays
            ' the result.
            Dim result As ImportResult = CsvTagImporter.Import(dialog.FileName, _tagRepository)

            PopulateFromRepository()

            MessageBox.Show(
                "Import completed." & vbCrLf & vbCrLf &
                $"Imported: {result.ImportedCount}" & vbCrLf &
                $"Skipped: {result.SkippedCount}" & vbCrLf &
                $"Validation errors: {result.Errors.Count}",
                "Import Tags",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        End Using

    End Sub

    Private Sub btnExportTags_Click(sender As Object, e As EventArgs) Handles btnExportTags.Click

        Using dialog As New SaveFileDialog()

            dialog.Filter = "CSV Files (*.csv)|*.csv"
            dialog.FileName = "Tags.csv"

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            ' All CSV generation/writing happens inside CsvTagExporter -
            ' this handler only triggers it and displays the result.
            Dim result As ExportResult = CsvTagExporter.Export(dialog.FileName, _tagRepository)

            If result.Success Then

                MessageBox.Show(
                    "Export completed successfully." & vbCrLf & vbCrLf &
                    $"Exported: {result.ExportedCount} Tags",
                    "Export Tags",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

            Else

                MessageBox.Show(
                    "Export failed." & vbCrLf & vbCrLf &
                    $"Reason: {result.ErrorMessage}",
                    "Export Tags",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            End If

        End Using

    End Sub

    Private Sub btnValidate_Click(sender As Object, e As EventArgs) Handles btnValidate.Click

        ' All rule-checking happens inside RepositoryValidator (which
        ' itself just reuses TagValidator) - this handler only triggers it
        ' and displays the results.
        Dim report As ValidationReport = RepositoryValidator.Validate(_tagRepository)

        MessageBox.Show(
            "Repository Validation Complete" & vbCrLf & vbCrLf &
            $"Total Tags: {report.TotalTags}" & vbCrLf &
            $"Valid: {report.ValidTags}" & vbCrLf &
            $"Invalid: {report.InvalidTags}",
            "Validate Tags",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        If report.InvalidTags > 0 Then

            Using detailsForm As New ValidationResultsForm(report.Errors)

                detailsForm.ShowDialog(Me)

            End Using

        End If

    End Sub

    Private Sub btnDuplicates_Click(sender As Object, e As EventArgs) Handles btnDuplicates.Click

        ' All grouping/detection happens inside DuplicateDetector - this
        ' handler only triggers it and displays the results.
        Dim report As DuplicateReport = DuplicateDetector.Detect(_tagRepository)

        MessageBox.Show(
            "Duplicate Analysis Complete" & vbCrLf & vbCrLf &
            $"Duplicate Names: {report.DuplicateNameCount}" & vbCrLf &
            $"Duplicate Addresses: {report.DuplicateAddressCount}",
            "Duplicate Tags",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        If report.Entries.Count > 0 Then

            Using detailsForm As New DuplicateResultsForm(report.Entries)

                detailsForm.ShowDialog(Me)

            End Using

        End If

    End Sub

    Private Sub btnAddressAnalysis_Click(sender As Object, e As EventArgs) Handles btnAddressAnalysis.Click

        ' All classification/counting happens inside AddressAnalyzer -
        ' this handler only triggers it and displays the results.
        Dim report As AddressAnalysisReport = AddressAnalyzer.Analyze(_tagRepository)

        MessageBox.Show(
            "Address Analysis Complete" & vbCrLf & vbCrLf &
            $"Total Tags: {report.TotalTags}" & vbCrLf &
            $"Inputs: {report.Inputs}" & vbCrLf &
            $"Outputs: {report.Outputs}" & vbCrLf &
            $"Markers: {report.Markers}" & vbCrLf &
            $"Data Blocks: {report.DataBlocks}" & vbCrLf &
            $"Unique DBs: {report.UniqueDataBlocks}",
            "Address Analysis",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        If report.Entries.Count > 0 Then

            Using detailsForm As New AddressAnalysisForm(report.Entries)

                detailsForm.ShowDialog(Me)

            End Using

        End If

    End Sub

End Class
