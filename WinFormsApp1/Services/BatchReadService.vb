Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 27.1: High-performance Batch Read service for reading multiple PLC tags in a single operation.
''' Reuses existing PLCConnectionManager and PLCService infrastructure without opening duplicate connections.
''' Operates asynchronously and non-blocking on background threads with per-tag result timing and cancellation support.
''' </summary>
Public Class BatchReadService

    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService

    Public Sub New(plcConnectionManager As PLCConnectionManager,
                   tagRepository As TagRepository,
                   Optional runtimeStatisticsService As RuntimeStatisticsService = Nothing)

        _plcConnectionManager = plcConnectionManager
        _tagRepository = tagRepository
        _runtimeStatisticsService = runtimeStatisticsService

    End Sub

    ''' <summary>
    ''' Executes batch reading of tags asynchronously.
    ''' Never blocks PLC monitoring or UI responsiveness. Continues reading remaining tags if an individual read fails.
    ''' </summary>
    Public Async Function ExecuteBatchReadAsync(request As BatchReadRequest) As Task(Of BatchReadResult)

        Return Await Task.Run(
            Function()
                Dim result As New BatchReadResult()

                If request Is Nothing Then
                    result.ErrorMessage = "Batch read request cannot be null."
                    Return result
                End If

                ' 1. Determine target tag list
                Dim targetTags As New List(Of Tag)()

                If request.ReadAllEnabledTags Then
                    If _tagRepository IsNot Nothing Then
                        targetTags.AddRange(_tagRepository.GetAll().Where(Function(t) t.Enabled))
                    End If
                ElseIf request.SelectedTags IsNot Nothing Then
                    targetTags.AddRange(request.SelectedTags)
                End If

                ' Filter by PLC if requested
                If request.PlcId.HasValue Then
                    targetTags = targetTags.Where(Function(t) t.PLCId.HasValue AndAlso t.PLCId.Value = request.PlcId.Value).ToList()
                End If
                If Not String.IsNullOrWhiteSpace(request.PlcName) Then
                    targetTags = targetTags.Where(Function(t) String.Equals(t.PLCName, request.PlcName, StringComparison.OrdinalIgnoreCase)).ToList()
                End If

                result.TotalRequestedCount = targetTags.Count

                If targetTags.Count = 0 Then
                    result.ErrorMessage = "No tags selected or enabled tags found for batch read."
                    Return result
                End If

                ' Validate maximum batch size limit
                Dim maxAllowed As Integer = If(request.MaxBatchSize > 0, request.MaxBatchSize, 1000)
                If targetTags.Count > maxAllowed Then
                    targetTags = targetTags.Take(maxAllowed).ToList()
                    LoggingService.Instance.LogWarning($"Batch read request contained {result.TotalRequestedCount} tags, truncated to maximum allowed size of {maxAllowed}.", "BatchReadService")
                End If

                Dim batchStopwatch As Stopwatch = Stopwatch.StartNew()

                ' 2. Sequential execution of tag reads over existing PLC connections
                For Each t In targetTags

                    ' Check for cancellation request
                    If request.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("Batch read operation cancelled by user request.", "BatchReadService")
                        Exit For
                    End If

                    Dim tagResult As New BatchReadTagResult With {
                        .TagId = t.Id,
                        .TagName = t.Name,
                        .Address = t.Address
                    }

                    ' Find active connection strictly owned by this tag's PLC (no silent fallback to arbitrary connection!)
                    Dim conn As PLCConnection = Nothing
                    Dim plcIdentifier As String = String.Empty

                    If t.PLCId.HasValue Then
                        plcIdentifier = t.PLCId.Value.ToString()
                        If _plcConnectionManager IsNot Nothing Then
                            conn = _plcConnectionManager.GetConnection(t.PLCId.Value)
                        End If
                    End If

                    If conn Is Nothing AndAlso Not String.IsNullOrWhiteSpace(t.PLCName) Then
                        plcIdentifier = t.PLCName
                        If _plcConnectionManager IsNot Nothing Then
                            conn = _plcConnectionManager.GetAllConnections().FirstOrDefault(Function(c) c.Configuration IsNot Nothing AndAlso String.Equals(c.Configuration.Name, t.PLCName, StringComparison.OrdinalIgnoreCase))
                        End If
                    End If

                    ' If tag on-object PLC metadata is missing, resolve ownership via TagRepository
                    If conn Is Nothing AndAlso _tagRepository IsNot Nothing Then
                        Dim repoTag As Tag = _tagRepository.GetById(t.Id)
                        If repoTag IsNot Nothing Then
                            If repoTag.PLCId.HasValue Then
                                plcIdentifier = repoTag.PLCId.Value.ToString()
                                conn = _plcConnectionManager.GetConnection(repoTag.PLCId.Value)
                            End If
                            If conn Is Nothing AndAlso Not String.IsNullOrWhiteSpace(repoTag.PLCName) Then
                                plcIdentifier = repoTag.PLCName
                                conn = _plcConnectionManager.GetAllConnections().FirstOrDefault(Function(c) c.Configuration IsNot Nothing AndAlso String.Equals(c.Configuration.Name, repoTag.PLCName, StringComparison.OrdinalIgnoreCase))
                            End If
                        End If
                    End If

                    ' Enforce strict PLC connection verification
                    If conn Is Nothing Then
                        tagResult.IsSuccess = False
                        tagResult.Quality = "Bad"
                        tagResult.ErrorMessage = $"No matching PLC connection configured for tag '{t.Name}' ({If(String.IsNullOrEmpty(plcIdentifier), "Unspecified PLC", plcIdentifier)})."
                        tagResult.ReadDurationMs = 0
                    ElseIf Not conn.IsConnected OrElse conn.PLCService Is Nothing Then
                        tagResult.IsSuccess = False
                        tagResult.Quality = "Bad"
                        tagResult.ErrorMessage = $"PLC connection '{If(conn.Configuration IsNot Nothing, conn.Configuration.Name, plcIdentifier)}' is not connected or unavailable."
                        tagResult.ReadDurationMs = 0
                    Else
                        Dim tagStopwatch As Stopwatch = Stopwatch.StartNew()
                        Try
                            Dim readVal = conn.PLCService.ReadTag(t)
                            tagStopwatch.Stop()

                            tagResult.Value = readVal
                            tagResult.IsSuccess = True
                            tagResult.Quality = "Good"
                            tagResult.ReadDurationMs = tagStopwatch.ElapsedMilliseconds
                        Catch ex As Exception
                            tagStopwatch.Stop()

                            tagResult.IsSuccess = False
                            tagResult.Quality = "Bad"
                            tagResult.ErrorMessage = ex.Message
                            tagResult.ReadDurationMs = tagStopwatch.ElapsedMilliseconds
                        End Try
                    End If

                    result.TagResults.Add(tagResult)

                Next

                batchStopwatch.Stop()
                result.TotalBatchDurationMs = batchStopwatch.ElapsedMilliseconds
                result.SuccessfulCount = result.TagResults.Where(Function(r) r.IsSuccess).Count()
                result.FailedCount = result.TagResults.Where(Function(r) Not r.IsSuccess).Count()

                LoggingService.Instance.LogInfo($"Batch read execution completed: {result.SuccessfulCount}/{result.TagResults.Count} tags read successfully in {result.TotalBatchDurationMs} ms (Cancelled: {result.IsCancelled}).", "BatchReadService")

                Return result

            End Function)

    End Function

End Class
