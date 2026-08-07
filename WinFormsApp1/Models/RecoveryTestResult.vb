Imports System
Imports System.Collections.Generic

''' <summary>
''' Individual recovery scenario event captured during recovery testing.
''' </summary>
Public Class RecoveryTestEvent

    Public Property EventId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property ScenarioName As String
    Public Property PlcName As String

    Public Property IsSuccess As Boolean
    Public Property DurationMs As Long
    Public Property Message As String

End Class

''' <summary>
''' Detailed recovery test metrics and assessment for a specific PLC connection.
''' </summary>
Public Class PlcRecoveryItem

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IsConnected As Boolean

    ' Scenario Recovery Statuses
    Public Property DisconnectionRecoverySuccess As Boolean = True
    Public Property TimeoutRecoverySuccess As Boolean = True
    Public Property RetryPolicySuccess As Boolean = True
    Public Property WatchdogRecoverySuccess As Boolean = True
    Public Property ExceptionRecoverySuccess As Boolean = True

    Public Property AvgRecoveryDurationMs As Double

    ' Assessment
    Public Property PlcRecoveryScore As Double = 100.0
    Public Property PlcRecoveryStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 30.4: Summary DTO representing overall system-wide recovery testing results.
''' </summary>
Public Class RecoveryTestResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalScenarios As Integer
    Public Property SuccessfulScenarios As Integer
    Public Property FailedScenarios As Integer

    Public Property OverallRecoverySuccessRate As Double
    Public Property AverageRecoveryDurationMs As Double

    Public Property OverallRecoveryScore As Double = 100.0
    Public Property OverallRecoveryStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcItems As New List(Of PlcRecoveryItem)()
    Public Property Events As New List(Of RecoveryTestEvent)()

    ''' <summary>
    ''' Maps numerical Recovery Score (0-100) to standard status string.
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
