Imports System.IO

' Dedicated CSV -> Tag import service (Sprint 12.1). Owns everything CSV-
' specific - reading the file, splitting rows, converting fields into a
' Tag - so TagManagerControl only ever calls Import() and displays the
' returned ImportResult; it never parses a line of CSV itself.
Public Class CsvTagImporter

    ' Name, Address, DataType, Group, Description, Enabled
    Private Const ExpectedColumnCount As Integer = 6

    ' Reads the whole file, skips the header row, and turns every
    ' remaining non-blank line into a Tag. Each Tag is validated with the
    ' exact same TagValidator.Validate(...) call TagEditorForm uses for
    ' manual Add/Edit (editingId:=Nothing, since every imported row is a
    ' new tag) - no separate/duplicated validation rules exist for import.
    ' A row that fails to parse or fails validation is skipped and
    ' recorded in ImportResult.Errors; the loop always continues to the
    ' next row rather than aborting the whole file.
    Public Shared Function Import(filePath As String, repository As TagRepository) As ImportResult

        Dim result As New ImportResult()

        Dim lines() As String = File.ReadAllLines(filePath)

        For lineIndex As Integer = 1 To lines.Length - 1 ' index 0 is the header row

            Dim line As String = lines(lineIndex)

            If String.IsNullOrWhiteSpace(line) Then
                Continue For
            End If

            Dim rowNumber As Integer = lineIndex + 1 ' 1-based, matches the file's actual line number

            Dim tag As Tag = Nothing
            Dim parseError As String = Nothing

            If Not TryParseRow(line, tag, parseError) Then

                result.SkippedCount += 1
                result.Errors.Add($"Row {rowNumber}: {parseError}")
                Continue For

            End If

            ' Reuse of TagValidator, exactly as manual Add/Edit uses it -
            ' this is the same rule set (empty fields, address format,
            ' duplicate Name/Address against the repository's current
            ' contents, which already includes any tags this same import
            ' has added so far).
            Dim validation As ValidationResult = TagValidator.Validate(tag, repository, editingId:=Nothing)

            If Not validation.IsValid Then

                result.SkippedCount += 1
                result.Errors.Add($"Row {rowNumber}: {validation.ErrorMessage}")
                Continue For

            End If

            repository.Add(tag)
            result.ImportedCount += 1

        Next

        Return result

    End Function

    Private Shared Function TryParseRow(line As String, ByRef tag As Tag, ByRef errorMessage As String) As Boolean

        Dim fields() As String = SplitCsvLine(line)

        If fields.Length < ExpectedColumnCount Then

            errorMessage = "Expected 6 columns (Name, Address, DataType, Group, Description, Enabled)."
            Return False

        End If

        Dim enabledValue As Boolean

        If Not Boolean.TryParse(CleanField(fields(5)), enabledValue) Then

            errorMessage = $"'{fields(5).Trim()}' is not a valid Enabled value (expected true/false)."
            Return False

        End If

        tag = New Tag With {
            .Name = CleanField(fields(0)),
            .Address = CleanField(fields(1)),
            .DataType = CleanField(fields(2)),
            .Group = CleanField(fields(3)),
            .Description = CleanField(fields(4)),
            .Enabled = enabledValue
        }

        errorMessage = Nothing
        Return True

    End Function

    Private Shared Function CleanField(value As String) As String

        Return value.Trim()

    End Function

    ' Quote-aware field splitter (RFC4180-style), matching what
    ' CsvTagExporter produces: a field wrapped in double quotes may
    ' contain commas, and a doubled quote ("") inside a quoted field
    ' represents one literal quote character. Without this, a Description
    ' like "Motor, Main" (exported as "Motor, Main") would be split into
    ' two columns on its internal comma and misalign every following
    ' field. Plain, unquoted fields (the common case, including every
    ' example in Sprint 12.1) behave exactly like a simple comma split.
    Private Shared Function SplitCsvLine(line As String) As String()

        Dim fields As New List(Of String)
        Dim current As New Text.StringBuilder()
        Dim insideQuotes As Boolean = False
        Dim i As Integer = 0

        While i < line.Length

            Dim c As Char = line(i)

            If insideQuotes Then

                If c = """"c Then

                    If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                        current.Append(""""c)
                        i += 1
                    Else
                        insideQuotes = False
                    End If

                Else

                    current.Append(c)

                End If

            Else

                If c = """"c Then

                    insideQuotes = True

                ElseIf c = ","c Then

                    fields.Add(current.ToString())
                    current.Clear()

                Else

                    current.Append(c)

                End If

            End If

            i += 1

        End While

        fields.Add(current.ToString())

        Return fields.ToArray()

    End Function

End Class
