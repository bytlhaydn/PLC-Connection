Imports System.IO

' Snapshots page - the first UI ever wired to PlcSnapshotService/
' SnapshotRestoreService/ValueComparisonService (Sprint 27.3/27.4/27.5),
' which existed fully built and fully unused until now (no page ever
' referenced them - confirmed by searching the whole solution before this
' page was added). Capture: reads every enabled tag for the selected PLC
' via PlcSnapshotService (itself backed by BatchReadService) and saves it
' as a named JSON file under the app's Snapshots folder. Compare: re-reads
' those same tags live via ValueComparisonService and shows a per-tag
' Match/Different/Failed table - the comparison table the user specifically
' asked for. Restore: writes a snapshot's values back to the PLC via
' SnapshotRestoreService (itself backed by BatchWriteService/WriteEngine) -
' the one destructive action here, always behind a confirmation dialog.
'
' Every control is built in code (BuildUi(), called from the constructor) -
' same approach PLCMonitorControl/Form1's own SetupResponsiveMenu already
' use, since this page has no visual-designer authoring session behind it.
Public Class SnapshotControl

    Private ReadOnly _plcSnapshotService As PlcSnapshotService
    Private ReadOnly _snapshotRestoreService As SnapshotRestoreService
    Private ReadOnly _valueComparisonService As ValueComparisonService
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Private _selectedSnapshot As PlcSnapshot

    ' Root containers
    Private pnlHeader As Panel
    Private lblPageTitle As Label
    Private lblPageDescription As Label
    Private pnlTop As Panel
    Private pnlSnapshots As Panel
    Private pnlComparison As Panel

    ' Capture controls
    Private lblPlc As Label
    Private cmbPlc As ComboBox
    Private lblName As Label
    Private txtSnapshotName As TextBox
    Private lblDescription As Label
    Private txtSnapshotDescription As TextBox
    Private btnCapture As Button

    ' Snapshot list
    Private dgvSnapshots As DataGridView
    Private btnRefreshSnapshots As Button
    Private btnDeleteSnapshot As Button

    ' Comparison
    Private lblSelectionInfo As Label
    Private btnCompare As Button
    Private btnRestore As Button
    Private dgvComparison As DataGridView
    Private lblSummary As Label

    Public Sub New(plcSnapshotService As PlcSnapshotService,
                   snapshotRestoreService As SnapshotRestoreService,
                   valueComparisonService As ValueComparisonService,
                   plcConfigurationRepository As PLCConfigurationRepository)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))

        _plcSnapshotService = plcSnapshotService
        _snapshotRestoreService = snapshotRestoreService
        _valueComparisonService = valueComparisonService
        _plcConfigurationRepository = plcConfigurationRepository

        BuildUi()

        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        ApplyLocalizedText()
        PopulatePlcComboBox()
        RefreshSnapshotList()

        AddHandler Me.VisibleChanged, AddressOf SnapshotControl_VisibleChanged

    End Sub

    ' Never disposed, only docked/undocked (same pattern every other page in
    ' this app already follows) - the snapshot list is cheap to reload and
    ' could have changed on disk while this page wasn't visible (a snapshot
    ' captured, then this page revisited).
    Private Sub SnapshotControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then
            RefreshSnapshotList()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    ' Add order matters for DockStyle layout: the Fill panel is added
    ' first (so it settles last and claims whatever remains), then the
    ' Left panel (claims its slice from what's left below the eventual Top
    ' panel), then the Top panel last (claims the full-width strip at the
    ' very top before anything else's claim narrows it) - the same
    ' reverse-of-add-order rule Form1.Designer.vb's own pnlContent/pnlMenu
    ' stacking already relies on.
    Private Sub BuildUi()

        BackColor = Color.FromArgb(214, 230, 250)

        BuildHeaderPanel()
        BuildComparisonPanel()
        BuildSnapshotsPanel()
        BuildTopPanel()

        Controls.Add(pnlComparison)
        Controls.Add(pnlSnapshots)
        Controls.Add(pnlTop)
        Controls.Add(pnlHeader)

    End Sub

    Private Sub BuildHeaderPanel()

        pnlHeader = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = Color.FromArgb(214, 230, 250)
        }

        lblPageTitle = New Label() With {
            .Location = New Point(20, 8),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.DimGray,
            .Tag = "SnapPageTitle"
        }

        lblPageDescription = New Label() With {
            .Location = New Point(22, 42),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .ForeColor = Color.Gray,
            .Tag = "SnapPageDescription"
        }

        pnlHeader.Controls.AddRange({lblPageDescription, lblPageTitle})

    End Sub

    Private Sub BuildTopPanel()

        pnlTop = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 96,
            .Padding = New Padding(16, 12, 16, 12),
            .BackColor = Color.FromArgb(245, 246, 248)
        }

        lblPlc = New Label() With {.Location = New Point(16, 16), .Size = New Size(40, 23), .TextAlign = ContentAlignment.MiddleLeft}
        cmbPlc = New ComboBox() With {.Location = New Point(60, 13), .Size = New Size(220, 23), .DropDownStyle = ComboBoxStyle.DropDownList}

        lblName = New Label() With {.Location = New Point(300, 16), .Size = New Size(110, 23), .TextAlign = ContentAlignment.MiddleLeft}
        txtSnapshotName = New TextBox() With {.Location = New Point(410, 13), .Size = New Size(220, 23)}

        lblDescription = New Label() With {.Location = New Point(650, 16), .Size = New Size(90, 23), .TextAlign = ContentAlignment.MiddleLeft}
        txtSnapshotDescription = New TextBox() With {.Location = New Point(740, 13), .Size = New Size(220, 23)}

        btnCapture = New Button() With {
            .Location = New Point(16, 50),
            .Size = New Size(180, 32),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ActionSave, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnCapture.FlatAppearance.BorderSize = 0
        AddHandler btnCapture.Click, AddressOf BtnCapture_Click

        pnlTop.Controls.AddRange({lblPlc, cmbPlc, lblName, txtSnapshotName, lblDescription, txtSnapshotDescription, btnCapture})

    End Sub

    Private Sub BuildSnapshotsPanel()

        pnlSnapshots = New Panel() With {
            .Dock = DockStyle.Left,
            .Width = 380,
            .Padding = New Padding(16, 12, 8, 12)
        }

        dgvSnapshots = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .GridColor = Color.FromArgb(232, 232, 232)
        }
        dgvSnapshots.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvSnapshots.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvSnapshots.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvSnapshots.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgvSnapshots.RowTemplate.Height = 32

        dgvSnapshots.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colSnapName", .FillWeight = 38})
        dgvSnapshots.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colSnapCreated", .FillWeight = 30})
        dgvSnapshots.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colSnapPlc", .FillWeight = 20})
        dgvSnapshots.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colSnapCount", .FillWeight = 12})

        AddHandler dgvSnapshots.SelectionChanged, AddressOf DgvSnapshots_SelectionChanged

        Dim buttonRow As New Panel() With {.Dock = DockStyle.Bottom, .Height = 36}

        btnRefreshSnapshots = New Button() With {
            .Location = New Point(0, 2),
            .Size = New Size(90, 30),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ActionRefresh, New IconOptions With {.Size = 14}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(6, 0, 0, 0)
        }
        btnRefreshSnapshots.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnRefreshSnapshots.Click, Sub() RefreshSnapshotList()

        btnDeleteSnapshot = New Button() With {
            .Location = New Point(96, 2),
            .Size = New Size(90, 30),
            .BackColor = AppColors.Danger,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionDelete, New IconOptions With {.Size = 14, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(6, 0, 0, 0)
        }
        btnDeleteSnapshot.FlatAppearance.BorderSize = 0
        AddHandler btnDeleteSnapshot.Click, AddressOf BtnDeleteSnapshot_Click

        buttonRow.Controls.AddRange({btnRefreshSnapshots, btnDeleteSnapshot})

        pnlSnapshots.Controls.Add(dgvSnapshots)
        pnlSnapshots.Controls.Add(buttonRow)

    End Sub

    Private Sub BuildComparisonPanel()

        pnlComparison = New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(8, 12, 16, 12)
        }

        lblSelectionInfo = New Label() With {.Dock = DockStyle.Top, .Height = 24, .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)}

        Dim actionRow As New Panel() With {.Dock = DockStyle.Top, .Height = 40}

        btnCompare = New Button() With {
            .Location = New Point(0, 4),
            .Size = New Size(160, 32),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionSearch, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnCompare.FlatAppearance.BorderSize = 0
        AddHandler btnCompare.Click, AddressOf BtnCompare_Click

        btnRestore = New Button() With {
            .Location = New Point(168, 4),
            .Size = New Size(160, 32),
            .BackColor = AppColors.Danger,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionImport, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnRestore.FlatAppearance.BorderSize = 0
        AddHandler btnRestore.Click, AddressOf BtnRestore_Click

        actionRow.Controls.AddRange({btnCompare, btnRestore})

        lblSummary = New Label() With {.Dock = DockStyle.Bottom, .Height = 28, .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleLeft}

        dgvComparison = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .GridColor = Color.FromArgb(232, 232, 232)
        }
        dgvComparison.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvComparison.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvComparison.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvComparison.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgvComparison.RowTemplate.Height = 32

        Dim colStatus As New DataGridViewImageColumn() With {.Name = "colCmpStatus", .HeaderText = "", .ImageLayout = DataGridViewImageCellLayout.Zoom, .FillWeight = 6}
        dgvComparison.Columns.AddRange(
            colStatus,
            New DataGridViewTextBoxColumn() With {.Name = "colCmpTagName", .FillWeight = 22},
            New DataGridViewTextBoxColumn() With {.Name = "colCmpAddress", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colCmpDataType", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.Name = "colCmpSnapshotValue", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colCmpCurrentValue", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colCmpDifference", .FillWeight = 20})

        pnlComparison.Controls.Add(dgvComparison)
        pnlComparison.Controls.Add(lblSummary)
        pnlComparison.Controls.Add(actionRow)
        pnlComparison.Controls.Add(lblSelectionInfo)

    End Sub

    ' -----------------------------------------------------------------
    ' Localization
    ' -----------------------------------------------------------------

    ' Called once at construction; LoadPage (Form1's single page-switch
    ' chokepoint) also calls LocalizationService.ApplyLanguageToControl on
    ' every page the moment it's actually docked, so a language switch made
    ' while this page wasn't visible still catches up correctly the next
    ' time it is - this initial call just avoids a flash of blank/default
    ' text the very first time this page is built.
    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        lblPlc.Text = t.Translate(StringKeys.SnapLblPlc)
        lblName.Text = t.Translate(StringKeys.SnapLblName)
        lblDescription.Text = t.Translate(StringKeys.SnapLblDescription)
        btnCapture.Text = t.Translate(StringKeys.SnapBtnCapture)
        btnRefreshSnapshots.Text = t.Translate(StringKeys.SnapBtnRefresh)
        btnDeleteSnapshot.Text = t.Translate(StringKeys.SnapBtnDelete)
        btnCompare.Text = t.Translate(StringKeys.SnapBtnCompare)
        btnRestore.Text = t.Translate(StringKeys.SnapBtnRestore)

        dgvSnapshots.Columns("colSnapName").HeaderText = t.Translate(StringKeys.SnapColName)
        dgvSnapshots.Columns("colSnapCreated").HeaderText = t.Translate(StringKeys.SnapColCreatedAt)
        dgvSnapshots.Columns("colSnapPlc").HeaderText = t.Translate(StringKeys.SnapColPlc)
        dgvSnapshots.Columns("colSnapCount").HeaderText = t.Translate(StringKeys.SnapColTagCount)

        dgvComparison.Columns("colCmpTagName").HeaderText = t.Translate(StringKeys.SnapCompareColTagName)
        dgvComparison.Columns("colCmpAddress").HeaderText = t.Translate(StringKeys.SnapCompareColAddress)
        dgvComparison.Columns("colCmpDataType").HeaderText = t.Translate(StringKeys.SnapCompareColDataType)
        dgvComparison.Columns("colCmpSnapshotValue").HeaderText = t.Translate(StringKeys.SnapCompareColSnapshotValue)
        dgvComparison.Columns("colCmpCurrentValue").HeaderText = t.Translate(StringKeys.SnapCompareColCurrentValue)
        dgvComparison.Columns("colCmpDifference").HeaderText = t.Translate(StringKeys.SnapCompareColDifference)

        UpdateSelectionDependentUi()

    End Sub

    ' -----------------------------------------------------------------
    ' PLC picker
    ' -----------------------------------------------------------------

    Private Sub PopulatePlcComboBox()

        Dim plcs = _plcConfigurationRepository.GetAll()

        cmbPlc.DataSource = plcs.ToList()
        cmbPlc.DisplayMember = NameOf(PLCConfiguration.Name)
        cmbPlc.ValueMember = NameOf(PLCConfiguration.Id)

    End Sub

    ' -----------------------------------------------------------------
    ' Capture
    ' -----------------------------------------------------------------

    Private Async Sub BtnCapture_Click(sender As Object, e As EventArgs)

        Dim t = LocalizationService.Instance

        If String.IsNullOrWhiteSpace(txtSnapshotName.Text) Then
            MessageBox.Show(t.Translate(StringKeys.SnapMsgNameRequired))
            Return
        End If

        Dim selectedPlc As PLCConfiguration = TryCast(cmbPlc.SelectedItem, PLCConfiguration)

        If selectedPlc Is Nothing Then
            MessageBox.Show(t.Translate(StringKeys.SnapMsgNoPlcSelected))
            Return
        End If

        btnCapture.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Capturing snapshot...")

        Try

            Dim snapshot As PlcSnapshot = Await _plcSnapshotService.CreateSnapshotAsync(
                txtSnapshotName.Text.Trim(),
                txtSnapshotDescription.Text.Trim(),
                selectedTags:=Nothing,
                readAllEnabledTags:=True,
                plcId:=selectedPlc.Id,
                plcName:=selectedPlc.Name)

            MessageBox.Show(String.Format(t.Translate(StringKeys.SnapMsgCaptureSuccessFormat), snapshot.Name, snapshot.SuccessfulCount, snapshot.TotalTagCount))

            txtSnapshotName.Clear()
            txtSnapshotDescription.Clear()

            RefreshSnapshotList()

        Catch ex As Exception

            MessageBox.Show(String.Format(t.Translate(StringKeys.SnapMsgCaptureFailedFormat), ex.Message))

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnCapture.Enabled = True

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Snapshot list
    ' -----------------------------------------------------------------

    Private Sub RefreshSnapshotList()

        Dim t = LocalizationService.Instance
        Dim snapshots = _plcSnapshotService.GetAllSnapshots()

        dgvSnapshots.SuspendLayout()

        Try

            dgvSnapshots.Rows.Clear()

            If snapshots.Count = 0 Then
                Dim emptyIndex As Integer = dgvSnapshots.Rows.Add()
                dgvSnapshots.Rows(emptyIndex).Cells("colSnapName").Value = t.Translate(StringKeys.SnapGridEmptyMessage)
                dgvSnapshots.Rows(emptyIndex).DefaultCellStyle.ForeColor = Color.Gray
                dgvSnapshots.Rows(emptyIndex).Tag = Nothing
                Return
            End If

            For Each snap As PlcSnapshot In snapshots

                Dim rowIndex As Integer = dgvSnapshots.Rows.Add()
                Dim row As DataGridViewRow = dgvSnapshots.Rows(rowIndex)

                row.Tag = snap
                row.Cells("colSnapName").Value = snap.Name
                row.Cells("colSnapCreated").Value = snap.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                row.Cells("colSnapPlc").Value = snap.PlcName
                row.Cells("colSnapCount").Value = $"{snap.SuccessfulCount}/{snap.TotalTagCount}"

            Next

        Finally
            dgvSnapshots.ResumeLayout(True)
        End Try

        ' The previously selected snapshot (by SnapshotId, not row index -
        ' rows were just fully rebuilt) may or may not still exist on disk;
        ' either way _selectedSnapshot itself is only ever set from a real
        ' selection, never invented here.
        If _selectedSnapshot IsNot Nothing AndAlso Not snapshots.Any(Function(s) s.SnapshotId = _selectedSnapshot.SnapshotId) Then
            _selectedSnapshot = Nothing
        End If

        ' Root-cause fix, confirmed against a real report: when the grid
        ' goes from empty to populated, WinForms auto-selects row 0 and
        ' fires SelectionChanged the instant the very first Rows.Add()
        ' call above returns - which is BEFORE that same row's own
        ' "row.Tag = snap" line on the next statement ever runs.
        ' DgvSnapshots_SelectionChanged reads row.Tag in that instant, so
        ' it captures Nothing and sets _selectedSnapshot = Nothing, even
        ' though the row ends up fully populated and visibly highlighted
        ' a moment later - Compare/Restore then stay disabled (Enabled =
        ' False) while still LOOKING clickable, since their FlatStyle
        ' BackColor doesn't grey out on its own. Re-synced here, once
        ' every row (and its Tag) is actually finished being built, from
        ' whatever the grid's own CurrentRow genuinely is right now.
        If _selectedSnapshot Is Nothing AndAlso dgvSnapshots.CurrentRow IsNot Nothing Then
            _selectedSnapshot = TryCast(dgvSnapshots.CurrentRow.Tag, PlcSnapshot)
        End If

        UpdateSelectionDependentUi()

    End Sub

    Private Sub DgvSnapshots_SelectionChanged(sender As Object, e As EventArgs)

        Dim row As DataGridViewRow = dgvSnapshots.CurrentRow

        _selectedSnapshot = If(row IsNot Nothing, TryCast(row.Tag, PlcSnapshot), Nothing)

        UpdateSelectionDependentUi()

    End Sub

    Private Sub UpdateSelectionDependentUi()

        Dim t = LocalizationService.Instance
        Dim hasSelection As Boolean = _selectedSnapshot IsNot Nothing

        btnDeleteSnapshot.Enabled = hasSelection
        btnCompare.Enabled = hasSelection
        btnRestore.Enabled = hasSelection

        lblSelectionInfo.Text =
            If(hasSelection,
               $"{_selectedSnapshot.Name} - {_selectedSnapshot.PlcName} - {_selectedSnapshot.CreatedAt:yyyy-MM-dd HH:mm} ({_selectedSnapshot.TotalTagCount} tags)",
               t.Translate(StringKeys.SnapNoSnapshotSelected))

    End Sub

    Private Sub BtnDeleteSnapshot_Click(sender As Object, e As EventArgs)

        If _selectedSnapshot Is Nothing Then Return

        Dim t = LocalizationService.Instance

        Dim confirm = MessageBox.Show(
            String.Format(t.Translate(StringKeys.SnapMsgConfirmDeleteFormat), _selectedSnapshot.Name),
            t.Translate(StringKeys.SnapMsgConfirmDeleteTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Try

            If Not String.IsNullOrWhiteSpace(_selectedSnapshot.FilePath) AndAlso File.Exists(_selectedSnapshot.FilePath) Then
                File.Delete(_selectedSnapshot.FilePath)
            End If

            LoggingService.Instance.LogInfo($"Snapshot '{_selectedSnapshot.Name}' deleted.", "SnapshotControl")

            _selectedSnapshot = Nothing
            dgvComparison.Rows.Clear()
            lblSummary.Text = String.Empty

            MessageBox.Show(t.Translate(StringKeys.SnapMsgDeleted))

            RefreshSnapshotList()

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "SnapshotControl")
            MessageBox.Show(ex.Message)

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Compare
    ' -----------------------------------------------------------------

    Private Async Sub BtnCompare_Click(sender As Object, e As EventArgs)

        If _selectedSnapshot Is Nothing Then Return

        Dim t = LocalizationService.Instance

        btnCompare.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Comparing with live values...")

        Try

            Dim options As New ValueComparisonOptions With {
                .Snapshot = _selectedSnapshot,
                .CompareAllTags = True
            }

            Dim result As ValueComparisonResult = Await _valueComparisonService.ExecuteComparisonAsync(options)

            If result.ErrorMessage IsNot Nothing Then
                MessageBox.Show(String.Format(t.Translate(StringKeys.SnapMsgCompareFailedFormat), result.ErrorMessage))
                Return
            End If

            RenderComparisonResult(result)

        Catch ex As Exception

            MessageBox.Show(String.Format(t.Translate(StringKeys.SnapMsgCompareFailedFormat), ex.Message))

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnCompare.Enabled = _selectedSnapshot IsNot Nothing

        End Try

    End Sub

    Private Sub RenderComparisonResult(result As ValueComparisonResult)

        Dim t = LocalizationService.Instance

        dgvComparison.SuspendLayout()

        Try

            dgvComparison.Rows.Clear()

            If result.ItemResults.Count = 0 Then
                Dim emptyIndex As Integer = dgvComparison.Rows.Add()
                dgvComparison.Rows(emptyIndex).Cells("colCmpTagName").Value = t.Translate(StringKeys.SnapCompareEmptyMessage)
                dgvComparison.Rows(emptyIndex).DefaultCellStyle.ForeColor = Color.Gray
                Return
            End If

            For Each item As ValueComparisonItemResult In result.ItemResults

                Dim rowIndex As Integer = dgvComparison.Rows.Add()
                Dim row As DataGridViewRow = dgvComparison.Rows(rowIndex)

                Dim dotColor As Color = Color.Gainsboro
                Select Case item.Status
                    Case "Match"
                        dotColor = Color.SeaGreen
                    Case "Different"
                        dotColor = Color.Firebrick
                    Case Else
                        dotColor = Color.Orange
                End Select

                row.Cells("colCmpStatus").Value = CreateStatusDot(dotColor)
                row.Cells("colCmpTagName").Value = item.TagName
                row.Cells("colCmpAddress").Value = item.Address
                row.Cells("colCmpDataType").Value = item.DataType
                row.Cells("colCmpSnapshotValue").Value = FormatComparisonValue(item.SnapshotValue)
                row.Cells("colCmpCurrentValue").Value = FormatComparisonValue(item.CurrentValue)
                row.Cells("colCmpDifference").Value = item.DifferenceText

                If item.Status = "Different" Then
                    row.DefaultCellStyle.ForeColor = Color.Firebrick
                ElseIf item.Status = "ReadFailed" OrElse item.Status = "MissingTag" Then
                    row.DefaultCellStyle.ForeColor = Color.DarkOrange
                End If

            Next

        Finally
            dgvComparison.ResumeLayout(True)
        End Try

        lblSummary.Text = String.Format(t.Translate(StringKeys.SnapSummaryFormat), result.MatchCount, result.DifferentCount, result.FailedCount)

    End Sub

    Private Function FormatComparisonValue(value As Object) As String

        If value Is Nothing Then Return "-"

        Dim enumerableValue As System.Collections.IEnumerable = TryCast(value, System.Collections.IEnumerable)

        If enumerableValue IsNot Nothing AndAlso Not TypeOf value Is String Then

            Dim items As New List(Of String)

            For Each element As Object In enumerableValue
                items.Add(If(TypeOf element Is Boolean, If(CBool(element), "1", "0"), element.ToString()))
            Next

            Return String.Join(",", items)

        End If

        If TypeOf value Is Boolean Then
            Return If(CBool(value), "ON", "OFF")
        End If

        Return value.ToString()

    End Function

    Private Function CreateStatusDot(color As Color) As Bitmap

        Dim bmp As New Bitmap(16, 16)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using brush As New SolidBrush(color)
                g.FillEllipse(brush, 2, 2, 12, 12)
            End Using
        End Using

        Return bmp

    End Function

    ' -----------------------------------------------------------------
    ' Restore
    ' -----------------------------------------------------------------

    Private Async Sub BtnRestore_Click(sender As Object, e As EventArgs)

        If _selectedSnapshot Is Nothing Then Return

        Dim t = LocalizationService.Instance

        Dim confirm = MessageBox.Show(
            String.Format(t.Translate(StringKeys.SnapMsgConfirmRestoreFormat), _selectedSnapshot.TotalTagCount, _selectedSnapshot.Name),
            t.Translate(StringKeys.SnapMsgConfirmRestoreTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        btnRestore.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Restoring snapshot to PLC...")

        Try

            Dim options As New SnapshotRestoreOptions With {
                .Snapshot = _selectedSnapshot,
                .RestoreAllTags = True
            }

            Dim result As SnapshotRestoreResult = Await _snapshotRestoreService.ExecuteRestoreAsync(options)

            If result.ErrorMessage IsNot Nothing Then
                MessageBox.Show(result.ErrorMessage)
                Return
            End If

            MessageBox.Show(String.Format(t.Translate(StringKeys.SnapMsgRestoreResultFormat), result.SuccessfulCount, result.TotalRequestedCount))

            ' Values on the PLC just changed - re-compare so the grid
            ' reflects reality instead of the pre-restore snapshot.
            btnCompare.PerformClick()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnRestore.Enabled = _selectedSnapshot IsNot Nothing

        End Try

    End Sub

End Class
