Imports System.Diagnostics

' Sprint 15.1: aggregates counters that already exist across six other
' places into one DashboardOverview snapshot. Owns no state of its own,
' caches nothing, and never performs PLC communication - every number
' here is read from a source that was already computing it for some
' other page (PLCManagerControl, Tag Manager, AlarmControl,
' DiagnosticsControl). Each data source is read inside its own Try/Catch
' so one missing/broken source (a repository, a manager, DiagnosticsControl
' itself) never prevents the rest of the overview from being built - a
' failed section simply leaves its DashboardOverview fields at their
' default (0 / Nothing), which the UI renders as "0"/"N/A".
Public Class DashboardService

    ' Bug fix: relays PLCConnectionManager.Connected/Disconnected and
    ' PLCPollingManager.PollingStarted/PollingStopped as a single signal -
    ' carries no data of its own and triggers no aggregation here.
    ' DashboardControl still calls BuildOverview() itself on every firing,
    ' the exact same method "Refresh Dashboard" already calls - this event
    ' only tells it when to do so automatically instead of only on a manual
    ' click.
    Public Event OverviewChanged()

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _configurationRepository As PLCConfigurationRepository
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService
    Private ReadOnly _diagnosticsControl As DiagnosticsControl
    Private ReadOnly _tagManagerControl As TagManagerControl

    ' Root-cause finding: PLCManagerControl connects through
    ' PLCConnectionManager/PLCPollingManager (counted above), but Form1's
    ' own main Connect button and PLCMonitorControl both connect through
    ' this same shared legacy plcService/pollingService pair directly -
    ' neither ever registers with PLCConnectionManager, so a PLC connected
    ' that way was invisible to ConnectionCount()/GetPollingSessions().
    ' plcService/pollingService were already reused here for ActiveAlarmCount
    ' - pollingService is now injected too, matching it.
    '
    ' Live Dashboard: tagManagerControl is injected purely for its
    ' TagsChanged event (Tag Count Changed) - BuildOverview() itself still
    ' reads Tag counts only from _tagRepository, never from
    ' TagManagerControl, so no duplicate Tag tracking is introduced.
    Public Sub New(connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   configurationRepository As PLCConfigurationRepository,
                   tagRepository As TagRepository,
                   plcService As PLCService,
                   pollingService As PollingService,
                   diagnosticsControl As DiagnosticsControl,
                   tagManagerControl As TagManagerControl)

        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _configurationRepository = configurationRepository
        _tagRepository = tagRepository
        _plcService = plcService
        _pollingService = pollingService
        _diagnosticsControl = diagnosticsControl
        _tagManagerControl = tagManagerControl

        AddHandler _connectionManager.Connected, AddressOf OnPlcStateChanged
        AddHandler _connectionManager.Disconnected, AddressOf OnPlcStateChanged
        AddHandler _pollingManager.PollingStarted, AddressOf OnPlcStateChanged
        AddHandler _pollingManager.PollingStopped, AddressOf OnPlcStateChanged

        AddHandler _plcService.Connected, AddressOf OnLegacyPlcStateChanged
        AddHandler _plcService.Disconnected, AddressOf OnLegacyPlcStateChanged
        AddHandler _pollingService.Started, AddressOf OnLegacyPlcStateChanged
        AddHandler _pollingService.Stopped, AddressOf OnLegacyPlcStateChanged

        AddHandler _diagnosticsControl.ReadStatisticsChanged, AddressOf OnLegacyPlcStateChanged
        AddHandler _diagnosticsControl.WriteStatisticsChanged, AddressOf OnLegacyPlcStateChanged
        AddHandler _diagnosticsControl.CommunicationErrorChanged, AddressOf OnLegacyPlcStateChanged

        AddHandler _plcService.AlarmRaised, AddressOf OnAlarmStateChanged
        AddHandler _plcService.AlarmCleared, AddressOf OnAlarmStateChanged

        AddHandler _tagManagerControl.TagsChanged, AddressOf OnLegacyPlcStateChanged

    End Sub

    Private Sub OnPlcStateChanged(plcId As Guid)

        RaiseEvent OverviewChanged()

    End Sub

    Private Sub OnLegacyPlcStateChanged()

        RaiseEvent OverviewChanged()

    End Sub

    Private Sub OnAlarmStateChanged(alarm As PLCAlarm)

        RaiseEvent OverviewChanged()

    End Sub

    Public Function BuildOverview() As DashboardOverview

        Dim overview As New DashboardOverview()

        Try

            Dim totalPlcs As Integer = _configurationRepository.Count()
            Dim connectedPlcs As Integer = _connectionManager.ConnectionCount()
            Dim pollingPlcs As Integer = _pollingManager.GetPollingSessions().Count

            ' Bug fix (double-counted Connected PLCs): PLCMonitorControl's
            ' ConnectToPLC and Form1's AttemptAutomaticReconnect now register
            ' the legacy shared plcService with _connectionManager (PLC
            ' Monitor / PLC Manager Connection Sync fix), so a connection
            ' made through that pipeline can already be included in
            ' ConnectionCount() above. The "legacy pipeline" compensation
            ' below only adds +1 when plcService's own connection is NOT
            ' already one of _connectionManager's tracked connections -
            ' otherwise a single real connection was being counted twice,
            ' inflating the Dashboard's Connected PLCs card by one.
            Dim legacyAlreadyTracked As Boolean = False

            If _plcService IsNot Nothing Then

                For Each trackedConnection As PLCConnection In _connectionManager.GetAllConnections()

                    If trackedConnection.PLCService Is _plcService Then
                        legacyAlreadyTracked = True
                        Exit For
                    End If

                Next

            End If

            If _plcService IsNot Nothing AndAlso _plcService.IsConnected AndAlso Not legacyAlreadyTracked Then
                connectedPlcs += 1
            End If

            If _pollingService IsNot Nothing AndAlso _pollingService.IsRunning Then
                pollingPlcs += 1
            End If

            overview.TotalPLCs = totalPlcs
            overview.ConnectedPLCs = connectedPlcs
            overview.DisconnectedPLCs = Math.Max(0, totalPlcs - connectedPlcs)
            overview.PollingPLCs = pollingPlcs

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed - PLC data unavailable: {ex.Message}", "DashboardService")

        End Try

        Try

            overview.TotalTags = _tagRepository.Count()
            overview.AssignedTags = _tagRepository.GetAssignedTags().Count
            overview.UnassignedTags = _tagRepository.GetUnassignedTags().Count

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed - Tag data unavailable: {ex.Message}", "DashboardService")

        End Try

        Try

            overview.ActiveAlarms = If(_plcService IsNot Nothing, _plcService.ActiveAlarmCount, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed - alarm data unavailable: {ex.Message}", "DashboardService")

        End Try

        Try

            overview.CommunicationErrors = If(_diagnosticsControl IsNot Nothing, _diagnosticsControl.TotalCommunicationErrors, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed - communication error data unavailable: {ex.Message}", "DashboardService")

        End Try

        Try

            ' Reuses the process's own start time - the application's
            ' actual start time - rather than introducing a new Stopwatch
            ' or Timer just to measure uptime.
            overview.ApplicationUptime = DateTime.Now - Process.GetCurrentProcess().StartTime

        Catch ex As Exception

            LoggingService.Instance.LogError($"Dashboard refresh failed - uptime unavailable: {ex.Message}", "DashboardService")

        End Try

        LoggingService.Instance.LogInfo("Dashboard refreshed.", "DashboardService")

        Return overview

    End Function

End Class
