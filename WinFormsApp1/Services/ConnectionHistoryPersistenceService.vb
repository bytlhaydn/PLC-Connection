' Sprint 21.5: the passive bridge from PLCConnectionManager/
' PLCRecoveryManager's connection events to ConnectionHistoryRepository.
' Save(). Never decides whether a connection succeeded or failed - every
' branch here only reacts to an outcome those two classes already reached
' and already announced via their own events (PLCConnectionManager's
' existing Connected + this sprint's new ConnectFailed/Disconnected;
' PLCRecoveryManager's new ConnectionLost/RecoverySucceeded/
' RecoveryFailed).
'
' De-duplication: PLCRecoveryManager.RunRecovery() reconnects by calling
' PLCConnectionManager.Connect() itself, so every attempt inside a recovery
' episode also raises Connected/ConnectFailed. Without a check, one
' three-attempt recovery episode would produce 3 Connect-level rows *and* a
' fourth Reconnect-level row for what is really one real-world event.
' ConnectionManager_Connected/ConnectionManager_ConnectFailed skip
' persisting for as long as PLCRecoveryManager.IsRecovering(plcId) is True,
' leaving RecoverySucceeded/RecoveryFailed as the one row for that episode -
' "Persist one record for every completed connection event... Successful
' reconnect -> one row."
'
' PLCConnectionManager.Disconnect() already clears and removes its
' PLCConnection *before* raising Disconnected(plcId) (its Finally block),
' so by the time that event reaches this class, GetConnection(plcId)
' already returns Nothing. _lastKnown remembers just enough - Configuration
' and ConnectedSince - from the moment a PLC connects to still build a
' complete Disconnect row later, without reordering
' PLCConnectionManager.Disconnect()'s own cleanup at all.
Public Class ConnectionHistoryPersistenceService

    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _recoveryManager As PLCRecoveryManager
    Private ReadOnly _repository As ConnectionHistoryRepository

    Private ReadOnly _lastKnown As New Dictionary(Of Guid, ConnectionSnapshot)
    Private ReadOnly _lastKnownLock As New Object()

    Public Sub New(connectionManager As PLCConnectionManager, recoveryManager As PLCRecoveryManager, repository As ConnectionHistoryRepository)

        _connectionManager = connectionManager
        _recoveryManager = recoveryManager
        _repository = repository

        AddHandler _connectionManager.Connected, AddressOf ConnectionManager_Connected
        AddHandler _connectionManager.ConnectFailed, AddressOf ConnectionManager_ConnectFailed
        AddHandler _connectionManager.Disconnected, AddressOf ConnectionManager_Disconnected

        AddHandler _recoveryManager.ConnectionLost, AddressOf RecoveryManager_ConnectionLost
        AddHandler _recoveryManager.RecoverySucceeded, AddressOf RecoveryManager_RecoverySucceeded
        AddHandler _recoveryManager.RecoveryFailed, AddressOf RecoveryManager_RecoveryFailed

    End Sub

    Private Sub ConnectionManager_Connected(plcId As Guid)

        Try

            Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

            If connection Is Nothing Then
                Return
            End If

            ' PLC Monitor / PLC Manager Connection Sync fix: an externally
            ' managed connection (PLCConnectionManager.RegisterExternalConnection)
            ' is a visibility registration for a PLCService another page
            ' already connected and already logged through its own adapter
            ' (PLCServiceConnectionHistoryAdapter, for PLCMonitorControl's
            ' _plcService) - not a second, real connection attempt. Skipping
            ' the _lastKnown snapshot here too means the matching
            ' Disconnected event below also correctly no-ops, so one
            ' real-world connect/disconnect still produces exactly one
            ' history row instead of two.
            If connection.IsExternallyManaged Then
                Return
            End If

            SyncLock _lastKnownLock
                _lastKnown(plcId) = New ConnectionSnapshot With {
                    .Configuration = connection.Configuration,
                    .ConnectedSince = connection.ConnectedSince
                }
            End SyncLock

            If _recoveryManager.IsRecovering(plcId) Then
                Return
            End If

            Save(ConnectionEventType.ConnectSuccess, connection.Configuration, "Manual", Nothing, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    Private Sub ConnectionManager_ConnectFailed(plcId As Guid, configuration As PLCConfiguration, errorMessage As String)

        Try

            If _recoveryManager.IsRecovering(plcId) Then
                Return
            End If

            Save(ConnectionEventType.ConnectFailed, configuration, "Manual", Nothing, errorMessage)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    Private Sub ConnectionManager_Disconnected(plcId As Guid)

        Try

            Dim snapshot As ConnectionSnapshot = Nothing

            SyncLock _lastKnownLock

                If _lastKnown.ContainsKey(plcId) Then
                    snapshot = _lastKnown(plcId)
                    _lastKnown.Remove(plcId)
                End If

            End SyncLock

            If snapshot Is Nothing OrElse snapshot.Configuration Is Nothing Then
                Return
            End If

            Dim durationSeconds As Double? =
                If(snapshot.ConnectedSince.HasValue,
                   CObj(DateTime.Now.Subtract(snapshot.ConnectedSince.Value).TotalSeconds),
                   Nothing)

            Save(ConnectionEventType.Disconnect, snapshot.Configuration, "User", durationSeconds, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    Private Sub RecoveryManager_ConnectionLost(plcId As Guid)

        Try

            Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

            Dim durationSeconds As Double? =
                If(connection IsNot Nothing AndAlso connection.ConnectedSince.HasValue,
                   CObj(DateTime.Now.Subtract(connection.ConnectedSince.Value).TotalSeconds),
                   Nothing)

            Save(ConnectionEventType.ConnectionLost, ResolveConfiguration(plcId), "Communication Failure", durationSeconds, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    Private Sub RecoveryManager_RecoverySucceeded(plcId As Guid)

        Try

            Save(ConnectionEventType.ReconnectSuccess, ResolveConfiguration(plcId), "Automatic Recovery", Nothing, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    Private Sub RecoveryManager_RecoveryFailed(plcId As Guid, errorMessage As String)

        Try

            Save(ConnectionEventType.ReconnectFailed, ResolveConfiguration(plcId), "Automatic Recovery", Nothing, errorMessage)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryPersistenceService")

        End Try

    End Sub

    ' Recovery-raised events still have a live PLCConnection
    ' (PLCConnectionManager.Disconnect() is never involved in that path),
    ' so GetConnection(plcId) alone is normally enough; _lastKnown is
    ' consulted only as a fallback.
    Private Function ResolveConfiguration(plcId As Guid) As PLCConfiguration

        Dim connection As PLCConnection = _connectionManager.GetConnection(plcId)

        If connection IsNot Nothing Then
            Return connection.Configuration
        End If

        SyncLock _lastKnownLock

            If _lastKnown.ContainsKey(plcId) Then
                Return _lastKnown(plcId).Configuration
            End If

        End SyncLock

        Return Nothing

    End Function

    Private Sub Save(eventType As ConnectionEventType,
                      configuration As PLCConfiguration,
                      reason As String,
                      durationSeconds As Double?,
                      errorMessage As String)

        If configuration Is Nothing Then
            Return
        End If

        Dim entry As New ConnectionHistoryEntry With {
            .Timestamp = DateTime.UtcNow,
            .EventType = eventType,
            .IpAddress = configuration.IPAddress,
            .Rack = configuration.Rack,
            .Slot = configuration.Slot,
            .Reason = reason,
            .DurationSeconds = durationSeconds,
            .ErrorMessage = errorMessage
        }

        _repository.Save(entry)

    End Sub

    Private Class ConnectionSnapshot
        Public Property Configuration As PLCConfiguration
        Public Property ConnectedSince As DateTime?
    End Class

End Class
