Imports System

''' <summary>
''' Sprint 26.2: DTO holding calculated system performance, CPU, memory, thread, and uptime statistics.
''' </summary>
Public Class RuntimeReportStatistics

    Public Property SampleCount As Integer
    Public Property FirstSampleTime As DateTime?
    Public Property LastSampleTime As DateTime?
    Public Property UptimeDuration As TimeSpan?

    ' CPU Usage Statistics (%)
    Public Property AverageCpuUsage As Double
    Public Property MaxCpuUsage As Double
    Public Property MinCpuUsage As Double

    ' Memory Usage Statistics (MB)
    Public Property AverageMemoryMB As Double
    Public Property MaxMemoryMB As Double
    Public Property MinMemoryMB As Double

    ' Working Set Statistics (MB)
    Public Property AverageWorkingSetMB As Double
    Public Property MaxWorkingSetMB As Double
    Public Property MinWorkingSetMB As Double

    ' Thread Count Statistics
    Public Property AverageThreadCount As Double
    Public Property MaxThreadCount As Double
    Public Property MinThreadCount As Double

    ' Active Alarms Statistics
    Public Property AverageActiveAlarms As Double
    Public Property MaxActiveAlarms As Double
    Public Property MinActiveAlarms As Double

    ' Connected PLCs Statistics
    Public Property AverageConnectedPLCs As Double
    Public Property MaxConnectedPLCs As Double

End Class
