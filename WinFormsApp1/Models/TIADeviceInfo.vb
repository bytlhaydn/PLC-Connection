' Plain application-level description of one Siemens HW Device. Contains
' no Siemens.Engineering type - a field that couldn't be read for a given
' device (e.g. an attribute that doesn't apply to that device type) is
' left as an empty string rather than failing the whole enumeration.
Public Class TIADeviceInfo

    Public Property Name As String

    Public Property TypeName As String

    Public Property OrderNumber As String

    Public Property FirmwareVersion As String

    Public Property IsPLC As Boolean = False

End Class
