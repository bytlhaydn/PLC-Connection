Imports Microsoft.Data.Sqlite

''' <summary>
''' Sprint 23.2: the only class that ever executes SQL against the
''' ApplicationSettings table - a generic key/value store, deliberately not
''' polling-specific, so this same repository is reused as-is by
''' Communication/Logging/Database/Theme settings in later sprints without
''' any polling-specific SQL anywhere in it.
''' </summary>
Public Class ApplicationSettingsRepository

    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

    End Sub

    ''' <summary>
    ''' Returns the stored value for key, or Nothing if no row exists (or
    ''' the read failed) - "no value yet" and "read failed" are both
    ''' equally safe for a caller to treat as "use the default."
    ''' </summary>
    Public Function GetValue(key As String) As String

        Try

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Value FROM ApplicationSettings WHERE Key = $key;"
                    command.Parameters.AddWithValue("$key", key)

                    Dim result As Object = command.ExecuteScalar()

                    Return If(result Is Nothing OrElse result Is DBNull.Value, Nothing, CStr(result))

                End Using
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ApplicationSettingsRepository")
            Return Nothing

        End Try

    End Function

    ''' <summary>
    ''' Inserts or updates one key's value in a single statement (SQLite
    ''' upsert). Returns False on failure (rather than throwing) so a
    ''' caller like PollingSettingsService can tell a genuine database
    ''' failure apart from success without relying on exception handling -
    ''' DatabaseManager.ExecuteInTransaction() already logs the exception
    ''' and rolls back internally.
    ''' </summary>
    Public Function SetValue(key As String, value As String) As Boolean

        Return _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction

                    command.CommandText =
                        "INSERT INTO ApplicationSettings (Key, Value) VALUES ($key, $value)
                         ON CONFLICT(Key) DO UPDATE SET Value = excluded.Value;"

                    command.Parameters.AddWithValue("$key", key)
                    command.Parameters.AddWithValue("$value", If(value Is Nothing, CObj(DBNull.Value), CObj(value)))

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Function

End Class
