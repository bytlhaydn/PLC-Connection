Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed diagnostic results and score for a specific PLC connection and configuration.
''' </summary>
Public Class PlcDiagnosticItem

    Public Property PlcId As Guid
    Public Property PlcName As String
    Public Property IpAddress As String

    Public Property IsConnected As Boolean
    Public Property ConfigIsValid As Boolean
    Public Property ConfigError As String

    Public Property ReadCapabilityPass As Boolean
    Public Property WriteCapabilityPass As Boolean
    Public Property PingLatencyMs As Double

    Public Property DiagnosticScore As Double = 100.0
    Public Property DiagnosticStatus As String = "Excellent"

End Class

''' <summary>
''' Sprint 28.4: Overall summary DTO representing system-wide diagnostic tools verification results.
''' </summary>
Public Class DiagnosticToolResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalPlcsChecked As Integer
    Public Property ConnectedPlcsCount As Integer
    Public Property ValidConfigsCount As Integer

    Public Property ReadCapabilityPassCount As Integer
    Public Property WriteCapabilityPassCount As Integer

    Public Property RepositoryConsistencyPass As Boolean = True
    Public Property ServiceHealthPass As Boolean = True

    Public Property OverallAverageLatencyMs As Double

    Public Property OverallDiagnosticScore As Double = 100.0
    Public Property OverallDiagnosticStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsCancelled As Boolean
    Public Property ErrorMessage As String

    Public Property PlcItems As New List(Of PlcDiagnosticItem)()

    ''' <summary>
    ''' Maps numerical Diagnostic Score (0-100) to standard status string.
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
