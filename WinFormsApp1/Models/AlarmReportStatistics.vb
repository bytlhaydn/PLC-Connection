Imports System.Collections.Generic

''' <summary>
''' Sprint 26.1: DTO holding calculated alarm analytics and metrics.
''' </summary>
Public Class AlarmReportStatistics

    Public Property TotalAlarms As Integer
    Public Property ActiveAlarms As Integer
    Public Property ClearedAlarms As Integer

    ' Severity Distribution
    Public Property InfoCount As Integer
    Public Property WarningCount As Integer
    Public Property ErrorCount As Integer

    ' Duration Statistics (Minutes)
    Public Property AverageDurationMinutes As Double
    Public Property MaxDurationMinutes As Double
    Public Property MinDurationMinutes As Double

    ' Top Alarm Sources (Tag/Device -> Count)
    Public Property TopSources As New List(Of KeyValuePair(Of String, Integer))()

End Class
