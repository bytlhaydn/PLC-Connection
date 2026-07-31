' Outcome of a TIAProjectService.GetDevices() call. SettingsControl only
' reads these properties to build its summary MessageBox, and passes
' Devices straight through to DeviceBrowserForm for display.
Public Class TIADeviceReport

    Public Property DeviceCount As Integer = 0

    Public Property PLCCount As Integer = 0

    Public Property Devices As New List(Of TIADeviceInfo)

End Class
