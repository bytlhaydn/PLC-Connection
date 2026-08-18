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

    ' Tag Manager TIA Integration Task: the same shared TIAProjectService
    ' instance Form1 also hands to SettingsControl and WatchModeService -
    ' never a private instance of its own, so "Import from TIA Portal"
    ' here and Settings -> TIA Integration's own buttons always agree on
    ' whether a project is currently open. This control never references
    ' Siemens.Engineering itself; every TIA call goes through this
    ' service's existing public methods exactly as SettingsControl already
    ' calls them.
    Private ReadOnly _tiaProjectService As TIAProjectService

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar) - counts come straight from TagRepository, refreshed
    ' every time PopulateFromRepository() runs (i.e. after every mutation
    ' this page already re-populates for), never a second tracking
    ' mechanism.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(tagRepository As TagRepository, plcConfigurationRepository As PLCConfigurationRepository, tiaProjectService As TIAProjectService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _tiaProjectService = tiaProjectService

        SetupFilterComboBoxes()
        InitializeGrid()
        BuildKpiBar()

        PopulateFromRepository()

        ' Sprint 31.3: page is never disposed (docked/undocked like every
        ' other page), so a permanent ThemeChanged subscription is safe.
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

    End Sub

    ' Every action button sits on its own colored background now (see
    ' TagManagerControl.Designer.vb), so - same fix PLCMonitorControl.
    ' ApplyButtonIcons/AlarmControl.ApplyIcons use for their own colored
    ' buttons - each icon is requested with an explicit white TintColor
    ' instead of IconService's default theme-foreground color, which would
    ' be nearly invisible here.
    Private Sub ApplyIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        ApplyButtonIcon(btnRefresh, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnValidate, IconType.StatusSuccess, options)
        ApplyButtonIcon(btnDuplicates, IconType.ActionSearch, options)
        ApplyButtonIcon(btnAddressAnalysis, IconType.ReportChart, options)
        ApplyButtonIcon(btnAddTag, IconType.ActionAdd, options)
        ApplyButtonIcon(btnEditTag, IconType.ActionEdit, options)
        ApplyButtonIcon(btnDeleteTag, IconType.ActionDelete, options)
        ApplyButtonIcon(btnEnableTag, IconType.ActionPlay, options)
        ApplyButtonIcon(btnDisableTag, IconType.ActionStop, options)
        ApplyButtonIcon(btnImportTags, IconType.ActionImport, options)
        ApplyButtonIcon(btnExportTags, IconType.ActionExport, options)
        ApplyButtonIcon(btnAssignPlc, IconType.PlcDevice, options)
        ApplyButtonIcon(btnAssignAddress, IconType.ActionEdit, options)
        ApplyButtonIcon(btnDeleteAllTags, IconType.ActionDelete, options)

    End Sub

    Private Sub ApplyButtonIcon(btn As Button, iconType As IconType, options As IconOptions)

        btn.Image = IconService.Instance.GetIcon(iconType, options)
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    ' -----------------------------------------------------------------
    ' Grid styling (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub InitializeGrid()

        dgvTags.EnableHeadersVisualStyles = False
        dgvTags.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvTags.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvTags.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvTags.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvTags.ColumnHeadersHeight = 36
        dgvTags.RowTemplate.Height = 32
        dgvTags.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvTags.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvTags.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvTags.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvTags.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Function RowZebraColor(rowIndex As Integer) As Color

        Return If(rowIndex Mod 2 = 0, Color.White, Color.FromArgb(247, 249, 252))

    End Function

    Private Sub dgvTags_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTags.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvTags.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvTags_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTags.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvTags.Rows.Count Then
            dgvTags.Rows(e.RowIndex).DefaultCellStyle.BackColor = RowZebraColor(e.RowIndex)
        End If

    End Sub

    ' Colors the Status/Assigned PLC cells from the underlying Tag (never
    ' from the already-localized display string), so this stays correct
    ' regardless of the active UI language.
    Private Sub ApplyRowStyle(row As DataGridViewRow, rowIndex As Integer, tag As Tag)

        row.DefaultCellStyle.BackColor = RowZebraColor(rowIndex)

        If tag.Enabled Then
            row.Cells("colTagStatus").Style.ForeColor = Color.SeaGreen
            row.Cells("colTagStatus").Style.Font = New Font(dgvTags.Font, FontStyle.Bold)
        Else
            row.Cells("colTagStatus").Style.ForeColor = Color.Gray
            row.Cells("colTagStatus").Style.Font = New Font(dgvTags.Font, FontStyle.Italic)
        End If

        row.Cells("colTagAssignedPlc").Style.ForeColor = If(tag.PLCId.HasValue, Color.RoyalBlue, Color.Gray)

        ' TIA Tag Import Redesign - Phase 1 review fix: makes a symbolic
        ' (Address = "") tag's "Not Assigned" cell visually distinct from
        ' an ordinary populated address, at a glance, without adding a new
        ' grid column/icon. Phase 2 extends the same green/orange language
        ' to the dedicated Runtime Status column - "Show a green
        ' indicator" once an address exists.
        If String.IsNullOrWhiteSpace(tag.Address) Then

            row.Cells("colTagAddress").Style.ForeColor = Color.FromArgb(230, 126, 34)
            row.Cells("colTagAddress").Style.Font = New Font(dgvTags.Font, FontStyle.Italic)
            row.Cells("colTagRuntimeStatus").Style.ForeColor = Color.FromArgb(230, 126, 34)
            row.Cells("colTagRuntimeStatus").Style.Font = New Font(dgvTags.Font, FontStyle.Italic)

        Else

            row.Cells("colTagRuntimeStatus").Style.ForeColor = Color.SeaGreen
            row.Cells("colTagRuntimeStatus").Style.Font = New Font(dgvTags.Font, FontStyle.Bold)

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 4
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next

        AddKpiTile(table, 0, "TagMgrKpiTotal", "Total", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "TagMgrKpiEnabled", "Enabled", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 2, "TagMgrKpiDisabled", "Disabled", Color.Gray, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 3, "TagMgrKpiAssigned", "Assigned", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 4, "TagMgrKpiUnassigned", "Unassigned", Color.FromArgb(230, 126, 34), Color.FromArgb(255, 246, 235))

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 0, 6, 0)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 22,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, 0)
        _kpiValues(captionFallback) = valueLbl

    End Sub

    Private Sub RefreshKpiBar()

        Dim allTags As IReadOnlyList(Of Tag) = _tagRepository.GetAll()

        Dim total As Integer = allTags.Count
        Dim enabledCount As Integer = 0
        Dim assignedCount As Integer = 0

        For Each tag As Tag In allTags

            If tag.Enabled Then
                enabledCount += 1
            End If

            If tag.PLCId.HasValue Then
                assignedCount += 1
            End If

        Next

        SetKpiValue("Total", total.ToString())
        SetKpiValue("Enabled", enabledCount.ToString())
        SetKpiValue("Disabled", (total - enabledCount).ToString())
        SetKpiValue("Assigned", assignedCount.ToString())
        SetKpiValue("Unassigned", (total - assignedCount).ToString())

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

    End Sub

    ' Populates the three filter ComboBoxes once, at construction. Group's
    ' and Data Type's item lists are both derived from the repository's
    ' current contents (TIA Tag Import Redesign - Phase 1: Data Type used
    ' to be a fixed list, but TIA-imported tags carry real Siemens type
    ' strings like "Array[1..22] of Byte" that list never anticipated);
    ' Status is the fixed list the sprint specifies. Setting SelectedIndex
    ' fires each combo's SelectedIndexChanged, which calls
    ' PopulateFromRepository() a couple of extra times during startup -
    ' harmless with a handful of sample rows, and far simpler than
    ' suppressing events during setup.
    Private Sub SetupFilterComboBoxes()

        RefreshGroupFilterItems()
        RefreshDataTypeFilterItems()

        ' Localized via PopulateLocalizedCombo since only SelectedIndex is
        ' ever read (Select Case in PopulateFromRepository) - never
        ' SelectedItem text, so retranslation on language change is safe.
        ' cmbFilterGroup/cmbFilterDataType are left untranslated: both mix
        ' a static "All ..." entry with dynamic values read straight from
        ' tag data, never a fixed set of localizable literals.
        PopulateLocalizedCombo(cmbFilterStatus, {StringKeys.TagMgrFilterAll, StringKeys.TagMgrFilterEnabled, StringKeys.TagMgrFilterDisabled})

        ' Phase 2 - Manual Address Assignment: Runtime Status is exactly
        ' three fixed values (unlike Group/Data Type, nothing to derive
        ' from repository contents) - same PopulateLocalizedCombo idiom
        ' cmbFilterStatus already uses.
        PopulateLocalizedCombo(cmbFilterRuntimeStatus, {StringKeys.TagMgrFilterAll, StringKeys.TagMgrRuntimeStatusReady, StringKeys.TagMgrRuntimeStatusSymbolic})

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

        ' Phase 2 - Manual Address Assignment: index 1 = "Runtime Ready"
        ' (True), index 2 = "Symbolic Only" (False) - same 0/1/2 -> Nothing/
        ' True/False convention cmbFilterStatus already uses above.
        Dim runtimeStatusFilter As Boolean? = Nothing

        Select Case cmbFilterRuntimeStatus.SelectedIndex
            Case 1
                runtimeStatusFilter = True
            Case 2
                runtimeStatusFilter = False
        End Select

        For Each tag As Tag In _tagRepository.GetFiltered(searchText, group, dataType, enabledFilter, runtimeStatusFilter)

            ' TIA Tag Import Redesign - Phase 1 review fix: a symbolic
            ' TIA-imported tag's Address is always "" by design (see
            ' TIAProjectService.ImportDataBlockMembers's remarks) - shown
            ' as a translated "Not Assigned" rather than a blank cell that
            ' could otherwise be mistaken for a rendering glitch or a
            ' missing value on an ordinary tag.
            Dim isRuntimeReady As Boolean = Not String.IsNullOrWhiteSpace(tag.Address)

            Dim addressDisplay As String =
                If(isRuntimeReady,
                   tag.Address,
                   LocalizationService.Instance.Translate(StringKeys.TagMgrAddressNotAssigned))

            ' Phase 2 - Manual Address Assignment: Runtime Status is purely
            ' derived from Address at render time, same as addressDisplay
            ' above - nothing new to keep in sync after AddressAssignmentForm
            ' persists a real Address.
            Dim runtimeStatusDisplay As String =
                If(isRuntimeReady,
                   LocalizationService.Instance.Translate(StringKeys.TagMgrRuntimeStatusReady),
                   LocalizationService.Instance.Translate(StringKeys.TagMgrRuntimeStatusSymbolic))

            Dim rowIndex As Integer = dgvTags.Rows.Add(
                tag.Name,
                addressDisplay,
                tag.DataType,
                tag.Group,
                tag.Description,
                If(tag.Enabled, LocalizationService.Instance.Translate(StringKeys.StatusEnabled), LocalizationService.Instance.Translate(StringKeys.StatusDisabled)),
                If(tag.PLCId.HasValue, tag.PLCName, LocalizationService.Instance.Translate(StringKeys.StatusUnassigned)),
                runtimeStatusDisplay)

            ' Keep a direct reference to the underlying Tag on its row so
            ' Edit Tag can identify the selected tag unambiguously - names
            ' aren't guaranteed unique (no validation yet), so matching by
            ' displayed text would be unreliable.
            dgvTags.Rows(rowIndex).Tag = tag

            ApplyRowStyle(dgvTags.Rows(rowIndex), rowIndex, tag)

        Next

        GridEmptyState.ShowIfEmpty(dgvTags, LocalizationService.Instance.Translate(StringKeys.TagMgrNoTagsFound))

        RefreshKpiBar()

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

    Private Sub cmbFilterRuntimeStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterRuntimeStatus.SelectedIndexChanged

        PopulateFromRepository()

    End Sub

    Private Sub btnAddTag_Click(sender As Object, e As EventArgs) Handles btnAddTag.Click

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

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

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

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

    ' Delete Tag investigation: this handler, and TagRepository.Remove(),
    ' never existed before - btnDeleteTag was permanently
    ' Enabled = False with no Click handler wired at all (confirmed across
    ' this project's entire git history, both before and after the
    ' SQLite migration), and TagRepository had no delete capability of any
    ' kind. Not a regression - the feature was simply never implemented.
    ' Multi-select aware (dgvTags.MultiSelect = True, Phase 2) so all
    ' currently selected rows are deleted together after one confirmation,
    ' matching AssignAddressesSequentially's selection-gathering pattern.
    Private Sub btnDeleteTag_Click(sender As Object, e As EventArgs) Handles btnDeleteTag.Click

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTag))
            Return

        End If

        Dim selectedTags As New List(Of Tag)

        For Each row As DataGridViewRow In dgvTags.SelectedRows

            Dim tag As Tag = TryCast(row.Tag, Tag)

            If tag IsNot Nothing Then
                selectedTags.Add(tag)
            End If

        Next

        If selectedTags.Count = 0 Then
            Return
        End If

        Dim confirmMessage As String =
            If(selectedTags.Count = 1,
               String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrConfirmDeleteSingleFormat), selectedTags(0).Name),
               String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrConfirmDeleteMultipleFormat), selectedTags.Count))

        Dim confirm As DialogResult = MessageBox.Show(
            confirmMessage,
            LocalizationService.Instance.Translate(StringKeys.WatchConfirmDeleteTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then
            Return
        End If

        For Each tag As Tag In selectedTags

            _tagRepository.Remove(tag.Id)

            LoggingService.Instance.LogInfo($"Tag deleted: {tag.Name}.", "TagRepository")

        Next

        ' Reuse the existing population method rather than recreating
        ' TagManagerControl or the grid - already refreshes the KPI bar
        ' internally (PopulateFromRepository -> RefreshKpiBar).
        PopulateFromRepository()

        RaiseEvent TagsChanged()

    End Sub

    ' Deletes every Tag in the repository - deliberately ignores the
    ' current selection/search/filter (reads _tagRepository.Count()
    ' directly, not the grid), since "Delete All" means the whole
    ' repository, not just whatever happens to be visible. Same
    ' confirm -> repository call -> PopulateFromRepository -> TagsChanged
    ' shape as btnDeleteTag_Click, just via RemoveAll() instead of a
    ' per-Id loop.
    Private Sub btnDeleteAllTags_Click(sender As Object, e As EventArgs) Handles btnDeleteAllTags.Click

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        Dim totalCount As Integer = _tagRepository.Count()

        If totalCount = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrNoTagsToDelete))
            Return

        End If

        Dim confirm As DialogResult = MessageBox.Show(
            String.Format(LocalizationService.Instance.Translate(StringKeys.TagMgrConfirmDeleteAllFormat), totalCount),
            LocalizationService.Instance.Translate(StringKeys.WatchConfirmDeleteTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then
            Return
        End If

        _tagRepository.RemoveAll()

        LoggingService.Instance.LogInfo($"All tags deleted ({totalCount}).", "TagRepository")

        PopulateFromRepository()

        RaiseEvent TagsChanged()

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

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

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

        ' PLC Monitor New Architecture Task: Enable/Disable previously never
        ' raised this event (the only one of TagManagerControl's mutations
        ' that didn't), so a Tag disabled here stayed in PLC Monitor's
        ' Runtime Ready list until that page was next made visible.
        RaiseEvent TagsChanged()

    End Sub

    ' Tag Manager TIA Integration Task: btnImportTags itself no longer
    ' imports anything directly - it now just shows cmsImport (an "Import"
    ' split-button, emulated with a plain Button + ContextMenuStrip, the
    ' same technique this app already has no other precedent for but is
    ' the standard WinForms approach) with two choices, so CSV import and
    ' TIA import can share one toolbar button without either hiding the
    ' other.
    Private Sub btnImportTags_Click(sender As Object, e As EventArgs) Handles btnImportTags.Click

        cmsImport.Show(btnImportTags, New Point(0, btnImportTags.Height))

    End Sub

    ' Unchanged from before this task - still the only place CSV
    ' reading/parsing/validation is triggered (CsvTagImporter does all of
    ' it), just reached from the Import dropdown's first item instead of
    ' directly from btnImportTags.Click.
    Private Sub tsmiImportCsv_Click(sender As Object, e As EventArgs) Handles tsmiImportCsv.Click

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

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

    ' Tag Manager TIA Integration Task: reuses TIAProjectService/
    ' ImportDataBlockMembers exactly as SettingsControl's own "Import from
    ' TIA" button (btnImportFromTia_Click) already does - no Siemens API
    ' code of any kind here, and no new import/validation/conversion logic
    ' (that all still lives in TIAProjectService.ImportDataBlockMembers,
    ' called the same way from both places). The only new behavior is the
    ' orchestration this method adds around that one call:
    '   - if _tiaProjectService already has a project open (whether opened
    '     from here on an earlier click, or from Settings -> TIA
    '     Integration - it is the same shared instance either way), that
    '     project is reused as-is and OpenProject() is never called;
    '   - otherwise the same "pick a .ap18 file" dialog SettingsControl's
    '     btnOpenTiaProject_Click already uses is shown once, then
    '     OpenProject() opens it.
    ' Single-Data-Block Import Workflow: "Open Project -> Browse Data
    ' Blocks -> Browse DB Members -> Import" no longer collapses to one
    ' ImportDataBlockMembers() call that walks every Data Block - a
    ' TIADataBlockPickerForm now sits between opening the project and
    ' importing, listing GetDataBlockNames()'s result, and only the one
    ' Data Block the user picks is imported.
    Private Sub tsmiImportTia_Click(sender As Object, e As EventArgs) Handles tsmiImportTia.Click

        ImportFromTia()

    End Sub

    ' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: extracted to
    ' Public so SettingsControl's own "Import from TIA" button can call the
    ' exact same flow (data block picker, PLC picker, import, summary)
    ' instead of duplicating it - SettingsControl has no
    ' PLCConfigurationRepository of its own, but already holds a reference
    ' to this control (_tagManagerPage), which does.
    Public Sub ImportFromTia()

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        Try

            If Not _tiaProjectService.HasOpenProject Then

                Using dialog As New OpenFileDialog()

                    dialog.Filter = "TIA Portal Projects (*.ap18)|*.ap18|All Files (*.*)|*.*"

                    If dialog.ShowDialog(Me) <> DialogResult.OK Then
                        Return
                    End If

                    _tiaProjectService.OpenProject(dialog.FileName)

                End Using

            End If

            Dim dataBlockNames As List(Of String) = _tiaProjectService.GetDataBlockNames()

            If dataBlockNames.Count = 0 Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TiaDbPickerNoDataBlocks))
                Return

            End If

            Dim selectedDataBlockName As String

            Using picker As New TIADataBlockPickerForm(dataBlockNames)

                If picker.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                selectedDataBlockName = picker.SelectedDataBlockName

            End Using

            ' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: every
            ' imported tag must automatically belong to a PLC, so the
            ' target PLC is chosen once, up front, via the exact same
            ' picker manual "Assign PLC" already uses (btnAssignPlc_Click
            ' below) - no new UI, no separate assignment mechanism.
            Dim targetPlcId As Guid
            Dim targetPlcName As String

            Using plcDialog As New AssignPLCForm(_plcConfigurationRepository, Nothing)

                If plcDialog.ShowDialog(Me) <> DialogResult.OK OrElse plcDialog.RemovalRequested OrElse Not plcDialog.SelectedPlcId.HasValue Then
                    MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.SetCtlImportCancelledNoPlc))
                    Return
                End If

                targetPlcId = plcDialog.SelectedPlcId.Value
                targetPlcName = plcDialog.SelectedPlcName

            End Using

            Dim result As ImportResult = _tiaProjectService.ImportDataBlockMembers(_tagRepository, selectedDataBlockName, targetPlcId, targetPlcName)

            If Not result.Committed Then

                MessageBox.Show(
                    LocalizationService.Instance.Translate(StringKeys.SetCtlImportRolledBack),
                    LocalizationService.Instance.Translate(StringKeys.SetCtlImportFromTiaTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                Return

            End If

            ' Group filter's item list is only ever populated once, at
            ' construction (SetupFilterComboBoxes) - a TIA import very
            ' likely just added Data Block names (Tag.Group) that weren't
            ' there before, so this refreshes it the same way
            ' SetupFilterComboBoxes originally built it. CSV import is
            ' deliberately left untouched (out of this task's scope) and
            ' still doesn't do this. RefreshDataTypeFilterItems() likewise
            ' picks up any new Siemens type strings the import just added
            ' (TIA Tag Import Redesign - Phase 1).
            RefreshGroupFilterItems()
            RefreshDataTypeFilterItems()

            PopulateFromRepository()

            RaiseEvent TagsChanged()

            ' Sprint 5.1: reports address generation and PLC assignment
            ' alongside the existing Imported/Skipped/Errors summary -
            ' WrongPlc only appears when it's actually non-zero, since it
            ' represents tags the sprint explicitly requires be reported
            ' rather than silently reassigned.
            Dim summaryLines As New List(Of String) From {
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportComplete),
                String.Empty,
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlImportedFormat), result.ImportedCount),
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlAddressesGeneratedFormat), result.AddressesGeneratedCount),
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlTagsAssignedToPlcFormat), result.AssignedCount, result.AssignedPlcName),
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlSkippedFormat), result.SkippedCount)
            }

            If result.WrongPlcCount > 0 Then
                summaryLines.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlWrongPlcFormat), result.WrongPlcCount))
            End If

            summaryLines.Add(String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlValidationErrorsFormat), result.Errors.Count))
            summaryLines.Add(String.Empty)
            summaryLines.Add(LocalizationService.Instance.Translate(StringKeys.SetCtlReadyForReadWrite))

            MessageBox.Show(
                String.Join(vbCrLf, summaryLines),
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFromTiaTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFromTiaTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Rebuilds cmbFilterGroup's item list from the repository's current
    ' Group values, same source SetupFilterComboBoxes originally read from -
    ' preserves the current selection if it still exists, otherwise falls
    ' back to "All Groups" (index 0).
    Private Sub RefreshGroupFilterItems()

        Dim currentSelection As String =
            If(cmbFilterGroup.SelectedIndex > 0, CStr(cmbFilterGroup.SelectedItem), Nothing)

        cmbFilterGroup.Items.Clear()
        cmbFilterGroup.Items.Add("All Groups")

        For Each groupName As String In _tagRepository.GetDistinctGroups()
            cmbFilterGroup.Items.Add(groupName)
        Next

        If currentSelection IsNot Nothing AndAlso cmbFilterGroup.Items.Contains(currentSelection) Then
            cmbFilterGroup.SelectedItem = currentSelection
        Else
            cmbFilterGroup.SelectedIndex = 0
        End If

    End Sub

    ' TIA Tag Import Redesign - Phase 1: rebuilds cmbFilterDataType's item
    ' list from the repository's current DataType values, same pattern as
    ' RefreshGroupFilterItems - replaces the old fixed
    ' {"Bool","Int","DInt","Real","String"} list, which never anticipated
    ' TIA-imported Siemens type strings such as "Array[1..22] of Byte" or a
    ' UDT name.
    Private Sub RefreshDataTypeFilterItems()

        Dim currentSelection As String =
            If(cmbFilterDataType.SelectedIndex > 0, CStr(cmbFilterDataType.SelectedItem), Nothing)

        cmbFilterDataType.Items.Clear()
        cmbFilterDataType.Items.Add("All Types")

        For Each dataTypeName As String In _tagRepository.GetDistinctDataTypes()
            cmbFilterDataType.Items.Add(dataTypeName)
        Next

        If currentSelection IsNot Nothing AndAlso cmbFilterDataType.Items.Contains(currentSelection) Then
            cmbFilterDataType.SelectedItem = currentSelection
        Else
            cmbFilterDataType.SelectedIndex = 0
        End If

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

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTag))
            Return

        End If

        Dim selectedTag As Tag = TryCast(dgvTags.SelectedRows(0).Tag, Tag)

        If selectedTag Is Nothing Then
            Return
        End If

        ' TIA Tag Import Redesign - Phase 1 review fix: a TIA-imported
        ' symbolic tag (Address = "") has nothing for PLCService/S7NetPlus
        ' to read or write yet - block the assignment itself here, at the
        ' one place a Tag becomes eligible for Watch Mode/PLC operations,
        ' rather than letting it reach WatchTagPickerForm/WatchMonitoringService
        ' and fail silently there.
        If String.IsNullOrWhiteSpace(selectedTag.Address) Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.TagSymbolicNoAddressMessage),
                LocalizationService.Instance.Translate(StringKeys.TagMgrAssignPlcTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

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

    ' Phase 2 - Manual Address Assignment: opens AddressAssignmentForm once
    ' per selected row, in sequence - dgvTags.MultiSelect is now True
    ' (TagManagerControl.Designer.vb) specifically so a batch of symbolic
    ' tags can be walked through "one by one" without reopening the dialog
    ' from the button each time. AddressAssignmentForm persists each
    ' address itself (see its own remarks), so this loop only needs to
    ' track progress and refresh once at the end - not accumulate results
    ' the way TagEditorForm's single-tag Add/Edit flow does.
    Private Sub btnAssignAddress_Click(sender As Object, e As EventArgs) Handles btnAssignAddress.Click

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        If dgvTags.SelectedRows.Count = 0 Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TagMgrSelectTagsToAssignAddress))
            Return

        End If

        Dim selectedTags As New List(Of Tag)

        For Each row As DataGridViewRow In dgvTags.SelectedRows

            Dim tag As Tag = TryCast(row.Tag, Tag)

            If tag IsNot Nothing Then
                selectedTags.Add(tag)
            End If

        Next

        ' Oldest-selected-first is irrelevant here (there is no natural
        ' order to preserve) - grid row order gives a stable, predictable
        ' walk instead of DataGridView's own SelectedRows order (which is
        ' reverse click order). One pass to map each Tag to its row index,
        ' rather than re-scanning the grid inside the sort comparator.
        Dim rowOrder As New Dictionary(Of Tag, Integer)

        For i As Integer = 0 To dgvTags.Rows.Count - 1

            Dim rowTag As Tag = TryCast(dgvTags.Rows(i).Tag, Tag)

            If rowTag IsNot Nothing Then
                rowOrder(rowTag) = i
            End If

        Next

        selectedTags.Sort(Function(a, b) rowOrder(a).CompareTo(rowOrder(b)))

        AssignAddressesSequentially(selectedTags)

    End Sub

    Private Sub AssignAddressesSequentially(tags As List(Of Tag))

        For index As Integer = 0 To tags.Count - 1

            Dim progressText As String =
                If(tags.Count > 1,
                   String.Format(LocalizationService.Instance.Translate(StringKeys.AddrAsgnProgressFormat), index + 1, tags.Count),
                   Nothing)

            Using dialog As New AddressAssignmentForm(tags(index), _tagRepository, progressText)

                If dialog.ShowDialog(Me) <> DialogResult.OK Then

                    ' Cancelling one tag stops the whole remaining batch -
                    ' predictable, and whatever was already saved in prior
                    ' iterations (AddressAssignmentForm persists
                    ' immediately, per its own remarks) is kept.
                    Exit For

                End If

            End Using

        Next

        PopulateFromRepository()

        RaiseEvent TagsChanged()

    End Sub

    ' Phase 2 - Manual Address Assignment: double-clicking the Address
    ' cell is the other entry point the task calls for, alongside the
    ' "Assign Address" button - both end up at the same single-tag path
    ' through AssignAddressesSequentially (progressText stays Nothing for
    ' a list of one).
    Private Sub dgvTags_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTags.CellDoubleClick

        If e.RowIndex < 0 Then
            Return
        End If

        If dgvTags.Columns(e.ColumnIndex).Name <> "colTagAddress" Then
            Return
        End If

        Dim tag As Tag = TryCast(dgvTags.Rows(e.RowIndex).Tag, Tag)

        If tag Is Nothing Then
            Return
        End If

        AssignAddressesSequentially(New List(Of Tag) From {tag})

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
