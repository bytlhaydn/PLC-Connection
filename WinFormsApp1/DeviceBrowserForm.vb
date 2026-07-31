' Display-only dialog (Sprint 13.3): shows the Devices collected by
' TIAProjectService.GetDevices(). No editing, no deleting, no importing,
' and no Siemens API call of any kind - it only ever reads the list of
' TIADeviceInfo records it was given.
Public Class DeviceBrowserForm

    Public Sub New(devices As IReadOnlyList(Of TIADeviceInfo))

        InitializeComponent()

        For Each device As TIADeviceInfo In devices

            dgvDevices.Rows.Add(
                device.Name,
                device.TypeName,
                device.OrderNumber,
                device.FirmwareVersion,
                If(device.IsPLC, "Yes", "No"))

        Next

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
