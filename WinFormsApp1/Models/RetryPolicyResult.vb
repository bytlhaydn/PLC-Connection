Imports System

''' <summary>
''' Sprint 29.1: Summary DTO representing the outcome of an operation executed under a retry policy.
''' </summary>
Public Class RetryPolicyResult

    Public Property OperationId As Guid = Guid.NewGuid()
    Public Property OperationType As String ' "Read", "Write", "Connect", "Action"
    Public Property TargetName As String

    Public Property IsSuccess As Boolean
    Public Property AttemptCount As Integer
    Public Property SuccessfulAttempt As Integer ' 0 if failed, attempt # if succeeded

    Public Property TotalDurationMs As Long
    Public Property LastTimestamp As DateTime = DateTime.Now

    Public Property ErrorMessage As String
    Public Property ResultValue As Object

End Class
