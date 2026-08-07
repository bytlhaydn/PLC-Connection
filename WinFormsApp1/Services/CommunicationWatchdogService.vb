Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Sprint 29.2: Comprehensive Communication Watchdog Service.
''' Continuously monitors PLC communication health, tracks heartbeats, detects communication timeouts and stalled states,
''' raises recovery events, and calculates a deterministic Watchdog Health Score (0-100) using existing infrastructure.
''' </summary>
Public Class CommunicationWatchdogService
    Implements IDisposable

    Private ReadOnly _plcConnectionManager As PLCConnectionManager
    Private ReadOnly _retryPolicyService As RetryPolicyService
    Private ReadOnly _communicationDiagnosticsService As CommunicationDiagnosticsService
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    Public Event WatchdogStatusChanged As EventHandler(Of PlcWatchdogStatus)
    Public Event WatchdogEventLogged As EventHandler(Of WatchdogEvent)

    Private _monitoringTask As Task
    Private _monitoringCts As CancellationTokenSource
    Private _isMonitoringActive As Boolean = False

    Private ReadOnly _missedHeartbeatMap As New Dictionary(Of Guid, Integer)()
    Private ReadOnly _stalledMap As New Dictionary(Of Guid, Boolean)()
    Private ReadOnly _lastCommTimeMap As New Dictionary(Of Guid, DateTime)()
    Private ReadOnly _eventsHistory As New List(Of WatchdogEvent)()
    Private ReadOnly _lockObj As New Object()

    Public Sub New(plcConnectionManager As PLCConnectionManager,
                   Optional retryPolicyService As RetryPolicyService = Nothing,
                   Optional communicationDiagnosticsService As CommunicationDiagnosticsService = Nothing,
                   Optional plcConfigurationRepository As PLCConfigurationRepository = Nothing)

        _plcConnectionManager = plcConnectionManager
        _retryPolicyService = retryPolicyService
        _communicationDiagnosticsService = communicationDiagnosticsService
        _plcConfigurationRepository = plcConfigurationRepository

    End Sub

    Public ReadOnly Property IsMonitoringActive As Boolean
        Get
            Return _isMonitoringActive
        End Get
    End Property

    ''' <summary>
    ''' Starts background communication watchdog monitoring asynchronously.
    ''' </summary>
    Public Sub StartMonitoring(Optional options As CommunicationWatchdogOptions = Nothing)

        SyncLock _lockObj
            If _isMonitoringActive Then Exit Sub

            If options Is Nothing Then options = New CommunicationWatchdogOptions()

            _monitoringCts = New CancellationTokenSource()
            _isMonitoringActive = True

            Dim token = _monitoringCts.Token

            _monitoringTask = Task.Run(Async Function()
                                           LoggingService.Instance.LogInfo("Communication Watchdog background monitoring started.", "CommunicationWatchdogService")
                                           While Not token.IsCancellationRequested
                                               Try
                                                   Await ExecuteWatchdogPassAsync(options)
                                                   Dim interval = Math.Max(1000, options.HeartbeatIntervalMs)
                                                   Await Task.Delay(interval, token)
                                               Catch exTask As TaskCanceledException
                                                   Exit While
                                               Catch ex As Exception
                                                   LoggingService.Instance.LogError($"Error in Communication Watchdog background loop: {ex.Message}", "CommunicationWatchdogService")
                                               End Try
                                           End While
                                           _isMonitoringActive = False
                                           LoggingService.Instance.LogInfo("Communication Watchdog background monitoring stopped.", "CommunicationWatchdogService")
                                       End Function, token)
        End SyncLock

    End Sub

    ''' <summary>
    ''' Stops background communication watchdog monitoring safely.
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
    ''' Executes a single watchdog health check pass asynchronously across all monitored PLCs.
    ''' </summary>
    Public Async Function ExecuteWatchdogPassAsync(options As CommunicationWatchdogOptions) As Task(Of CommunicationWatchdogResult)

        Return Await Task.Run(
            Function()
                Dim result As New CommunicationWatchdogResult With {
                    .IsMonitoringActive = _isMonitoringActive
                }

                If options Is Nothing Then options = New CommunicationWatchdogOptions()

                ' Determine target PLC configurations
                Dim configs As New List(Of PLCConfiguration)()

                If _plcConfigurationRepository IsNot Nothing Then
                    configs.AddRange(_plcConfigurationRepository.GetAll())
                End If

                If configs.Count = 0 AndAlso _plcConnectionManager IsNot Nothing Then
                    For Each conn In _plcConnectionManager.GetAllConnections()
                        If conn.Configuration IsNot Nothing Then configs.Add(conn.Configuration)
                    Next
                End If

                If Not String.IsNullOrWhiteSpace(options.PlcName) Then
                    configs = configs.Where(Function(c) c.Name IsNot Nothing AndAlso c.Name.IndexOf(options.PlcName, StringComparison.OrdinalIgnoreCase) >= 0).ToList()
                End If
                If options.PlcId.HasValue Then
                    configs = configs.Where(Function(c) c.Id = options.PlcId.Value).ToList()
                End If

                For Each cfg In configs

                    If options.CancellationToken.IsCancellationRequested Then
                        result.IsCancelled = True
                        Exit For
                    End If

                    Dim plcStatus As New PlcWatchdogStatus With {
                        .PlcId = cfg.Id,
                        .PlcName = If(cfg.Name, "PLC"),
                        .IpAddress = If(cfg.IPAddress, "-")
                    }

                    ' Get live connection
                    Dim liveConn As PLCConnection = Nothing
                    If _plcConnectionManager IsNot Nothing Then
                        liveConn = _plcConnectionManager.GetConnection(cfg.Id)
                    End If

                    Dim isConnected As Boolean = (liveConn IsNot Nothing AndAlso liveConn.IsConnected)

                    ' Fetch last successful communication timestamp
                    Dim lastCommTime As DateTime? = Nothing
                    If liveConn IsNot Nothing AndAlso liveConn.IsConnected Then
                        SyncLock _lockObj
                            If Not _lastCommTimeMap.ContainsKey(cfg.Id) Then
                                _lastCommTimeMap(cfg.Id) = If(liveConn.ConnectedSince.HasValue, liveConn.ConnectedSince.Value, DateTime.Now)
                            End If
                            lastCommTime = _lastCommTimeMap(cfg.Id)
                        End SyncLock
                    ElseIf cfg.IsConnected Then
                        lastCommTime = DateTime.Now
                    End If

                    Dim elapsedMs As Long = If(lastCommTime.HasValue, CLng((DateTime.Now - lastCommTime.Value).TotalMilliseconds), Long.MaxValue)
                    plcStatus.LastCommunicationTime = lastCommTime
                    plcStatus.ElapsedMsSinceLastComm = elapsedMs

                    ' Evaluate watchdog health & timeouts
                    If isConnected Then
                        If elapsedMs <= options.TimeoutThresholdMs Then
                            plcStatus.IsHealthy = True
                            plcStatus.IsStalled = False
                            plcStatus.StatusText = "Healthy"

                            SyncLock _lockObj
                                _lastCommTimeMap(cfg.Id) = DateTime.Now
                            End SyncLock

                            Dim prevMissed = GetMissedCount(cfg.Id)
                            If prevMissed > 0 Then
                                plcStatus.HasRecovered = True
                                RecordWatchdogEvent(cfg.Id, cfg.Name, "Recovered", $"Communication recovered after {prevMissed} missed heartbeats.")
                            End If

                            SetMissedCount(cfg.Id, 0)
                            SetStalled(cfg.Id, False)
                            plcStatus.MissedHeartbeatCount = 0
                        Else
                            Dim currentMissed = IncrementMissedCount(cfg.Id)
                            plcStatus.MissedHeartbeatCount = currentMissed

                            If currentMissed >= options.MaxMissedHeartbeats Then
                                plcStatus.IsHealthy = False
                                plcStatus.IsStalled = True
                                plcStatus.StatusText = "Stalled"

                                If Not GetStalled(cfg.Id) Then
                                    SetStalled(cfg.Id, True)
                                    RecordWatchdogEvent(cfg.Id, cfg.Name, "Stalled", $"Communication stalled: {currentMissed} consecutive missed heartbeats ({elapsedMs} ms elapsed).")
                                End If
                            Else
                                plcStatus.IsHealthy = True
                                plcStatus.StatusText = "Warning"
                                RecordWatchdogEvent(cfg.Id, cfg.Name, "TimeoutWarning", $"Communication timeout warning: {elapsedMs} ms elapsed since last heartbeat.")
                            End If
                        End If
                    Else
                        plcStatus.IsHealthy = False
                        plcStatus.IsStalled = True
                        plcStatus.MissedHeartbeatCount = options.MaxMissedHeartbeats
                        plcStatus.StatusText = "Disconnected"
                    End If

                    ' Deterministic Health Score Calculation (0-100)
                    ' Weightings: 50% Connection State, 30% Communication Freshness, 20% Missed Heartbeat Penalty
                    Dim connScore = If(isConnected, 100.0, 0.0)
                    Dim freshnessScore = If(elapsedMs <= options.TimeoutThresholdMs, 100.0, Math.Max(0.0, 100.0 - ((elapsedMs - options.TimeoutThresholdMs) / 100.0)))
                    Dim penaltyScore = Math.Max(0.0, 100.0 - (plcStatus.MissedHeartbeatCount * 25.0))

                    plcStatus.HealthScore = Math.Round((connScore * 0.50) + (freshnessScore * 0.30) + (penaltyScore * 0.20), 2)

                    RaiseEvent WatchdogStatusChanged(Me, plcStatus)
                    result.PlcStatuses.Add(plcStatus)

                Next

                ' Aggregate system summary
                result.TotalPlcsMonitored = result.PlcStatuses.Count
                result.HealthyPlcsCount = result.PlcStatuses.Where(Function(s) s.IsHealthy).Count()
                result.StalledPlcsCount = result.PlcStatuses.Where(Function(s) s.IsStalled).Count()
                result.DisconnectedPlcsCount = result.PlcStatuses.Where(Function(s) s.StatusText = "Disconnected").Count()

                If result.TotalPlcsMonitored > 0 Then
                    result.OverallWatchdogHealthScore = Math.Round(result.PlcStatuses.Average(Function(s) s.HealthScore), 2)
                Else
                    result.OverallWatchdogHealthScore = 100.0
                End If

                result.OverallWatchdogStatus = CommunicationWatchdogResult.MapScoreToStatus(result.OverallWatchdogHealthScore)

                SyncLock _lockObj
                    result.EventsHistory.AddRange(_eventsHistory)
                End SyncLock

                result.TotalEventsLogged = result.EventsHistory.Count
                result.SummaryText = $"Watchdog monitored {result.TotalPlcsMonitored} PLCs: {result.HealthyPlcsCount} Healthy, {result.StalledPlcsCount} Stalled, Score: {result.OverallWatchdogHealthScore:F2} ({result.OverallWatchdogStatus})."

                Return result

            End Function)

    End Function

    Private Function GetMissedCount(plcId As Guid) As Integer
        SyncLock _lockObj
            If _missedHeartbeatMap.ContainsKey(plcId) Then Return _missedHeartbeatMap(plcId)
            Return 0
        End SyncLock
    End Function

    Private Sub SetMissedCount(plcId As Guid, count As Integer)
        SyncLock _lockObj
            _missedHeartbeatMap(plcId) = count
        End SyncLock
    End Sub

    Private Function IncrementMissedCount(plcId As Guid) As Integer
        SyncLock _lockObj
            Dim cur = GetMissedCount(plcId) + 1
            _missedHeartbeatMap(plcId) = cur
            Return cur
        End SyncLock
    End Function

    Private Function GetStalled(plcId As Guid) As Boolean
        SyncLock _lockObj
            If _stalledMap.ContainsKey(plcId) Then Return _stalledMap(plcId)
            Return False
        End SyncLock
    End Function

    Private Sub SetStalled(plcId As Guid, stalled As Boolean)
        SyncLock _lockObj
            _stalledMap(plcId) = stalled
        End SyncLock
    End Sub

    Private Sub RecordWatchdogEvent(plcId As Guid, plcName As String, eventType As String, message As String)

        Dim evt As New WatchdogEvent With {
            .PlcId = plcId,
            .PlcName = plcName,
            .EventType = eventType,
            .Message = message
        }

        SyncLock _lockObj
            _eventsHistory.Add(evt)
            If _eventsHistory.Count > 1000 Then
                _eventsHistory.RemoveAt(0)
            End If
        End SyncLock

        LoggingService.Instance.LogInfo($"Watchdog Event [{eventType}] for '{plcName}': {message}", "CommunicationWatchdogService")
        RaiseEvent WatchdogEventLogged(Me, evt)

    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        StopMonitoring()
    End Sub

End Class
