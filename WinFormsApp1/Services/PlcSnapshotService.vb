Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 27.3: Service for creating, persisting, and reading reusable PLC Snapshots.
''' Reuses existing BatchReadService for non-blocking value collection without opening duplicate connections.
''' </summary>
Public Class PlcSnapshotService

    Private ReadOnly _batchReadService As BatchReadService
    Private ReadOnly _tagRepository As TagRepository

    Public Sub New(batchReadService As BatchReadService,
                   tagRepository As TagRepository)

        _batchReadService = batchReadService
        _tagRepository = tagRepository

    End Sub

    ''' <summary>
    ''' Returns the default directory path for snapshot files.
    ''' </summary>
    Public Function GetSnapshotsDirectory() As String
        Dim dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Snapshots")
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If
        Return dir
    End Function

    ''' <summary>
    ''' Captures current values of requested tags asynchronously and saves them as a PLC Snapshot.
    ''' Reuses BatchReadService without creating secondary connections.
    ''' </summary>
    Public Async Function CreateSnapshotAsync(name As String,
                                             description As String,
                                             selectedTags As List(Of Tag),
                                             readAllEnabledTags As Boolean,
                                             plcId As Guid?,
                                             plcName As String,
                                             Optional maxSnapshotSize As Integer = 1000,
                                             Optional cancellationToken As CancellationToken = Nothing,
                                             Optional saveDirectory As String = Nothing) As Task(Of PlcSnapshot)

        If _batchReadService Is Nothing Then
            Throw New InvalidOperationException("BatchReadService is not initialized.")
        End If

        Dim readReq As New BatchReadRequest With {
            .SelectedTags = If(selectedTags, New List(Of Tag)()),
            .ReadAllEnabledTags = readAllEnabledTags,
            .PlcId = plcId,
            .PlcName = plcName,
            .MaxBatchSize = maxSnapshotSize,
            .CancellationToken = cancellationToken
        }

        Dim batchResult = Await _batchReadService.ExecuteBatchReadAsync(readReq)

        Dim snapshotName = If(String.IsNullOrWhiteSpace(name), $"Snapshot_{DateTime.Now:yyyyMMdd_HHmmss}", name.Trim())

        Dim snapshot As New PlcSnapshot With {
            .Name = snapshotName,
            .Description = description,
            .CreatedAt = DateTime.Now,
            .PlcId = plcId,
            .PlcName = plcName,
            .TotalTagCount = batchResult.TotalRequestedCount,
            .SuccessfulCount = batchResult.SuccessfulCount,
            .FailedCount = batchResult.FailedCount,
            .TotalDurationMs = batchResult.TotalBatchDurationMs
        }

        ' Map batch read tag results to snapshot items
        For Each tr In batchResult.TagResults
            Dim tagObj As Tag = Nothing
            If _tagRepository IsNot Nothing Then
                tagObj = _tagRepository.GetById(tr.TagId)
            End If

            Dim item As New PlcSnapshotItem With {
                .TagId = tr.TagId,
                .TagName = tr.TagName,
                .Address = tr.Address,
                .DataType = If(tagObj?.DataType, "INT"),
                .Value = tr.Value,
                .Quality = tr.Quality,
                .IsSuccess = tr.IsSuccess,
                .ErrorMessage = tr.ErrorMessage,
                .ReadDurationMs = tr.ReadDurationMs
            }

            snapshot.Items.Add(item)
        Next

        ' Resolve file path and persist JSON
        Dim targetDir = saveDirectory
        If String.IsNullOrWhiteSpace(targetDir) Then
            targetDir = GetSnapshotsDirectory()
        End If

        Dim safeName = snapshotName.Replace(" ", "_").Replace(":", "-").Replace("/", "-").Replace("\", "-")
        Dim fileName = $"{safeName}_{snapshot.SnapshotId.ToString("N").Substring(0, 8)}.json"
        Dim filePath = Path.Combine(targetDir, fileName)

        snapshot.SaveToFile(filePath)

        LoggingService.Instance.LogInfo($"PLC Snapshot '{snapshot.Name}' created successfully: {snapshot.SuccessfulCount}/{snapshot.TotalTagCount} tags saved to {filePath} in {snapshot.TotalDurationMs} ms.", "PlcSnapshotService")

        Return snapshot

    End Function

    ''' <summary>
    ''' Loads a snapshot from a JSON file.
    ''' </summary>
    Public Function LoadSnapshotFromFile(filePath As String) As PlcSnapshot
        Return PlcSnapshot.LoadFromFile(filePath)
    End Function

    ''' <summary>
    ''' Lists all saved snapshot files from the specified directory (or default directory).
    ''' </summary>
    Public Function GetAllSnapshots(Optional directoryPath As String = Nothing) As List(Of PlcSnapshot)
        Dim snapshots As New List(Of PlcSnapshot)()
        Dim dir = If(String.IsNullOrWhiteSpace(directoryPath), GetSnapshotsDirectory(), directoryPath)

        If Not Directory.Exists(dir) Then Return snapshots

        For Each file In Directory.GetFiles(dir, "*.json")
            Try
                Dim snap = PlcSnapshot.LoadFromFile(file)
                If snap IsNot Nothing Then
                    snapshots.Add(snap)
                End If
            Catch ex As Exception
                LoggingService.Instance.LogException(ex, "PlcSnapshotService")
            End Try
        Next

        Return snapshots.OrderByDescending(Function(s) s.CreatedAt).ToList()
    End Function

End Class
