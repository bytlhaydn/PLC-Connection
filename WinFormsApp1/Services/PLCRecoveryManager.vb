' Sprint 14.9: automatic, independent connection recovery for every
' connected PLC. Owns one PLCRecoverySession per PLC in a private
' Dictionary(Of Guid, PLCRecoverySession) - the same one-dictionary-per-
' manager ownership pattern already used by PLCConnectionManager/
' PLCPollingManager. Reuses PLCConnectionManager.Connect() itself to
' perform the actual reconnect (the exact same call a manual "Connect"
' button already makes) and reuses PLCSettings.MaxReconnectAttempts/
' ReconnectDelaySeconds - the same retry count/delay already used by
' Form1's own single-PLC AttemptAutomaticReconnect() - so no second retry
' algorithm exists anywhere in the app.
'
' Detection: a lightweight internal Timer (mirroring the Timer
' PollingService already uses for its own ticks) scans every currently
' tracked PLCConnection once per tick. PLCConnectionManager.IsConnected()
' only reflects the IsConnected flag Connect()/Disconnect() set
' explicitly - it never notices a silent communication failure on its
' own. The underlying PLCConnection.PLCService.IsConnected reads the live
' S7.Net socket state directly, so comparing the two - "still marked
' connected, but the live socket says otherwise" - is exactly "a
' connected PLC lost communication" without requiring any change to
' PLCConnectionManager, PLCService, or the polling pipeline. This Timer
' only ever triggers StartRecovery(); the actual retry work for each PLC
' still runs on its own dedicated background Task with its own attempt
' counter and delay, so one PLC's recovery can never block or share a
' timer with another's.
Public Class PLCRecoveryManager

    ' Sprint 21.5: three additive notification hooks at points this class
    ' already reaches on its own - the Watchdog's existing "still marked
    ' connected but the live socket disagrees" detection, and RunRecovery's
    ' existing recovered/not-recovered outcome branches. No detection or
    ' retry logic changes; these only announce a decision already made.
    Public Event ConnectionLost(plcId As Guid)
    Public Event RecoverySucceeded(plcId As Guid)
    Public Event RecoveryFailed(plcId As Guid, errorMessage As String)

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _pollingManager As PLCPollingManager
    Private ReadOnly _settingsService As SettingsService

    Private ReadOnly _sessions As New Dictionary(Of Guid, PLCRecoverySession)
    Private ReadOnly _cancellationTokens As New Dictionary(Of Guid, Threading.CancellationTokenSource)
    Private ReadOnly _lock As New Object()

    Private ReadOnly _watchdog As New Timer()

    Public Sub New(connectionManager As PLCConnectionManager,
                   pollingManager As PLCPollingManager,
                   settingsService As SettingsService)

        _connectionManager = connectionManager
        _pollingManager = pollingManager
        _settingsService = settingsService

        _watchdog.Interval = 2000
        AddHandler _watchdog.Tick, AddressOf Watchdog_Tick
        _watchdog.Start()

    End Sub

    ' Detection only - never performs a reconnect itself, only decides
    ' whether StartRecovery() should be called for a given PLC.
    Private Sub Watchdog_Tick(sender As Object, e As EventArgs)

        For Each connection As PLCConnection In _connectionManager.GetAllConnections()

            Try

                If connection.Configuration Is Nothing Then
                    Continue For
                End If

                Dim plcId As Guid = connection.Configuration.Id

                ' PLC Monitor / PLC Manager Connection Sync fix: an
                ' externally managed connection (PLCConnectionManager.
                ' RegisterExternalConnection) is a PLCService another page
                ' already owns and reconnects on its own (PLCMonitorControl's
                ' _plcService, recovered by Form1's existing
                ' AttemptAutomaticReconnect on the shared plcService object).
                ' StartRecovery's own RunRecovery always reconnects via
                ' _connectionManager.Connect(plcId), which creates a brand
                ' new PLCService - racing that against the owning page's own
                ' reconnect of its own PLCService would leave two separate,
                ' independently-connected PLCService instances for the same
                ' physical PLC. Skipping here leaves recovery entirely to
                ' whichever page registered the connection, exactly as
                ' before RegisterExternalConnection existed.
                If connection.IsConnected AndAlso
                   connection.PLCService IsNot Nothing AndAlso
                   Not connection.PLCService.IsConnected AndAlso
                   Not connection.IsExternallyManaged AndAlso
                   Not IsRecovering(plcId) Then

                    RaiseEvent ConnectionLost(plcId)
                    StartRecovery(plcId)

                End If

            Catch ex As Exception

                LoggingService.Instance.LogError($"Recovery watchdog error: {ex.Message}", "PLCRecoveryManager")

            End Try

        Next

    End Sub

    ' Starts recovery for the PLC identified by plcId. Returns True if
    ' recovery ends up running - whether it was just started now, or was
    ' already running (treated as success, not an error, mirroring
    ' PLCConnectionManager.Connect()'s handling of an already-connected
    ' PLC). Returns False only for a genuine failure: no connection is
    ' being tracked for this PLC at all.
    Public Function StartRecovery(plcId As Guid) As Boolean

        If IsRecovering(plcId) Then

            LoggingService.Instance.LogWarning($"Recovery already running ({plcId}).", "PLCRecoveryManager")
            Return True

        End If

        Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

        If connection Is Nothing OrElse connection.Configuration Is Nothing Then

            LoggingService.Instance.LogError($"Recovery start failed - no tracked connection for PLC ({plcId}).", "PLCRecoveryManager")
            Return False

        End If

        Dim plcName As String = connection.Configuration.Name

        ' Captured before recovery begins so polling can be restarted
        ' afterwards only if it was actually running before the failure.
        Dim wasPolling As Boolean = _pollingManager.IsPolling(plcId)
        Dim pollingSession As PLCPollingSession = _pollingManager.GetPolling(plcId)
        Dim pollingInterval As Integer = If(pollingSession IsNot Nothing, pollingSession.Interval, 1000)

        Dim session As New PLCRecoverySession With {
            .PLCId = plcId,
            .RecoveryAttempts = 0,
            .IsRecovering = True,
            .LastRecoveryResult = "Recovering"
        }

        Dim cts As New Threading.CancellationTokenSource()

        SyncLock _lock
            _sessions(plcId) = session
            _cancellationTokens(plcId) = cts
        End SyncLock

        LoggingService.Instance.LogWarning($"Recovery started: {plcName}.", "PLCRecoveryManager")

        ' Every PLC's recovery runs on its own dedicated background Task -
        ' never shared, never the UI thread - so this PLC's retry-delay
        ' waits can never block another PLC's recovery or the rest of the
        ' application.
        Threading.Tasks.Task.Run(Sub() RunRecovery(plcId, plcName, wasPolling, pollingInterval, session, cts.Token))

        Return True

    End Function

    Private Sub RunRecovery(plcId As Guid,
                             plcName As String,
                             wasPolling As Boolean,
                             pollingInterval As Integer,
                             session As PLCRecoverySession,
                             token As Threading.CancellationToken)

        ' Reuses the exact retry count/delay already used by the
        ' single-PLC AttemptAutomaticReconnect() in Form1 - no separate
        ' retry rule is introduced for multi-PLC recovery.
        Dim settings As PLCSettings = _settingsService.Load()
        Dim maxAttempts As Integer = settings.MaxReconnectAttempts
        Dim delaySeconds As Integer = settings.ReconnectDelaySeconds

        Dim recovered As Boolean = False

        Try

            While session.RecoveryAttempts < maxAttempts AndAlso Not recovered AndAlso Not token.IsCancellationRequested

                session.RecoveryAttempts += 1

                LoggingService.Instance.LogInfo(
                    $"Recovery attempt {session.RecoveryAttempts}/{maxAttempts}: {plcName}.", "PLCRecoveryManager")

                ' Reuses PLCConnectionManager.Connect() - the same
                ' reconnect implementation a manual Connect button already
                ' uses - rather than re-implementing the connect sequence
                ' here.
                recovered = _connectionManager.Connect(plcId)

                If Not recovered AndAlso session.RecoveryAttempts < maxAttempts Then

                    ' WaitHandle.WaitOne returns True only if StopRecovery()
                    ' cancels the token before the delay elapses, letting a
                    ' stop request interrupt the wait immediately instead of
                    ' blocking for the full delay.
                    If token.WaitHandle.WaitOne(delaySeconds * 1000) Then
                        Exit While
                    End If

                End If

            End While

            If token.IsCancellationRequested Then
                Return
            End If

            session.LastRecoveryTime = DateTime.Now

            If recovered Then

                session.LastRecoveryResult = "Recovered"

                LoggingService.Instance.LogInfo($"Recovery succeeded: {plcName}.", "PLCRecoveryManager")
                RaiseEvent RecoverySucceeded(plcId)

                If wasPolling Then

                    Dim restarted As Boolean = _pollingManager.StartPolling(plcId, pollingInterval)

                    If Not restarted Then
                        LoggingService.Instance.LogError($"Polling restart failed after recovery: {plcName}.", "PLCRecoveryManager")
                    End If

                End If

            Else

                session.LastRecoveryResult = "Recovery Failed"

                ' Bug fix: every attempt above went through Connect(), which
                ' never touches _connections(plcId) on a failed attempt - so
                ' without this, the connection this PLC had BEFORE it was
                ' lost would still be sitting in PLCConnectionManager marked
                ' IsConnected=True even though recovery has now definitively
                ' given up. Disconnect() is safe to call here even though
                ' the socket is already dead (PLCService.Disconnect() no-ops
                ' cleanly when .IsConnected is already False) - it exists
                ' solely to bring PLCConnectionManager's tracked state back
                ' in sync with reality before RecoveryFailed is announced.
                _connectionManager.Disconnect(plcId)

                Dim failureMessage As String = $"Recovery failed: {plcName} - maximum retries reached ({maxAttempts})."
                LoggingService.Instance.LogError(failureMessage, "PLCRecoveryManager")
                RaiseEvent RecoveryFailed(plcId, failureMessage)

            End If

        Catch ex As Exception

            session.LastRecoveryResult = "Recovery Failed"
            session.LastRecoveryTime = DateTime.Now

            ' Same state-sync fix as the retry-exhaustion branch above,
            ' applied to the unexpected-exception failure path too.
            _connectionManager.Disconnect(plcId)

            LoggingService.Instance.LogError($"Recovery failed: {plcName} - {ex.Message}", "PLCRecoveryManager")
            RaiseEvent RecoveryFailed(plcId, ex.Message)

        Finally

            session.IsRecovering = False

        End Try

    End Sub

    ' Stops recovery for the PLC identified by plcId, if it's currently
    ' recovering. Returns False (never throws) if no recovery is in
    ' progress - a harmless no-op, not an error. Stopping one PLC's
    ' recovery never touches any other PLC's session or cancellation
    ' token.
    Public Function StopRecovery(plcId As Guid) As Boolean

        Dim cts As Threading.CancellationTokenSource = Nothing

        SyncLock _lock
            If _cancellationTokens.TryGetValue(plcId, cts) Then
                _cancellationTokens.Remove(plcId)
            End If
        End SyncLock

        If cts Is Nothing Then
            Return False
        End If

        cts.Cancel()

        Dim session As PLCRecoverySession = GetRecoverySession(plcId)

        If session IsNot Nothing Then

            session.IsRecovering = False
            session.LastRecoveryResult = "Recovery Stopped"

        End If

        LoggingService.Instance.LogInfo($"Recovery stopped ({plcId}).", "PLCRecoveryManager")

        Return True

    End Function

    Public Sub StopAll()

        Dim keys As List(Of Guid)
        SyncLock _lock
            keys = New List(Of Guid)(_cancellationTokens.Keys)
        End SyncLock

        For Each plcId As Guid In keys
            StopRecovery(plcId)
        Next

    End Sub

    Public Function IsRecovering(plcId As Guid) As Boolean

        Dim session As PLCRecoverySession = GetRecoverySession(plcId)

        Return session IsNot Nothing AndAlso session.IsRecovering

    End Function

    Public Function GetRecoverySession(plcId As Guid) As PLCRecoverySession

        SyncLock _lock
            Dim session As PLCRecoverySession = Nothing
            If _sessions.TryGetValue(plcId, session) Then
                Return session
            End If
            Return Nothing
        End SyncLock

    End Function

End Class
