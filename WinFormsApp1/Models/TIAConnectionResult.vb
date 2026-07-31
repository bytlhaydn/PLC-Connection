' Outcome of a TIAProjectService.Initialize() call. Deliberately contains
' no Siemens.Engineering type anywhere - this is what lets the UI layer
' (SettingsControl's diagnostic button today, any future TIA-related page)
' react to success/failure without ever referencing Siemens.Engineering
' itself or catching a Siemens exception directly.
Public Class TIAConnectionResult

    Public Property Success As Boolean = False

    Public Property ErrorMessage As String

    Public Property PortalVersion As String

    Public Property IsPortalRunning As Boolean = False

End Class
