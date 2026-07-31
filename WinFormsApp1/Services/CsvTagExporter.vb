Imports System.IO
Imports System.Text

' Dedicated CSV writer (Sprint 12.2). Owns everything CSV-specific -
' reading the repository, building the header/rows, escaping fields, and
' writing the file - so TagManagerControl only ever calls Export() and
' displays the returned ExportResult; it never builds a line of CSV text
' itself.
Public Class CsvTagExporter

    ' The 1-character string consisting of a single double-quote. Named so
    ' the escaping logic below reads clearly instead of counting quote
    ' characters in string literals.
    Private Const Quote As String = """"

    ' Always writes the header first, then exactly one row per Tag
    ' returned by repository.GetAll() - the complete repository, with no
    ' Search/Filter applied, per the sprint. Every field goes through
    ' EscapeField so the result is valid CSV (not a naive Join(",")).
    Public Shared Function Export(filePath As String, repository As TagRepository) As ExportResult

        Try

            Dim lines As New List(Of String)

            lines.Add("Name,Address,DataType,Group,Description,Enabled")

            Dim exportedCount As Integer = 0

            For Each tag As Tag In repository.GetAll()

                lines.Add(BuildRow(tag))
                exportedCount += 1

            Next

            File.WriteAllLines(filePath, lines, Encoding.UTF8)

            Return New ExportResult With {
                .Success = True,
                .ExportedCount = exportedCount,
                .FilePath = filePath,
                .ErrorMessage = Nothing
            }

        Catch ex As Exception

            Return New ExportResult With {
                .Success = False,
                .ExportedCount = 0,
                .FilePath = filePath,
                .ErrorMessage = ex.Message
            }

        End Try

    End Function

    Private Shared Function BuildRow(tag As Tag) As String

        Return String.Join(",", {
            EscapeField(tag.Name),
            EscapeField(tag.Address),
            EscapeField(tag.DataType),
            EscapeField(tag.Group),
            EscapeField(tag.Description),
            tag.Enabled.ToString().ToLowerInvariant()
        })

    End Function

    ' RFC4180-style escaping: a field is wrapped in quotes if it contains a
    ' comma, a quote, or a line break, and any quote inside it is doubled.
    ' A field with none of those characters is left exactly as-is - this
    ' is what keeps Sprint 12.1's plain Split(","c) parser able to read
    ' the common case unchanged.
    Private Shared Function EscapeField(value As String) As String

        If value Is Nothing Then
            Return ""
        End If

        Dim needsQuoting As Boolean =
            value.Contains(",") OrElse
            value.Contains(Quote) OrElse
            value.Contains(vbCr) OrElse
            value.Contains(vbLf)

        If Not needsQuoting Then
            Return value
        End If

        Return Quote & value.Replace(Quote, Quote & Quote) & Quote

    End Function

End Class
