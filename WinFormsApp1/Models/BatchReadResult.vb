Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents the outcome of reading an individual PLC tag within a batch operation.
''' </summary>
Public Class BatchReadTagResult

    Public Property TagId As Guid
    Public Property TagName As String
    Public Property Address As String
    Public Property Value As Object
    Public Property IsSuccess As Boolean
    Public Property Quality As String = "Bad" ' "Good" or "Bad"
    Public Property ErrorMessage As String
    Public Property ReadDurationMs As Long

End Class

''' <summary>
''' Sprint 27.1: Summary DTO representing the outcome of a completed or cancelled batch read request.
''' </summary>
Public Class BatchReadResult

    Public Property BatchId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalRequestedCount As Integer
    Public Property SuccessfulCount As Integer
    Public Property FailedCount As Integer

    Public Property TotalBatchDurationMs As Long
    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property TagResults As New List(Of BatchReadTagResult)()

End Class
