Imports System.Windows.Forms.DataVisualization.Charting

' Sprint 19.2: pure visualization of AlarmHistoryStatisticsService's own
' snapshot - this class never calculates a single statistic itself. It only
' renders whatever AlarmHistoryStatistics the service publishes, both once
' at construction and every time StatisticsUpdated fires afterward -
' "Statistics remain live," no Refresh button, no Timer, no polling
' anywhere in this file.
Public Class AlarmStatisticsControl

    Private ReadOnly _statisticsService As AlarmHistoryStatisticsService

    ' Professional/color polish pass: KPI tiles built in pnlKpiBar (see
    ' BuildKpiBar), same data-driven approach every other redesigned page's
    ' KPI row this session already uses. Purely a display-layer change - the
    ' ten metrics themselves still come straight from whatever
    ' AlarmHistoryStatisticsService publishes.
    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(statisticsService As AlarmHistoryStatisticsService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        _statisticsService = statisticsService

        InitializeCharts()
        BuildKpiBar()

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

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 2
        }

        For i As Integer = 0 To 4
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        AddKpiTile(table, 0, 0, "Total", "AlmStatTotal", "Total Alarms", Color.Black, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, 0, "Active", "AlmStatActive", "Active", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 2, 0, "Cleared", "AlmStatCleared", "Cleared", Color.SeaGreen, Color.FromArgb(240, 250, 241))
        AddKpiTile(table, 3, 0, "Acknowledged", "AlmStatAcknowledged", "Acknowledged", Color.RoyalBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 4, 0, "Critical", "AlmStatCritical", "Critical", Color.DarkRed, Color.FromArgb(255, 235, 235))

        AddKpiTile(table, 0, 1, "Warning", "AlmStatWarning", "Warning", Color.DarkOrange, Color.FromArgb(255, 247, 235))
        AddKpiTile(table, 1, 1, "Information", "AlmStatInformation", "Information", Color.DimGray, Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 2, 1, "AvgDuration", "AlmStatAvgDuration", "Average Duration", Color.FromArgb(106, 27, 154), Color.FromArgb(248, 240, 255), 13.0F)
        AddKpiTile(table, 3, 1, "LongestDuration", "AlmStatLongestDuration", "Longest Duration", Color.Teal, Color.FromArgb(235, 250, 250), 13.0F)
        AddKpiTile(table, 4, 1, "MostFrequent", "AlmStatMostFrequent", "Most Frequent Alarm", Color.FromArgb(180, 140, 0), Color.FromArgb(255, 250, 235), 11.0F)

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, row As Integer, kpiKey As String, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color, Optional valueFontSize As Single = 16.0F)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 4, 6, 4)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", valueFontSize, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoEllipsis = True
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 20,
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, row)
        _kpiValues(kpiKey) = valueLbl

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then

            If lbl.Text <> text Then
                lbl.Text = text
            End If

        End If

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

            SetKpiValue("Total", stats.TotalAlarms.ToString())
            SetKpiValue("Active", stats.ActiveAlarms.ToString())
            SetKpiValue("Cleared", stats.ClearedAlarms.ToString())
            SetKpiValue("Acknowledged", stats.AcknowledgedAlarms.ToString())
            SetKpiValue("Critical", stats.CriticalAlarms.ToString())
            SetKpiValue("Warning", stats.WarningAlarms.ToString())
            SetKpiValue("Information", stats.InformationAlarms.ToString())

            SetKpiValue("AvgDuration",
                If(stats.AverageAlarmDuration.HasValue, stats.AverageAlarmDuration.Value.ToString("hh\:mm\:ss"), "N/A"))

            SetKpiValue("LongestDuration",
                If(stats.LongestAlarmDuration.HasValue, stats.LongestAlarmDuration.Value.ToString("hh\:mm\:ss"), "N/A"))

            SetKpiValue("MostFrequent",
                If(stats.MostFrequentAlarm IsNot Nothing AndAlso stats.MostFrequentAlarm.OccurrenceCount > 0,
                   $"{stats.MostFrequentAlarm.AlarmName} ({stats.MostFrequentAlarm.OccurrenceCount})",
                   "N/A"))

            UpdateSeverityPieChart(stats)
            UpdateAlarmFrequencyChart()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Statistics render failed: {ex.Message}", "AlarmStatisticsControl")

        End Try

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
