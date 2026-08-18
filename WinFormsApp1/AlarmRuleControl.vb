' Alarm Rules page - lets an operator define a per-tag alarm condition
' (any tag, any Data Block, any PLC) without touching code, the data-driven
' replacement for AlarmService's own hardcoded 10-tag hardcoded rule set.
' This page only ever manages AlarmRuleRepository rows (CRUD, via
' AlarmRuleEditorForm) - it never evaluates a rule itself
' (AlarmRuleEvaluationService does that, continuously, in the background)
' and never raises/clears an alarm directly except the one explicit
' "clear immediately" call on disable/delete below, purely for instant UI
' feedback rather than waiting up to one evaluation cycle.
Public Class AlarmRuleControl

    Private ReadOnly _alarmRuleRepository As AlarmRuleRepository
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository
    Private ReadOnly _alarmService As AlarmService

    Private pnlHeader As Panel
    Private lblPageTitle As Label
    Private lblPageDescription As Label
    Private pnlTop As Panel
    Private dgvRules As DataGridView
    Private btnAddRule As Button
    Private btnEditRule As Button
    Private btnDeleteRule As Button
    Private btnToggleEnabled As Button

    Public Sub New(alarmRuleRepository As AlarmRuleRepository,
                   tagRepository As TagRepository,
                   plcConfigurationRepository As PLCConfigurationRepository,
                   alarmService As AlarmService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))

        _alarmRuleRepository = alarmRuleRepository
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _alarmService = alarmService

        BuildUi()

        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        ApplyLocalizedText()
        RefreshRuleList()

        AddHandler Me.VisibleChanged, AddressOf AlarmRuleControl_VisibleChanged

    End Sub

    Private Sub AlarmRuleControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then
            RefreshRuleList()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        BackColor = Color.FromArgb(214, 230, 250)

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
            .Tag = "AlmRulePageTitle"
        }

        lblPageDescription = New Label() With {
            .Location = New Point(22, 42),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .ForeColor = Color.Gray,
            .Tag = "AlmRulePageDescription"
        }

        pnlHeader.Controls.AddRange({lblPageDescription, lblPageTitle})

        pnlTop = New Panel() With {.Dock = DockStyle.Top, .Height = 48, .BackColor = Color.White}

        btnAddRule = New Button() With {
            .Location = New Point(16, 8),
            .Size = New Size(140, 32),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ActionAdd, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnAddRule.FlatAppearance.BorderSize = 0
        AddHandler btnAddRule.Click, AddressOf BtnAddRule_Click

        btnEditRule = New Button() With {
            .Location = New Point(164, 8),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionEdit, New IconOptions With {.Size = 16}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnEditRule.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnEditRule.Click, AddressOf BtnEditRule_Click

        btnToggleEnabled = New Button() With {
            .Location = New Point(282, 8),
            .Size = New Size(140, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False
        }
        btnToggleEnabled.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnToggleEnabled.Click, AddressOf BtnToggleEnabled_Click

        btnDeleteRule = New Button() With {
            .Location = New Point(430, 8),
            .Size = New Size(110, 32),
            .BackColor = AppColors.Danger,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionDelete, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnDeleteRule.FlatAppearance.BorderSize = 0
        AddHandler btnDeleteRule.Click, AddressOf BtnDeleteRule_Click

        pnlTop.Controls.AddRange({btnAddRule, btnEditRule, btnToggleEnabled, btnDeleteRule})

        dgvRules = New DataGridView() With {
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
        dgvRules.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvRules.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvRules.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvRules.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgvRules.RowTemplate.Height = 32

        Dim colStatus As New DataGridViewImageColumn() With {.Name = "colRuleStatus", .HeaderText = "", .ImageLayout = DataGridViewImageCellLayout.Zoom, .FillWeight = 6}
        dgvRules.Columns.AddRange(
            colStatus,
            New DataGridViewTextBoxColumn() With {.Name = "colRuleTag", .FillWeight = 20},
            New DataGridViewTextBoxColumn() With {.Name = "colRuleDataBlock", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colRulePlc", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.Name = "colRuleCondition", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colRuleSeverity", .FillWeight = 10},
            New DataGridViewTextBoxColumn() With {.Name = "colRuleMessage", .FillWeight = 20})

        AddHandler dgvRules.SelectionChanged, AddressOf DgvRules_SelectionChanged
        AddHandler dgvRules.CellDoubleClick, AddressOf DgvRules_CellDoubleClick

        Controls.Add(dgvRules)
        Controls.Add(pnlTop)
        Controls.Add(pnlHeader)

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        btnAddRule.Text = t.Translate(StringKeys.AlmRuleBtnAdd)
        btnEditRule.Text = t.Translate(StringKeys.AlmRuleBtnEdit)
        btnDeleteRule.Text = t.Translate(StringKeys.AlmRuleBtnDelete)
        btnToggleEnabled.Text = t.Translate(StringKeys.AlmRuleBtnToggle)

        dgvRules.Columns("colRuleTag").HeaderText = t.Translate(StringKeys.AlmRuleColTag)
        dgvRules.Columns("colRuleDataBlock").HeaderText = t.Translate(StringKeys.AlmRuleLblDataBlock)
        dgvRules.Columns("colRulePlc").HeaderText = t.Translate(StringKeys.SnapColPlc)
        dgvRules.Columns("colRuleCondition").HeaderText = t.Translate(StringKeys.AlmRuleColCondition)
        dgvRules.Columns("colRuleSeverity").HeaderText = t.Translate(StringKeys.AlmRuleColSeverity)
        dgvRules.Columns("colRuleMessage").HeaderText = t.Translate(StringKeys.AlmRuleColMessage)

    End Sub

    ' -----------------------------------------------------------------
    ' List
    ' -----------------------------------------------------------------

    Private Sub RefreshRuleList()

        Dim t = LocalizationService.Instance
        Dim rules = _alarmRuleRepository.GetAll()

        dgvRules.SuspendLayout()

        Try

            dgvRules.Rows.Clear()

            If rules.Count = 0 Then
                Dim emptyIndex As Integer = dgvRules.Rows.Add()
                dgvRules.Rows(emptyIndex).Cells("colRuleTag").Value = t.Translate(StringKeys.AlmRuleEmptyMessage)
                dgvRules.Rows(emptyIndex).DefaultCellStyle.ForeColor = Color.Gray
                dgvRules.Rows(emptyIndex).Tag = Nothing
                Return
            End If

            For Each rule As AlarmRule In rules

                Dim rowIndex As Integer = dgvRules.Rows.Add()
                Dim row As DataGridViewRow = dgvRules.Rows(rowIndex)

                row.Tag = rule
                row.Cells("colRuleStatus").Value = CreateStatusDot(If(rule.Enabled, Color.SeaGreen, Color.Gainsboro))
                row.Cells("colRuleTag").Value = rule.TagName
                row.Cells("colRuleDataBlock").Value = rule.Group
                row.Cells("colRulePlc").Value = rule.PLCName
                row.Cells("colRuleCondition").Value = $"{DescribeOperator(rule.Operator)} {rule.ThresholdValue}"
                row.Cells("colRuleSeverity").Value = rule.Severity.ToString()
                row.Cells("colRuleMessage").Value = rule.Message

                If Not rule.Enabled Then
                    row.DefaultCellStyle.ForeColor = Color.Gray
                End If

            Next

        Finally
            dgvRules.ResumeLayout(True)
        End Try

        UpdateSelectionDependentUi()

    End Sub

    Private Function DescribeOperator(op As AlarmComparisonOperator) As String

        Select Case op
            Case AlarmComparisonOperator.Equals : Return "="
            Case AlarmComparisonOperator.NotEquals : Return "≠"
            Case AlarmComparisonOperator.GreaterThan : Return ">"
            Case AlarmComparisonOperator.GreaterThanOrEqual : Return "≥"
            Case AlarmComparisonOperator.LessThan : Return "<"
            Case AlarmComparisonOperator.LessThanOrEqual : Return "≤"
            Case Else : Return "?"
        End Select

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

    Private Function GetSelectedRule() As AlarmRule

        Dim row As DataGridViewRow = dgvRules.CurrentRow
        Return If(row IsNot Nothing, TryCast(row.Tag, AlarmRule), Nothing)

    End Function

    Private Sub DgvRules_SelectionChanged(sender As Object, e As EventArgs)

        UpdateSelectionDependentUi()

    End Sub

    Private Sub UpdateSelectionDependentUi()

        Dim t = LocalizationService.Instance
        Dim selected As AlarmRule = GetSelectedRule()
        Dim hasSelection As Boolean = selected IsNot Nothing

        btnEditRule.Enabled = hasSelection
        btnDeleteRule.Enabled = hasSelection
        btnToggleEnabled.Enabled = hasSelection

        btnToggleEnabled.Text =
            If(hasSelection AndAlso Not selected.Enabled,
               t.Translate(StringKeys.AlmRuleBtnEnable),
               t.Translate(StringKeys.AlmRuleBtnToggle))

    End Sub

    Private Sub DgvRules_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)

        If e.RowIndex < 0 Then Return

        OpenEditor(GetSelectedRule())

    End Sub

    ' -----------------------------------------------------------------
    ' Add / Edit / Delete / Toggle
    ' -----------------------------------------------------------------

    Private Sub BtnAddRule_Click(sender As Object, e As EventArgs)

        OpenEditor(Nothing)

    End Sub

    Private Sub BtnEditRule_Click(sender As Object, e As EventArgs)

        OpenEditor(GetSelectedRule())

    End Sub

    ' The single chokepoint both the Add/Edit buttons and the grid's own
    ' CellDoubleClick funnel through - the role gate lives here once instead
    ' of being duplicated at every call site.
    Private Sub OpenEditor(existingRule As AlarmRule)

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        Using editor As New AlarmRuleEditorForm(_tagRepository, _plcConfigurationRepository)

            If existingRule IsNot Nothing Then
                editor.LoadRule(existingRule)
            End If

            If editor.ShowDialog(Me) = DialogResult.OK AndAlso editor.ResultRule IsNot Nothing Then

                If existingRule IsNot Nothing Then
                    _alarmRuleRepository.Update(editor.ResultRule)
                Else
                    _alarmRuleRepository.Add(editor.ResultRule)
                End If

                RefreshRuleList()

            End If

        End Using

    End Sub

    Private Sub BtnToggleEnabled_Click(sender As Object, e As EventArgs)

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        Dim rule As AlarmRule = GetSelectedRule()
        If rule Is Nothing Then Return

        rule.Enabled = Not rule.Enabled
        _alarmRuleRepository.Update(rule)

        If Not rule.Enabled Then
            _alarmService.ClearRuleAlarmById(rule.Id)
        End If

        RefreshRuleList()

    End Sub

    Private Sub BtnDeleteRule_Click(sender As Object, e As EventArgs)

        If Not SessionService.Instance.RequireRole(UserRole.Engineer, ParentForm) Then
            Return
        End If

        Dim rule As AlarmRule = GetSelectedRule()
        If rule Is Nothing Then Return

        Dim t = LocalizationService.Instance

        Dim confirm = MessageBox.Show(
            String.Format(t.Translate(StringKeys.AlmRuleMsgConfirmDeleteFormat), rule.TagName),
            t.Translate(StringKeys.AlmRuleMsgConfirmDeleteTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        _alarmRuleRepository.Remove(rule.Id)
        _alarmService.ClearRuleAlarmById(rule.Id)

        RefreshRuleList()

    End Sub

End Class
