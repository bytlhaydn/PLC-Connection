' Generic Tag Editor dialog. Supports two modes without any duplicated
' controls or layout:
'   - Add mode (default): the constructor leaves the form exactly as
'     designed - "Add New Tag" title, blank fields - and Save builds a
'     brand new Tag (its Id comes from Tag's own default initializer).
'   - Edit mode: TagManagerControl calls LoadTag(existingTag) before
'     ShowDialog(), which pre-fills every field and switches the title to
'     "Edit Tag". Save still runs through the exact same code path; the
'     only difference is _editingId is set, so the Id from the tag being
'     edited is reapplied instead of a new one being generated.
Public Class TagEditorForm

    ' Populated only when the user clicks Save (DialogResult.OK). Callers
    ' read this after ShowDialog() returns OK - nothing is written back to
    ' any repository from inside this form. Not a designer-serialized
    ' property, hence DesignerSerializationVisibility.Hidden.
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultTag As Tag

    ' Needed only to let TagValidator check for duplicate Name/Address
    ' against the rest of the repository - this form still never calls
    ' Add/Update/Enable/Disable itself.
    Private ReadOnly _tagRepository As TagRepository

    ' Nothing = Add mode. Set by LoadTag() to switch into Edit mode.
    Private _editingId As Guid?

    Public Sub New(tagRepository As TagRepository)

        InitializeComponent()

        _tagRepository = tagRepository

        cmbDataType.Items.AddRange({"Bool", "Int", "DInt", "Real", "String"})
        cmbDataType.SelectedIndex = 0

    End Sub

    ' Switches this dialog into Edit mode: pre-fills every field from the
    ' given tag and changes the title. Add mode (the default constructor
    ' state) is untouched if this is never called.
    Public Sub LoadTag(tag As Tag)

        _editingId = tag.Id

        Text = "Edit Tag"

        txtTagName.Text = tag.Name
        txtAddress.Text = tag.Address
        cmbDataType.SelectedItem = tag.DataType
        txtGroup.Text = tag.Group
        txtDescription.Text = tag.Description
        chkEnabled.Checked = tag.Enabled

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim tag As New Tag With {
            .Name = txtTagName.Text,
            .Address = txtAddress.Text,
            .DataType = CStr(cmbDataType.SelectedItem),
            .Group = txtGroup.Text,
            .Description = txtDescription.Text,
            .Enabled = chkEnabled.Checked
        }

        ' Edit mode: reapply the original Id so TagRepository.Update()
        ' updates the existing tag instead of TagRepository.Add() being
        ' asked to create one with a fresh Id. Also passed to TagValidator
        ' below so the tag being edited is excluded from its own
        ' duplicate-Name/Address check.
        If _editingId.HasValue Then
            tag.Id = _editingId.Value
        End If

        ' Same validation call, same failure handling, regardless of
        ' whether this is Add or Edit mode - only _editingId differs.
        Dim result As ValidationResult = TagValidator.Validate(tag, _tagRepository, _editingId)

        If Not result.IsValid Then

            MessageBox.Show(result.ErrorMessage, LocalizationService.Instance.Translate(StringKeys.ValidationErrorTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return

        End If

        ResultTag = tag

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
