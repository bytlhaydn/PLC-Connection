Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text.Json

''' <summary>
''' Sprint 27.3: DTO representing a saved PLC Snapshot containing tag values and metadata.
''' Supports JSON serialization and file persistence.
''' </summary>
Public Class PlcSnapshot

    Public Property SnapshotId As Guid = Guid.NewGuid()
    Public Property Name As String
    Public Property Description As String
    Public Property CreatedAt As DateTime = DateTime.Now

    Public Property PlcId As Guid?
    Public Property PlcName As String

    Public Property TotalTagCount As Integer
    Public Property SuccessfulCount As Integer
    Public Property FailedCount As Integer
    Public Property TotalDurationMs As Long

    Public Property FilePath As String

    Public Property Items As New List(Of PlcSnapshotItem)()

    ''' <summary>
    ''' Serializes this snapshot to an indented JSON string.
    ''' </summary>
    Public Function ToJson() As String
        Dim options As New JsonSerializerOptions With {
            .WriteIndented = True
        }
        Return JsonSerializer.Serialize(Me, options)
    End Function

    ''' <summary>
    ''' Saves this snapshot to a specified JSON file on disk.
    ''' </summary>
    Public Sub SaveToFile(destinationPath As String)
        If String.IsNullOrWhiteSpace(destinationPath) Then
            Throw New ArgumentException("Destination file path cannot be empty.", NameOf(destinationPath))
        End If

        Dim folder = Path.GetDirectoryName(destinationPath)
        If Not String.IsNullOrWhiteSpace(folder) AndAlso Not Directory.Exists(folder) Then
            Directory.CreateDirectory(folder)
        End If

        Me.FilePath = destinationPath
        File.WriteAllText(destinationPath, ToJson())
    End Sub

    ''' <summary>
    ''' Deserializes a JSON string into a PlcSnapshot object.
    ''' </summary>
    Public Shared Function FromJson(json As String) As PlcSnapshot
        If String.IsNullOrWhiteSpace(json) Then Return Nothing
        Return JsonSerializer.Deserialize(Of PlcSnapshot)(json)
    End Function

    ''' <summary>
    ''' Loads and deserializes a PlcSnapshot from a JSON file on disk.
    ''' </summary>
    Public Shared Function LoadFromFile(sourcePath As String) As PlcSnapshot
        If Not File.Exists(sourcePath) Then
            Throw New FileNotFoundException($"Snapshot file not found: '{sourcePath}'")
        End If

        Dim json = File.ReadAllText(sourcePath)
        Dim snapshot = FromJson(json)
        If snapshot IsNot Nothing Then
            snapshot.FilePath = sourcePath
        End If
        Return snapshot
    End Function

End Class
