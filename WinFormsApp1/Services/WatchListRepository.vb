Imports Microsoft.Data.Sqlite

' Single source of truth for Watch Lists and the Tag references they
' contain - same repository/DatabaseManager pattern TagRepository/
' AlarmRuleRepository already use (Sprint 16.1 originally shipped this as
' purely in-memory Lists with no persistence at all; a real "does Watch
' Table survive a restart?" report confirmed every Watch List a user built
' was silently gone the next time the app launched - fixed here). The
' in-memory _watchLists/_watchTags Lists are now a read-optimized cache
' loaded once at construction and kept in sync with the WatchLists/
' WatchListTags tables by every mutating method below. Holds no Tag data
' of its own - WatchTag only stores a TagId, so TagRepository remains the
' single owner of every Tag's actual fields.
Public Class WatchListRepository

    Private ReadOnly _watchLists As New List(Of WatchList)

    Private ReadOnly _watchTags As New List(Of WatchTag)

    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

        Load()

    End Sub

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
        SaveWatchList(watchList)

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

        SaveWatchList(existing)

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

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM WatchListTags WHERE WatchListId = $watchListId;"
                    command.Parameters.AddWithValue("$watchListId", id.ToString())
                    command.ExecuteNonQuery()
                End Using

                Using command As SqliteCommand = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM WatchLists WHERE Id = $id;"
                    command.Parameters.AddWithValue("$id", id.ToString())
                    command.ExecuteNonQuery()
                End Using

            End Sub)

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
        SaveWatchTag(watchTag)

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

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM WatchListTags WHERE Id = $id;"
                    command.Parameters.AddWithValue("$id", watchTagId.ToString())

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    Private Sub Load()

        Try

            _watchLists.Clear()
            _watchTags.Clear()

            Using connection As SqliteConnection = _databaseManager.CreateConnection()

                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Id, Name, Description, CreatedAt FROM WatchLists;"

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            _watchLists.Add(New WatchList With {
                                .Id = Guid.Parse(reader.GetString(0)),
                                .Name = reader.GetString(1),
                                .Description = If(reader.IsDBNull(2), Nothing, reader.GetString(2)),
                                .CreatedAt = DateTime.Parse(reader.GetString(3), Globalization.CultureInfo.InvariantCulture)
                            })

                        End While

                    End Using

                End Using

                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Id, WatchListId, TagId, DisplayOrder FROM WatchListTags;"

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            _watchTags.Add(New WatchTag With {
                                .Id = Guid.Parse(reader.GetString(0)),
                                .WatchListId = Guid.Parse(reader.GetString(1)),
                                .TagId = Guid.Parse(reader.GetString(2)),
                                .DisplayOrder = reader.GetInt32(3)
                            })

                        End While

                    End Using

                End Using

            End Using

            LoggingService.Instance.LogInfo($"Watch Lists loaded: {_watchLists.Count} list(s), {_watchTags.Count} tag reference(s).", "WatchListRepository")

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "WatchListRepository")

            _watchLists.Clear()
            _watchTags.Clear()

        End Try

    End Sub

    Private Sub SaveWatchList(watchList As WatchList)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction

                    command.CommandText =
                        "INSERT INTO WatchLists (Id, Name, Description, CreatedAt)
                         VALUES ($id, $name, $description, $createdAt)
                         ON CONFLICT(Id) DO UPDATE SET
                            Name = excluded.Name,
                            Description = excluded.Description,
                            CreatedAt = excluded.CreatedAt;"

                    command.Parameters.AddWithValue("$id", watchList.Id.ToString())
                    command.Parameters.AddWithValue("$name", watchList.Name)
                    command.Parameters.AddWithValue("$description", If(watchList.Description Is Nothing, CObj(DBNull.Value), CObj(watchList.Description)))
                    command.Parameters.AddWithValue("$createdAt", watchList.CreatedAt.ToString("O", Globalization.CultureInfo.InvariantCulture))

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    Private Sub SaveWatchTag(watchTag As WatchTag)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction

                    command.CommandText =
                        "INSERT INTO WatchListTags (Id, WatchListId, TagId, DisplayOrder)
                         VALUES ($id, $watchListId, $tagId, $displayOrder)
                         ON CONFLICT(Id) DO UPDATE SET
                            WatchListId = excluded.WatchListId,
                            TagId = excluded.TagId,
                            DisplayOrder = excluded.DisplayOrder;"

                    command.Parameters.AddWithValue("$id", watchTag.Id.ToString())
                    command.Parameters.AddWithValue("$watchListId", watchTag.WatchListId.ToString())
                    command.Parameters.AddWithValue("$tagId", watchTag.TagId.ToString())
                    command.Parameters.AddWithValue("$displayOrder", watchTag.DisplayOrder)

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

End Class
