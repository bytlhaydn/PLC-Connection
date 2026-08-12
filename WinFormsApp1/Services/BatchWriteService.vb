Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading.Tasks

''' <summary>
''' Sprint 27.2: High-performance Batch Write service for writing multiple PLC tags in a single operation.
''' Reuses existing PLCConnectionManager and PLCService infrastructure without opening duplicate connections.
''' Operates asynchronously and non-blocking on background threads with per-tag result timing and cancellation support.
''' Does not implement transaction or rollback behavior as specified.
''' </summary>
Public Class BatchWriteService

    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _runtimeStatisticsService As RuntimeStatisticsService

    ' Sprint 3.3A - Unified Write Engine: the actual per-item PLC write
    ' below now goes through WriteEngine instead of calling
    ' conn.PLCService.WriteTag directly, the same execution path/events/
    ' statistics PLC Monitor/Watch Write/RetryPolicyService all use.
    Private ReadOnly _writeEngine As WriteEngine

    Public Sub New(plcConnectionManager As PLCConnectionManager,
                   tagRepository As TagRepository,
                   writeEngine As WriteEngine,
                   Optional runtimeStatisticsService As RuntimeStatisticsService = Nothing)

        _plcConnectionManager = plcConnectionManager
        _tagRepository = tagRepository
        _writeEngine = writeEngine
        _runtimeStatisticsService = runtimeStatisticsService

    End Sub

    ''' <summary>
    ''' Executes batch writing of tag values asynchronously.
    ''' Never blocks PLC monitoring or UI responsiveness. Continues writing remaining tags if an individual write fails.
    ''' </summary>
    Public Async Function ExecuteBatchWriteAsync(request As BatchWriteRequest) As Task(Of BatchWriteResult)

        Return Await Task.Run(
            Async Function() As Task(Of BatchWriteResult)
                Dim result As New BatchWriteResult()

                If request Is Nothing Then
                    result.ErrorMessage = "Batch write request cannot be null."
                    Return result
                End If

                If request.Items Is Nothing OrElse request.Items.Count = 0 Then
                    result.ErrorMessage = "No tag write items provided for batch write."
                    Return result
                End If

                Dim targetItems As List(Of BatchWriteItem) = request.Items.ToList()
                result.TotalRequestedCount = targetItems.Count

                ' Validate maximum batch size limit
                Dim maxAllowed As Integer = If(request.MaxBatchSize > 0, request.MaxBatchSize, 1000)
                If targetItems.Count > maxAllowed Then
                    targetItems = targetItems.Take(maxAllowed).ToList()
                    LoggingService.Instance.LogWarning($"Batch write request contained {result.TotalRequestedCount} items, truncated to maximum allowed size of {maxAllowed}.", "BatchWriteService")
                End If

                Dim batchStopwatch As Stopwatch = Stopwatch.StartNew()

                ' Sequential execution of tag writes over existing PLC connections
                For Each item In targetItems

                    ' Check for cancellation request
                    If request.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        LoggingService.Instance.LogInfo("Batch write operation cancelled by user request.", "BatchWriteService")
                        Exit For
                    End If

                    ' Resolve target Tag instance
                    Dim targetTag As Tag = item.Tag

                    If targetTag Is Nothing AndAlso item.TagId.HasValue AndAlso _tagRepository IsNot Nothing Then
                        targetTag = _tagRepository.GetById(item.TagId.Value)
                    End If

                    If targetTag Is Nothing AndAlso Not String.IsNullOrWhiteSpace(item.TagName) AndAlso _tagRepository IsNot Nothing Then
                        targetTag = _tagRepository.GetAll().FirstOrDefault(Function(t) String.Equals(t.Name, item.TagName, StringComparison.OrdinalIgnoreCase))
                    End If

                    Dim tagResult As New BatchWriteTagResult With {
                        .ValueWritten = item.Value
                    }

                    If targetTag IsNot Nothing Then
                        tagResult.TagId = targetTag.Id
                        tagResult.TagName = targetTag.Name
                        tagResult.Address = targetTag.Address
                    Else
                        tagResult.TagName = If(item.TagName, "Unknown")
                        tagResult.IsSuccess = False
                        tagResult.ErrorMessage = "Target tag could not be found in TagRepository."
                        tagResult.WriteDurationMs = 0
                        result.TagResults.Add(tagResult)
                        Continue For
                    End If

                    ' Find active connection strictly owned by this tag's PLC (no silent fallback to arbitrary connection!)
                    Dim conn As PLCConnection = Nothing
                    Dim plcIdentifier As String = String.Empty

                    If targetTag.PLCId.HasValue Then
                        plcIdentifier = targetTag.PLCId.Value.ToString()
                        If _plcConnectionManager IsNot Nothing Then
                            conn = _plcConnectionManager.GetConnection(targetTag.PLCId.Value)
                        End If
                    End If

                    If conn Is Nothing AndAlso Not String.IsNullOrWhiteSpace(targetTag.PLCName) Then
                        plcIdentifier = targetTag.PLCName
                        If _plcConnectionManager IsNot Nothing Then
                            conn = _plcConnectionManager.GetAllConnections().FirstOrDefault(Function(c) c.Configuration IsNot Nothing AndAlso String.Equals(c.Configuration.Name, targetTag.PLCName, StringComparison.OrdinalIgnoreCase))
                        End If
                    End If

                    ' If tag on-object PLC metadata is missing, resolve ownership via TagRepository
                    If conn Is Nothing AndAlso _tagRepository IsNot Nothing Then
                        Dim repoTag As Tag = _tagRepository.GetById(targetTag.Id)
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
                        tagResult.ErrorMessage = $"No matching PLC connection configured for tag '{targetTag.Name}' ({If(String.IsNullOrEmpty(plcIdentifier), "Unspecified PLC", plcIdentifier)})."
                        tagResult.WriteDurationMs = 0
                    ElseIf Not conn.IsConnected OrElse conn.PLCService Is Nothing Then
                        tagResult.IsSuccess = False
                        tagResult.ErrorMessage = $"PLC connection '{If(conn.Configuration IsNot Nothing, conn.Configuration.Name, plcIdentifier)}' is not connected or unavailable."
                        tagResult.WriteDurationMs = 0
                    Else
                        Dim tagStopwatch As Stopwatch = Stopwatch.StartNew()

                        Dim writeResult As WriteResult = Await _writeEngine.WriteAsync(conn.PLCService, targetTag, item.Value)

                        tagStopwatch.Stop()

                        tagResult.IsSuccess = writeResult.Success
                        tagResult.ErrorMessage = writeResult.ErrorMessage
                        tagResult.WriteDurationMs = tagStopwatch.ElapsedMilliseconds
                    End If

                    result.TagResults.Add(tagResult)

                Next

                batchStopwatch.Stop()
                result.TotalBatchDurationMs = batchStopwatch.ElapsedMilliseconds
                result.SuccessfulCount = result.TagResults.Where(Function(r) r.IsSuccess).Count()
                result.FailedCount = result.TagResults.Where(Function(r) Not r.IsSuccess).Count()

                LoggingService.Instance.LogInfo($"Batch write execution completed: {result.SuccessfulCount}/{result.TagResults.Count} tags written successfully in {result.TotalBatchDurationMs} ms (Cancelled: {result.IsCancelled}).", "BatchWriteService")

                Return result

            End Function)

    End Function

End Class
