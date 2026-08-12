Imports S7.Net

Public Class PLCMonitorControl

    ' PLCMonitorControl deliberately has no reference to DiagnosticsControl
    ' (see Form1.PlcService_ErrorOccurred for the same reasoning applied to
    ' PLCService's own events). This event is the same kind of bridge, just
    ' for this page's own independent Read button/pipeline: Form1 subscribes
    ' to it and forwards the exception to DiagnosticsControl.RecordCommunicationError.
    Public Event ReadFailed(ex As Exception)

    Private ReadOnly _plcService As PLCService

    ' PLC Monitor / PLC Manager Connection Sync fix: the same
    ' PLCConnectionManager PLCManagerControl already observes - this page's
    ' Connect button still connects _plcService directly (unchanged), but
    ' registers it here afterward so PLCManagerControl and everything else
    ' watching this class's Connected/Disconnected events sees it. See
    ' ActivePlcService below for how this is also used to read/write over
    ' whichever connection - this page's own, or one PLC Manager made for
    ' the same PLC - is actually live right now.
    Private ReadOnly _connectionManager As PLCConnectionManager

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

    ' New Architecture Task: the sole source of "auto-refresh whenever a
    ' Tag changes" - TagManagerControl already raises TagsChanged for every
    ' mutation that matters here (Address Assignment, PLC Assignment,
    ' Enable/Disable, Delete, TIA/CSV Import). Reused as-is rather than
    ' inventing a second notification path or polling TagRepository.
    Private ReadOnly _tagManagerControl As TagManagerControl

    ' Sprint 3.3A: the one centralized write pipeline every writer in the
    ' app (PLC Monitor, Watch Write, Batch Write, RetryPolicyService) now
    ' goes through - datatype validation, the actual PLCService.WriteTag
    ' call, and the WriteSucceeded/WriteFailed events all live there once
    ' instead of once per caller.
    Private ReadOnly _writeEngine As WriteEngine

    ' Sprint 3.4: the one centralized read pipeline every repository-based
    ' read in this page now goes through - Address/Connection/DataType
    ' validation, the actual PLCService.ReadTag call, and the
    ' ReadSucceeded/ReadFailed events all live there once instead of once
    ' per caller (single-tag Read, bulk grid refresh, post-Write confirm).
    Private ReadOnly _readEngine As ReadEngine

    ' Sprint 3.5: the one live polling loop for this page - reads
    ' _currentReadTags through ReadEngine.ReadManyAsync on a timer instead of
    ' only when the user presses Read.
    ' Sprint 3.5A: also now owns the runtime value cache and its lifecycle
    ' decisions - see NotifyPlcSelected/NotifyPlcDisconnected/
    ' NotifyRuntimeTagsChanged/NotifyPageVisible/NotifyPageHidden below (this
    ' page no longer calls Start()/Stop() directly) and
    ' RecordValue/TryGetLastValue (this page no longer keeps its own
    ' _lastReadValues dictionary - see the field that used to be declared
    ' here).
    Private ReadOnly _pollingEngine As PLCMonitorPollingService

    ' UI Redesign Task: status bar KPIs reuse the same app-wide statistics
    ' services DashboardControl already displays (fed by DiagnosticsControl's
    ' counters) - no new counters, no fabricated numbers.
    Private ReadOnly _readStatisticsService As ReadStatisticsService
    Private ReadOnly _writeStatisticsService As WriteStatisticsService

    ' Tags currently shown in the Read grid (assigned to the resolved
    ' current PLC and Enabled) - rebuilt by RefreshTagBindings(), never
    ' hardcoded.
    Private ReadOnly _currentReadTags As New List(Of Tag)

    ' Same source list backing cmbWriteVariable's items - resolved back to a
    ' Tag by name when the user clicks Read/Write.
    Private ReadOnly _writeTags As New List(Of Tag)

    ' New Architecture Task: backs cmbPlc the same way _writeTags backs
    ' cmbWriteVariable - the ComboBox only ever shows PLCConfiguration.Name,
    ' resolved back to the full PLCConfiguration (and therefore its Id) by
    ' matching SelectedIndex against this list.
    Private ReadOnly _plcComboItems As New List(Of PLCConfiguration)

    Private ReadOnly _statusBarValues As New Dictionary(Of String, Label)

    Private _connectionLost As Boolean = False

    Public Sub New(
    plcService As PLCService,
    loggingService As LoggingService,
    settingsService As SettingsService,
    pollingService As PollingService,
    communicationSettingsService As CommunicationSettingsService,
    tagRepository As TagRepository,
    plcConfigurationRepository As PLCConfigurationRepository,
    readStatisticsService As ReadStatisticsService,
    writeStatisticsService As WriteStatisticsService,
    connectionManager As PLCConnectionManager,
    tagManagerControl As TagManagerControl,
    writeEngine As WriteEngine,
    readEngine As ReadEngine,
    pollingEngine As PLCMonitorPollingService)

        InitializeComponent()

        _plcService = plcService
        _loggingService = loggingService
        _settingsService = settingsService
        _pollingService = pollingService
        _communicationSettingsService = communicationSettingsService
        _tagRepository = tagRepository
        _plcConfigurationRepository = plcConfigurationRepository
        _readStatisticsService = readStatisticsService
        _writeStatisticsService = writeStatisticsService
        _connectionManager = connectionManager
        _tagManagerControl = tagManagerControl
        _writeEngine = writeEngine
        _readEngine = readEngine
        _pollingEngine = pollingEngine

        AddHandler _pollingEngine.PollingStarted, AddressOf PollingEngine_PollingStarted
        AddHandler _pollingEngine.PollingStopped, AddressOf PollingEngine_PollingStopped
        AddHandler _pollingEngine.PollingCycleCompleted, AddressOf PollingEngine_PollingCycleCompleted
        AddHandler _pollingEngine.PollingError, AddressOf PollingEngine_PollingError

        ApplyButtonIcons()
        SetupTagGrid()
        BuildStatusBar()

        _statusBarValues("Live Polling").Text = "Stopped"

        UpdateConnectionButtons(False)

        ' Rebuilt every time the page becomes visible (not just once at
        ' construction, since Form1 constructs this page once and re-shows
        ' it via LoadPage on every nav click) so a Tag created/assigned
        ' while the user was on another page still appears without an app
        ' restart.
        AddHandler Me.VisibleChanged, AddressOf PLCMonitorControl_VisibleChanged

        ' PLC Monitor / PLC Manager Connection Sync fix: reflects a
        ' Connect/Disconnect made from PLC Manager (or recovery) for the PLC
        ' currently entered here, and is also how this page's own
        ' RegisterExternalConnection call (see ConnectToPLC) triggers its
        ' own UI update through the same path PLC Manager uses.
        AddHandler _connectionManager.Connected, AddressOf ConnectionManager_Connected
        AddHandler _connectionManager.Disconnected, AddressOf ConnectionManager_Disconnected

        ' New Architecture Task: the one place a Tag Manager mutation
        ' (Address Assignment, PLC Assignment, Enable/Disable, Delete,
        ' TIA/CSV Import) reaches this page - reused as-is, no polling.
        AddHandler _tagManagerControl.TagsChanged, AddressOf TagManagerControl_TagsChanged

        PopulatePlcComboBox()

        RefreshTagBindings()

    End Sub

    Private Sub PLCMonitorControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then

            PopulatePlcComboBox()
            RefreshTagBindings()

            ' Sprint 3.5A: explicit "Page became visible" notification (the
            ' RefreshTagBindings call above also reaches
            ' NotifyRuntimeTagsChanged via RefreshFilteredTagBindings, but
            ' this page's job is only to report what changed - which of the
            ' five state changes it was is for PollingService's own
            ' bookkeeping, not something this page needs to dedupe).
            _pollingEngine.NotifyPageVisible(ActivePlcService, Function() _currentReadTags.ToList())

        Else

            ' Sprint 3.5, requirement 4 / Sprint 3.5A, Issue 2: pages here
            ' are never disposed, only docked/undocked (see LoadPage in
            ' Form1.vb) - navigating away is this app's actual "page closes"
            ' for a UserControl kept alive off-tree, so that is what reports
            ' "Page hidden." PollingService itself decides that this means
            ' stop.
            _pollingEngine.NotifyPageHidden()

        End If

    End Sub

    ' PLC Monitor / PLC Manager Connection Sync fix: only reacts when the
    ' event is for the PLC currently selected in cmbPlc here (matches
    ' PLCManagerControl's own PopulatePlcList refresh, but scoped to this
    ' page's single active tag grid/status bar instead of a list).
    Private Sub ConnectionManager_Connected(plcId As Guid)

        If InvokeRequired Then
            Invoke(Sub() ConnectionManager_Connected(plcId))
            Return
        End If

        Dim currentPlcId As Guid? = ResolveCurrentPlcId()

        If currentPlcId.HasValue AndAlso currentPlcId.Value = plcId Then
            UpdateConnectionButtons(True)
            RefreshTagBindings()
        End If

    End Sub

    Private Sub ConnectionManager_Disconnected(plcId As Guid)

        If InvokeRequired Then
            Invoke(Sub() ConnectionManager_Disconnected(plcId))
            Return
        End If

        Dim currentPlcId As Guid? = ResolveCurrentPlcId()

        If currentPlcId.HasValue AndAlso currentPlcId.Value = plcId Then
            UpdateConnectionButtons(False)
        End If

    End Sub

    ' New Architecture Task: the one auto-refresh hook this page needs -
    ' TagManagerControl.TagsChanged already fires for every Tag mutation
    ' that matters here (Address Assignment, PLC Assignment, Enable/
    ' Disable, Delete, TIA/CSV Import), so a Tag changed on that page is
    ' reflected here immediately without this page ever polling
    ' TagRepository on a timer.
    Private Sub TagManagerControl_TagsChanged()

        If InvokeRequired Then
            Invoke(Sub() TagManagerControl_TagsChanged())
            Return
        End If

        RefreshTagBindings()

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
    ' name. emptyMessage is resolved by the caller (ResolveEmptyStateMessage)
    ' since it depends on which stage of the PLC -> Runtime Ready Tags ->
    ' Data Block pipeline is actually empty - not something this purely
    ' presentational method should re-derive itself.
    Private Sub PopulateTagGrid(tags As List(Of Tag), emptyMessage As String)

        dgvTags.SuspendLayout()

        Try

            dgvTags.Rows.Clear()

            If tags.Count = 0 Then

                Dim emptyIndex As Integer = dgvTags.Rows.Add()
                Dim emptyRow As DataGridViewRow = dgvTags.Rows(emptyIndex)

                emptyRow.Cells("colTagName").Value = emptyMessage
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

    ' Applies the latest runtime values (now cached inside _pollingEngine,
    ' not a dictionary this page owns - Sprint 3.5A, Issue 1) to the grid -
    ' separate from PopulateTagGrid so a value refresh never needs to
    ' rebuild rows.
    Private Sub UpdateGridValues()

        For Each row As DataGridViewRow In dgvTags.Rows

            Dim tag As Tag = TryCast(row.Tag, Tag)
            If tag Is Nothing Then Continue For

            Dim value As Object = Nothing
            Dim hasValue As Boolean = _pollingEngine.TryGetLastValue(tag.Id, value)

            row.Cells("colValue").Value = FormatTagValue(tag, value)
            row.Cells("colStatus").Value = CreateStatusDot(If(hasValue AndAlso value IsNot Nothing, Color.SeaGreen, Color.Firebrick))

        Next

    End Sub

    ' Sprint 3.5, requirement 7 / Sprint 3.5A, Issue 3: unlike UpdateGridValues
    ' above (which always repaints every row - fine for a manual, infrequent
    ' Read/Bulk Read/Write-confirm), a poll cycle runs every PollInterval, so
    ' only a tag whose value actually changed gets its row repainted or its
    ' Current Value textbox updated. As of Sprint 3.5A, _pollingEngine only
    ' ever raises this with the already-changed subset (it does its own
    ' comparison against its own cache internally) - this page no longer
    ' compares old vs. new value itself, it only renders what it's told
    ' changed.
    Private Sub ApplyPollResults(changedResults As List(Of ReadResult))

        Dim selectedTag As Tag = ResolveSelectedWriteTag()

        For Each result As ReadResult In changedResults

            Dim tag As Tag = result.Tag
            If tag Is Nothing Then Continue For

            Dim newValue As Object = If(result.Success, result.Value, Nothing)

            UpdateGridRowForTag(tag, newValue)

            If selectedTag IsNot Nothing AndAlso selectedTag.Id = tag.Id Then
                lblCurrentValueValue.Text = FormatTagValue(tag, newValue)
            End If

        Next

    End Sub

    ' Repaints exactly the one grid row for a changed tag - ApplyPollResults'
    ' counterpart to UpdateGridValues looping every row unconditionally.
    Private Sub UpdateGridRowForTag(tag As Tag, value As Object)

        For Each row As DataGridViewRow In dgvTags.Rows

            Dim rowTag As Tag = TryCast(row.Tag, Tag)

            If rowTag IsNot Nothing AndAlso rowTag.Id = tag.Id Then

                row.Cells("colValue").Value = FormatTagValue(tag, value)
                row.Cells("colStatus").Value = CreateStatusDot(If(value IsNot Nothing, Color.SeaGreen, Color.Firebrick))
                Exit For

            End If

        Next

    End Sub

    ' -----------------------------------------------------------------
    ' Status bar (live KPI cards)
    ' -----------------------------------------------------------------

    Private Sub BuildStatusBar()

        Dim captions() As String = {
            "Total Tags", "Connected PLC", "Read Success", "Write Success",
            "Last Read", "Last Write", "Polling Rate", "Avg Latency",
            "Live Polling", "Last Poll Time", "Poll Duration", "Tags Read", "Failed Reads"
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
                .ForeColor = Color.Black,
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
            _statusBarValues("Connected PLC").Text = If(ActivePlcService.IsConnected, lblPlcNameValue.Text, "None")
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

        Dim selectedPlc As PLCConfiguration = ResolveSelectedPlc()

        btnConnect.Enabled = Not isConnected AndAlso selectedPlc IsNot Nothing
        btnDisconnect.Enabled = isConnected
        btnRead.Enabled = isConnected
        btnWrite.Enabled = isConnected
        btnReadTag.Enabled = isConnected

        ledConnection.State = If(isConnected, LedState.SuccessGreen, LedState.CriticalRed)
        lblConnectionStateValue.Text = LocalizationService.Instance.Translate(If(isConnected, StringKeys.StatusConnected, StringKeys.StatusDisconnected))
        lblConnectionStateValue.ForeColor = If(isConnected, Color.SeaGreen, Color.Firebrick)

        If selectedPlc IsNot Nothing Then

            lblPlcNameValue.Text = selectedPlc.Name

        ElseIf Not isConnected Then

            lblPlcNameValue.Text = "Not Configured"

        End If

        RefreshStatusBarValues()

        ' Sprint 3.5A, Issue 2: this page reports "PLC selected" or "PLC
        ' disconnected" - PollingService itself decides whether that means
        ' start, keep running, restart, or stop.
        If isConnected Then
            _pollingEngine.NotifyPlcSelected(ActivePlcService, Function() _currentReadTags.ToList())
        Else
            _pollingEngine.NotifyPlcDisconnected()
        End If

    End Sub

    ' PLC Monitor / PLC Manager Connection Sync fix: reflects the shared
    ' plcService's own automatic-reconnect cycle (Form1.AttemptAutomaticReconnect,
    ' which detects an unexpected drop - e.g. an unplugged Ethernet cable -
    ' via the existing polling loop and retries on the exact same PLCService
    ' object this page reads/writes through) on this page's existing
    ' connection indicator. Form1 is the only caller - it already owns the
    ' one place that knows a reconnect cycle has started, succeeded, or been
    ' exhausted for the shared PLCService every page here reads through, so
    ' no second detection mechanism is introduced here.
    Public Sub ShowReconnecting()

        If InvokeRequired Then
            Invoke(Sub() ShowReconnecting())
            Return
        End If

        btnConnect.Enabled = False
        btnDisconnect.Enabled = False
        btnRead.Enabled = False
        btnWrite.Enabled = False
        btnReadTag.Enabled = False

        ledConnection.State = LedState.WarningYellow
        lblConnectionStateValue.Text = LocalizationService.Instance.Translate(StringKeys.StatusReconnecting)
        lblConnectionStateValue.ForeColor = Color.DarkOrange

        ' Sprint 3.5A: this method doesn't go through UpdateConnectionButtons
        ' (it has its own "reconnecting" button/LED state, not plain
        ' disconnected), so its NotifyPlcSelected/NotifyPlcDisconnected call
        ' is never reached here - reported as "PLC disconnected" directly
        ' instead, since the connection is unusable for the duration of this
        ' state regardless and there is no separate "reconnecting" entry in
        ' the five-notification vocabulary.
        _pollingEngine.NotifyPlcDisconnected()

    End Sub

    ' Called once the shared PLCService reports Connected again - reuses
    ' UpdateConnectionButtons exactly as a fresh manual connect already
    ' does, so the LED/label/buttons/tag bindings all return to their
    ' normal connected state with no separate code path to keep in sync.
    Public Sub ShowConnected()

        If InvokeRequired Then
            Invoke(Sub() ShowConnected())
            Return
        End If

        UpdateConnectionButtons(True)
        RefreshTagBindings()

    End Sub

    Public Sub ShowReconnectFailed()

        If InvokeRequired Then
            Invoke(Sub() ShowReconnectFailed())
            Return
        End If

        UpdateConnectionButtons(False)
        lblConnectionStateValue.Text = LocalizationService.Instance.Translate(StringKeys.StatusReconnectFailed)
        lblConnectionStateValue.ForeColor = Color.Firebrick

    End Sub

    ' -----------------------------------------------------------------
    ' TagRepository-driven tag binding (Investigation Task)
    ' -----------------------------------------------------------------

    ' New Architecture Task: repopulates cmbPlc from PLCConfigurationRepository
    ' - called at construction and every time this page becomes visible
    ' again (PLCMonitorControl_VisibleChanged), matching the same "picks up
    ' changes made on another page without an app restart" precedent
    ' RefreshTagBindings() already established for Tags. Preserves the
    ' current selection across a repopulate (by Id, not index) so a
    ' Connected page doesn't lose its selection just because a PLC was
    ' added/edited/removed elsewhere while it was showing.
    Private Sub PopulatePlcComboBox()

        Dim previousSelectionId As Guid? = ResolveCurrentPlcId()

        cmbPlc.Items.Clear()
        _plcComboItems.Clear()

        For Each config As PLCConfiguration In _plcConfigurationRepository.GetAll()
            _plcComboItems.Add(config)
            cmbPlc.Items.Add(config.Name)
        Next

        If previousSelectionId.HasValue Then

            For i As Integer = 0 To _plcComboItems.Count - 1

                If _plcComboItems(i).Id = previousSelectionId.Value Then
                    cmbPlc.SelectedIndex = i
                    Exit For
                End If

            Next

        End If

    End Sub

    ' New Architecture Task: resolves cmbPlc's current selection back to the
    ' full PLCConfiguration, the same by-index-into-a-parallel-list pattern
    ' ResolveSelectedWriteTag() already uses for cmbWriteVariable/_writeTags.
    Private Function ResolveSelectedPlc() As PLCConfiguration

        If cmbPlc.SelectedIndex < 0 OrElse cmbPlc.SelectedIndex >= _plcComboItems.Count Then
            Return Nothing
        End If

        Return _plcComboItems(cmbPlc.SelectedIndex)

    End Function

    Private Sub cmbPlc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPlc.SelectedIndexChanged

        UpdateConnectionButtons(ActivePlcService.IsConnected)
        RefreshTagBindings()

    End Sub

    ' New Architecture Task: manual IP/Rack/Slot entry is gone - the user
    ' now always picks an already-configured PLC (PLC Manager) from cmbPlc,
    ' so "which configured PLC is this" is just the selection itself,
    ' never inferred by matching typed values against the repository.
    Private Function ResolveCurrentPlcId() As Guid?

        Dim selectedPlc As PLCConfiguration = ResolveSelectedPlc()

        If selectedPlc Is Nothing Then
            Return Nothing
        End If

        Return selectedPlc.Id

    End Function

    ' PLC Monitor / PLC Manager Connection Sync fix: the ONE connection
    ' object this page reads/writes/checks IsConnected through, whichever
    ' page actually made it. When the PLC selected in cmbPlc matches a
    ' PLCConfiguration that PLCConnectionManager currently shows connected
    ' - whether because this page's own ConnectToPLC registered it there,
    ' or because PLC Manager connected it directly - that shared PLCService
    ' is used. Otherwise (nothing connected yet for the selected PLC) this
    ' falls back to _plcService exactly as every call site here used
    ' unconditionally before this fix.
    '
    ' Deliberately NOT used for alarm evaluation (ExecuteAlarmTask still
    ' calls _plcService.alarmService directly) - AlarmService is a
    ' per-PLCService instance field, and every other alarm consumer
    ' (AlarmControl, alarmHistoryService, etc.) is wired specifically to
    ' Form1's shared plcService.alarmService. Routing alarm checks through
    ' whichever service happens to be ActivePlcService right now would
    ' silently detach alarm evaluation from that wiring. This is safe
    ' because CheckForAlarms only reads tag.Value already populated onto
    ' the shared PLCTags.All objects by ExecuteReadTask - it doesn't need
    ' its own live connection.
    Private ReadOnly Property ActivePlcService As PLCService
        Get

            Dim plcId As Guid? = ResolveCurrentPlcId()

            If plcId.HasValue Then

                Dim managedConnection As PLCConnection = _connectionManager.GetConnection(plcId.Value)

                If managedConnection IsNot Nothing AndAlso
                   managedConnection.PLCService IsNot Nothing AndAlso
                   managedConnection.PLCService.IsConnected Then

                    Return managedConnection.PLCService

                End If

            End If

            Return _plcService

        End Get
    End Property

    ' Sprint 3.1: Address <> Empty, AssignedPLC == selected PLC, Enabled ==
    ' True ("Runtime Ready"). Empty when no PLC is selected. Always queried
    ' fresh from TagRepository, never cached separately. Sprint 3.2: this is
    ' now stage one of a two-stage pipeline (see GetTagsForSelectedDataBlock
    ' below) rather than feeding the grid/Tag ComboBox directly - it is also
    ' the source PopulateDataBlockComboBox draws its distinct Group list
    ' from, so the Data Block list and the tags it filters can never
    ' disagree about what "Runtime Ready" means.
    Private Function GetRuntimeReadyTags() As List(Of Tag)

        Dim plcId As Guid? = ResolveCurrentPlcId()

        If Not plcId.HasValue Then
            Return New List(Of Tag)
        End If

        Dim results As New List(Of Tag)

        For Each tag As Tag In _tagRepository.GetTagsForPLC(plcId.Value)

            If tag.Enabled AndAlso Not String.IsNullOrWhiteSpace(tag.Address) Then
                results.Add(tag)
            End If

        Next

        Return results

    End Function

    ' Sprint 3.2: stage two of the one filtering pipeline - Runtime Ready
    ' Tags narrowed to Group == the Data Block currently selected in
    ' cmbDataBlock. This is the ONLY place that filters by Data Block; the
    ' grid, the Tag ComboBox, and the status bar all consume its result,
    ' never a second, separately-filtered collection.
    Private Function GetTagsForSelectedDataBlock(runtimeReadyTags As List(Of Tag)) As List(Of Tag)

        Dim selectedDataBlock As String = ResolveSelectedDataBlock()

        Dim results As New List(Of Tag)

        If selectedDataBlock Is Nothing Then
            Return results
        End If

        For Each tag As Tag In runtimeReadyTags

            If String.Equals(tag.Group, selectedDataBlock, StringComparison.Ordinal) Then
                results.Add(tag)
            End If

        Next

        Return results

    End Function

    Private Function ResolveSelectedDataBlock() As String

        If cmbDataBlock.SelectedIndex < 0 Then
            Return Nothing
        End If

        Return CStr(cmbDataBlock.SelectedItem)

    End Function

    ' Sprint 3.2: distinct Tag.Group values from the Runtime Ready set,
    ' sorted alphabetically, never hardcoded. Always selects the first Data
    ' Block (if any) - called only from the full "PLC changed" cascade
    ' (RefreshTagBindings), matching "When PLC changes: ... Automatically
    ' select the first one."
    Private Sub PopulateDataBlockComboBox(runtimeReadyTags As List(Of Tag))

        Dim distinctGroups As New List(Of String)

        For Each tag As Tag In runtimeReadyTags

            If Not distinctGroups.Contains(tag.Group) Then
                distinctGroups.Add(tag.Group)
            End If

        Next

        distinctGroups.Sort(AddressOf CompareDataBlockNames)

        cmbDataBlock.Items.Clear()

        For Each group As String In distinctGroups
            cmbDataBlock.Items.Add(group)
        Next

        If cmbDataBlock.Items.Count > 0 Then
            cmbDataBlock.SelectedIndex = 0
        End If

    End Sub

    ' Natural numeric sort for Data Block names - "db2" must sort before
    ' "db10", which plain ordinal/alphabetical comparison gets wrong (it
    ' compares '1' against '2' at the second character and puts "db10"
    ' first). Both sides are parsed by TryParseDataBlockNumber; two
    ' db<number>-shaped names compare by that number, and anything that
    ' does not match the shape falls back to case-insensitive alphabetical
    ' - ahead of any db<number> name if only one side matches, so the
    ' well-formed names still form one contiguous numeric run.
    Private Function CompareDataBlockNames(a As String, b As String) As Integer

        Dim numberA As Integer
        Dim numberB As Integer
        Dim isNumericA As Boolean = TryParseDataBlockNumber(a, numberA)
        Dim isNumericB As Boolean = TryParseDataBlockNumber(b, numberB)

        If isNumericA AndAlso isNumericB Then
            Return numberA.CompareTo(numberB)
        End If

        If isNumericA Then
            Return -1
        End If

        If isNumericB Then
            Return 1
        End If

        Return String.Compare(a, b, StringComparison.OrdinalIgnoreCase)

    End Function

    ' Matches "db" (case-insensitive) followed immediately by one or more
    ' digits - e.g. "db310_pc_haberlesme1" -> 310 (only the digit run right
    ' after the prefix is the Data Block number; anything after it, like
    ' "_pc_haberlesme1", is ignored). Groups that don't start this way (no
    ' "db" prefix, or "db" not immediately followed by a digit) return
    ' False, which CompareDataBlockNames treats as "fall back to
    ' alphabetical."
    Private Function TryParseDataBlockNumber(group As String, ByRef number As Integer) As Boolean

        number = 0

        If String.IsNullOrEmpty(group) OrElse Not group.StartsWith("db", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Dim digitsStart As Integer = 2
        Dim i As Integer = digitsStart

        While i < group.Length AndAlso Char.IsDigit(group(i))
            i += 1
        End While

        If i = digitsStart Then
            Return False
        End If

        Return Integer.TryParse(group.Substring(digitsStart, i - digitsStart), number)

    End Function

    Private Sub cmbDataBlock_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDataBlock.SelectedIndexChanged

        RefreshFilteredTagBindings(GetRuntimeReadyTags())

    End Sub

    ' Full pipeline reload - "Changing PLC: Reload Runtime Ready Tags ->
    ' Reload Data Blocks -> Select first Data Block -> Reload Grid -> Reload
    ' Tag ComboBox." Also the one place a Tag Manager mutation (TagsChanged)
    ' or this page becoming visible again reaches, since either could have
    ' changed which Data Blocks even exist for the selected PLC.
    Private Sub RefreshTagBindings()

        Dim runtimeReadyTags As List(Of Tag) = GetRuntimeReadyTags()

        PopulateDataBlockComboBox(runtimeReadyTags)

        RefreshFilteredTagBindings(runtimeReadyTags)

    End Sub

    ' "Changing Data Block: Reload Grid -> Reload Tag ComboBox" - the
    ' re-filter step, shared by both the full pipeline reload above and
    ' cmbDataBlock's own SelectedIndexChanged (which only needs to
    ' re-filter, not repopulate the Data Block list itself).
    Private Sub RefreshFilteredTagBindings(runtimeReadyTags As List(Of Tag))

        Dim tags As List(Of Tag) = GetTagsForSelectedDataBlock(runtimeReadyTags)

        _currentReadTags.Clear()
        _currentReadTags.AddRange(tags)

        PopulateTagGrid(tags, ResolveEmptyStateMessage(runtimeReadyTags))

        BuildWriteComboBox(tags)

        RefreshStatusBarValues()

        ' Sprint 3.5A, Issue 2: this page reports "Runtime tags changed" -
        ' _currentReadTags was just rebuilt above, for any reason (PLC
        ' change, Data Block change, a Tag Manager mutation). PollingService
        ' decides whether that means start, keep running, restart, or stop -
        ' this page no longer computes that itself.
        '
        ' _currentReadTags.ToList() hands the polling engine its own
        ' snapshot copy rather than the live list - this method clears and
        ' repopulates that same List(Of Tag) instance in place, and a Data
        ' Block switch on the UI thread could otherwise run in between two
        ' awaited steps of an in-flight ReadManyAsync's For Each over it.
        _pollingEngine.NotifyRuntimeTagsChanged(ActivePlcService, Function() _currentReadTags.ToList())

    End Sub

    ' -----------------------------------------------------------------
    ' Live Polling (Sprint 3.5 / Sprint 3.5A)
    ' -----------------------------------------------------------------

    Private Sub PollingEngine_PollingStarted()

        If InvokeRequired Then
            Invoke(Sub() PollingEngine_PollingStarted())
            Return
        End If

        _statusBarValues("Live Polling").Text = "Running"

    End Sub

    Private Sub PollingEngine_PollingStopped()

        If InvokeRequired Then
            Invoke(Sub() PollingEngine_PollingStopped())
            Return
        End If

        _statusBarValues("Live Polling").Text = "Stopped"

    End Sub

    ' Sprint 3.5A, Issue 3: changedResults is now only the tags whose value
    ' actually changed this cycle (PLCMonitorPollingService does its own
    ' comparison internally and filters before raising this) - tagsReadCount/
    ' failedReadCount are separate, service-computed totals over the *whole*
    ' cycle, so the Tags Read/Failed Reads status cards keep showing the same
    ' numbers they always have, even though changedResults itself is now a
    ' subset.
    Private Sub PollingEngine_PollingCycleCompleted(changedResults As List(Of ReadResult), tagsReadCount As Integer, failedReadCount As Integer, durationMs As Long)

        If InvokeRequired Then
            Invoke(Sub() PollingEngine_PollingCycleCompleted(changedResults, tagsReadCount, failedReadCount, durationMs))
            Return
        End If

        ApplyPollResults(changedResults)

        _statusBarValues("Last Poll Time").Text = DateTime.Now.ToString("HH:mm:ss")
        _statusBarValues("Poll Duration").Text = $"{durationMs} ms"
        _statusBarValues("Tags Read").Text = (tagsReadCount - failedReadCount).ToString()
        _statusBarValues("Failed Reads").Text = failedReadCount.ToString()

    End Sub

    Private Sub PollingEngine_PollingError(ex As Exception)

        If InvokeRequired Then
            Invoke(Sub() PollingEngine_PollingError(ex))
            Return
        End If

        _loggingService.LogError($"Polling cycle failed: {ex.Message}", "PLCMonitorPollingService")

    End Sub

    ' Sprint 3.2: the exact empty-state message for wherever the PLC ->
    ' Runtime Ready Tags -> Data Block -> Tags pipeline is currently empty.
    Private Function ResolveEmptyStateMessage(runtimeReadyTags As List(Of Tag)) As String

        If Not ResolveCurrentPlcId().HasValue Then
            Return "No PLC selected."
        End If

        If runtimeReadyTags.Count = 0 Then
            Return "No runtime tags assigned to this PLC."
        End If

        If cmbDataBlock.Items.Count = 0 Then
            Return "No Data Blocks available."
        End If

        Return "No tags in this Data Block."

    End Function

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
        _pollingEngine.TryGetLastValue(tag.Id, value)
        lblCurrentValueValue.Text = FormatTagValue(tag, value)

    End Sub

    ' Sprint 3.3A: the "which datatypes are supported" question moved to
    ' WriteEngine.IsSupportedDataType - the same allow-list Sprint 3.3
    ' defined here is now shared with every other writer instead of kept as
    ' a private copy.
    ' Sprint 3.3: the one place every precondition from the ERROR HANDLING
    ' section is checked, in the same order the READ/WRITE FLOW diagrams
    ' resolve them (PLC -> Tag -> Address -> connection -> datatype) -
    ' shared by both Read and Write so neither can drift out of sync with
    ' the other's validation. Resolves the Tag exactly once (via
    ' ResolveSelectedWriteTag(), an in-memory scan of the already-loaded
    ' _writeTags list - no repository query here) and returns that same
    ' object for the caller to act on; every other check operates on
    ' fields already sitting on it.
    Private Function ValidateCommunicationPreconditions(ByRef errorMessage As String) As Tag

        If Not ResolveCurrentPlcId().HasValue Then
            errorMessage = LocalizationService.Instance.Translate(StringKeys.MsgNoPlcSelected)
            Return Nothing
        End If

        Dim tag As Tag = ResolveSelectedWriteTag()

        If tag Is Nothing Then
            errorMessage = LocalizationService.Instance.Translate(StringKeys.MsgNoTagSelected)
            Return Nothing
        End If

        If String.IsNullOrWhiteSpace(tag.Address) Then
            errorMessage = LocalizationService.Instance.Translate(StringKeys.MsgTagHasNoRuntimeAddress)
            Return Nothing
        End If

        If Not ActivePlcService.IsConnected Then
            errorMessage = LocalizationService.Instance.Translate(StringKeys.MsgPlcNotConnected)
            Return Nothing
        End If

        If Not _writeEngine.IsSupportedDataType(tag.DataType) Then
            errorMessage = LocalizationService.Instance.Translate(StringKeys.MsgDataTypeNotSupported)
            Return Nothing
        End If

        errorMessage = Nothing
        Return tag

    End Function

    ' Selected Tag -> lookup TagRepository (via the freshly-fetched
    ' _writeTags list, never a cached address) -> Address/DataType ->
    ' ReadEngine.ReadAsync(...) -> display. A single-tag read, distinct from
    ' btnRead_Click's bulk grid refresh. Sprint 3.4: no longer calls
    ' PLCService.ReadTag directly - ReadEngine is the only caller now, the
    ' same execution/validation path Bulk Read and the post-Write confirm
    ' read below also use.
    Private Async Sub btnReadTag_Click(sender As Object, e As EventArgs) Handles btnReadTag.Click

        lblValidationFeedback.Text = ""

        Dim errorMessage As String = Nothing
        Dim targetTag As Tag = ValidateCommunicationPreconditions(errorMessage)

        If targetTag Is Nothing Then
            lblValidationFeedback.Text = errorMessage
            Return
        End If

        btnReadTag.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Reading tag...")

        ' Resolved here, on the UI thread, for the same reason as
        ' btnRead_Click - see the comment there.
        Dim activeService As PLCService = ActivePlcService

        Try

            Dim result As ReadResult = Await _readEngine.ReadAsync(activeService, targetTag)

            If Not result.Success Then

                _loggingService.LogError($"Tag read failed: {targetTag.Name} - {result.ErrorMessage}", "PLCService")
                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgReadErrorPrefix) & result.ErrorMessage)

            Else

                _pollingEngine.RecordValue(targetTag.Id, result.Value)
                lblCurrentValueValue.Text = FormatTagValue(targetTag, result.Value)
                UpdateGridValues()

            End If

        Catch ex As Exception

            _loggingService.LogError($"Tag read failed: {targetTag.Name} - {ex.Message}", "PLCService")
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgReadErrorPrefix) & ex.Message)

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnReadTag.Enabled = ActivePlcService.IsConnected

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Read
    ' -----------------------------------------------------------------

    Private Async Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click

        If Not ActivePlcService.IsConnected Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcNotConnected))
            Return

        End If

        btnRead.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Reading PLC data...")

        ' PLC Monitor / PLC Manager Connection Sync fix: ActivePlcService
        ' resolves via ResolveCurrentPlcId(), which reads the cmbPlc
        ' selection - must be resolved here on the UI thread, before
        ' calling ExecuteReadTaskAsync.
        Dim activeService As PLCService = ActivePlcService

        Try

            ' Sprint 3.5B: no outer Task.Run needed anymore -
            ' ExecuteReadTaskAsync properly awaits everything it does
            ' (including its own internal Task.Run for the one remaining
            ' synchronous PLCService call), so calling it directly from the
            ' UI thread via Await no longer blocks.
            Await ExecuteReadTaskAsync(activeService)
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

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnRead.Enabled = ActivePlcService.IsConnected

        End Try

    End Sub

    ' PLCTags.All (Services/PLCTags.vb) is a separate, fixed 10-address list
    ' unrelated to Tag Manager/TagRepository - kept here unchanged only
    ' because the alarm system (CheckForAlarms) is keyed off it and this
    ' task's scope explicitly excludes modifying the alarm system. The Read
    ' grid itself no longer displays anything from this list - see
    ' ReadDynamicTagValuesAsync below for the repository-driven values it
    ' actually shows.
    ' Sprint 3.5B: Async Connection & UI Freeze Fix. ExecuteReadTask ->
    ' ExecuteReadTaskAsync - callable directly from the UI thread via Await,
    ' with no outer Task.Run needed at any call site, because this method now
    ' offloads its own one remaining synchronous PLCService call
    ' (ReadAllTags(PLCTags.All), the legacy fixed-list read - untouched,
    ' still required by ExecuteAlarmTask) via Task.Run itself, and
    ' ReadDynamicTagValuesAsync below properly awaits ReadEngine.ReadManyAsync
    ' instead of blocking on it.
    Private Async Function ExecuteReadTaskAsync(service As PLCService) As Task

        Await Task.Run(Sub() service.ReadAllTags(PLCTags.All))

        Await ReadDynamicTagValuesAsync(service)

    End Function

    Private Sub ExecuteAlarmTask()

        _plcService.alarmService.CheckForAlarms(PLCTags.All)

    End Sub

    ' Sprint 3.5B: ReadDynamicTagValues -> ReadDynamicTagValuesAsync. This was
    ' the exact line the Sprint 3.7 timing investigation caught the UI thread
    ' frozen inside - GetAwaiter().GetResult() blocked the calling thread
    ' until every tag had been read one at a time. Now properly awaited:
    ' ReadEngine.ReadManyAsync still reads strictly sequentially internally
    ' (no Parallel.ForEach/Task.WhenAll - unchanged), it just no longer
    ' blocks whichever thread called this while doing so. Safe to call
    ' directly from the UI thread now; no longer requires an outer
    ' background thread the way the old comment here described.
    Private Async Function ReadDynamicTagValuesAsync(service As PLCService) As Task

        Dim results As List(Of ReadResult) = Await _readEngine.ReadManyAsync(service, _currentReadTags)

        For Each result As ReadResult In results
            _pollingEngine.RecordValue(result.Tag.Id, If(result.Success, result.Value, Nothing))
        Next

    End Function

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
            _pollingEngine.TryGetLastValue(selectedTag.Id, value)
            lblCurrentValueValue.Text = FormatTagValue(selectedTag, value)

        End If

    End Sub

    ' Sprint 3.5B: ReadPLCData -> ReadPLCDataAsync, awaited by both callers
    ' (ConnectToPLC's first post-connect read, and btnRead_Click's manual
    ' Bulk Read). ExecuteAlarmTask is left as a plain synchronous call
    ' (unchanged, per this sprint's scope - Alarm system not modified): it
    ' is CPU-only (evaluates values ExecuteReadTaskAsync already read into
    ' PLCTags.All, no PLC I/O of its own), so it was never the blocking
    ' operation and doesn't need offloading.
    Private Async Function ReadPLCDataAsync() As Task

        Try

            Await ExecuteReadTaskAsync(ActivePlcService)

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

    End Function

    ' -----------------------------------------------------------------
    ' Write
    ' -----------------------------------------------------------------

    ' Sprint 3.3A: "Validate value according to DataType" and the actual
    ' PLC write both moved into WriteEngine - IsSupportedDataType/
    ' TryValidateWriteValue/ParseBooleanValue and the direct
    ' activeService.WriteTag(...) call this method used to make (Sprint
    ' 3.3) are gone from here; this page only ever calls
    ' _writeEngine.WriteAsync now, exactly as Batch Write/Watch Write/
    ' RetryPolicyService do.
    '
    ' WRITE FLOW: Selected Tag -> Resolve Address -> Resolve DataType ->
    ' Validate New Value -> WriteEngine.WriteAsync (validates, then calls
    ' PLCService.WriteTag synchronously) -> Immediately perform Read() ->
    ' Refresh Current Value. The confirm-Read below is unchanged from
    ' Sprint 3.3 - it is deliberately NOT part of WriteEngine (see Sprint
    ' 3.3A's report for why Read stayed out of the write pipeline).
    Private Async Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        lblValidationFeedback.Text = ""

        Dim errorMessage As String = Nothing
        Dim targetTag As Tag = ValidateCommunicationPreconditions(errorMessage)

        If targetTag Is Nothing Then
            lblValidationFeedback.Text = errorMessage
            Return
        End If

        If String.IsNullOrWhiteSpace(txtWriteValue.Text) Then

            lblValidationFeedback.Text = LocalizationService.Instance.Translate(StringKeys.MsgEnterValue)
            Return

        End If

        btnWrite.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Writing value to PLC...")

        ' Resolved here, on the UI thread, for the same reason as
        ' btnRead_Click - see the comment there.
        Dim activeService As PLCService = ActivePlcService

        Try

            Dim writeResult As WriteResult = Await _writeEngine.WriteAsync(activeService, targetTag, txtWriteValue.Text.Trim())

            If Not writeResult.Success Then

                lblValidationFeedback.Text = writeResult.ErrorMessage
                Return

            End If

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWriteSuccessful))

            ' Do not trust the written value - always confirm from PLC,
            ' immediately, not on the next Auto Refresh. Sprint 3.4: goes
            ' through ReadEngine like every other read in this page now; a
            ' failed confirm-read is rethrown so it is handled by the same
            ' Catch block below exactly as the old direct ReadTag call's
            ' exception was.
            Dim confirmResult As ReadResult = Await _readEngine.ReadAsync(activeService, targetTag)

            If Not confirmResult.Success Then
                Throw New Exception(confirmResult.ErrorMessage)
            End If

            _pollingEngine.RecordValue(targetTag.Id, confirmResult.Value)
            lblCurrentValueValue.Text = FormatTagValue(targetTag, confirmResult.Value)
            UpdateGridValues()

        Catch ex As Exception

            _loggingService.LogException(ex, "PLCService")
            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgWriteErrorPrefix) & ex.Message)

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)
            btnWrite.Enabled = ActivePlcService.IsConnected

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Connect / Disconnect
    ' -----------------------------------------------------------------

    Private Async Function ConnectToPLC() As Task

        If ActivePlcService.IsConnected Then

            MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcAlreadyConnected))
            Return

        End If

        Dim selectedPlc As PLCConfiguration = ResolveSelectedPlc()

        If selectedPlc Is Nothing Then
            Return
        End If

        Dim cpu As CpuType = PLCService.ParseCpuType(selectedPlc.CpuType)

        ' Sprint 23.3: ConnectionTimeoutMs now comes from
        ' _communicationSettingsService, not PLCSettings.
        ' CommunicationTimeoutMs - EnableKeepAlive is untouched.
        Dim connectionTimeoutMs As Integer = _communicationSettingsService.CurrentSettings.ConnectionTimeoutMs
        Dim enableKeepAlive As Boolean = _settingsService.Load().EnableKeepAlive

        ' Sprint 3.5B: "Show Connecting..." - btnConnect is disabled and a
        ' busy overlay shown for the whole sequence below (Connect -> first
        ' repository read), the same UserExperienceService overlay
        ' btnReadTag_Click/btnWrite_Click/btnRead_Click already use elsewhere
        ' on this page, reused here rather than a new mechanism.
        btnConnect.Enabled = False
        UserExperienceService.Instance.ShowBusyOverlay(Me, "Connecting to PLC...")

        Try

            ' Task.Run so a slow/unreachable PLC can't freeze the UI thread -
            ' same fix as Form1.ConnectToPLC.
            Dim connected As Boolean =
            Await Task.Run(
                Function()
                    Dim result As Boolean = _plcService.Connect(
                        cpu,
                        selectedPlc.IPAddress,
                        selectedPlc.Rack,
                        selectedPlc.Slot,
                        connectionTimeoutMs,
                        enableKeepAlive)
                    Return result
                End Function)

            If connected Then

                ' PLC Monitor / PLC Manager Connection Sync fix: registers
                ' this page's own, already-connected _plcService with the
                ' shared PLCConnectionManager so PLCManagerControl and
                ' anything else observing PLCConnectionManager.Connected sees
                ' this connection immediately, without opening a second
                ' connection to the PLC. New Architecture Task: selectedPlc
                ' is always an existing, already-saved PLCConfiguration now
                ' (chosen from cmbPlc) - there is no more ad-hoc/unsaved IP to
                ' conjure a configuration for.
                '
                ' Sprint 3.5B: RegisterExternalConnection raises
                ' PLCConnectionManager.Connected synchronously (still on this
                ' UI thread, since we're past the Await above), which
                ' ConnectionManager_Connected handles by calling
                ' UpdateConnectionButtons(True) + RefreshTagBindings() exactly
                ' once. This method used to call that same pair a second time
                ' immediately afterward - the Sprint 3.7 investigation traced
                ' that duplicate rebuild directly. It is not repeated here
                ' anymore; RegisterExternalConnection is the single owner of
                ' both for this success path.
                _connectionManager.RegisterExternalConnection(selectedPlc.Id, _plcService)

                Await ReadPLCDataAsync()

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcConnectedSuccessfully))

            Else

                UpdateConnectionButtons(False)

                _loggingService.LogError("PLC connection failed.", "PLCService")

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.MsgPlcConnectionFailed))

            End If

        Finally

            UserExperienceService.Instance.HideBusyOverlay(Me)

            ' Defensive re-sync matching UpdateConnectionButtons' own rule -
            ' guarantees btnConnect ends up in the right state even if an
            ' unexpected exception skipped both branches above (UpdateConnectionButtons
            ' itself already covers the two branches' normal outcomes).
            btnConnect.Enabled = Not ActivePlcService.IsConnected AndAlso ResolveSelectedPlc() IsNot Nothing

        End Try

    End Function

    ' New Architecture Task: manual IP/Rack/Slot entry is gone, so the only
    ' thing left to validate before connecting is that a PLC is actually
    ' selected in cmbPlc.
    Private Function ValidateSettings() As Boolean

        If ResolveSelectedPlc() Is Nothing Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.MsgSelectPlc),
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            cmbPlc.Focus()
            Return False

        End If

        Return True

    End Function

    Private Async Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        If Not ValidateSettings() Then
            Return
        End If

        Dim selectedPlc As PLCConfiguration = ResolveSelectedPlc()
        Dim currentSettings = _settingsService.Load()

        ' Still saved into the legacy single-PLC PLCSettings object - Form1's
        ' AttemptAutomaticReconnect (unchanged, out of this task's scope)
        ' reads exactly these fields to reconnect the shared plcService this
        ' page also reads/writes through after an unexpected drop.
        Dim settings As New PLCSettings With {
    .IpAddress = selectedPlc.IPAddress,
    .Rack = selectedPlc.Rack,
    .Slot = selectedPlc.Slot,
    .CpuType = selectedPlc.CpuType,
    .PollingInterval = currentSettings.PollingInterval
}

        _settingsService.Save(settings)
        _loggingService.LogInfo("Settings changed.", "SettingsService")

        Await ConnectToPLC()

    End Sub

    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True)

        Try

            If ActivePlcService.IsConnected Then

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

                ' PLC Monitor / PLC Manager Connection Sync fix: if the
                ' active connection for this PLC is tracked by
                ' PLCConnectionManager - whether registered here by
                ' ConnectToPLC, or connected directly from PLC Manager -
                ' disconnecting through it closes that same PLCService and
                ' raises Disconnected so PLC Manager updates immediately.
                ' Falls back to the direct call if nothing is tracked for the
                ' selected PLC (e.g. cmbPlc's selection changed after
                ' connecting, or nothing is selected).
                Dim plcId As Guid? = ResolveCurrentPlcId()

                If plcId.HasValue AndAlso _connectionManager.IsConnected(plcId.Value) Then
                    _connectionManager.Disconnect(plcId.Value)
                Else
                    _plcService.Disconnect()
                End If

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
