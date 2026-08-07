Imports System.Globalization
Imports Microsoft.Data.Sqlite

''' <summary>
''' The only class that ever executes SQL against the TagReadHistory table
''' (Sprint 22.2). Takes a TagReadHistoryEntry in and gives one back out;
''' nothing upstream of this class ever needs to know a database is
''' involved. Save() wraps the insert and retention enforcement in one
''' DatabaseManager.ExecuteInTransaction() call, mirroring
''' RuntimeStatisticsRepository's own Sprint 22.1 pattern - the second
''' repository to reuse that infrastructure rather than inventing a second
''' way to do insert-then-trim.
''' </summary>
Public Class TagReadHistoryRepository

    Private ReadOnly _databaseManager As DatabaseManager

    ''' <summary>
    ''' The maximum number of TagReadHistory rows this repository keeps -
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
    ''' Inserts one Tag Read History record, then enforces retention - both
    ''' inside a single transaction, so a row is never left counted against
    ''' the limit without enforcement having also run. Duplicate-value
    ''' filtering happens upstream, in TagReadHistoryService - this method
    ''' persists whatever entry it is given. ExecuteInTransaction() already
    ''' rolls back, logs, and swallows any failure on its own - a database
    ''' error here never reaches the caller and never interrupts PLC
    ''' reading.
    ''' </summary>
    Public Sub Save(entry As TagReadHistoryEntry)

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

    Private Sub InsertEntry(connection As SqliteConnection, transaction As SqliteTransaction, entry As TagReadHistoryEntry)

        Using insertCommand As SqliteCommand = connection.CreateCommand()

            insertCommand.Transaction = transaction

            insertCommand.CommandText =
                "INSERT INTO TagReadHistory
                    (Timestamp, PlcId, PlcName, TagName, Address, DataType, Value, Quality, ReadDurationMs)
                 VALUES
                    ($timestamp, $plcId, $plcName, $tagName, $address, $dataType, $value, $quality, $readDurationMs);"

            insertCommand.Parameters.AddWithValue("$timestamp", ToUtcString(entry.Timestamp))
            insertCommand.Parameters.AddWithValue("$plcId", entry.PlcId.ToString())
            insertCommand.Parameters.AddWithValue("$plcName", If(entry.PlcName Is Nothing, CObj(DBNull.Value), CObj(entry.PlcName)))
            insertCommand.Parameters.AddWithValue("$tagName", entry.TagName)
            insertCommand.Parameters.AddWithValue("$address", If(entry.Address Is Nothing, CObj(DBNull.Value), CObj(entry.Address)))
            insertCommand.Parameters.AddWithValue("$dataType", entry.DataType.ToString())

            insertCommand.Parameters.AddWithValue(
                "$value", If(entry.Value Is Nothing, CObj(DBNull.Value), CObj(Convert.ToString(entry.Value, CultureInfo.InvariantCulture))))

            insertCommand.Parameters.AddWithValue("$quality", entry.Quality.ToString())
            insertCommand.Parameters.AddWithValue("$readDurationMs", entry.ReadDurationMs)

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
                "DELETE FROM TagReadHistory
                 WHERE Id NOT IN (
                     SELECT Id FROM TagReadHistory ORDER BY Id DESC LIMIT $maxRecords
                 );"

            cleanupCommand.Parameters.AddWithValue("$maxRecords", MaxHistoryRecords)

            cleanupCommand.ExecuteNonQuery()

        End Using

    End Sub

    Public Function GetAll() As List(Of TagReadHistoryEntry)

        Return QueryHistory("SELECT * FROM TagReadHistory ORDER BY Timestamp DESC;")

    End Function

    Public Function GetLatest() As TagReadHistoryEntry

        Dim results As List(Of TagReadHistoryEntry) = QueryHistory("SELECT * FROM TagReadHistory ORDER BY Timestamp DESC LIMIT 1;")
        Return If(results.Count > 0, results(0), Nothing)

    End Function

    Public Function GetLatest(count As Integer) As List(Of TagReadHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagReadHistory ORDER BY Timestamp DESC LIMIT $count;",
            Sub(command) command.Parameters.AddWithValue("$count", count))

    End Function

    Public Function GetByTag(tagName As String) As List(Of TagReadHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagReadHistory WHERE TagName = $tagName ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$tagName", tagName))

    End Function

    Public Function GetByPlc(plcId As Guid) As List(Of TagReadHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagReadHistory WHERE PlcId = $plcId ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$plcId", plcId.ToString()))

    End Function

    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of TagReadHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM TagReadHistory WHERE Timestamp >= $start AND Timestamp <= $end ORDER BY Timestamp DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    Private Function QueryHistory(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of TagReadHistoryEntry)

        Dim results As New List(Of TagReadHistoryEntry)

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

            LoggingService.Instance.LogException(ex, "TagReadHistoryRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As TagReadHistoryEntry

        Dim entry As New TagReadHistoryEntry With {
            .Timestamp = FromUtcString(reader.GetString(reader.GetOrdinal("Timestamp"))),
            .PlcId = Guid.Parse(reader.GetString(reader.GetOrdinal("PlcId"))),
            .PlcName = GetNullableString(reader, "PlcName"),
            .TagName = reader.GetString(reader.GetOrdinal("TagName")),
            .Address = GetNullableString(reader, "Address"),
            .DataType = [Enum].Parse(Of PLCTagDataType)(reader.GetString(reader.GetOrdinal("DataType"))),
            .Value = GetNullableString(reader, "Value"),
            .Quality = [Enum].Parse(Of TagReadQuality)(reader.GetString(reader.GetOrdinal("Quality"))),
            .ReadDurationMs = reader.GetInt64(reader.GetOrdinal("ReadDurationMs"))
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
