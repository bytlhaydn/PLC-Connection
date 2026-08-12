' One active connection session, owned entirely by PLCConnectionManager.
' Each PLCConnection has its own dedicated PLCService instance - instances
' are never shared between two PLCConnection objects, so connecting or
' disconnecting one PLC can never affect another.
Public Class PLCConnection

    Public Property Configuration As PLCConfiguration

    Public Property PLCService As PLCService

    Public Property IsConnected As Boolean = False

    Public Property ConnectedSince As DateTime?

    ' PLC Monitor / PLC Manager Connection Sync fix: True only for a
    ' connection registered via PLCConnectionManager.RegisterExternalConnection
    ' (a PLCService some other page already owns and connected itself,
    ' e.g. PLCMonitorControl's own _plcService) rather than one
    ' PLCConnectionManager.Connect() created and owns outright. Lets
    ' ConnectionHistoryPersistenceService recognize "this Connected event
    ' is a visibility registration for a connection already logged by the
    ' other pipeline's own adapter" and skip it - the same kind of
    ' de-duplication that class already does for IsRecovering(plcId) - so
    ' one real-world connect still produces exactly one history row.
    Public Property IsExternallyManaged As Boolean = False

End Class
