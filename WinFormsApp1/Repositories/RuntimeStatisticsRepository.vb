Imports System.Globalization
Imports Microsoft.Data.Sqlite

''' <summary>
''' Single source of truth for both Runtime Statistics persistence (Sprint 21.4)
''' and Runtime History management (Sprint 22.1). The only class that ever
''' executes SQL against the RuntimeStatistics table.
'''
''' <para>
''' Architectural note (Sprint 22.1 - Runtime History): Runtime History is not
''' a separate storage layer. It is the historical collection of the same
''' RuntimeStatistics snapshots this repository already stores - each row
''' RuntimeStatisticsPersistenceService writes via <see cref="Save"/> already
''' <i>is</i> one Runtime History record. There is deliberately no
''' RuntimeHistoryRepository, no RuntimeHistoryEntry model, no
''' RuntimeHistoryPersistenceService, and no separate RuntimeHistory table -
''' introducing any of those would duplicate this exact pipeline (same
''' source event, same snapshot, same cadence) for no architectural benefit,
''' violating "never duplicate an existing pipeline." Sprint 22.1's
''' requirements (historical storage, bounded retention, historical
''' querying) are satisfied entirely by extending this class:
''' <list type="bullet">
''' <item><description><b>Runtime history storage</b> - <see cref="Save"/> persists every snapshot RuntimeStatisticsService generates, unchanged since Sprint 21.4.</description></item>
''' <item><description><b>Runtime history retention</b> - <see cref="EnforceRetentionPolicy"/>, added in Sprint 22.1, automatically bounds the table to <see cref="MaxHistoryRecords"/> rows.</description></item>
''' <item><description><b>Runtime history queries</b> - <see cref="GetAll"/>, <see cref="GetLatest()"/>, <see cref="GetLatest(Integer)"/>, and <see cref="GetByDateRange"/> are this repository's historical query surface.</description></item>
''' </list>
''' </para>
'''
''' <para>
''' Takes a RuntimeStatistics snapshot (the exact model RuntimeStatisticsService
''' already builds - Sprint 15.6, extended in Sprint 21.4 with one Timestamp
''' property) in and gives one back out; nothing upstream of this class ever
''' needs to know a database is involved. Every method opens its own
''' short-lived connection via DatabaseManager.CreateConnection() (or, for
''' Save(), DatabaseManager.ExecuteInTransaction()) and disposes it before
''' returning.
''' </para>
''' </summary>
Public Class RuntimeStatisticsRepository

    Private ReadOnly _databaseManager As DatabaseManager

    ''' <summary>
    ''' The Runtime History retention limit - the maximum number of historical
    ''' RuntimeStatistics rows this repository keeps. "Configurable history
    ''' retention" per Sprint 22.1: defaults to the spec'd 100,000, overridable
    ''' per instance via the constructor. Sprint 23.5 (Database Settings) made
    ''' this mutable at runtime - DatabaseSettingsService pushes a new value
    ''' here directly on Save(), so "future inserts must use the new limit"
    ''' requires no restart.
    ''' </summary>
    Public Property MaxHistoryRecords As Integer

    ''' <summary>
    ''' Sprint 23.5: when False, <see cref="Save"/> still inserts the new
    ''' snapshot but skips <see cref="EnforceRetentionPolicy"/> entirely, so
    ''' the table is left to grow unbounded until re-enabled. Defaults to
    ''' True, preserving this class's pre-Sprint-23.5 behavior.
    ''' </summary>
    Public Property AutomaticCleanupEnabled As Boolean = True

    Public Sub New(databaseManager As DatabaseManager, Optional maxHistoryRecords As Integer = 100000)

        _databaseManager = databaseManager
        Me.MaxHistoryRecords = maxHistoryRecords

    End Sub

    ''' <summary>
    ''' Runtime history storage: inserts one Runtime History record for this
    ''' snapshot, then enforces the Runtime History retention policy
    ''' (<see cref="EnforceRetentionPolicy"/>) - both inside a single
    ''' DatabaseManager.ExecuteInTransaction() call (Sprint 21.1 infrastructure),
    ''' so a snapshot is never left counted against the retention limit without
    ''' enforcement having also run. ExecuteInTransaction() already rolls back,
    ''' logs, and swallows any failure on its own - a database error here never
    ''' reaches the caller and never interrupts runtime monitoring.
    ''' </summary>
    Public Sub Save(snapshot As RuntimeStatistics)

        If snapshot Is Nothing Then
            Return
        End If

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                InsertSnapshot(connection, transaction, snapshot)

                If AutomaticCleanupEnabled Then
                    EnforceRetentionPolicy(connection, transaction)
                End If

            End Sub)

    End Sub

    Private Sub InsertSnapshot(connection As SqliteConnection, transaction As SqliteTransaction, snapshot As RuntimeStatistics)

        Using insertCommand As SqliteCommand = connection.CreateCommand()

            insertCommand.Transaction = transaction

            insertCommand.CommandText =
                "INSERT INTO RuntimeStatistics
                    (Timestamp, ApplicationUptimeSeconds, CpuUsage, MemoryUsageMB, WorkingSetMB, ThreadCount, ConnectedPLCCount, PollingPLCCount, PendingWriteCount, ActiveAlarmCount)
                 VALUES
                    ($timestamp, $uptime, $cpu, $memory, $workingSet, $threads, $connected, $polling, $pendingWrites, $activeAlarms);"

            insertCommand.Parameters.AddWithValue("$timestamp", ToUtcString(snapshot.Timestamp))

            insertCommand.Parameters.AddWithValue(
                "$uptime", If(snapshot.ApplicationUptime.HasValue, CObj(snapshot.ApplicationUptime.Value.TotalSeconds), DBNull.Value))

            insertCommand.Parameters.AddWithValue(
                "$cpu", If(snapshot.CpuUsage.HasValue, CObj(snapshot.CpuUsage.Value), DBNull.Value))

            insertCommand.Parameters.AddWithValue(
                "$memory", If(snapshot.MemoryUsageMB.HasValue, CObj(snapshot.MemoryUsageMB.Value), DBNull.Value))

            insertCommand.Parameters.AddWithValue(
                "$workingSet", If(snapshot.WorkingSetMB.HasValue, CObj(snapshot.WorkingSetMB.Value), DBNull.Value))

            insertCommand.Parameters.AddWithValue(
                "$threads", If(snapshot.ThreadCount.HasValue, CObj(snapshot.ThreadCount.Value), DBNull.Value))

            insertCommand.Parameters.AddWithValue("$connected", snapshot.ConnectedPLCCount)
            insertCommand.Parameters.AddWithValue("$polling", snapshot.PollingPLCCount)
            insertCommand.Parameters.AddWithValue("$pendingWrites", snapshot.PendingWriteCount)
            insertCommand.Parameters.AddWithValue("$activeAlarms", snapshot.ActiveAlarmCount)

            insertCommand.ExecuteNonQuery()

        End Using

    End Sub

    ''' <summary>
    ''' Runtime history retention (Sprint 22.1): keeps only the newest
    ''' <see cref="MaxHistoryRecords"/> Runtime History rows, deleting the
    ''' oldest ones once that limit is exceeded. Called automatically by
    ''' <see cref="Save"/> after every successful insert - never exposed to
    ''' the UI, and never invoked on its own outside of Save()'s transaction.
    ''' Id (INTEGER PRIMARY KEY / rowid) is monotonically increasing with
    ''' insertion order, so "keep the newest MaxHistoryRecords rows" is
    ''' exactly "keep the highest Ids" - an index-driven ORDER BY + LIMIT,
    ''' not a full table scan.
    ''' </summary>
    Private Sub EnforceRetentionPolicy(connection As SqliteConnection, transaction As SqliteTransaction)

        Using cleanupCommand As SqliteCommand = connection.CreateCommand()

            cleanupCommand.Transaction = transaction

            cleanupCommand.CommandText =
                "DELETE FROM RuntimeStatistics
                 WHERE Id NOT IN (
                     SELECT Id FROM RuntimeStatistics ORDER BY Id DESC LIMIT $maxRecords
                 );"

            cleanupCommand.Parameters.AddWithValue("$maxRecords", MaxHistoryRecords)

            cleanupCommand.ExecuteNonQuery()

        End Using

    End Sub

    ''' <summary>
    ''' Runtime history query: every retained Runtime History record, newest
    ''' first.
    ''' </summary>
    Public Function GetAll() As List(Of RuntimeStatistics)

        Return QueryStatistics("SELECT * FROM RuntimeStatistics ORDER BY Timestamp DESC;")

    End Function

    ''' <summary>
    ''' Runtime history query: the single most recent Runtime History record,
    ''' or Nothing if none have been persisted yet.
    ''' </summary>
    Public Function GetLatest() As RuntimeStatistics

        Dim results As List(Of RuntimeStatistics) = QueryStatistics("SELECT * FROM RuntimeStatistics ORDER BY Timestamp DESC LIMIT 1;")
        Return If(results.Count > 0, results(0), Nothing)

    End Function

    ''' <summary>
    ''' Runtime history query: the <paramref name="count"/> most recent
    ''' Runtime History records, newest first.
    ''' </summary>
    Public Function GetLatest(count As Integer) As List(Of RuntimeStatistics)

        Return QueryStatistics(
            "SELECT * FROM RuntimeStatistics ORDER BY Timestamp DESC LIMIT $count;",
            Sub(command) command.Parameters.AddWithValue("$count", count))

    End Function

    ''' <summary>
    ''' Runtime history query: every Runtime History record whose Timestamp
    ''' falls within [<paramref name="startTime"/>, <paramref name="endTime"/>],
    ''' newest first.
    ''' </summary>
    Public Function GetByDateRange(startTime As DateTime, endTime As DateTime) As List(Of RuntimeStatistics)

        Return QueryStatistics(
            "SELECT * FROM RuntimeStatistics WHERE Timestamp >= $start AND Timestamp <= $end ORDER BY Timestamp DESC;",
            Sub(command)
                command.Parameters.AddWithValue("$start", ToUtcString(startTime))
                command.Parameters.AddWithValue("$end", ToUtcString(endTime))
            End Sub)

    End Function

    Private Function QueryStatistics(sql As String, Optional configureParameters As Action(Of SqliteCommand) = Nothing) As List(Of RuntimeStatistics)

        Dim results As New List(Of RuntimeStatistics)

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

            LoggingService.Instance.LogException(ex, "RuntimeStatisticsRepository")

        End Try

        Return results

    End Function

    Private Function ReadEntry(reader As SqliteDataReader) As RuntimeStatistics

        Dim snapshot As New RuntimeStatistics With {
            .Timestamp = FromUtcString(reader.GetString(reader.GetOrdinal("Timestamp"))),
            .ConnectedPLCCount = reader.GetInt32(reader.GetOrdinal("ConnectedPLCCount")),
            .PollingPLCCount = reader.GetInt32(reader.GetOrdinal("PollingPLCCount")),
            .PendingWriteCount = reader.GetInt32(reader.GetOrdinal("PendingWriteCount")),
            .ActiveAlarmCount = reader.GetInt32(reader.GetOrdinal("ActiveAlarmCount"))
        }

        Dim uptimeOrdinal As Integer = reader.GetOrdinal("ApplicationUptimeSeconds")
        If Not reader.IsDBNull(uptimeOrdinal) Then
            snapshot.ApplicationUptime = TimeSpan.FromSeconds(reader.GetDouble(uptimeOrdinal))
        End If

        Dim cpuOrdinal As Integer = reader.GetOrdinal("CpuUsage")
        If Not reader.IsDBNull(cpuOrdinal) Then
            snapshot.CpuUsage = reader.GetDouble(cpuOrdinal)
        End If

        Dim memoryOrdinal As Integer = reader.GetOrdinal("MemoryUsageMB")
        If Not reader.IsDBNull(memoryOrdinal) Then
            snapshot.MemoryUsageMB = reader.GetDouble(memoryOrdinal)
        End If

        Dim workingSetOrdinal As Integer = reader.GetOrdinal("WorkingSetMB")
        If Not reader.IsDBNull(workingSetOrdinal) Then
            snapshot.WorkingSetMB = reader.GetDouble(workingSetOrdinal)
        End If

        Dim threadCountOrdinal As Integer = reader.GetOrdinal("ThreadCount")
        If Not reader.IsDBNull(threadCountOrdinal) Then
            snapshot.ThreadCount = reader.GetInt32(threadCountOrdinal)
        End If

        Return snapshot

    End Function

    Private Shared Function ToUtcString(value As DateTime) As String

        Return value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture)

    End Function

    Private Shared Function FromUtcString(value As String) As DateTime

        Return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)

    End Function

End Class
