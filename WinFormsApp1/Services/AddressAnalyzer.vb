' Repository-wide PLC address usage analysis (Sprint 12.5). Purely
' read-only: only ever calls repository.GetAll(), never Add/Update/Enable/
' Disable, so no Tag is ever modified by running an analysis. Does not
' check whether an address is well-formed - that is TagValidator's
' responsibility; this class only classifies whatever string is present.
Public Class AddressAnalyzer

    ' Internal classification only - never exposed on a model property
    ' (AddressAnalysisEntry.Area is the plain, display-friendly String
    ' built from this).
    Private Enum AddressArea
        Input
        Output
        Marker
        DataBlock
        Unclassified
    End Enum

    Public Shared Function Analyze(repository As TagRepository) As AddressAnalysisReport

        Dim report As New AddressAnalysisReport()

        Dim dataBlockNumbers As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For Each tag As Tag In repository.GetAll()

            report.TotalTags += 1

            Select Case ClassifyAddress(tag.Address)

                Case AddressArea.Input
                    report.Inputs += 1

                Case AddressArea.Output
                    report.Outputs += 1

                Case AddressArea.Marker
                    report.Markers += 1

                Case AddressArea.DataBlock

                    report.DataBlocks += 1

                    Dim dbNumber As String = ExtractDbNumber(tag.Address)

                    If Not String.IsNullOrEmpty(dbNumber) Then
                        dataBlockNumbers.Add(dbNumber)
                    End If

                    ' AddressArea.Unclassified: counted in TotalTags only,
                    ' no dedicated report field - matches an address that
                    ' doesn't start with I/Q/M/DB (e.g. malformed data that
                    ' predates TagValidator, such as the Sprint 11.2 seed
                    ' tags added directly via TagRepository.Add()).

            End Select

        Next

        report.UniqueDataBlocks = dataBlockNumbers.Count

        AddEntryIfNonZero(report, "Inputs", report.Inputs)
        AddEntryIfNonZero(report, "Outputs", report.Outputs)
        AddEntryIfNonZero(report, "Markers", report.Markers)
        AddEntryIfNonZero(report, "Data Blocks", report.DataBlocks)

        Return report

    End Function

    Private Shared Sub AddEntryIfNonZero(report As AddressAnalysisReport, area As String, count As Integer)

        If count > 0 Then

            report.Entries.Add(New AddressAnalysisEntry With {
                .Area = area,
                .Count = count
            })

        End If

    End Sub

    ' Classifies purely by prefix (I / Q / M / DB) - the one place this
    ' decision is made, reused by the single loop in Analyze() rather than
    ' re-implemented per category.
    Private Shared Function ClassifyAddress(address As String) As AddressArea

        If String.IsNullOrWhiteSpace(address) Then
            Return AddressArea.Unclassified
        End If

        Dim trimmed As String = address.Trim()

        If trimmed.StartsWith("DB", StringComparison.OrdinalIgnoreCase) Then
            Return AddressArea.DataBlock
        End If

        Select Case Char.ToUpperInvariant(trimmed(0))

            Case "I"c
                Return AddressArea.Input

            Case "Q"c
                Return AddressArea.Output

            Case "M"c
                Return AddressArea.Marker

            Case Else
                Return AddressArea.Unclassified

        End Select

    End Function

    ' Pulls the numeric DB index out of an address already classified as
    ' DataBlock (e.g. "DB310.DBW2" -> "310"), used only to build the
    ' unique-Data-Block count. Returns "" if no digits follow "DB".
    Private Shared Function ExtractDbNumber(address As String) As String

        Dim trimmed As String = address.Trim()
        Dim digits As New Text.StringBuilder()
        Dim i As Integer = 2 ' skip the leading "DB"

        While i < trimmed.Length AndAlso Char.IsDigit(trimmed(i))
            digits.Append(trimmed(i))
            i += 1
        End While

        Return digits.ToString()

    End Function

End Class
