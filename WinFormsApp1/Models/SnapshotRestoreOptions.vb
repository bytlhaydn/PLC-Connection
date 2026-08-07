Imports System
Imports System.Collections.Generic
Imports System.Threading

''' <summary>
''' Sprint 27.4: Options configuration for restoring a PLC snapshot.
''' </summary>
Public Class SnapshotRestoreOptions

    ''' <summary>
    ''' Path to the JSON snapshot file to restore.
    ''' </summary>
    Public Property SnapshotFilePath As String

    ''' <summary>
    ''' Optional pre-loaded PlcSnapshot object. Used if SnapshotFilePath is not provided.
    ''' </summary>
    Public Property Snapshot As PlcSnapshot

    ''' <summary>
    ''' Optional list of specific tag names to restore. Used if RestoreAllTags is False.
    ''' </summary>
    Public Property SelectedTagNames As New List(Of String)()

    ''' <summary>
    ''' If True, restores all tags present in the snapshot. Defaults to True.
    ''' </summary>
    Public Property RestoreAllTags As Boolean = True

    ''' <summary>
    ''' Maximum allowed restore batch size. Defaults to 1000 items.
    ''' </summary>
    Public Property MaxRestoreSize As Integer = 1000

    ''' <summary>
    ''' Flag indicating whether user confirmation is required before restoration.
    ''' </summary>
    Public Property RequireConfirmation As Boolean = False

    ''' <summary>
    ''' Cancellation token to stop restoration safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
