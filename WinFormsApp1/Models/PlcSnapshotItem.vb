Imports System

''' <summary>
''' Represents an individual tag value and state captured within a PLC snapshot.
''' </summary>
Public Class PlcSnapshotItem

    Public Property TagId As Guid
    Public Property TagName As String
    Public Property Address As String
    Public Property DataType As String
    Public Property Value As Object
    Public Property Quality As String = "Bad" ' "Good" or "Bad"
    Public Property IsSuccess As Boolean
    Public Property ErrorMessage As String
    Public Property ReadDurationMs As Long

End Class
