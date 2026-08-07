' Sprint 15.5: aggregates connection activity across every configured PLC
' into one ConnectionAnalytics snapshot. Owns no state of its own, never
' connects/disconnects a PLC, never starts/stops recovery or polling.
' Every number is read from PLCConfigurationRepository (the full PLC
' list), PLCConnectionManager (which PLCs are actually connected right
' now, and each one's PLCConnection.ConnectedSince), PLCRecoveryManager
' (which PLCs are currently recovering), and each connected PLC's own
' dedicated PLCService instance - the exact Sprint 10.4 counters
' (TotalConnectionAttempts/SuccessfulConnectionCount/FailedConnectionCount)
' it already increments on every Connect() call. No new counter is
' introduced anywhere by this service.
Public Class ConnectionAnalyticsService

    Private ReadOnly _configurationRepository As PLCConfigurationRepository
    Private ReadOnly _connectionManager As PLCConnectionManager
    Private ReadOnly _recoveryManager As PLCRecoveryManager

    Public Sub New(configurationRepository As PLCConfigurationRepository,
                   connectionManager As PLCConnectionManager,
                   recoveryManager As PLCRecoveryManager)

        _configurationRepository = configurationRepository
        _connectionManager = connectionManager
        _recoveryManager = recoveryManager

    End Sub

    Public Function BuildAnalytics() As ConnectionAnalytics

        Dim analytics As New ConnectionAnalytics()

        If _configurationRepository Is Nothing OrElse _connectionManager Is Nothing Then

            LoggingService.Instance.LogError(
                "Connection analytics build failed - required manager missing.", "ConnectionAnalyticsService")

            Return analytics

        End If

        Try

            Dim configurations As IReadOnlyList(Of PLCConfiguration) = _configurationRepository.GetAll()

            analytics.TotalPLCs = configurations.Count

            Dim connectedCount As Integer = 0
            Dim recoveringCount As Integer = 0

            Dim totalAttempts As Integer = 0
            Dim totalSuccess As Integer = 0
            Dim totalFailed As Integer = 0

            Dim durations As New List(Of TimeSpan)

            ' Only PLCs that have attempted at least one connection are
            ' considered for reliability - "ignore PLCs that never
            ' attempted a connection."
            Dim reliability As New List(Of KeyValuePair(Of String, Double))

            For Each configuration As PLCConfiguration In configurations

                If _recoveryManager IsNot Nothing AndAlso _recoveryManager.IsRecovering(configuration.Id) Then
                    recoveringCount += 1
                End If

                Dim connection As PLCConnection = _connectionManager.GetConnection(configuration.Id)

                If connection Is Nothing OrElse Not connection.IsConnected Then
                    Continue For
                End If

                connectedCount += 1

                If connection.ConnectedSince.HasValue Then
                    durations.Add(DateTime.Now - connection.ConnectedSince.Value)
                End If

                If connection.PLCService IsNot Nothing Then

                    Dim attempts As Integer = connection.PLCService.TotalConnectionAttempts
                    Dim successes As Integer = connection.PLCService.SuccessfulConnectionCount
                    Dim failures As Integer = connection.PLCService.FailedConnectionCount

                    totalAttempts += attempts
                    totalSuccess += successes
                    totalFailed += failures

                    If attempts > 0 Then

                        Dim rate As Double = Math.Round((successes / CDbl(attempts)) * 100.0, 1)
                        reliability.Add(New KeyValuePair(Of String, Double)(configuration.Name, rate))

                    End If

                End If

            Next

            analytics.ConnectedPLCs = connectedCount
            analytics.DisconnectedPLCs = Math.Max(0, analytics.TotalPLCs - connectedCount)
            analytics.RecoveringPLCs = recoveringCount

            analytics.TotalConnectionAttempts = totalAttempts
            analytics.SuccessfulConnections = totalSuccess
            analytics.FailedConnections = totalFailed

            analytics.ConnectionSuccessRate =
                If(totalAttempts > 0, Math.Round((totalSuccess / CDbl(totalAttempts)) * 100.0, 1), 0.0)

            If durations.Count > 0 Then

                Dim totalTicks As Long = 0

                For Each duration As TimeSpan In durations
                    totalTicks += duration.Ticks
                Next

                analytics.TotalConnectedTime = New TimeSpan(totalTicks)
                analytics.AverageConnectionDuration = New TimeSpan(totalTicks \ durations.Count)

                Dim longest As TimeSpan = durations(0)

                For Each duration As TimeSpan In durations

                    If duration > longest Then
                        longest = duration
                    End If

                Next

                analytics.LongestConnectionDuration = longest

            End If

            If reliability.Count > 0 Then

                Dim best As KeyValuePair(Of String, Double) = reliability(0)
                Dim worst As KeyValuePair(Of String, Double) = reliability(0)

                For Each entry As KeyValuePair(Of String, Double) In reliability

                    If entry.Value > best.Value Then
                        best = entry
                    End If

                    If entry.Value < worst.Value Then
                        worst = entry
                    End If

                Next

                analytics.MostReliablePLC = $"{best.Key} ({best.Value}%)"
                analytics.LeastReliablePLC = $"{worst.Key} ({worst.Value}%)"

            End If

            LoggingService.Instance.LogInfo("Connection analytics refreshed.", "ConnectionAnalyticsService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Connection analytics build failed: {ex.Message}", "ConnectionAnalyticsService")

        End Try

        Return analytics

    End Function

End Class
