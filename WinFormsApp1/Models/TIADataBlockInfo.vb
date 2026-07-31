' Plain application-level description of one Siemens Data Block. Contains
' no Siemens.Engineering type. Number is nullable so an unavailable value
' can be left genuinely empty rather than defaulting to a misleading 0.
Public Class TIADataBlockInfo

    Public Property Name As String

    Public Property Number As Integer?

    Public Property Type As String

    Public Property IsInstanceDB As Boolean = False

    Public Property IsSystemBlock As Boolean = False

End Class
