Imports Microsoft.Data.Sqlite

' Sprint 21.1: creates the Data\ folder (via SQLiteConnectionFactory), the
' database file, and the four empty tables this sprint scopes in -
' Alarms/Logs/RuntimeStatistics/ConnectionHistory. Every statement is
' CREATE TABLE IF NOT EXISTS, so running this against a database that
' already has data in it is a no-op: existing rows are never touched, and
' no INSERT/UPDATE ever happens here - persistence logic belongs to later
' sprints and dedicated repositories.
'
' Sprint 22.2 adds one more table, TagReadHistory, Sprint 22.3 adds
' TagWriteHistory, and Sprint 23.2 adds ApplicationSettings - all purely
' additive; none of the original tables are ever altered.
'
' Tag Manager TIA Integration Task adds Tags - unlike every table above
' (append-only event logs), this one holds exactly one row per
' TagRepository entry, kept in sync via upsert rather than insert-only.
Public Class DatabaseInitializer

    Private ReadOnly _connectionFactory As SQLiteConnectionFactory

    Public Sub New(connectionFactory As SQLiteConnectionFactory)

        _connectionFactory = connectionFactory

    End Sub

    Public Sub EnsureDatabaseAndTables()

        Using connection As SqliteConnection = _connectionFactory.CreateConnection()

            CreateAlarmsTable(connection)
            CreateLogsTable(connection)
            CreateRuntimeStatisticsTable(connection)
            CreateConnectionHistoryTable(connection)
            CreateTagReadHistoryTable(connection)
            CreateTagWriteHistoryTable(connection)
            CreateApplicationSettingsTable(connection)
            CreateTagsTable(connection)
            CreateAlarmRulesTable(connection)

        End Using

    End Sub

    ' Columns mirror Models\AlarmHistoryEntry.vb, the existing in-memory
    ' shape AlarmHistoryService already builds - kept aligned so the alarm
    ' persistence sprint that eventually writes to this table has no schema
    ' surprises, without this sprint implementing any of that logic itself.
    Private Sub CreateAlarmsTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS Alarms (
                Id TEXT PRIMARY KEY,
                AlarmId TEXT NOT NULL,
                TagName TEXT NOT NULL,
                AlarmName TEXT,
                Severity TEXT NOT NULL,
                Message TEXT,
                RaisedTime TEXT NOT NULL,
                ClearedTime TEXT,
                DurationSeconds REAL,
                State TEXT NOT NULL
            );")

    End Sub

    ' Columns mirror Models\LogEntry.vb.
    Private Sub CreateLogsTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS Logs (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                Level TEXT NOT NULL,
                Source TEXT,
                Message TEXT,
                ThreadId INTEGER
            );")

    End Sub

    ' Columns mirror Models\RuntimeStatistics.vb - one row would represent
    ' one RuntimeStatisticsService.BuildStatistics() snapshot, timestamped.
    Private Sub CreateRuntimeStatisticsTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS RuntimeStatistics (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                ApplicationUptimeSeconds REAL,
                CpuUsage REAL,
                MemoryUsageMB REAL,
                WorkingSetMB REAL,
                ThreadCount INTEGER,
                ConnectedPLCCount INTEGER,
                PollingPLCCount INTEGER,
                PendingWriteCount INTEGER,
                ActiveAlarmCount INTEGER
            );")

    End Sub

    ' One row per connect/disconnect event - EventType/Reason mirror
    ' PLCConnectionManager's Connected/Disconnected events and the existing
    ' Enums\ConnectReason.vb (Manual/AutomaticStartup/AutomaticReconnect).
    Private Sub CreateConnectionHistoryTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS ConnectionHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                EventType TEXT NOT NULL,
                IpAddress TEXT,
                Rack INTEGER,
                Slot INTEGER,
                Reason TEXT,
                DurationSeconds REAL,
                ErrorMessage TEXT
            );")

    End Sub

    ' Columns mirror Models\TagReadHistoryEntry.vb - one row per successful
    ' PLCService.ReadAllTags() read (Sprint 22.2).
    Private Sub CreateTagReadHistoryTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS TagReadHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                PlcId TEXT NOT NULL,
                PlcName TEXT,
                TagName TEXT NOT NULL,
                Address TEXT,
                DataType TEXT NOT NULL,
                Value TEXT,
                Quality TEXT NOT NULL,
                ReadDurationMs INTEGER
            );")

    End Sub

    ' Columns mirror Models\TagWriteHistoryEntry.vb - one row per successful
    ' PLCService.WriteTag() write (Sprint 22.3).
    Private Sub CreateTagWriteHistoryTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS TagWriteHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                PlcId TEXT NOT NULL,
                PlcName TEXT,
                TagName TEXT NOT NULL,
                Address TEXT,
                DataType TEXT NOT NULL,
                PreviousValue TEXT,
                NewValue TEXT,
                WriteDurationMs INTEGER,
                Success INTEGER NOT NULL
            );")

    End Sub

    ' Generic key/value store (Sprint 23.2) - ApplicationSettingsRepository
    ' is the only class that reads/writes this table. One row per setting
    ' key, so Polling/Communication/Logging/Database/Theme settings (this
    ' sprint and every later one) all share this single table rather than
    ' each getting a dedicated one.
    Private Sub CreateApplicationSettingsTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS ApplicationSettings (
                Key TEXT PRIMARY KEY,
                Value TEXT
            );")

    End Sub

    ' Tag Manager TIA Integration Task: columns mirror Models\Tag.vb.
    ' "Group" is quoted since GROUP is a SQL keyword. One row per Tag,
    ' upserted by Id (TagRepository's own primary key) rather than
    ' append-only like the history tables above - the same table backs
    ' every existing TagRepository caller (Tag Manager, Watch Table, Trend,
    ' PLC Monitor, ...) unchanged, and both the CSV and TIA import paths
    ' write through it via the exact same TagRepository.Add/Update calls
    ' they already made when the repository was in-memory only.
    Private Sub CreateTagsTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS Tags (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Address TEXT,
                DataType TEXT,
                ""Group"" TEXT,
                Description TEXT,
                Enabled INTEGER NOT NULL,
                PLCId TEXT,
                PLCName TEXT
            );")

    End Sub

    ' Columns mirror Models\AlarmRule.vb. One row per rule, upserted by Id
    ' (same shape as the Tags table above) - AlarmRuleRepository owns every
    ' read/write against this table.
    Private Sub CreateAlarmRulesTable(connection As SqliteConnection)

        ExecuteDdl(connection,
            "CREATE TABLE IF NOT EXISTS AlarmRules (
                Id TEXT PRIMARY KEY,
                TagId TEXT NOT NULL,
                TagName TEXT NOT NULL,
                ""Group"" TEXT,
                PLCId TEXT,
                PLCName TEXT,
                DataType TEXT,
                Operator TEXT NOT NULL,
                ThresholdValue TEXT,
                Severity TEXT NOT NULL,
                Message TEXT,
                Enabled INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL
            );")

    End Sub

    Private Sub ExecuteDdl(connection As SqliteConnection, commandText As String)

        Using command As SqliteCommand = connection.CreateCommand()
            command.CommandText = commandText
            command.ExecuteNonQuery()
        End Using

    End Sub

End Class
