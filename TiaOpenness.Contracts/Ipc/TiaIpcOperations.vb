' TIA Openness Out-of-Process Host Task: the one place every IPC operation
' name is spelled, shared by TIAProjectService (the client, in the main
' .NET 10 application) and TiaOpennessHost's pipe dispatcher (the server,
' in the .NET Framework 4.8 host) - a typo here would silently break one
' operation instead of failing to compile, so both sides reference this
' Shared class rather than each hand-typing the same strings.
Public Class TiaIpcOperations

    ' Shared by TIAProjectService (client) and Program.vb (server) so both
    ' sides always agree on which Named Pipe to open, without either
    ' hardcoding the string a second time.
    Public Const PipeName As String = "TiaOpennessHostPipe"

    Public Const Ping As String = "Ping"
    Public Const Initialize As String = "Initialize"
    Public Const OpenProject As String = "OpenProject"
    Public Const CloseProject As String = "CloseProject"
    Public Const GetDevices As String = "GetDevices"
    Public Const GetProgramBlocks As String = "GetProgramBlocks"
    Public Const GetDataBlocks As String = "GetDataBlocks"
    Public Const GetDataBlockMembers As String = "GetDataBlockMembers"
    Public Const GetDataBlockNames As String = "GetDataBlockNames"
    Public Const ImportDataBlockMembers As String = "ImportDataBlockMembers"
    Public Const GetPlcs As String = "GetPlcs"
    Public Const GetInstalledVersion As String = "GetInstalledVersion"
    Public Const Shutdown As String = "Shutdown"

End Class
