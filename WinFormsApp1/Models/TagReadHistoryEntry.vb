' Sprint 22.2: one historical record of a single successful tag read.
' Field names deliberately mirror PLCTag (TagName/Address/DataType/Value) -
' nothing here is recalculated, only carried forward from the PLCTag
' PLCService.ReadAllTags already read.
Public Class TagReadHistoryEntry

    Public Property Timestamp As DateTime

    ' Sprint 22.2 scopes Tag Read History to PLCService.ReadAllTags (the
    ' legacy single-connection Dashboard/PLCMonitorControl read path, per
    ' the spec's own "PLCService -> Successful Read" flow), which has no
    ' PLCConfiguration/Guid identity of its own. PlcId is therefore always
    ' Guid.Empty and PlcName always "Legacy Connection" for every row this
    ' sprint produces - a disclosed, fixed placeholder rather than a
    ' fabricated identity, not a real multi-PLC PlcId. The columns exist so
    ' a later sprint covering the multi-PLC Watch Table read path can
    ' populate them with a real PLCConfiguration.Id/Name without a schema
    ' change.
    Public Property PlcId As Guid

    Public Property PlcName As String

    Public Property TagName As String

    Public Property Address As String

    Public Property DataType As PLCTagDataType

    ' Round-trips as the value's string representation - DataType tells a
    ' reader how to reinterpret it. History rows are observational records,
    ' never live control values, so no stronger typing is needed.
    Public Property Value As Object

    Public Property Quality As TagReadQuality

    Public Property ReadDurationMs As Long

End Class
