Imports System.Threading
Imports Microsoft.Data.Sqlite

' Sprint 21.1: the only class in the application allowed to touch SQL -
' UI/Forms and every other service go through this. Owns the connection
' factory and schema initializer, and exposes two entry points for future
' repositories (none exist yet; this sprint is infrastructure only):
' CreateConnection() for a single short-lived operation, and
' ExecuteInTransaction() for an atomic multi-statement write serialized
' against every other writer via _writeLock, preparing for the concurrent
' background polling/writes later sprints will add.
Public Class DatabaseManager

    Private ReadOnly _initLock As New Object()
    Private _initialized As Boolean = False

    Private ReadOnly _writeLock As New SemaphoreSlim(1, 1)
    Private ReadOnly _connectionFactory As SQLiteConnectionFactory
    Private ReadOnly _initializer As DatabaseInitializer

    Public ReadOnly Property DatabasePath As String
        Get
            Return _connectionFactory.DatabasePath
        End Get
    End Property

    Public Sub New(Optional databasePath As String = Nothing)

        _connectionFactory = New SQLiteConnectionFactory(databasePath)
        _initializer = New DatabaseInitializer(_connectionFactory)

    End Sub

    ' Safe to call more than once - only the first call ever touches the
    ' database, satisfying "initialization must happen only once" even if a
    ' future code path calls this again by accident.
    Public Sub Initialize()

        SyncLock _initLock

            If _initialized Then
                Return
            End If

            Try

                _initializer.EnsureDatabaseAndTables()
                _initialized = True

                LoggingService.Instance.LogInfo(
                    $"Database initialized: {DatabasePath}", "DatabaseManager")

            Catch ex As Exception

                ' Locked file, bad path, missing permissions, a corrupted
                ' database - none of it may crash the app. PLC polling,
                ' alarms, and the rest of the UI must keep running with no
                ' persistence rather than fail application startup.
                LoggingService.Instance.LogException(ex, "DatabaseManager")

            End Try

        End SyncLock

    End Sub

    Public Function CreateConnection() As SqliteConnection

        Return _connectionFactory.CreateConnection()

    End Function

    Public Function ExecuteInTransaction(action As Action(Of SqliteConnection, SqliteTransaction)) As Boolean

        _writeLock.Wait()

        Try

            Using connection As SqliteConnection = _connectionFactory.CreateConnection()
                Using transaction As SqliteTransaction = connection.BeginTransaction()

                    Try

                        action(connection, transaction)
                        transaction.Commit()
                        Return True

                    Catch ex As Exception

                        transaction.Rollback()
                        LoggingService.Instance.LogException(ex, "DatabaseManager")
                        Return False

                    End Try

                End Using
            End Using

        Finally

            _writeLock.Release()

        End Try

    End Function

End Class
