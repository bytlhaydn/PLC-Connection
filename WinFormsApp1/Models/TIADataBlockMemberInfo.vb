' Plain application-level description of one Data Block member (leaf
' variable). Contains no Siemens.Engineering type. MemberName carries the
' full dotted path for nested struct members (e.g. "Motor.Status.Run") -
' the nesting itself is never reflected in a separate property.
Public Class TIADataBlockMemberInfo

    Public Property DataBlockName As String

    ' Added in Sprint 13.8 so TIASynchronizationService (which has no
    ' Siemens.Engineering access at all) can still build the same S7
    ' address a real import would, using only plain data already on this
    ' model - DataBlockName alone isn't enough for that.
    Public Property DataBlockNumber As Integer?

    Public Property MemberName As String

    Public Property DataType As String

    Public Property Offset As String

    Public Property Comment As String

    Public Property IsArray As Boolean = False

End Class
