' Plain application-level description of one PLC CPU found in the open
' TIA project. Contains no Siemens.Engineering type - a field that
' couldn't be read for a given PLC is left as an empty string rather than
' failing the whole enumeration. IsSelected marks the current default PLC
' (Sprint 14.1: always the first one found); Sprint 14.2 will let the user
' change which one is selected.
Public Class TIAPlcInfo

    Public Property Name As String

    Public Property DeviceName As String

    Public Property OrderNumber As String

    Public Property FirmwareVersion As String

    Public Property CpuType As String

    Public Property IsSelected As Boolean = False

End Class
