Imports System.Linq
Imports Microsoft.Data.Sqlite

' Single source of truth for all PLC Tag definitions used by the Tag
' Manager UI. Every caller goes through GetAll/GetById/GetByName/Count
' instead of touching a collection directly.
'
' Tag Manager TIA Integration Task: backed by the Tags SQLite table, same
' repository pattern (and same DatabaseManager) already used by
' AlarmRepository/ConnectionHistoryRepository/RuntimeStatisticsRepository/
' the Logs table - the in-memory List(Of Tag) is kept as-is (every read
' method below still only ever touches it, unchanged), but now serves as a
' read-optimized cache that's loaded once from Tags at construction and
' kept in sync with it: every method that mutates a Tag (Add/Update/
' UpdateByName/AssignToPLC/RemoveAssignment/Enable/Disable) also upserts
' that same Tag into Tags immediately afterward, so both the existing CSV
' import path and the new TIA import path persist automatically through
' these same calls without either one needing to know persistence exists.
Public Class TagRepository

    Private ReadOnly _tags As New List(Of Tag)
    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

        Load()

    End Sub

    Public Function GetAll() As IReadOnlyList(Of Tag)

        Return _tags.AsReadOnly()

    End Function

    Public Function GetById(id As Guid) As Tag

        For Each tag As Tag In _tags

            If tag.Id = id Then
                Return tag
            End If

        Next

        Return Nothing

    End Function

    Public Function GetByName(name As String) As Tag

        For Each tag As Tag In _tags

            If String.Equals(tag.Name, name, StringComparison.OrdinalIgnoreCase) Then
                Return tag
            End If

        Next

        Return Nothing

    End Function

    ' Sprint 5.1 - Automatic PLC Assignment: TagValidator's own duplicate
    ' rule is (Group + Name), not Name alone (GetByName can return a false
    ' match across two different Data Blocks that happen to share a leaf
    ' field name, e.g. "HatNo") - this is the lookup TIA import's
    ' "does this tag already exist" check actually needs.
    Public Function GetByNameAndGroup(name As String, group As String) As Tag

        For Each tag As Tag In _tags

            If String.Equals(tag.Name, name, StringComparison.OrdinalIgnoreCase) AndAlso
               String.Equals(tag.Group, group, StringComparison.OrdinalIgnoreCase) Then

                Return tag

            End If

        Next

        Return Nothing

    End Function

    Public Function Count() As Integer

        Return _tags.Count

    End Function

    ' Sprint 11.3: appends the new tag - no validation, no duplicate
    ' checking. Now also persists it (Tag Manager TIA Integration Task).
    Public Sub Add(tag As Tag)

        _tags.Add(tag)
        Save(tag)

    End Sub

    ' Delete Tag investigation: TagRepository never had a Remove method at
    ' any point in this project's history (checked pre- and post-SQLite-
    ' migration - neither existed), which is the actual root cause of
    ' "Delete Tag doesn't work" - not a migration regression. Removes from
    ' both the in-memory cache and the Tags table - no confirmation here,
    ' same "no validation" contract every other mutator already documents;
    ' TagManagerControl confirms with the user before calling this.
    Public Sub Remove(id As Guid)

        Dim existing As Tag = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        _tags.Remove(existing)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM Tags WHERE Id = $id;"
                    command.Parameters.AddWithValue("$id", id.ToString())

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    ' "Delete All" - clears every Tag, both the in-memory cache and the
    ' Tags table. Same "no confirmation here" contract as Remove(); the
    ' caller (TagManagerControl) is responsible for confirming first.
    Public Sub RemoveAll()

        _tags.Clear()

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM Tags;"

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    ' Sprint 11.4: finds the existing tag by Id (reusing GetById rather
    ' than duplicating the lookup) and copies the editable fields onto it
    ' in place - the existing Tag object, and therefore its Id, is never
    ' replaced. No validation, no duplicate checking, same as Add. Now also
    ' persists the change (Tag Manager TIA Integration Task).
    Public Sub Update(tag As Tag)

        Dim existing As Tag = GetById(tag.Id)

        If existing Is Nothing Then
            Return
        End If

        existing.Name = tag.Name
        existing.Address = tag.Address
        existing.DataType = tag.DataType
        existing.Group = tag.Group
        existing.Description = tag.Description
        existing.Enabled = tag.Enabled

        Save(existing)

    End Sub

    ' Sprint 13.9: finds the existing tag by Name (reusing GetByName
    ' rather than duplicating the lookup) and copies only the fields the
    ' sprint allows synchronization to touch - Address, DataType,
    ' Description, Group, Enabled. Name and Id are never modified, so this
    ' cannot rename a tag or move it under a different Id. Returns False
    ' (no-op) if no tag with that name exists, letting the caller decide
    ' how to treat that as a failure rather than silently doing nothing.
    ' Now also persists the change (Tag Manager TIA Integration Task).
    Public Function UpdateByName(name As String, updatedTag As Tag) As Boolean

        Dim existing As Tag = GetByName(name)

        If existing Is Nothing Then
            Return False
        End If

        existing.Address = updatedTag.Address
        existing.DataType = updatedTag.DataType
        existing.Description = updatedTag.Description
        existing.Group = updatedTag.Group
        existing.Enabled = updatedTag.Enabled

        Save(existing)

        Return True

    End Function

    ' Sprint 14.7: assigns (or reassigns) a Tag to a PLC - reuses GetById
    ' rather than a second lookup. plcName is supplied by the caller (which
    ' already resolved the PLCConfiguration via PLCConfigurationRepository
    ' to build its PLC picker list), so TagRepository itself never takes a
    ' dependency on PLCConfigurationRepository. One Tag can only ever have
    ' one active assignment, so assigning to a different PLC simply
    ' overwrites PLCId/PLCName - there is no separate "unassign first"
    ' step required. Now also persists the change (Tag Manager TIA
    ' Integration Task).
    Public Sub AssignToPLC(tagId As Guid, plcId As Guid, plcName As String)

        Dim existing As Tag = GetById(tagId)

        If existing Is Nothing Then
            Return
        End If

        existing.PLCId = plcId
        existing.PLCName = plcName

        Save(existing)

    End Sub

    ' Clears only the PLC relationship - the Tag itself, and every other
    ' field on it, is left untouched. Now also persists the change (Tag
    ' Manager TIA Integration Task).
    Public Sub RemoveAssignment(tagId As Guid)

        Dim existing As Tag = GetById(tagId)

        If existing Is Nothing Then
            Return
        End If

        existing.PLCId = Nothing
        existing.PLCName = Nothing

        Save(existing)

    End Sub

    ' Sprint 14.8 will use this to determine which Tags each PLC polls.
    Public Function GetTagsForPLC(plcId As Guid) As IReadOnlyList(Of Tag)

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tags

            If tag.PLCId.HasValue AndAlso tag.PLCId.Value = plcId Then
                results.Add(tag)
            End If

        Next

        Return results.AsReadOnly()

    End Function

    Public Function GetAssignedTags() As IReadOnlyList(Of Tag)

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tags

            If tag.PLCId.HasValue Then
                results.Add(tag)
            End If

        Next

        Return results.AsReadOnly()

    End Function

    Public Function GetUnassignedTags() As IReadOnlyList(Of Tag)

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tags

            If Not tag.PLCId.HasValue Then
                results.Add(tag)
            End If

        Next

        Return results.AsReadOnly()

    End Function

    ' Sprint 11.5: Enable/Disable only ever touch the Enabled flag - both
    ' delegate to the same private helper, which reuses the existing
    ' GetById lookup rather than duplicating a search. Setting Enabled to
    ' a value it already has is a harmless no-op assignment, so an
    ' already-enabled/already-disabled tag needs no special case.
    Public Sub Enable(id As Guid)

        SetEnabled(id, True)

    End Sub

    Public Sub Disable(id As Guid)

        SetEnabled(id, False)

    End Sub

    Private Sub SetEnabled(id As Guid, enabled As Boolean)

        Dim existing As Tag = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        existing.Enabled = enabled

        Save(existing)

    End Sub

    ' Sprint 11.6: read-only view over _tags - builds and returns a new
    ' List, never touches the stored tags or their order. Every parameter
    ' is optional (Nothing/empty = "don't filter on this"), and a row must
    ' satisfy all of them (AND, not OR) to be included. Passing every
    ' parameter as "no filter" makes this equivalent to GetAll(), so
    ' TagManagerControl can always call this one method instead of
    ' branching between "filtered" and "entire repository".
    ' Phase 2 - Manual Address Assignment: runtimeStatusFilter is Nothing
    ' for "no filter" (matches every other parameter's convention), True
    ' for "Runtime Ready" (a real Address has been assigned), False for
    ' "Symbolic Only" (still Address = ""). Deliberately derived from
    ' Address alone, not a separate stored flag - a tag becomes Runtime
    ' Ready the instant AddressAssignmentForm persists a real Address,
    ' with nothing else to keep in sync.
    Public Function GetFiltered(searchText As String,
                                 group As String,
                                 dataType As String,
                                 enabledFilter As Boolean?,
                                 Optional runtimeStatusFilter As Boolean? = Nothing) As IReadOnlyList(Of Tag)

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tags

            If Not MatchesSearch(tag, searchText) Then Continue For
            If Not MatchesGroup(tag, group) Then Continue For
            If Not MatchesDataType(tag, dataType) Then Continue For
            If Not MatchesStatus(tag, enabledFilter) Then Continue For
            If Not MatchesRuntimeStatus(tag, runtimeStatusFilter) Then Continue For

            results.Add(tag)

        Next

        Return results.AsReadOnly()

    End Function

    ' Distinct, sorted Group values currently in the repository - used only
    ' to populate the Group filter ComboBox's item list.
    Public Function GetDistinctGroups() As IReadOnlyList(Of String)

        Dim groups As New List(Of String)

        For Each tag As Tag In _tags

            If Not String.IsNullOrWhiteSpace(tag.Group) AndAlso
               Not groups.Contains(tag.Group, StringComparer.OrdinalIgnoreCase) Then

                groups.Add(tag.Group)

            End If

        Next

        groups.Sort(StringComparer.OrdinalIgnoreCase)

        Return groups.AsReadOnly()

    End Function

    ' TIA Tag Import Redesign - Phase 1: distinct, sorted DataType values
    ' currently in the repository - same shape as GetDistinctGroups(), used
    ' to populate the Data Type filter ComboBox's item list so TIA-imported
    ' Siemens type strings (e.g. "Int", "Array[1..22] of Byte") are
    ' filterable even though they aren't in Tag Manager's old fixed list.
    Public Function GetDistinctDataTypes() As IReadOnlyList(Of String)

        Dim dataTypes As New List(Of String)

        For Each tag As Tag In _tags

            If Not String.IsNullOrWhiteSpace(tag.DataType) AndAlso
               Not dataTypes.Contains(tag.DataType, StringComparer.OrdinalIgnoreCase) Then

                dataTypes.Add(tag.DataType)

            End If

        Next

        dataTypes.Sort(StringComparer.OrdinalIgnoreCase)

        Return dataTypes.AsReadOnly()

    End Function

    Private Function MatchesSearch(tag As Tag, searchText As String) As Boolean

        If String.IsNullOrWhiteSpace(searchText) Then
            Return True
        End If

        Return ContainsIgnoreCase(tag.Name, searchText) OrElse
               ContainsIgnoreCase(tag.Address, searchText) OrElse
               ContainsIgnoreCase(tag.Description, searchText)

    End Function

    Private Function ContainsIgnoreCase(value As String, searchText As String) As Boolean

        Return value IsNot Nothing AndAlso
               value.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0

    End Function

    Private Function MatchesGroup(tag As Tag, group As String) As Boolean

        Return String.IsNullOrWhiteSpace(group) OrElse
               String.Equals(tag.Group, group, StringComparison.OrdinalIgnoreCase)

    End Function

    Private Function MatchesDataType(tag As Tag, dataType As String) As Boolean

        Return String.IsNullOrWhiteSpace(dataType) OrElse
               String.Equals(tag.DataType, dataType, StringComparison.OrdinalIgnoreCase)

    End Function

    Private Function MatchesStatus(tag As Tag, enabledFilter As Boolean?) As Boolean

        Return Not enabledFilter.HasValue OrElse tag.Enabled = enabledFilter.Value

    End Function

    Private Function MatchesRuntimeStatus(tag As Tag, runtimeStatusFilter As Boolean?) As Boolean

        Return Not runtimeStatusFilter.HasValue OrElse
               Not String.IsNullOrWhiteSpace(tag.Address) = runtimeStatusFilter.Value

    End Function

    ' Loads every row from Tags into _tags, once, at construction. Any
    ' failure (missing table, locked file, corrupted database) leaves the
    ' repository empty rather than throwing - matching every other
    ' repository's "recovery is impossible" handling in this app - so a
    ' database problem never prevents Tag Manager (or any other page) from
    ' opening.
    Private Sub Load()

        Try

            _tags.Clear()

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Id, Name, Address, DataType, ""Group"", Description, Enabled, PLCId, PLCName FROM Tags;"

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            _tags.Add(New Tag With {
                                .Id = Guid.Parse(reader.GetString(0)),
                                .Name = If(reader.IsDBNull(1), Nothing, reader.GetString(1)),
                                .Address = If(reader.IsDBNull(2), Nothing, reader.GetString(2)),
                                .DataType = If(reader.IsDBNull(3), Nothing, reader.GetString(3)),
                                .Group = If(reader.IsDBNull(4), Nothing, reader.GetString(4)),
                                .Description = If(reader.IsDBNull(5), Nothing, reader.GetString(5)),
                                .Enabled = reader.GetBoolean(6),
                                .PLCId = If(reader.IsDBNull(7), CType(Nothing, Guid?), Guid.Parse(reader.GetString(7))),
                                .PLCName = If(reader.IsDBNull(8), Nothing, reader.GetString(8))
                            })

                        End While

                    End Using

                End Using
            End Using

            LoggingService.Instance.LogInfo($"Tags loaded: {_tags.Count} tag(s).", "TagRepository")

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "TagRepository")

            _tags.Clear()

        End Try

    End Sub

    ' Upserts one Tag into the Tags table - called after every mutation
    ' above, so every existing caller (Add/Update/UpdateByName/
    ' AssignToPLC/RemoveAssignment/Enable/Disable) persists automatically
    ' without itself knowing persistence exists. Same
    ' DatabaseManager.ExecuteInTransaction()/ON CONFLICT upsert pattern
    ' ApplicationSettingsRepository.SetValue already uses.
    Private Sub Save(tag As Tag)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)
                SaveWithinTransaction(connection, transaction, tag)
            End Sub)

    End Sub

    ' Sprint 5.1 - Automatic PLC Assignment: the actual upsert, factored out
    ' of Save() so a caller that already holds an open connection/
    ' transaction (CommitImportBatch below) can persist many Tags inside
    ' ONE transaction instead of one each - the SQL itself is completely
    ' unchanged from what Save() always ran.
    Private Sub SaveWithinTransaction(connection As SqliteConnection, transaction As SqliteTransaction, tag As Tag)

        Using command As SqliteCommand = connection.CreateCommand()

            command.Transaction = transaction

            command.CommandText =
                "INSERT INTO Tags (Id, Name, Address, DataType, ""Group"", Description, Enabled, PLCId, PLCName)
                 VALUES ($id, $name, $address, $dataType, $group, $description, $enabled, $plcId, $plcName)
                 ON CONFLICT(Id) DO UPDATE SET
                    Name = excluded.Name,
                    Address = excluded.Address,
                    DataType = excluded.DataType,
                    ""Group"" = excluded.""Group"",
                    Description = excluded.Description,
                    Enabled = excluded.Enabled,
                    PLCId = excluded.PLCId,
                    PLCName = excluded.PLCName;"

            command.Parameters.AddWithValue("$id", tag.Id.ToString())
            command.Parameters.AddWithValue("$name", If(tag.Name Is Nothing, CObj(DBNull.Value), CObj(tag.Name)))
            command.Parameters.AddWithValue("$address", If(tag.Address Is Nothing, CObj(DBNull.Value), CObj(tag.Address)))
            command.Parameters.AddWithValue("$dataType", If(tag.DataType Is Nothing, CObj(DBNull.Value), CObj(tag.DataType)))
            command.Parameters.AddWithValue("$group", If(tag.Group Is Nothing, CObj(DBNull.Value), CObj(tag.Group)))
            command.Parameters.AddWithValue("$description", If(tag.Description Is Nothing, CObj(DBNull.Value), CObj(tag.Description)))
            command.Parameters.AddWithValue("$enabled", If(tag.Enabled, 1, 0))
            command.Parameters.AddWithValue("$plcId", If(tag.PLCId.HasValue, CObj(tag.PLCId.Value.ToString()), CObj(DBNull.Value)))
            command.Parameters.AddWithValue("$plcName", If(tag.PLCName Is Nothing, CObj(DBNull.Value), CObj(tag.PLCName)))

            command.ExecuteNonQuery()

        End Using

    End Sub

    ' Sprint 5.1 - Automatic PLC Assignment: persists a full TIA-import
    ' batch - brand-new Tags plus any already-existing Tags whose fields
    ' were refreshed (e.g. a previously-unassigned Tag now being assigned)
    ' - in exactly ONE transaction, so a failure partway through leaves
    ' neither the Tags table nor the in-memory cache partially changed.
    ' updatedExistingTags pairs each LIVE Tag object already in this
    ' repository's cache with an UPDATED copy carrying the new values -
    ' the live object is only mutated after the transaction actually
    ' commits, so a rollback never leaves in-memory state ahead of what
    ' was really persisted. Reuses SaveWithinTransaction - no new
    ' persistence or assignment logic of its own.
    Public Function CommitImportBatch(newTags As IEnumerable(Of Tag), updatedExistingTags As IEnumerable(Of (Live As Tag, Updated As Tag))) As Boolean

        Dim newTagList As List(Of Tag) = newTags.ToList()
        Dim updatedPairs As List(Of (Live As Tag, Updated As Tag)) = updatedExistingTags.ToList()

        Dim committed As Boolean = _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                For Each tag As Tag In newTagList
                    SaveWithinTransaction(connection, transaction, tag)
                Next

                For Each pair In updatedPairs
                    SaveWithinTransaction(connection, transaction, pair.Updated)
                Next

            End Sub)

        If committed Then

            _tags.AddRange(newTagList)

            For Each pair In updatedPairs
                pair.Live.PLCId = pair.Updated.PLCId
                pair.Live.PLCName = pair.Updated.PLCName
                pair.Live.Address = pair.Updated.Address
                pair.Live.DataType = pair.Updated.DataType
            Next

        End If

        Return committed

    End Function

End Class
