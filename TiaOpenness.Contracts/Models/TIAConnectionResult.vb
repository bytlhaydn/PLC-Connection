' Outcome of an Initialize() call. Deliberately contains no Siemens.Engineering
' type anywhere - this is what lets the UI layer react to success/failure
' without ever referencing Siemens.Engineering itself or catching a Siemens
' exception directly, and what lets it cross the TiaOpennessHost IPC
' boundary as plain JSON.
Public Class TIAConnectionResult

    Public Property Success As Boolean = False

    Public Property ErrorMessage As String

    Public Property PortalVersion As String

    Public Property IsPortalRunning As Boolean = False

End Class
