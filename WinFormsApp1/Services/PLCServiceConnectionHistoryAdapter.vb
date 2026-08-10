' Investigation Task: the legacy single-PLC pipeline (PLCService, used by
' PLCMonitorControl and Form1's own Connect button) never went through
' PLCConnectionManager, so ConnectionHistoryPersistenceService - which is
' hard-typed to PLCConnectionManager/PLCRecoveryManager and keys every
' handler by Guid plcId - cannot be reused for it; there is no shared
' interface between PLCConnectionManager and PLCService, and PLCService's
' own Connected()/Disconnected()/ErrorOccurred(message) events carry none of
' the arguments (plcId, PLCConfiguration) that service's handlers require.
' See ConnectionHistoryPersistenceService.vb's own remarks for the
' PLCConnectionManager-side half of this same table.
'
' This class is that pipeline's own translator to the exact same
' ConnectionHistoryRepository/ConnectionHistoryEntry/ConnectionEventType
' Pipeline B already writes through - one repository, one table, two thin
' producers. It never touches PLCConnectionManager or PLCRecoveryManager at
' all: PLCService has no recovery/auto-reconnect concept of its own, so
' there is no recovery-episode de-duplication to do here (unlike
' ConnectionHistoryPersistenceService's IsRecovering() check) and no
' multi-PLC bookkeeping to maintain - PLCService only ever represents one
' connection at a time, so a single _connectedSince field is enough where
' ConnectionHistoryPersistenceService needs a Dictionary keyed by plcId.
'
' ErrorOccurred is PLCService's de facto "connect failed" signal: grepping
' every RaiseEvent ErrorOccurred call site in PLCService.vb shows both are
' inside Connect()'s two failure branches and nowhere else - the same
' interpretation Form1.PlcService_ErrorOccurred's own comment already
' documents ("fires for every failed Connect() attempt regardless of which
' page initiated it").
Public Class PLCServiceConnectionHistoryAdapter

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _repository As ConnectionHistoryRepository

    ' PLCService exposes no "connected since" property of its own - this is
    ' the one piece of state this adapter has to track itself, set on
    ' Connected() and consumed by Disconnected() to compute DurationSeconds.
    Private _connectedSince As DateTime?

    Public Sub New(plcService As PLCService, repository As ConnectionHistoryRepository)

        _plcService = plcService
        _repository = repository

        AddHandler _plcService.Connected, AddressOf PlcService_Connected
        AddHandler _plcService.Disconnected, AddressOf PlcService_Disconnected
        AddHandler _plcService.ErrorOccurred, AddressOf PlcService_ErrorOccurred

    End Sub

    Private Sub PlcService_Connected()

        Try

            _connectedSince = DateTime.Now

            Save(ConnectionEventType.ConnectSuccess, "Manual", Nothing, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "PLCServiceConnectionHistoryAdapter")

        End Try

    End Sub

    Private Sub PlcService_Disconnected()

        Try

            Dim durationSeconds As Double? =
                If(_connectedSince.HasValue,
                   CObj(DateTime.Now.Subtract(_connectedSince.Value).TotalSeconds),
                   Nothing)

            _connectedSince = Nothing

            Save(ConnectionEventType.Disconnect, "User", durationSeconds, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "PLCServiceConnectionHistoryAdapter")

        End Try

    End Sub

    ' PLCService.ErrorOccurred only ever fires from inside Connect()'s own
    ' failure branches (see class remarks), so every call here is a genuine
    ' connect failure - never a stray read/write error borrowing the same
    ' event.
    Private Sub PlcService_ErrorOccurred(message As String)

        Try

            Save(ConnectionEventType.ConnectFailed, "Manual", Nothing, message)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "PLCServiceConnectionHistoryAdapter")

        End Try

    End Sub

    ' IpAddress/Rack/Slot are read straight off _plcService at the moment
    ' each event fires - _plcIp is set unconditionally at the top of
    ' Connect(), before Open(), and _plc itself is only cleared after the
    ' relevant event has already been raised (both in Connect()'s failure
    ' paths and in Disconnect()), so these properties are reliably populated
    ' for all three events without this adapter needing a configuration
    ' snapshot of its own.
    Private Sub Save(eventType As ConnectionEventType, reason As String, durationSeconds As Double?, errorMessage As String)

        Dim entry As New ConnectionHistoryEntry With {
            .Timestamp = DateTime.UtcNow,
            .EventType = eventType,
            .IpAddress = _plcService.IpAddress,
            .Rack = _plcService.Rack.GetValueOrDefault(),
            .Slot = _plcService.Slot.GetValueOrDefault(),
            .Reason = reason,
            .DurationSeconds = durationSeconds,
            .ErrorMessage = errorMessage
        }

        _repository.Save(entry)

    End Sub

End Class
