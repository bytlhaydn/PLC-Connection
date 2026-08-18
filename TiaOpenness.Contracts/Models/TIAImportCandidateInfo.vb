' TIA Openness Out-of-Process Host Task: one importable Data Block member,
' already converted into the exact shape a Tag would take (Name/Address/
' DataType/Group/Description/Enabled), but not yet a Tag object and not yet
' validated or added to TagRepository - TiaOpennessHost has no reference to
' TagRepository/TagValidator/Tag at all (those stay in the main
' application, which owns SQLite persistence). TIAProjectService's
' ImportDataBlockMembers(repository) turns each of these into a real Tag,
' the same way its own CollectImportableTags used to do inline, just now
' fed from TiaOpennessHost's response instead of a direct Siemens call.
Public Class TIAImportCandidateInfo

    Public Property TagName As String

    Public Property Address As String

    Public Property DataType As String

    Public Property Group As String

    Public Property Description As String

End Class
