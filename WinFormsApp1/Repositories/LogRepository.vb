Imports System.Globalization
Imports Microsoft.Data.Sqlite

' Sprint 21.3: the only class that ever executes SQL against the Logs
' table. Takes a LogEntry (the exact model LoggingService already builds -
' Time/Severity/Source/Message/ThreadId) in and gives one back out; nothing
' upstream of this class ever needs to know a database is involved.
'
' Save() deliberately does NOT catch its own exceptions (every other method
' here does). LogPersistenceService is this repository's only writer, and
' it reacts to LoggingService.LogGenerated - the same event a failure
' report would itself go through. If Save() swallowed and self-logged a
' failure here, that log call would raise LogGenerated again, re-entering
' the exact handler that just failed, which could fail again... an
' unbounded synchronous recursion ending in a StackOverflowException.
' Letting the exception propagate keeps that recursion-safety decision in
' one place - LogPersistenceService, which already knows it is inside a
' LogGenerated handler and guards against re-entry.
Public Class LogRepository

    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

    End Sub

    Public Sub Save(entry As LogEntry)

        If entry Is Nothing Then
            Return
        End If

        Using connection As SqliteConnection = _databaseManager.CreateConnection()
            Using command As SqliteCommand = connection.CreateCommand()

                command.CommandText =
                    "INSERT INTO Logs (Timestamp, Level, Source, Message, ThreadId)
                     VALUES ($timestamp, $level, $source, $message, $threadId);"

                command.Parameters.AddWithValue("$timestamp", ToUtcString(entry.Time))
                command.Parameters.AddWithValue("$level", entry.Severity.ToString())
                command.Parameters.AddWithValue("$source", If(entry.Source Is Nothing, CObj(DBNull.Value), CObj(entry.Source)))
                command.Parameters.AddWithValue("$message", If(entry.Message Is Nothing, CObj(DBNull.Value), CObj(entry.Message)))
                command.Parameters.AddWithValue("$threadId", entry.ThreadId)

                command.ExecuteNonQuery()

            End Using
        End Using

    End Sub

    Public Function GetAll() As List(Of LogEntry)

        Return QueryLogs("SELECT * FROM Logs ORDER BY Id DESC;")

    End Function

    Public Function GetByLevel(level As LogLevel) As List(Of LogEntry)

        Return QueryLogs(
            "SELECT * FROM Logs WHERE Level = $level ORDER BY Id DESC;",
            Sub(command) command.Parameters.AddWithValue("$level", level.ToString()))

    End Function

    ' Case-insensitive, matching LogFilterService's own Source comparison.
    Public Function GetBySource(source As String) As List(Of LogEntry)

        Return QueryLogs(
            "SELECT * FROM Logs WHERE Source = $source COLLATE NOCASE ORDER BY Id DESC;",
            Sub(command) command.Parameters.AddWithValue("$source", source))

    End Function

    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of LogEntry)

        Return QueryLogs(
            "SELECT * FROM Logs WHERE Timestamp >= $start AND Timestamp <= $end ORDER BY Id DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    ' Ordered by Id (not Timestamp) - Id is monotonically increasing even
    ' when many logs share the same millisecond under heavy concurrent
    ' logging, so "latest N" stays unambiguous.
    Public Function GetLatest(count As Integer) As List(Of LogEntry)

        Return QueryLogs(
            "SELECT * FROM Logs ORDER BY Id DESC LIMIT $count;",
            Sub(command) command.Parameters.AddWithValue("$count", count))

    End Function

    Private Function QueryLogs(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of LogEntry)

        Dim results As New List(Of LogEntry)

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

            ' Safe to self-log here: these query methods are never called
            ' from inside LoggingService.LogGenerated (only Save() is), so
            ' there is no re-entrancy risk.
            LoggingService.Instance.LogException(ex, "LogRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As LogEntry

        Return New LogEntry With {
            .Time = FromUtcString(reader.GetString(reader.GetOrdinal("Timestamp"))),
            .Severity = [Enum].Parse(Of LogLevel)(reader.GetString(reader.GetOrdinal("Level"))),
            .Source = GetNullableString(reader, "Source"),
            .Message = GetNullableString(reader, "Message"),
            .ThreadId = reader.GetInt32(reader.GetOrdinal("ThreadId"))
        }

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
