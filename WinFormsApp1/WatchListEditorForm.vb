' Sprint 16.1: Add/Rename dialog for Watch Table's "New Watch List" and
' "Rename" buttons - mirrors TagEditorForm's Add/Edit dual-mode pattern.
' Add mode (default): blank fields, "New Watch List" title, Save builds a
' brand new WatchList (Id/CreatedAt come from WatchList's own default
' initializers). Rename mode: WatchTableControl calls LoadWatchList()
' before ShowDialog(), which pre-fills the fields and switches the title -
' Save still runs through the same code path, reapplying the original Id
' so WatchListRepository.Update() edits the existing entry in place.
Public Class WatchListEditorForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultWatchList As WatchList

    Private ReadOnly _watchListRepository As WatchListRepository

    ' Nothing = Add mode. Set by LoadWatchList() to switch into Rename mode.
    Private _editingId As Guid?

    Public Sub New(watchListRepository As WatchListRepository)

        InitializeComponent()

        _watchListRepository = watchListRepository

    End Sub

    Public Sub LoadWatchList(watchList As WatchList)

        _editingId = watchList.Id

        Text = "Rename Watch List"

        txtName.Text = watchList.Name
        txtDescription.Text = watchList.Description

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim name As String = txtName.Text.Trim()

        If String.IsNullOrWhiteSpace(name) Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWatchListNameEmpty), LocalizationService.Instance.Translate(StringKeys.MsgValidationErrorTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return

        End If

        Dim existing As WatchList = _watchListRepository.GetByName(name)

        If existing IsNot Nothing AndAlso (Not _editingId.HasValue OrElse existing.Id <> _editingId.Value) Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWatchListNameExists), LocalizationService.Instance.Translate(StringKeys.MsgValidationErrorTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return

        End If

        Dim watchList As New WatchList With {
            .Name = name,
            .Description = txtDescription.Text
        }

        If _editingId.HasValue Then
            watchList.Id = _editingId.Value
        End If

        ResultWatchList = watchList

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
