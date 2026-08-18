' Write History page - the first UI ever wired to TagWriteHistoryRepository
' as a live viewer (PdfReportService/ExcelReportService/CsvExportService/
' PrintService all already had a working "Tag Write History" export path,
' but no page ever exposed a report-type picker that included it - the
' data was only ever reachable by reading the SQLite file directly). Shows
' the newest 500 rows (GetLatest, not GetAll - MaxHistoryRecords defaults
' to 500,000, far too many to ever load into a grid at once), read-only,
' with a Refresh button since this page is Docked in/out rather than
' reconstructed per visit (same pattern as every other page here).
Public Class WriteHistoryControl

    Private Const MaxRowsShown As Integer = 500

    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository

    Private pnlHeader As Panel
    Private lblPageTitle As Label
    Private lblPageDescription As Label
    Private pnlTop As Panel
    Private btnRefresh As Button
    Private lblRowCount As Label
    Private dgvHistory As DataGridView

    Public Sub New(tagWriteHistoryRepository As TagWriteHistoryRepository)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))

        _tagWriteHistoryRepository = tagWriteHistoryRepository

        BuildUi()

        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        ApplyLocalizedText()
        RefreshHistoryList()

        AddHandler Me.VisibleChanged, AddressOf WriteHistoryControl_VisibleChanged

    End Sub

    Private Sub WriteHistoryControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then
            RefreshHistoryList()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        BackColor = Color.FromArgb(214, 230, 250)

        pnlHeader = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = Color.FromArgb(214, 230, 250)
        }

        lblPageTitle = New Label() With {
            .Location = New Point(20, 8),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.DimGray,
            .Tag = "WhPageTitle"
        }

        lblPageDescription = New Label() With {
            .Location = New Point(22, 42),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .ForeColor = Color.Gray,
            .Tag = "WhPageDescription"
        }

        pnlHeader.Controls.AddRange({lblPageDescription, lblPageTitle})

        pnlTop = New Panel() With {.Dock = DockStyle.Top, .Height = 48, .BackColor = Color.White}

        btnRefresh = New Button() With {
            .Location = New Point(16, 8),
            .Size = New Size(110, 32),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ActionRefresh, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(8, 0, 0, 0)
        }
        btnRefresh.FlatAppearance.BorderSize = 0
        AddHandler btnRefresh.Click, Sub() RefreshHistoryList()

        lblRowCount = New Label() With {
            .Location = New Point(136, 14),
            .Size = New Size(360, 20),
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = Color.Gray
        }

        pnlTop.Controls.AddRange({btnRefresh, lblRowCount})

        dgvHistory = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .GridColor = Color.FromArgb(232, 232, 232)
        }
        dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvHistory.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvHistory.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgvHistory.RowTemplate.Height = 32

        Dim colStatus As New DataGridViewImageColumn() With {.Name = "colWhStatus", .HeaderText = "", .ImageLayout = DataGridViewImageCellLayout.Zoom, .FillWeight = 5}
        dgvHistory.Columns.AddRange(
            colStatus,
            New DataGridViewTextBoxColumn() With {.Name = "colWhTimestamp", .FillWeight = 15},
            New DataGridViewTextBoxColumn() With {.Name = "colWhPlc", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.Name = "colWhTag", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.Name = "colWhAddress", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.Name = "colWhPrevious", .FillWeight = 13},
            New DataGridViewTextBoxColumn() With {.Name = "colWhNew", .FillWeight = 13},
            New DataGridViewTextBoxColumn() With {.Name = "colWhUser", .FillWeight = 14})

        Controls.Add(dgvHistory)
        Controls.Add(pnlTop)
        Controls.Add(pnlHeader)

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        btnRefresh.Text = t.Translate(StringKeys.SnapBtnRefresh)

        dgvHistory.Columns("colWhTimestamp").HeaderText = t.Translate(StringKeys.WhColTimestamp)
        dgvHistory.Columns("colWhPlc").HeaderText = t.Translate(StringKeys.SnapColPlc)
        dgvHistory.Columns("colWhTag").HeaderText = t.Translate(StringKeys.AlmRuleColTag)
        dgvHistory.Columns("colWhAddress").HeaderText = t.Translate(StringKeys.WhColAddress)
        dgvHistory.Columns("colWhPrevious").HeaderText = t.Translate(StringKeys.WhColPreviousValue)
        dgvHistory.Columns("colWhNew").HeaderText = t.Translate(StringKeys.WhColNewValue)
        dgvHistory.Columns("colWhUser").HeaderText = t.Translate(StringKeys.WhColUser)

    End Sub

    ' -----------------------------------------------------------------
    ' List
    ' -----------------------------------------------------------------

    Private Sub RefreshHistoryList()

        Dim t = LocalizationService.Instance
        Dim entries As List(Of TagWriteHistoryEntry) = _tagWriteHistoryRepository.GetLatest(MaxRowsShown)

        dgvHistory.SuspendLayout()

        Try

            dgvHistory.Rows.Clear()

            If entries.Count = 0 Then

                Dim emptyIndex As Integer = dgvHistory.Rows.Add()
                dgvHistory.Rows(emptyIndex).Cells("colWhTag").Value = t.Translate(StringKeys.WhEmptyMessage)
                dgvHistory.Rows(emptyIndex).DefaultCellStyle.ForeColor = Color.Gray

            Else

                For Each entry As TagWriteHistoryEntry In entries

                    Dim rowIndex As Integer = dgvHistory.Rows.Add()
                    Dim row As DataGridViewRow = dgvHistory.Rows(rowIndex)

                    row.Cells("colWhStatus").Value = CreateStatusDot(If(entry.Success, Color.SeaGreen, Color.Firebrick))
                    row.Cells("colWhTimestamp").Value = entry.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
                    row.Cells("colWhPlc").Value = entry.PlcName
                    row.Cells("colWhTag").Value = entry.TagName
                    row.Cells("colWhAddress").Value = entry.Address
                    row.Cells("colWhPrevious").Value = If(entry.PreviousValue IsNot Nothing, entry.PreviousValue.ToString(), "-")
                    row.Cells("colWhNew").Value = If(entry.NewValue IsNot Nothing, entry.NewValue.ToString(), "-")
                    row.Cells("colWhUser").Value = If(entry.Username, "-")

                    If Not entry.Success Then
                        row.DefaultCellStyle.ForeColor = Color.Firebrick
                    End If

                Next

            End If

        Finally
            dgvHistory.ResumeLayout(True)
        End Try

        lblRowCount.Text = String.Format(t.Translate(StringKeys.WhRowCountFormat), entries.Count, MaxRowsShown)

    End Sub

    Private Function CreateStatusDot(color As Color) As Bitmap

        Dim bmp As New Bitmap(16, 16)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using brush As New SolidBrush(color)
                g.FillEllipse(brush, 2, 2, 12, 12)
            End Using
        End Using

        Return bmp

    End Function

End Class
