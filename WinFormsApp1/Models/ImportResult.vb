' Outcome of a CsvTagImporter.Import() or TIAProjectService.
' ImportDataBlockMembers() call. TagManagerControl reads these properties
' to build its summary MessageBox - it never inspects individual rows
' itself.
Public Class ImportResult

    Public Property ImportedCount As Integer = 0

    Public Property SkippedCount As Integer = 0

    Public Property Errors As New List(Of String)

    ' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: only ever
    ' populated by TIAProjectService.ImportDataBlockMembers (CsvTagImporter
    ' leaves every property below at its default 0/Nothing, since it has
    ' no PLC-assignment or address-generation step of its own).

    ''' <summary>How many candidates received a generated PLC address (resolved, regardless of PLC assignment outcome).</summary>
    Public Property AddressesGeneratedCount As Integer = 0

    ''' <summary>The PLC every successfully-processed tag was assigned (or confirmed already assigned) to.</summary>
    Public Property AssignedPlcName As String = Nothing

    ''' <summary>Tags newly assigned to the selected PLC (brand-new tags, or existing-but-previously-unassigned tags) plus tags already correctly assigned to it.</summary>
    Public Property AssignedCount As Integer = 0

    ''' <summary>Tags that ended the import with no PLC assignment at all - expected to be 0 for a successful import.</summary>
    Public Property UnassignedCount As Integer = 0

    ''' <summary>Existing tags that already belonged to the selected PLC before this import - left untouched, not re-written.</summary>
    Public Property AlreadyAssignedToSelectedPlcCount As Integer = 0

    ''' <summary>Existing tags that belong to a DIFFERENT PLC - never silently reassigned; reported in Errors individually too.</summary>
    Public Property WrongPlcCount As Integer = 0

    ''' <summary>Tags sharing the same (Group, Name) key found more than once in the repository after import - expected to be 0; a non-zero value indicates a genuine data problem, never expected in normal operation.</summary>
    Public Property DuplicateAssignmentCount As Integer = 0

    ''' <summary>False if the whole import was rolled back (see TIAProjectService's remarks) - when False, every count above is 0 and no Tag was changed.</summary>
    Public Property Committed As Boolean = True

End Class
