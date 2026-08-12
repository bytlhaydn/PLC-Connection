Imports S7.Net

Public Class SettingsControl

    Private ReadOnly _settingsService As SettingsService
    Private ReadOnly _plcService As PLCService
    Private ReadOnly _pollingService As PollingService

    ' Sprint 13.7: needed only so the temporary "Import from TIA" button
    ' can call TIAProjectService.ImportDataBlockMembers(repository) - this
    ' control never reads or writes tags any other way.
    Private ReadOnly _tagRepository As TagRepository

    ' Sprint 13.9: needed only so "Execute Synchronization" can refresh
    ' the Tag Manager page's grid afterward, by calling its existing
    ' (now Public) PopulateFromRepository() - no new refresh method.
    Private ReadOnly _tagManagerPage As TagManagerControl

    ' Backs the Test TIA Connection / Open TIA Project / Close Project /
    ' Browse / Import / Synchronization buttons below. Tag Manager TIA
    ' Integration Task: this is no longer this control's own private
    ' instance (it used to construct its own New TIAProjectService() here) -
    ' it is now the single shared instance Form1 owns and also hands to
    ' WatchModeService and TagManagerControl, so "a project is already
    ' open" means the same thing whether it was opened from here or from
    ' Tag Manager's own "Import from TIA Portal" menu item, and there is
    ' only ever one TiaPortal process for the whole application.
    Private ReadOnly _tiaProjectService As TIAProjectService

    Private _loadedSettings As PLCSettings

    ' Former "App Settings" window content: every category
    ' Forms/SettingsForm.vb used to show in its own separate modal window
    ' now lives here instead, as an embedded category nav mirroring that
    ' Form's own BuildCategories/ShowCategory/ApplyActivePage shape almost
    ' exactly (see BuildCategories below) - "Connection" (this page's own
    ' original PLC settings, untouched) and "TIA Integration" (the
    ' diagnostic buttons below, untouched) are simply two more categories
    ' alongside General/Polling/Communication/Logging/Database/Backup/
    ' Theme/Language/About.
    Private ReadOnly _databaseManager As DatabaseManager
    Private ReadOnly _logFileService As LogFileService
    Private ReadOnly _pollingSettingsService As PollingSettingsService
    Private ReadOnly _communicationSettingsService As CommunicationSettingsService
    Private ReadOnly _loggingSettingsService As LoggingSettingsService
    Private ReadOnly _databaseSettingsService As DatabaseSettingsService
    Private ReadOnly _backupService As BackupService
    Private ReadOnly _themeSettingsService As ThemeSettingsService
    Private ReadOnly _languageSettingsService As LanguageSettingsService

    Private ReadOnly _categories As New List(Of (Name As String, TranslationKey As String, Icon As IconType, Page As Control))
    Private ReadOnly _navLabels As New Dictionary(Of String, Label)
    Private _activeCategoryName As String

    Public Sub New(
        settingsService As SettingsService,
        plcService As PLCService,
        pollingService As PollingService,
        tagRepository As TagRepository,
        tagManagerPage As TagManagerControl,
        databaseManager As DatabaseManager,
        logFileService As LogFileService,
        pollingSettingsService As PollingSettingsService,
        communicationSettingsService As CommunicationSettingsService,
        loggingSettingsService As LoggingSettingsService,
        databaseSettingsService As DatabaseSettingsService,
        backupService As BackupService,
        themeSettingsService As ThemeSettingsService,
        languageSettingsService As LanguageSettingsService,
        tiaProjectService As TIAProjectService)

        InitializeComponent()

        _settingsService = settingsService
        _plcService = plcService
        _pollingService = pollingService
        _tagRepository = tagRepository
        _tagManagerPage = tagManagerPage
        _databaseManager = databaseManager
        _logFileService = logFileService
        _pollingSettingsService = pollingSettingsService
        _communicationSettingsService = communicationSettingsService
        _loggingSettingsService = loggingSettingsService
        _databaseSettingsService = databaseSettingsService
        _backupService = backupService
        _themeSettingsService = themeSettingsService
        _languageSettingsService = languageSettingsService
        _tiaProjectService = tiaProjectService

        cmbCpuType.Items.Clear()
        cmbCpuType.Items.Add("S7-1200")
        cmbCpuType.Items.Add("S7-1500")

        BuildCategories()

        If _categories.Count > 0 Then
            ShowCategory(_categories(0))
        End If

        ' Sprint 31.3: page is never disposed (docked/undocked like every
        ' other page), so a permanent ThemeChanged subscription is safe.
        ApplyIcons()
        AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged

        LoadSettingsIntoForm()

        ' This page is built once and Docked in/out of pnlContent by
        ' Form1.LoadPage rather than being reconstructed per visit, so
        ' reload from disk each time it's actually shown to the user.
        AddHandler Me.VisibleChanged, AddressOf SettingsControl_VisibleChanged

    End Sub

    ' -----------------------------------------------------------------
    ' Category navigation (former App Settings window content)
    ' -----------------------------------------------------------------

    ' Builds every category's page up front, exactly like SettingsForm.
    ' BuildCategories - a failure surfaces once, at construction time, and
    ' never takes down this whole page (see AddCategory's Try/Catch).
    ' "Connection"/"TIA Integration" wrap the pre-existing Designer panels
    ' (pnlConnectionCategory/pnlTiaCategory) instead of constructing a new
    ' UserControl - everything inside them (fields, event handlers,
    ' Save/Apply/Cancel/Restore Defaults, the 10 TIA buttons) is completely
    ' unchanged, just no longer parented directly on Me.
    Private Sub BuildCategories()

        AddCategory("Connection", "SetCtlGrpConnection", IconType.PlcConnect, Function() pnlConnectionCategory)
        AddCategory("General", StringKeys.CatGeneral, IconType.SettingsGear, Function() New GeneralSettingsControl(_databaseManager, _logFileService))
        AddCategory("Polling", StringKeys.CatPolling, IconType.ActionRefresh, Function() New PollingSettingsControl(_pollingSettingsService))
        AddCategory("Communication", StringKeys.CatCommunication, IconType.SettingsCommunication, Function() New CommunicationSettingsControl(_communicationSettingsService))
        AddCategory("Logging", StringKeys.CatLogging, IconType.NavLogs, Function() New LoggingSettingsControl(_loggingSettingsService))
        AddCategory("Database", StringKeys.CatDatabase, IconType.SettingsDatabase, Function() New DatabaseSettingsControl(_databaseSettingsService))
        AddCategory("Backup", StringKeys.CatBackup, IconType.ActionSave, Function() New BackupSettingsControl(_backupService))
        AddCategory("Theme", StringKeys.CatTheme, IconType.SettingsTheme, Function() New ThemeSettingsControl(_themeSettingsService))
        AddCategory("Language", StringKeys.CatLanguage, IconType.SettingsLanguage, Function() New LanguageSettingsControl(_languageSettingsService))
        AddCategory("About", StringKeys.CatAbout, IconType.MenuAbout, Function() New AboutSettingsControl())
        AddCategory("TIA Integration", "SetCtlCatTia", IconType.PlcDevice, Function() pnlTiaCategory)

        ' Reverse-add for Dock = Top: the same "last-added ends up
        ' outermost/closest to the edge" convention already used
        ' throughout this app (Form1.pnlMenu, SettingsForm.pnlSettingsNav),
        ' so the categories still read top-to-bottom in the order
        ' AddCategory was called above.
        For i As Integer = _categories.Count - 1 To 0 Step -1

            Dim category = _categories(i)
            Dim navLabel As Label = BuildNavLabel(category.Name, category.TranslationKey, category.Icon, Sub(s As Object, e As EventArgs) ShowCategory(category))

            pnlCategoryNav.Controls.Add(navLabel)
            _navLabels(category.Name) = navLabel

        Next

    End Sub

    Private Sub AddCategory(name As String, translationKey As String, icon As IconType, pageFactory As Func(Of Control))

        Dim page As Control

        Try

            page = pageFactory()

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "SettingsControl")
            page = BuildFailedCategoryPlaceholder()

        End Try

        _categories.Add((name, translationKey, icon, page))

    End Sub

    Private Shared Function BuildFailedCategoryPlaceholder() As UserControl

        Dim placeholder As New UserControl()

        placeholder.Controls.Add(New Label With {
            .Text = "This page could not be loaded.",
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 11.0F),
            .ForeColor = Color.Gray
        })

        Return placeholder

    End Function

    ' Same nav-button styling Form1.pnlMenu/SettingsForm.pnlSettingsNav
    ' already use, plus one procedurally-drawn icon per category (Form1's
    ' own SetupResponsiveMenu technique: a PictureBox sitting on top of the
    ' Label, forwarding its Click to the same handler so it never swallows
    ' a click the Label would otherwise have received).
    Private Function BuildNavLabel(name As String, translationKey As String, icon As IconType, clickHandler As EventHandler) As Label

        Dim navLabel As New Label With {
            .Text = name,
            .Tag = translationKey,
            .Dock = DockStyle.Top,
            .BackColor = Color.FromArgb(45, 45, 48),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10.0F),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Padding = New Padding(52, 15, 0, 0),
            .Height = 46,
            .Name = "nav_" & name
        }

        AddHandler navLabel.Click, clickHandler

        Dim iconOptions As New IconOptions With {.Size = IconSize.Size20, .TintColor = Color.White}

        Dim iconBox As New PictureBox() With {
            .Image = IconService.Instance.GetIcon(icon, iconOptions),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .Size = New Size(20, 20),
            .BackColor = Color.Transparent,
            .Location = New Point(18, 13),
            .Cursor = Cursors.Hand
        }

        ' Sits on top of the Label and would otherwise swallow clicks that
        ' land on it - forwarded to the same handler, mirroring Form1.
        ' SetupResponsiveMenu's identical fix for its own nav icons.
        AddHandler iconBox.Click, clickHandler

        navLabel.Controls.Add(iconBox)

        Return navLabel

    End Function

    ' Mirrors SettingsForm.ShowCategory almost exactly, just targeting
    ' pnlCategoryPageHost (between the always-present lblCategoryTitle/
    ' pnlCategoryFooter) instead of a whole content Panel, and additionally
    ' restyling the nav Label selection highlight.
    Private Sub ShowCategory(category As (Name As String, TranslationKey As String, Icon As IconType, Page As Control))

        _activeCategoryName = category.Name
        lblCategoryTitle.Text = category.Name
        lblCategoryTitle.Tag = category.TranslationKey

        Dim isSettingsPage As Boolean = TypeOf category.Page Is ISettingsPage
        pnlCategoryFooter.Visible = isSettingsPage
        lblCategoryStatus.Text = String.Empty

        If Not pnlCategoryPageHost.Controls.Contains(category.Page) Then

            pnlCategoryPageHost.SuspendLayout()

            pnlCategoryPageHost.Controls.Clear()
            category.Page.Dock = DockStyle.Fill
            pnlCategoryPageHost.Controls.Add(category.Page)

            pnlCategoryPageHost.ResumeLayout()

        End If

        ' Sprint 24.1/24.2 equivalents: catches this page up to the current
        ' theme/language the moment it is shown - it may have been built
        ' (AddCategory, above) before the most recent theme/language
        ' change, while detached from any visible window.
        ThemeService.Instance.ApplyThemeToControl(category.Page)
        LocalizationService.Instance.ApplyLanguageToControl(category.Page)

        HighlightActiveNavLabel()

    End Sub

    Private Sub HighlightActiveNavLabel()

        For Each pair In _navLabels

            pair.Value.BackColor = If(pair.Key = _activeCategoryName, Color.RoyalBlue, Color.FromArgb(45, 45, 48))

        Next

    End Sub

    Private Function FindCategory(name As String) As (Name As String, TranslationKey As String, Icon As IconType, Page As Control)?

        For Each category In _categories

            If category.Name = name Then
                Return category
            End If

        Next

        Return Nothing

    End Function

    ' The single "Apply" button in pnlCategoryFooter acts on whichever
    ' category is currently displayed - mirrors SettingsForm.
    ' ApplyActivePage()'s validate-then-apply shape exactly, just reading
    ' _activeCategoryName instead of a captured _activePage field.
    Private Sub btnCategoryApply_Click(sender As Object, e As EventArgs) Handles btnCategoryApply.Click

        Dim current = FindCategory(_activeCategoryName)

        If Not current.HasValue Then Return

        Dim page = TryCast(current.Value.Page, ISettingsPage)

        If page Is Nothing Then Return

        Dim errors As List(Of String) = page.ValidateChanges()

        If errors.Count > 0 Then

            lblCategoryStatus.Text = String.Join(" ", errors)
            lblCategoryStatus.ForeColor = Color.Firebrick
            Return

        End If

        page.ApplyChanges()

        lblCategoryStatus.Text = LocalizationService.Instance.Translate(StringKeys.StatusSuccessfulPrefix) & current.Value.Name
        lblCategoryStatus.ForeColor = Color.SeaGreen

    End Sub

    Private Sub ApplyIcons()

        Dim dpiScale As Single = Me.DeviceDpi / 96.0F
        IconService.Instance.ApplyToButton(btnSave, IconType.ActionSave, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnApply, IconType.SettingsGear, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnCancel, IconType.ActionCancel, IconSize.Size20, dpiScale)
        IconService.Instance.ApplyToButton(btnTestConnection, IconType.PlcConnect, IconSize.Size20, dpiScale)

    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)

        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ApplyIcons()

    End Sub

    Private Sub SettingsControl_VisibleChanged(sender As Object, e As EventArgs)

        If Me.Visible Then

            LoadSettingsIntoForm()

            ' Re-syncs whichever category currently happens to be on
            ' screen - the same staleness SettingsForm.ShowCategory's own
            ' explicit Apply*ToControl calls exist to close, since this
            ' page (and every category page it holds) stays alive and
            ' attached even while Form1 has a different page docked.
            Dim current = FindCategory(_activeCategoryName)

            If current.HasValue Then
                ThemeService.Instance.ApplyThemeToControl(current.Value.Page)
                LocalizationService.Instance.ApplyLanguageToControl(current.Value.Page)
            End If

        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Load / populate
    ' -----------------------------------------------------------------

    Private Sub LoadSettingsIntoForm()

        _loadedSettings = _settingsService.Load()

        ApplySettingsToControls(_loadedSettings)

        SetStatusMessage("Settings loaded.", Color.DimGray)

        RefreshConnectionPreview()

    End Sub

    Private Sub ApplySettingsToControls(settings As PLCSettings)

        txtIpAddress.Text = settings.IpAddress
        cmbCpuType.SelectedItem = If(settings.CpuType = "S71500", "S7-1500", "S7-1200")
        numRack.Value = Math.Min(numRack.Maximum, Math.Max(numRack.Minimum, settings.Rack))
        numSlot.Value = Math.Min(numSlot.Maximum, Math.Max(numSlot.Minimum, settings.Slot))
        numTimeout.Value = Math.Min(numTimeout.Maximum, Math.Max(numTimeout.Minimum, settings.CommunicationTimeoutMs))
        numPollingInterval.Value = Math.Min(numPollingInterval.Maximum, Math.Max(numPollingInterval.Minimum, settings.PollingInterval))

        chkAutoConnect.Checked = settings.AutoConnectOnStartup
        chkReconnectAutomatically.Checked = settings.ReconnectAutomatically

        chkPingBeforeConnecting.Checked = settings.PingBeforeConnecting
        numMaxReconnectAttempts.Value = Math.Min(numMaxReconnectAttempts.Maximum, Math.Max(numMaxReconnectAttempts.Minimum, settings.MaxReconnectAttempts))
        numReconnectDelay.Value = Math.Min(numReconnectDelay.Maximum, Math.Max(numReconnectDelay.Minimum, settings.ReconnectDelaySeconds))
        chkEnableKeepAlive.Checked = settings.EnableKeepAlive

        numMaxLogEntries.Value = Math.Min(numMaxLogEntries.Maximum, Math.Max(numMaxLogEntries.Minimum, settings.MaxLogEntries))
        numMaxAlarmHistory.Value = Math.Min(numMaxAlarmHistory.Maximum, Math.Max(numMaxAlarmHistory.Minimum, settings.MaxAlarmHistory))
        chkConfirmBeforeDisconnect.Checked = settings.ConfirmBeforeDisconnect

    End Sub

    ' -----------------------------------------------------------------
    ' Validation
    ' -----------------------------------------------------------------

    Private Function TryValidate(ByRef errorMessage As String) As Boolean

        Dim ip As Net.IPAddress = Nothing

        If String.IsNullOrWhiteSpace(txtIpAddress.Text) OrElse
           Not Net.IPAddress.TryParse(txtIpAddress.Text.Trim(), ip) Then

            errorMessage = "IP Address is not a valid address."
            Return False

        End If

        If numRack.Value < 0 Then
            errorMessage = "Rack must be 0 or greater."
            Return False
        End If

        If numSlot.Value < 0 Then
            errorMessage = "Slot must be 0 or greater."
            Return False
        End If

        If numPollingInterval.Value < 100 Then
            errorMessage = "Polling Interval must be at least 100 ms."
            Return False
        End If

        If numTimeout.Value <= 0 Then
            errorMessage = "Communication Timeout must be greater than 0 ms."
            Return False
        End If

        errorMessage = Nothing
        Return True

    End Function

    ' -----------------------------------------------------------------
    ' Build a PLCSettings from the current form values
    ' -----------------------------------------------------------------

    Private Function BuildSettingsFromControls() As PLCSettings

        Return New PLCSettings With {
            .IpAddress = txtIpAddress.Text.Trim(),
            .CpuType = If(cmbCpuType.SelectedItem?.ToString() = "S7-1500", "S71500", "S71200"),
            .Rack = CInt(numRack.Value),
            .Slot = CInt(numSlot.Value),
            .CommunicationTimeoutMs = CInt(numTimeout.Value),
            .PollingInterval = CInt(numPollingInterval.Value),
            .AutoConnectOnStartup = chkAutoConnect.Checked,
            .ReconnectAutomatically = chkReconnectAutomatically.Checked,
            .PingBeforeConnecting = chkPingBeforeConnecting.Checked,
            .MaxReconnectAttempts = CInt(numMaxReconnectAttempts.Value),
            .ReconnectDelaySeconds = CInt(numReconnectDelay.Value),
            .EnableKeepAlive = chkEnableKeepAlive.Checked,
            .MaxLogEntries = CInt(numMaxLogEntries.Value),
            .MaxAlarmHistory = CInt(numMaxAlarmHistory.Value),
            .ConfirmBeforeDisconnect = chkConfirmBeforeDisconnect.Checked
        }

    End Function

    Private Function CommunicationSettingsChanged(newSettings As PLCSettings) As Boolean

        If _loadedSettings Is Nothing Then Return False

        Return _loadedSettings.IpAddress <> newSettings.IpAddress OrElse
               _loadedSettings.CpuType <> newSettings.CpuType OrElse
               _loadedSettings.Rack <> newSettings.Rack OrElse
               _loadedSettings.Slot <> newSettings.Slot OrElse
               _loadedSettings.CommunicationTimeoutMs <> newSettings.CommunicationTimeoutMs OrElse
               _loadedSettings.EnableKeepAlive <> newSettings.EnableKeepAlive

    End Function

    ' -----------------------------------------------------------------
    ' Applying safe, already-existing live settings (Polling Interval only -
    ' everything else here is new configuration that isn't consumed by
    ' polling/alarm/logging logic yet, and wiring that up is out of scope
    ' for "only improve the Settings page").
    ' -----------------------------------------------------------------

    Private Sub ApplyLiveSettings(settings As PLCSettings)

        _pollingService.Interval = settings.PollingInterval

    End Sub

    ' -----------------------------------------------------------------
    ' Save / Apply / Cancel / Restore Defaults
    ' -----------------------------------------------------------------

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            SetStatusMessage($"Cannot save: {errorMessage}", Color.Firebrick)
            Return
        End If

        Dim newSettings As PLCSettings = BuildSettingsFromControls()
        Dim commsChanged As Boolean = CommunicationSettingsChanged(newSettings)
        Dim wasConnected As Boolean = _plcService.IsConnected

        _settingsService.Save(newSettings)
        _loadedSettings = newSettings

        Dim applyNow As DialogResult = MessageBox.Show(
            LocalizationService.Instance.Translate(StringKeys.SetCtlApplySettingsBody),
            LocalizationService.Instance.Translate(StringKeys.SetCtlApplySettingsTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If applyNow = DialogResult.Yes Then
            ApplyLiveSettings(newSettings)
        End If

        If commsChanged AndAlso wasConnected Then

            SetStatusMessage(
                "Settings saved. Communication settings changed while connected - " &
                "disconnect and reconnect for the new values to take effect.",
                Color.DarkOrange)

        Else

            SetStatusMessage("Settings saved successfully.", Color.SeaGreen)

        End If

        RefreshConnectionPreview()

    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            SetStatusMessage($"Cannot apply: {errorMessage}", Color.Firebrick)
            Return
        End If

        Dim newSettings As PLCSettings = BuildSettingsFromControls()
        Dim commsChanged As Boolean = CommunicationSettingsChanged(newSettings)
        Dim wasConnected As Boolean = _plcService.IsConnected

        _settingsService.Save(newSettings)
        _loadedSettings = newSettings

        ApplyLiveSettings(newSettings)

        If commsChanged AndAlso wasConnected Then

            SetStatusMessage(
                "Settings applied. Communication settings changed while connected - " &
                "disconnect and reconnect for the new values to take effect.",
                Color.DarkOrange)

        Else

            SetStatusMessage("Settings applied.", Color.SeaGreen)

        End If

        RefreshConnectionPreview()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        ApplySettingsToControls(_loadedSettings)

        SetStatusMessage(LocalizationService.Instance.Translate(StringKeys.StatusChangesDiscarded), Color.DimGray)

        lblTestConnectionResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusNotTestedYet)
        lblTestConnectionResult.ForeColor = SystemColors.ControlText

    End Sub

    Private Sub btnRestoreDefaults_Click(sender As Object, e As EventArgs) Handles btnRestoreDefaults.Click

        ApplySettingsToControls(New PLCSettings With {
            .IpAddress = "192.168.1.10",
            .CpuType = "S71200",
            .Rack = 0,
            .Slot = 1
        })

        SetStatusMessage(LocalizationService.Instance.Translate(StringKeys.StatusDefaultsRestored), Color.DimGray)

    End Sub

    ' -----------------------------------------------------------------
    ' Test Connection - always uses a throwaway PLCService so the real,
    ' shared connection (and any running polling) is never touched.
    ' -----------------------------------------------------------------

    Private Async Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click

        Dim errorMessage As String = Nothing

        If Not TryValidate(errorMessage) Then
            lblTestConnectionResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusFailurePrefix) & errorMessage
            lblTestConnectionResult.ForeColor = Color.Firebrick
            Return
        End If

        Dim ip As String = txtIpAddress.Text.Trim()
        Dim rack As Integer = CInt(numRack.Value)
        Dim slot As Integer = CInt(numSlot.Value)
        Dim cpuTypeString As String = If(cmbCpuType.SelectedItem?.ToString() = "S7-1500", "S71500", "S71200")
        Dim cpu As CpuType = PLCService.ParseCpuType(cpuTypeString)
        Dim timeoutMs As Integer = CInt(numTimeout.Value)

        btnTestConnection.Enabled = False
        lblTestConnectionResult.ForeColor = SystemColors.ControlText
        lblTestConnectionResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusTesting)

        Dim success As Boolean = False
        Dim resultMessage As String = ""

        Await Task.Run(
            Sub()

                Dim testService As New PLCService()

                Try

                    success = testService.Connect(cpu, ip, rack, slot, timeoutMs, enableKeepAlive:=False)

                    resultMessage = If(success,
                        LocalizationService.Instance.Translate(StringKeys.StatusConnSuccessMessage),
                        LocalizationService.Instance.Translate(StringKeys.StatusConnFailMessage))

                Catch ex As Exception

                    success = False
                    resultMessage = ex.Message

                Finally

                    testService.Disconnect()

                End Try

            End Sub)

        btnTestConnection.Enabled = True

        If success Then
            lblTestConnectionResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusSuccessfulPrefix) & resultMessage
            lblTestConnectionResult.ForeColor = Color.SeaGreen
        Else
            lblTestConnectionResult.Text = LocalizationService.Instance.Translate(StringKeys.StatusFailurePrefix) & resultMessage
            lblTestConnectionResult.ForeColor = Color.Firebrick
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' Status helpers
    ' -----------------------------------------------------------------

    Private Sub SetStatusMessage(message As String, color As Color)

        lblStatusMessage.Text = message
        lblStatusMessage.ForeColor = color

    End Sub

    Private Sub RefreshConnectionPreview()

        If _plcService.IsConnected Then

            lblConnectionStatusValue.Text =
                $"Connected" & Environment.NewLine &
                $"IP Address : {txtIpAddress.Text}" & Environment.NewLine &
                $"Rack / Slot : {CInt(numRack.Value)} / {CInt(numSlot.Value)}"

            lblConnectionStatusValue.ForeColor = Color.SeaGreen

        Else

            lblConnectionStatusValue.Text =
                $"Not connected" & Environment.NewLine &
                $"Configured IP : {txtIpAddress.Text}" & Environment.NewLine &
                $"Rack / Slot : {CInt(numRack.Value)} / {CInt(numSlot.Value)}"

            lblConnectionStatusValue.ForeColor = Color.DimGray

        End If

    End Sub

    ' Temporary diagnostic button for Sprint 13.1 (TIA Openness
    ' Foundation) - exercises TIAProjectService.Initialize() end-to-end.
    ' Uses the shared _tiaProjectService field (not a short-lived Using-
    ' scoped instance) so that a TiaPortal started here stays available
    ' for the Open TIA Project / Close Project buttons added in Sprint
    ' 13.2 - the project is meant to remain open until the user explicitly
    ' closes it, so this control no longer tears TIA Openness down after
    ' every click.
    Private Sub btnTestTiaConnection_Click(sender As Object, e As EventArgs) Handles btnTestTiaConnection.Click

        Dim result As TIAConnectionResult = _tiaProjectService.Initialize(TIAPortalMode.WithUserInterface)

        If result.Success Then

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlTestConnectionSuccess) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlVersionFormat), result.PortalVersion),
                LocalizationService.Instance.Translate(StringKeys.SetCtlTestConnectionTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Else

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlInitFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), result.ErrorMessage),
                LocalizationService.Instance.Translate(StringKeys.SetCtlTestConnectionTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End If

    End Sub

    ' Temporary diagnostic button for Sprint 13.2 (Open TIA Project). Lets
    ' the user pick a .ap18 project file; TIAProjectService.OpenProject()
    ' handles auto-initializing TiaPortal if needed, closing any
    ' previously open project, and opening the requested one. Any failure
    ' surfaces here only as a plain .NET Exception (never a Siemens type),
    ' so this Catch never needs to reference Siemens.Engineering.
    Private Sub btnOpenTiaProject_Click(sender As Object, e As EventArgs) Handles btnOpenTiaProject.Click

        Using dialog As New OpenFileDialog()

            dialog.Filter = "TIA Portal Projects (*.ap18)|*.ap18|All Files (*.*)|*.*"

            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Try

                Dim info As TIAProjectInfo = _tiaProjectService.OpenProject(dialog.FileName)

                MessageBox.Show(
                    LocalizationService.Instance.Translate(StringKeys.SetCtlProjectOpenedSuccess) & vbCrLf & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlProjectFormat), info.ProjectName) & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlVersionFormat), info.ProjectVersion),
                    LocalizationService.Instance.Translate(StringKeys.SetCtlOpenProjectTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

            Catch ex As Exception

                MessageBox.Show(
                    LocalizationService.Instance.Translate(StringKeys.SetCtlOpenProjectFailed) & vbCrLf & vbCrLf &
                    String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                    LocalizationService.Instance.Translate(StringKeys.SetCtlOpenProjectTitle),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            End Try

        End Using

    End Sub

    ' Temporary diagnostic button for Sprint 13.2 (Close Project).
    Private Sub btnCloseTiaProject_Click(sender As Object, e As EventArgs) Handles btnCloseTiaProject.Click

        _tiaProjectService.CloseProject()

        MessageBox.Show(
            LocalizationService.Instance.Translate(StringKeys.SetCtlProjectClosedSuccess),
            LocalizationService.Instance.Translate(StringKeys.SetCtlCloseProjectTitle),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

    End Sub

    ' Temporary diagnostic button for Sprint 13.3 (Browse PLC Devices).
    ' GetDevices() already requires TiaPortal initialized and a project
    ' open, and reports that as a plain Exception if not - this handler
    ' just displays the summary, then the read-only DeviceBrowserForm if
    ' at least one device was found.
    Private Sub btnBrowseDevices_Click(sender As Object, e As EventArgs) Handles btnBrowseDevices.Click

        Try

            Dim report As TIADeviceReport = _tiaProjectService.GetDevices()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDeviceEnumComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlDevicesFormat), report.DeviceCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlPlcsFormat), report.PLCCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDevicesTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Devices.Count > 0 Then

                Using browserForm As New DeviceBrowserForm(report.Devices)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDeviceEnumFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDevicesTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.4 (Browse PLC Software &
    ' Program Blocks). GetProgramBlocks() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception - this handler just displays the
    ' summary, then the read-only ProgramBlockBrowserForm if at least one
    ' block was found.
    Private Sub btnBrowseProgramBlocks_Click(sender As Object, e As EventArgs) Handles btnBrowseProgramBlocks.Click

        Try

            Dim report As TIAProgramBlockReport = _tiaProjectService.GetProgramBlocks()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlProgramBlockEnumComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlBlocksFormat), report.BlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlDbFormat), report.DataBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlFbFormat), report.FunctionBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlFcFormat), report.FunctionCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlObFormat), report.OrganizationBlockCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseProgramBlocksTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Blocks.Count > 0 Then

                Using browserForm As New ProgramBlockBrowserForm(report.Blocks)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlProgramBlockEnumFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseProgramBlocksTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.5 (Browse Data Blocks).
    ' GetDataBlocks() already verifies TiaPortal initialized, a project
    ' open, and PLC software locatable, reporting any failure as a plain
    ' Exception - this handler just displays the summary, then the
    ' read-only DataBlockBrowserForm if at least one Data Block was found.
    Private Sub btnBrowseDataBlocks_Click(sender As Object, e As EventArgs) Handles btnBrowseDataBlocks.Click

        Try

            Dim report As TIADataBlockReport = _tiaProjectService.GetDataBlocks()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDataBlockEnumComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlTotalDbFormat), report.DataBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlGlobalDbFormat), report.GlobalDataBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlInstanceDbFormat), report.InstanceDataBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlSystemDbFormat), report.SystemDataBlockCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDataBlocksTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.DataBlocks.Count > 0 Then

                Using browserForm As New DataBlockBrowserForm(report.DataBlocks)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDataBlockEnumFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDataBlocksTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.6 (Browse Data Block
    ' Members). GetDataBlockMembers() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception - this handler just displays the
    ' summary, then the read-only DataBlockMemberBrowserForm if at least
    ' one member was found.
    Private Sub btnBrowseDbMembers_Click(sender As Object, e As EventArgs) Handles btnBrowseDbMembers.Click

        Try

            Dim report As TIADataBlockMemberReport = _tiaProjectService.GetDataBlockMembers()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDbMemberEnumComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlDataBlocksFormat), report.DataBlockCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlMembersFormat), report.MemberCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDbMembersTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Members.Count > 0 Then

                Using browserForm As New DataBlockMemberBrowserForm(report.Members)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlDbMemberEnumFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowseDbMembersTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.7 (Import Data Block
    ' Members). ImportDataBlockMembers() already verifies TiaPortal
    ' initialized, a project open, and PLC software locatable, reporting
    ' any failure as a plain Exception; valid members are added directly
    ' to _tagRepository. Summary format matches CsvTagImporter's (Sprint
    ' 12.1) Imported/Skipped/Validation errors MessageBox.
    '
    ' Single-Data-Block Import Workflow: same TIADataBlockPickerForm step
    ' TagManagerControl's own "Import from TIA Portal" now uses, so both
    ' entry points agree on scoping the import to exactly one Data Block.
    Private Sub btnImportFromTia_Click(sender As Object, e As EventArgs) Handles btnImportFromTia.Click

        Try

            Dim dataBlockNames As List(Of String) = _tiaProjectService.GetDataBlockNames()

            If dataBlockNames.Count = 0 Then

                MessageBox.Show(LocalizationService.Instance.Translate(StringKeys.TiaDbPickerNoDataBlocks))
                Return

            End If

            Dim selectedDataBlockName As String

            Using picker As New TIADataBlockPickerForm(dataBlockNames)

                If picker.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                selectedDataBlockName = picker.SelectedDataBlockName

            End Using

            Dim result As ImportResult = _tiaProjectService.ImportDataBlockMembers(_tagRepository, selectedDataBlockName)

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlImportedFormat), result.ImportedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlSkippedFormat), result.SkippedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlValidationErrorsFormat), result.Errors.Count),
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFromTiaTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlImportFromTiaTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.8 (Preview & Incremental
    ' Synchronization). Reuses the existing GetDataBlockMembers() (Sprint
    ' 13.6) to gather current TIA data, then hands the result to
    ' TIASynchronizationService.Compare() - this handler never touches
    ' TagRepository or Siemens types directly, and never modifies
    ' anything; it only displays the comparison.
    Private Sub btnPreviewSynchronization_Click(sender As Object, e As EventArgs) Handles btnPreviewSynchronization.Click

        Try

            Dim memberReport As TIADataBlockMemberReport = _tiaProjectService.GetDataBlockMembers()

            Dim syncReport As TIASynchronizationReport = TIASynchronizationService.Compare(memberReport, _tagRepository)

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlSyncPreview) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlNewFormat), syncReport.NewCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlExistingFormat), syncReport.ExistingCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlChangedFormat), syncReport.ChangedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlInvalidFormat), syncReport.InvalidCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlPreviewSyncTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If syncReport.Entries.Count > 0 Then

                Using previewForm As New SynchronizationPreviewForm(syncReport.Entries)

                    previewForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlSyncPreviewFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlPreviewSyncTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 13.9 (Execute
    ' Synchronization). Reuses GetDataBlockMembers() (Sprint 13.6) to
    ' gather current TIA data, hands it to
    ' TIASynchronizationService.ExecuteSynchronization() to actually apply
    ' Add/Update against _tagRepository, then refreshes Tag Manager's grid
    ' via its existing (now Public) PopulateFromRepository() - no new
    ' refresh method - before showing the summary.
    Private Sub btnExecuteSynchronization_Click(sender As Object, e As EventArgs) Handles btnExecuteSynchronization.Click

        Try

            Dim memberReport As TIADataBlockMemberReport = _tiaProjectService.GetDataBlockMembers()

            Dim result As TIASynchronizationResult = TIASynchronizationService.ExecuteSynchronization(memberReport, _tagRepository)

            _tagManagerPage.PopulateFromRepository()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlSyncComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlAddedFormat), result.AddedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlUpdatedFormat), result.UpdatedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlSkippedFormat), result.SkippedCount) & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlFailedFormat), result.FailedCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlExecuteSyncTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlSyncFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlExecuteSyncTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' Temporary diagnostic button for Sprint 14.1 (PLC List). GetPlcs()
    ' already verifies TiaPortal initialized and a project open, reporting
    ' any failure as a plain Exception - this handler just displays the
    ' summary, then the read-only PLCBrowserForm if at least one PLC was
    ' found.
    Private Sub btnBrowsePlcs_Click(sender As Object, e As EventArgs) Handles btnBrowsePlcs.Click

        Try

            Dim report As TIAPlcReport = _tiaProjectService.GetPlcs()

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlPlcEnumComplete) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.SetCtlPlcsFoundFormat), report.PlcCount),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowsePlcsTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            If report.Plcs.Count > 0 Then

                Using browserForm As New PLCBrowserForm(report.Plcs)

                    browserForm.ShowDialog(Me)

                End Using

            End If

        Catch ex As Exception

            MessageBox.Show(
                LocalizationService.Instance.Translate(StringKeys.SetCtlPlcEnumFailed) & vbCrLf & vbCrLf &
                String.Format(LocalizationService.Instance.Translate(StringKeys.MsgReasonFormat), ex.Message),
                LocalizationService.Instance.Translate(StringKeys.SetCtlBrowsePlcsTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

End Class
