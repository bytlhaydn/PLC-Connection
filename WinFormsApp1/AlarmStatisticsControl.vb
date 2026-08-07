Imports System.Windows.Forms.DataVisualization.Charting

' Sprint 19.2: pure visualization of AlarmHistoryStatisticsService's own
' snapshot - this class never calculates a single statistic itself. It only
' renders whatever AlarmHistoryStatistics the service publishes, both once
' at construction and every time StatisticsUpdated fires afterward -
' "Statistics remain live," no Refresh button, no Timer, no polling
' anywhere in this file.
Public Class AlarmStatisticsControl

    Private ReadOnly _statisticsService As AlarmHistoryStatisticsService

    Public Sub New(statisticsService As AlarmHistoryStatisticsService)

        InitializeComponent()

        _statisticsService = statisticsService

        InitializeCharts()

        RenderStatistics(_statisticsService.GetStatistics())

        AddHandler _statisticsService.StatisticsUpdated, AddressOf StatisticsService_StatisticsUpdated
        AddHandler Me.VisibleChanged, AddressOf AlarmStatisticsControl_VisibleChanged

    End Sub

    Private Sub AlarmStatisticsControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            LoggingService.Instance.LogInfo("Alarm Statistics opened.", "AlarmStatisticsControl")
        End If

    End Sub

    ' Configures both Chart controls' one Series each, exactly once - every
    ' later update only ever clears and repopulates Points, never adds a
    ' second Series or reconfigures the Chart/ChartArea/Legend again.
    Private Sub InitializeCharts()

        Try

            chtSeverityPie.Series.Clear()

            Dim pieSeries As New Series("Severity") With {
                .ChartType = SeriesChartType.Pie
            }

            chtSeverityPie.Series.Add(pieSeries)

            chtAlarmFrequency.Series.Clear()

            Dim barSeries As New Series("Occurrences") With {
                .ChartType = SeriesChartType.Bar,
                .Color = Color.SteelBlue
            }

            chtAlarmFrequency.Series.Add(barSeries)
            chtAlarmFrequency.ChartAreas(0).AxisX.Interval = 1

        Catch ex As Exception

            LoggingService.Instance.LogError($"Chart initialization failed: {ex.Message}", "AlarmStatisticsControl")

        End Try

    End Sub

    ' PollingService's Timer (and therefore every event this control reacts
    ' to - Alarm Raised/Cleared/Acknowledged/History Cleared) already runs
    ' on the UI thread elsewhere in this app, but this guard is kept anyway,
    ' matching every other *Control class's own defensive pattern.
    Private Sub StatisticsService_StatisticsUpdated(stats As AlarmHistoryStatistics)

        If InvokeRequired Then
            Invoke(Sub() StatisticsService_StatisticsUpdated(stats))
            Return
        End If

        RenderStatistics(stats)

    End Sub

    Private Sub RenderStatistics(stats As AlarmHistoryStatistics)

        Try

            SetLabelIfChanged(lblTotalValue, stats.TotalAlarms.ToString())
            SetLabelIfChanged(lblActiveValue, stats.ActiveAlarms.ToString())
            SetLabelIfChanged(lblClearedValue, stats.ClearedAlarms.ToString())
            SetLabelIfChanged(lblAcknowledgedValue, stats.AcknowledgedAlarms.ToString())
            SetLabelIfChanged(lblCriticalValue, stats.CriticalAlarms.ToString())
            SetLabelIfChanged(lblWarningValue, stats.WarningAlarms.ToString())
            SetLabelIfChanged(lblInformationValue, stats.InformationAlarms.ToString())

            SetLabelIfChanged(lblAvgDurationValue,
                If(stats.AverageAlarmDuration.HasValue, stats.AverageAlarmDuration.Value.ToString("hh\:mm\:ss"), "N/A"))

            SetLabelIfChanged(lblLongestDurationValue,
                If(stats.LongestAlarmDuration.HasValue, stats.LongestAlarmDuration.Value.ToString("hh\:mm\:ss"), "N/A"))

            SetLabelIfChanged(lblMostFrequentValue,
                If(stats.MostFrequentAlarm IsNot Nothing AndAlso stats.MostFrequentAlarm.OccurrenceCount > 0,
                   $"{stats.MostFrequentAlarm.AlarmName} ({stats.MostFrequentAlarm.OccurrenceCount})",
                   "N/A"))

            UpdateSeverityPieChart(stats)
            UpdateAlarmFrequencyChart()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics render failed: {ex.Message}", "AlarmStatisticsControl")

        End Try

    End Sub

    ' Avoids an unnecessary redraw when a card's text hasn't actually
    ' changed - the same technique DashboardControl already established for
    ' its own live-updating cards.
    Private Sub SetLabelIfChanged(lbl As Label, newText As String)

        If lbl.Text <> newText Then
            lbl.Text = newText
        End If

    End Sub

    ' Three Points, one per severity - cleared and rebuilt each update
    ' rather than trying to mutate individual Points in place, since there
    ' are only ever exactly three.
    Private Sub UpdateSeverityPieChart(stats As AlarmHistoryStatistics)

        Try

            Dim series As Series = chtSeverityPie.Series(0)
            series.Points.Clear()

            Dim criticalIndex As Integer = series.Points.AddXY("Critical", stats.CriticalAlarms)
            series.Points(criticalIndex).Color = Color.Firebrick

            Dim warningIndex As Integer = series.Points.AddXY("Warning", stats.WarningAlarms)
            series.Points(warningIndex).Color = Color.DarkOrange

            Dim infoIndex As Integer = series.Points.AddXY("Information", stats.InformationAlarms)
            series.Points(infoIndex).Color = Color.DimGray

        Catch ex As Exception

            LoggingService.Instance.LogError($"Severity chart update failed: {ex.Message}", "AlarmStatisticsControl")

        End Try

    End Sub

    ' Top 10 alarm names by occurrence count - "No Alarm History" resolves
    ' to an empty breakdown, which simply renders as an empty chart rather
    ' than an error.
    Private Sub UpdateAlarmFrequencyChart()

        Try

            Dim series As Series = chtAlarmFrequency.Series(0)
            series.Points.Clear()

            Dim breakdown As IReadOnlyList(Of AlarmFrequencyInfo) = _statisticsService.GetAlarmFrequencyBreakdown()

            Dim shown As Integer = 0

            For Each frequency As AlarmFrequencyInfo In breakdown

                If shown >= 10 Then
                    Exit For
                End If

                series.Points.AddXY(frequency.AlarmName, frequency.OccurrenceCount)
                shown += 1

            Next

        Catch ex As Exception

            LoggingService.Instance.LogError($"Alarm frequency chart update failed: {ex.Message}", "AlarmStatisticsControl")

        End Try

    End Sub

End Class
