' A stored Siemens PLC connection configuration, managed independently of
' any live connection - PLCConfigurationRepository only ever stores these,
' it never opens a connection or creates a PLCService. CpuType is a plain
' String ("S71200"/"S71500", no hyphen) matching the exact convention
' PLCSettings.CpuType already uses, so the existing
' PLCService.ParseCpuType(String) can convert it later without a second,
' duplicate CPU-type enum or mapping.
Public Class PLCConfiguration

    Public Property Id As Guid = Guid.NewGuid()

    Public Property Name As String

    Public Property IPAddress As String

    Public Property Rack As Integer = 0

    Public Property Slot As Integer = 1

    Public Property CpuType As String = "S71200"

    Public Property Description As String

    Public Property Enabled As Boolean = True

    ' Added in Sprint 14.4 (Delete PLC) so the Delete flow can refuse to
    ' remove a PLC that's actively connected, without inventing a new
    ' concept later. Nothing sets this to True yet - that's Sprint 14.5's
    ' (Connect Multiple PLCs) job - so it is always False today and Delete
    ' behaves exactly as if this check didn't exist until 14.5 starts
    ' setting it.
    '
    ' JsonIgnore: Sprint 14.10 (PLC Configuration Storage) persists only
    ' the configuration fields above - runtime connection state is
    ' explicitly excluded, and must never survive a save/load round trip
    ' as a stale True from a previous session.
    <System.Text.Json.Serialization.JsonIgnore>
    Public Property IsConnected As Boolean = False

End Class
