' Detects duplicate Tag Names and duplicate PLC Addresses already stored
' in TagRepository (Sprint 12.4). Purely read-only: only ever calls
' repository.GetAll(), never Add/Update/Enable/Disable, so nothing in the
' repository is ever modified by running an analysis.
Public Class DuplicateDetector

    Public Shared Function Detect(repository As TagRepository) As DuplicateReport

        Dim report As New DuplicateReport()

        DetectNameDuplicates(repository, report)
        DetectAddressDuplicates(repository, report)

        Return report

    End Function

    Private Shared Sub DetectNameDuplicates(repository As TagRepository, report As DuplicateReport)

        Dim groups As Dictionary(Of String, List(Of Tag)) =
            GroupByKey(repository, Function(tag) tag.Name)

        For Each group As KeyValuePair(Of String, List(Of Tag)) In groups

            If group.Value.Count > 1 Then

                report.DuplicateNameCount += 1

                report.Entries.Add(New DuplicateEntry With {
                    .DuplicateType = DuplicateType.Name,
                    .TagName = group.Value(0).Name,
                    .Address = Nothing,
                    .Occurrences = group.Value.Count
                })

            End If

        Next

    End Sub

    Private Shared Sub DetectAddressDuplicates(repository As TagRepository, report As DuplicateReport)

        Dim groups As Dictionary(Of String, List(Of Tag)) =
            GroupByKey(repository, Function(tag) tag.Address)

        For Each group As KeyValuePair(Of String, List(Of Tag)) In groups

            If group.Value.Count > 1 Then

                report.DuplicateAddressCount += 1

                report.Entries.Add(New DuplicateEntry With {
                    .DuplicateType = DuplicateType.Address,
                    .TagName = Nothing,
                    .Address = group.Value(0).Address,
                    .Occurrences = group.Value.Count
                })

            End If

        Next

    End Sub

    ' The one grouping algorithm shared by both Name and Address detection
    ' (an equivalent to LINQ's GroupBy, keyed case-insensitively via
    ' StringComparer.OrdinalIgnoreCase) - DetectNameDuplicates and
    ' DetectAddressDuplicates only differ in which field they group by and
    ' which DuplicateType/property they record, so the grouping itself is
    ' never duplicated.
    Private Shared Function GroupByKey(repository As TagRepository,
                                        keySelector As Func(Of Tag, String)) As Dictionary(Of String, List(Of Tag))

        Dim groups As New Dictionary(Of String, List(Of Tag))(StringComparer.OrdinalIgnoreCase)

        For Each tag As Tag In repository.GetAll()

            Dim key As String = keySelector(tag)

            If String.IsNullOrWhiteSpace(key) Then
                Continue For
            End If

            If Not groups.ContainsKey(key) Then
                groups(key) = New List(Of Tag)
            End If

            groups(key).Add(tag)

        Next

        Return groups

    End Function

End Class
