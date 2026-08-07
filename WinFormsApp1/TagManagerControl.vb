Public Class TagManagerControl

    ' Dashboard live-update bug fix: raised wherever this control changes
    ' how many Tags exist or how they're assigned (Add/Import/Assign PLC) -
    ' TagRepository itself is never modified, this only announces that its
    ' already-existing Count()/GetAssignedTags()/GetUnassignedTags() now
    ' return something different.
    Public Event TagsChanged()

    Private ReadOnly _tagRepository As TagRepository

    ' Sprint 14.7: needed only so AssignPLCForm can be populated with the
    ' current list of PLCs - this control never mutates
    ' PLCConfigurationRepository itself, only reads from it.
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Public Sub New(tagRepository As TagRepository, plcConfigurationRepository As PLCConfigurationRepository)

        InitializeComponent()

        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository

        SetupFilterComboBoxes()

        PopulateFromRepository()

        ' Sprint 31.3: page is never disposed (docked/undocked like every
        ' other page), so a permanent ThemeChanged subscription is safe.
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

    End Sub

    Private Sub ApplyIcons()

        Dim dpiScale As Single = Me.DeviceDpi / 96.0F
        IconService.Instance.ApplyToButton(btnRefresh, IconType.ActionRefresh, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnAddTag, IconType.ActionAdd, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnEditTag, IconType.ActionEdit, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnDeleteTag, IconType.ActionDelete, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnImportTags, IconType.ActionImport, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnExportTags, IconType.ActionExport, IconSize.Size20, dpiScale)

    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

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

        ' Localized via PopulateLocalizedCombo since only SelectedIndex is
        ' ever read (Select Case in PopulateFromRepository) - never
        ' SelectedItem text, so retranslation on language change is safe.
        ' cmbFilterGroup/cmbFilterDataType are left untranslated: Group
        ' mixes a static "All Groups" entry with dynamic tag Group values,
        ' and Data Type's entries ("Bool", "Int", ...) are fixed technical
        ' literals compared directly against tag.DataType.
        PopulateLocalizedCombo(cmbFilterStatus, {StringKeys.TagMgrFilterAll, StringKeys.TagMgrFilterEnabled, StringKeys.TagMgrFilterDisabled})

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
    '
    ' Made Public in Sprint 13.9 (was Private) so SettingsControl's
    ' "Execute Synchronization" button can refresh this page's grid after
    ' a synchronization run - reusing this exact method rather than
    ' creating a second refresh path.
    Public Sub PopulateFromRepository()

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
                If(tag.Enabled, LocalizationService.Instance.Translate(StringKeys.StatusEnabled), LocalizationService.Instance.Translate(StringKeys.StatusDisabled)),
                If(tag.PLCId.HasValue, tag.PLCName, LocalizationService.Instance.Translate(StringKeys.StatusUnassigned)))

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

                RaiseEvent TagsChanged()

            End If

        End Using

    End Sub

    Private Sub btnEditTag_Click(sender As Object, e As EventArgs) Handles btnEditTag.Click

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTagToEdit))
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

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTag))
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

            RaiseEvent TagsChanged()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlImportedFormat), result.ImportedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlSkippedFormat), result.SkippedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlValidationErrorsFormat), result.Errors.Count),
                LocalizationService.Instance.Translate(StringKeys.TagMgrImportTitle),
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
                    LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess) & vbCrLf & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrExportedTagsFormat), result.ExportedCount),
                    LocalizationService.Instance.Translate(StringKeys.TagMgrExportTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

            Else

                MessageBox.Show(
                    LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                    LocalizationService.Instance.Translate(StringKeys.TagMgrExportTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            End If

        End Using

    End Sub

    ' Sprint 14.7: opens AssignPLCForm for the selected Tag and applies
    ' whatever the user chose (Assign / Remove Assignment / Cancel) via
    ' TagRepository's new assignment methods. AssignPLCForm never touches
    ' the repository itself - it only reports the selection, matching how
    ' TagEditorForm/PLCEditorForm never call Add/Update on their own.
    Private Sub btnAssignPlc_Click(sender As Object, e As EventArgs) Handles btnAssignPlc.Click

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTag))
            Return

        End If

        Dim selectedTag As Tag = TryCast(dgvTags.SelectedRows(0).Tag, Tag)

        If selectedTag Is Nothing Then
            Return
        End If

        Using dialog As New AssignPLCForm(_plcConfigurationRepository, selectedTag.PLCId)

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            If dialog.RemovalRequested Then

                _tagRepository.RemoveAssignment(selectedTag.Id)

                LoggingService.Instance.LogInfo(
                    $"Assignment removed: {selectedTag.Name}.", "TagRepository")

            Else

                ' Prevent assignment to a PLC that no longer exists -
                ' reuse GetById rather than trusting the dialog's cached
                ' Id/Name blindly, in case the PLC was deleted elsewhere.
                Dim plc As PLCConfiguration = _plcConfigurationRepository.GetById(dialog.SelectedPlcId.Value)

                If plc Is Nothing Then

                    LoggingService.Instance.LogError(
                        $"Assignment failed: selected PLC no longer exists (Tag: {selectedTag.Name}).", "TagRepository")

                    MessageBox.Show(
                        LocalizationService.Instance.Translate(StringKeys.TagMgrPlcNoLongerExists),
                        LocalizationService.Instance.Translate(StringKeys.TagMgrAssignPlcTitle),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    Return

                End If

                Dim wasAlreadyAssigned As Boolean = selectedTag.PLCId.HasValue

                _tagRepository.AssignToPLC(selectedTag.Id, plc.Id, plc.Name)

                If wasAlreadyAssigned Then

                    LoggingService.Instance.LogInfo(
                        $"Assignment changed: {selectedTag.Name} -> {plc.Name}.", "TagRepository")

                Else

                    LoggingService.Instance.LogInfo(
                        $"Tag assigned: {selectedTag.Name} -> {plc.Name}.", "TagRepository")

                End If

            End If

            ' Reuse the existing population method rather than recreating
            ' TagManagerControl or the grid.
            PopulateFromRepository()

            RaiseEvent TagsChanged()

        End Using

    End Sub

    Private Sub btnValidate_Click(sender As Object, e As EventArgs) Handles btnValidate.Click

        ' All rule-checking happens inside RepositoryValidator (which
        ' itself just reuses TagValidator) - this handler only triggers it
        ' and displays the results.
        Dim report As ValidationReport = RepositoryValidator.Validate(_tagRepository)

        MessageBox.Show(
            LocalizationService.Instance.Translate(StringKeys.TagMgrRepositoryValidationComplete) & vbCrLf & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrTotalTagsFormat), report.TotalTags) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrValidFormat), report.ValidTags) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrInvalidFormat), report.InvalidTags),
            LocalizationService.Instance.Translate(StringKeys.TagMgrValidateTagsTitle),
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
            LocalizationService.Instance.Translate(StringKeys.TagMgrDuplicateAnalysisComplete) & vbCrLf & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrDuplicateNamesFormat), report.DuplicateNameCount) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrDuplicateAddressesFormat), report.DuplicateAddressCount),
            LocalizationService.Instance.Translate(StringKeys.TagMgrDuplicateTagsTitle),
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
            LocalizationService.Instance.Translate(StringKeys.TagMgrAddressAnalysisComplete) & vbCrLf & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrTotalTagsFormat), report.TotalTags) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrInputsFormat), report.Inputs) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrOutputsFormat), report.Outputs) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrMarkersFormat), report.Markers) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrDataBlocksFormat), report.DataBlocks) & vbCrLf &
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrUniqueDbsFormat), report.UniqueDataBlocks),
            LocalizationService.Instance.Translate(StringKeys.TagMgrAddressAnalysisTitle),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        If report.Entries.Count > 0 Then

            Using detailsForm As New AddressAnalysisForm(report.Entries)

                detailsForm.ShowDialog(Me)

            End Using

        End If

    End Sub

    Private Shared Sub PopulateLocalizedCombo(combo As ComboBox, itemKeys As String())

        combo.Items.Clear()

        For Each itemKey As String In itemKeys
            combo.Items.Add(LocalizationService.Instance.Translate(itemKey))
        Next

        combo.Tag = itemKeys
        combo.SelectedIndex = 0

    End Sub

End Class
