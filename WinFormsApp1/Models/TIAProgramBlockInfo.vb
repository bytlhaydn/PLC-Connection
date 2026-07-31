' Plain application-level description of one Siemens PLC program block.
' Contains no Siemens.Engineering type - a field that couldn't be read for
' a given block is left as an empty string rather than failing the whole
' enumeration.
Public Class TIAProgramBlockInfo

    Public Property Name As String

    Public Property BlockType As String

    Public Property ProgrammingLanguage As String

    Public Property IsSystemBlock As Boolean = False

End Class
