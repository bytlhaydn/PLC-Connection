' Compares (Sprint 13.8) and now also applies (Sprint 13.9) an already-
' produced TIADataBlockMemberReport (from
' TIAProjectService.GetDataBlockMembers()) against a TagRepository.
' Deliberately has no Siemens.Engineering dependency of any kind and takes
' no TIAProjectService reference: everything it needs is already plain
' data on TIADataBlockMemberInfo, plus S7AddressBuilder (also Siemens-free)
' and TagValidator (already UI-layer-safe). Never deletes a Tag and never
' touches a Tag it didn't itself Add or Update.
'
' TIA Tag Import Redesign - Phase 1 review (Synchronization Safety):
' GetDataBlockMembers() still reads DataType/Offset via
' Member.GetAttribute, which TIA Openness V18 does not support (see
' TiaEngine.ImportDataBlockMembersFromExport's remarks) - every member it
' returns therefore always has a blank DataType/Offset, so
' BuildCandidate's S7AddressBuilder.TryBuildAddress call below always
' fails and every member is always classified Invalid. Confirmed safe with
' respect to the symbolic tags TIA Tag Import Redesign - Phase 1 adds to
' the same repository (Name = "{DbName}.{MemberPath}", Address = "",
' never touched by Add/UpdateByName here) for two independent reasons:
' (1) Invalid candidates are always skipped, never Added/Updated, so
' nothing from this class ever overwrites an existing Tag's Address
' (valid or empty) or deletes anything - Delete is never called anywhere
' in this class; (2) even if that changes, this service's own
' BuildTagName (S7AddressBuilder.BuildTagName, underscore-joined) never
' produces the same Name as a Phase 1 symbolic import (dot-joined), so a
' Sprint 13.8/13.9 candidate cannot resolve to the same repository Tag a
' TIA-imported symbolic tag uses.
Public Class TIASynchronizationService

    ' Bundles one member's classification (used for display, Compare())
    ' with the actual candidate Tag that classification was computed
    ' from (used to perform the real Add/Update, ExecuteSynchronization())
    ' - both come from the single BuildCandidate call per member, so the
    ' classification logic from Sprint 13.8 is never re-derived.
    Private Class SynchronizationCandidate
        Public Property Entry As TIASynchronizationEntry
        Public Property CandidateTag As Tag
    End Class

    Public Shared Function Compare(memberReport As TIADataBlockMemberReport, repository As TagRepository) As TIASynchronizationReport

        LoggingService.Instance.LogInfo("Synchronization preview started.", "TIASynchronizationService")

        Try

            Dim report As New TIASynchronizationReport()

            For Each member As TIADataBlockMemberInfo In memberReport.Members

                Dim entry As TIASynchronizationEntry = BuildCandidate(member, repository).Entry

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

    ' Applies the Sprint 13.8 comparison instead of just displaying it:
    '   New      -> repository.Add(candidateTag)
    '   Changed  -> repository.UpdateByName(candidateTag.Name, candidateTag)
    '   Existing -> skipped (already correct, nothing to do)
    '   Invalid  -> skipped (same reason Compare() would have shown)
    ' Reuses BuildCandidate - the exact same classification method
    ' Compare() uses - so a member is never classified differently between
    ' a preview and the real run. Each member's Add/Update is wrapped in
    ' its own Try/Catch so one failing tag can never abort the rest of the
    ' synchronization; the failure is recorded in Messages and processing
    ' continues with the next member. Never deletes anything - a Tag
    ' already in the repository whose member no longer exists in TIA (or
    ' never existed there) is simply never visited by this loop.
    Public Shared Function ExecuteSynchronization(memberReport As TIADataBlockMemberReport, repository As TagRepository) As TIASynchronizationResult

        LoggingService.Instance.LogInfo("Synchronization started.", "TIASynchronizationService")

        Dim result As New TIASynchronizationResult()

        For Each member As TIADataBlockMemberInfo In memberReport.Members

            Dim candidate As SynchronizationCandidate = BuildCandidate(member, repository)

            Try

                Select Case candidate.Entry.Status

                    Case TIASynchronizationStatus.[New]

                        repository.Add(candidate.CandidateTag)
                        result.AddedCount += 1

                    Case TIASynchronizationStatus.Changed

                        If repository.UpdateByName(candidate.CandidateTag.Name, candidate.CandidateTag) Then

                            result.UpdatedCount += 1

                        Else

                            ' Shouldn't happen - Changed only gets returned
                            ' when a same-named tag was already found - but
                            ' handled instead of assumed, per "never abort
                            ' because of one Tag."
                            result.FailedCount += 1
                            result.Messages.Add($"{candidate.Entry.TagName}: expected an existing tag to update but none was found.")

                        End If

                    Case TIASynchronizationStatus.Existing

                        result.SkippedCount += 1

                    Case TIASynchronizationStatus.Invalid

                        result.SkippedCount += 1
                        result.Messages.Add($"{candidate.Entry.TagName}: {candidate.Entry.Description}")

                End Select

            Catch ex As Exception

                result.FailedCount += 1
                result.Messages.Add($"{candidate.Entry.TagName}: {ex.Message}")

            End Try

        Next

        LoggingService.Instance.LogInfo(
            $"Synchronization completed (Added: {result.AddedCount}, Updated: {result.UpdatedCount}, " &
            $"Skipped: {result.SkippedCount}, Failed: {result.FailedCount}).",
            "TIASynchronizationService")

        Return result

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
    ' CandidateTag is populated whenever Status isn't Invalid - it's
    ' exactly what ExecuteSynchronization() Adds or passes to
    ' UpdateByName().
    Private Shared Function BuildCandidate(member As TIADataBlockMemberInfo, repository As TagRepository) As SynchronizationCandidate

        Dim candidateName As String = BuildTagName(member)
        Dim existingTag As Tag = repository.GetByName(candidateName)

        If member.IsArray OrElse Not member.DataBlockNumber.HasValue Then

            Return New SynchronizationCandidate With {
                .Entry = New TIASynchronizationEntry With {
                    .TagName = candidateName,
                    .Address = "",
                    .Status = TIASynchronizationStatus.Invalid,
                    .Description = "No simple S7 address available (array member, or Data Block number unavailable)."
                },
                .CandidateTag = Nothing
            }

        End If

        Dim address As String = Nothing
        Dim mappedDataType As String = Nothing

        If Not S7AddressBuilder.TryBuildAddress(member.DataBlockNumber.Value, member.Offset, member.DataType, address, mappedDataType) Then

            Return New SynchronizationCandidate With {
                .Entry = New TIASynchronizationEntry With {
                    .TagName = candidateName,
                    .Address = "",
                    .Status = TIASynchronizationStatus.Invalid,
                    .Description = $"Data type '{member.DataType}' has no simple S7 address."
                },
                .CandidateTag = Nothing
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

            Return New SynchronizationCandidate With {
                .Entry = New TIASynchronizationEntry With {
                    .TagName = candidateName,
                    .Address = address,
                    .Status = TIASynchronizationStatus.Invalid,
                    .Description = validation.ErrorMessage
                },
                .CandidateTag = Nothing
            }

        End If

        If existingTag Is Nothing Then

            Return New SynchronizationCandidate With {
                .Entry = New TIASynchronizationEntry With {
                    .TagName = candidateName,
                    .Address = address,
                    .Status = TIASynchronizationStatus.[New],
                    .Description = "Not present in TagRepository."
                },
                .CandidateTag = candidateTag
            }

        End If

        Dim addressMatches As Boolean = String.Equals(existingTag.Address, address, StringComparison.OrdinalIgnoreCase)
        Dim descriptionMatches As Boolean = String.Equals(If(existingTag.Description, ""), If(candidateTag.Description, ""), StringComparison.Ordinal)
        Dim dataTypeMatches As Boolean = String.Equals(existingTag.DataType, mappedDataType, StringComparison.OrdinalIgnoreCase)

        If addressMatches AndAlso descriptionMatches AndAlso dataTypeMatches Then

            Return New SynchronizationCandidate With {
                .Entry = New TIASynchronizationEntry With {
                    .TagName = candidateName,
                    .Address = address,
                    .Status = TIASynchronizationStatus.Existing,
                    .Description = "Matches TagRepository exactly."
                },
                .CandidateTag = candidateTag
            }

        End If

        Return New SynchronizationCandidate With {
            .Entry = New TIASynchronizationEntry With {
                .TagName = candidateName,
                .Address = address,
                .Status = TIASynchronizationStatus.Changed,
                .Description = BuildChangeDescription(addressMatches, descriptionMatches, dataTypeMatches)
            },
            .CandidateTag = candidateTag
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
