Public Class Tag

    Public Property Id As Guid = Guid.NewGuid()

    Public Property Name As String

    Public Property Address As String

    Public Property DataType As String

    Public Property Group As String

    Public Property Description As String

    Public Property Enabled As Boolean

    ' Sprint 14.7: a Tag belongs to at most one PLC at a time. PLCName is
    ' cached here (alongside PLCId) purely so Tag Manager's grid can show
    ' "Assigned PLC" without having to look PLCConfigurationRepository up
    ' on every row for every render.
    Public Property PLCId As Guid?

    Public Property PLCName As String

End Class
