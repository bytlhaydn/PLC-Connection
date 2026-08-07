Imports System
Imports System.Collections.Generic

''' <summary>
''' Detailed information for a single captured unhandled exception entry.
''' </summary>
Public Class CapturedExceptionEntry

    Public Property EntryId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property ExceptionType As String
    Public Property Category As String ' "Communication", "Database", "UI", "IO", "System", "Unhandled"
    Public Property Severity As String ' "Critical", "High", "Medium", "Low"
    Public Property Source As String ' "UIThread", "AppDomain", "TaskScheduler", "Manual"

    Public Property Message As String
    Public Property StackTrace As String
    Public Property WasHandled As Boolean = True
    Public Property RecoveryAction As String

End Class

''' <summary>
''' Sprint 29.3: Summary DTO representing system-wide global exception handling status and statistics.
''' </summary>
Public Class ExceptionHandlingResult

    Public Property SessionId As Guid = Guid.NewGuid()
    Public Property Timestamp As DateTime = DateTime.Now

    Public Property TotalCapturedExceptions As Integer
    Public Property CriticalCount As Integer
    Public Property HighCount As Integer
    Public Property MediumCount As Integer
    Public Property LowCount As Integer

    Public Property OverallExceptionHealthScore As Double = 100.0
    Public Property OverallExceptionHealthStatus As String = "Excellent"
    Public Property SummaryText As String

    Public Property IsHandlerActive As Boolean

    Public Property ExceptionHistory As New List(Of CapturedExceptionEntry)()

    ''' <summary>
    ''' Maps numerical Exception Health Score (0-100) to standard status string.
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
