' Single-Data-Block Import Workflow: outcome of a GetDataBlockNames() call -
' just the names of every real Data Block (the same GlobalDB/InstanceDB/
' ArrayDB allow-list ImportDataBlockMembers itself uses, system blocks and
' Technology Object instance DBs already excluded), for the Data Block
' picker dialog to list. Deliberately just names, not full TIADataBlockInfo
' objects - the picker only ever needs to display a name and report back
' which one was chosen.
Public Class TIADataBlockListReport

    Public Property DataBlockNames As New List(Of String)

End Class
