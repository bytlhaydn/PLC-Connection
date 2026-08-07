Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 29.5: Comprehensive Memory Optimization Service.
''' Monitors managed heap, process Working Set, private memory, and GC collection statistics (Gen0, Gen1, Gen2).
''' Detects memory pressure at warning and critical thresholds and calculates a deterministic Memory Health Score (0-100)
''' without forcing garbage collection or interfering with PLC communication.
''' </summary>
Public Class MemoryOptimizationService
    Implements IDisposable

    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _threadSafetyService As ThreadSafetyService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _globalExceptionHandler As GlobalExceptionHandler
    Private ReadOnly _plcConnectionManager As PLCConnectionManager

    Private _monitoringTask As Task
    Private _monitoringCts As CancellationTokenSource
    Private _isMonitoringActive As Boolean = False

    Private ReadOnly _memoryEventsHistory As New List(Of MemoryEvent)()
    Private ReadOnly _lockObj As New Object()

    Public Sub New(Optional runtimeStatisticsRepository As RuntimeStatisticsRepository = Nothing,
                   Optional threadSafetyService As ThreadSafetyService = Nothing,
                   Optional loggingService As LoggingService = Nothing,
                   Optional globalExceptionHandler As GlobalExceptionHandler = Nothing,
                   Optional plcConnectionManager As PLCConnectionManager = Nothing)

        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _threadSafetyService = threadSafetyService
        _loggingService = If(loggingService, LoggingService.Instance)
        _globalExceptionHandler = globalExceptionHandler
        _plcConnectionManager = plcConnectionManager

    End Sub

    Public ReadOnly Property IsMonitoringActive As Boolean
        Get
            Return _isMonitoringActive
        End Get
    End Property

    ''' <summary>
    ''' Starts background memory optimization monitoring asynchronously.
    ''' </summary>
    Public Sub StartMonitoring(Optional options As MemoryOptimizationOptions = Nothing)

        SyncLock _lockObj
            If _isMonitoringActive Then Exit Sub

            If options Is Nothing Then options = New MemoryOptimizationOptions()

            _monitoringCts = New CancellationTokenSource()
            _isMonitoringActive = True

            Dim token = _monitoringCts.Token

            _monitoringTask = Task.Run(Async Function()
                                           LoggingService.Instance.LogInfo("Memory Optimization background monitoring started.", "MemoryOptimizationService")
                                           While Not token.IsCancellationRequested
                                               Try
                                                   Await ExecuteMemoryAuditAsync(options)
                                                   Dim interval = Math.Max(1000, options.MonitoringIntervalMs)
                                                   Await Task.Delay(interval, token)
                                               Catch exTask As TaskCanceledException
                                                   Exit While
                                               Catch ex As Exception
                                                   LoggingService.Instance.LogError($"Error in Memory Optimization background loop: {ex.Message}", "MemoryOptimizationService")
                                               End Try
                                           End While
                                           _isMonitoringActive = False
                                           LoggingService.Instance.LogInfo("Memory Optimization background monitoring stopped.", "MemoryOptimizationService")
                                       End Function, token)
        End SyncLock

    End Sub

    ''' <summary>
    ''' Stops background memory optimization monitoring safely.
    ''' </summary>
    Public Sub StopMonitoring()

        SyncLock _lockObj
            If Not _isMonitoringActive Then Exit Sub

            If _monitoringCts IsNot Nothing Then
                _monitoringCts.Cancel()
                _monitoringCts.Dispose()
                _monitoringCts = Nothing
            End If

            _isMonitoringActive = False
        End SyncLock

    End Sub

    ''' <summary>
    ''' Executes a single memory audit pass asynchronously across managed heap, process working set, and GC counters.
    ''' Never forces garbage collection.
    ''' </summary>
    Public Async Function ExecuteMemoryAuditAsync(options As MemoryOptimizationOptions) As Task(Of MemoryOptimizationResult)

        Return Await Task.Run(
            Function()
                Dim result As New MemoryOptimizationResult With {
                    .IsMonitoringActive = _isMonitoringActive
                }

                If options Is Nothing Then options = New MemoryOptimizationOptions()

                ' 1. Measure process memory utilization (without calling GC.Collect)
                Dim proc = Process.GetCurrentProcess()
                proc.Refresh()

                result.WorkingSetMB = Math.Round(proc.WorkingSet64 / 1024.0 / 1024.0, 2)
                result.PrivateMemoryMB = Math.Round(proc.PrivateMemorySize64 / 1024.0 / 1024.0, 2)
                result.ManagedHeapMB = Math.Round(GC.GetTotalMemory(False) / 1024.0 / 1024.0, 2)

                ' 2. Query GC collection counts
                result.Gen0Collections = GC.CollectionCount(0)
                result.Gen1Collections = GC.CollectionCount(1)
                result.Gen2Collections = GC.CollectionCount(2)

                ' 3. Memory Pressure Detection
                If result.WorkingSetMB >= options.MemoryCriticalMB OrElse result.ManagedHeapMB >= options.MemoryCriticalMB Then
                    result.IsMemoryPressureDetected = True
                    result.PressureLevel = "Critical"
                    RecordMemoryEvent("MemoryCritical", $"Critical memory pressure detected: Working Set {result.WorkingSetMB} MB, Managed Heap {result.ManagedHeapMB} MB (Critical threshold {options.MemoryCriticalMB} MB).", result.WorkingSetMB)
                ElseIf result.WorkingSetMB >= options.MemoryWarningMB OrElse result.ManagedHeapMB >= options.MemoryWarningMB Then
                    result.IsMemoryPressureDetected = True
                    result.PressureLevel = "Warning"
                    RecordMemoryEvent("MemoryWarning", $"Memory pressure warning: Working Set {result.WorkingSetMB} MB, Managed Heap {result.ManagedHeapMB} MB (Warning threshold {options.MemoryWarningMB} MB).", result.WorkingSetMB)
                Else
                    result.IsMemoryPressureDetected = False
                    result.PressureLevel = "Normal"
                End If

                ' 4. Deterministic Memory Health Score Calculation (0-100)
                ' Weightings: 40% Managed Heap Health, 40% Working Set Health, 20% GC Collection Health
                Dim heapScore = If(result.ManagedHeapMB <= options.MemoryWarningMB, 100.0, Math.Max(0.0, 100.0 - ((result.ManagedHeapMB - options.MemoryWarningMB) / 2.0)))
                Dim wsScore = If(result.WorkingSetMB <= options.MemoryWarningMB, 100.0, Math.Max(0.0, 100.0 - ((result.WorkingSetMB - options.MemoryWarningMB) / 2.5)))
                Dim gcScore = Math.Max(0.0, 100.0 - (result.Gen2Collections * 2.0))

                result.OverallMemoryHealthScore = Math.Round((heapScore * 0.40) + (wsScore * 0.40) + (gcScore * 0.20), 2)
                result.OverallMemoryHealthStatus = MemoryOptimizationResult.MapScoreToStatus(result.OverallMemoryHealthScore)
                result.SummaryText = $"Memory Audit: Managed Heap {result.ManagedHeapMB} MB, Working Set {result.WorkingSetMB} MB, Private Mem {result.PrivateMemoryMB} MB, GC Gen2: {result.Gen2Collections}, Score: {result.OverallMemoryHealthScore:F2} ({result.OverallMemoryHealthStatus})."

                SyncLock _lockObj
                    result.MemoryEvents.AddRange(_memoryEventsHistory)
                End SyncLock

                LoggingService.Instance.LogInfo($"Memory Audit completed: {result.SummaryText}", "MemoryOptimizationService")

                Return result

            End Function)

    End Function

    Private Sub RecordMemoryEvent(eventType As String, message As String, usageMB As Double)

        Dim evt As New MemoryEvent With {
            .EventType = eventType,
            .Message = message,
            .MemoryUsageMB = usageMB
        }

        SyncLock _lockObj
            _memoryEventsHistory.Add(evt)
            If _memoryEventsHistory.Count > 1000 Then
                _memoryEventsHistory.RemoveAt(0)
            End If
        End SyncLock

    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        StopMonitoring()
    End Sub

End Class
