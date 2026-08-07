' Sprint 16.6: the outcome of one write attempt from Watch Table - both
' the immediate "was it valid and queued" result WatchWriteService.
' WriteValue() returns synchronously, and the later "did the PLC actually
' accept it" result delivered asynchronously through WriteCompleted once
' the queued write is actually processed on an existing poll tick.
Public Class WatchWriteResult

    Public Property Success As Boolean

    Public Property TagName As String

    Public Property OldValue As Object

    Public Property NewValue As Object

    Public Property Timestamp As DateTime

    Public Property ErrorMessage As String

End Class
