' Sprint 3.3A - Unified Write Engine: the outcome of one write, returned by
' both of WriteEngine's WriteAsync overloads so a caller that needs to know
' whether a write actually reached the PLC (PLC Monitor's confirm-Read,
' RetryPolicyService's retry-on-failure, BatchWriteService's per-item
' result) never has to catch an exception itself to find out.
Public Class WriteResult

    Public Property Success As Boolean

    Public Property ErrorMessage As String

    Public Shared Function Ok() As WriteResult

        Return New WriteResult With {.Success = True}

    End Function

    Public Shared Function Failure(errorMessage As String) As WriteResult

        Return New WriteResult With {.Success = False, .ErrorMessage = errorMessage}

    End Function

End Class
