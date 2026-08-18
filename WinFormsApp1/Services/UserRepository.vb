Imports System.Linq
Imports Microsoft.Data.Sqlite

' Single source of truth for User accounts - same repository/DatabaseManager
' pattern AlarmRuleRepository/TagRepository already use. The in-memory
' List(Of User) is a read-optimized cache loaded once at construction and
' kept in sync with the Users table by every mutating method here.
Public Class UserRepository

    Private ReadOnly _users As New List(Of User)
    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

        Load()

    End Sub

    Public Function GetAll() As IReadOnlyList(Of User)

        Return _users.AsReadOnly()

    End Function

    Public Function GetById(id As Guid) As User

        For Each user As User In _users

            If user.Id = id Then
                Return user
            End If

        Next

        Return Nothing

    End Function

    Public Function FindByUsername(username As String) As User

        If String.IsNullOrWhiteSpace(username) Then
            Return Nothing
        End If

        For Each user As User In _users

            If String.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase) Then
                Return user
            End If

        Next

        Return Nothing

    End Function

    Public Function Count() As Integer

        Return _users.Count

    End Function

    Public Sub Add(user As User)

        _users.Add(user)
        Save(user)

    End Sub

    Public Sub Update(user As User)

        Dim index As Integer = _users.FindIndex(Function(u) u.Id = user.Id)

        If index >= 0 Then
            _users(index) = user
        Else
            _users.Add(user)
        End If

        Save(user)

    End Sub

    Public Sub Remove(id As Guid)

        Dim existing As User = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        _users.Remove(existing)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM Users WHERE Id = $id;"
                    command.Parameters.AddWithValue("$id", id.ToString())

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    Private Sub Load()

        Try

            _users.Clear()

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Id, Username, CompanyName, Email, PasswordHash, PasswordSalt, Role, DisplayName, CreatedAt, IsActive, MustChangePassword FROM Users;"

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            _users.Add(New User With {
                                .Id = Guid.Parse(reader.GetString(0)),
                                .Username = reader.GetString(1),
                                .CompanyName = If(reader.IsDBNull(2), Nothing, reader.GetString(2)),
                                .Email = If(reader.IsDBNull(3), Nothing, reader.GetString(3)),
                                .PasswordHash = reader.GetString(4),
                                .PasswordSalt = reader.GetString(5),
                                .Role = CType([Enum].Parse(GetType(UserRole), reader.GetString(6)), UserRole),
                                .DisplayName = If(reader.IsDBNull(7), Nothing, reader.GetString(7)),
                                .CreatedAt = DateTime.Parse(reader.GetString(8), Globalization.CultureInfo.InvariantCulture),
                                .IsActive = reader.GetBoolean(9),
                                .MustChangePassword = reader.GetBoolean(10)
                            })

                        End While

                    End Using

                End Using
            End Using

            LoggingService.Instance.LogInfo($"Users loaded: {_users.Count} account(s).", "UserRepository")

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "UserRepository")

            _users.Clear()

        End Try

    End Sub

    Private Sub Save(user As User)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction

                    command.CommandText =
                        "INSERT INTO Users (Id, Username, CompanyName, Email, PasswordHash, PasswordSalt, Role, DisplayName, CreatedAt, IsActive, MustChangePassword)
                         VALUES ($id, $username, $companyName, $email, $passwordHash, $passwordSalt, $role, $displayName, $createdAt, $isActive, $mustChangePassword)
                         ON CONFLICT(Id) DO UPDATE SET
                            Username = excluded.Username,
                            CompanyName = excluded.CompanyName,
                            Email = excluded.Email,
                            PasswordHash = excluded.PasswordHash,
                            PasswordSalt = excluded.PasswordSalt,
                            Role = excluded.Role,
                            DisplayName = excluded.DisplayName,
                            CreatedAt = excluded.CreatedAt,
                            IsActive = excluded.IsActive,
                            MustChangePassword = excluded.MustChangePassword;"

                    command.Parameters.AddWithValue("$id", user.Id.ToString())
                    command.Parameters.AddWithValue("$username", user.Username)
                    command.Parameters.AddWithValue("$companyName", If(user.CompanyName Is Nothing, CObj(DBNull.Value), CObj(user.CompanyName)))
                    command.Parameters.AddWithValue("$email", If(user.Email Is Nothing, CObj(DBNull.Value), CObj(user.Email)))
                    command.Parameters.AddWithValue("$passwordHash", user.PasswordHash)
                    command.Parameters.AddWithValue("$passwordSalt", user.PasswordSalt)
                    command.Parameters.AddWithValue("$role", user.Role.ToString())
                    command.Parameters.AddWithValue("$displayName", If(user.DisplayName Is Nothing, CObj(DBNull.Value), CObj(user.DisplayName)))
                    command.Parameters.AddWithValue("$createdAt", user.CreatedAt.ToString("O", Globalization.CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("$isActive", If(user.IsActive, 1, 0))
                    command.Parameters.AddWithValue("$mustChangePassword", If(user.MustChangePassword, 1, 0))

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

End Class
