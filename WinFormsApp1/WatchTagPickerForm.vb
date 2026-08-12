' Sprint 16.1: Tag picker dialog used by Watch Table's "Add Tag" button.
' Reads only from TagRepository (never mutates it) and reports back the Ids
' of whichever Tags the user checked - WatchTableControl is the one that
' turns those Ids into WatchTag references via WatchListRepository.AddTag,
' mirroring how AssignPLCForm/TagEditorForm only ever report a choice and
' let the calling control perform the actual repository mutation.
Public Class WatchTagPickerForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SelectedTagIds As New List(Of Guid)

    ' Tags already referenced by the current Watch List are left out of the
    ' picker entirely, so the same Tag can never be added to one Watch List
    ' twice.
    Public Sub New(tagRepository As TagRepository, excludeTagIds As IEnumerable(Of Guid))

        InitializeComponent()

        Dim excluded As New HashSet(Of Guid)(excludeTagIds)

        AddHandler clbTags.Format, AddressOf FormatTagItem

        For Each tag As Tag In tagRepository.GetAll()

            If Not excluded.Contains(tag.Id) Then
                clbTags.Items.Add(tag)
            End If

        Next

    End Sub

    Private Sub FormatTagItem(sender As Object, e As ListControlConvertEventArgs)

        Dim tag As Tag = TryCast(e.ListItem, Tag)

        If tag Is Nothing Then
            Return
        End If

        e.Value = $"{tag.Name} ({tag.Address})"

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        SelectedTagIds = New List(Of Guid)

        ' TIA Tag Import Redesign - Phase 1 review fix: a TIA-imported
        ' symbolic tag (Address = "") has nothing for WatchMonitoringService/
        ' WatchWriteService to read or write yet - checked tags with an
        ' empty Address are reported here and never added, while any other
        ' checked (real-address) tags still proceed normally in the same
        ' click.
        Dim unassignedTagNames As New List(Of String)

        For Each item As Object In clbTags.CheckedItems

            Dim tag As Tag = TryCast(item, Tag)

            If tag Is Nothing Then
                Continue For
            End If

            If String.IsNullOrWhiteSpace(tag.Address) Then
                unassignedTagNames.Add(tag.Name)
            Else
                SelectedTagIds.Add(tag.Id)
            End If

        Next

        If unassignedTagNames.Count > 0 Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.TagSymbolicNoAddressMessage) & vbCrLf & vbCrLf &
                String.Join(vbCrLf, unassignedTagNames),
                LocalizationService.Instance.Translate(StringKeys.WatchValidationFailedTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

        End If

        If SelectedTagIds.Count = 0 Then

            If unassignedTagNames.Count = 0 Then
                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgSelectAtLeastOneTag))
            End If

            Return

        End If

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
