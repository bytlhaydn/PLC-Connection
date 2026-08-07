' Sprint 22.3: one historical record of a single successful tag write.
' Field names deliberately mirror PLCTag (TagName/Address/DataType) and
' TagReadHistoryEntry's own PlcId/PlcName convention (Sprint 22.2) -
' nothing here is recalculated, only carried forward from the PLCTag and
' value PLCService.WriteTag already wrote.
Public Class TagWriteHistoryEntry

    Public Property Timestamp As DateTime

    ' Sprint 22.3 scopes Tag Write History to PLCService.WriteTag (the same
    ' legacy single-connection pipeline Sprint 22.2 scoped Tag Read History
    ' to, per its own "PLCService -> Successful Write" flow), which has no
    ' PLCConfiguration/Guid identity of its own. PlcId is therefore always
    ' Guid.Empty and PlcName always "Legacy Connection" for every row this
    ' sprint produces - the same disclosed, fixed placeholder Sprint 22.2
    ' established, not a fabricated identity.
    Public Property PlcId As Guid

    Public Property PlcName As String

    Public Property TagName As String

    Public Property Address As String

    Public Property DataType As PLCTagDataType

    ' Round-trips as its string representation - DataType tells a reader
    ' how to reinterpret it, same convention as TagReadHistoryEntry.Value.
    Public Property PreviousValue As Object

    Public Property NewValue As Object

    Public Property WriteDurationMs As Long

    ' Always True this sprint - failed writes are never given a
    ' TagWriteCompleted event at all (see PLCService.WriteTag), so no row
    ' with Success = False can exist yet. Kept as its own column, not
    ' omitted, so a later sprint that does record failed writes can reuse
    ' this exact table/model instead of a second one.
    Public Property Success As Boolean = True

End Class
