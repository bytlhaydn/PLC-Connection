Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 27.5: Service for comparing live PLC tag values against previously captured snapshots.
''' Reuses existing BatchReadService for non-blocking live reading without opening secondary PLC connections.
''' </summary>
Public Class ValueComparisonService

    Private ReadOnly _batchReadService As BatchReadService
    Private ReadOnly _plcSnapshotService As PlcSnapshotService

    Public Sub New(batchReadService As BatchReadService,
                   Optional plcSnapshotService As PlcSnapshotService = Nothing)

        _batchReadService = batchReadService
        _plcSnapshotService = plcSnapshotService

    End Sub

    ''' <summary>
    ''' Validates a JSON snapshot file before comparison.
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
    ''' Generates a preview of the value comparison operation without executing PLC read calls.
    ''' </summary>
    Public Function GetComparisonPreview(options As ValueComparisonOptions) As ValueComparisonPreview

        Dim preview As New ValueComparisonPreview()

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
        If options.CompareAllTags Then
            targetCount = snapshot.Items.Count
        ElseIf options.SelectedTagNames IsNot Nothing Then
            targetCount = snapshot.Items.Where(Function(i) options.SelectedTagNames.Contains(i.TagName, StringComparer.OrdinalIgnoreCase)).Count()
        End If

        Dim maxAllowed = If(options.MaxComparisonSize > 0, options.MaxComparisonSize, 1000)
        preview.TargetComparisonCount = Math.Min(targetCount, maxAllowed)
        preview.IsValid = True

        Return preview

    End Function

    ''' <summary>
    ''' Compares live PLC tag values against snapshot values asynchronously using BatchReadService.
    ''' Never blocks PLC monitoring or UI responsiveness. Continues comparing remaining tags if an individual read fails.
    ''' </summary>
    Public Async Function ExecuteComparisonAsync(options As ValueComparisonOptions) As Task(Of ValueComparisonResult)

        Dim result As New ValueComparisonResult()

        If _batchReadService Is Nothing Then
            result.ErrorMessage = "BatchReadService is not initialized."
            Return result
        End If

        If options Is Nothing Then
            result.ErrorMessage = "Comparison options cannot be null."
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
            result.ErrorMessage = "Invalid or empty snapshot provided for comparison."
            Return result
        End If

        result.SnapshotId = snapshot.SnapshotId
        result.SnapshotName = snapshot.Name

        ' Filter target items to compare
        Dim itemsToCompare As List(Of PlcSnapshotItem)

        If options.CompareAllTags Then
            itemsToCompare = snapshot.Items.ToList()
        ElseIf options.SelectedTagNames IsNot Nothing AndAlso options.SelectedTagNames.Count > 0 Then
            itemsToCompare = snapshot.Items.Where(Function(i) options.SelectedTagNames.Contains(i.TagName, StringComparer.OrdinalIgnoreCase)).ToList()
        Else
            itemsToCompare = snapshot.Items.ToList()
        End If

        ' Validate max comparison size limit
        Dim maxAllowed = If(options.MaxComparisonSize > 0, options.MaxComparisonSize, 1000)
        If itemsToCompare.Count > maxAllowed Then
            itemsToCompare = itemsToCompare.Take(maxAllowed).ToList()
            LoggingService.Instance.LogWarning($"Value comparison request contained {snapshot.Items.Count} items, truncated to maximum allowed size of {maxAllowed}.", "ValueComparisonService")
        End If

        result.TotalRequestedCount = itemsToCompare.Count

        ' Construct BatchReadRequest for reading current live values
        Dim tagsToRead As New List(Of Tag)()
        For Each item In itemsToCompare
            tagsToRead.Add(New Tag With {
                .Id = item.TagId,
                .Name = item.TagName,
                .Address = item.Address,
                .DataType = item.DataType,
                .Enabled = True
            })
        Next

        Dim readReq As New BatchReadRequest With {
            .SelectedTags = tagsToRead,
            .MaxBatchSize = options.MaxComparisonSize,
            .CancellationToken = options.CancellationToken
        }

        ' Delegate live read execution to BatchReadService
        Dim batchReadResult = Await _batchReadService.ExecuteBatchReadAsync(readReq)

        result.IsCancelled = batchReadResult.IsCancelled

        ' Evaluate per-tag comparison results
        Dim liveResultMap = batchReadResult.TagResults.ToDictionary(Function(r) r.TagId, Function(r) r)

        For Each snapItem In itemsToCompare

            Dim compItem As New ValueComparisonItemResult With {
                .TagId = snapItem.TagId,
                .TagName = snapItem.TagName,
                .Address = snapItem.Address,
                .DataType = snapItem.DataType,
                .SnapshotValue = snapItem.Value,
                .SnapshotQuality = snapItem.Quality
            }

            Dim liveRes As BatchReadTagResult = Nothing
            If liveResultMap.TryGetValue(snapItem.TagId, liveRes) Then
                compItem.CurrentValue = liveRes.Value
                compItem.CurrentQuality = liveRes.Quality
                compItem.ReadDurationMs = liveRes.ReadDurationMs

                If Not liveRes.IsSuccess Then
                    compItem.IsMatch = False
                    compItem.Status = "ReadFailed"
                    compItem.ErrorMessage = liveRes.ErrorMessage
                    compItem.DifferenceText = $"Live read failed: {liveRes.ErrorMessage}"
                Else
                    Dim isMatch = ObjectsAreEqual(snapItem.Value, liveRes.Value)
                    compItem.IsMatch = isMatch
                    compItem.Status = If(isMatch, "Match", "Different")
                    compItem.DifferenceText = If(isMatch, "None", $"Snapshot: '{snapItem.Value}' -> Current: '{liveRes.Value}'")
                End If
            Else
                compItem.IsMatch = False
                compItem.Status = "MissingTag"
                compItem.ErrorMessage = "Tag was not returned in live batch read."
                compItem.DifferenceText = "Tag missing from live read."
            End If

            result.ItemResults.Add(compItem)

        Next

        result.TotalDurationMs = batchReadResult.TotalBatchDurationMs
        result.MatchCount = result.ItemResults.Where(Function(r) r.Status = "Match").Count()
        result.DifferentCount = result.ItemResults.Where(Function(r) r.Status = "Different").Count()
        result.FailedCount = result.ItemResults.Where(Function(r) r.Status = "ReadFailed" OrElse r.Status = "MissingTag").Count()

        LoggingService.Instance.LogInfo($"Value Comparison for '{result.SnapshotName}' completed: {result.MatchCount} Matches, {result.DifferentCount} Different, {result.FailedCount} Failed out of {result.TotalRequestedCount} tags in {result.TotalDurationMs} ms (Cancelled: {result.IsCancelled}).", "ValueComparisonService")

        Return result

    End Function

    ''' <summary>
    ''' Helper method for evaluating value equality between snapshot and live values.
    ''' </summary>
    Private Function ObjectsAreEqual(val1 As Object, val2 As Object) As Boolean

        If val1 Is Nothing AndAlso val2 Is Nothing Then Return True
        If val1 Is Nothing OrElse val2 Is Nothing Then Return False
        If val1.Equals(val2) Then Return True

        Return String.Equals(val1.ToString(), val2.ToString(), StringComparison.OrdinalIgnoreCase)

    End Function

End Class
