' TIA Openness Out-of-Process Host Task: TiaOpennessHost's reply to one
' TiaIpcRequest. ResultJson carries the operation-specific payload (a
' TIAConnectionResult, TIAProjectInfo, TIADeviceReport, ... - whichever
' type the operation that was called returns), already
' System.Text.Json-serialized by the host; TIAProjectService deserializes
' it into the exact same type its own public method already promises to
' return, so callers (SettingsControl, TagManagerControl, WatchModeService)
' never see this envelope at all. Success/ErrorMessage mirror
' TIAProjectService's own pre-existing "every failure surfaces as a plain
' .NET exception, never a Siemens type" contract - a Siemens
' EngineeringException on the host side is caught there and reported here
' as plain text, exactly like TIAProjectService's own Catch blocks already
' did before this task moved them into the host.
Public Class TiaIpcResponse

    Public Property Success As Boolean = True

    Public Property ErrorMessage As String

    Public Property ResultJson As String

End Class
