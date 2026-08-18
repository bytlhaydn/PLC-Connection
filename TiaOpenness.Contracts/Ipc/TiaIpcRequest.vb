' TIA Openness Out-of-Process Host Task: one JSON message sent from
' TIAProjectService (client, main .NET 10 process) to TiaOpennessHost
' (server, .NET Framework 4.8 process) over a Named Pipe. Operation is one
' of the TiaIpcOperations constants; Mode/ProjectPath are the only two
' operations that carry a parameter (Initialize/OpenProject) - every other
' operation (CloseProject, GetDevices, GetProgramBlocks, GetDataBlocks,
' GetDataBlockMembers, ImportDataBlockMembers, GetPlcs,
' GetInstalledVersion, Shutdown, Ping) needs none, since TiaOpennessHost
' keeps the open TiaPortal/Project as its own process-lifetime state,
' exactly like TIAProjectService's _tiaPortal/_currentProject fields used
' to.
Public Class TiaIpcRequest

    Public Property Operation As String

    ' Initialize: TIAPortalMode.ToString() ("WithUserInterface" /
    ' "WithoutUserInterface").
    Public Property Mode As String

    ' OpenProject: the full .ap18 path.
    Public Property ProjectPath As String

    ' Single-Data-Block Import Workflow: ImportDataBlockMembers now
    ' targets exactly one Data Block (chosen by the user from
    ' GetDataBlockNames()'s list) instead of every Data Block in the
    ' project - this is that name.
    Public Property DataBlockName As String

End Class
