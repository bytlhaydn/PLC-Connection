' Sprint 22.3: one historical record of a single successful tag write.
' Field names deliberately mirror PLCTag (TagName/Address/DataType) and
' TagReadHistoryEntry's own PlcId/PlcName convention (Sprint 22.2) -
' nothing here is recalculated, only carried forward from the PLCTag and
' value PLCService.WriteTag already wrote.
Public Class TagWriteHistoryEntry

    Public Property Timestamp As DateTime

    ' Sprint 22.3 originally scoped Tag Write History to PLCService.WriteTag
    ' only (the same legacy single-connection pipeline Sprint 22.2 scoped
    ' Tag Read History to) - every row produced back then used the fixed
    ' placeholder Guid.Empty/"Legacy Connection", since that pipeline has
    ' no PLCConfiguration/Guid identity of its own. A later fix wired
    ' WriteEngine.WriteSucceeded/WriteFailed (every multi-PLC writer - PLC
    ' Monitor, Watch Table Force mode, Batch Write) into this same table
    ' too, so PlcId/PlcName are now the real PLCConfiguration identity
    ' (tag.PLCId/tag.PLCName) for any row that came from that path - the
    ' legacy placeholder only appears on rows genuinely produced by the
    ' legacy pipeline.
    Public Property PlcId As Guid

    Public Property PlcName As String

    Public Property TagName As String

    Public Property Address As String

    ' A plain String, not the legacy PLCTagDataType enum (which only ever
    ' had 3 buckets - IntegerType/BooleanType/StringType) - the multi-PLC
    ' Tag model's own DataType (e.g. "REAL", "DINT", "WORD") can't be
    ' represented by that enum without lossy bucketing, and every other
    ' multi-PLC-aware model in this app (Tag.vb, AlarmRule.vb) already
    ' stores DataType as a plain String for the same reason. The legacy
    ' write path below still populates this with PLCTag.DataType.ToString()
    ' ("IntegerType"/"BooleanType"/"StringType"), unchanged from before.
    Public Property DataType As String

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

    ' The signed-in User's Username at the moment this write happened
    ' (SessionService.Instance.CurrentUser?.Username at write-record-build
    ' time) - Nothing for any row recorded before User accounts existed,
    ' or in the unexpected case no one is signed in when a write somehow
    ' still occurs. Never a Guid/UserId - if the account is later renamed
    ' or deleted, this row still reads as whatever name was actually
    ' displayed on screen at the time, matching every other audit-style
    ' field on this class (a snapshot of what really happened, not a
    ' live-resolved foreign key).
    Public Property Username As String

End Class
