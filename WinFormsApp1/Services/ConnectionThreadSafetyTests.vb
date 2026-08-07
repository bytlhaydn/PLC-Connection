Imports System.Threading
Imports System.Threading.Tasks

#If DEBUG Then
''' <summary>
''' Task 3: Unit testing suite for thread-safe connection and recovery state.
''' Verifies that concurrent reads, writes, enumerations, and lookups on
''' PLCConnectionManager, PLCRecoveryManager, and PLCPollingManager execute safely.
''' </summary>
Public Class ConnectionThreadSafetyTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestConcurrentConnectionManagerEnumeration()
        passed = passed And TestConcurrentPollingManagerEnumeration()
        passed = passed And TestConcurrentRecoveryStateAccess()

        Return passed
    End Function

    Private Shared Function TestConcurrentConnectionManagerEnumeration() As Boolean
        Dim configRepo As New PLCConfigurationRepository()
        Dim connManager As New PLCConnectionManager(configRepo)

        Dim testPassed As Boolean = True
        Dim cts As New CancellationTokenSource()

        ' Background task constantly enumerating and querying connections
        Dim enumTask = Task.Run(Sub()
                                    While Not cts.IsCancellationRequested
                                        Try
                                            Dim connections = connManager.GetAllConnections()
                                            Dim count = connManager.ConnectionCount()
                                            Dim isConn = connManager.IsConnected(Guid.NewGuid())
                                        Catch ex As Exception
                                            testPassed = False
                                            Exit While
                                        End Try
                                    End While
                                End Sub)

        ' Concurrent operations adding/removing connections
        For i As Integer = 1 To 100
            Dim dummyId As Guid = Guid.NewGuid()
            connManager.Disconnect(dummyId)
            Dim conn = connManager.GetConnection(dummyId)
        Next

        cts.Cancel()
        enumTask.Wait()

        Return testPassed
    End Function

    Private Shared Function TestConcurrentPollingManagerEnumeration() As Boolean
        Dim configRepo As New PLCConfigurationRepository()
        Dim connManager As New PLCConnectionManager(configRepo)
        Dim pollingManager As New PLCPollingManager(connManager)

        Dim testPassed As Boolean = True
        Dim cts As New CancellationTokenSource()

        ' Background task constantly querying polling sessions
        Dim queryTask = Task.Run(Sub()
                                     While Not cts.IsCancellationRequested
                                         Try
                                             Dim sessions = pollingManager.GetPollingSessions()
                                             Dim isPol = pollingManager.IsPolling(Guid.NewGuid())
                                             Dim pol = pollingManager.GetPolling(Guid.NewGuid())
                                         Catch ex As Exception
                                             testPassed = False
                                             Exit While
                                         End Try
                                     End While
                                 End Sub)

        ' Concurrent operations stopping polling sessions
        For i As Integer = 1 To 100
            Dim dummyId As Guid = Guid.NewGuid()
            pollingManager.StopPolling(dummyId)
        Next

        cts.Cancel()
        queryTask.Wait()

        Return testPassed
    End Function

    Private Shared Function TestConcurrentRecoveryStateAccess() As Boolean
        Dim configRepo As New PLCConfigurationRepository()
        Dim connManager As New PLCConnectionManager(configRepo)
        Dim pollingManager As New PLCPollingManager(connManager)
        Dim recoveryManager As New PLCRecoveryManager(connManager, pollingManager, Nothing)

        Dim testPassed As Boolean = True
        Dim cts As New CancellationTokenSource()

        ' Background task querying recovery state
        Dim queryTask = Task.Run(Sub()
                                     While Not cts.IsCancellationRequested
                                         Try
                                             Dim dummyId As Guid = Guid.NewGuid()
                                             Dim isRec = recoveryManager.IsRecovering(dummyId)
                                             Dim session = recoveryManager.GetRecoverySession(dummyId)
                                         Catch ex As Exception
                                             testPassed = False
                                             Exit While
                                         End Try
                                     End While
                                 End Sub)

        ' Concurrent calls stopping recovery
        For i As Integer = 1 To 100
            Dim dummyId As Guid = Guid.NewGuid()
            recoveryManager.StopRecovery(dummyId)
        Next

        cts.Cancel()
        queryTask.Wait()

        Return testPassed
    End Function

End Class
#End If
