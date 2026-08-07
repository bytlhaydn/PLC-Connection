Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents the outcome of writing an individual PLC tag within a batch operation.
''' </summary>
Public Class BatchWriteTagResult

    Public Property TagId As Guid
    Public Property TagName As String
    Public Property Address As String
    Public Property ValueWritten As Object
    Public Property IsSuccess As Boolean
    Public Property ErrorMessage As String
    Public Property WriteDurationMs As Long

End Class

''' <summary>
''' Sprint 27.2: Summary DTO representing the outcome of a completed or cancelled batch write request.
''' </summary>
Public Class BatchWriteResult

    Public Property BatchId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalRequestedCount As Integer
    Public Property SuccessfulCount As Integer
    Public Property FailedCount As Integer

    Public Property TotalBatchDurationMs As Long
    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property TagResults As New List(Of BatchWriteTagResult)()

End Class
