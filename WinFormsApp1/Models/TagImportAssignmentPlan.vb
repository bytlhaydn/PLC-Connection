''' <summary>
''' Sprint 5.1 - Automatic PLC Assignment for Imported Tags:
''' TagImportAssignmentPlanner.Plan's result - which Tags to add, which
''' existing Tags to update, and the statistics TIAProjectService folds
''' into ImportResult. Nothing here has touched TagRepository yet -
''' committing the plan is a separate step (TagRepository.CommitImportBatch).
''' </summary>
Public Class TagImportAssignmentPlan

    ''' <summary>Brand-new Tags to insert, already carrying the target PLC's assignment.</summary>
    Public ReadOnly Property NewTags As IReadOnlyList(Of Tag)

    ''' <summary>Existing Tags (found unassigned) paired with an updated copy carrying the new assignment/refreshed fields - see TagRepository.CommitImportBatch for why the live object is not mutated here.</summary>
    Public ReadOnly Property UpdatedExisting As IReadOnlyList(Of (Live As Tag, Updated As Tag))

    Public ReadOnly Property ImportedCount As Integer
    Public ReadOnly Property AddressesGeneratedCount As Integer
    Public ReadOnly Property AssignedCount As Integer
    Public ReadOnly Property AlreadyAssignedToSelectedPlcCount As Integer
    Public ReadOnly Property WrongPlcCount As Integer
    Public ReadOnly Property SkippedCount As Integer
    Public ReadOnly Property Errors As IReadOnlyList(Of String)

    Public Sub New(newTags As IReadOnlyList(Of Tag),
                    updatedExisting As IReadOnlyList(Of (Live As Tag, Updated As Tag)),
                    importedCount As Integer,
                    addressesGeneratedCount As Integer,
                    assignedCount As Integer,
                    alreadyAssignedToSelectedPlcCount As Integer,
                    wrongPlcCount As Integer,
                    skippedCount As Integer,
                    errors As IReadOnlyList(Of String))

        Me.NewTags = newTags
        Me.UpdatedExisting = updatedExisting
        Me.ImportedCount = importedCount
        Me.AddressesGeneratedCount = addressesGeneratedCount
        Me.AssignedCount = assignedCount
        Me.AlreadyAssignedToSelectedPlcCount = alreadyAssignedToSelectedPlcCount
        Me.WrongPlcCount = wrongPlcCount
        Me.SkippedCount = skippedCount
        Me.Errors = errors

    End Sub

End Class
