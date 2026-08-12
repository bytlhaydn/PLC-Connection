' Single-Data-Block Import Workflow: shown between "open the TIA project"
' and "import members" so the user picks exactly one real Data Block
' (TIAProjectService.GetDataBlockNames()'s list) instead of every Data
' Block being imported. Deliberately knows nothing about TIAProjectService/
' TagRepository itself - the caller (TagManagerControl/SettingsControl)
' supplies the name list and reads SelectedDataBlockName back, matching
' how AssignPLCForm/TagEditorForm only ever report a choice.
Public Class TIADataBlockPickerForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SelectedDataBlockName As String

    Public Sub New(dataBlockNames As IEnumerable(Of String))

        InitializeComponent()

        For Each name As String In dataBlockNames
            lstDataBlocks.Items.Add(name)
        Next

        If lstDataBlocks.Items.Count > 0 Then
            lstDataBlocks.SelectedIndex = 0
        End If

    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click

        Dim selected As String = TryCast(lstDataBlocks.SelectedItem, String)

        If selected Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TiaDbPickerSelectOne))
            Return

        End If

        SelectedDataBlockName = selected

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
