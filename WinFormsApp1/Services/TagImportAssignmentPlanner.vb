''' <summary>
''' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: classifies
''' every imported candidate against the repository's existing tags and
''' decides exactly what should happen to it - never touches
''' TagRepository itself (no Add/Update/Save call anywhere in this class),
''' so it can be tested without a live TIA Openness pipe or a database,
''' unlike TIAProjectService.ImportDataBlockMembers itself.
''' </summary>
''' <remarks>
''' Assignment rules (Sprint 5.1):
''' - No existing tag with this (Group, Name) -&gt; brand-new, assigned to
'''   the selected PLC.
''' - Existing tag already assigned to the selected PLC -&gt; left
'''   completely untouched (not even included in the plan) - "keep it, do
'''   not overwrite unnecessarily."
''' - Existing tag assigned to a DIFFERENT PLC -&gt; never reassigned;
'''   reported as an error instead.
''' - Existing tag not assigned to any PLC yet -&gt; assigned now, with its
'''   calculated Address/DataType refreshed to match this import.
''' - Two candidates in the same import batch sharing a (Group, Name) key
'''   -&gt; only the first is planned; the rest are reported as duplicates
'''   within the batch (TagValidator alone cannot see a tag that is only
'''   staged here, not yet persisted).
''' </remarks>
Public Class TagImportAssignmentPlanner

    Public Shared Function Plan(addressResults As IReadOnlyList(Of TagAddressGenerationResult),
                                 repository As TagRepository,
                                 plcId As Guid,
                                 plcName As String) As TagImportAssignmentPlan

        Dim newTags As New List(Of Tag)
        Dim updatedExisting As New List(Of (Live As Tag, Updated As Tag))
        Dim errors As New List(Of String)
        Dim stagedKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Dim importedCount As Integer = 0
        Dim addressesGeneratedCount As Integer = 0
        Dim assignedCount As Integer = 0
        Dim alreadyAssignedCount As Integer = 0
        Dim wrongPlcCount As Integer = 0
        Dim skippedCount As Integer = 0

        For Each addressResult As TagAddressGenerationResult In addressResults

            Dim tag As Tag = addressResult.Tag

            If addressResult.IsResolved Then
                tag.Address = addressResult.GeneratedAddress
                addressesGeneratedCount += 1
            End If

            Dim key As String = $"{tag.Group}::{tag.Name}"
            Dim existingTag As Tag = repository.GetByNameAndGroup(tag.Name, tag.Group)

            If existingTag Is Nothing AndAlso stagedKeys.Contains(key) Then

                skippedCount += 1
                errors.Add($"{tag.Group}.{tag.Name}: duplicate within this import batch - already staged for import.")

            ElseIf existingTag Is Nothing Then

                tag.PLCId = plcId
                tag.PLCName = plcName

                Dim validation As ValidationResult = TagValidator.Validate(tag, repository, editingId:=Nothing, requireAddress:=False)

                If validation.IsValid Then

                    newTags.Add(tag)
                    stagedKeys.Add(key)
                    importedCount += 1
                    assignedCount += 1

                Else

                    skippedCount += 1
                    errors.Add($"{tag.Group}.{tag.Name}: {validation.ErrorMessage}")

                End If

            ElseIf existingTag.PLCId.HasValue AndAlso existingTag.PLCId.Value = plcId Then

                alreadyAssignedCount += 1
                assignedCount += 1

            ElseIf existingTag.PLCId.HasValue Then

                wrongPlcCount += 1
                errors.Add($"{tag.Group}.{tag.Name}: already exists and is assigned to a different PLC ('{existingTag.PLCName}') - not reassigned.")

            Else

                Dim updatedCopy As New Tag With {
                    .Id = existingTag.Id,
                    .Name = existingTag.Name,
                    .Address = tag.Address,
                    .DataType = tag.DataType,
                    .Group = existingTag.Group,
                    .Description = existingTag.Description,
                    .Enabled = existingTag.Enabled,
                    .PLCId = plcId,
                    .PLCName = plcName
                }

                Dim validation As ValidationResult = TagValidator.Validate(updatedCopy, repository, editingId:=existingTag.Id, requireAddress:=False)

                If validation.IsValid Then

                    updatedExisting.Add((existingTag, updatedCopy))
                    assignedCount += 1

                Else

                    skippedCount += 1
                    errors.Add($"{tag.Group}.{tag.Name}: {validation.ErrorMessage}")

                End If

            End If

            If Not addressResult.IsResolved Then
                errors.Add($"{tag.Group}.{tag.Name}: {addressResult.FailureMessage}")
            End If

        Next

        Return New TagImportAssignmentPlan(
            newTags, updatedExisting,
            importedCount, addressesGeneratedCount, assignedCount,
            alreadyAssignedCount, wrongPlcCount, skippedCount, errors)

    End Function

End Class
