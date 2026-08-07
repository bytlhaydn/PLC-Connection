' Sprint 14.7: PLC picker dialog used by Tag Manager's "Assign PLC" button.
' Deliberately knows nothing about Tag at all - it only takes the PLC
' repository (to populate the list) and the currently-assigned PLC Id (so
' that PLC can be pre-selected). TagManagerControl performs the actual
' repository mutation (TagRepository.AssignToPLC/RemoveAssignment) and
' logging after this dialog closes, mirroring how TagEditorForm/
' PLCEditorForm never call Add/Update themselves either - this form only
' reports what the user chose.
Public Class AssignPLCForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SelectedPlcId As Guid?

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SelectedPlcName As String

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property RemovalRequested As Boolean = False

    Public Sub New(plcConfigurationRepository As PLCConfigurationRepository, currentPlcId As Guid?)

        InitializeComponent()

        lstPlcs.DisplayMember = "Name"

        For Each plc As PLCConfiguration In plcConfigurationRepository.GetAll()

            Dim index As Integer = lstPlcs.Items.Add(plc)

            If currentPlcId.HasValue AndAlso plc.Id = currentPlcId.Value Then
                lstPlcs.SelectedIndex = index
            End If

        Next

    End Sub

    Private Sub btnAssign_Click(sender As Object, e As EventArgs) Handles btnAssign.Click

        Dim selectedPlc As PLCConfiguration = TryCast(lstPlcs.SelectedItem, PLCConfiguration)

        If selectedPlc Is Nothing Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgSelectPlc))
            Return

        End If

        SelectedPlcId = selectedPlc.Id
        SelectedPlcName = selectedPlc.Name
        RemovalRequested = False

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnRemoveAssignment_Click(sender As Object, e As EventArgs) Handles btnRemoveAssignment.Click

        RemovalRequested = True

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
