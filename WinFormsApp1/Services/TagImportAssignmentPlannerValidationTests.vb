#If DEBUG Then
Imports System.IO
Imports System.Linq

''' <summary>
''' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: validation for
''' TagImportAssignmentPlanner and TagRepository's new
''' GetByNameAndGroup/CommitImportBatch members, built against a real,
''' throwaway, temp-file SQLite database (freshly initialized per test) -
''' unlike MemoryLayoutCalculatorValidationTests/
''' TagAddressGenerationServiceValidationTests, this sprint's logic
''' genuinely depends on TagRepository/TagValidator, which need a real
''' backing store. TIAProjectService.ImportDataBlockMembers itself still
''' cannot be tested this way (it requires a live TIA Openness pipe) -
''' this is exactly why the classification logic was extracted into
''' TagImportAssignmentPlanner, which never touches TIA Openness at all.
''' Mirrors the existing RunAllTests() convention used throughout this
''' project's *ValidationTests classes.
''' </summary>
Public Class TagImportAssignmentPlannerValidationTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestBrandNewTag_AssignedToSelectedPlc()
        passed = passed And TestExistingTag_AlreadyAssignedToSelectedPlc_LeftUntouched()
        passed = passed And TestExistingTag_AssignedToDifferentPlc_NotReassigned()
        passed = passed And TestExistingTag_PreviouslyUnassigned_AssignedNow()
        passed = passed And TestDuplicateWithinSameBatch_SecondOneSkipped()
        passed = passed And TestUnresolvedAddress_StillPlannedAndReported()
        passed = passed And TestCommitImportBatch_HappyPath_PersistsBothNewAndUpdated()
        passed = passed And TestCommitImportBatch_ConstraintViolation_RollsBackEverything()

        Return passed
    End Function

    ' ===================================================================
    ' Fresh, throwaway, temp-file SQLite database per call - never the
    ' real application database. Deleted immediately after each test.
    ' ===================================================================
    Private Shared Function NewTestRepository() As (Repository As TagRepository, DbPath As String)

        Dim dbPath As String = Path.Combine(Path.GetTempPath(), $"tia_assignment_test_{Guid.NewGuid()}.db")

        Dim connectionFactory As New SQLiteConnectionFactory(dbPath)
        Dim initializer As New DatabaseInitializer(connectionFactory)
        initializer.EnsureDatabaseAndTables()

        Dim databaseManager As New DatabaseManager(dbPath)
        Dim repository As New TagRepository(databaseManager)

        Return (repository, dbPath)

    End Function

    Private Shared Sub Cleanup(dbPath As String)
        Try
            If File.Exists(dbPath) Then File.Delete(dbPath)
        Catch
            ' Best-effort - a locked temp file left behind does not affect correctness.
        End Try
    End Sub

    Private Shared Function NewResolvedResult(name As String, dataType As String, group As String, address As String) As TagAddressGenerationResult

        Dim tag As New Tag With {.Id = Guid.NewGuid(), .Name = name, .DataType = dataType, .Group = group, .Address = String.Empty, .Enabled = True}
        Dim calc As New CalculatedMemoryAddress With {.ByteOffset = 0, .BitOffset = Nothing, .AddressKind = AddressKind.DBW}

        Return New TagAddressGenerationResult(tag, calc, address, AddressGenerationFailureReason.None)

    End Function

    ' ===================================================================
    ' A candidate with no existing (Group, Name) match is planned as
    ' brand-new and assigned to the selected PLC.
    ' ===================================================================
    Private Shared Function TestBrandNewTag_AssignedToSelectedPlc() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()
            Dim addressResult = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW0")

            Dim plan = TagImportAssignmentPlanner.Plan({addressResult}, ctx.Repository, plcId, "PLC-A")

            If plan.NewTags.Count <> 1 Then Return False
            If plan.UpdatedExisting.Count <> 0 Then Return False
            If plan.NewTags(0).PLCId <> plcId Then Return False
            If plan.NewTags(0).PLCName <> "PLC-A" Then Return False
            If plan.NewTags(0).Address <> "DB310.DBW0" Then Return False
            If plan.ImportedCount <> 1 Then Return False
            If plan.AssignedCount <> 1 Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' A tag already assigned to the selected PLC is left completely
    ' untouched - "keep it, do not overwrite unnecessarily, do not create
    ' duplicates."
    ' ===================================================================
    Private Shared Function TestExistingTag_AlreadyAssignedToSelectedPlc_LeftUntouched() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim existing As New Tag With {.Id = Guid.NewGuid(), .Name = "HatNo", .DataType = "Int", .Group = "db310", .Address = "DB310.DBW0", .Enabled = True, .PLCId = plcId, .PLCName = "PLC-A"}
            ctx.Repository.Add(existing)

            Dim addressResult = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW0")
            Dim plan = TagImportAssignmentPlanner.Plan({addressResult}, ctx.Repository, plcId, "PLC-A")

            If plan.NewTags.Count <> 0 Then Return False
            If plan.UpdatedExisting.Count <> 0 Then Return False
            If plan.AlreadyAssignedToSelectedPlcCount <> 1 Then Return False
            If plan.AssignedCount <> 1 Then Return False
            If plan.WrongPlcCount <> 0 Then Return False

            ' Untouched means untouched - the repository's own copy is unchanged.
            Dim stillThere As Tag = ctx.Repository.GetById(existing.Id)
            If stillThere.PLCId <> plcId Then Return False
            If stillThere.PLCName <> "PLC-A" Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' A tag that belongs to a DIFFERENT PLC must never be silently
    ' reassigned - only reported.
    ' ===================================================================
    Private Shared Function TestExistingTag_AssignedToDifferentPlc_NotReassigned() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim otherPlcId As Guid = Guid.NewGuid()
            Dim selectedPlcId As Guid = Guid.NewGuid()

            Dim existing As New Tag With {.Id = Guid.NewGuid(), .Name = "HatNo", .DataType = "Int", .Group = "db310", .Address = "DB310.DBW0", .Enabled = True, .PLCId = otherPlcId, .PLCName = "PLC-Other"}
            ctx.Repository.Add(existing)

            Dim addressResult = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW0")
            Dim plan = TagImportAssignmentPlanner.Plan({addressResult}, ctx.Repository, selectedPlcId, "PLC-A")

            If plan.NewTags.Count <> 0 Then Return False
            If plan.UpdatedExisting.Count <> 0 Then Return False
            If plan.WrongPlcCount <> 1 Then Return False
            If plan.AssignedCount <> 0 Then Return False
            If plan.Errors.Count <> 1 Then Return False
            If Not plan.Errors(0).Contains("PLC-Other") Then Return False

            ' Never reassigned means never reassigned.
            Dim stillThere As Tag = ctx.Repository.GetById(existing.Id)
            If stillThere.PLCId <> otherPlcId Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' A tag that exists but was never assigned to any PLC gets assigned
    ' now, with its calculated fields refreshed.
    ' ===================================================================
    Private Shared Function TestExistingTag_PreviouslyUnassigned_AssignedNow() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim existing As New Tag With {.Id = Guid.NewGuid(), .Name = "HatNo", .DataType = "Int", .Group = "db310", .Address = "", .Enabled = True, .PLCId = Nothing, .PLCName = Nothing}
            ctx.Repository.Add(existing)

            Dim addressResult = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW0")
            Dim plan = TagImportAssignmentPlanner.Plan({addressResult}, ctx.Repository, plcId, "PLC-A")

            If plan.NewTags.Count <> 0 Then Return False
            If plan.UpdatedExisting.Count <> 1 Then Return False
            If plan.UpdatedExisting(0).Live IsNot existing Then Return False
            If plan.UpdatedExisting(0).Updated.PLCId <> plcId Then Return False
            If plan.UpdatedExisting(0).Updated.Address <> "DB310.DBW0" Then Return False
            If plan.AssignedCount <> 1 Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' Two candidates in the SAME import batch sharing (Group, Name) - the
    ' second is reported as a duplicate rather than silently creating two
    ' rows (TagValidator alone cannot see the first one, since it is only
    ' staged, not yet persisted).
    ' ===================================================================
    Private Shared Function TestDuplicateWithinSameBatch_SecondOneSkipped() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim first = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW0")
            Dim second = NewResolvedResult("HatNo", "Int", "db310", "DB310.DBW2")

            Dim plan = TagImportAssignmentPlanner.Plan({first, second}, ctx.Repository, plcId, "PLC-A")

            If plan.NewTags.Count <> 1 Then Return False
            If plan.SkippedCount <> 1 Then Return False
            If Not plan.Errors.Any(Function(e) e.Contains("duplicate within this import batch")) Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' An unresolved candidate is still planned (Address stays blank,
    ' matching requireAddress:=False) but its failure reason is reported.
    ' ===================================================================
    Private Shared Function TestUnresolvedAddress_StillPlannedAndReported() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim tag As New Tag With {.Id = Guid.NewGuid(), .Name = "Weird", .DataType = "DTL", .Group = "db310", .Address = String.Empty, .Enabled = True}
            Dim unresolvedResult As New TagAddressGenerationResult(tag, Nothing, Nothing, AddressGenerationFailureReason.UnsupportedDataType)

            Dim plan = TagImportAssignmentPlanner.Plan({unresolvedResult}, ctx.Repository, plcId, "PLC-A")

            If plan.NewTags.Count <> 1 Then Return False
            If plan.NewTags(0).Address <> String.Empty Then Return False
            If plan.AddressesGeneratedCount <> 0 Then Return False
            If Not plan.Errors.Any(Function(e) e.Contains("Weird")) Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' CommitImportBatch persists BOTH new tags and updated-existing tags
    ' in one call - happy path.
    ' ===================================================================
    Private Shared Function TestCommitImportBatch_HappyPath_PersistsBothNewAndUpdated() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim existing As New Tag With {.Id = Guid.NewGuid(), .Name = "Existing1", .DataType = "Int", .Group = "db310", .Address = "", .Enabled = True, .PLCId = Nothing}
            ctx.Repository.Add(existing)

            Dim newTag As New Tag With {.Id = Guid.NewGuid(), .Name = "New1", .DataType = "Int", .Group = "db310", .Address = "DB310.DBW4", .Enabled = True, .PLCId = plcId, .PLCName = "PLC-A"}
            Dim updatedCopy As New Tag With {.Id = existing.Id, .Name = existing.Name, .Address = "DB310.DBW0", .DataType = existing.DataType, .Group = existing.Group, .Enabled = True, .PLCId = plcId, .PLCName = "PLC-A"}

            Dim committed As Boolean = ctx.Repository.CommitImportBatch({newTag}, {(existing, updatedCopy)})

            If Not committed Then Return False

            Dim persistedNew As Tag = ctx.Repository.GetById(newTag.Id)
            If persistedNew Is Nothing Then Return False
            If persistedNew.PLCId <> plcId Then Return False

            Dim persistedUpdated As Tag = ctx.Repository.GetById(existing.Id)
            If persistedUpdated.PLCId <> plcId Then Return False
            If persistedUpdated.Address <> "DB310.DBW0" Then Return False

            ' Re-load from the actual database file, not just the in-memory
            ' cache, to prove this really persisted, not just updated RAM.
            Dim reloaded As New TagRepository(New DatabaseManager(ctx.DbPath))
            If reloaded.GetById(newTag.Id) Is Nothing Then Return False
            If reloaded.GetById(existing.Id).PLCId <> plcId Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

    ' ===================================================================
    ' Sprint 5.1's transactional requirement: a genuine failure partway
    ' through the batch (here: the Tags table's own real "Name TEXT NOT
    ' NULL" constraint, violated deliberately by the SECOND tag in the
    ' batch) must roll back EVERYTHING, leaving no partially-imported or
    ' partially-assigned tags - including the FIRST tag, which was
    ' perfectly valid on its own and would otherwise have committed fine.
    ' ===================================================================
    Private Shared Function TestCommitImportBatch_ConstraintViolation_RollsBackEverything() As Boolean

        Dim ctx = NewTestRepository()

        Try

            Dim plcId As Guid = Guid.NewGuid()

            Dim goodTag As New Tag With {.Id = Guid.NewGuid(), .Name = "GoodTag", .DataType = "Int", .Group = "db310", .Address = "DB310.DBW0", .Enabled = True, .PLCId = plcId, .PLCName = "PLC-A"}

            ' Name = Nothing violates the Tags table's real "Name TEXT NOT
            ' NULL" column constraint - a genuine SQLite failure raised
            ' from inside SaveWithinTransaction's own INSERT, while the
            ' transaction is still open, guaranteed to be caught by
            ' DatabaseManager.ExecuteInTransaction's existing Catch/Rollback.
            Dim badTag As New Tag With {.Id = Guid.NewGuid(), .Name = Nothing, .DataType = "Int", .Group = "db310", .Address = "DB310.DBW2", .Enabled = True, .PLCId = plcId, .PLCName = "PLC-A"}

            Dim committed As Boolean = ctx.Repository.CommitImportBatch({goodTag, badTag}, Array.Empty(Of (Live As Tag, Updated As Tag))())

            If committed Then Return False ' the NOT NULL violation must fail the whole batch

            ' Nothing must have persisted - re-load fresh from the file,
            ' not the in-memory cache, to prove this really did not commit.
            Dim reloaded As New TagRepository(New DatabaseManager(ctx.DbPath))

            If reloaded.GetById(goodTag.Id) IsNot Nothing Then Return False ' the otherwise-valid tag must NOT have snuck through
            If reloaded.GetById(badTag.Id) IsNot Nothing Then Return False

            Return True

        Finally
            Cleanup(ctx.DbPath)
        End Try

    End Function

End Class
#End If
