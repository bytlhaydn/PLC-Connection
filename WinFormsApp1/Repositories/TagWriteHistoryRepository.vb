Imports System.Globalization
Imports Microsoft.Data.Sqlite

''' <summary>
''' The only class that ever executes SQL against the TagWriteHistory table
''' (Sprint 22.3). Takes a TagWriteHistoryEntry in and gives one back out;
''' nothing upstream of this class ever needs to know a database is
''' involved. Save() wraps the insert and retention enforcement in one
''' DatabaseManager.ExecuteInTransaction() call, mirroring
''' TagReadHistoryRepository's own Sprint 22.2 pattern.
''' </summary>
Public Class TagWriteHistoryRepository

    Private ReadOnly _databaseManager As DatabaseManager

    ''' <summary>
    ''' The maximum number of TagWriteHistory rows this repository keeps -
    ''' defaults to the spec'd 500,000, overridable per instance. Sprint 23.5
    ''' made this mutable at runtime - DatabaseSettingsService pushes a new
    ''' value here directly on Save(), so future inserts use the new limit
    ''' with no restart.
    ''' </summary>
    Public Property MaxHistoryRecords As Integer

    ''' <summary>
    ''' Sprint 23.5: when False, <see cref="Save"/> still inserts the new
    ''' entry but skips <see cref="EnforceRetentionPolicy"/> entirely.
    ''' Defaults to True, preserving this class's pre-Sprint-23.5 behavior.
    ''' </summary>
    Public Property AutomaticCleanupEnabled As Boolean = True

    Public Sub New(databaseManager As DatabaseManager, Optional maxHistoryRecords As Integer = 500000)

        _databaseManager = databaseManager
        Me.MaxHistoryRecords = maxHistoryRecords

    End Sub

    ''' <summary>
    ''' Inserts one Tag Write History record, then enforces retention - both
    ''' inside a single transaction, so a row is never left counted against
    ''' the limit without enforcement having also run. Duplicate-value
    ''' filtering happens upstream, in TagWriteHistoryService - this method
    ''' persists whatever entry it is given. ExecuteInTransaction() already
    ''' rolls back, logs, and swallows any failure on its own - a database
    ''' error here never reaches the caller and never interrupts PLC
    ''' communication.
    ''' </summary>
    Public Sub Save(entry As TagWriteHistoryEntry)

        If entry Is Nothing Then
            Return
        End If

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                InsertEntry(connection, transaction, entry)

                If AutomaticCleanupEnabled Then
                    EnforceRetentionPolicy(connection, transaction)
                End If

            End Sub)

    End Sub

    Private Sub InsertEntry(connection As SqliteConnection, transaction As SqliteTransaction, entry As TagWriteHistoryEntry)

        Using insertCommand As SqliteCommand = connection.CreateCommand()

            insertCommand.Transaction = transaction

            insertCommand.CommandText =
                "INSERT INTO TagWriteHistory
                    (Timestamp, PlcId, PlcName, TagName, Address, DataType, PreviousValue, NewValue, WriteDurationMs, Success, Username)
                 VALUES
                    ($timestamp, $plcId, $plcName, $tagName, $address, $dataType, $previousValue, $newValue, $writeDurationMs, $success, $username);"

            insertCommand.Parameters.AddWithValue("$timestamp", ToUtcString(entry.Timestamp))
            insertCommand.Parameters.AddWithValue("$plcId", entry.PlcId.ToString())
            insertCommand.Parameters.AddWithValue("$plcName", If(entry.PlcName Is Nothing, CObj(DBNull.Value), CObj(entry.PlcName)))
            insertCommand.Parameters.AddWithValue("$tagName", entry.TagName)
            insertCommand.Parameters.AddWithValue("$address", If(entry.Address Is Nothing, CObj(DBNull.Value), CObj(entry.Address)))
            insertCommand.Parameters.AddWithValue("$dataType", entry.DataType.ToString())

            insertCommand.Parameters.AddWithValue(
                "$previousValue", If(entry.PreviousValue Is Nothing, CObj(DBNull.Value), CObj(Convert.ToString(entry.PreviousValue, CultureInfo.InvariantCulture))))

            insertCommand.Parameters.AddWithValue(
                "$newValue", If(entry.NewValue Is Nothing, CObj(DBNull.Value), CObj(Convert.ToString(entry.NewValue, CultureInfo.InvariantCulture))))

            insertCommand.Parameters.AddWithValue("$writeDurationMs", entry.WriteDurationMs)
            insertCommand.Parameters.AddWithValue("$success", entry.Success)
            insertCommand.Parameters.AddWithValue("$username", If(entry.Username Is Nothing, CObj(DBNull.Value), CObj(entry.Username)))

            insertCommand.ExecuteNonQuery()

        End Using

    End Sub

    ''' <summary>
    ''' Keeps only the newest MaxHistoryRecords rows, deleting the oldest
    ''' ones once that limit is exceeded. Called automatically by Save()
    ''' after every successful insert - never exposed to the UI. Id
    ''' (INTEGER PRIMARY KEY / rowid) is monotonically increasing with
    ''' insertion order, so this is an index-driven ORDER BY + LIMIT, not a
    ''' full table scan.
    ''' </summary>
    Private Sub EnforceRetentionPolicy(connection As SqliteConnection, transaction As SqliteTransaction)

        Using cleanupCommand As SqliteCommand = connection.CreateCommand()

            cleanupCommand.Transaction = transaction

            cleanupCommand.CommandText =
                "DELETE FROM TagWriteHistory
                 WHERE Id NOT IN (
                     SELECT Id FROM TagWriteHistory ORDER BY Id DESC LIMIT $maxRecords
                 );"

            cleanupCommand.Parameters.AddWithValue("$maxRecords", MaxHistoryRecords)

            cleanupCommand.ExecuteNonQuery()

        End Using

    End Sub

    Public Function GetAll() As List(Of TagWriteHistoryEntry)

        Return QueryHistory("SELECT * FROM TagWriteHistory ORDER BY Timestamp DESC;")

    End Function

    Public Function GetLatest() As TagWriteHistoryEntry

        Dim results As List(Of TagWriteHistoryEntry) = QueryHistory("SELECT * FROM TagWriteHistory ORDER BY Timestamp DESC LIMIT 1;")
        Return If(results.Count > 0, results(0), Nothing)

    End Function

    Public Function GetLatest(count As Integer) As List(Of TagWriteHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagWriteHistory ORDER BY Timestamp DESC LIMIT $count;",
            Sub(command) command.Parameters.AddWithValue("$count", count))

    End Function

    Public Function GetByTag(tagName As String) As List(Of TagWriteHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagWriteHistory WHERE TagName = $tagName ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$tagName", tagName))

    End Function

    Public Function GetByPlc(plcId As Guid) As List(Of TagWriteHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagWriteHistory WHERE PlcId = $plcId ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$plcId", plcId.ToString()))

    End Function

    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of TagWriteHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagWriteHistory WHERE Timestamp >= $start AND Timestamp <= $end ORDER BY Timestamp DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    Private Function QueryHistory(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of TagWriteHistoryEntry)

        Dim results As New List(Of TagWriteHistoryEntry)

        Try

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = sql
                    configureParameters?.Invoke(command)

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()
                            results.Add(ReadEntry(reader))
                        End While

                    End Using

                End Using
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "TagWriteHistoryRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As TagWriteHistoryEntry

        Dim entry As New TagWriteHistoryEntry With {
            .Timestamp = FromUtcString(reader.GetString(reader.GetOrdinal("Timestamp"))),
            .PlcId = Guid.Parse(reader.GetString(reader.GetOrdinal("PlcId"))),
            .PlcName = GetNullableString(reader, "PlcName"),
            .TagName = reader.GetString(reader.GetOrdinal("TagName")),
            .Address = GetNullableString(reader, "Address"),
            .DataType = reader.GetString(reader.GetOrdinal("DataType")),
            .PreviousValue = GetNullableString(reader, "PreviousValue"),
            .NewValue = GetNullableString(reader, "NewValue"),
            .WriteDurationMs = reader.GetInt64(reader.GetOrdinal("WriteDurationMs")),
            .Success = reader.GetBoolean(reader.GetOrdinal("Success")),
            .Username = GetNullableString(reader, "Username")
        }

        Return entry

    End Function

    Private Shared Function GetNullableString(reader As SqliteDataReader, columnName As String) As String

        Dim ordinal As Integer = reader.GetOrdinal(columnName)
        Return If(reader.IsDBNull(ordinal), Nothing, reader.GetString(ordinal))

    End Function

    Private Shared Function ToUtcString(value As DateTime) As String

        Return value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture)

    End Function

    Private Shared Function FromUtcString(value As String) As DateTime

        Return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)

    End Function

End Class
