Imports System
Imports System.Collections.Generic
Imports System.Threading

''' <summary>
''' Sprint 27.1: Configuration request for batch reading multiple PLC tags in a single operation.
''' </summary>
Public Class BatchReadRequest

    ''' <summary>
    ''' Explicit list of tags to read. Used if ReadAllEnabledTags is False.
    ''' </summary>
    Public Property SelectedTags As New List(Of Tag)()

    ''' <summary>
    ''' If True, reads all enabled tags from TagRepository (optionally filtered by PlcId/PlcName).
    ''' </summary>
    Public Property ReadAllEnabledTags As Boolean = False

    ''' <summary>
    ''' Optional PLC ID filter.
    ''' </summary>
    Public Property PlcId As Guid?

    ''' <summary>
    ''' Optional PLC Name filter.
    ''' </summary>
    Public Property PlcName As String

    ''' <summary>
    ''' Maximum allowed batch size for validation. Defaults to 1000 tags.
    ''' </summary>
    Public Property MaxBatchSize As Integer = 1000

    ''' <summary>
    ''' Cancellation token to stop batch reading safely.
    ''' </summary>
    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
