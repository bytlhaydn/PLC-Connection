' Validates every Tag already stored in TagRepository (Sprint 12.3) - a
' health check over existing data, not a gate on Add/Edit/Import. Purely
' read-only: only ever calls repository.GetAll() and TagValidator.Validate,
' never Add/Update/Enable/Disable, so no Tag is ever modified here.
Public Class RepositoryValidator

    ' Reuses TagValidator.Validate exactly as TagEditorForm/CsvTagImporter
    ' do - same rules, same ValidationResult type. Each tag is validated
    ' with editingId:=tag.Id, the same way TagEditorForm validates an
    ' in-progress edit: this excludes the tag from being flagged as a
    ' "duplicate of itself" when checking Name/Address uniqueness against
    ' the rest of the repository.
    Public Shared Function Validate(repository As TagRepository) As ValidationReport

        Dim report As New ValidationReport()

        For Each tag As Tag In repository.GetAll()

            report.TotalTags += 1

            Dim result As ValidationResult = TagValidator.Validate(tag, repository, editingId:=tag.Id)

            If result.IsValid Then

                report.ValidTags += 1

            Else

                report.InvalidTags += 1

                report.Errors.Add(New ValidationError With {
                    .TagName = tag.Name,
                    .Address = tag.Address,
                    .Message = result.ErrorMessage
                })

            End If

        Next

        Return report

    End Function

End Class
