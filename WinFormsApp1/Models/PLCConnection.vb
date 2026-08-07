' One active connection session, owned entirely by PLCConnectionManager.
' Each PLCConnection has its own dedicated PLCService instance - instances
' are never shared between two PLCConnection objects, so connecting or
' disconnecting one PLC can never affect another.
Public Class PLCConnection

    Public Property Configuration As PLCConfiguration

    Public Property PLCService As PLCService

    Public Property IsConnected As Boolean = False

    Public Property ConnectedSince As DateTime?

End Class
