' Owns and manages an independent polling session per connected PLC. Each
' PLCPollingSession gets its own brand-new PollingService instance - never
' shared, never restarted/reused - so PollingService's own internal state
' (its own System.Windows.Forms.Timer, no Shared/static state) guarantees
' stopping one PLC's polling cannot touch another's. This class itself
' holds no Shared/static state either - Form1 owns exactly one
' PLCPollingManager instance and injects it wherever needed, the same
' ownership pattern already used for PLCConnectionManager.
'
' Deliberately does not read/write any Tag or call ReadAllTags/
' ProcessWriteQueue - PollRequested is intentionally left with no
' subscriber this sprint, since assigning Tags to a specific PLC is
' Sprint 14.7's job. Reuses PLCConnectionManager (Sprint 14.5) to check
' connection state rather than tracking that separately.
Public Class PLCPollingManager

    ' Bug fix: raised at the exact two points _sessions already changes (a
    ' genuine new session, a genuine stop) - never on the "already
    ' running"/"no session" no-op branches. Same no-new-tracking rule as
    ' PLCConnectionManager.Connected/Disconnected - only announces that
    ' GetPollingSessions() now returns something different.
    Public Event PollingStarted(plcId As Guid)
    Public Event PollingStopped(plcId As Guid)

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _sessions As New Dictionary(Of Guid, PLCPollingSession)
    Private ReadOnly _lock As New Object()

    Public Sub New(connectionManager As PLCConnectionManager)

        _connectionManager = connectionManager

    End Sub

    ' Starts polling for the PLC identified by plcId, at intervalMs
    ' (default 1000, matching PollingService's own default). Returns True
    ' if polling ends up running - whether it was just started now, or was
    ' already running (treated as success, not an error, mirroring
    ' PLCConnectionManager.Connect()'s handling of an already-connected
    ' PLC). Returns False only for a genuine failure: the PLC isn't
    ' connected, or starting the session itself failed.
    Public Function StartPolling(plcId As Guid, Optional intervalMs As Integer = 1000) As Boolean

        ' Polling may only start if the PLC is connected - reuses
        ' PLCConnectionManager.IsConnected() rather than tracking
        ' connection state a second time.
        If Not _connectionManager.IsConnected(plcId) Then

            LoggingService.Instance.LogError($"Polling start failed - PLC ({plcId}) is not connected.", "PLCPollingManager")
            Return False

        End If

        Dim existingSession As PLCPollingSession = Nothing
        SyncLock _lock
            _sessions.TryGetValue(plcId, existingSession)
        End SyncLock

        If existingSession IsNot Nothing AndAlso existingSession.IsRunning Then

            LoggingService.Instance.LogWarning($"Polling already running for PLC ({plcId}).", "PLCPollingManager")
            Return True

        End If

        Try

            ' Every PLC gets its own PollingService - a fresh instance per
            ' session, never restarted or reused from a previous session
            ' for this or any other PLC.
            Dim service As New PollingService()
            service.Interval = intervalMs
            service.Start()

            Dim session As New PLCPollingSession With {
                .PLCId = plcId,
                .PollingService = service,
                .Interval = intervalMs,
                .IsRunning = True,
                .StartedAt = DateTime.Now
            }

            SyncLock _lock
                _sessions(plcId) = session
            End SyncLock

            LoggingService.Instance.LogInfo($"Polling started for PLC ({plcId}) at {intervalMs} ms.", "PLCPollingManager")

            RaiseEvent PollingStarted(plcId)

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Polling start failed for PLC ({plcId}): {ex.Message}", "PLCPollingManager")
            Return False

        End Try

    End Function

    ' Stops polling for the PLC identified by plcId, if a session exists.
    ' Returns False (never throws) if there was no session - "Polling not
    ' found" is handled as a harmless no-op, not an error.
    Public Function StopPolling(plcId As Guid) As Boolean

        Dim session As PLCPollingSession = GetPolling(plcId)

        If session Is Nothing Then
            Return False
        End If

        Try

            session.PollingService.Stop()

            LoggingService.Instance.LogInfo($"Polling stopped for PLC ({plcId}).", "PLCPollingManager")

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Polling stop failed for PLC ({plcId}): {ex.Message}", "PLCPollingManager")
            Return False

        Finally

            ' Always cleared and removed, even if Stop() itself threw -
            ' mirrors PLCConnectionManager.Disconnect()'s guarantee that a
            ' half-torn-down session is never left looking "still
            ' running." The session is removed rather than reused later -
            ' a later StartPolling() for the same PLC always creates a
            ' brand new PollingService.
            session.IsRunning = False
            session.StartedAt = Nothing

            SyncLock _lock
                _sessions.Remove(plcId)
            End SyncLock

            RaiseEvent PollingStopped(plcId)

        End Try

    End Function

    Public Sub StopAll()

        Dim plcIds As List(Of Guid)
        SyncLock _lock
            plcIds = New List(Of Guid)(_sessions.Keys)
        End SyncLock

        For Each plcId As Guid In plcIds
            StopPolling(plcId)
        Next

    End Sub

    Public Function GetPolling(plcId As Guid) As PLCPollingSession

        SyncLock _lock
            Dim session As PLCPollingSession = Nothing
            If _sessions.TryGetValue(plcId, session) Then
                Return session
            End If
            Return Nothing
        End SyncLock

    End Function

    Public Function IsPolling(plcId As Guid) As Boolean

        Dim session As PLCPollingSession = GetPolling(plcId)

        Return session IsNot Nothing AndAlso session.IsRunning

    End Function

    Public Function GetPollingSessions() As IReadOnlyList(Of PLCPollingSession)

        SyncLock _lock
            Return New List(Of PLCPollingSession)(_sessions.Values).AsReadOnly()
        End SyncLock

    End Function

End Class
