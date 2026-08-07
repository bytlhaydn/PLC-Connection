Imports System
Imports System.Collections.Generic
Imports System.Threading

''' <summary>
''' Represents a single tag-value pair to write within a batch write operation.
''' </summary>
Public Class BatchWriteItem

    Public Property Tag As Tag
    Public Property TagId As Guid?
    Public Property TagName As String
    Public Property Value As Object

    Public Sub New()
    End Sub

    Public Sub New(tag As Tag, value As Object)
        Me.Tag = tag
        If tag IsNot Nothing Then
            Me.TagId = tag.Id
            Me.TagName = tag.Name
        End If
        Me.Value = value
    End Sub

    Public Sub New(tagId As Guid, value As Object)
        Me.TagId = tagId
        Me.Value = value
    End Sub

    Public Sub New(tagName As String, value As Object)
        Me.TagName = tagName
        Me.Value = value
    End Sub

End Class

''' <summary>
''' Sprint 27.2: Configuration request for writing multiple PLC tags in a single operation.
''' </summary>
Public Class BatchWriteRequest

    ''' <summary>
    ''' List of tag-value pairs to write in the batch.
    ''' </summary>
    Public Property Items As New List(Of BatchWriteItem)()

    ''' <summary>
    ''' Maximum allowed batch size for validation. Defaults to 1000 items.
    ''' </summary>
    Public Property MaxBatchSize As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop batch writing safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
