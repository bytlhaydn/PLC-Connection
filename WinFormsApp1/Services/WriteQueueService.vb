Imports System.Collections.Generic

Public Class WriteQueueService

    Private ReadOnly queue As New Queue(Of WriteRequest)
    Private ReadOnly queueLock As New Object()

    Public ReadOnly Property Count As Integer
        Get
            Return queue.Count
        End Get
    End Property

    Public ReadOnly Property HasItems As Boolean

        Get
            Return queue.Count > 0
        End Get

    End Property



    Public Sub Enqueue(request As WriteRequest)

        queue.Enqueue(request)

    End Sub

    Public Function Dequeue() As WriteRequest

        If queue.Count = 0 Then
            Return Nothing
        End If

        Return queue.Dequeue()

    End Function



    Public Sub Clear()

        SyncLock queueLock
            queue.Clear()
        End SyncLock

    End Sub



End Class

