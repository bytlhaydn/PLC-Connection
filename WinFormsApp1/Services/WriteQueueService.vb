Imports System.Collections.Generic

Public Class WriteQueueService

    Private ReadOnly queue As New Queue(Of WriteRequest)
    Private ReadOnly queueLock As New Object()

    Public ReadOnly Property Count As Integer
        Get
            SyncLock queueLock
                Return queue.Count
            End SyncLock
        End Get
    End Property

    Public ReadOnly Property HasItems As Boolean

        Get
            SyncLock queueLock
                Return queue.Count > 0
            End SyncLock
        End Get

    End Property



    Public Sub Enqueue(request As WriteRequest)

        ' Enqueue runs on the UI thread (a button click); Dequeue runs on
        ' the polling background thread. Queue(Of T) is not thread-safe
        ' for concurrent access, so every touch goes through queueLock -
        ' the field already existed but previously only Clear() used it.
        SyncLock queueLock
            queue.Enqueue(request)
        End SyncLock

    End Sub

    Public Function Dequeue() As WriteRequest

        SyncLock queueLock

            If queue.Count = 0 Then
                Return Nothing
            End If

            Return queue.Dequeue()

        End SyncLock

    End Function



    Public Sub Clear()

        SyncLock queueLock
            queue.Clear()
        End SyncLock

    End Sub



End Class

