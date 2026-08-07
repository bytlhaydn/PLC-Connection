' Sprint 16.2: the last known live-read result for one Tag, cached inside
' WatchMonitoringService. Not persisted, not a copy of Tag's own fields -
' TagId is the only link back to TagRepository.
Public Class WatchTagValue

    Public Property TagId As Guid

    Public Property CurrentValue As Object

    ' "Good" / "Bad" / "Unknown" / "Disconnected".
    Public Property Quality As String

    ' Timestamp of the most recent successful read - left at its previous
    ' value (or Nothing, if there never was one) whenever a read fails or
    ' the PLC is disconnected, so it always reflects "the last time this
    ' value was actually confirmed," not "the last time we tried."
    Public Property Timestamp As DateTime?

End Class
