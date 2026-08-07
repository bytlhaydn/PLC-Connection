Imports System.Diagnostics

' Sprint 15.4: aggregates alarm activity from two existing sources into
' one AlarmStatistics snapshot. Owns no counters of its own and never
' raises, clears, or acknowledges an alarm - PLCService.ActiveAlarmCount
' (itself just AlarmService.ActiveAlarmCount) supplies the live active
' count, and AlarmControl supplies the historical totals/priority
' breakdown/most-recent-alarm it already tracks incrementally as alarms
' are raised/cleared (AlarmService itself only ever holds currently
' active alarms, so it has no history to read from directly).
Public Class AlarmStatisticsService

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _alarmControl As AlarmControl

    Public Sub New(plcService As PLCService, alarmControl As AlarmControl)

        _plcService = plcService
        _alarmControl = alarmControl

    End Sub

    Public Function BuildStatistics() As AlarmStatistics

        Dim stats As New AlarmStatistics()

        Try

            stats.ActiveAlarms = If(_plcService IsNot Nothing, _plcService.ActiveAlarmCount, 0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed - active alarm count unavailable: {ex.Message}", "AlarmStatisticsService")

        End Try

        Try

            If _alarmControl Is Nothing Then

                LoggingService.Instance.LogError(
                    "Statistics build failed - alarm history unavailable (no AlarmControl).", "AlarmStatisticsService")

            Else

                stats.TotalAlarms = _alarmControl.TotalAlarmCount
                stats.ClearedAlarms = _alarmControl.ClearedAlarmCount
                stats.HighPriorityAlarms = _alarmControl.HighPriorityAlarmCount
                stats.MediumPriorityAlarms = _alarmControl.MediumPriorityAlarmCount
                stats.LowPriorityAlarms = _alarmControl.LowPriorityAlarmCount
                stats.LastAlarmTime = _alarmControl.LastAlarmTime
                stats.MostRecentAlarm = _alarmControl.MostRecentAlarm

            End If

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed: {ex.Message}", "AlarmStatisticsService")

        End Try

        ' No acknowledgment workflow exists anywhere in the alarm system -
        ' always 0 rather than fabricating a count. Do NOT create another
        ' alarm system just to populate this field.
        stats.AcknowledgedAlarms = 0

        Try

            ' Reuses the process's own start time - the same technique
            ' DashboardService already uses for Application Uptime - rather
            ' than introducing a new timer just to measure runtime.
            Dim runtimeHours As Double = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalHours

            stats.AlarmRate =
                If(stats.TotalAlarms > 0 AndAlso runtimeHours > 0,
                   Math.Round(stats.TotalAlarms / runtimeHours, 2),
                   0.0)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics build failed - alarm rate unavailable: {ex.Message}", "AlarmStatisticsService")

        End Try

        LoggingService.Instance.LogInfo("Alarm statistics refreshed.", "AlarmStatisticsService")

        Return stats

    End Function

    ' Clears only AlarmControl's statistical counters - never clears an
    ' active alarm and never acknowledges one.
    Public Sub ResetStatistics()

        Try

            If _alarmControl Is Nothing Then
                Return
            End If

            _alarmControl.ResetAlarmStatistics()

            LoggingService.Instance.LogInfo("Alarm statistics reset.", "AlarmStatisticsService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm statistics reset failed: {ex.Message}", "AlarmStatisticsService")

        End Try

    End Sub

End Class
