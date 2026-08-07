Imports System
Imports System.Collections.Generic

''' <summary>
''' Individual event recorded by the Communication Watchdog service.
''' </summary>
Public Class WatchdogEvent

    Public Property EventId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now
    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property EventType As String ' "HeartbeatOK", "TimeoutWarning", "Stalled", "Recovered"
    Public Property Message As String

End Class

''' <summary>
''' Detailed communication watchdog health status for a specific PLC connection.
''' </summary>
Public Class PlcWatchdogStatus

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String

    Public Property IsHealthy As Boolean = True
    Public Property LastCommunicationTime As DateTime?
    Public Property ElapsedMsSinceLastComm As Long

    Public Property MissedHeartbeatCount As Integer
    Public Property IsStalled As Boolean
    Public Property HasRecovered As Boolean

    Public Property HealthScore As Double = 100.0
    Public Property StatusText As String = "Healthy"

End Class

''' <summary>
''' Sprint 29.2: Summary DTO representing overall Communication Watchdog monitoring status and history.
''' </summary>
Public Class CommunicationWatchdogResult

    Public Property WatchdogId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalPlcsMonitored As Integer
    Public Property HealthyPlcsCount As Integer
    Public Property StalledPlcsCount As Integer
    Public Property DisconnectedPlcsCount As Integer

    Public Property TotalEventsLogged As Integer
    Public Property IsMonitoringActive As Boolean

    Public Property OverallWatchdogHealthScore As Double = 100.0
    Public Property OverallWatchdogStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcStatuses As New List(Of PlcWatchdogStatus)()
    Public Property EventsHistory As New List(Of WatchdogEvent)()

    ''' <summary>
    ''' Maps numerical Watchdog Health Score (0-100) to standard status string.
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
