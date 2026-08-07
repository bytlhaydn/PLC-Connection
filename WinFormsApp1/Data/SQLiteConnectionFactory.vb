Imports System.IO
Imports Microsoft.Data.Sqlite

' Sprint 21.1: the only place a SQLite connection string is ever built.
' DatabasePath defaults to a Data\ folder next to the executable (same
' base-path convention LoggingService already uses for its own Logs\
' folder), but can be overridden by whoever constructs this - that is the
' "configurable, no hardcoded absolute path" requirement, satisfied via
' constructor injection rather than a new settings file nothing else in
' this sprint needs.
Public Class SQLiteConnectionFactory

    Public ReadOnly Property DatabasePath As String

    Public Sub New(Optional databasePath As String = Nothing)

        ' VB is case-insensitive, so this parameter and the DatabasePath
        ' property share one identifier - Me. is required here, otherwise
        ' the assignment below silently binds to the parameter instead of
        ' the property, leaving DatabasePath permanently empty.
        Me.DatabasePath = If(
            databasePath,
            Path.Combine(Application.StartupPath, "Data", "plc_monitor.db"))

    End Sub

    ' Opens a brand-new connection every call - "open connections only when
    ' required," dispose is the caller's job (Using). SqliteOpenMode.
    ' ReadWriteCreate is what actually satisfies "create the database
    ' automatically if it does not exist": the provider creates an empty
    ' file the first time a connection to a missing path is opened.
    Public Function CreateConnection() As SqliteConnection

        Dim folder As String = Path.GetDirectoryName(DatabasePath)

        If Not String.IsNullOrEmpty(folder) AndAlso Not Directory.Exists(folder) Then
            Directory.CreateDirectory(folder)
        End If

        Dim builder As New SqliteConnectionStringBuilder With {
            .DataSource = DatabasePath,
            .Mode = SqliteOpenMode.ReadWriteCreate
        }

        Dim connection As New SqliteConnection(builder.ConnectionString)
        connection.Open()

        ' Foreign keys are off by default per-connection in SQLite, and
        ' WAL lets future concurrent readers (e.g. a report screen) run
        ' while a background writer (e.g. alarm/log persistence, added in
        ' a later sprint) holds the write lock - both requirements this
        ' sprint's spec calls out even though nothing writes yet.
        Using pragmaCommand As SqliteCommand = connection.CreateCommand()
            pragmaCommand.CommandText = "PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL;"
            pragmaCommand.ExecuteNonQuery()
        End Using

        Return connection

    End Function

End Class
