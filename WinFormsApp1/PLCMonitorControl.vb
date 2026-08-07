Imports S7.Net

Public Class PLCMonitorControl

    ' PLCMonitorControl deliberately has no reference to DiagnosticsControl
    ' (see Form1.PlcService_ErrorOccurred for the same reasoning applied to
    ' PLCService's own events). This event is the same kind of bridge, just
    ' for this page's own independent Read button/pipeline: Form1 subscribes
    ' to it and forwards the exception to DiagnosticsControl.RecordCommunicationError.
    Public Event ReadFailed(ex As Exception)

    Private ReadOnly _plcService As PLCService
    Private ReadOnly _writeQueueService As WriteQueueService
    Private ReadOnly _loggingService As LoggingService
    Private ReadOnly _settingsService As SettingsService
    Private ReadOnly _pollingService As PollingService

    ' Sprint 23.3: same shared plcService instance Form1 owns, so its
    ' Connect() calls here must use the same live-configured
    ' ConnectionTimeoutMs Form1's own ConnectToPLC uses - otherwise
    ' connecting from this page would silently use a stale value.
    Private ReadOnly _communicationSettingsService As CommunicationSettingsService

    ' Investigation Task fix: the Read panel and Write Variable combobox
    ' used to be built entirely around the fixed, hand-authored 10-tag
    ' PLCTags list (Services/PLCTags.vb) instead of TagRepository, so a Tag
    ' created and assigned in Tag Manager never showed up here. These two
    ' repositories are the same ones TagManagerControl already reads/writes
    ' through - PLCMonitorControl only ever reads from them, never mutates
    ' either.
    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _plcConfigurationRepository As PLCConfigurationRepository

    ' UI Redesign Task: status bar KPIs reuse the same app-wide statistics
    ' services DashboardControl already displays (fed by DiagnosticsControl's
    ' counters) - no new counters, no fabricated numbers.
    Private ReadOnly _readStatisticsService As ReadStatisticsService
    Private ReadOnly _writeStatisticsService As WriteStatisticsService

    ' Tags currently shown in the Read grid (assigned to the resolved
    ' current PLC and Enabled) - rebuilt by RefreshTagBindings(), never
    ' hardcoded. _lastReadValues is keyed by Tag.Id so a background-thread
    ' read and the UI-thread grid update stay correctly paired even if the
    ' tag list is rebuilt in between.
    Private ReadOnly _currentReadTags As New List(Of Tag)
    Private ReadOnly _lastReadValues As New Dictionary(Of Guid, Object)

    ' Same source list backing cmbWriteVariable's items - resolved back to a
    ' Tag by name when the user clicks Write.
    Private ReadOnly _writeTags As New List(Of Tag)

    Private ReadOnly _statusBarValues As New Dictionary(Of String, Label)

    Private _connectionLost As Boolean = False

    Public Sub New(
    plcService As PLCService,
    writeQueueService As WriteQueueService,
    loggingService As LoggingService,
    settingsService As SettingsService,
    pollingService As PollingService,
    communicationSettingsService As CommunicationSettingsService,
    tagRepository As TagRepository,
    plcConfigurationRepository As PLCConfigurationRepository,
    readStatisticsService As ReadStatisticsService,
    writeStatisticsService As WriteStatisticsService)

        InitializeComponent()

        _plcService = plcService
        _writeQueueService = writeQueueService
        _loggingService = loggingService
        _settingsService = settingsService
        _pollingService = pollingService
        _communicationSettingsService = communicationSettingsService
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _readStatisticsService = readStatisticsService
        _writeStatisticsService = writeStatisticsService

        ApplyButtonIcons()
        SetupTagGrid()
        BuildStatusBar()

        UpdateConnectionButtons(False)

        ' Rebuilt every time the page becomes visible (not just once at
        ' construction, since Form1 constructs this page once and re-shows
        ' it via LoadPage on every nav click) so a Tag created/assigned
        ' while the user was on another page still appears without an app
        ' restart.
        AddHandler Me.VisibleChanged, AddressOf PLCMonitorControl_VisibleChanged

        RefreshTagBindings()

    End Sub

    Private Sub PLCMonitorControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then
            RefreshTagBindings()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Icons
    ' -----------------------------------------------------------------

    ' Visual polish only - reuses IconService (the same single authority
    ' Form1's nav sidebar uses) rather than drawing anything new. Doesn't use
    ' IconService.ApplyToButton() directly since that always renders in the
    ' theme's normal WindowForeColor (dark), which would be nearly invisible
    ' against these buttons' colored backgrounds - requesting the icon with
    ' an explicit white TintColor instead, the same fix used for Form1's
    ' dark sidebar icons.
    Private Sub ApplyButtonIcons()

        Dim options As New IconOptions With {.Size = IconSize.Size16, .TintColor = Color.White}

        ApplyButtonIcon(btnConnect, IconType.PlcConnect, options)
        ApplyButtonIcon(btnDisconnect, IconType.PlcDisconnect, options)
        ApplyButtonIcon(btnRead, IconType.ActionRefresh, options)
        ApplyButtonIcon(btnWrite, IconType.ActionExport, options)

    End Sub

    Private Sub ApplyButtonIcon(btn As Button, iconType As IconType, options As IconOptions)

        btn.Image = IconService.Instance.GetIcon(iconType, options)
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    ' -----------------------------------------------------------------
    ' Read grid (SCADA-style live tag monitor)
    ' -----------------------------------------------------------------

    Private Sub SetupTagGrid()

        dgvTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTags.EnableHeadersVisualStyles = False
        dgvTags.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvTags.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvTags.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvTags.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvTags.ColumnHeadersHeight = 36
        dgvTags.RowTemplate.Height = 34
        dgvTags.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvTags.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 224, 255)
        dgvTags.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvTags.DefaultCellStyle.Padding = New Padding(4, 0, 4, 0)
        dgvTags.GridColor = Color.FromArgb(232, 232, 232)

        Dim colStatus As New DataGridViewImageColumn() With {
            .Name = "colStatus",
            .HeaderText = "",
            .ImageLayout = DataGridViewImageCellLayout.Zoom,
            .FillWeight = 8
        }

        Dim colName As New DataGridViewTextBoxColumn() With {.Name = "colTagName", .HeaderText = "Tag Name", .FillWeight = 26}

        Dim colValue As New DataGridViewTextBoxColumn() With {.Name = "colValue", .HeaderText = "Current Value", .FillWeight = 20}
        colValue.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        colValue.DefaultCellStyle.ForeColor = Color.RoyalBlue

        Dim colType As New DataGridViewTextBoxColumn() With {.Name = "colDataType", .HeaderText = "Data Type", .FillWeight = 16}

        Dim colAddress As New DataGridViewTextBoxColumn() With {.Name = "colAddress", .HeaderText = "PLC Address", .FillWeight = 30}
        colAddress.DefaultCellStyle.ForeColor = Color.Gray

        dgvTags.Columns.AddRange(colStatus, colName, colValue, colType, colAddress)

    End Sub

    Private Function RowZebraColor(rowIndex As Integer) As Color

        Return If(rowIndex Mod 2 = 0, Color.White, Color.FromArgb(247, 249, 252))

    End Function

    Private Sub dgvTags_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTags.CellMouseEnter

        If e.RowIndex >= 0 Then
            dgvTags.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(224, 236, 255)
        End If

    End Sub

    Private Sub dgvTags_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTags.CellMouseLeave

        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvTags.Rows.Count Then
            dgvTags.Rows(e.RowIndex).DefaultCellStyle.BackColor = RowZebraColor(e.RowIndex)
        End If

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

    ' Rebuilds the grid from scratch every call - one row per Tag, replacing
    ' whatever the previous call generated. Never references a fixed tag
    ' name.
    Private Sub PopulateTagGrid(tags As List(Of Tag))

        dgvTags.SuspendLayout()

        Try

            dgvTags.Rows.Clear()

            If tags.Count = 0 Then

                Dim emptyIndex As Integer = dgvTags.Rows.Add()
                Dim emptyRow As DataGridViewRow = dgvTags.Rows(emptyIndex)
                emptyRow.Cells("colTagName").Value = "No tags are assigned to this PLC."
                emptyRow.DefaultCellStyle.ForeColor = Color.Gray
                emptyRow.Tag = Nothing
                Return

            End If

            For i As Integer = 0 To tags.Count - 1

                Dim tag As Tag = tags(i)
                Dim rowIndex As Integer = dgvTags.Rows.Add()
                Dim row As DataGridViewRow = dgvTags.Rows(rowIndex)

                row.Tag = tag
                row.Cells("colStatus").Value = CreateStatusDot(Color.Gainsboro)
                row.Cells("colTagName").Value = tag.Name
                row.Cells("colValue").Value = "-"
                row.Cells("colDataType").Value = tag.DataType
                row.Cells("colAddress").Value = tag.Address
                row.DefaultCellStyle.BackColor = RowZebraColor(i)

            Next

        Finally

            dgvTags.ResumeLayout(True)

        End Try

    End Sub

    ' Applies the latest _lastReadValues snapshot to the grid - separate
    ' from PopulateTagGrid so a value refresh never needs to rebuild rows.
    Private Sub UpdateGridValues()

        For Each row As DataGridViewRow In dgvTags.Rows

            Dim tag As Tag = TryCast(row.Tag, Tag)
            If tag Is Nothing Then Continue For

            Dim value As Object = Nothing
            Dim hasValue As Boolean = _lastReadValues.TryGetValue(tag.Id, value)

            row.Cells("colValue").Value = FormatTagValue(tag, value)
            row.Cells("colStatus").Value = CreateStatusDot(If(hasValue AndAlso value IsNot Nothing, Color.SeaGreen, Color.Firebrick))

        Next

    End Sub

    ' -----------------------------------------------------------------
    ' Status bar (live KPI cards)
    ' -----------------------------------------------------------------

    Private Sub BuildStatusBar()

        Dim captions() As String = {
            "Total Tags", "Connected PLC", "Read Success", "Write Success",
            "Last Read", "Last Write", "Polling Rate", "Avg Latency"
        }

        Dim table As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = captions.Length,
            .RowCount = 1
        }
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        For i As Integer = 0 To captions.Length - 1

            Dim caption As String = captions(i)

            table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / captions.Length))

            Dim card As New Panel() With {.Dock = DockStyle.Fill, .Margin = New Padding(4, 2, 4, 2)}

            Dim captionLabel As New Label() With {
                .Text = caption,
                .Dock = DockStyle.Top,
                .Height = 18,
                .Font = New Font("Segoe UI", 8.0F),
                .ForeColor = Color.Gray,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            Dim valueLabel As New Label() With {
                .Text = "-",
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(40, 40, 40),
                .TextAlign = ContentAlignment.MiddleCenter,
                .AutoEllipsis = True
            }

            card.Controls.Add(valueLabel)
            card.Controls.Add(captionLabel)

            table.Controls.Add(card, i, 0)
            _statusBarValues(caption) = valueLabel

        Next

        pnlStatusBar.Controls.Add(table)

    End Sub

    Private Sub RefreshStatusBarValues()

        If InvokeRequired Then
            Invoke(Sub() RefreshStatusBarValues())
            Return
        End If

        Try

            _statusBarValues("Total Tags").Text = _currentReadTags.Count.ToString()
            _statusBarValues("Connected PLC").Text = If(_plcService.IsConnected, lblPlcNameValue.Text, "None")
            _statusBarValues("Polling Rate").Text = $"{_pollingService.Interval} ms"

            Dim readStats As ReadStatistics = _readStatisticsService.BuildStatistics()
            _statusBarValues("Read Success").Text = $"{readStats.SuccessRate} %"
            _statusBarValues("Last Read").Text = If(readStats.LastReadTime.HasValue, readStats.LastReadTime.Value.ToString("HH:mm:ss"), "N/A")
            _statusBarValues("Avg Latency").Text = If(readStats.AverageReadLatency.HasValue, $"{Math.Round(readStats.AverageReadLatency.Value, 1)} ms", "N/A")

            Dim writeStats As WriteStatistics = _writeStatisticsService.BuildStatistics()
            _statusBarValues("Write Success").Text = $"{writeStats.SuccessRate} %"
            _statusBarValues("Last Write").Text = If(writeStats.LastWriteTime.HasValue, writeStats.LastWriteTime.Value.ToString("HH:mm:ss"), "N/A")

        Catch ex As Exception

            _loggingService.LogError($"Status bar refresh failed: {ex.Message}", "PLCMonitorControl")

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Connection bar
    ' -----------------------------------------------------------------

    Private Sub UpdateConnectionButtons(isConnected As Boolean)

        btnConnect.Enabled = Not isConnected
        btnDisconnect.Enabled = isConnected
        btnRead.Enabled = isConnected
        btnWrite.Enabled = isConnected

        ledConnection.State = If(isConnected, LedState.SuccessGreen, LedState.CriticalRed)
        lblConnectionStateValue.Text = If(isConnected, "Connected", "Disconnected")
        lblConnectionStateValue.ForeColor = If(isConnected, Color.SeaGreen, Color.Firebrick)

        Dim plcId As Guid? = ResolveCurrentPlcId()

        If plcId.HasValue Then

            For Each config As PLCConfiguration In _plcConfigurationRepository.GetAll()

                If config.Id = plcId.Value Then
                    lblPlcNameValue.Text = config.Name
                    Exit For
                End If

            Next

        ElseIf Not isConnected Then

            lblPlcNameValue.Text = "Not Configured"

        End If

        RefreshStatusBarValues()

    End Sub

    ' -----------------------------------------------------------------
    ' TagRepository-driven tag binding (Investigation Task)
    ' -----------------------------------------------------------------

    ' Resolves which PLCConfiguration the currently entered IP/Rack/Slot
    ' correspond to, if any - PLCMonitorControl connects through its own
    ' ad-hoc PLCService rather than picking a PLC from a list, so this is
    ' the only way to answer "which configured PLC is this." Returns
    ' Nothing (no match) rather than throwing if the fields don't parse or
    ' no configuration matches - callers fall back to showing every
    ' assigned Tag in that case.
    Private Function ResolveCurrentPlcId() As Guid?

        Dim ip As String = txtIP.Text.Trim()
        Dim rack As Integer
        Dim slot As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then Return Nothing
        If Not Integer.TryParse(txtSlot.Text, slot) Then Return Nothing

        For Each config As PLCConfiguration In _plcConfigurationRepository.GetAll()

            If String.Equals(config.IPAddress, ip, StringComparison.OrdinalIgnoreCase) AndAlso
               config.Rack = rack AndAlso config.Slot = slot Then

                Return config.Id

            End If

        Next

        Return Nothing

    End Function

    ' TagRepository-driven, never hardcoded: tags assigned to the resolved
    ' current PLC (or, if the entered IP/Rack/Slot don't match any
    ' configured PLC, every assigned Tag across all PLCs - still 100%
    ' repository data, just not narrowed to one PLC), filtered to Enabled
    ' only.
    Private Function GetRelevantTags() As List(Of Tag)

        Dim plcId As Guid? = ResolveCurrentPlcId()

        Dim source As IReadOnlyList(Of Tag) =
            If(plcId.HasValue, _tagRepository.GetTagsForPLC(plcId.Value), _tagRepository.GetAssignedTags())

        Dim results As New List(Of Tag)

        For Each tag As Tag In source

            If tag.Enabled Then
                results.Add(tag)
            End If

        Next

        Return results

    End Function

    Private Sub RefreshTagBindings()

        Dim tags As List(Of Tag) = GetRelevantTags()

        _currentReadTags.Clear()
        _currentReadTags.AddRange(tags)

        PopulateTagGrid(tags)
        BuildWriteComboBox(tags)
        RefreshStatusBarValues()

    End Sub

    Private Sub BuildWriteComboBox(tags As List(Of Tag))

        Dim previousSelection As String = cmbWriteVariable.Text

        cmbWriteVariable.Items.Clear()
        _writeTags.Clear()
        _writeTags.AddRange(tags)

        For Each tag As Tag In tags
            cmbWriteVariable.Items.Add(tag.Name)
        Next

        If cmbWriteVariable.Items.Contains(previousSelection) Then
            cmbWriteVariable.Text = previousSelection
        End If

    End Sub

    Private Function ResolveSelectedWriteTag() As Tag

        For Each tag As Tag In _writeTags

            If String.Equals(tag.Name, cmbWriteVariable.Text, StringComparison.OrdinalIgnoreCase) Then
                Return tag
            End If

        Next

        Return Nothing

    End Function

    Private Sub cmbWriteVariable_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbWriteVariable.SelectedIndexChanged

        lblValidationFeedback.Text = ""

        Dim tag As Tag = ResolveSelectedWriteTag()

        If tag Is Nothing Then
            lblCurrentValueValue.Text = "-"
            Return
        End If

        Dim value As Object = Nothing
        _lastReadValues.TryGetValue(tag.Id, value)
        lblCurrentValueValue.Text = FormatTagValue(tag, value)

    End Sub

    ' -----------------------------------------------------------------
    ' Read
    ' -----------------------------------------------------------------

    Private Async Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click

        If Not _plcService.IsConnected Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcNotConnected))
            Return

        End If

        btnRead.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Reading PLC data...")

        Try

            Await Task.Run(
                Sub()
                    ExecuteReadTask()
                    ExecuteAlarmTask()
                End Sub)

            ExecuteUiUpdateTask()

            If _connectionLost Then

                _loggingService.LogInfo("Connection restored.", "PLCService")
                _connectionLost = False

            End If

        Catch ex As Exception

            If Not _connectionLost Then

                _loggingService.LogError($"Connection lost: {ex.Message}", "PLCService")
                _connectionLost = True

            End If

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgReadErrorPrefix) & ex.Message)

            RaiseEvent ReadFailed(ex)

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnRead.Enabled = _plcService.IsConnected

        End Try

    End Sub

    ' PLCTags.All (Services/PLCTags.vb) is a separate, fixed 10-address list
    ' unrelated to Tag Manager/TagRepository - kept here unchanged only
    ' because the alarm system (CheckForAlarms) is keyed off it and this
    ' task's scope explicitly excludes modifying the alarm system. The Read
    ' grid itself no longer displays anything from this list - see
    ' ReadDynamicTagValues below for the repository-driven values it
    ' actually shows.
    Private Sub ExecuteReadTask()

        _plcService.ReadAllTags(PLCTags.All)
        ReadDynamicTagValues()

    End Sub

    Private Sub ExecuteAlarmTask()

        _plcService.alarmService.CheckForAlarms(PLCTags.All)

    End Sub

    ' Runs on the background thread (called from ExecuteReadTask, same as
    ' the PLCTags.All read above) - reuses PLCService.ReadTag(tag As Tag),
    ' the overload already built specifically for TagRepository tags, so no
    ' PLC communication code is added or changed here. Results are cached in
    ' _lastReadValues rather than written to the grid directly, since this
    ' runs off the UI thread.
    Private Sub ReadDynamicTagValues()

        For Each tag As Tag In _currentReadTags

            Try
                _lastReadValues(tag.Id) = _plcService.ReadTag(tag)
            Catch ex As Exception
                _lastReadValues(tag.Id) = Nothing
            End Try

        Next

    End Sub

    Private Function FormatTagValue(tag As Tag, value As Object) As String

        If value Is Nothing Then
            Return "-"
        End If

        If String.Equals(tag.DataType, "Bool", StringComparison.OrdinalIgnoreCase) Then
            Return If(Convert.ToBoolean(value), "ON", "OFF")
        End If

        Return value.ToString()

    End Function

    Private Sub ExecuteUiUpdateTask()

        If InvokeRequired Then
            Invoke(Sub() ExecuteUiUpdateTask())
            Return
        End If

        UpdateGridValues()
        RefreshStatusBarValues()

        Dim selectedTag As Tag = ResolveSelectedWriteTag()

        If selectedTag IsNot Nothing Then

            Dim value As Object = Nothing
            _lastReadValues.TryGetValue(selectedTag.Id, value)
            lblCurrentValueValue.Text = FormatTagValue(selectedTag, value)

        End If

    End Sub

    Private Sub ReadPLCData()

        Try

            ExecuteReadTask()
            ExecuteAlarmTask()
            ExecuteUiUpdateTask()

            If _connectionLost Then

                _loggingService.LogInfo("Connection restored.", "PLCService")
                _connectionLost = False

            End If

        Catch ex As Exception

            If Not _connectionLost Then

                _loggingService.LogError($"Connection lost: {ex.Message}", "PLCService")
                _connectionLost = True

            End If

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgReadErrorPrefix) & ex.Message)

            RaiseEvent ReadFailed(ex)

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Write
    ' -----------------------------------------------------------------

    Private Async Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        lblValidationFeedback.Text = ""

        If Not _plcService.IsConnected Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcNotConnected))
            Return

        End If

        Dim targetTag As Tag = ResolveSelectedWriteTag()

        If targetTag Is Nothing Then

            lblValidationFeedback.Text = "Please select a variable to write."
            Return

        End If

        If String.IsNullOrWhiteSpace(txtWriteValue.Text) Then

            lblValidationFeedback.Text = LocalizationService.Instance.Translate(StringKeys.MsgEnterValue)
            Return

        End If

        Dim targetValue As String = txtWriteValue.Text.Trim()

        btnWrite.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Writing value to PLC...")

        Try

            Dim success As Boolean = Await Task.Run(
                Function()
                    Return PerformWriteVariable(targetTag, targetValue)
                End Function)

            If success Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWriteSuccessful))

                Await Task.Run(
                    Sub()
                        ExecuteReadTask()
                        ExecuteAlarmTask()
                    End Sub)

                ExecuteUiUpdateTask()

            End If

        Catch ex As Exception

            _loggingService.LogException(ex, "PLCService")
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWriteErrorPrefix) & ex.Message)

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnWrite.Enabled = _plcService.IsConnected

        End Try

    End Sub

    ' Repository-driven replacement for the old fixed Select Case over
    ' PLCTags' 10 hardcoded names - branches purely on the selected Tag's
    ' own DataType, the same Bool-vs-else-Integer convention
    ' PLCService.ReadTag(Tag)/WriteTag(Tag) already use internally, so any
    ' Tag Manager tag works here without PLCMonitorControl needing to know
    ' its name in advance. Runs on a background thread (Task.Run from
    ' btnWrite_Click), so its error path still uses MessageBox.Show (thread-
    ' safe in WinForms) rather than the lblValidationFeedback label used by
    ' btnWrite_Click's own UI-thread pre-checks.
    Private Function PerformWriteVariable(tag As Tag, valText As String) As Boolean

        If String.Equals(tag.DataType, "Bool", StringComparison.OrdinalIgnoreCase) Then
            Return WriteBoolean(tag, valText, "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.")
        End If

        Return WriteInteger(tag, valText, $"Invalid {tag.Name} value.")

    End Function

    Private Function ParseBooleanValue(text As String) As Boolean?

        Select Case text.Trim().ToUpper()

            Case "ON", "1", "TRUE", "YES"
                Return True

            Case "OFF", "0", "FALSE", "NO"
                Return False

            Case Else
                Return Nothing

        End Select

    End Function

    ' WriteQueueService/WriteRequest are unchanged (still PLCTag-based, per
    ' this task's "do not modify read/write logic" scope) - this builds the
    ' lightweight PLCTag the queue expects from the repository Tag's own
    ' Name/Address/DataType, the same Bool-vs-else-Integer convention used
    ' throughout, and enqueues exactly like the old hardcoded path did.
    Private Sub EnqueueWrite(tag As Tag, value As Object)

        Dim plcTag As New PLCTag With {
            .Name = tag.Name,
            .Address = tag.Address,
            .DataType = If(String.Equals(tag.DataType, "Bool", StringComparison.OrdinalIgnoreCase),
                           PLCTagDataType.BooleanType,
                           PLCTagDataType.IntegerType)
        }

        Dim request As New WriteRequest(plcTag, value)

        _writeQueueService.Enqueue(request)

        ' Request the polling pipeline to process the queued write
        _pollingService.RequestImmediatePoll()

        _loggingService.LogInfo(
            $"Write queued : {tag.Name} = {value}", "WriteQueueService")

    End Sub

    Private Function WriteInteger(tag As Tag,
                              text As String,
                              errorMessage As String) As Boolean

        Dim value As Short

        If Not Short.TryParse(text, value) Then
            MessageBox.Show(errorMessage)
            Return False
        End If

        EnqueueWrite(tag, value)

        Return True

    End Function

    Private Function WriteBoolean(tag As Tag,
                              text As String,
                              errorMessage As String) As Boolean

        Dim parsedValue As Boolean? = ParseBooleanValue(text)

        If Not parsedValue.HasValue Then
            MessageBox.Show(errorMessage)
            Return False
        End If

        EnqueueWrite(tag, parsedValue.Value)

        Return True

    End Function

    ' -----------------------------------------------------------------
    ' Connect / Disconnect
    ' -----------------------------------------------------------------

    Private Async Function ConnectToPLC() As Task

        If _plcService.IsConnected Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcAlreadyConnected))
            Return

        End If

        Dim rack As Integer = Integer.Parse(txtRack.Text)
        Dim slot As Integer = Integer.Parse(txtSlot.Text)
        Dim ipAddress As String = txtIP.Text.Trim()

        Dim currentSettings As PLCSettings = _settingsService.Load()
        Dim cpu As CpuType = PLCService.ParseCpuType(currentSettings.CpuType)

        ' Sprint 23.3: ConnectionTimeoutMs now comes from
        ' _communicationSettingsService, not PLCSettings.
        ' CommunicationTimeoutMs - EnableKeepAlive is untouched.
        Dim connectionTimeoutMs As Integer = _communicationSettingsService.CurrentSettings.ConnectionTimeoutMs

        ' Task.Run so a slow/unreachable PLC can't freeze the UI thread -
        ' same fix as Form1.ConnectToPLC.
        Dim connected As Boolean =
        Await Task.Run(
            Function()
                Return _plcService.Connect(
                    cpu,
                    ipAddress,
                    rack,
                    slot,
                    connectionTimeoutMs,
                    currentSettings.EnableKeepAlive)
            End Function)

        If connected Then

            UpdateConnectionButtons(True)

            ' The IP/Rack/Slot just connected with may resolve to a
            ' different PLCConfiguration than whatever was last entered, so
            ' the Read/Write tag list is re-resolved here rather than
            ' relying on the VisibleChanged refresh alone.
            RefreshTagBindings()

            ReadPLCData()

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcConnectedSuccessfully))

        Else

            UpdateConnectionButtons(False)

            _loggingService.LogError("PLC connection failed.", "PLCService")

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcConnectionFailed))

        End If

    End Function

    Private Function ValidateSettings() As Boolean

        If String.IsNullOrWhiteSpace(txtIP.Text) Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgIpEmpty),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim ip As Net.IPAddress = Nothing

        If Not Net.IPAddress.TryParse(txtIP.Text, ip) Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgIpInvalid),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim rack As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgRackNotNumeric),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        If rack < 0 Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgRackNegative),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        Dim slot As Integer

        If Not Integer.TryParse(txtSlot.Text, slot) Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgSlotNotNumeric),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        If slot < 0 Then
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgSlotNegative),
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        Return True

    End Function

    Private Async Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        If Not ValidateSettings() Then
            Return
        End If

        Dim currentSettings = _settingsService.Load()

        Dim settings As New PLCSettings With {
    .IpAddress = txtIP.Text,
    .Rack = Integer.Parse(txtRack.Text),
    .Slot = Integer.Parse(txtSlot.Text),
    .CpuType = "S71200",
    .PollingInterval = currentSettings.PollingInterval
}

        _settingsService.Save(settings)
        _loggingService.LogInfo("Settings changed.", "SettingsService")

        Await ConnectToPLC()

    End Sub

    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True)

        Try

            If _plcService.IsConnected Then

                If _settingsService.Load().ConfirmBeforeDisconnect Then

                    Dim confirm As DialogResult = MessageBox.Show(
                        "Disconnect from the PLC?",
                        LocalizationService.Instance.Translate(StringKeys.MsgConfirmDisconnectTitle),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)

                    If confirm = DialogResult.No Then
                        Return
                    End If

                End If

                _pollingService.Stop()
                _plcService.Disconnect()

            End If

            UpdateConnectionButtons(False)

            If showMessage Then
                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcDisconnected))
            End If

        Catch ex As Exception

            _loggingService.LogException(ex, "PLCService")
            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click

        DisconnectFromPLC()

    End Sub

End Class
