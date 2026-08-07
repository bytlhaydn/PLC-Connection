Imports System
Imports System.Collections.Generic
Imports System.Threading

''' <summary>
''' Sprint 27.5: Options configuration for comparing live PLC tag values against a snapshot.
''' </summary>
Public Class ValueComparisonOptions

    ''' <summary>
    ''' Path to the JSON snapshot file to compare against.
    ''' </summary>
    Public Property SnapshotFilePath As String

    ''' <summary>
    ''' Optional pre-loaded PlcSnapshot object. Used if SnapshotFilePath is not provided.
    ''' </summary>
    Public Property Snapshot As PlcSnapshot

    ''' <summary>
    ''' Optional list of specific tag names to compare. Used if CompareAllTags is False.
    ''' </summary>
    Public Property SelectedTagNames As New List(Of String)()

    ''' <summary>
    ''' If True, compares all tags present in the snapshot. Defaults to True.
    ''' </summary>
    Public Property CompareAllTags As Boolean = True

    ''' <summary>
    ''' Maximum allowed comparison batch size. Defaults to 1000 items.
    ''' </summary>
    Public Property MaxComparisonSize As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop value comparison safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
