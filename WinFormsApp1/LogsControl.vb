Public Class LogsControl

    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _settingsService As SettingsService

    Private _maxLogEntries As Integer = 1000

    ' Professional/color polish pass: running tallies surfaced by the KPI
    ' bar (see BuildKpiBar/UpdateKpiBar) - counts every entry ever logged
    ' this session, same "never decremented by trimming" convention
    ' AlarmControl's own counters already use, so the KPI bar still reflects
    ' total activity even after old rows scroll out of _maxLogEntries.
    Private _totalCount As Integer
    Private _infoCount As Integer
    Private _warningCount As Integer
    Private _errorCount As Integer
    Private _criticalCount As Integer

    Private ReadOnly _kpiValues As New Dictionary(Of String, Label)

    Public Sub New(loggingService As LoggingService, settingsService As SettingsService)

        InitializeComponent()

        _loggingService = loggingService
        _settingsService = settingsService

        InitializeGrid()
        BuildKpiBar()

        RefreshMaxEntriesFromSettings()

        AddHandler _loggingService.LogGenerated, AddressOf LoggingService_LogGenerated

        ' This page is Docked in/out of pnlContent rather than reconstructed
        ' per visit, so pick up a changed Maximum Log Entries setting each
        ' time the operator actually navigates back to it.
        AddHandler Me.VisibleChanged, AddressOf LogsControl_VisibleChanged

    End Sub

    Private Sub LogsControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then
            RefreshMaxEntriesFromSettings()
            TrimToMaxEntries()
        End If

    End Sub

    Private Sub RefreshMaxEntriesFromSettings()

        _maxLogEntries = Math.Max(1, _settingsService.Load().MaxLogEntries)

    End Sub

    Private Sub InitializeGrid()

        dgvLogs.AutoGenerateColumns = False

        ' Professional/color polish pass: same modern grid styling already
        ' applied to AlarmControl.dgvAlarms/PLCMonitorControl.dgvTags -
        ' header color/font, taller rows, softer selection/grid-line colors.
        ' No column or data-binding behavior changes.
        dgvLogs.EnableHeadersVisualStyles = False
        dgvLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvLogs.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvLogs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvLogs.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvLogs.ColumnHeadersHeight = 36
        dgvLogs.RowTemplate.Height = 30
        dgvLogs.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvLogs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvLogs.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvLogs.DefaultCellStyle.Padding = New Padding(6, 0, 4, 0)
        dgvLogs.GridColor = Color.FromArgb(232, 232, 232)

    End Sub

    Private Sub dgvLogs_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLogs.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvLogs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvLogs_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLogs.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvLogs.Rows.Count Then

            Dim rowTag As Object = dgvLogs.Rows(e.RowIndex).Tag

            If TypeOf rowTag Is LogLevel Then
                ApplyRowColor(dgvLogs.Rows(e.RowIndex), CType(rowTag, LogLevel))
            End If

        End If

    End Sub

    Private Sub LoggingService_LogGenerated(entry As LogEntry)

        If InvokeRequired Then
            Invoke(Sub() LoggingService_LogGenerated(entry))
            Return
        End If

        AddLogRow(entry)

    End Sub

    Private Sub AddLogRow(entry As LogEntry)

        dgvLogs.Rows.Insert(
            0,
            entry.Time.ToString("HH:mm:ss"),
            entry.Severity.ToString(),
            entry.Source,
            entry.Message)

        Dim row As DataGridViewRow = dgvLogs.Rows(0)

        ' Kept on the row so hover restore (dgvLogs_CellMouseLeave) can
        ' reapply the correct color without re-parsing the Level cell text.
        row.Tag = entry.Severity

        ApplyRowColor(row, entry.Severity)

        TrimToMaxEntries()

        TallyEntry(entry.Severity)

    End Sub

    ' Softer, more professional tint than the original flat
    ' Yellow/LightPink fill - severity is still immediately readable at a
    ' glance (bold, color-coded Level cell), without the row reading as a
    ' harsh highlighter block.
    Private Sub ApplyRowColor(row As DataGridViewRow, level As LogLevel)

        Select Case level

            Case LogLevel.Critical
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 227, 227)
                row.Cells("colLogLevel").Style.ForeColor = Color.DarkRed
                row.Cells("colLogLevel").Style.Font = New Font(dgvLogs.Font, FontStyle.Bold)

            Case LogLevel.Error
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 241)
                row.Cells("colLogLevel").Style.ForeColor = Color.Firebrick
                row.Cells("colLogLevel").Style.Font = New Font(dgvLogs.Font, FontStyle.Bold)

            Case LogLevel.Warning
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 230)
                row.Cells("colLogLevel").Style.ForeColor = Color.FromArgb(230, 126, 34)
                row.Cells("colLogLevel").Style.Font = New Font(dgvLogs.Font, FontStyle.Bold)

            Case LogLevel.Info
                row.DefaultCellStyle.BackColor = Color.White
                row.Cells("colLogLevel").Style.ForeColor = Color.SteelBlue
                row.Cells("colLogLevel").Style.Font = New Font(dgvLogs.Font, FontStyle.Regular)

            Case Else ' Trace / Debug
                row.DefaultCellStyle.BackColor = Color.White
                row.Cells("colLogLevel").Style.ForeColor = Color.Gray
                row.Cells("colLogLevel").Style.Font = New Font(dgvLogs.Font, FontStyle.Italic)

        End Select

    End Sub

    ' -----------------------------------------------------------------
    ' KPI bar (professional/color polish pass)
    ' -----------------------------------------------------------------

    Private Sub BuildKpiBar()

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To 4
            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next

        AddKpiTile(table, 0, "LogsKpiTotal", "Total", Color.FromArgb(60, 60, 60), Color.FromArgb(244, 245, 247))
        AddKpiTile(table, 1, "LogsKpiInfo", "Info", Color.SteelBlue, Color.FromArgb(235, 242, 255))
        AddKpiTile(table, 2, "LogsKpiWarning", "Warning", Color.FromArgb(230, 126, 34), Color.FromArgb(255, 246, 235))
        AddKpiTile(table, 3, "LogsKpiError", "Error", Color.Firebrick, Color.FromArgb(255, 240, 240))
        AddKpiTile(table, 4, "LogsKpiCritical", "Critical", Color.DarkRed, Color.FromArgb(255, 227, 227))

        pnlKpiBar.Controls.Add(table)

    End Sub

    Private Sub AddKpiTile(table As TableLayoutPanel, column As Integer, captionKey As String, captionFallback As String, valueColor As Color, tileBackColor As Color)

        Dim card As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = tileBackColor,
            .Margin = New Padding(6, 0, 6, 0)
        }

        Dim valueLbl As New Label() With {
            .Text = "0",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = valueColor,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim captionLbl As New Label() With {
            .Text = captionFallback,
            .Tag = captionKey,
            .Dock = DockStyle.Bottom,
            .Height = 22,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        card.Controls.Add(valueLbl)
        card.Controls.Add(captionLbl)

        table.Controls.Add(card, column, 0)
        _kpiValues(captionFallback) = valueLbl

    End Sub

    Private Sub TallyEntry(level As LogLevel)

        _totalCount += 1

        Select Case level

            Case LogLevel.Info
                _infoCount += 1

            Case LogLevel.Warning
                _warningCount += 1

            Case LogLevel.Error
                _errorCount += 1

            Case LogLevel.Critical
                _criticalCount += 1

        End Select

        SetKpiValue("Total", _totalCount.ToString())
        SetKpiValue("Info", _infoCount.ToString())
        SetKpiValue("Warning", _warningCount.ToString())
        SetKpiValue("Error", _errorCount.ToString())
        SetKpiValue("Critical", _criticalCount.ToString())

        ledLogStatus.State =
            If(_criticalCount > 0 OrElse _errorCount > 0, LedState.CriticalRed,
            If(_warningCount > 0, LedState.WarningYellow, LedState.SuccessGreen))

    End Sub

    Private Sub SetKpiValue(key As String, text As String)

        Dim lbl As Label = Nothing

        If _kpiValues.TryGetValue(key, lbl) Then
            lbl.Text = text
        End If

    End Sub

    Private Sub TrimToMaxEntries()

        ' Newest entries are inserted at index 0, so the oldest ones
        ' accumulate at the bottom of the grid once the cap is exceeded.
        While dgvLogs.Rows.Count > _maxLogEntries

            dgvLogs.Rows.RemoveAt(dgvLogs.Rows.Count - 1)

        End While

    End Sub

End Class
