Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents the outcome of comparing an individual tag's live PLC value against its snapshot value.
''' </summary>
Public Class ValueComparisonItemResult

    Public Property TagId As Guid
    Public Property TagName As String
    Public Property Address As String
    Public Property DataType As String

    Public Property SnapshotValue As Object
    Public Property CurrentValue As Object

    Public Property SnapshotQuality As String
    Public Property CurrentQuality As String

    Public Property IsMatch As Boolean
    Public Property Status As String ' "Match", "Different", "ReadFailed", "MissingTag"
    Public Property DifferenceText As String
    Public Property ErrorMessage As String

    Public Property ReadDurationMs As Long

End Class

''' <summary>
''' Preview object generated prior to comparison execution to review target counts and snapshot integrity.
''' </summary>
Public Class ValueComparisonPreview

    Public Property SnapshotName As String
    Public Property CreatedAt As DateTime
    Public Property TotalItemsInSnapshot As Integer
    Public Property TargetComparisonCount As Integer
    Public Property PlcName As String
    Public Property IsValid As Boolean
    Public Property ValidationError As String

End Class

''' <summary>
''' Sprint 27.5: Summary DTO representing the outcome of a completed or cancelled value comparison operation.
''' </summary>
Public Class ValueComparisonResult

    Public Property ComparisonId As Guid = Guid.NewGuid()
    Public Property SnapshotId As Guid
    Public Property SnapshotName As String
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalRequestedCount As Integer
    Public Property MatchCount As Integer
    Public Property DifferentCount As Integer
    Public Property FailedCount As Integer

    Public Property TotalDurationMs As Long
    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property ItemResults As New List(Of ValueComparisonItemResult)()

End Class
