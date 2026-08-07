' Single source of truth for Watch Lists and the Tag references they
' contain - the same architecture TagRepository/PLCConfigurationRepository
' already established: private in-memory Lists, with every caller going
' through GetAll/GetById/Add/Update/Delete instead of touching a collection
' directly. Holds no Tag data of its own - WatchTag only stores a TagId,
' so TagRepository remains the single owner of every Tag's actual fields.
' No PLC communication, no persistence, no timers - purely structural
' storage that Sprint 16.2 (Live Value Monitoring) will read from without
' needing any change to these methods.
Public Class WatchListRepository

    Private ReadOnly _watchLists As New List(Of WatchList)

    Private ReadOnly _watchTags As New List(Of WatchTag)

    Public Function GetAll() As IReadOnlyList(Of WatchList)

        Return _watchLists.AsReadOnly()

    End Function

    Public Function GetById(id As Guid) As WatchList

        For Each watchList As WatchList In _watchLists

            If watchList.Id = id Then
                Return watchList
            End If

        Next

        Return Nothing

    End Function

    Public Function GetByName(name As String) As WatchList

        For Each watchList As WatchList In _watchLists

            If String.Equals(watchList.Name, name, StringComparison.OrdinalIgnoreCase) Then
                Return watchList
            End If

        Next

        Return Nothing

    End Function

    Public Sub Add(watchList As WatchList)

        _watchLists.Add(watchList)

    End Sub

    ' Finds the existing Watch List by Id (reusing GetById rather than
    ' duplicating the lookup) and copies only the editable fields onto it
    ' in place - the existing WatchList object, and therefore its Id and
    ' CreatedAt, is never replaced.
    Public Sub Update(watchList As WatchList)

        Dim existing As WatchList = GetById(watchList.Id)

        If existing Is Nothing Then
            Return
        End If

        existing.Name = watchList.Name
        existing.Description = watchList.Description

    End Sub

    ' Removes the Watch List itself and every WatchTag reference that
    ' pointed to it - the Tags those references pointed to are never
    ' touched, since TagRepository is never given a reference to this
    ' repository at all.
    Public Sub Delete(id As Guid)

        Dim existing As WatchList = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        _watchLists.Remove(existing)

        _watchTags.RemoveAll(Function(wt) wt.WatchListId = id)

    End Sub

    ' Returns the WatchTag references that belong to one Watch List, in
    ' display order.
    Public Function GetTags(watchListId As Guid) As IReadOnlyList(Of WatchTag)

        Dim results As New List(Of WatchTag)

        For Each watchTag As WatchTag In _watchTags

            If watchTag.WatchListId = watchListId Then
                results.Add(watchTag)
            End If

        Next

        results.Sort(Function(a, b) a.DisplayOrder.CompareTo(b.DisplayOrder))

        Return results.AsReadOnly()

    End Function

    ' Appends a new Tag reference to a Watch List. DisplayOrder is assigned
    ' from the current count of references already in that Watch List, so
    ' newly added Tags always land at the end of the table.
    Public Sub AddTag(watchListId As Guid, tagId As Guid)

        Dim watchTag As New WatchTag With {
            .WatchListId = watchListId,
            .TagId = tagId,
            .DisplayOrder = GetTags(watchListId).Count
        }

        _watchTags.Add(watchTag)

    End Sub

    ' Removes only the reference - the Tag it pointed to, owned entirely by
    ' TagRepository, is never touched.
    Public Sub RemoveTag(watchTagId As Guid)

        Dim existing As WatchTag = Nothing

        For Each watchTag As WatchTag In _watchTags

            If watchTag.Id = watchTagId Then
                existing = watchTag
                Exit For
            End If

        Next

        If existing Is Nothing Then
            Return
        End If

        _watchTags.Remove(existing)

    End Sub

End Class
