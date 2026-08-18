' Sprint 22.3: the passive bridge from PLCService.TagWriteCompleted to
' TagWriteHistoryRepository.Save(). Never performs a PLC write itself,
' never recalculates a value - every field on the TagWriteHistoryEntry it
' builds is copied directly off the event PLCService.WriteTag already
' raised.
'
' Scope: subscribes to the PLCService instance passed to its constructor -
' in this sprint, Form1's single legacy plcService field, the same scope
' Sprint 22.2's TagReadHistoryService already established for reads.
' PlcId/PlcName are the same fixed placeholder constants for that
' connection, for the same reason (see TagWriteHistoryEntry.vb).
'
' Duplicate filtering (Sprint 22.3 requirement 6): tracked per (PlcId,
' TagName) key, in memory, comparing against the last write this service
' actually persisted. Within DuplicateFilterInterval (default 1s,
' configurable via the constructor), an unchanged (PreviousValue, NewValue)
' pair is skipped; any actual change persists immediately regardless of the
' interval. This filtering lives here, not in TagWriteHistoryRepository, so
' the repository stays a pure "persist what I'm given" data-access layer.
Public Class TagWriteHistoryService

    Private Shared ReadOnly LegacyConnectionPlcId As Guid = Guid.Empty
    Private Const LegacyConnectionPlcName As String = "Legacy Connection"

    Private ReadOnly _repository As TagWriteHistoryRepository
    Private ReadOnly _duplicateFilterInterval As TimeSpan

    Private ReadOnly _lastKnown As New Dictionary(Of String, LastWriteInfo)
    Private ReadOnly _lastKnownLock As New Object()

    Public Sub New(plcService As PLCService,
                   repository As TagWriteHistoryRepository,
                   Optional duplicateFilterInterval As TimeSpan? = Nothing)

        _repository = repository
        _duplicateFilterInterval = If(duplicateFilterInterval, TimeSpan.FromSeconds(1))

        AddHandler plcService.TagWriteCompleted, AddressOf PlcService_TagWriteCompleted

    End Sub

    Private Sub PlcService_TagWriteCompleted(tag As PLCTag, previousValue As Object, newValue As Object, writeDurationMs As Long)

        Try

            If tag Is Nothing OrElse String.IsNullOrWhiteSpace(tag.Name) Then
                Return
            End If

            Dim entry As New TagWriteHistoryEntry With {
                .Timestamp = DateTime.UtcNow,
                .PlcId = LegacyConnectionPlcId,
                .PlcName = LegacyConnectionPlcName,
                .TagName = tag.Name,
                .Address = tag.Address,
                .DataType = tag.DataType.ToString(),
                .PreviousValue = previousValue,
                .NewValue = newValue,
                .WriteDurationMs = writeDurationMs,
                .Success = True,
                .Username = SessionService.Instance.CurrentUsername
            }

            If IsDuplicateWithinInterval(entry) Then
                Return
            End If

            _repository.Save(entry)

            RememberLastPersistedWrite(entry)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "TagWriteHistoryService")

        End Try

    End Sub

    ' The multi-PLC counterpart to PlcService_TagWriteCompleted above -
    ' called from Form1's own WriteEngine.WriteSucceeded/WriteFailed
    ' handlers, the single event pair every writer in the app already
    ' raises regardless of source (PLC Monitor, Watch Table Force mode,
    ' Batch Write, RetryPolicyService). tag.PLCId/tag.PLCName are the
    ' Tag's own real PLCConfiguration identity - never the legacy
    ' placeholder above, since these writes never went through the legacy
    ' single-connection pipeline at all. WriteEngine's own events carry no
    ' "previous value" (unlike PLCService.TagWriteCompleted), so
    ' PreviousValue is always Nothing for a row recorded this way - still
    ' a real, useful "what/when/who/where" record without it.
    Public Sub RecordFromWriteEngine(tag As Tag, newValue As Object, durationMs As Long, success As Boolean)

        Try

            If tag Is Nothing OrElse String.IsNullOrWhiteSpace(tag.Name) Then
                Return
            End If

            Dim entry As New TagWriteHistoryEntry With {
                .Timestamp = DateTime.UtcNow,
                .PlcId = If(tag.PLCId, Guid.Empty),
                .PlcName = tag.PLCName,
                .TagName = tag.Name,
                .Address = tag.Address,
                .DataType = tag.DataType,
                .PreviousValue = Nothing,
                .NewValue = newValue,
                .WriteDurationMs = durationMs,
                .Success = success,
                .Username = SessionService.Instance.CurrentUsername
            }

            ' Duplicate filtering only ever applies to successful writes -
            ' a failed write is rare enough, and meaningful enough on its
            ' own, that it's always worth its own row.
            If success AndAlso IsDuplicateWithinInterval(entry) Then
                Return
            End If

            _repository.Save(entry)

            If success Then
                RememberLastPersistedWrite(entry)
            End If

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "TagWriteHistoryService")

        End Try

    End Sub

    Private Function IsDuplicateWithinInterval(entry As TagWriteHistoryEntry) As Boolean

        SyncLock _lastKnownLock

            Dim previous As LastWriteInfo = Nothing

            If Not _lastKnown.TryGetValue(BuildKey(entry.PlcId, entry.TagName), previous) Then
                Return False
            End If

            If DateTime.UtcNow - previous.Timestamp >= _duplicateFilterInterval Then
                Return False
            End If

            Return Equals(previous.PreviousValue, entry.PreviousValue) AndAlso Equals(previous.NewValue, entry.NewValue)

        End SyncLock

    End Function

    Private Sub RememberLastPersistedWrite(entry As TagWriteHistoryEntry)

        SyncLock _lastKnownLock

            _lastKnown(BuildKey(entry.PlcId, entry.TagName)) = New LastWriteInfo With {
                .PreviousValue = entry.PreviousValue,
                .NewValue = entry.NewValue,
                .Timestamp = entry.Timestamp
            }

        End SyncLock

    End Sub

    Private Shared Function BuildKey(plcId As Guid, tagName As String) As String

        Return $"{plcId}|{tagName}"

    End Function

    Private Class LastWriteInfo
        Public Property PreviousValue As Object
        Public Property NewValue As Object
        Public Property Timestamp As DateTime
    End Class

End Class
