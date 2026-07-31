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
    Public Shared Function Validate(tag As Tag,
                                     repository As TagRepository,
                                     editingId As Guid?) As ValidationResult

        If String.IsNullOrWhiteSpace(tag.Name) Then
            Return ValidationResult.Failure("Tag Name cannot be empty.")
        End If

        If String.IsNullOrWhiteSpace(tag.Address) Then
            Return ValidationResult.Failure("PLC Address cannot be empty.")
        End If

        If String.IsNullOrWhiteSpace(tag.DataType) Then
            Return ValidationResult.Failure("Data Type must be selected.")
        End If

        If Not AddressPattern.IsMatch(tag.Address.Trim()) Then

            Return ValidationResult.Failure(
                $"'{tag.Address}' is not a valid PLC address." & vbCrLf &
                "Examples: I0.0, Q5.2, M20.7, DB1.DBX0.0, DB1.DBB2, DB1.DBW4, DB1.DBD8")

        End If

        ' Duplicate Name / Address - reuses the repository's existing
        ' GetAll() rather than adding a new repository search method; a
        ' single pass checks both conditions instead of two separate scans.
        For Each existing As Tag In repository.GetAll()

            If editingId.HasValue AndAlso existing.Id = editingId.Value Then
                Continue For
            End If

            If String.Equals(existing.Name, tag.Name, StringComparison.OrdinalIgnoreCase) Then
                Return ValidationResult.Failure($"A tag named '{tag.Name}' already exists.")
            End If

            If String.Equals(existing.Address, tag.Address, StringComparison.OrdinalIgnoreCase) Then
                Return ValidationResult.Failure($"PLC Address '{tag.Address}' is already used by tag '{existing.Name}'.")
            End If

        Next

        Return ValidationResult.Success()

    End Function

End Class
