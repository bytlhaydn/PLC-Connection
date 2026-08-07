Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 27.4: Service for validating and restoring previously captured PLC snapshots back to the PLC.
''' Reuses existing BatchWriteService for non-blocking write operations without opening secondary PLC connections.
''' </summary>
Public Class SnapshotRestoreService

    Private ReadOnly _batchWriteService As BatchWriteService
    Private ReadOnly _plcSnapshotService As PlcSnapshotService

    Public Sub New(batchWriteService As BatchWriteService,
                   Optional plcSnapshotService As PlcSnapshotService = Nothing)

        _batchWriteService = batchWriteService
        _plcSnapshotService = plcSnapshotService

    End Sub

    ''' <summary>
    ''' Validates a JSON snapshot file before restoration.
    ''' </summary>
    Public Function ValidateSnapshot(filePath As String) As (IsValid As Boolean, Snapshot As PlcSnapshot, ErrorMessage As String)

        If String.IsNullOrWhiteSpace(filePath) Then
            Return (False, Nothing, "Snapshot file path cannot be empty.")
        End If

        If Not File.Exists(filePath) Then
            Return (False, Nothing, $"Snapshot file not found: '{filePath}'")
        End If

        Try
            Dim snapshot = PlcSnapshot.LoadFromFile(filePath)
            If snapshot Is Nothing Then
                Return (False, Nothing, "Failed to deserialize snapshot JSON content.")
            End If

            If snapshot.Items Is Nothing OrElse snapshot.Items.Count = 0 Then
                Return (False, snapshot, "Snapshot file contains no tag items.")
            End If

            Return (True, snapshot, String.Empty)
        Catch ex As Exception
            Return (False, Nothing, $"Snapshot validation failed: {ex.Message}")
        End Try

    End Function

    ''' <summary>
    ''' Generates a preview of the restore operation without performing any PLC write operations.
    ''' </summary>
    Public Function GetRestorePreview(options As SnapshotRestoreOptions) As SnapshotRestorePreview

        Dim preview As New SnapshotRestorePreview()

        If options Is Nothing Then
            preview.IsValid = False
            preview.ValidationError = "Options cannot be null."
            Return preview
        End If

        Dim snapshot As PlcSnapshot = options.Snapshot

        If snapshot Is Nothing AndAlso Not String.IsNullOrWhiteSpace(options.SnapshotFilePath) Then
            Dim valRes = ValidateSnapshot(options.SnapshotFilePath)
            If Not valRes.IsValid Then
                preview.IsValid = False
                preview.ValidationError = valRes.ErrorMessage
                Return preview
            End If
            snapshot = valRes.Snapshot
        End If

        If snapshot Is Nothing OrElse snapshot.Items Is Nothing OrElse snapshot.Items.Count = 0 Then
            preview.IsValid = False
            preview.ValidationError = "No valid snapshot instance or file provided."
            Return preview
        End If

        preview.SnapshotName = snapshot.Name
        preview.CreatedAt = snapshot.CreatedAt
        preview.TotalItemsInSnapshot = snapshot.Items.Count
        preview.PlcName = snapshot.PlcName

        Dim targetCount As Integer = 0
        If options.RestoreAllTags Then
            targetCount = snapshot.Items.Count
        ElseIf options.SelectedTagNames IsNot Nothing Then
            targetCount = snapshot.Items.Where(Function(i) options.SelectedTagNames.Contains(i.TagName, StringComparer.OrdinalIgnoreCase)).Count()
        End If

        Dim maxAllowed = If(options.MaxRestoreSize > 0, options.MaxRestoreSize, 1000)
        preview.TargetRestoreCount = Math.Min(targetCount, maxAllowed)
        preview.IsValid = True

        Return preview

    End Function

    ''' <summary>
    ''' Restores a PLC snapshot back to the PLC asynchronously using BatchWriteService.
    ''' Never blocks PLC monitoring or UI responsiveness. Continues restoring remaining tags if an individual write fails.
    ''' </summary>
    Public Async Function ExecuteRestoreAsync(options As SnapshotRestoreOptions) As Task(Of SnapshotRestoreResult)

        Dim result As New SnapshotRestoreResult()

        If _batchWriteService Is Nothing Then
            result.ErrorMessage = "BatchWriteService is not initialized."
            Return result
        End If

        If options Is Nothing Then
            result.ErrorMessage = "Restore options cannot be null."
            Return result
        End If

        ' Load and validate snapshot instance
        Dim snapshot As PlcSnapshot = options.Snapshot

        If snapshot Is Nothing AndAlso Not String.IsNullOrWhiteSpace(options.SnapshotFilePath) Then
            Dim valRes = ValidateSnapshot(options.SnapshotFilePath)
            If Not valRes.IsValid Then
                result.ErrorMessage = valRes.ErrorMessage
                Return result
            End If
            snapshot = valRes.Snapshot
        End If

        If snapshot Is Nothing OrElse snapshot.Items Is Nothing OrElse snapshot.Items.Count = 0 Then
            result.ErrorMessage = "Invalid or empty snapshot provided for restore."
            Return result
        End If

        result.SnapshotId = snapshot.SnapshotId
        result.SnapshotName = snapshot.Name

        ' Filter target items to restore
        Dim itemsToRestore As List(Of PlcSnapshotItem)

        If options.RestoreAllTags Then
            itemsToRestore = snapshot.Items.ToList()
        ElseIf options.SelectedTagNames IsNot Nothing AndAlso options.SelectedTagNames.Count > 0 Then
            itemsToRestore = snapshot.Items.Where(Function(i) options.SelectedTagNames.Contains(i.TagName, StringComparer.OrdinalIgnoreCase)).ToList()
        Else
            itemsToRestore = snapshot.Items.ToList()
        End If

        ' Validate max restore size limit
        Dim maxAllowed = If(options.MaxRestoreSize > 0, options.MaxRestoreSize, 1000)
        If itemsToRestore.Count > maxAllowed Then
            itemsToRestore = itemsToRestore.Take(maxAllowed).ToList()
            LoggingService.Instance.LogWarning($"Snapshot restore request contained {snapshot.Items.Count} items, truncated to maximum allowed size of {maxAllowed}.", "SnapshotRestoreService")
        End If

        ' Construct BatchWriteRequest
        Dim writeItems As New List(Of BatchWriteItem)()
        For Each item In itemsToRestore
            writeItems.Add(New BatchWriteItem With {
                .TagId = item.TagId,
                .TagName = item.TagName,
                .Value = item.Value
            })
        Next

        Dim writeReq As New BatchWriteRequest With {
            .Items = writeItems,
            .MaxBatchSize = options.MaxRestoreSize,
            .CancellationToken = options.CancellationToken
        }

        ' Execute write operation via BatchWriteService
        Dim batchWriteResult = Await _batchWriteService.ExecuteBatchWriteAsync(writeReq)

        ' Map batch write results to SnapshotRestoreResult
        result.TotalRequestedCount = batchWriteResult.TotalRequestedCount
        result.SuccessfulCount = batchWriteResult.SuccessfulCount
        result.FailedCount = batchWriteResult.FailedCount
        result.TotalDurationMs = batchWriteResult.TotalBatchDurationMs
        result.IsCancelled = batchWriteResult.IsCancelled
        result.ErrorMessage = batchWriteResult.ErrorMessage

        For Each wr In batchWriteResult.TagResults
            result.ItemResults.Add(New SnapshotRestoreItemResult With {
                .TagId = wr.TagId,
                .TagName = wr.TagName,
                .Address = wr.Address,
                .ValueRestored = wr.ValueWritten,
                .IsSuccess = wr.IsSuccess,
                .ErrorMessage = wr.ErrorMessage,
                .WriteDurationMs = wr.WriteDurationMs
            })
        Next

        LoggingService.Instance.LogInfo($"Snapshot Restore for '{result.SnapshotName}' completed: {result.SuccessfulCount}/{result.TotalRequestedCount} tags restored successfully in {result.TotalDurationMs} ms (Cancelled: {result.IsCancelled}).", "SnapshotRestoreService")

        Return result

    End Function

End Class
