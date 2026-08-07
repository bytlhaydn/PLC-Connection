Imports System.Globalization
Imports Microsoft.Data.Sqlite

' Sprint 21.5: the only class that ever executes SQL against the
' ConnectionHistory table. Takes a ConnectionHistoryEntry in and gives one
' back out; nothing upstream of this class ever needs to know a database is
' involved. Every method opens its own short-lived connection via
' DatabaseManager.CreateConnection() and disposes it before returning.
Public Class ConnectionHistoryRepository

    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

    End Sub

    ' A single parameterized INSERT per event - the natural point a future
    ' batching optimization would wrap in a transaction and a loop without
    ' this signature (or any caller) needing to change.
    Public Sub Save(entry As ConnectionHistoryEntry)

        If entry Is Nothing Then
            Return
        End If

        Try

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText =
                        "INSERT INTO ConnectionHistory
                            (Timestamp, EventType, IpAddress, Rack, Slot, Reason, DurationSeconds, ErrorMessage)
                         VALUES
                            ($timestamp, $eventType, $ipAddress, $rack, $slot, $reason, $durationSeconds, $errorMessage);"

                    command.Parameters.AddWithValue("$timestamp", ToUtcString(entry.Timestamp))
                    command.Parameters.AddWithValue("$eventType", entry.EventType.ToString())
                    command.Parameters.AddWithValue("$ipAddress", If(entry.IpAddress Is Nothing, CObj(DBNull.Value), CObj(entry.IpAddress)))
                    command.Parameters.AddWithValue("$rack", entry.Rack)
                    command.Parameters.AddWithValue("$slot", entry.Slot)
                    command.Parameters.AddWithValue("$reason", If(entry.Reason Is Nothing, CObj(DBNull.Value), CObj(entry.Reason)))

                    command.Parameters.AddWithValue(
                        "$durationSeconds", If(entry.DurationSeconds.HasValue, CObj(entry.DurationSeconds.Value), DBNull.Value))

                    command.Parameters.AddWithValue(
                        "$errorMessage", If(entry.ErrorMessage Is Nothing, CObj(DBNull.Value), CObj(entry.ErrorMessage)))

                    command.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ConnectionHistoryRepository")

        End Try

    End Sub

    Public Function GetAll() As List(Of ConnectionHistoryEntry)

        Return QueryHistory("SELECT * FROM ConnectionHistory ORDER BY Timestamp DESC;")

    End Function

    ' The single most recent event, or Nothing if none have been persisted
    ' yet.
    Public Function GetLatest() As ConnectionHistoryEntry

        Dim results As List(Of ConnectionHistoryEntry) = QueryHistory("SELECT * FROM ConnectionHistory ORDER BY Timestamp DESC LIMIT 1;")
        Return If(results.Count > 0, results(0), Nothing)

    End Function

    Public Function GetLatest(count As Integer) As List(Of ConnectionHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM ConnectionHistory ORDER BY Timestamp DESC LIMIT $count;",
            Sub(command) command.Parameters.AddWithValue("$count", count))

    End Function

    Public Function GetByEventType(eventType As ConnectionEventType) As List(Of ConnectionHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM ConnectionHistory WHERE EventType = $eventType ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$eventType", eventType.ToString()))

    End Function

    Public Function GetByIpAddress(ipAddress As String) As List(Of ConnectionHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM ConnectionHistory WHERE IpAddress = $ipAddress ORDER BY Timestamp DESC;",
            Sub(command) command.Parameters.AddWithValue("$ipAddress", ipAddress))

    End Function

    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of ConnectionHistoryEntry)

        Return QueryHistory(
            "SELECT * FROM ConnectionHistory WHERE Timestamp >= $start AND Timestamp <= $end ORDER BY Timestamp DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    Private Function QueryHistory(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of ConnectionHistoryEntry)

        Dim results As New List(Of ConnectionHistoryEntry)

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

            LoggingService.Instance.LogException(ex, "ConnectionHistoryRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As ConnectionHistoryEntry

        Dim entry As New ConnectionHistoryEntry With {
            .Timestamp = FromUtcString(reader.GetString(reader.GetOrdinal("Timestamp"))),
            .EventType = [Enum].Parse(Of ConnectionEventType)(reader.GetString(reader.GetOrdinal("EventType"))),
            .IpAddress = GetNullableString(reader, "IpAddress"),
            .Rack = reader.GetInt32(reader.GetOrdinal("Rack")),
            .Slot = reader.GetInt32(reader.GetOrdinal("Slot")),
            .Reason = GetNullableString(reader, "Reason"),
            .ErrorMessage = GetNullableString(reader, "ErrorMessage")
        }

        Dim durationOrdinal As Integer = reader.GetOrdinal("DurationSeconds")
        If Not reader.IsDBNull(durationOrdinal) Then
            entry.DurationSeconds = reader.GetDouble(durationOrdinal)
        End If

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
