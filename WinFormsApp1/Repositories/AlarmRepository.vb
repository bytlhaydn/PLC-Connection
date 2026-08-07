Imports System.Globalization
Imports Microsoft.Data.Sqlite

' Sprint 21.2: the only class that ever executes SQL against the Alarms
' table. Takes an AlarmHistoryEntry (the exact model AlarmHistoryService
' already builds - Sprint 18.1) in and gives one back out; nothing upstream
' of this class ever needs to know a database is involved. Every public
' method opens its own short-lived connection via DatabaseManager.
' CreateConnection() and disposes it before returning - "open connections
' only when required."
Public Class AlarmRepository

    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

    End Sub

    ' Inserts one row for a newly raised alarm occurrence. INSERT OR IGNORE
    ' against Id (the table's PRIMARY KEY) is the duplicate guard the spec
    ' calls for - if Save() is ever called twice for the same
    ' AlarmHistoryEntry (e.g. RaiseAlarm() firing twice for an alarm that's
    ' already active), the second call silently changes nothing rather than
    ' inserting a second row or throwing. Timestamps are stored as UTC ISO
    ' 8601 strings, sortable and unambiguous regardless of the machine's
    ' local time zone.
    Public Sub Save(entry As AlarmHistoryEntry)

        If entry Is Nothing Then
            Return
        End If

        Try

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText =
                        "INSERT OR IGNORE INTO Alarms
                            (Id, AlarmId, TagName, AlarmName, Severity, Message, RaisedTime, ClearedTime, DurationSeconds, State)
                         VALUES
                            ($id, $alarmId, $tagName, $alarmName, $severity, $message, $raisedTime, NULL, NULL, $state);"

                    command.Parameters.AddWithValue("$id", entry.Id.ToString())
                    command.Parameters.AddWithValue("$alarmId", entry.AlarmId.ToString())
                    command.Parameters.AddWithValue("$tagName", entry.TagName)
                    command.Parameters.AddWithValue("$alarmName", If(entry.AlarmName Is Nothing, CObj(DBNull.Value), CObj(entry.AlarmName)))
                    command.Parameters.AddWithValue("$severity", entry.Severity.ToString())
                    command.Parameters.AddWithValue("$message", If(entry.Message Is Nothing, CObj(DBNull.Value), CObj(entry.Message)))
                    command.Parameters.AddWithValue("$raisedTime", ToUtcString(entry.RaisedTime))
                    command.Parameters.AddWithValue("$state", entry.State.ToString())

                    command.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmRepository")

        End Try

    End Sub

    ' Updates the one existing row for this occurrence (matched by Id) -
    ' never inserts. An entry whose Id has no matching row (Save() never
    ' ran, or already failed) simply updates zero rows rather than throwing.
    Public Sub UpdateCleared(entry As AlarmHistoryEntry)

        If entry Is Nothing Then
            Return
        End If

        Try

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText =
                        "UPDATE Alarms
                         SET ClearedTime = $clearedTime,
                             DurationSeconds = $durationSeconds,
                             State = $state
                         WHERE Id = $id;"

                    command.Parameters.AddWithValue("$id", entry.Id.ToString())

                    command.Parameters.AddWithValue(
                        "$clearedTime",
                        If(entry.ClearedTime.HasValue, CObj(ToUtcString(entry.ClearedTime.Value)), DBNull.Value))

                    command.Parameters.AddWithValue(
                        "$durationSeconds",
                        If(entry.Duration.HasValue, CObj(entry.Duration.Value.TotalSeconds), DBNull.Value))

                    command.Parameters.AddWithValue("$state", entry.State.ToString())

                    command.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmRepository")

        End Try

    End Sub

    Public Function GetAll() As List(Of AlarmHistoryEntry)

        Return QueryAlarms("SELECT * FROM Alarms ORDER BY RaisedTime DESC;")

    End Function

    Public Function GetActive() As List(Of AlarmHistoryEntry)

        Return QueryAlarms(
            "SELECT * FROM Alarms WHERE State = $state ORDER BY RaisedTime DESC;",
            Sub(command) command.Parameters.AddWithValue("$state", AlarmHistoryState.Active.ToString()))

    End Function

    Public Function GetCleared() As List(Of AlarmHistoryEntry)

        Return QueryAlarms(
            "SELECT * FROM Alarms WHERE State = $state ORDER BY RaisedTime DESC;",
            Sub(command) command.Parameters.AddWithValue("$state", AlarmHistoryState.Cleared.ToString()))

    End Function

    Public Function GetBySeverity(severity As AlarmSeverity) As List(Of AlarmHistoryEntry)

        Return QueryAlarms(
            "SELECT * FROM Alarms WHERE Severity = $severity ORDER BY RaisedTime DESC;",
            Sub(command) command.Parameters.AddWithValue("$severity", severity.ToString()))

    End Function

    ' startUtc/endUtc are expected already in UTC (or are converted here),
    ' matching how RaisedTime itself is always stored.
    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of AlarmHistoryEntry)

        Return QueryAlarms(
            "SELECT * FROM Alarms WHERE RaisedTime >= $start AND RaisedTime <= $end ORDER BY RaisedTime DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    Private Function QueryAlarms(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of AlarmHistoryEntry)

        Dim results As New List(Of AlarmHistoryEntry)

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

            LoggingService.Instance.LogException(ex, "AlarmRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As AlarmHistoryEntry

        Dim entry As New AlarmHistoryEntry With {
            .Id = Guid.Parse(reader.GetString(reader.GetOrdinal("Id"))),
            .AlarmId = Guid.Parse(reader.GetString(reader.GetOrdinal("AlarmId"))),
            .TagName = reader.GetString(reader.GetOrdinal("TagName")),
            .AlarmName = GetNullableString(reader, "AlarmName"),
            .Severity = [Enum].Parse(Of AlarmSeverity)(reader.GetString(reader.GetOrdinal("Severity"))),
            .Message = GetNullableString(reader, "Message"),
            .RaisedTime = FromUtcString(reader.GetString(reader.GetOrdinal("RaisedTime"))),
            .State = [Enum].Parse(Of AlarmHistoryState)(reader.GetString(reader.GetOrdinal("State")))
        }

        Dim clearedTimeText As String = GetNullableString(reader, "ClearedTime")

        If clearedTimeText IsNot Nothing Then
            entry.ClearedTime = FromUtcString(clearedTimeText)
        End If

        Dim durationOrdinal As Integer = reader.GetOrdinal("DurationSeconds")

        If Not reader.IsDBNull(durationOrdinal) Then
            entry.Duration = TimeSpan.FromSeconds(reader.GetDouble(durationOrdinal))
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
