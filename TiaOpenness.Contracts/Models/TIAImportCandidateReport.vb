' TIA Openness Out-of-Process Host Task: TiaOpennessHost's response to the
' ImportDataBlockMembers IPC call - every member that mapped onto a simple
' S7 address becomes one Candidates entry; every member/block that didn't
' (array, struct-only, unavailable block number/interface) becomes one
' SkippedEntries message, in the exact wording
' TIAProjectService.CollectImportableTags used to produce inline.
Public Class TIAImportCandidateReport

    Public Property Candidates As New List(Of TIAImportCandidateInfo)

    Public Property SkippedEntries As New List(Of String)

    ' Sprint 4.4 - Repository Integration & Automatic Address Generation:
    ' the Data Block's number, needed to format a calculated offset into a
    ' DB-prefixed address string (e.g. "DB310.DBW0"). Nullable because
    ' TryGetBlockNumber (TiaEngine) can fail to read it - a missing number
    ' means no address can be safely formatted for this block, not that it
    ' defaults to DB0.
    Public Property DBNumber As Integer?

End Class
