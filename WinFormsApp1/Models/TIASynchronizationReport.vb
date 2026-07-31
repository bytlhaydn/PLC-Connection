' Outcome of a TIASynchronizationService.Compare() call. SettingsControl
' only reads these properties to build its summary MessageBox, and passes
' Entries straight through to SynchronizationPreviewForm for display.
Public Class TIASynchronizationReport

    Public Property NewCount As Integer = 0

    Public Property ExistingCount As Integer = 0

    Public Property ChangedCount As Integer = 0

    Public Property InvalidCount As Integer = 0

    Public Property Entries As New List(Of TIASynchronizationEntry)

End Class
