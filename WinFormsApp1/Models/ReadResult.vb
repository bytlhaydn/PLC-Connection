' Sprint 3.4 - Unified Read Engine: mirrors WriteResult, plus the Tag the
' read was for - ReadManyAsync returns a List(Of ReadResult), and callers
' (today PLCMonitorControl, tomorrow Trend/Watch/Dashboard) need to know
' which tag each entry belongs to without relying on list ordering.
Public Class ReadResult

    Public Property Success As Boolean
    Public Property Value As Object
    Public Property ErrorMessage As String
    Public Property Tag As Tag

    Public Shared Function Ok(tag As Tag, value As Object) As ReadResult
        Return New ReadResult With {.Success = True, .Tag = tag, .Value = value}
    End Function

    Public Shared Function Failure(tag As Tag, errorMessage As String) As ReadResult
        Return New ReadResult With {.Success = False, .Tag = tag, .ErrorMessage = errorMessage}
    End Function

End Class
