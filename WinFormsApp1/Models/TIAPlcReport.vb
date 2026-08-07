' Outcome of a TIAProjectService.GetPlcs() call. SettingsControl only
' reads PlcCount to build its summary MessageBox, and passes Plcs
' straight through to PLCBrowserForm for display.
Public Class TIAPlcReport

    Public Property PlcCount As Integer = 0

    Public Property Plcs As New List(Of TIAPlcInfo)

End Class
