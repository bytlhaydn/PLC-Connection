' Sprint 16.7: the Watch Table's current operating-mode state, owned by
' WatchModeService. ForceSupported/ForcedTagCount describe the currently
' active mode/Watch List only - they are reset whenever monitoring stops.
Public Class WatchModeState

    Public Property CurrentMode As WatchOperatingMode = WatchOperatingMode.Normal

    Public Property ForceSupported As Boolean = False

    Public Property MonitoringEnabled As Boolean = False

    Public Property ForcedTagCount As Integer = 0

End Class
