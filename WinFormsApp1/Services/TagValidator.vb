Imports System.Text.RegularExpressions

' Result of a TagValidator check. Returned instead of showing a MessageBox
' directly, so the UI layer (TagEditorForm) decides how/whether to display
' the error.
Public Class ValidationResult

    Public ReadOnly Property IsValid As Boolean
    Public ReadOnly Property ErrorMessage As String

    Private Sub New(isValid As Boolean, errorMessage As String)
        Me.IsValid = isValid
        Me.ErrorMessage = errorMessage
    End Sub

    Public Shared Function Success() As ValidationResult
        Return New ValidationResult(True, Nothing)
    End Function

    Public Shared Function Failure(errorMessage As String) As ValidationResult
        Return New ValidationResult(False, errorMessage)
    End Function

End Class

' UI-layer validation for Tag creation/editing (Sprint 11.7). Deliberately
' not part of TagRepository - the repository stores data and assumes it is
' already valid; this class is what TagEditorForm calls before Save to
' decide whether a Repository.Add()/Update() call should happen at all.
Public Class TagValidator

    ' Matches exactly the Siemens address forms the sprint lists:
    '   I/Q/M bit addresses  - I0.0, Q5.2, M20.7           (byte.bit, bit 0-7)
    '   DB bit address       - DB1.DBX0.0, DB100.DBX10.3   (DB<n>.DBX<byte>.<bit>)
    '   DB byte/word/dword   - DB1.DBB2, DB1.DBW4, DB1.DBD8
    ' Case-insensitive so "db1.dbx0.0" is accepted the same as "DB1.DBX0.0".
    Private Shared ReadOnly AddressPattern As New Regex(
        "^([IQM]\d+\.[0-7])$|^(DB\d+\.(DBX\d+\.[0-7]|DBB\d+|DBW\d+|DBD\d+))$",
        RegexOptions.IgnoreCase)

    ' Single validation entry point used identically for Add and Edit -
    ' editingId is Nothing for Add; for Edit it is the Id of the tag being
    ' edited, so that same tag is excluded when checking for duplicate
    ' Name/Address against the rest of the repository.
    '
    ' TIA Tag Import Redesign - Phase 1: requireAddress defaults to True so
    ' every existing caller (TagEditorForm, CsvTagImporter,
    ' RepositoryValidator, TIASynchronizationService) keeps requiring a
    ' real PLC address exactly as before. TIAProjectService.
    ' ImportDataBlockMembers is the only caller that passes False - TIA
    ' Openness V18 never exposes a byte/bit offset (see TiaEngine.
    ' ImportDataBlockMembersFromExport's remarks), so a TIA-imported tag
    ' legitimately has no address yet; address validation for those tags is
    ' deferred to whichever later step actually needs one (PLC assignment,
    ' read, write, watch mode), none of which this task touches.
    Public Shared Function Validate(tag As Tag,
                                     repository As TagRepository,
                                     editingId As Guid?,
                                     Optional requireAddress As Boolean = True) As ValidationResult

        If String.IsNullOrWhiteSpace(tag.Name) Then
            Return ValidationResult.Failure("Tag Name cannot be empty.")
        End If

        If requireAddress Then

            If String.IsNullOrWhiteSpace(tag.Address) Then
                Return ValidationResult.Failure("PLC Address cannot be empty.")
            End If

        End If

        If String.IsNullOrWhiteSpace(tag.DataType) Then
            Return ValidationResult.Failure("Data Type must be selected.")
        End If

        If requireAddress AndAlso Not AddressPattern.IsMatch(tag.Address.Trim()) Then

            Return ValidationResult.Failure(
                $"'{tag.Address}' is not a valid PLC address." & vbCrLf &
                "Examples: I0.0, Q5.2, M20.7, DB1.DBX0.0, DB1.DBB2, DB1.DBW4, DB1.DBD8")

        End If

        ' Duplicate (Group + Name) / Address - reuses the repository's
        ' existing GetAll() rather than adding a new repository search
        ' method; a single pass checks both conditions instead of two
        ' separate scans.
        '
        ' Tag Name Fix: uniqueness is (Group + Name), not Name alone -
        ' TIA-imported tag Names are now the exact symbolic member path as
        ' it appears in TIA Portal (e.g. "HatNo"), never DB-qualified, so
        ' the same member name legitimately repeats across different Data
        ' Blocks (db310_pc_haberlesme1.HatNo and db301_pc_haberlesme.HatNo
        ' are two different tags with the same Name but different Group).
        ' Applies uniformly to every caller (CSV import, manual Add/Edit,
        ' TIA import) rather than special-casing TIA tags, matching every
        ' other rule in this method. Address uniqueness intentionally
        ' stays global (not Group-scoped): a real S7 address identifies
        ' one physical memory location regardless of which Group a tag is
        ' filed under, so two tags in different Groups pointing at the
        ' same Address are still a genuine conflict. An empty Address
        ' (TIA-imported tags awaiting a real address) never counts as a
        ' duplicate of another empty Address.
        For Each existing As Tag In repository.GetAll()

            If editingId.HasValue AndAlso existing.Id = editingId.Value Then
                Continue For
            End If

            If String.Equals(existing.Name, tag.Name, StringComparison.OrdinalIgnoreCase) AndAlso
               String.Equals(If(existing.Group, ""), If(tag.Group, ""), StringComparison.OrdinalIgnoreCase) Then

                Return ValidationResult.Failure($"A tag named '{tag.Name}' already exists in group '{tag.Group}'.")

            End If

            If Not String.IsNullOrWhiteSpace(tag.Address) AndAlso
               String.Equals(existing.Address, tag.Address, StringComparison.OrdinalIgnoreCase) Then

                Return ValidationResult.Failure($"PLC Address '{tag.Address}' is already used by tag '{existing.Name}'.")

            End If

        Next

        Return ValidationResult.Success()

    End Function

End Class
