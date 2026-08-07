' Sprint 14.8: builds a read-only status snapshot of every configured PLC
' by reading PLCConfigurationRepository/PLCConnectionManager/
' PLCPollingManager/TagRepository - it owns no state of its own and
' caches nothing, so every call reflects those four sources' exact
' current state at the moment it's called. Never reconnects, never
' starts/stops polling, never touches TIA Portal.
Public Class PLCStatusService

    Private ReadOnly _configurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _tagRepository As TagRepository

    Public Sub New(configurationRepository As PLCConfigurationRepository,
                   connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   tagRepository As TagRepository)

        _configurationRepository = configurationRepository
        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _tagRepository = tagRepository

    End Sub

    ' Builds one PLCStatusInfo per configured PLC and rolls up the summary
    ' counts (PLCCount/ConnectedCount/DisconnectedCount/PollingCount/
    ' FaultCount) in the same pass - no separate/duplicated counting logic.
    Public Function BuildStatusReport() As PLCStatusReport

        Dim report As New PLCStatusReport()

        Try

            For Each configuration As PLCConfiguration In _configurationRepository.GetAll()

                Dim status As PLCStatusInfo = BuildStatus(configuration)

                report.Statuses.Add(status)
                report.PLCCount += 1

                Select Case status.ConnectionStatus

                    Case "Connected"
                        report.ConnectedCount += 1

                    Case "Fault"
                        report.FaultCount += 1

                    Case Else
                        report.DisconnectedCount += 1

                End Select

                If status.PollingStatus = "Polling" Then
                    report.PollingCount += 1
                End If

            Next

            LoggingService.Instance.LogInfo(
                $"PLC status report generated: {report.PLCCount} PLC(s), {report.ConnectedCount} connected, {report.PollingCount} polling, {report.FaultCount} fault.",
                "PLCStatusService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Status refresh failed: {ex.Message}", "PLCStatusService")

        End Try

        Return report

    End Function

    ' Status for a single PLC, identified by plcId. Returns Nothing (never
    ' throws) if no configuration exists for that Id - a repository lookup
    ' failure, not a crash.
    Public Function GetStatus(plcId As Guid) As PLCStatusInfo

        Dim configuration As PLCConfiguration = _configurationRepository.GetById(plcId)

        If configuration Is Nothing Then

            LoggingService.Instance.LogError($"Status lookup failed - PLC configuration not found ({plcId}).", "PLCStatusService")
            Return Nothing

        End If

        Return BuildStatus(configuration)

    End Function

    Private Function BuildStatus(configuration As PLCConfiguration) As PLCStatusInfo

        Dim status As New PLCStatusInfo With {
            .PLCId = configuration.Id,
            .PLCName = configuration.Name
        }

        Try

            Dim connection As PLCConnection = _connectionManager.GetConnection(configuration.Id)
            Dim isConnected As Boolean = _connectionManager.IsConnected(configuration.Id)
            Dim isPolling As Boolean = _pollingManager.IsPolling(configuration.Id)
            Dim session As PLCPollingSession = _pollingManager.GetPolling(configuration.Id)

            ' PLCPollingManager.StartPolling() refuses to start unless the
            ' PLC is already connected, so a polling session found without
            ' a live connection behind it means the connection dropped out
            ' from under active polling - the "Fault" case Sprint 14.9
            ' (Connection Recovery) will need to detect and react to.
            If isPolling AndAlso Not isConnected Then

                status.ConnectionStatus = "Fault"
                status.PollingStatus = "Polling"

            ElseIf isConnected Then

                status.ConnectionStatus = "Connected"
                status.PollingStatus = If(isPolling, "Polling", "Not Polling")

            Else

                ' PLCConnectionManager.Connect() is synchronous, so by the
                ' time BuildStatusReport() ever observes a PLC's state, any
                ' connection attempt has already finished (succeeded or
                ' failed) - there is no persisted "connection in progress"
                ' state to read yet, so "Connecting" is a defined value
                ' this sprint's synchronous Connect() never actually
                ' produces.
                status.ConnectionStatus = "Disconnected"
                status.PollingStatus = "Not Polling"

            End If

            status.Uptime = If(connection IsNot Nothing AndAlso connection.ConnectedSince.HasValue,
                                CType(DateTime.Now - connection.ConnectedSince.Value, TimeSpan?),
                                Nothing)

            status.PollingInterval = If(session IsNot Nothing, session.Interval, CType(Nothing, Integer?))

            status.TagCount = _tagRepository.Count()
            status.AssignedTagCount = _tagRepository.GetTagsForPLC(configuration.Id).Count

            ' No per-PLC read/write/error timestamps exist anywhere in the
            ' app yet (PLCService only tracks communication latency, not
            ' read/write/error timestamps), and this sprint may not modify
            ' PLCService or introduce a new error log - left as Nothing so
            ' the dashboard shows "N/A" instead of fabricating data.
            status.LastReadTime = Nothing
            status.LastWriteTime = Nothing
            status.LastError = Nothing
            status.LastErrorTime = Nothing

        Catch ex As Exception

            LoggingService.Instance.LogError($"Status lookup failed for '{configuration.Name}': {ex.Message}", "PLCStatusService")

            status.ConnectionStatus = "Fault"
            status.PollingStatus = "Not Polling"

        End Try

        Return status

    End Function

End Class
