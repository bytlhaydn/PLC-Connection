' Single source of truth for all PLC Tag definitions used by the Tag
' Manager UI. Storage is a private in-memory List(Of Tag); every caller
' goes through GetAll/GetById/GetByName/Count instead of touching a
' collection directly, so a future sprint can swap the in-memory List for
' JSON or SQLite storage behind these same methods without any caller
' (TagManagerControl or otherwise) needing to change.
Public Class TagRepository

    Private ReadOnly _tags As New List(Of Tag)

    Public Sub New()

        SeedInitialData()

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

    Public Function Count() As Integer

        Return _tags.Count

    End Function

    ' Sprint 11.3: appends the new tag only - no validation, no duplicate
    ' checking, no persistence, no PLC/polling/alarm wiring. Those are
    ' explicitly out of scope until later sprints.
    Public Sub Add(tag As Tag)

        _tags.Add(tag)

    End Sub

    ' Sprint 11.4: finds the existing tag by Id (reusing GetById rather
    ' than duplicating the lookup) and copies the editable fields onto it
    ' in place - the existing Tag object, and therefore its Id, is never
    ' replaced. No validation, no duplicate checking, same as Add.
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

    End Sub

    ' Sprint 13.9: finds the existing tag by Name (reusing GetByName
    ' rather than duplicating the lookup) and copies only the fields the
    ' sprint allows synchronization to touch - Address, DataType,
    ' Description, Group, Enabled. Name and Id are never modified, so this
    ' cannot rename a tag or move it under a different Id. Returns False
    ' (no-op) if no tag with that name exists, letting the caller decide
    ' how to treat that as a failure rather than silently doing nothing.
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

        Return True

    End Function

    ' Sprint 14.7: assigns (or reassigns) a Tag to a PLC - reuses GetById
    ' rather than a second lookup. plcName is supplied by the caller (which
    ' already resolved the PLCConfiguration via PLCConfigurationRepository
    ' to build its PLC picker list), so TagRepository itself never takes a
    ' dependency on PLCConfigurationRepository. One Tag can only ever have
    ' one active assignment, so assigning to a different PLC simply
    ' overwrites PLCId/PLCName - there is no separate "unassign first"
    ' step required.
    Public Sub AssignToPLC(tagId As Guid, plcId As Guid, plcName As String)

        Dim existing As Tag = GetById(tagId)

        If existing Is Nothing Then
            Return
        End If

        existing.PLCId = plcId
        existing.PLCName = plcName

    End Sub

    ' Clears only the PLC relationship - the Tag itself, and every other
    ' field on it, is left untouched.
    Public Sub RemoveAssignment(tagId As Guid)

        Dim existing As Tag = GetById(tagId)

        If existing Is Nothing Then
            Return
        End If

        existing.PLCId = Nothing
        existing.PLCName = Nothing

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

    End Sub

    ' Sprint 11.6: read-only view over _tags - builds and returns a new
    ' List, never touches the stored tags or their order. Every parameter
    ' is optional (Nothing/empty = "don't filter on this"), and a row must
    ' satisfy all of them (AND, not OR) to be included. Passing every
    ' parameter as "no filter" makes this equivalent to GetAll(), so
    ' TagManagerControl can always call this one method instead of
    ' branching between "filtered" and "entire repository".
    Public Function GetFiltered(searchText As String,
                                 group As String,
                                 dataType As String,
                                 enabledFilter As Boolean?) As IReadOnlyList(Of Tag)

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tags

            If Not MatchesSearch(tag, searchText) Then Continue For
            If Not MatchesGroup(tag, group) Then Continue For
            If Not MatchesDataType(tag, dataType) Then Continue For
            If Not MatchesStatus(tag, enabledFilter) Then Continue For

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

    ' The 8 placeholder tags moved here from TagManagerControl (Sprint
    ' 11.1) - the grid no longer invents its own rows, it only displays
    ' whatever the repository holds.
    Private Sub SeedInitialData()

        _tags.Add(New Tag With {
            .Name = "MotorStart",
            .Address = "DB1.DBX0.0",
            .DataType = "Bool",
            .Group = "Motors",
            .Description = "Starts Conveyor",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "Speed",
            .Address = "DB1.DBW2",
            .DataType = "Int",
            .Group = "Motors",
            .Description = "Motor Speed",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "ConveyorStop",
            .Address = "DB1.DBX0.1",
            .DataType = "Bool",
            .Group = "Motors",
            .Description = "Stops Conveyor",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "Pressure",
            .Address = "DB10.DBD0",
            .DataType = "Real",
            .Group = "Sensors",
            .Description = "Tank Pressure",
            .Enabled = False
        })

        _tags.Add(New Tag With {
            .Name = "TempSensor1",
            .Address = "DB10.DBD4",
            .DataType = "Real",
            .Group = "Sensors",
            .Description = "Tank Temperature",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "PalletPresent",
            .Address = "DB2.DBX1.0",
            .DataType = "Bool",
            .Group = "Sensors",
            .Description = "Pallet Detection Sensor",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "BatchCounter",
            .Address = "DB3.DBW0",
            .DataType = "Int",
            .Group = "Production",
            .Description = "Completed Batch Count",
            .Enabled = True
        })

        _tags.Add(New Tag With {
            .Name = "AlarmResetButton",
            .Address = "DB1.DBX2.0",
            .DataType = "Bool",
            .Group = "Control",
            .Description = "Resets Active Alarms",
            .Enabled = False
        })

    End Sub

End Class
