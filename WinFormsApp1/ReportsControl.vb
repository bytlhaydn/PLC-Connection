' Single front end for the 4 "unified" report engines (Sprint 25.1-25.4:
' PdfReportService/ExcelReportService/CsvExportService/PrintService) and
' their shared 7-value PdfReportType enum. Before this page, those engines
' were fully built and tested but had no UI trigger anywhere in the app -
' AlarmReportControl/AlarmHistoryControl/TrendControl/LogViewerControl each
' have their own independent, page-local export button wired to a
' different, older export pipeline instead (AlarmExportService/
' TrendExportService/LogExportService). Those stay exactly as they are -
' "export exactly the filtered/searched view I'm looking at" is a
' different job from "generate any of the 7 report types over a date
' range," and this page exists to cover the six report types
' (RuntimeStatistics/PlcStatus/TagReadHistory/TagWriteHistory/
' HistoricalAnalytics/SystemHealth, plus AlarmHistory) that previously had
' zero UI at all.
Public Class ReportsControl

    Private ReadOnly _pdfReportService As PdfReportService
    Private ReadOnly _excelReportService As ExcelReportService
    Private ReadOnly _csvExportService As CsvExportService
    Private ReadOnly _printService As PrintService

    Private lblPageTitle As Label
    Private lblPageDescription As Label
    Private lblTypeCaption As Label
    Private cmbReportType As ComboBox
    Private chkUseDateRange As CheckBox
    Private lblStartCaption As Label
    Private dtpStartDate As DateTimePicker
    Private lblEndCaption As Label
    Private dtpEndDate As DateTimePicker
    Private btnExportPdf As Button
    Private btnExportExcel As Button
    Private btnExportCsv As Button
    Private btnPrintPreview As Button
    Private lblStatus As Label

    ' Index-parallel to cmbReportType.Items/Tag - PopulateLocalizedCombo
    ' below re-populates the display strings on a language change but
    ' never touches this array, so SelectedIndex always maps to the same
    ' PdfReportType regardless of the active language.
    Private ReadOnly _reportTypesByIndex As PdfReportType() = {
        PdfReportType.AlarmHistory,
        PdfReportType.RuntimeStatistics,
        PdfReportType.PlcStatus,
        PdfReportType.TagReadHistory,
        PdfReportType.TagWriteHistory,
        PdfReportType.HistoricalAnalytics,
        PdfReportType.SystemHealth
    }

    Public Sub New(pdfReportService As PdfReportService, excelReportService As ExcelReportService, csvExportService As CsvExportService, printService As PrintService)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))

        _pdfReportService = pdfReportService
        _excelReportService = excelReportService
        _csvExportService = csvExportService
        _printService = printService

        BuildUi()
        ApplyLocalizedText()

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        BackColor = Color.FromArgb(214, 230, 250)

        Dim pnlHeader As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = Color.FromArgb(214, 230, 250)
        }

        lblPageTitle = New Label() With {
            .Location = New Point(20, 8),
            .Size = New Size(400, 30),
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.DimGray,
            .AutoSize = True,
            .Tag = StringKeys.RepPageTitle
        }

        lblPageDescription = New Label() With {
            .Location = New Point(22, 42),
            .Size = New Size(600, 15),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .ForeColor = Color.Gray,
            .AutoSize = True,
            .Tag = StringKeys.RepPageDescription
        }

        pnlHeader.Controls.AddRange({lblPageDescription, lblPageTitle})
        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        lblTypeCaption = New Label() With {
            .Location = New Point(20, 92),
            .Size = New Size(140, 22),
            .Font = New Font("Segoe UI", 9.75F)
        }

        cmbReportType = New ComboBox() With {
            .Location = New Point(180, 88),
            .Size = New Size(320, 25),
            .Font = New Font("Segoe UI", 9.75F),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }

        chkUseDateRange = New CheckBox() With {
            .Location = New Point(20, 130),
            .Size = New Size(220, 24),
            .Font = New Font("Segoe UI", 9.75F),
            .AutoSize = True
        }
        AddHandler chkUseDateRange.CheckedChanged, AddressOf ChkUseDateRange_CheckedChanged

        lblStartCaption = New Label() With {
            .Location = New Point(40, 166),
            .Size = New Size(120, 22),
            .Font = New Font("Segoe UI", 9.75F)
        }

        dtpStartDate = New DateTimePicker() With {
            .Location = New Point(180, 163),
            .Size = New Size(180, 25),
            .Font = New Font("Segoe UI", 9.75F),
            .Format = DateTimePickerFormat.Short,
            .Enabled = False,
            .Value = DateTime.Today.AddDays(-7)
        }

        lblEndCaption = New Label() With {
            .Location = New Point(40, 201),
            .Size = New Size(120, 22),
            .Font = New Font("Segoe UI", 9.75F)
        }

        dtpEndDate = New DateTimePicker() With {
            .Location = New Point(180, 198),
            .Size = New Size(180, 25),
            .Font = New Font("Segoe UI", 9.75F),
            .Format = DateTimePickerFormat.Short,
            .Enabled = False,
            .Value = DateTime.Today
        }

        btnExportPdf = New Button() With {
            .Location = New Point(20, 250),
            .Size = New Size(140, 36),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F),
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ReportExport, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(8, 0, 0, 0)
        }
        btnExportPdf.FlatAppearance.BorderSize = 0
        AddHandler btnExportPdf.Click, AddressOf BtnExportPdf_Click

        btnExportExcel = New Button() With {
            .Location = New Point(172, 250),
            .Size = New Size(140, 36),
            .BackColor = Color.FromArgb(21, 128, 61),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F),
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ReportExport, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(8, 0, 0, 0)
        }
        btnExportExcel.FlatAppearance.BorderSize = 0
        AddHandler btnExportExcel.Click, AddressOf BtnExportExcel_Click

        btnExportCsv = New Button() With {
            .Location = New Point(324, 250),
            .Size = New Size(140, 36),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F),
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ReportExport, New IconOptions With {.Size = 16}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(8, 0, 0, 0)
        }
        btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnExportCsv.Click, AddressOf BtnExportCsv_Click

        btnPrintPreview = New Button() With {
            .Location = New Point(476, 250),
            .Size = New Size(150, 36),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F),
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ReportPrint, New IconOptions With {.Size = 16}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(8, 0, 0, 0)
        }
        btnPrintPreview.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnPrintPreview.Click, AddressOf BtnPrintPreview_Click

        lblStatus = New Label() With {
            .Location = New Point(20, 300),
            .Size = New Size(600, 20),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .AutoSize = True
        }

        Controls.AddRange({lblStatus, btnPrintPreview, btnExportCsv, btnExportExcel, btnExportPdf, dtpEndDate, lblEndCaption, dtpStartDate, lblStartCaption, chkUseDateRange, cmbReportType, lblTypeCaption, pnlHeader})

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        lblPageTitle.Text = t.Translate(StringKeys.RepPageTitle)
        lblPageDescription.Text = t.Translate(StringKeys.RepPageDescription)
        lblTypeCaption.Text = t.Translate(StringKeys.RepLblType)
        chkUseDateRange.Text = t.Translate(StringKeys.RepChkUseDateRange)
        lblStartCaption.Text = t.Translate(StringKeys.RepLblStartDate)
        lblEndCaption.Text = t.Translate(StringKeys.RepLblEndDate)
        btnExportPdf.Text = t.Translate(StringKeys.RepBtnExportPdf)
        btnExportExcel.Text = t.Translate(StringKeys.RepBtnExportExcel)
        btnExportCsv.Text = t.Translate(StringKeys.RepBtnExportCsv)
        btnPrintPreview.Text = t.Translate(StringKeys.RepBtnPrintPreview)

        PopulateLocalizedCombo(cmbReportType, {
            StringKeys.RepTypeAlarmHistory,
            StringKeys.RepTypeRuntimeStatistics,
            StringKeys.RepTypePlcStatus,
            StringKeys.RepTypeTagReadHistory,
            StringKeys.RepTypeTagWriteHistory,
            StringKeys.RepTypeHistoricalAnalytics,
            StringKeys.RepTypeSystemHealth
        })

    End Sub

    ' Same "populate from resource keys, tag with the same key array so
    ' LocalizationService.ApplyToControl can re-populate on a language
    ' change while preserving SelectedIndex" convention as
    ' AlarmHistoryControl.PopulateLocalizedCombo - only safe because
    ' SelectedReportType() below reads _reportTypesByIndex(SelectedIndex),
    ' never the combo's display text.
    Private Shared Sub PopulateLocalizedCombo(combo As ComboBox, itemKeys As String())

        Dim previousIndex As Integer = combo.SelectedIndex

        combo.Items.Clear()

        For Each itemKey As String In itemKeys
            combo.Items.Add(LocalizationService.Instance.Translate(itemKey))
        Next

        combo.Tag = itemKeys
        combo.SelectedIndex = If(previousIndex >= 0 AndAlso previousIndex < combo.Items.Count, previousIndex, 0)

    End Sub

    Private Sub ChkUseDateRange_CheckedChanged(sender As Object, e As EventArgs)

        dtpStartDate.Enabled = chkUseDateRange.Checked
        dtpEndDate.Enabled = chkUseDateRange.Checked

    End Sub

    ' -----------------------------------------------------------------
    ' Report generation
    ' -----------------------------------------------------------------

    Private Function SelectedReportType() As PdfReportType

        Dim index As Integer = Math.Max(0, cmbReportType.SelectedIndex)

        Return _reportTypesByIndex(index)

    End Function

    ' End date is treated as inclusive of the whole day - a user picking
    ' "today" as End Date expects today's records included, not excluded
    ' at midnight.
    Private Function SelectedDateRange() As (StartDate As Date?, EndDate As Date?)

        If Not chkUseDateRange.Checked Then
            Return (Nothing, Nothing)
        End If

        Return (dtpStartDate.Value.Date, dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1))

    End Function

    Private Sub SetBusy(busy As Boolean)

        btnExportPdf.Enabled = Not busy
        btnExportExcel.Enabled = Not busy
        btnExportCsv.Enabled = Not busy
        btnPrintPreview.Enabled = Not busy

    End Sub

    Private Async Sub BtnExportPdf_Click(sender As Object, e As EventArgs)

        Dim reportType As PdfReportType = SelectedReportType()

        Using dialog As New SaveFileDialog() With {
            .Filter = "PDF Files (*.pdf)|*.pdf",
            .FileName = $"{reportType}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        }

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Dim dateRange = SelectedDateRange()

            Dim options As New PdfReportOptions With {
                .ReportType = reportType,
                .StartDate = dateRange.StartDate,
                .EndDate = dateRange.EndDate,
                .OutputPath = dialog.FileName,
                .Title = cmbReportType.Text,
                .OverwriteExisting = True
            }

            SetBusy(True)

            Dim result = Await _pdfReportService.GenerateReportAsync(options)

            SetBusy(False)

            ShowExportResult(result.Success, result.FilePath, result.ErrorMessage)

        End Using

    End Sub

    Private Async Sub BtnExportExcel_Click(sender As Object, e As EventArgs)

        Dim reportType As PdfReportType = SelectedReportType()

        Using dialog As New SaveFileDialog() With {
            .Filter = "Excel Files (*.xlsx)|*.xlsx",
            .FileName = $"{reportType}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        }

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Dim dateRange = SelectedDateRange()

            Dim options As New ExcelReportOptions With {
                .ReportType = reportType,
                .StartDate = dateRange.StartDate,
                .EndDate = dateRange.EndDate,
                .OutputPath = dialog.FileName,
                .Title = cmbReportType.Text,
                .OverwriteExisting = True
            }

            SetBusy(True)

            Dim result = Await _excelReportService.GenerateReportAsync(options)

            SetBusy(False)

            ShowExportResult(result.Success, result.FilePath, result.ErrorMessage)

        End Using

    End Sub

    Private Async Sub BtnExportCsv_Click(sender As Object, e As EventArgs)

        Dim reportType As PdfReportType = SelectedReportType()

        Using dialog As New SaveFileDialog() With {
            .Filter = "CSV Files (*.csv)|*.csv",
            .FileName = $"{reportType}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        }

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Dim dateRange = SelectedDateRange()

            Dim options As New CsvExportOptions With {
                .ReportType = reportType,
                .StartDate = dateRange.StartDate,
                .EndDate = dateRange.EndDate,
                .OutputPath = dialog.FileName,
                .OverwriteExisting = True
            }

            SetBusy(True)

            Dim result = Await _csvExportService.GenerateExportAsync(options)

            SetBusy(False)

            ShowExportResult(result.Success, result.FilePath, result.ErrorMessage)

        End Using

    End Sub

    Private Sub BtnPrintPreview_Click(sender As Object, e As EventArgs)

        Dim reportType As PdfReportType = SelectedReportType()
        Dim dateRange = SelectedDateRange()

        Dim options As New PrintOptions With {
            .ReportType = reportType,
            .StartDate = dateRange.StartDate,
            .EndDate = dateRange.EndDate,
            .Title = cmbReportType.Text
        }

        Dim result = _printService.ShowPrintPreview(options, Me.FindForm())

        If Not result.Success Then

            MessageBox.Show(
                String.Format(LocalizationService.Instance.Translate(StringKeys.RepPrintFailedFormat), result.ErrorMessage),
                LocalizationService.Instance.Translate(StringKeys.RepExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    Private Sub ShowExportResult(success As Boolean, filePath As String, errorMessage As String)

        If success Then

            lblStatus.ForeColor = Color.SeaGreen
            lblStatus.Text = LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess)

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportSuccess) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgFileFormat), filePath),
                LocalizationService.Instance.Translate(StringKeys.RepExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = LocalizationService.Instance.Translate(StringKeys.MsgExportFailed)

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgExportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), errorMessage),
                LocalizationService.Instance.Translate(StringKeys.RepExportTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

End Class
