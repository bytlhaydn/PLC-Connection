' Outcome of a TIAProjectService.GetDataBlocks() call. SettingsControl
' only reads these properties to build its summary MessageBox, and passes
' DataBlocks straight through to DataBlockBrowserForm for display.
' GlobalDataBlockCount/InstanceDataBlockCount/SystemDataBlockCount are
' mutually exclusive and always sum to DataBlockCount.
Public Class TIADataBlockReport

    Public Property DataBlockCount As Integer = 0

    Public Property GlobalDataBlockCount As Integer = 0

    Public Property InstanceDataBlockCount As Integer = 0

    Public Property SystemDataBlockCount As Integer = 0

    Public Property DataBlocks As New List(Of TIADataBlockInfo)

End Class
