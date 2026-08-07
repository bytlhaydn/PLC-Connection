Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed communication health metrics and score for a specific PLC connection.
''' </summary>
Public Class PlcCommunicationHealthItem

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String
    Public Property IsConnected As Boolean
    Public Property ConnectedSince As DateTime?

    ' Connection Event Counters
    Public Property TotalEvents As Integer
    Public Property ConnectSuccesses As Integer
    Public Property ConnectFailures As Integer
    Public Property Disconnects As Integer
    Public Property ReconnectSuccesses As Integer
    Public Property ReconnectFailures As Integer
    Public Property Timeouts As Integer

    Public Property ConnectionSuccessRate As Double = 100.0

    ' Read Operation Counters
    Public Property TotalReads As Integer
    Public Property GoodReads As Integer
    Public Property BadReads As Integer
    Public Property AverageReadDurationMs As Double

    ' Write Operation Counters
    Public Property TotalWrites As Integer
    Public Property SuccessfulWrites As Integer
    Public Property FailedWrites As Integer
    Public Property AverageWriteDurationMs As Double

    ' Latency Metrics
    Public Property AverageLatencyMs As Double
    Public Property MinLatencyMs As Double
    Public Property MaxLatencyMs As Double

    ' Health Assessment
    Public Property HealthScore As Double = 100.0
    Public Property HealthStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 28.1: Overall summary DTO representing system-wide communication diagnostics results.
''' </summary>
Public Class CommunicationDiagnosticsResult

    Public Property DiagnosticsId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property StartDate As DateTime
    Public Property EndDate As DateTime

    Public Property TotalPlcsAnalyzed As Integer
    Public Property ConnectedPlcsCount As Integer
    Public Property DisconnectedPlcsCount As Integer

    Public Property OverallConnectionSuccessRate As Double = 100.0
    Public Property OverallAverageLatencyMs As Double
    Public Property OverallMinLatencyMs As Double
    Public Property OverallMaxLatencyMs As Double

    Public Property TotalReadOperations As Integer
    Public Property TotalWriteOperations As Integer
    Public Property TotalTimeouts As Integer
    Public Property TotalDisconnects As Integer
    Public Property TotalErrorEvents As Integer

    Public Property OverallHealthScore As Double = 100.0
    Public Property OverallHealthStatus As String = "Excellent"

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcHealthItems As New List(Of PlcCommunicationHealthItem)()

    ''' <summary>
    ''' Maps numerical Health Score (0-100) to standard status string.
    ''' </summary>
    Public Shared Function MapScoreToStatus(score As Double) As String
        If score >= 90.0 Then
            Return "Excellent"
        ElseIf score >= 75.0 Then
            Return "Good"
        ElseIf score >= 50.0 Then
            Return "Warning"
        Else
            Return "Critical"
        End If
    End Function

End Class
