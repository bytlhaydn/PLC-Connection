Imports S7.Net

' Owns and manages every simultaneously active PLC connection. Each
' PLCConnection gets its own brand-new PLCService instance - never shared,
' never reused across PLCs - so PLCService's own internal state (its
' _plc/_plcLock/_pingTimer, all instance fields, no Shared/static state)
' guarantees connecting or disconnecting one PLC cannot touch another's
' session. This class itself holds no Shared/static state either - Form1
' owns exactly one PLCConnectionManager instance and injects it wherever
' needed, the same ownership pattern already used for TagRepository/
' PLCConfigurationRepository.
'
' Deliberately does not start polling, assign tags, or reconnect
' automatically - those are explicitly out of scope for this sprint
' (Sprint 14.6 Independent Polling picks this up next). Connect()/
' Disconnect() are synchronous, matching how Form1's own manual Connect
' button already calls PLCService.Connect() directly on the UI thread -
' this introduces no new threading behavior beyond what already exists.
Public Class PLCConnectionManager

    ' Bug fix: raised at the exact two points _connections already changes
    ' (a genuine new connection, a genuine disconnect) - never on the
    ' "already connected"/"not connected" no-op branches, since those don't
    ' change state. No new tracking - Connected/Disconnected only announce
    ' that ConnectionCount()/GetAllConnections() now return something
    ' different than before; every subscriber still reads the count itself.
    Public Event Connected(plcId As Guid)
    Public Event Disconnected(plcId As Guid)

    ' Sprint 21.5: raised at the exact two existing failure returns inside
    ' Connect() - a genuine connect failure and an exception while
    ' connecting - never for "configuration not found" (no IP/Rack/Slot
    ' exists yet to report) or the "already connected" no-op, since neither
    ' of those represents a real connection attempt. No change to what
    ' Connect() decides or returns - purely an additive notification.
    '
    ' Carries configuration directly (rather than requiring a subscriber to
    ' look it up afterward) because a PLC that has never successfully
    ' connected is never added to _connections at all - GetConnection(plcId)
    ' would return Nothing for exactly the PLCs this event exists to
    ' report on. Connect() already has configuration in scope at both
    ' raise points below, fetched once at the top of the method.
    Public Event ConnectFailed(plcId As Guid, configuration As PLCConfiguration, errorMessage As String)

    Private ReadOnly _configurationRepository As PLCConfigurationRepository
    Private ReadOnly _connections As New Dictionary(Of Guid, PLCConnection)
    Private ReadOnly _lock As New Object()

    Public Sub New(configurationRepository As PLCConfigurationRepository)

        _configurationRepository = configurationRepository

    End Sub

    ' Connects the PLC identified by plcId. Returns True if the PLC ends
    ' up connected - whether it was just connected now, or was already
    ' connected (duplicate connection attempts are logged and treated as
    ' success, not as an error, since the requested end state - "this PLC
    ' is connected" - is already true). Returns False only for a genuine
    ' failure: PLC not found, or the connection attempt itself failed.
    Public Function Connect(plcId As Guid) As Boolean

        Dim configuration As PLCConfiguration = _configurationRepository.GetById(plcId)

        If configuration Is Nothing Then

            LoggingService.Instance.LogError($"Cannot connect - PLC configuration not found ({plcId}).", "PLCConnectionManager")
            Return False

        End If

        ' Never create a duplicate connection for the same PLC - the
        ' Dictionary is already keyed one-per-plcId, so this check plus
        ' returning early is what enforces that guarantee.
        '
        ' Bug fix: the tracked .IsConnected flag alone is not enough - it is
        ' only ever cleared inside Disconnect(), so it stays True forever
        ' after a silent communication drop (exactly the state
        ' PLCRecoveryManager.Watchdog_Tick detects via this same live-socket
        ' check before calling StartRecovery). Without also checking the
        ' live socket state here, RunRecovery's call to Connect() during
        ' recovery would hit this short-circuit and return True without
        ' ever attempting a real reconnect - recovery would always "succeed"
        ' immediately while the PLC stayed disconnected.
        Dim existingConnection As PLCConnection = Nothing
        SyncLock _lock
            _connections.TryGetValue(plcId, existingConnection)
        End SyncLock

        If existingConnection IsNot Nothing AndAlso existingConnection.IsConnected AndAlso
           existingConnection.PLCService IsNot Nothing AndAlso existingConnection.PLCService.IsConnected Then

            LoggingService.Instance.LogWarning(
                $"Duplicate connection prevented for '{configuration.Name}' - already connected.", "PLCConnectionManager")

            Return True

        End If

        Try

            ' Every PLCConnection owns its own PLCService - a fresh
            ' instance per connection attempt, never shared with any
            ' other PLC's connection.
            Dim service As New PLCService()

            Dim cpu As CpuType = PLCService.ParseCpuType(configuration.CpuType)

            Dim connected As Boolean = service.Connect(cpu, configuration.IPAddress, configuration.Rack, configuration.Slot)

            If Not connected Then

                LoggingService.Instance.LogError($"Connection failed: {configuration.Name} ({configuration.IPAddress}).", "PLCConnectionManager")
                RaiseEvent ConnectFailed(plcId, configuration, $"Connection failed: {configuration.Name} ({configuration.IPAddress}).")
                Return False

            End If

            Dim connection As New PLCConnection With {
                .Configuration = configuration,
                .PLCService = service,
                .IsConnected = True,
                .ConnectedSince = DateTime.Now
            }

            SyncLock _lock
                _connections(plcId) = connection
            End SyncLock

            configuration.IsConnected = True

            LoggingService.Instance.LogInfo($"PLC connected: {configuration.Name} ({configuration.IPAddress}).", "PLCConnectionManager")

            RaiseEvent Connected(plcId)

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Connection failed: {configuration.Name} - {ex.Message}", "PLCConnectionManager")
            RaiseEvent ConnectFailed(plcId, configuration, ex.Message)
            Return False

        End Try

    End Function

    ' Disconnects the PLC identified by plcId, if it's currently connected.
    ' Returns False (never throws) if it wasn't connected in the first
    ' place, or if disconnecting itself raised an error - either way, this
    ' PLC's own connection state is left in a clean "not connected" state
    ' and no other PLC's connection is touched.
    Public Function Disconnect(plcId As Guid) As Boolean

        Dim connection As PLCConnection = GetConnection(plcId)

        If connection Is Nothing Then
            Return False
        End If

        Try

            connection.PLCService.Disconnect()

            LoggingService.Instance.LogInfo($"PLC disconnected: {connection.Configuration.Name}.", "PLCConnectionManager")

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogError($"Disconnect failed: {connection.Configuration.Name} - {ex.Message}", "PLCConnectionManager")
            Return False

        Finally

            ' Always cleared, even if Disconnect() itself threw - mirrors
            ' TIAProjectService.Shutdown()'s guarantee that a half-torn-
            ' down connection is never left looking "still connected."
            connection.IsConnected = False
            connection.ConnectedSince = Nothing

            If connection.Configuration IsNot Nothing Then
                connection.Configuration.IsConnected = False
            End If

            SyncLock _lock
                _connections.Remove(plcId)
            End SyncLock

            RaiseEvent Disconnected(plcId)

        End Try

    End Function

    ' PLC Monitor / PLC Manager Connection Sync fix: registers a PLCService
    ' some other page already owns and has already connected (e.g.
    ' PLCMonitorControl's own _plcService, via its unchanged, direct
    ' _plcService.Connect() call) under plcId - so every observer of this
    ' class (PLCManagerControl's grid, anything else subscribed to
    ' Connected/Disconnected) sees it exactly like a connection made
    ' through Connect() itself, without opening a second, competing
    ' connection to the same physical PLC. Never calls service.Connect() -
    ' the caller has already done that; this only starts tracking it.
    ' Disconnecting it later - from either page - goes through the normal
    ' Disconnect(plcId), which closes this exact same PLCService object.
    Public Sub RegisterExternalConnection(plcId As Guid, service As PLCService)

        Dim configuration As PLCConfiguration = _configurationRepository.GetById(plcId)

        If configuration Is Nothing OrElse service Is Nothing OrElse Not service.IsConnected Then
            Return
        End If

        Dim connection As New PLCConnection With {
            .Configuration = configuration,
            .PLCService = service,
            .IsConnected = True,
            .ConnectedSince = DateTime.Now,
            .IsExternallyManaged = True
        }

        SyncLock _lock
            _connections(plcId) = connection
        End SyncLock

        configuration.IsConnected = True

        LoggingService.Instance.LogInfo($"PLC connection registered (externally managed): {configuration.Name} ({configuration.IPAddress}).", "PLCConnectionManager")

        RaiseEvent Connected(plcId)

    End Sub

    Public Sub DisconnectAll()

        Dim plcIds As List(Of Guid)
        SyncLock _lock
            plcIds = New List(Of Guid)(_connections.Keys)
        End SyncLock

        For Each plcId As Guid In plcIds
            Disconnect(plcId)
        Next

    End Sub

    Public Function GetConnection(plcId As Guid) As PLCConnection

        SyncLock _lock
            Dim connection As PLCConnection = Nothing
            If _connections.TryGetValue(plcId, connection) Then
                Return connection
            End If
            Return Nothing
        End SyncLock

    End Function

    Public Function GetAllConnections() As IReadOnlyList(Of PLCConnection)

        SyncLock _lock
            Return New List(Of PLCConnection)(_connections.Values).AsReadOnly()
        End SyncLock

    End Function

    Public Function IsConnected(plcId As Guid) As Boolean

        Dim connection As PLCConnection = GetConnection(plcId)

        Return connection IsNot Nothing AndAlso connection.IsConnected

    End Function

    Public Function ConnectionCount() As Integer

        SyncLock _lock
            Return _connections.Count
        End SyncLock

    End Function

End Class
