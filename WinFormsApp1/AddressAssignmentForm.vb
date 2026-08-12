' Phase 2 - Manual Address Assignment: the dialog that turns a symbolic
' (Address = "") TIA-imported tag - or any other tag, single-tag re-address
' is harmless - into a runtime-capable one. Deliberately narrower than
' TagEditorForm: only Address is editable here; Name/DataType/Group/
' Description are shown read-only so this dialog can't be used to rename or
' retype a tag TIA already described correctly.
'
' Unlike TagEditorForm (which only reports ResultTag and lets the caller
' Add/Update), this dialog persists the change itself via
' TagRepository.Update - matching the task's literal sequence "If valid:
' Save address. Persist immediately. Close dialog." TagManagerControl only
' needs to know whether to refresh (DialogResult.OK) after ShowDialog()
' returns, exactly as it already does for every other mutation.
Public Class AddressAssignmentForm

    Private ReadOnly _tag As Tag
    Private ReadOnly _tagRepository As TagRepository

    ' progressText is Nothing for a single-tag assignment (lblProgress stays
    ' hidden); the caller passes e.g. "Assign Address (2 of 5)" during a
    ' bulk/multi-select run so the user always knows how many tags remain.
    Public Sub New(tag As Tag, tagRepository As TagRepository, Optional progressText As String = Nothing)

        InitializeComponent()

        _tag = tag
        _tagRepository = tagRepository

        lblTagNameValue.Text = tag.Name
        lblDataTypeValue.Text = tag.DataType
        lblGroupValue.Text = tag.Group
        lblDescriptionValue.Text = tag.Description
        txtAddress.Text = tag.Address

        If String.IsNullOrEmpty(progressText) Then

            lblProgress.Visible = False

        Else

            lblProgress.Text = progressText
            lblProgress.Visible = True

        End If

    End Sub

    Private Sub AddressAssignmentForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        txtAddress.Focus()
        txtAddress.SelectAll()

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        ' Same field set Update() already copies onto the stored Tag
        ' (TagRepository.vb) - only Address actually changes here.
        Dim updatedTag As New Tag With {
            .Id = _tag.Id,
            .Name = _tag.Name,
            .Address = txtAddress.Text.Trim(),
            .DataType = _tag.DataType,
            .Group = _tag.Group,
            .Description = _tag.Description,
            .Enabled = _tag.Enabled,
            .PLCId = _tag.PLCId,
            .PLCName = _tag.PLCName
        }

        ' Exactly the same TagValidator.Validate(...) call TagEditorForm
        ' uses for manual Add/Edit (default requireAddress:=True) - a
        ' symbolic tag being given its first real address is validated no
        ' differently than any other manual tag edit, per the task's own
        ' "exactly the same as manual tags" requirement. editingId excludes
        ' this same tag from the duplicate Name/Address check.
        Dim validation As ValidationResult = TagValidator.Validate(updatedTag, _tagRepository, editingId:=_tag.Id)

        If Not validation.IsValid Then

            MessageBox.Show(
                validation.ErrorMessage,
                LocalizationService.Instance.Translate(StringKeys.ValidationErrorTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        _tagRepository.Update(updatedTag)

        LoggingService.Instance.LogInfo(
            $"Address assigned: {updatedTag.Name} -> {updatedTag.Address}.", "TagRepository")

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
