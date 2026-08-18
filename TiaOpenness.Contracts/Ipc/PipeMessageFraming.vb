Imports System.IO
Imports System.IO.Pipes
Imports System.Text

' TIA Openness Out-of-Process Host Task: the one place the Named Pipe wire
' framing (a 4-byte little-endian length prefix followed by that many UTF-8
' JSON bytes) is implemented - shared, unchanged, by both
' TIAProjectService's client-side pipe calls (net10.0-windows) and
' Program.vb's server-side pipe loop (net48), so the two sides can never
' drift into two different, incompatible framings.
Public Class PipeMessageFraming

    Public Shared Sub WriteMessage(stream As PipeStream, json As String)

        Dim bytes As Byte() = Encoding.UTF8.GetBytes(If(json, String.Empty))
        Dim lengthBytes As Byte() = BitConverter.GetBytes(bytes.Length)

        stream.Write(lengthBytes, 0, lengthBytes.Length)
        stream.Write(bytes, 0, bytes.Length)
        stream.Flush()

    End Sub

    Public Shared Function ReadMessage(stream As PipeStream) As String

        Dim lengthBytes(3) As Byte
        ReadExact(stream, lengthBytes, 4)

        Dim length As Integer = BitConverter.ToInt32(lengthBytes, 0)

        If length = 0 Then
            Return String.Empty
        End If

        Dim buffer(length - 1) As Byte
        ReadExact(stream, buffer, length)

        Return Encoding.UTF8.GetString(buffer)

    End Function

    ' PipeStream.Read can return fewer bytes than requested even mid-
    ' message (same as any Stream) - this loops until either the full
    ' count has been read or the pipe has closed.
    Private Shared Sub ReadExact(stream As PipeStream, buffer As Byte(), count As Integer)

        Dim totalRead As Integer = 0

        While totalRead < count

            Dim read As Integer = stream.Read(buffer, totalRead, count - totalRead)

            If read = 0 Then
                Throw New IOException("Pipe closed before the expected message was fully received.")
            End If

            totalRead += read

        End While

    End Sub

End Class
