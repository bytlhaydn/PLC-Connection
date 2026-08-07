' Sprint 22.2: the passive bridge from PLCService.TagRead to
' TagReadHistoryRepository.Save(). Never performs a PLC read itself, never
' recalculates a value - every field on the TagReadHistoryEntry it builds
' is copied directly off the PLCTag PLCService.ReadAllTags already read.
'
' Scope: subscribes to the PLCService instance passed to its constructor -
' in this sprint, that is Form1's single legacy plcService field (the same
' instance driving the Dashboard/PLCMonitorControl), per the spec's own
' "PLCService -> Successful Read" flow. PlcId/PlcName are fixed constants
' for that connection (see TagReadHistoryEntry.vb) since it has no
' PLCConfiguration identity - the multi-PLC Watch Table read path
' (WatchMonitoringService) uses an entirely different mechanism and is not
' covered here.
'
' Duplicate filtering (Sprint 22.2 requirement 6): tracked per (PlcId,
' TagName) key, in memory, comparing against the last row this service
' actually persisted. Within DuplicateFilterInterval (default 1s,
' configurable via the constructor), an unchanged (Value, Quality) pair is
' skipped; once the interval elapses, the same unchanged value is persisted
' again as a "still here" heartbeat rather than silently disappearing
' forever - and any actual value/quality change persists immediately
' regardless of the interval. This filtering lives here, not in
' TagReadHistoryRepository, so the repository stays a pure "persist what
' I'm given" data-access layer.
Public Class TagReadHistoryService

    Private Shared ReadOnly LegacyConnectionPlcId As Guid = Guid.Empty
    Private Const LegacyConnectionPlcName As String = "Legacy Connection"

    Private ReadOnly _repository As TagReadHistoryRepository
    Private ReadOnly _duplicateFilterInterval As TimeSpan

    Private ReadOnly _lastKnown As New Dictionary(Of String, LastReadInfo)
    Private ReadOnly _lastKnownLock As New Object()

    Public Sub New(plcService As PLCService,
                   repository As TagReadHistoryRepository,
                   Optional duplicateFilterInterval As TimeSpan? = Nothing)

        _repository = repository
        _duplicateFilterInterval = If(duplicateFilterInterval, TimeSpan.FromSeconds(1))

        AddHandler plcService.TagRead, AddressOf PlcService_TagRead

    End Sub

    Private Sub PlcService_TagRead(tag As PLCTag, readDurationMs As Long)

        Try

            If tag Is Nothing OrElse String.IsNullOrWhiteSpace(tag.Name) Then
                Return
            End If

            Dim entry As New TagReadHistoryEntry With {
                .Timestamp = DateTime.UtcNow,
                .PlcId = LegacyConnectionPlcId,
                .PlcName = LegacyConnectionPlcName,
                .TagName = tag.Name,
                .Address = tag.Address,
                .DataType = tag.DataType,
                .Value = tag.Value,
                .Quality = TagReadQuality.Good,
                .ReadDurationMs = readDurationMs
            }

            If IsDuplicateWithinInterval(entry) Then
                Return
            End If

            _repository.Save(entry)

            RememberLastPersistedRead(entry)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "TagReadHistoryService")

        End Try

    End Sub

    Private Function IsDuplicateWithinInterval(entry As TagReadHistoryEntry) As Boolean

        SyncLock _lastKnownLock

            Dim previous As LastReadInfo = Nothing

            If Not _lastKnown.TryGetValue(BuildKey(entry.PlcId, entry.TagName), previous) Then
                Return False
            End If

            If DateTime.UtcNow - previous.Timestamp >= _duplicateFilterInterval Then
                Return False
            End If

            Return Equals(previous.Value, entry.Value) AndAlso previous.Quality = entry.Quality

        End SyncLock

    End Function

    Private Sub RememberLastPersistedRead(entry As TagReadHistoryEntry)

        SyncLock _lastKnownLock

            _lastKnown(BuildKey(entry.PlcId, entry.TagName)) = New LastReadInfo With {
                .Value = entry.Value,
                .Quality = entry.Quality,
                .Timestamp = entry.Timestamp
            }

        End SyncLock

    End Sub

    Private Shared Function BuildKey(plcId As Guid, tagName As String) As String

        Return $"{plcId}|{tagName}"

    End Function

    Private Class LastReadInfo
        Public Property Value As Object
        Public Property Quality As TagReadQuality
        Public Property Timestamp As DateTime
    End Class

End Class
