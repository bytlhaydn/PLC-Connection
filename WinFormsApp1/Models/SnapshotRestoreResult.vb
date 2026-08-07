Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents the restoration outcome of an individual tag within a snapshot restore operation.
''' </summary>
Public Class SnapshotRestoreItemResult

    Public Property TagId As Guid
    Public Property TagName As String
    Public Property Address As String
    Public Property ValueRestored As Object
    Public Property IsSuccess As Boolean
    Public Property ErrorMessage As String
    Public Property WriteDurationMs As Long

End Class

''' <summary>
''' Preview object generated prior to execution to review target restore counts and snapshot integrity.
''' </summary>
Public Class SnapshotRestorePreview

    Public Property SnapshotName As String
    Public Property CreatedAt As DateTime
    Public Property TotalItemsInSnapshot As Integer
    Public Property TargetRestoreCount As Integer
    Public Property PlcName As String
    Public Property IsValid As Boolean
    Public Property ValidationError As String

End Class

''' <summary>
''' Sprint 27.4: Summary DTO representing the outcome of a completed or cancelled snapshot restore operation.
''' </summary>
Public Class SnapshotRestoreResult

    Public Property RestoreId As Guid = Guid.NewGuid()
    Public Property SnapshotId As Guid
    Public Property SnapshotName As String
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalRequestedCount As Integer
    Public Property SuccessfulCount As Integer
    Public Property FailedCount As Integer

    Public Property TotalDurationMs As Long
    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property ItemResults As New List(Of SnapshotRestoreItemResult)()

End Class
