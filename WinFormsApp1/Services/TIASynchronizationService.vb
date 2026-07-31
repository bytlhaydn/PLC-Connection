' Compares an already-produced TIADataBlockMemberReport (from
' TIAProjectService.GetDataBlockMembers()) against a TagRepository, purely
' as analysis - never calls Add/Update/Enable/Disable, so the repository
' is never modified by running a preview. Deliberately has no
' Siemens.Engineering dependency of any kind and takes no TIAProjectService
' reference: everything it needs is already plain data on
' TIADataBlockMemberInfo, plus S7AddressBuilder (also Siemens-free) and
' TagValidator (already UI-layer-safe).
Public Class TIASynchronizationService

    Public Shared Function Compare(memberReport As TIADataBlockMemberReport, repository As TagRepository) As TIASynchronizationReport

        LoggingService.Instance.LogInfo("Synchronization preview started.", "TIASynchronizationService")

        Try

            Dim report As New TIASynchronizationReport()

            For Each member As TIADataBlockMemberInfo In memberReport.Members

                Dim entry As TIASynchronizationEntry = BuildEntry(member, repository)

                report.Entries.Add(entry)

                Select Case entry.Status

                    Case TIASynchronizationStatus.[New]
                        report.NewCount += 1

                    Case TIASynchronizationStatus.Existing
                        report.ExistingCount += 1

                    Case TIASynchronizationStatus.Changed
                        report.ChangedCount += 1

                    Case TIASynchronizationStatus.Invalid
                        report.InvalidCount += 1

                End Select

            Next

            LoggingService.Instance.LogInfo(
                $"Synchronization preview completed (New: {report.NewCount}, Existing: {report.ExistingCount}, " &
                $"Changed: {report.ChangedCount}, Invalid: {report.InvalidCount}).",
                "TIASynchronizationService")

            Return report

        Catch ex As Exception

            LoggingService.Instance.LogError($"Synchronization preview failed: {ex.Message}", "TIASynchronizationService")
            Throw New InvalidOperationException($"Failed to preview synchronization: {ex.Message}", ex)

        End Try

    End Function

    ' Builds the one candidate Tag a real import would produce for this
    ' member (same naming/address/data-type rules as
    ' TIAProjectService.CollectImportableTags, via the same shared
    ' S7AddressBuilder), then classifies it:
    '   Invalid  - no simple S7 address available, or TagValidator rejects it
    '   New      - no Tag with this Name exists yet
    '   Existing - a Tag with this Name exists and Address/Description/
    '              DataType all match
    '   Changed  - a Tag with this Name exists but at least one of
    '              Address/Description/DataType differs
    Private Shared Function BuildEntry(member As TIADataBlockMemberInfo, repository As TagRepository) As TIASynchronizationEntry

        Dim candidateName As String = BuildTagName(member)
        Dim existingTag As Tag = repository.GetByName(candidateName)

        If member.IsArray OrElse Not member.DataBlockNumber.HasValue Then

            Return New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = "",
                .Status = TIASynchronizationStatus.Invalid,
                .Description = "No simple S7 address available (array member, or Data Block number unavailable)."
            }

        End If

        Dim address As String = Nothing
        Dim mappedDataType As String = Nothing

        If Not S7AddressBuilder.TryBuildAddress(member.DataBlockNumber.Value, member.Offset, member.DataType, address, mappedDataType) Then

            Return New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = "",
                .Status = TIASynchronizationStatus.Invalid,
                .Description = $"Data type '{member.DataType}' has no simple S7 address."
            }

        End If

        Dim candidateTag As New Tag With {
            .Name = candidateName,
            .Address = address,
            .DataType = mappedDataType,
            .Group = member.DataBlockName,
            .Description = member.Comment,
            .Enabled = True
        }

        ' editingId excludes the same-named existing tag (if any) from
        ' TagValidator's duplicate Name/Address check - identical to how
        ' TagEditorForm validates an in-progress edit. Without this, every
        ' Existing/Changed match would be wrongly reported as a duplicate-
        ' name validation failure instead of being compared field by field.
        Dim editingId As Guid? = If(existingTag IsNot Nothing, CType(existingTag.Id, Guid?), Nothing)

        Dim validation As ValidationResult = TagValidator.Validate(candidateTag, repository, editingId)

        If Not validation.IsValid Then

            Return New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = address,
                .Status = TIASynchronizationStatus.Invalid,
                .Description = validation.ErrorMessage
            }

        End If

        If existingTag Is Nothing Then

            Return New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = address,
                .Status = TIASynchronizationStatus.[New],
                .Description = "Not present in TagRepository."
            }

        End If

        Dim addressMatches As Boolean = String.Equals(existingTag.Address, address, StringComparison.OrdinalIgnoreCase)
        Dim descriptionMatches As Boolean = String.Equals(If(existingTag.Description, ""), If(candidateTag.Description, ""), StringComparison.Ordinal)
        Dim dataTypeMatches As Boolean = String.Equals(existingTag.DataType, mappedDataType, StringComparison.OrdinalIgnoreCase)

        If addressMatches AndAlso descriptionMatches AndAlso dataTypeMatches Then

            Return New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = address,
                .Status = TIASynchronizationStatus.Existing,
                .Description = "Matches TagRepository exactly."
            }

        End If

        Return New TIASynchronizationEntry With {
            .TagName = candidateName,
            .Address = address,
            .Status = TIASynchronizationStatus.Changed,
            .Description = BuildChangeDescription(addressMatches, descriptionMatches, dataTypeMatches)
        }

    End Function

    Private Shared Function BuildChangeDescription(addressMatches As Boolean, descriptionMatches As Boolean, dataTypeMatches As Boolean) As String

        Dim changes As New List(Of String)

        If Not addressMatches Then changes.Add("Address")
        If Not descriptionMatches Then changes.Add("Description")
        If Not dataTypeMatches Then changes.Add("DataType")

        Return "Changed: " & String.Join(", ", changes)

    End Function

    Private Shared Function BuildTagName(member As TIADataBlockMemberInfo) As String

        Return S7AddressBuilder.BuildTagName(member.DataBlockName, member.MemberName)

    End Function

End Class
