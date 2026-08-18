Imports System.Linq

' Add/Edit dialog for a single AlarmRule - same two-mode shape
' TagEditorForm/PLCEditorForm already use (Add mode is the constructor's
' default state; LoadRule(existingRule) switches into Edit mode). The
' PLC -> Data Block -> Tag cascade below is the actual answer to "different
' alarms per Data Block": with 1368+ tags possible on a single PLC, a flat
' tag picker would be unusable, so the Data Block combo narrows it first,
' exactly like PLCMonitorControl's own cmbDataBlock already does for
' reading/writing.
Public Class AlarmRuleEditorForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultRule As AlarmRule

    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    ' Nothing = Add mode. Set by LoadRule() to switch into Edit mode.
    Private _editingId As Guid?

    ' Guards the cascade handlers while LoadRule() is programmatically
    ' driving all four selections in sequence, so each intermediate
    ' selection's own cascade still runs (DataBlock/Tag/Operator options
    ' must repopulate exactly like a real user selection would trigger),
    ' but Save-relevant validation isn't attempted against a still-partial
    ' selection mid-sequence.
    Private _loadingRule As Boolean = False

    Private lblPlc As Label
    Private cmbPlc As ComboBox
    Private lblDataBlock As Label
    Private cmbDataBlock As ComboBox
    Private lblTag As Label
    Private cmbTag As ComboBox
    Private lblOperator As Label
    Private cmbOperator As ComboBox
    Private lblThreshold As Label
    Private txtThreshold As TextBox
    Private lblSeverity As Label
    Private cmbSeverity As ComboBox
    Private lblMessage As Label
    Private txtMessage As TextBox
    Private chkEnabled As CheckBox
    Private btnSave As Button
    Private btnCancel As Button
    Private lblValidation As Label

    Public Sub New(tagRepository As TagRepository, plcConfigurationRepository As PLCConfigurationRepository)

        InitializeComponent()

        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository

        BuildUi()
        ApplyLocalizedText()
        PopulatePlcComboBox()

    End Sub

    Public Sub LoadRule(rule As AlarmRule)

        _editingId = rule.Id
        Text = LocalizationService.Instance.Translate(StringKeys.AlmRuleEditTitle)

        _loadingRule = True

        Try

            SelectComboValue(cmbPlc, rule.PLCId)
            PopulateDataBlockComboBox()
            SelectComboText(cmbDataBlock, rule.Group)
            PopulateTagComboBox()
            SelectComboValue(cmbTag, rule.TagId)
            UpdateOperatorOptionsForSelectedTag()

            For Each item As OperatorOption In cmbOperator.Items
                If item.Value = rule.Operator Then
                    cmbOperator.SelectedItem = item
                    Exit For
                End If
            Next

            txtThreshold.Text = rule.ThresholdValue
            cmbSeverity.SelectedItem = rule.Severity
            txtMessage.Text = rule.Message
            chkEnabled.Checked = rule.Enabled

        Finally
            _loadingRule = False
        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        Dim y As Integer = 16
        Const rowHeight As Integer = 34
        Const labelWidth As Integer = 110
        Const controlX As Integer = 130
        Const controlWidth As Integer = 320

        lblPlc = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbPlc = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        AddHandler cmbPlc.SelectedIndexChanged, AddressOf CmbPlc_SelectedIndexChanged
        y += rowHeight

        lblDataBlock = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbDataBlock = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        AddHandler cmbDataBlock.SelectedIndexChanged, AddressOf CmbDataBlock_SelectedIndexChanged
        y += rowHeight

        lblTag = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbTag = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        AddHandler cmbTag.SelectedIndexChanged, AddressOf CmbTag_SelectedIndexChanged
        y += rowHeight

        lblOperator = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbOperator = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(150, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        y += rowHeight

        lblThreshold = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtThreshold = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23)}
        y += rowHeight

        lblSeverity = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbSeverity = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(150, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbSeverity.Items.AddRange(New Object() {AlarmSeverity.Info, AlarmSeverity.Warning, AlarmSeverity.Error})
        cmbSeverity.SelectedItem = AlarmSeverity.Warning
        y += rowHeight

        lblMessage = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtMessage = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23)}
        y += rowHeight

        chkEnabled = New CheckBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .Checked = True}
        y += rowHeight + 8

        lblValidation = New Label() With {.Location = New Point(16, y), .Size = New Size(440, 40), .ForeColor = Color.Firebrick}
        y += 44

        btnSave = New Button() With {
            .Location = New Point(controlX, y),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(37, 99, 235),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnSave.FlatAppearance.BorderSize = 0
        AddHandler btnSave.Click, AddressOf BtnSave_Click

        btnCancel = New Button() With {
            .Location = New Point(controlX + 116, y),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        ClientSize = New Size(480, y + 48)

        Controls.AddRange({lblPlc, cmbPlc, lblDataBlock, cmbDataBlock, lblTag, cmbTag,
                            lblOperator, cmbOperator, lblThreshold, txtThreshold,
                            lblSeverity, cmbSeverity, lblMessage, txtMessage,
                            chkEnabled, lblValidation, btnSave, btnCancel})

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        Text = LocalizationService.Instance.Translate(StringKeys.AlmRuleAddTitle)
        lblPlc.Text = t.Translate(StringKeys.SnapLblPlc)
        lblDataBlock.Text = t.Translate(StringKeys.AlmRuleLblDataBlock)
        lblTag.Text = t.Translate(StringKeys.AlmRuleLblTag)
        lblOperator.Text = t.Translate(StringKeys.AlmRuleLblOperator)
        lblThreshold.Text = t.Translate(StringKeys.AlmRuleLblThreshold)
        lblSeverity.Text = t.Translate(StringKeys.AlmRuleLblSeverity)
        lblMessage.Text = t.Translate(StringKeys.AlmRuleLblMessage)
        chkEnabled.Text = t.Translate(StringKeys.AlmRuleLblEnabled)
        btnSave.Text = t.Translate(StringKeys.AlmRuleBtnSave)
        btnCancel.Text = t.Translate(StringKeys.BtnCancel)

    End Sub

    ' -----------------------------------------------------------------
    ' Cascade: PLC -> Data Block -> Tag -> Operator options
    ' -----------------------------------------------------------------

    Private Sub PopulatePlcComboBox()

        Dim plcs = _plcConfigurationRepository.GetAll()

        cmbPlc.DataSource = plcs.ToList()
        cmbPlc.DisplayMember = NameOf(PLCConfiguration.Name)
        cmbPlc.ValueMember = NameOf(PLCConfiguration.Id)

    End Sub

    Private Sub CmbPlc_SelectedIndexChanged(sender As Object, e As EventArgs)

        PopulateDataBlockComboBox()

    End Sub

    Private Sub PopulateDataBlockComboBox()

        cmbDataBlock.Items.Clear()

        Dim selectedPlc As PLCConfiguration = TryCast(cmbPlc.SelectedItem, PLCConfiguration)

        If selectedPlc Is Nothing Then
            PopulateTagComboBox()
            Return
        End If

        Dim groups = _tagRepository.GetTagsForPLC(selectedPlc.Id).
            Where(Function(tg) tg.Enabled AndAlso Not String.IsNullOrWhiteSpace(tg.Address) AndAlso Not String.IsNullOrWhiteSpace(tg.Group)).
            Select(Function(tg) tg.Group).
            Distinct().
            OrderBy(Function(g) g, StringComparer.OrdinalIgnoreCase).
            ToList()

        cmbDataBlock.Items.AddRange(groups.ToArray())

        If cmbDataBlock.Items.Count > 0 Then
            cmbDataBlock.SelectedIndex = 0
        Else
            PopulateTagComboBox()
        End If

    End Sub

    Private Sub CmbDataBlock_SelectedIndexChanged(sender As Object, e As EventArgs)

        PopulateTagComboBox()

    End Sub

    Private Sub PopulateTagComboBox()

        cmbTag.Items.Clear()

        Dim selectedPlc As PLCConfiguration = TryCast(cmbPlc.SelectedItem, PLCConfiguration)
        Dim selectedGroup As String = TryCast(cmbDataBlock.SelectedItem, String)

        If selectedPlc Is Nothing OrElse selectedGroup Is Nothing Then
            UpdateOperatorOptionsForSelectedTag()
            Return
        End If

        Dim tags = _tagRepository.GetTagsForPLC(selectedPlc.Id).
            Where(Function(tg) tg.Enabled AndAlso Not String.IsNullOrWhiteSpace(tg.Address) AndAlso
                                String.Equals(tg.Group, selectedGroup, StringComparison.OrdinalIgnoreCase)).
            OrderBy(Function(tg) tg.Name, StringComparer.OrdinalIgnoreCase).
            ToList()

        cmbTag.DataSource = tags
        cmbTag.DisplayMember = NameOf(Tag.Name)
        cmbTag.ValueMember = NameOf(Tag.Id)

        UpdateOperatorOptionsForSelectedTag()

    End Sub

    Private Sub CmbTag_SelectedIndexChanged(sender As Object, e As EventArgs)

        UpdateOperatorOptionsForSelectedTag()

    End Sub

    ' Bool/String tags only ever make sense with Equals/NotEquals -
    ' AlarmService.EvaluateRuleCondition's own Case Else already fails
    ' safe for a mismatched operator, but not offering it here in the
    ' first place is the actual fix, not just a safety net.
    Private Sub UpdateOperatorOptionsForSelectedTag()

        Dim t = LocalizationService.Instance
        Dim selectedTag As Tag = TryCast(cmbTag.SelectedItem, Tag)

        Dim isNumeric As Boolean = False

        If selectedTag IsNot Nothing Then

            Dim normalized As String = If(selectedTag.DataType, "").Trim().ToUpperInvariant()

            isNumeric = normalized = "BYTE" OrElse normalized = "WORD" OrElse normalized = "INT" OrElse
                        normalized = "DWORD" OrElse normalized = "DINT" OrElse normalized = "TIME" OrElse
                        normalized = "REAL"

        End If

        Dim previouslySelected As OperatorOption = TryCast(cmbOperator.SelectedItem, OperatorOption)

        cmbOperator.Items.Clear()
        cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.Equals, .Text = t.Translate(StringKeys.AlmRuleOpEquals)})
        cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.NotEquals, .Text = t.Translate(StringKeys.AlmRuleOpNotEquals)})

        If isNumeric Then
            cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.GreaterThan, .Text = t.Translate(StringKeys.AlmRuleOpGreaterThan)})
            cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.GreaterThanOrEqual, .Text = t.Translate(StringKeys.AlmRuleOpGreaterThanOrEqual)})
            cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.LessThan, .Text = t.Translate(StringKeys.AlmRuleOpLessThan)})
            cmbOperator.Items.Add(New OperatorOption With {.Value = AlarmComparisonOperator.LessThanOrEqual, .Text = t.Translate(StringKeys.AlmRuleOpLessThanOrEqual)})
        End If

        If previouslySelected IsNot Nothing Then

            For Each item As OperatorOption In cmbOperator.Items
                If item.Value = previouslySelected.Value Then
                    cmbOperator.SelectedItem = item
                    Return
                End If
            Next

        End If

        If cmbOperator.Items.Count > 0 Then
            cmbOperator.SelectedIndex = 0
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Save / Cancel
    ' -----------------------------------------------------------------

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)

        Dim t = LocalizationService.Instance

        Dim selectedPlc As PLCConfiguration = TryCast(cmbPlc.SelectedItem, PLCConfiguration)
        Dim selectedTag As Tag = TryCast(cmbTag.SelectedItem, Tag)
        Dim selectedOperator As OperatorOption = TryCast(cmbOperator.SelectedItem, OperatorOption)

        If selectedPlc Is Nothing OrElse selectedTag Is Nothing Then
            lblValidation.Text = t.Translate(StringKeys.AlmRuleMsgTagRequired)
            Return
        End If

        If selectedOperator Is Nothing Then
            lblValidation.Text = t.Translate(StringKeys.AlmRuleMsgOperatorRequired)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtThreshold.Text) Then
            lblValidation.Text = t.Translate(StringKeys.AlmRuleMsgThresholdRequired)
            Return
        End If

        Dim rule As New AlarmRule With {
            .TagId = selectedTag.Id,
            .TagName = selectedTag.Name,
            .Group = selectedTag.Group,
            .PLCId = selectedPlc.Id,
            .PLCName = selectedPlc.Name,
            .DataType = selectedTag.DataType,
            .Operator = selectedOperator.Value,
            .ThresholdValue = txtThreshold.Text.Trim(),
            .Severity = CType(cmbSeverity.SelectedItem, AlarmSeverity),
            .Message = txtMessage.Text.Trim(),
            .Enabled = chkEnabled.Checked
        }

        If _editingId.HasValue Then
            rule.Id = _editingId.Value
        End If

        ResultRule = rule

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

    Private Sub SelectComboValue(combo As ComboBox, id As Guid?)

        If Not id.HasValue Then Return

        For Each item As Object In combo.Items

            Dim plc As PLCConfiguration = TryCast(item, PLCConfiguration)
            If plc IsNot Nothing AndAlso plc.Id = id.Value Then
                combo.SelectedItem = item
                Return
            End If

            Dim tg As Tag = TryCast(item, Tag)
            If tg IsNot Nothing AndAlso tg.Id = id.Value Then
                combo.SelectedItem = item
                Return
            End If

        Next

    End Sub

    Private Sub SelectComboText(combo As ComboBox, text As String)

        If text Is Nothing Then Return

        For Each item As Object In combo.Items

            If String.Equals(CStr(item), text, StringComparison.OrdinalIgnoreCase) Then
                combo.SelectedItem = item
                Return
            End If

        Next

    End Sub

    Private Class OperatorOption

        Public Property Value As AlarmComparisonOperator
        Public Property Text As String

        Public Overrides Function ToString() As String
            Return Text
        End Function

    End Class

End Class
