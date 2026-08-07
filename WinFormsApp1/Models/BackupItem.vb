Imports System.IO

''' <summary>
''' Sprint 24.3: data model representing a single backup record for the Backup History UI.
''' </summary>
Public Class BackupItem

    Public Property Name As String
    Public Property Path As String
    Public Property CreatedDate As DateTime
    Public Property SizeBytes As Long

    Public ReadOnly Property FormattedSize As String
        Get
            If SizeBytes < 1024 Then
                Return $"{SizeBytes} Bytes"
            ElseIf SizeBytes < 1024 * 1024 Then
                Return $"{Math.Round(SizeBytes / 1024.0, 2)} KB"
            Else
                Return $"{Math.Round(SizeBytes / (1024.0 * 1024.0), 2)} MB"
            End If
        End Get
    End Property

End Class
