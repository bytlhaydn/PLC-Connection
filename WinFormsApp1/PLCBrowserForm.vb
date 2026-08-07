' Display-only dialog (Sprint 14.1): shows the Plcs collected by
' TIAProjectService.GetPlcs(). No selection, no editing, no Siemens API
' call of any kind - it only ever reads the list of TIAPlcInfo records it
' was given. Selection support arrives in Sprint 14.2.
Public Class PLCBrowserForm

    Public Sub New(plcs As IReadOnlyList(Of TIAPlcInfo))

        InitializeComponent()

        For Each plc As TIAPlcInfo In plcs

            dgvPlcs.Rows.Add(
                plc.Name,
                plc.DeviceName,
                plc.CpuType,
                plc.OrderNumber,
                plc.FirmwareVersion,
                If(plc.IsSelected, "Yes", "No"))

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
