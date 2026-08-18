Imports System.Windows.Forms.DataVisualization.Charting

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TrendControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    ' pnlKpiBar's tiles are built in code (see TrendControl.vb's
    ' BuildKpiBar) - the same data-driven approach already used for every
    ' other redesigned page's KPI row this session.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim chartArea1 As ChartArea = New ChartArea()
        Dim legend1 As Legend = New Legend()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlKpiBar = New Panel()
        pnlLeft = New Panel()
        lstAvailableTags = New ListBox()
        lblAvailableTagsTitle = New Label()
        btnAddToTrend = New Button()
        pnlRight = New Panel()
        lstSelectedTags = New CheckedListBox()
        lblSelectedTagsTitle = New Label()
        pnlRightButtons = New Panel()
        btnRemoveTag = New Button()
        btnRemoveAllTags = New Button()
        pnlLegend = New Panel()
        lblLegendTitle = New Label()
        pnlLegendEntries = New FlowLayoutPanel()
        pnlNavToolbar = New Panel()
        btnZoomIn = New Button()
        btnZoomOut = New Button()
        btnPanLeft = New Button()
        btnPanRight = New Button()
        btnAutoScale = New Button()
        btnResetView = New Button()
        btnToggleLive = New Button()
        btnAutoScroll = New Button()
        lblTimeRangeLabel = New Label()
        cboTimeRange = New ComboBox()
        dtpCustomStart = New DateTimePicker()
        dtpCustomEnd = New DateTimePicker()
        btnApplyCustomRange = New Button()
        btnResetToLive = New Button()
        btnExportCsv = New Button()
        btnExportPng = New Button()
        chtTrend = New Chart()
        pnlHeader.SuspendLayout()
        pnlLeft.SuspendLayout()
        pnlRight.SuspendLayout()
        pnlRightButtons.SuspendLayout()
        pnlLegend.SuspendLayout()
        pnlNavToolbar.SuspendLayout()
        CType(chtTrend, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1611, 70)
        pnlHeader.TabIndex = 0
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(180, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "TrendPageTitle"
        lblPageTitle.Text = "Trend Monitoring"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(480, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "TrendPageDescription"
        lblPageDescription.Text = "Add multiple Tags from Tag Manager to plot them together on one chart."
        '
        ' pnlKpiBar
        '
        pnlKpiBar.BackColor = Color.White
        pnlKpiBar.Dock = DockStyle.Top
        pnlKpiBar.Location = New Point(0, 70)
        pnlKpiBar.Margin = New Padding(0)
        pnlKpiBar.Padding = New Padding(20, 8, 20, 12)
        pnlKpiBar.Name = "pnlKpiBar"
        pnlKpiBar.Size = New Size(1611, 92)
        pnlKpiBar.TabIndex = 1
        '
        ' pnlLeft
        '
        pnlLeft.BackColor = Color.White
        pnlLeft.Controls.Add(lstAvailableTags)
        pnlLeft.Controls.Add(btnAddToTrend)
        pnlLeft.Controls.Add(lblAvailableTagsTitle)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 216)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Padding = New Padding(0, 0, 1, 0)
        pnlLeft.Size = New Size(280, 600)
        pnlLeft.TabIndex = 2
        '
        ' lblAvailableTagsTitle
        '
        lblAvailableTagsTitle.AutoSize = True
        lblAvailableTagsTitle.Dock = DockStyle.Top
        lblAvailableTagsTitle.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblAvailableTagsTitle.ForeColor = Color.DimGray
        lblAvailableTagsTitle.Location = New Point(0, 0)
        lblAvailableTagsTitle.Name = "lblAvailableTagsTitle"
        lblAvailableTagsTitle.Padding = New Padding(15, 12, 0, 8)
        lblAvailableTagsTitle.Size = New Size(133, 39)
        lblAvailableTagsTitle.TabIndex = 0
        lblAvailableTagsTitle.Tag = "TrendAvailableTags"
        lblAvailableTagsTitle.Text = "Available Tags"
        '
        ' lstAvailableTags
        '
        lstAvailableTags.BorderStyle = BorderStyle.None
        lstAvailableTags.Dock = DockStyle.Fill
        lstAvailableTags.Font = New Font("Segoe UI", 9.5F)
        lstAvailableTags.FormattingEnabled = True
        lstAvailableTags.ItemHeight = 20
        lstAvailableTags.Location = New Point(0, 39)
        lstAvailableTags.Name = "lstAvailableTags"
        lstAvailableTags.Size = New Size(279, 511)
        lstAvailableTags.TabIndex = 1
        '
        ' btnAddToTrend
        '
        btnAddToTrend.BackColor = Color.SeaGreen
        btnAddToTrend.Cursor = Cursors.Hand
        btnAddToTrend.Dock = DockStyle.Bottom
        btnAddToTrend.FlatStyle = FlatStyle.Flat
        btnAddToTrend.Font = New Font("Segoe UI", 9.0F)
        btnAddToTrend.ForeColor = Color.White
        btnAddToTrend.Location = New Point(0, 550)
        btnAddToTrend.Name = "btnAddToTrend"
        btnAddToTrend.Size = New Size(279, 50)
        btnAddToTrend.TabIndex = 2
        btnAddToTrend.Tag = "TrendAddToTrend"
        btnAddToTrend.Text = "Add to Trend  →"
        btnAddToTrend.UseVisualStyleBackColor = False
        '
        ' pnlRight
        '
        pnlRight.BackColor = Color.White
        pnlRight.Controls.Add(lstSelectedTags)
        pnlRight.Controls.Add(pnlRightButtons)
        pnlRight.Controls.Add(lblSelectedTagsTitle)
        pnlRight.Dock = DockStyle.Right
        pnlRight.Location = New Point(1331, 216)
        pnlRight.Name = "pnlRight"
        pnlRight.Padding = New Padding(1, 0, 0, 0)
        pnlRight.Size = New Size(280, 600)
        pnlRight.TabIndex = 3
        '
        ' lblSelectedTagsTitle
        '
        lblSelectedTagsTitle.AutoSize = True
        lblSelectedTagsTitle.Dock = DockStyle.Top
        lblSelectedTagsTitle.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblSelectedTagsTitle.ForeColor = Color.DimGray
        lblSelectedTagsTitle.Location = New Point(1, 0)
        lblSelectedTagsTitle.Name = "lblSelectedTagsTitle"
        lblSelectedTagsTitle.Padding = New Padding(15, 12, 0, 8)
        lblSelectedTagsTitle.Size = New Size(178, 39)
        lblSelectedTagsTitle.TabIndex = 0
        lblSelectedTagsTitle.Tag = "TrendSelectedTags"
        lblSelectedTagsTitle.Text = "Selected Trend Tags"
        '
        ' lstSelectedTags
        '
        lstSelectedTags.BorderStyle = BorderStyle.None
        lstSelectedTags.CheckOnClick = True
        lstSelectedTags.Dock = DockStyle.Fill
        lstSelectedTags.Font = New Font("Segoe UI", 9.5F)
        lstSelectedTags.FormattingEnabled = True
        lstSelectedTags.Location = New Point(1, 39)
        lstSelectedTags.Name = "lstSelectedTags"
        lstSelectedTags.Size = New Size(279, 451)
        lstSelectedTags.TabIndex = 1
        '
        ' pnlRightButtons
        '
        pnlRightButtons.Controls.Add(btnRemoveTag)
        pnlRightButtons.Controls.Add(btnRemoveAllTags)
        pnlRightButtons.Dock = DockStyle.Bottom
        pnlRightButtons.Location = New Point(1, 490)
        pnlRightButtons.Name = "pnlRightButtons"
        pnlRightButtons.Size = New Size(279, 110)
        pnlRightButtons.TabIndex = 2
        '
        ' btnRemoveTag
        '
        btnRemoveTag.BackColor = AppColors.Danger
        btnRemoveTag.Cursor = Cursors.Hand
        btnRemoveTag.FlatStyle = FlatStyle.Flat
        btnRemoveTag.Font = New Font("Segoe UI", 9.0F)
        btnRemoveTag.ForeColor = Color.White
        btnRemoveTag.Location = New Point(20, 10)
        btnRemoveTag.Name = "btnRemoveTag"
        btnRemoveTag.Size = New Size(240, 40)
        btnRemoveTag.TabIndex = 0
        btnRemoveTag.Tag = "TrendRemoveTag"
        btnRemoveTag.Text = "  Remove"
        btnRemoveTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRemoveTag.UseVisualStyleBackColor = False
        '
        ' btnRemoveAllTags
        '
        btnRemoveAllTags.BackColor = Color.Gray
        btnRemoveAllTags.Cursor = Cursors.Hand
        btnRemoveAllTags.FlatStyle = FlatStyle.Flat
        btnRemoveAllTags.Font = New Font("Segoe UI", 9.0F)
        btnRemoveAllTags.ForeColor = Color.White
        btnRemoveAllTags.Location = New Point(20, 58)
        btnRemoveAllTags.Name = "btnRemoveAllTags"
        btnRemoveAllTags.Size = New Size(240, 40)
        btnRemoveAllTags.TabIndex = 1
        btnRemoveAllTags.Tag = "TrendRemoveAllTags"
        btnRemoveAllTags.Text = "  Remove All"
        btnRemoveAllTags.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRemoveAllTags.UseVisualStyleBackColor = False
        '
        ' pnlLegend
        '
        pnlLegend.AutoScroll = True
        pnlLegend.BackColor = Color.White
        pnlLegend.Controls.Add(pnlLegendEntries)
        pnlLegend.Controls.Add(lblLegendTitle)
        pnlLegend.Dock = DockStyle.Bottom
        pnlLegend.Location = New Point(0, 816)
        pnlLegend.Name = "pnlLegend"
        pnlLegend.Padding = New Padding(0, 1, 0, 0)
        pnlLegend.Size = New Size(1611, 54)
        pnlLegend.TabIndex = 5
        '
        ' lblLegendTitle
        '
        lblLegendTitle.AutoSize = True
        lblLegendTitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblLegendTitle.ForeColor = Color.DimGray
        lblLegendTitle.Location = New Point(20, 18)
        lblLegendTitle.Name = "lblLegendTitle"
        lblLegendTitle.Size = New Size(50, 15)
        lblLegendTitle.TabIndex = 0
        lblLegendTitle.Tag = "TrendLegend"
        lblLegendTitle.Text = "Legend:"
        '
        ' pnlLegendEntries
        '
        pnlLegendEntries.AutoSize = True
        pnlLegendEntries.FlowDirection = FlowDirection.LeftToRight
        pnlLegendEntries.Location = New Point(90, 4)
        pnlLegendEntries.Name = "pnlLegendEntries"
        pnlLegendEntries.Size = New Size(0, 46)
        pnlLegendEntries.TabIndex = 1
        pnlLegendEntries.WrapContents = True
        '
        ' pnlNavToolbar
        '
        pnlNavToolbar.BackColor = Color.White
        pnlNavToolbar.Controls.Add(btnZoomIn)
        pnlNavToolbar.Controls.Add(btnZoomOut)
        pnlNavToolbar.Controls.Add(btnPanLeft)
        pnlNavToolbar.Controls.Add(btnPanRight)
        pnlNavToolbar.Controls.Add(btnAutoScale)
        pnlNavToolbar.Controls.Add(btnResetView)
        pnlNavToolbar.Controls.Add(btnToggleLive)
        pnlNavToolbar.Controls.Add(btnAutoScroll)
        pnlNavToolbar.Controls.Add(lblTimeRangeLabel)
        pnlNavToolbar.Controls.Add(cboTimeRange)
        pnlNavToolbar.Controls.Add(dtpCustomStart)
        pnlNavToolbar.Controls.Add(dtpCustomEnd)
        pnlNavToolbar.Controls.Add(btnApplyCustomRange)
        pnlNavToolbar.Controls.Add(btnResetToLive)
        pnlNavToolbar.Controls.Add(btnExportCsv)
        pnlNavToolbar.Controls.Add(btnExportPng)
        pnlNavToolbar.Dock = DockStyle.Top
        pnlNavToolbar.Location = New Point(0, 162)
        pnlNavToolbar.Name = "pnlNavToolbar"
        pnlNavToolbar.Padding = New Padding(0, 0, 0, 1)
        pnlNavToolbar.Size = New Size(1611, 98)
        pnlNavToolbar.TabIndex = 4
        '
        ' btnZoomIn
        '
        btnZoomIn.BackColor = AppColors.Primary
        btnZoomIn.Cursor = Cursors.Hand
        btnZoomIn.FlatStyle = FlatStyle.Flat
        btnZoomIn.Font = New Font("Segoe UI", 9.0F)
        btnZoomIn.ForeColor = Color.White
        btnZoomIn.Location = New Point(20, 10)
        btnZoomIn.Name = "btnZoomIn"
        btnZoomIn.Size = New Size(100, 34)
        btnZoomIn.TabIndex = 0
        btnZoomIn.Tag = "TrendZoomIn"
        btnZoomIn.Text = "Zoom In"
        btnZoomIn.UseVisualStyleBackColor = False
        '
        ' btnZoomOut
        '
        btnZoomOut.BackColor = AppColors.Primary
        btnZoomOut.Cursor = Cursors.Hand
        btnZoomOut.FlatStyle = FlatStyle.Flat
        btnZoomOut.Font = New Font("Segoe UI", 9.0F)
        btnZoomOut.ForeColor = Color.White
        btnZoomOut.Location = New Point(130, 10)
        btnZoomOut.Name = "btnZoomOut"
        btnZoomOut.Size = New Size(100, 34)
        btnZoomOut.TabIndex = 1
        btnZoomOut.Tag = "TrendZoomOut"
        btnZoomOut.Text = "Zoom Out"
        btnZoomOut.UseVisualStyleBackColor = False
        '
        ' btnPanLeft
        '
        btnPanLeft.BackColor = Color.SlateGray
        btnPanLeft.Cursor = Cursors.Hand
        btnPanLeft.FlatStyle = FlatStyle.Flat
        btnPanLeft.Font = New Font("Segoe UI", 9.0F)
        btnPanLeft.ForeColor = Color.White
        btnPanLeft.Location = New Point(240, 10)
        btnPanLeft.Name = "btnPanLeft"
        btnPanLeft.Size = New Size(100, 34)
        btnPanLeft.TabIndex = 2
        btnPanLeft.Tag = "TrendPanLeft"
        btnPanLeft.Text = "◄ Pan"
        btnPanLeft.UseVisualStyleBackColor = False
        '
        ' btnPanRight
        '
        btnPanRight.BackColor = Color.SlateGray
        btnPanRight.Cursor = Cursors.Hand
        btnPanRight.FlatStyle = FlatStyle.Flat
        btnPanRight.Font = New Font("Segoe UI", 9.0F)
        btnPanRight.ForeColor = Color.White
        btnPanRight.Location = New Point(350, 10)
        btnPanRight.Name = "btnPanRight"
        btnPanRight.Size = New Size(100, 34)
        btnPanRight.TabIndex = 3
        btnPanRight.Tag = "TrendPanRight"
        btnPanRight.Text = "Pan ►"
        btnPanRight.UseVisualStyleBackColor = False
        '
        ' btnAutoScale
        '
        btnAutoScale.BackColor = Color.Teal
        btnAutoScale.Cursor = Cursors.Hand
        btnAutoScale.FlatStyle = FlatStyle.Flat
        btnAutoScale.Font = New Font("Segoe UI", 9.0F)
        btnAutoScale.ForeColor = Color.White
        btnAutoScale.Location = New Point(470, 10)
        btnAutoScale.Name = "btnAutoScale"
        btnAutoScale.Size = New Size(140, 34)
        btnAutoScale.TabIndex = 4
        btnAutoScale.Tag = "TrendAutoScaleOn"
        btnAutoScale.Text = "Auto Scale: On"
        btnAutoScale.UseVisualStyleBackColor = False
        '
        ' btnResetView
        '
        btnResetView.BackColor = Color.Gray
        btnResetView.Cursor = Cursors.Hand
        btnResetView.FlatStyle = FlatStyle.Flat
        btnResetView.Font = New Font("Segoe UI", 9.0F)
        btnResetView.ForeColor = Color.White
        btnResetView.Location = New Point(630, 10)
        btnResetView.Name = "btnResetView"
        btnResetView.Size = New Size(110, 34)
        btnResetView.TabIndex = 5
        btnResetView.Tag = "TrendResetView"
        btnResetView.Text = "Reset View"
        btnResetView.UseVisualStyleBackColor = False
        '
        ' btnToggleLive
        '
        btnToggleLive.BackColor = Color.SeaGreen
        btnToggleLive.Cursor = Cursors.Hand
        btnToggleLive.FlatStyle = FlatStyle.Flat
        btnToggleLive.Font = New Font("Segoe UI", 9.0F)
        btnToggleLive.ForeColor = Color.White
        btnToggleLive.Location = New Point(760, 10)
        btnToggleLive.Name = "btnToggleLive"
        btnToggleLive.Size = New Size(110, 34)
        btnToggleLive.TabIndex = 6
        btnToggleLive.Tag = "TrendLiveOn"
        btnToggleLive.Text = "Live: On"
        btnToggleLive.UseVisualStyleBackColor = False
        '
        ' btnAutoScroll
        '
        btnAutoScroll.BackColor = AppColors.Primary
        btnAutoScroll.Cursor = Cursors.Hand
        btnAutoScroll.FlatStyle = FlatStyle.Flat
        btnAutoScroll.Font = New Font("Segoe UI", 9.0F)
        btnAutoScroll.ForeColor = Color.White
        btnAutoScroll.Location = New Point(880, 10)
        btnAutoScroll.Name = "btnAutoScroll"
        btnAutoScroll.Size = New Size(130, 34)
        btnAutoScroll.TabIndex = 7
        btnAutoScroll.Tag = "TrendAutoScrollOn"
        btnAutoScroll.Text = "Auto Scroll: On"
        btnAutoScroll.UseVisualStyleBackColor = False
        '
        ' lblTimeRangeLabel
        '
        lblTimeRangeLabel.AutoSize = True
        lblTimeRangeLabel.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTimeRangeLabel.ForeColor = Color.DimGray
        lblTimeRangeLabel.Location = New Point(1030, 17)
        lblTimeRangeLabel.Name = "lblTimeRangeLabel"
        lblTimeRangeLabel.Size = New Size(75, 15)
        lblTimeRangeLabel.TabIndex = 8
        lblTimeRangeLabel.Tag = "TrendTimeRangeLabel"
        lblTimeRangeLabel.Text = "Time Range:"
        '
        ' cboTimeRange
        '
        cboTimeRange.DropDownStyle = ComboBoxStyle.DropDownList
        cboTimeRange.Font = New Font("Segoe UI", 9.0F)
        cboTimeRange.Location = New Point(1110, 13)
        cboTimeRange.Name = "cboTimeRange"
        cboTimeRange.Size = New Size(150, 23)
        cboTimeRange.TabIndex = 9
        '
        ' dtpCustomStart
        '
        dtpCustomStart.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpCustomStart.Font = New Font("Segoe UI", 8.0F)
        dtpCustomStart.Format = DateTimePickerFormat.Custom
        dtpCustomStart.Location = New Point(20, 57)
        dtpCustomStart.Name = "dtpCustomStart"
        dtpCustomStart.Size = New Size(150, 22)
        dtpCustomStart.TabIndex = 10
        dtpCustomStart.Visible = False
        '
        ' dtpCustomEnd
        '
        dtpCustomEnd.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        dtpCustomEnd.Font = New Font("Segoe UI", 8.0F)
        dtpCustomEnd.Format = DateTimePickerFormat.Custom
        dtpCustomEnd.Location = New Point(190, 57)
        dtpCustomEnd.Name = "dtpCustomEnd"
        dtpCustomEnd.Size = New Size(150, 22)
        dtpCustomEnd.TabIndex = 11
        dtpCustomEnd.Visible = False
        '
        ' btnApplyCustomRange
        '
        btnApplyCustomRange.BackColor = AppColors.Primary
        btnApplyCustomRange.Cursor = Cursors.Hand
        btnApplyCustomRange.FlatStyle = FlatStyle.Flat
        btnApplyCustomRange.Font = New Font("Segoe UI", 8.0F)
        btnApplyCustomRange.ForeColor = Color.White
        btnApplyCustomRange.Location = New Point(360, 55)
        btnApplyCustomRange.Name = "btnApplyCustomRange"
        btnApplyCustomRange.Size = New Size(60, 24)
        btnApplyCustomRange.TabIndex = 12
        btnApplyCustomRange.Tag = "TrendApplyCustomRange"
        btnApplyCustomRange.Text = "Apply"
        btnApplyCustomRange.UseVisualStyleBackColor = False
        btnApplyCustomRange.Visible = False
        '
        ' btnResetToLive
        '
        btnResetToLive.BackColor = Color.FromArgb(230, 126, 34)
        btnResetToLive.Cursor = Cursors.Hand
        btnResetToLive.FlatStyle = FlatStyle.Flat
        btnResetToLive.Font = New Font("Segoe UI", 9.0F)
        btnResetToLive.ForeColor = Color.White
        btnResetToLive.Location = New Point(440, 54)
        btnResetToLive.Name = "btnResetToLive"
        btnResetToLive.Size = New Size(110, 34)
        btnResetToLive.TabIndex = 13
        btnResetToLive.Tag = "TrendResetToLive"
        btnResetToLive.Text = "Reset To Live"
        btnResetToLive.UseVisualStyleBackColor = False
        '
        ' btnExportCsv
        '
        btnExportCsv.BackColor = Color.Teal
        btnExportCsv.Cursor = Cursors.Hand
        btnExportCsv.FlatStyle = FlatStyle.Flat
        btnExportCsv.Font = New Font("Segoe UI", 9.0F)
        btnExportCsv.ForeColor = Color.White
        btnExportCsv.Location = New Point(560, 54)
        btnExportCsv.Name = "btnExportCsv"
        btnExportCsv.Size = New Size(110, 34)
        btnExportCsv.TabIndex = 14
        btnExportCsv.Tag = "TrendExportCsv"
        btnExportCsv.Text = "Export CSV"
        btnExportCsv.UseVisualStyleBackColor = False
        '
        ' btnExportPng
        '
        btnExportPng.BackColor = Color.Teal
        btnExportPng.Cursor = Cursors.Hand
        btnExportPng.FlatStyle = FlatStyle.Flat
        btnExportPng.Font = New Font("Segoe UI", 9.0F)
        btnExportPng.ForeColor = Color.White
        btnExportPng.Location = New Point(680, 54)
        btnExportPng.Name = "btnExportPng"
        btnExportPng.Size = New Size(110, 34)
        btnExportPng.TabIndex = 15
        btnExportPng.Tag = "TrendExportPng"
        btnExportPng.Text = "Export PNG"
        btnExportPng.UseVisualStyleBackColor = False
        '
        ' chtTrend
        '
        chartArea1.Name = "TrendChartArea"
        chartArea1.AxisX.Title = "Time"
        chartArea1.AxisX.LabelStyle.Format = "HH:mm:ss"
        chartArea1.AxisY.Title = "Value"
        chtTrend.ChartAreas.Add(chartArea1)
        legend1.Docking = Docking.Bottom
        legend1.Name = "TrendLegend"
        legend1.Enabled = False
        chtTrend.Legends.Add(legend1)
        chtTrend.Dock = DockStyle.Fill
        chtTrend.Location = New Point(280, 216)
        chtTrend.Name = "chtTrend"
        chtTrend.Size = New Size(1051, 600)
        chtTrend.TabIndex = 4
        chtTrend.Text = "chtTrend"
        '
        ' TrendControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(chtTrend)
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        Controls.Add(pnlLegend)
        Controls.Add(pnlNavToolbar)
        Controls.Add(pnlKpiBar)
        Controls.Add(pnlHeader)
        Name = "TrendControl"
        Size = New Size(1611, 870)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlLeft.ResumeLayout(False)
        pnlRight.ResumeLayout(False)
        pnlRightButtons.ResumeLayout(False)
        pnlLegend.ResumeLayout(False)
        pnlLegend.PerformLayout()
        pnlNavToolbar.ResumeLayout(False)
        pnlNavToolbar.PerformLayout()
        CType(chtTrend, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlKpiBar As Panel
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents lstAvailableTags As ListBox
    Friend WithEvents lblAvailableTagsTitle As Label
    Friend WithEvents btnAddToTrend As Button
    Friend WithEvents pnlRight As Panel
    Friend WithEvents lstSelectedTags As CheckedListBox
    Friend WithEvents lblSelectedTagsTitle As Label
    Friend WithEvents pnlRightButtons As Panel
    Friend WithEvents btnRemoveTag As Button
    Friend WithEvents btnRemoveAllTags As Button
    Friend WithEvents pnlLegend As Panel
    Friend WithEvents lblLegendTitle As Label
    Friend WithEvents pnlLegendEntries As FlowLayoutPanel
    Friend WithEvents pnlNavToolbar As Panel
    Friend WithEvents btnZoomIn As Button
    Friend WithEvents btnZoomOut As Button
    Friend WithEvents btnPanLeft As Button
    Friend WithEvents btnPanRight As Button
    Friend WithEvents btnAutoScale As Button
    Friend WithEvents btnResetView As Button
    Friend WithEvents btnToggleLive As Button
    Friend WithEvents btnAutoScroll As Button
    Friend WithEvents lblTimeRangeLabel As Label
    Friend WithEvents cboTimeRange As ComboBox
    Friend WithEvents dtpCustomStart As DateTimePicker
    Friend WithEvents dtpCustomEnd As DateTimePicker
    Friend WithEvents btnApplyCustomRange As Button
    Friend WithEvents btnResetToLive As Button
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents btnExportPng As Button
    Friend WithEvents chtTrend As Chart

End Class
