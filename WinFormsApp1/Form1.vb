Imports S7.Net
Imports S7.Net.Types
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.Media
Imports System.Diagnostics

Public Class Form1
    Private connectionStartTime As System.DateTime?
    Private connectionLost As Boolean = False

    ' Fix for the Connected/Reconnecting flapping loop: mirrors
    ' connectionLost's "only log the transition" pattern, but for a PLC
    ' application-error response (S7ErrorResponseClassifier), which must
    ' never set connectionLost/trigger AttemptAutomaticReconnect - see
    ' ReadPLCData's Catch block.
    Private plcApplicationErrorLogged As Boolean = False

    ' PollingService's own isPolling flag resets as soon as
    ' RaiseEvent PollRequested() returns, which for this Async Sub
    ' subscriber happens the instant Task.Run is dispatched - long before
    ' the actual PLC I/O finishes. So it never actually prevented
    ' overlapping cycles. This flag is set/cleared around the real
    ' background work instead, so a tick that fires while the previous
    ' cycle's PLC I/O is still running is skipped instead of starting a
    ' second concurrent Task.Run.
    Private pollCycleInProgress As Boolean = False

    Private pingCounter As Integer = 0
    Private connectionCounter As Integer = 0
    Private _initialScanCompleted As Boolean = False
    Private currentLogLevel As LogLevel? = Nothing

    ' Caps allLogs/lstLogs so they don't grow unbounded over a
    ' long-running session. Sourced from PLCSettings.MaxLogEntries;
    ' defaults to 1000 until settings load.
    Private maxStoredLogs As Integer = 1000

    Private ReadOnly settingsService As New SettingsService()
    Private ReadOnly plcService As New PLCService()
    Private ReadOnly loggingService As LoggingService = LoggingService.Instance
    Private ReadOnly pollingService As New PollingService()
    Private ReadOnly writeQueueService As New WriteQueueService()

    ' Sprint 3.3A - Unified Write Engine: the one centralized write
    ' pipeline every writer in the app (PLC Monitor, Watch Write, Batch
    ' Write, RetryPolicyService) now goes through. Stateless (no PLCService
    ' of its own - every call passes the PLCService to write through), so
    ' a plain field initializer is enough.
    Private ReadOnly writeEngine As New WriteEngine()

    ' Sprint 3.4 - Unified Read Engine: the one centralized read pipeline
    ' PLCMonitorControl's single-tag Read, Bulk Read, and post-Write confirm
    ' read now all go through. Stateless like writeEngine above - every call
    ' passes the PLCService to read through, so a plain field initializer is
    ' enough.
    Private ReadOnly readEngine As New ReadEngine()

    ' Sprint 3.5 - Live Polling Engine: the one polling loop for PLC
    ' Monitor's grid/Current Value, reusing readEngine above for the actual
    ' reads. Depends on readEngine having already been initialized, so this
    ' field is declared after it (field initializers run in declaration
    ' order).
    Private ReadOnly pollingEngine As New PLCMonitorPollingService(readEngine)

    ' Tag Manager TIA Integration Task: now SQLite-backed (same repository
    ' pattern as AlarmRepository/ConnectionHistoryRepository/
    ' RuntimeStatisticsRepository), so it needs databaseManager - assigned
    ' in Sub New's body rather than a field initializer, since databaseManager
    ' is declared further down this list and field initializers run in
    ' declaration order.
    Private ReadOnly tagRepository As TagRepository

    ' Tag Manager TIA Integration Task: the single shared TIAProjectService
    ' instance for the whole application - previously two independent
    ' instances existed (one private to SettingsControl, one constructed
    ' inline for WatchModeService), each owning its own TiaPortal/Project.
    ' Both are now given this same instance, and TagManagerControl's own
    ' new "Import from TIA Portal" menu item uses it too, so "a project is
    ' already open" means the same thing everywhere in the app.
    Private ReadOnly tiaProjectService As New TIAProjectService()

    Private ReadOnly allLogs As New List(Of LogEntry)

    ' Investigation Task: plcService's own Connected/Disconnected/
    ' ErrorOccurred events had no ConnectionHistory listener at all - unlike
    ' plcConnectionManager below, which ConnectionHistoryPersistenceService
    ' already covers. Deliberately declared next to plcService (the pipeline
    ' it belongs to), not next to plcConnectionManager - this adapter never
    ' references PLCConnectionManager or PLCRecoveryManager. Assigned in
    ' Sub New's body (not a field initializer) since it needs
    ' connectionHistoryRepository, which is only constructed there.
    Private plcServiceConnectionHistoryAdapter As PLCServiceConnectionHistoryAdapter

    Private ReadOnly plcConfigurationRepository As New PLCConfigurationRepository()
    Private ReadOnly plcConnectionManager As New PLCConnectionManager(plcConfigurationRepository)
    Private ReadOnly plcPollingManager As New PLCPollingManager(plcConnectionManager)
    Private ReadOnly plcRecoveryManager As New PLCRecoveryManager(plcConnectionManager, plcPollingManager, settingsService)

    ' Optimization Task 6: the plcConnectionManager/plcRecoveryManager half
    ' of ConnectionHistory was already fully implemented (Investigation
    ' Task) - it just had no instance anywhere, so its own AddHandler calls
    ' never ran and every plcConnectionManager-based Connect/Disconnect/
    ' recovery event fired into an empty invocation list. Declared next to
    ' plcConnectionManager/plcRecoveryManager (the pipeline it belongs to),
    ' mirroring plcServiceConnectionHistoryAdapter's placement next to
    ' plcService above. Assigned in Sub New's body, not a field initializer,
    ' since it needs connectionHistoryRepository, only constructed there.
    Private plcConnectionHistoryPersistenceService As ConnectionHistoryPersistenceService

    Private ReadOnly alarmHistoryService As New AlarmHistoryService(plcService)
    Private alarmAcknowledgementService As AlarmAcknowledgementService
    Private alarmFilterService As AlarmFilterService
    Private alarmSearchService As AlarmSearchService
    Private alarmDetailsService As AlarmDetailsService
    Private alarmExportService As AlarmExportService
    Private alarmTimelineService As AlarmTimelineService
    Private alarmHistoryStatisticsService As AlarmHistoryStatisticsService
    Private alarmReportService As AlarmReportService

    ' Sprint 25.1-25.4's four "unified" report engines - previously each
    ' constructed as a Dim local inside Sub New (only alarmReportService,
    ' built from them, survived past the constructor), so nothing else
    ' could reach them without constructing a second, duplicate set. Now
    ' real fields so reportsPage (the "Reports" top-level nav page) can
    ' reuse the exact same instances instead.
    Private pdfReportService As PdfReportService
    Private excelReportService As ExcelReportService
    Private csvExportService As CsvExportService
    Private printService As PrintService
    Private ReadOnly databaseManager As New DatabaseManager()
    Private ReadOnly logFileService As New LogFileService(loggingService)
    Private applicationSettingsRepository As ApplicationSettingsRepository
    Private pollingSettingsService As PollingSettingsService
    Private communicationSettingsService As CommunicationSettingsService
    Private loggingSettingsService As LoggingSettingsService
    Private databaseSettingsService As DatabaseSettingsService
    Private themeSettingsService As ThemeSettingsService
    Private languageSettingsService As LanguageSettingsService
    Private backupService As BackupService

    ' Faz 3: alarm email notifications - emailSettingsService holds/persists
    ' the SMTP config (Admin-only Settings category), alarmEmailNotification
    ' Service is the one-way AlarmRaised listener that actually sends mail.
    ' Neither is a page, so neither gets a _pageToNavLabel/LoadPage entry -
    ' see their own constructors' remarks for why.
    Private emailSettingsService As EmailSettingsService
    Private alarmEmailNotificationService As AlarmEmailNotificationService
    Private ReadOnly dashboardService As DashboardService
    Private ReadOnly readStatisticsService As ReadStatisticsService
    Private ReadOnly writeStatisticsService As WriteStatisticsService
    Private ReadOnly alarmStatisticsService As AlarmStatisticsService
    Private ReadOnly connectionAnalyticsService As ConnectionAnalyticsService
    Private ReadOnly runtimeStatisticsRepository As RuntimeStatisticsRepository

    ' Root-cause fix, confirmed against a real "does this save to DB?"
    ' report: TagWriteHistoryService was fully built (Sprint 22.3) and
    ' wired to PLCService.TagWriteCompleted internally, but nothing in
    ' this whole solution ever called "New TagWriteHistoryService(...)" -
    ' the TagWriteHistory table has been sitting empty this entire time
    ' regardless of which pipeline wrote to a PLC. Kept as a Form1 field
    ' (not a local Dim like most repositories here) because
    ' WriteEngine_WriteSucceeded/WriteFailed below - a different method -
    ' need to reach the same instance to also record every multi-PLC write
    ' (PLC Monitor, Watch Table Force mode, Batch Write) into this exact
    ' table, something no code path did even for the legacy connection
    ' before this fix.
    Private tagWriteHistoryService As TagWriteHistoryService
    Private ReadOnly runtimeStatisticsService As RuntimeStatisticsService
    Private ReadOnly performanceDashboardService As PerformanceDashboardService
    Private ReadOnly trendColorManager As New TrendColorManager()
    Private ReadOnly trendHistoryService As New TrendHistoryService()
    Private ReadOnly trendService As TrendService
    Private ReadOnly trendNavigationService As TrendNavigationService
    Private ReadOnly watchMonitoringService As WatchMonitoringService
    Private ReadOnly trendEngine As TrendEngine
    Private ReadOnly trendTimeRangeService As TrendTimeRangeService
    Private ReadOnly trendExportService As TrendExportService
    ' Constructed in the constructor body (not a field initializer) - it
    ' needs databaseManager.Initialize() to have already run, same reason
    ' tagRepository/alarmRuleRepository/userRepository are constructed
    ' there instead of as field initializers.
    Private watchListRepository As WatchListRepository
    Private ReadOnly watchRefreshService As WatchRefreshService
    Private ReadOnly watchWriteService As WatchWriteService
    Private ReadOnly watchHighlightService As New WatchHighlightService()
    Private ReadOnly watchModeService As WatchModeService
    Private ReadOnly watchAutoRefreshService As New WatchAutoRefreshService()
    Private ReadOnly logViewerService As LogViewerService
    Private ReadOnly logFilterService As LogFilterService
    Private ReadOnly logSearchService As LogSearchService
    Private ReadOnly logExportService As LogExportService
    Private ReadOnly plcStatusService As PLCStatusService

    Private dashboardPage As DashboardControl
    Private plcMonitorPage As PLCMonitorControl
    Private diagnosticsPage As DiagnosticsControl
    Private alarmPage As AlarmControl
    Private alarmHistoryPage As AlarmHistoryControl
    Private alarmTimelinePage As AlarmTimelineControl
    Private alarmStatisticsPage As AlarmStatisticsControl
    Private alarmReportPage As AlarmReportControl
    Private alarmRulePage As AlarmRuleControl
    Private logViewerPage As LogViewerControl
    Private tagManagerPage As TagManagerControl
    Private plcManagerPage As PLCManagerControl
    Private watchTablePage As WatchTableControl
    Private trendPage As TrendControl
    Private settingsPage As SettingsControl
    Private snapshotPage As SnapshotControl
    Private writeHistoryPage As WriteHistoryControl
    Private userManagementPage As UserManagementControl
    Private emailNotificationsPage As EmailSettingsControl
    Private reportsPage As ReportsControl

    ' Sprint 27.3/27.4/27.5 built PlcSnapshotService/SnapshotRestoreService/
    ' ValueComparisonService in full but never wired any page to them - only
    ' the Snapshots page above uses these four.
    Private batchReadService As BatchReadService
    Private batchWriteService As BatchWriteService
    Private plcSnapshotService As PlcSnapshotService
    Private snapshotRestoreService As SnapshotRestoreService
    Private valueComparisonService As ValueComparisonService

    ' Data-driven, per-tag alarm rules (any Data Block, any PLC) - the
    ' answer to "AlarmService only ever hardcodes 10 tag names and only
    ' ever reads PLCTags.All, so a DB310 tag can never alarm." Repository
    ' is a plain field alongside every other repository above;
    ' AlarmRuleEvaluationService is the one always-on background evaluator
    ' (Start()ed once, never tied to any page's visibility - see its own
    ' remarks for why that must be true for alarms specifically).
    Private alarmRuleRepository As AlarmRuleRepository
    Private alarmRuleEvaluationService As AlarmRuleEvaluationService

    ' User accounts / RBAC - userRepository is constructed alongside every
    ' other repository right after databaseManager.Initialize(); LoginForm is
    ' shown once at the very top of Form1_Load, before any page loads or any
    ' background service starts, and blocks (ShowDialog) until a User is
    ' authenticated. SessionService.Instance.CurrentUser is what every write/
    ' force/edit gate below reads - see SessionService's own remarks.
    ' userManagementPage (its own top-level "User Management" nav entry, not
    ' a Settings category) is only ever made visible for an Admin - see
    ' UpdateUserProfileCard's btnUsers.Visible line.
    Private userRepository As UserRepository
    Private picTitleLogo As PictureBox
    Private pnlUserProfile As Panel
    Private picUserAvatar As PictureBox
    Private lblProfileName As Label
    Private lblProfileCompany As Label
    Private lblLogoutFooter As Label

    ' Collapsible nav sidebar: every nav Label gets a real IconService-drawn
    ' icon (a child PictureBox, since Label has no TextImageRelation) instead
    ' of the handful of hand-typed emoji prefixes a few of them used to
    ' carry. Built here in code, not in the Designer file, since generating
    ' 16 new controls by hand-editing Form1.Designer.vb is exactly the kind
    ' of repetitive, error-prone edit that already produced this file's
    ' earlier BeginInit()/SuspendLayout() duplication bugs.
    Private ReadOnly _navIcons As New Dictionary(Of Label, PictureBox)
    Private ReadOnly _navOriginalText As New Dictionary(Of Label, String)
    Private _sidebarParticles As ParticleBackground
    Private _menuToggleButton As Label
    Private _menuCollapsed As Boolean = False
    Private Const ExpandedMenuWidth As Integer = 240
    Private Const CollapsedMenuWidth As Integer = 56
    Private Const NavIconSize As Integer = 20
    Private Const TitleLogoWidth As Integer = 34
    Private Const TitleLogoGap As Integer = 10

    ' Professional/color polish pass: the sidebar previously had no hover
    ' or "current page" feedback at all - every nav Label sat at the same
    ' flat DimGray regardless of what was actually docked in pnlContent.
    ' _pageToNavLabel lets LoadPage (the single chokepoint every one of the
    ' 15 btnXxx_Click handlers already funnels through) resolve which nav
    ' Label to highlight without changing any of those handlers.
    Private ReadOnly _pageToNavLabel As New Dictionary(Of UserControl, Label)
    Private _activeNavLabel As Label
    Private Shared ReadOnly NavDefaultColor As Color = Color.FromArgb(30, 41, 59)
    Private Shared ReadOnly NavHoverColor As Color = Color.FromArgb(51, 65, 85)
    Private Shared ReadOnly NavActiveColor As Color = Color.FromArgb(37, 99, 235)

    ' The sidebar's own gradient endpoints, painted once across pnlMenu's
    ' full height (GradientBackground.Apply in Sub New). Every nav Label
    ' stays Color.Transparent at rest specifically so this one continuous
    ' gradient shows through all 20 of them - sampling a discrete color per
    ' button (an earlier version of this) reads as visible banding/stripes
    ' instead of a smooth gradient, since each Label is one flat-painted
    ' block with a hard edge against its neighbor either way.
    Private Shared ReadOnly SidebarGradientTop As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly SidebarGradientBottom As Color = Color.FromArgb(51, 65, 100)

    ' Alarm submenu grouping: History/Timeline/Statistics/Reports are each
    ' a genuinely distinct page (see this project's own comparison - Alarms
    ' itself is only currently-active alarms; the other four are not
    ' skins of one another), so nothing here removes a page, only the flat
    ' five-rows-deep sidebar clutter of showing all of them at the same
    ' level as every other top-level nav item.
    Private ReadOnly _alarmSubNavLabels As New List(Of Label)
    Private _alarmSubmenuExpanded As Boolean = False
    Private _alarmChevron As Label

    Public Sub New()
        InitializeComponent()

        ' Falls back to whatever WinForms' own default icon is if the
        ' embedded resource is somehow missing - never a reason to fail
        ' startup over a missing icon (same fallback stance
        ' AppLogoProvider.TryLoad already takes for the sidebar/login logo).
        Me.Icon = AppLogoProvider.TryLoadAppIcon()

        ' Same "flat color -> soft gradient" treatment every content page's
        ' pnlHeader/canvas already got, in the sidebar's own dark palette -
        ' only shows through the chrome areas nav buttons don't already
        ' paint over themselves (behind the logo/title, the user profile
        ' card, and the Log Out footer), since every nav Label still owns
        ' its own flat BackColor for hover/active-state highlighting.
        GradientBackground.Apply(pnlMenu, SidebarGradientTop, SidebarGradientBottom, Drawing2D.LinearGradientMode.Vertical)

        ' lblTitle stays flat (SidebarGradientTop is exactly the gradient's
        ' own color at pnlMenu's y=0, so this is a seamless handoff, not a
        ' visible seam) rather than Transparent like every nav Label below
        ' it - the logo is a JPEG (opaque, hard rectangular edges, no alpha
        ' channel), so showing a continuously-shifting gradient through it
        ' would have made those edges visible as a mismatched patch instead
        ' of blending in.
        lblTitle.BackColor = SidebarGradientTop

        _sidebarParticles = New ParticleBackground()
        _sidebarParticles.Start(pnlMenu)

        ' Tag Manager TIA Integration Task: found while wiring TagRepository's
        ' new SQLite persistence that DatabaseManager.Initialize() (the only
        ' place that ever creates Alarms/Logs/RuntimeStatistics/
        ' ConnectionHistory/TagReadHistory/TagWriteHistory/
        ' ApplicationSettings/Tags) was never called anywhere in the
        ' application. Every SQLite-backed repository below silently worked
        ' on this development machine only because its Data\plc_monitor.db
        ' already happened to contain those tables from an earlier point;
        ' on a fresh database (new install, deleted Data folder) every one
        ' of them would have failed every query. CREATE TABLE IF NOT EXISTS
        ' makes this call a no-op wherever the tables already exist, so
        ' nothing about the already-working repositories changes here.
        databaseManager.Initialize()

        ' 1. Repositories
        runtimeStatisticsRepository = New RuntimeStatisticsRepository(databaseManager)
        Dim alarmRepository As New AlarmRepository(databaseManager)
        Dim tagReadHistoryRepository As New TagReadHistoryRepository(databaseManager)
        Dim tagWriteHistoryRepository As New TagWriteHistoryRepository(databaseManager)
        tagWriteHistoryService = New TagWriteHistoryService(plcService, tagWriteHistoryRepository)
        Dim connectionHistoryRepository As New ConnectionHistoryRepository(databaseManager)

        ' Tag Manager TIA Integration Task: TagRepository is now SQLite-
        ' backed (see its own header comment) - constructed here, after
        ' databaseManager.Initialize() above has ensured the Tags table
        ' exists, instead of as a field initializer (which would have run
        ' before databaseManager's own field initializer, per their
        ' declaration order).
        tagRepository = New TagRepository(databaseManager)
        alarmRuleRepository = New AlarmRuleRepository(databaseManager)
        userRepository = New UserRepository(databaseManager)
        watchListRepository = New WatchListRepository(databaseManager)

        ' Investigation Task: instantiated alongside plcService so the
        ' legacy single-PLC pipeline (PLCMonitorControl / Form1's own
        ' Connect button, both of which call plcService.Connect/Disconnect
        ' directly, never plcConnectionManager) also writes to
        ' ConnectionHistory - same repository/table
        ' ConnectionHistoryPersistenceService uses for plcConnectionManager-
        ' based connections, reached here through a second, independent
        ' producer rather than any shared code path with that class.
        plcServiceConnectionHistoryAdapter = New PLCServiceConnectionHistoryAdapter(plcService, connectionHistoryRepository)

        ' Optimization Task 6: completes the other half of ConnectionHistory
        ' integration - plcConnectionManager-based connections (PLC Manager)
        ' now write to the same repository/table plcServiceConnectionHistoryAdapter
        ' above already does for the legacy plcService pipeline (PLC
        ' Monitor). This class's own constructor is what wires its
        ' AddHandler calls to plcConnectionManager's Connected/ConnectFailed/
        ' Disconnected and plcRecoveryManager's ConnectionLost/
        ' RecoverySucceeded/RecoveryFailed events - unmodified, exactly as
        ' already implemented.
        plcConnectionHistoryPersistenceService = New ConnectionHistoryPersistenceService(plcConnectionManager, plcRecoveryManager, connectionHistoryRepository)

        ' 2. Base Monitoring Services
        watchMonitoringService = New WatchMonitoringService(plcConnectionManager, plcPollingManager, tagRepository, watchListRepository)
        watchRefreshService = New WatchRefreshService(watchMonitoringService, plcPollingManager, watchListRepository, tagRepository)
        watchWriteService = New WatchWriteService(plcConnectionManager, plcPollingManager, tagRepository, watchMonitoringService, writeEngine)
        watchModeService = New WatchModeService(watchMonitoringService, watchWriteService, plcConnectionManager, tiaProjectService, plcPollingManager, watchListRepository, tagRepository)

        ' 3. Alarm Services
        alarmAcknowledgementService = New AlarmAcknowledgementService(plcService.alarmService, alarmHistoryService)
        alarmFilterService = New AlarmFilterService(alarmHistoryService)
        alarmSearchService = New AlarmSearchService(alarmFilterService)
        alarmDetailsService = New AlarmDetailsService(alarmHistoryService, plcService.alarmService, tagRepository, plcConnectionManager, watchMonitoringService)
        alarmTimelineService = New AlarmTimelineService(alarmHistoryService)
        alarmHistoryStatisticsService = New AlarmHistoryStatisticsService(alarmHistoryService, alarmAcknowledgementService, plcService.alarmService)
        alarmExportService = New AlarmExportService(alarmSearchService, alarmHistoryStatisticsService, alarmAcknowledgementService, alarmDetailsService)

        ' 4. Historical & Export Services
        Dim historicalAnalyticsService As New HistoricalAnalyticsService(runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository)

        pdfReportService = New PdfReportService(alarmRepository, runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository, historicalAnalyticsService, plcConnectionManager, tagRepository, plcConfigurationRepository, connectionHistoryRepository)
        excelReportService = New ExcelReportService(alarmRepository, runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository, historicalAnalyticsService, plcConnectionManager, tagRepository, plcConfigurationRepository, connectionHistoryRepository)
        csvExportService = New CsvExportService(alarmRepository, runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository, historicalAnalyticsService, plcConnectionManager, tagRepository, plcConfigurationRepository, connectionHistoryRepository)
        printService = New PrintService(alarmRepository, runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository, historicalAnalyticsService, plcConnectionManager, tagRepository, plcConfigurationRepository, connectionHistoryRepository)

        alarmReportService = New AlarmReportService(alarmRepository, pdfReportService, excelReportService, csvExportService, printService)
        reportsPage = New ReportsControl(pdfReportService, excelReportService, csvExportService, printService)

        ' 5. Settings & Backup Services
        applicationSettingsRepository = New ApplicationSettingsRepository(databaseManager)
        pollingSettingsService = New PollingSettingsService(applicationSettingsRepository)
        communicationSettingsService = New CommunicationSettingsService(applicationSettingsRepository)
        loggingSettingsService = New LoggingSettingsService(applicationSettingsRepository)
        databaseSettingsService = New DatabaseSettingsService(applicationSettingsRepository, databaseManager, runtimeStatisticsRepository, tagReadHistoryRepository, tagWriteHistoryRepository)
        themeSettingsService = New ThemeSettingsService(applicationSettingsRepository)
        languageSettingsService = New LanguageSettingsService(applicationSettingsRepository)
        backupService = New BackupService(applicationSettingsRepository, databaseManager)
        emailSettingsService = New EmailSettingsService(applicationSettingsRepository)

        ' Faz 3: subscribes to plcService.alarmService.AlarmRaised - the
        ' same AlarmService instance every other alarm listener above
        ' (alarmAcknowledgementService/alarmDetailsService/...) already
        ' uses. Constructed here (after emailSettingsService, above) rather
        ' than alongside "3. Alarm Services" since it depends on
        ' emailSettingsService already existing.
        alarmEmailNotificationService = New AlarmEmailNotificationService(emailSettingsService, plcService.alarmService)

        ' 6. Controls & Pages

        ' Constructed before diagnosticsPage (instead of at its previous spot
        ' further down) purely so the Diagnostics UI redesign can pass it
        ' into DiagnosticsControl's constructor for the new Performance
        ' card's CPU/Memory/Thread figures - RuntimeStatisticsService itself
        ' is unchanged, this only reorders when Form1 happens to construct
        ' it. All 4 of its own dependencies are field initializers
        ' (plcConnectionManager/plcPollingManager/writeQueueService/
        ' plcService), so they're already available here regardless of this
        ' method's own execution order.
        runtimeStatisticsService = New RuntimeStatisticsService(plcConnectionManager, plcPollingManager, writeQueueService, plcService)

        diagnosticsPage = New DiagnosticsControl(plcService, pollingService, loggingService, runtimeStatisticsService)
        tagManagerPage = New TagManagerControl(tagRepository, plcConfigurationRepository, tiaProjectService)

        dashboardService = New DashboardService(plcConnectionManager, plcPollingManager, plcConfigurationRepository, tagRepository, plcService, pollingService, diagnosticsPage, tagManagerPage)
        readStatisticsService = New ReadStatisticsService(diagnosticsPage, plcService, plcConnectionManager, plcPollingManager)
        writeStatisticsService = New WriteStatisticsService(diagnosticsPage, plcService, writeQueueService, plcPollingManager)
        alarmPage = New AlarmControl(plcService, settingsService, alarmHistoryService, alarmAcknowledgementService)
        alarmStatisticsService = New AlarmStatisticsService(plcService, alarmPage)
        connectionAnalyticsService = New ConnectionAnalyticsService(plcConfigurationRepository, plcConnectionManager, plcRecoveryManager)
        performanceDashboardService = New PerformanceDashboardService(dashboardService, readStatisticsService, writeStatisticsService, alarmStatisticsService, connectionAnalyticsService, runtimeStatisticsService)

        dashboardPage = New DashboardControl(dashboardService, readStatisticsService, writeStatisticsService, alarmStatisticsService, connectionAnalyticsService, runtimeStatisticsService, performanceDashboardService)
        plcMonitorPage = New PLCMonitorControl(plcService, loggingService, settingsService, pollingService, communicationSettingsService, tagRepository, plcConfigurationRepository, readStatisticsService, writeStatisticsService, plcConnectionManager, tagManagerPage, writeEngine, readEngine, pollingEngine)
        alarmHistoryPage = New AlarmHistoryControl(alarmHistoryService, alarmFilterService, alarmSearchService, alarmDetailsService, alarmAcknowledgementService, alarmExportService, tagRepository)
        alarmTimelinePage = New AlarmTimelineControl(alarmTimelineService, alarmDetailsService)
        alarmStatisticsPage = New AlarmStatisticsControl(alarmHistoryStatisticsService)
        alarmReportPage = New AlarmReportControl(alarmReportService, alarmExportService, alarmAcknowledgementService)

        alarmRuleEvaluationService = New AlarmRuleEvaluationService(alarmRuleRepository, tagRepository, plcConnectionManager, plcService.alarmService, readEngine)
        alarmRulePage = New AlarmRuleControl(alarmRuleRepository, tagRepository, plcConfigurationRepository, plcService.alarmService)

        logViewerService = New LogViewerService(loggingService)
        logFilterService = New LogFilterService(logViewerService)
        logSearchService = New LogSearchService(logFilterService)
        logExportService = New LogExportService(logSearchService)
        logViewerPage = New LogViewerControl(logViewerService, logFilterService, logSearchService, logFileService, logExportService)

        batchReadService = New BatchReadService(plcConnectionManager, tagRepository, runtimeStatisticsService)
        batchWriteService = New BatchWriteService(plcConnectionManager, tagRepository, writeEngine, runtimeStatisticsService)
        plcSnapshotService = New PlcSnapshotService(batchReadService, tagRepository)
        snapshotRestoreService = New SnapshotRestoreService(batchWriteService, plcSnapshotService)
        valueComparisonService = New ValueComparisonService(batchReadService, plcSnapshotService)
        snapshotPage = New SnapshotControl(plcSnapshotService, snapshotRestoreService, valueComparisonService, plcConfigurationRepository)
        writeHistoryPage = New WriteHistoryControl(tagWriteHistoryRepository)
        userManagementPage = New UserManagementControl(userRepository)
        emailNotificationsPage = New EmailSettingsControl(emailSettingsService)

        plcStatusService = New PLCStatusService(plcConfigurationRepository, plcConnectionManager, plcPollingManager, tagRepository)
        plcManagerPage = New PLCManagerControl(plcConfigurationRepository, plcConnectionManager, plcPollingManager, plcStatusService, plcRecoveryManager)
        watchTablePage = New WatchTableControl(watchListRepository, tagRepository, watchMonitoringService, watchHighlightService, watchRefreshService, watchAutoRefreshService, watchWriteService, watchModeService)

        trendService = New TrendService(tagRepository, trendColorManager, trendHistoryService, databaseManager)
        trendNavigationService = New TrendNavigationService(trendService)
        trendEngine = New TrendEngine(watchMonitoringService, trendService)

        ' trendService's own constructor just restored every Trend Series
        ' that survived from the last session (see TrendService.
        ' LoadPersistedSeries) - but TrendService has no reference to
        ' TrendEngine/WatchMonitoringService by design (it only ever
        ' manages Series, never touches polling), so those restored Tags
        ' still need the exact same WatchTag() call TrendControl.
        ' btnAddToTrend_Click makes for a newly-added one, or they'd sit on
        ' the chart with no live data flowing until a user manually
        ' removed and re-added each one.
        For Each restoredSeries As TrendSeries In trendService.GetSeries()
            trendEngine.WatchTag(restoredSeries.TagId)
        Next

        trendTimeRangeService = New TrendTimeRangeService(trendHistoryService, trendNavigationService)
        trendExportService = New TrendExportService(trendService, trendTimeRangeService, tagRepository)
        trendPage = New TrendControl(trendService, tagRepository, trendNavigationService, trendEngine, trendTimeRangeService, trendExportService)

        settingsPage = New SettingsControl(settingsService, plcService, pollingService, tagRepository, tagManagerPage, databaseManager, logFileService, pollingSettingsService, communicationSettingsService, loggingSettingsService, databaseSettingsService, backupService, themeSettingsService, languageSettingsService, tiaProjectService)
    End Sub

    Public Sub StopAllRuntimeServices()
        Try
            pollingService?.Stop()
            plcService?.Disconnect()
            plcConnectionManager?.DisconnectAll()
            plcPollingManager?.StopAll()
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "Form1.StopAllRuntimeServices")
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Blocks here, before any page loads or any background service
        ' starts (alarmRuleEvaluationService.Start()/trendEngine.Start()/
        ' AutoConnectIfConfigured below all run only after this returns).
        If Not AuthenticateUser() Then
            Application.Exit()
            Return
        End If

        SetupTitleLogo()
        SetupUserSidebarFooter()

        AddHandler loggingService.LogGenerated, AddressOf OnLogGenerated
        loggingService.StartNewSession()

        loggingService.LogInfo("Application Started", "Application")

        Dim settings = settingsService.Load()

        lblPollingValue.Text = settings.PollingInterval & " ms"
        pollingService.Interval = settings.PollingInterval
        maxStoredLogs = Math.Max(1, settings.MaxLogEntries)

        txtIP.Text = settings.IpAddress
        txtRack.Text = settings.Rack.ToString()
        txtSlot.Text = settings.Slot.ToString()
        lblPollingValue.Text = settings.PollingInterval.ToString() & " ms"
        AddHandler plcService.AlarmRaised, AddressOf PlcService_AlarmRaised
        AddHandler plcService.AlarmCleared, AddressOf PlcService_AlarmCleared
        AddHandler pollingService.PollRequested, AddressOf PollingService_PollRequested
        AddHandler plcService.Connected, AddressOf PlcService_Connected
        AddHandler plcService.Disconnected, AddressOf PlcService_Disconnected
        AddHandler plcService.TagWritten, AddressOf PlcService_TagWritten
        AddHandler plcService.ReadCompleted, AddressOf PlcService_ReadCompleted
        AddHandler plcService.ErrorOccurred, AddressOf PlcService_ErrorOccurred
        AddHandler pollingService.Started, AddressOf PollingService_Started
        AddHandler pollingService.Stopped, AddressOf PollingService_Stopped
        AddHandler plcService.TagChanged, AddressOf PlcService_TagChanged
        AddHandler plcService.PingUpdated,
           AddressOf PlcService_PingUpdated
        AddHandler plcMonitorPage.ReadFailed, AddressOf PlcMonitorPage_ReadFailed

        ' Sprint 3.3A - Unified Write Engine: the single subscription that
        ' feeds Write Success %/Last Write (WriteStatisticsService, read by
        ' the Dashboard and PLC Monitor's own status bar) for every writer
        ' in the app - PLC Monitor, Watch Write, Batch Write, and
        ' RetryPolicyService all raise the exact same WriteSucceeded/
        ' WriteFailed regardless of which one performed the write.
        AddHandler writeEngine.WriteSucceeded, AddressOf WriteEngine_WriteSucceeded
        AddHandler writeEngine.WriteFailed, AddressOf WriteEngine_WriteFailed

        cmbLogLevel.Items.Clear()

        cmbLogLevel.Items.Add("All")
        cmbLogLevel.Items.Add(LogLevel.Trace)
        cmbLogLevel.Items.Add(LogLevel.Debug)
        cmbLogLevel.Items.Add(LogLevel.Info)
        cmbLogLevel.Items.Add(LogLevel.Warning)
        cmbLogLevel.Items.Add(LogLevel.Error)
        cmbLogLevel.Items.Add(LogLevel.Critical)

        cmbLogLevel.SelectedIndex = 0


        UpdateConnectionUI(False)

        SetupResponsiveMenu()
        SetupAlarmSubmenu()

        LoadPage(dashboardPage)

        ' Unconditional, unlike pollingService.Start() (only ever started
        ' once a PLC actually connects) - alarm rules can reference
        ' several different PLCs, each connecting independently and on its
        ' own schedule, so this starts evaluating immediately and simply
        ' skips any rule whose PLC isn't connected yet (see
        ' AlarmRuleEvaluationService.OnTimerTick's own per-rule connection
        ' check) rather than waiting for one specific PLC's Connect.
        alarmRuleEvaluationService.Start()

        ' Root-cause fix, confirmed against a real report: TrendEngine was
        ' fully built (Sprint 17.5) and wired to WatchMonitoringService, but
        ' Start() was never called anywhere in the whole solution - its own
        ' ProcessIncomingValue guards on _isRunning first, so every single
        ' live value was silently dropped regardless of anything else being
        ' correct (a Tag genuinely being watched, its PLC genuinely
        ' polling). The Trend chart could never have shown a real point
        ' until this ran, no matter what else was fixed upstream of it.
        trendEngine.Start()

        AutoConnectIfConfigured(settings)

    End Sub

    ' Gives every nav Label a real icon and a top-of-sidebar toggle that
    ' collapses the menu to icon-only. Reuses IconService (the single
    ' authority for every icon in the app - see Sprint 31.3) rather than
    ' drawing anything new; the toggle button's Click just flips pnlMenu
    ' between its two fixed widths and hides/restores each Label's text -
    ' pnlContent (Dock=Fill) already reflows around whatever width pnlMenu
    ' ends up at.
    ' Shows LoginForm and blocks until it closes - used both for the
    ' one-time startup gate (Form1_Load) and for re-authenticating after
    ' "Log Out" (LblLogout_Click), so both paths share the exact same
    ' Register/Login/ChangePassword flow instead of two implementations.
    ' Returns False if the dialog was dismissed without a successful
    ' login/register - the caller is responsible for deciding what happens
    ' next (Application.Exit() at startup; also Application.Exit() after
    ' Log Out, since there is no sensible "stay in a signed-out app" state).
    Private Function AuthenticateUser() As Boolean

        ' "Oturumu açık tut" - re-resolves the User fresh from
        ' UserRepository rather than trusting the marker file's username
        ' alone, so a deactivated/deleted account or a since-forced
        ' password change is caught exactly the same way a real login
        ' attempt would catch it, never silently bypassed.
        Dim rememberedUsername As String = Nothing

        If RememberedSessionService.Instance.TryGetRememberedUsername(rememberedUsername) Then

            Dim rememberedUser As User = userRepository.FindByUsername(rememberedUsername)

            If rememberedUser IsNot Nothing AndAlso rememberedUser.IsActive AndAlso Not rememberedUser.MustChangePassword Then

                SessionService.Instance.CurrentUser = rememberedUser
                Return True

            End If

            RememberedSessionService.Instance.Forget()

        End If

        Using loginForm As New LoginForm(userRepository)

            If loginForm.ShowDialog(Me) <> DialogResult.OK Then
                Return False
            End If

            SessionService.Instance.CurrentUser = loginForm.AuthenticatedUser

        End Using

        Return True

    End Function

    ' Built once, right after the very first successful AuthenticateUser()
    ' call - pnlMenu already exists (Designer-built in the constructor), so
    ' this only ever needs to run once per process, unlike
    ' UpdateUserProfileCard() which runs after every login/re-login.
    '
    ' First cut of this card used the exact same blue as NavActiveColor
    ' for its own background, sitting flush against the (also-active-blue)
    ' Dashboard button right below it - the two read as one fused block
    ' with no boundary. Fixed two ways at once: pnlUserProfile itself keeps
    ' the sidebar's own dark tone and only Pads a smaller pnlProfileCard
    ' inset inside it (so the accent blue is visibly a *card*, framed by
    ' dark margin, not an edge-to-edge strip like every nav button already
    ' is), and pnlTitleDivider draws one explicit accent-colored hairline
    ' closing off the "POLAR" header above it.
    '
    ' Both new controls are inserted via SetChildIndex, in this exact
    ' order (divider first, then the profile panel) - see the method's own
    ' Same technique SetupResponsiveMenu already uses for every nav icon
    ' (a PictureBox sitting as lblTitle's own child, at a fixed offset from
    ' its top-left) - the branding image next to "POLAR" in
    ' the sidebar header, same AppLogoProvider both LoginForm's brand panel
    ' and this call load from. Silently skipped (lblTitle keeps its
    ' text-only look) if the asset is missing - never a reason to fail
    ' startup over a missing image.
    Private Sub SetupTitleLogo()

        Dim logoImage As Image = AppLogoProvider.TryLoad()

        If logoImage Is Nothing Then
            Return
        End If

        picTitleLogo = New PictureBox() With {
            .Image = logoImage,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .Size = New Size(TitleLogoWidth, 22),
            .Location = New Point(16, 13),
            .BackColor = Color.Transparent,
            .Cursor = Cursors.Hand
        }

        AddHandler picTitleLogo.Click, AddressOf BtnDashboard_Click

        lblTitle.Controls.Add(picTitleLogo)

        ' TextAlign=MiddleCenter (the Designer default) only ever centers
        ' the text itself within whatever Padding.Left leaves - it can't
        ' center the icon+text pair as one block once an icon sits to
        ' its left. CenterTitleLogoAndText computes both positions
        ' together instead.
        lblTitle.TextAlign = ContentAlignment.MiddleLeft

        CenterTitleLogoAndText()

    End Sub

    ' Centers the icon+"POLAR" pair as one visual block within the
    ' sidebar's current expanded width - called once from SetupTitleLogo
    ' and again from BtnMenuToggle_Click every time the sidebar re-expands,
    ' since ExpandedMenuWidth is the only width this centering ever
    ' applies to (BtnMenuToggle_Click positions the icon differently, on
    ' its own, while collapsed).
    Private Sub CenterTitleLogoAndText()

        If picTitleLogo Is Nothing Then
            Return
        End If

        Dim textSize As Size = TextRenderer.MeasureText("POLAR", lblTitle.Font)
        Dim totalWidth As Integer = TitleLogoWidth + TitleLogoGap + textSize.Width
        Dim startX As Integer = Math.Max(8, (ExpandedMenuWidth - totalWidth) \ 2)

        picTitleLogo.Location = New Point(startX, picTitleLogo.Location.Y)
        lblTitle.Padding = New Padding(startX + TitleLogoWidth + TitleLogoGap, lblTitle.Padding.Top, 0, lblTitle.Padding.Bottom)

    End Sub

    ' Built once, right after the very first successful AuthenticateUser()
    ' call - pnlMenu already exists (Designer-built in the constructor), so
    ' this only ever needs to run once per process, unlike
    ' UpdateUserProfileCard() which runs after every login/re-login.
    '
    ' First cut of this card used the exact same blue as NavActiveColor
    ' for its own background, sitting flush against the (also-active-blue)
    ' Dashboard button right below it - the two read as one fused block
    ' with no boundary. Fixed two ways at once: pnlUserProfile itself keeps
    ' the sidebar's own dark tone and only Pads a smaller pnlProfileCard
    ' inset inside it (so the accent blue is visibly a *card*, framed by
    ' dark margin, not an edge-to-edge strip like every nav button already
    ' is), and pnlTitleDivider draws one explicit accent-colored hairline
    ' closing off the "POLAR" header above it.
    '
    ' Both new controls are inserted via SetChildIndex, in this exact
    ' order (divider first, then the profile panel) - see the method's own
    ' remarks below for why the order matters. Plain pnlMenu.Controls.Add()
    ' alone would always land a new control at the very top of the whole
    ' Dock=Top stack (the same "last-added-ends-up-topmost" convention
    ' every nav button here already relies on), which is one level too
    ' high for either of these.
    '
    ' lblLogoutFooter stays Dock = Bottom, pinned to the sidebar's bottom
    ' edge exactly as before - only the "who's signed in" display moved.
    Private Sub SetupUserSidebarFooter()

        Dim sidebarDark As Color = Color.FromArgb(23, 32, 47)
        Dim accentBlue As Color = Color.FromArgb(37, 99, 235)

        Dim pnlTitleDivider As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 2,
            .BackColor = accentBlue
        }

        pnlMenu.Controls.Add(pnlTitleDivider)
        pnlMenu.Controls.SetChildIndex(pnlTitleDivider, pnlMenu.Controls.GetChildIndex(btnDashboard) + 1)

        pnlUserProfile = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 88,
            .BackColor = sidebarDark,
            .Padding = New Padding(12, 10, 12, 10)
        }

        Dim pnlProfileCard As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = accentBlue
        }

        picUserAvatar = New PictureBox() With {
            .Location = New Point(12, 14),
            .Size = New Size(44, 44),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .BackColor = Color.Transparent
        }

        lblProfileName = New Label() With {
            .Location = New Point(66, 12),
            .Size = New Size(140, 22),
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .AutoEllipsis = True
        }

        lblProfileCompany = New Label() With {
            .Location = New Point(66, 36),
            .Size = New Size(140, 26),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(255, 214, 10),
            .AutoEllipsis = True
        }

        pnlProfileCard.Controls.AddRange({picUserAvatar, lblProfileName, lblProfileCompany})
        pnlUserProfile.Controls.Add(pnlProfileCard)

        pnlMenu.Controls.Add(pnlUserProfile)

        ' Inserted at the same "just above Dashboard" target the divider
        ' used a moment ago - since the divider (and lblTitle above it)
        ' already occupy that slot, this push shifts them both up by one,
        ' landing pnlUserProfile directly between the divider and
        ' Dashboard. Final top-to-bottom order: lblTitle, divider,
        ' profile card, Dashboard.
        pnlMenu.Controls.SetChildIndex(pnlUserProfile, pnlMenu.Controls.GetChildIndex(btnDashboard) + 1)

        lblLogoutFooter = New Label() With {
            .Dock = DockStyle.Bottom,
            .Height = 46,
            .BackColor = Color.Transparent,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10.0F),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(20, 0, 0, 0),
            .Cursor = Cursors.Hand
        }
        AddHandler lblLogoutFooter.Click, AddressOf LblLogout_Click
        AddHandler lblLogoutFooter.MouseEnter, Sub(s, ev) lblLogoutFooter.BackColor = NavHoverColor
        AddHandler lblLogoutFooter.MouseLeave, Sub(s, ev) lblLogoutFooter.BackColor = Color.Transparent

        pnlMenu.Controls.Add(lblLogoutFooter)

        lblLogoutFooter.Text = LocalizationService.Instance.Translate(StringKeys.NavLogout)

        UpdateUserProfileCard()

    End Sub

    Private Sub UpdateUserProfileCard()

        Dim user = SessionService.Instance.CurrentUser

        ' "User Management"/"Email Notifications" nav entries used to be
        ' hidden/shown inside SettingsControl (RefreshUserCategoryVisibility)
        ' - now that they're their own top-level pages, the same Admin-only
        ' gate has to live here instead, re-checked on every login/re-login
        ' for the same reason RefreshUserCategoryVisibility was.
        Dim isAdmin As Boolean = SessionService.Instance.HasAtLeastRole(UserRole.Admin)
        btnUsers.Visible = isAdmin
        btnEmailNotifications.Visible = isAdmin

        If user Is Nothing Then

            lblProfileName.Text = ""
            lblProfileCompany.Text = ""
            picUserAvatar.Image = Nothing
            Return

        End If

        lblProfileName.Text = user.DisplayName
        lblProfileCompany.Text = If(String.IsNullOrWhiteSpace(user.CompanyName), user.Role.ToString(), user.CompanyName)

        Dim oldImage As Image = picUserAvatar.Image
        picUserAvatar.Image = CreateInitialsAvatar(user.DisplayName)
        oldImage?.Dispose()

    End Sub

    ' A small, solid-colored circle with the signed-in User's initials -
    ' "Ahmet Yılmaz" -> "AY", a single-word name/username -> its first
    ' letter alone. Purely decorative (no photo storage exists anywhere in
    ' this app), matching AlarmRuleControl.CreateStatusDot's own established
    ' draw-a-small-Bitmap-on-demand pattern.
    Private Function CreateInitialsAvatar(displayName As String) As Bitmap

        Dim initials As String = GetInitials(displayName)

        Dim bmp As New Bitmap(44, 44)

        Using g As Graphics = Graphics.FromImage(bmp)

            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Using brush As New SolidBrush(Color.FromArgb(255, 214, 10))
                g.FillEllipse(brush, 0, 0, 44, 44)
            End Using

            Using font As New Font("Segoe UI", 14.0F, FontStyle.Bold)
            Using textBrush As New SolidBrush(Color.FromArgb(37, 99, 235))
            Using format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

                g.DrawString(initials, font, textBrush, New RectangleF(0, 0, 44, 44), format)

            End Using
            End Using
            End Using

        End Using

        Return bmp

    End Function

    Private Function GetInitials(displayName As String) As String

        If String.IsNullOrWhiteSpace(displayName) Then
            Return "?"
        End If

        Dim parts As String() = displayName.Trim().Split({" "c}, StringSplitOptions.RemoveEmptyEntries)

        If parts.Length = 0 Then
            Return "?"
        ElseIf parts.Length = 1 Then
            Return parts(0).Substring(0, 1).ToUpperInvariant()
        Else
            Return (parts(0).Substring(0, 1) & parts(parts.Length - 1).Substring(0, 1)).ToUpperInvariant()
        End If

    End Function

    ' "Log Out": clears the session, then reuses the exact same
    ' AuthenticateUser() gate Form1_Load uses - Form1 itself, every already-
    ' running background service (polling/trend/alarm evaluation), and every
    ' PLC connection stay exactly as they were the whole time; only "who is
    ' currently signed in" changes. Canceling out of the re-login exits the
    ' app, same as canceling the very first login - there is no sensible
    ' "stay open but signed out" state for this app to be in.
    Private Sub LblLogout_Click(sender As Object, e As EventArgs)

        Dim t = LocalizationService.Instance

        Dim confirm = MessageBox.Show(Me,
            t.Translate(StringKeys.LogoutConfirmBody),
            t.Translate(StringKeys.LogoutConfirmTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirm <> DialogResult.Yes Then
            Return
        End If

        SessionService.Instance.CurrentUser = Nothing

        ' Otherwise AuthenticateUser() below would immediately auto-sign
        ' the same user back in via the remembered-session marker, and Log
        ' Out would never actually show the login prompt.
        RememberedSessionService.Instance.Forget()

        If Not AuthenticateUser() Then
            Application.Exit()
            Return
        End If

        UpdateUserProfileCard()
        LoadPage(dashboardPage)

    End Sub

    Private Sub SetupResponsiveMenu()

        Dim mapping As New List(Of (NavLabel As Label, Icon As IconType, Handler As EventHandler)) From {
            (btnDashboard, IconType.NavDashboard, New EventHandler(AddressOf btnDashboard_Click)),
            (btnPLCMonitor, IconType.NavPlcMonitor, New EventHandler(AddressOf btnPLCMonitor_Click)),
            (btnDiagnostics, IconType.NavDiagnostics, New EventHandler(AddressOf btnDiagnostics_Click)),
            (btnAlarms, IconType.NavAlarms, New EventHandler(AddressOf btnAlarms_Click)),
            (btnTagManager, IconType.NavTagManager, New EventHandler(AddressOf btnTagManager_Click)),
            (btnWatchTable, IconType.NavWatchTable, New EventHandler(AddressOf btnWatchTable_Click)),
            (btnPlcManager, IconType.NavPlcManager, New EventHandler(AddressOf btnPlcManager_Click)),
            (btnTrend, IconType.NavTrend, New EventHandler(AddressOf btnTrend_Click)),
            (btnSettings, IconType.NavSettings, New EventHandler(AddressOf btnSettings_Click)),
            (btnAlarmHistory, IconType.AlarmBell, New EventHandler(AddressOf btnAlarmHistory_Click)),
            (btnAlarmTimeline, IconType.StatusInfo, New EventHandler(AddressOf btnAlarmTimeline_Click)),
            (btnAlarmStatistics, IconType.ReportChart, New EventHandler(AddressOf btnAlarmStatistics_Click)),
            (btnAlarmReports, IconType.ReportDocument, New EventHandler(AddressOf btnAlarmReports_Click)),
            (btnAlarmRules, IconType.SettingsGear, New EventHandler(AddressOf btnAlarmRules_Click)),
            (btnLogViewer, IconType.ActionSearch, New EventHandler(AddressOf btnLogViewer_Click)),
            (btnSnapshots, IconType.ActionSave, New EventHandler(AddressOf btnSnapshots_Click)),
            (btnWriteHistory, IconType.ReportDocument, New EventHandler(AddressOf btnWriteHistory_Click)),
            (btnReports, IconType.NavReports, New EventHandler(AddressOf btnReports_Click)),
            (btnUsers, IconType.NavUsers, New EventHandler(AddressOf btnUsers_Click)),
            (btnEmailNotifications, IconType.NavEmail, New EventHandler(AddressOf btnEmailNotifications_Click))
        }

        Dim iconOptions As New IconOptions With {.Size = NavIconSize, .TintColor = Color.White}

        For Each entry In mapping

            Dim navLabel As Label = entry.NavLabel

            _navOriginalText(navLabel) = navLabel.Text
            navLabel.Padding = New Padding(48, navLabel.Padding.Top, 0, navLabel.Padding.Bottom)

            ' Transparent (not a flat color) so pnlMenu's own gradient Paint
            ' shows through continuously across every nav Label at rest -
            ' Label is one of the few WinForms controls with real
            ' SupportsTransparentBackColor support, so this isn't a hack.
            navLabel.BackColor = Color.Transparent

            Dim icon As New PictureBox() With {
                .Image = IconService.Instance.GetIcon(entry.Icon, iconOptions),
                .SizeMode = PictureBoxSizeMode.CenterImage,
                .Size = New Size(NavIconSize, NavIconSize),
                .BackColor = Color.Transparent,
                .Location = New Point(16, (navLabel.Height - NavIconSize) \ 2),
                .Cursor = Cursors.Hand
            }

            ' Label already owns the real navigation Click handler
            ' (Handles btnXxx.Click) - the icon just needs to trigger the
            ' same one, since a PictureBox sitting on top of the Label would
            ' otherwise swallow clicks that land on it.
            AddHandler icon.Click, entry.Handler

            navLabel.Controls.Add(icon)
            _navIcons(navLabel) = icon

            ' Hover feedback - a plain flat DimGray sidebar had none at all.
            ' Wired to both the Label and its child icon (same reason the
            ' Click handler above is wired twice), and skipped whenever this
            ' item is already the active/current page so hovering it can't
            ' visually demote its own selection highlight.
            Dim hoverEnter As New EventHandler(
                Sub(s, ev)
                    If Not ReferenceEquals(navLabel, _activeNavLabel) Then
                        navLabel.BackColor = NavHoverColor
                    End If
                End Sub)

            Dim hoverLeave As New EventHandler(
                Sub(s, ev)
                    If Not ReferenceEquals(navLabel, _activeNavLabel) Then
                        navLabel.BackColor = Color.Transparent
                    End If
                End Sub)

            AddHandler navLabel.MouseEnter, hoverEnter
            AddHandler navLabel.MouseLeave, hoverLeave
            AddHandler icon.MouseEnter, hoverEnter
            AddHandler icon.MouseLeave, hoverLeave

        Next

        _pageToNavLabel(dashboardPage) = btnDashboard
        _pageToNavLabel(plcMonitorPage) = btnPLCMonitor
        _pageToNavLabel(diagnosticsPage) = btnDiagnostics
        _pageToNavLabel(alarmPage) = btnAlarms
        _pageToNavLabel(tagManagerPage) = btnTagManager
        _pageToNavLabel(watchTablePage) = btnWatchTable
        _pageToNavLabel(plcManagerPage) = btnPlcManager
        _pageToNavLabel(trendPage) = btnTrend
        _pageToNavLabel(settingsPage) = btnSettings
        _pageToNavLabel(alarmHistoryPage) = btnAlarmHistory
        _pageToNavLabel(alarmTimelinePage) = btnAlarmTimeline
        _pageToNavLabel(alarmStatisticsPage) = btnAlarmStatistics
        _pageToNavLabel(alarmReportPage) = btnAlarmReports
        _pageToNavLabel(alarmRulePage) = btnAlarmRules
        _pageToNavLabel(logViewerPage) = btnLogViewer
        _pageToNavLabel(snapshotPage) = btnSnapshots
        _pageToNavLabel(writeHistoryPage) = btnWriteHistory
        _pageToNavLabel(reportsPage) = btnReports
        _pageToNavLabel(userManagementPage) = btnUsers
        _pageToNavLabel(emailNotificationsPage) = btnEmailNotifications

        Dim toggle As New Label() With {
            .Text = "☰",
            .Dock = DockStyle.Top,
            .Height = 32,
            .BackColor = Color.FromArgb(23, 32, 47),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 13.0F),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Cursor = Cursors.Hand,
            .Name = "btnMenuToggle"
        }
        AddHandler toggle.Click, AddressOf BtnMenuToggle_Click
        pnlMenu.Controls.Add(toggle)
        _menuToggleButton = toggle

    End Sub

    ' Collapsed by default; the chevron toggles it independently of
    ' navigation (clicking the chevron never loads a page, matching every
    ' other disclosure-triangle in this app's own UI conventions - Windows
    ' Explorer/VS Code style, not a new pattern invented here). Clicking
    ' "Alarms" itself (its text/background, not the chevron) always expands
    ' - see btnAlarms_Click - since navigating there and hiding its own
    ' children in that same click would be confusing; it never collapses on
    ' a second click, only the chevron does that.
    '
    ' Only the sub-items' TEXT indents (Padding.Left, bumped past the 48px
    ' SetupResponsiveMenu already gave every nav Label for icon space) -
    ' their icons stay at the exact same X every other nav icon uses.
    ' BtnMenuToggle_Click's icon-only mode re-centers/restores every icon
    ' to that same shared X and never reads Padding, so this indent can
    ' never be reset by toggling the sidebar's collapsed/expanded mode.
    Private Sub SetupAlarmSubmenu()

        _alarmSubNavLabels.AddRange({btnAlarmHistory, btnAlarmTimeline, btnAlarmStatistics, btnAlarmReports, btnAlarmRules})

        For Each subLabel As Label In _alarmSubNavLabels

            subLabel.Padding = New Padding(subLabel.Padding.Left + 20, subLabel.Padding.Top, subLabel.Padding.Right, subLabel.Padding.Bottom)
            subLabel.Visible = False

        Next

        _alarmChevron = New Label() With {
            .Text = "›",
            .AutoSize = False,
            .Dock = DockStyle.Right,
            .Width = 28,
            .BackColor = Color.Transparent,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 11.0F),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Cursor = Cursors.Hand,
            .Name = "btnAlarmSubmenuToggle"
        }

        AddHandler _alarmChevron.Click, AddressOf AlarmChevron_Click

        ' Same "a child control swallows the parent's own hover feedback"
        ' fix SetupResponsiveMenu already applies to every nav icon
        ' (AddHandler icon.MouseEnter/MouseLeave there) - without this,
        ' hovering exactly over the small chevron area would not show
        ' btnAlarms' own hover highlight.
        AddHandler _alarmChevron.MouseEnter,
            Sub(s, ev)
                If Not ReferenceEquals(btnAlarms, _activeNavLabel) Then
                    btnAlarms.BackColor = NavHoverColor
                End If
            End Sub

        AddHandler _alarmChevron.MouseLeave,
            Sub(s, ev)
                If Not ReferenceEquals(btnAlarms, _activeNavLabel) Then
                    btnAlarms.BackColor = Color.Transparent
                End If
            End Sub

        btnAlarms.Controls.Add(_alarmChevron)
        _alarmChevron.BringToFront()

    End Sub

    Private Sub AlarmChevron_Click(sender As Object, e As EventArgs)

        SetAlarmSubmenuExpanded(Not _alarmSubmenuExpanded)

    End Sub

    Private Sub SetAlarmSubmenuExpanded(expanded As Boolean)

        _alarmSubmenuExpanded = expanded

        For Each subLabel As Label In _alarmSubNavLabels
            subLabel.Visible = expanded
        Next

        _alarmChevron.Text = If(expanded, "⌄", "›")

    End Sub

    Private Sub BtnMenuToggle_Click(sender As Object, e As EventArgs)

        _menuCollapsed = Not _menuCollapsed

        pnlMenu.Width = If(_menuCollapsed, CollapsedMenuWidth, ExpandedMenuWidth)
        pnlMenu.PerformLayout()

        lblTitle.Text = If(_menuCollapsed, "", "POLAR")

        If picTitleLogo IsNot Nothing Then

            If _menuCollapsed Then
                Dim logoX As Integer = Math.Max(0, (CollapsedMenuWidth - picTitleLogo.Width) \ 2)
                picTitleLogo.Location = New Point(logoX, picTitleLogo.Location.Y)
            Else
                CenterTitleLogoAndText()
            End If

        End If

        ' CollapsedMenuWidth (56px) has no room for the profile card's Name/
        ' Company text or even a padded avatar - hidden outright while
        ' collapsed, the same "icon-only" reduction every nav Label's own
        ' text already undergoes above, rather than trying to squeeze a
        ' clipped card into a width it was never designed to fit.
        If pnlUserProfile IsNot Nothing Then
            pnlUserProfile.Visible = Not _menuCollapsed
        End If

        For Each pair In _navIcons

            Dim navLabel As Label = pair.Key
            Dim icon As PictureBox = pair.Value

            navLabel.Text = If(_menuCollapsed, "", _navOriginalText(navLabel))

            Dim iconX As Integer = If(_menuCollapsed, Math.Max(0, (navLabel.Width - NavIconSize) \ 2), 16)
            icon.Location = New Point(iconX, (navLabel.Height - NavIconSize) \ 2)

        Next

    End Sub

    ' -----------------------------------------------------------------
    ' Auto Connect on Startup
    ' -----------------------------------------------------------------

    Private Async Sub AutoConnectIfConfigured(settings As PLCSettings)

        If Not settings.AutoConnectOnStartup Then
            Return
        End If

        loggingService.LogInfo("Auto Connect on Startup is enabled - attempting connection.", "PLCService")

        Dim cpu As CpuType = PLCService.ParseCpuType(settings.CpuType)
        Dim connected As Boolean = False

        diagnosticsPage.PLCConnecting()

        ' Task.Run so a slow/unreachable PLC at app startup can't stall the
        ' UI before the main window has even finished loading.
        Await Task.Run(
            Sub()
                connected = plcService.Connect(
                    cpu,
                    settings.IpAddress,
                    settings.Rack,
                    settings.Slot,
                    settings.CommunicationTimeoutMs,
                    settings.EnableKeepAlive,
                    reason:=ConnectReason.AutomaticStartup)
            End Sub)

        If connected Then

            UpdateConnectionUI(True)
            connectionStartTime = System.DateTime.Now
            UpdateHealthStatus()

        Else

            ' No MessageBox - a failed auto-connect attempt is expected
            ' behavior (PLC may not be powered on yet) and must not block
            ' the operator with a popup on every app launch.
            loggingService.LogError("Auto Connect on Startup failed.", "PLCService")
            diagnosticsPage.PLCFault("Auto Connect on Startup failed.")

        End If

    End Sub

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        If Not ValidateSettings() Then
            Return
        End If

        Dim settings As New PLCSettings With {
        .IpAddress = txtIP.Text,
        .Rack = Integer.Parse(txtRack.Text),
        .Slot = Integer.Parse(txtSlot.Text),
        .CpuType = "S71200",
        .PollingInterval = Integer.Parse(lblPollingValue.Text.Replace(" ms", ""))
    }

        settingsService.Save(settings)
        loggingService.LogInfo("Settings changed.", "SettingsService")

        ConnectToPLC()

    End Sub


    Private Function ValidateSettings() As Boolean

        If String.IsNullOrWhiteSpace(txtIP.Text) Then
            MessageBox.Show("IP Address cannot be empty.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim ip As Net.IPAddress = Nothing

        If Not Net.IPAddress.TryParse(txtIP.Text, ip) Then
            MessageBox.Show("Invalid IP Address.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtIP.Focus()
            Return False
        End If

        Dim rack As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then
            MessageBox.Show("Rack must be numeric.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        If rack < 0 Then
            MessageBox.Show("Rack cannot be negative.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtRack.Focus()
            Return False
        End If

        Dim slot As Integer

        If Not Integer.TryParse(txtSlot.Text, slot) Then
            MessageBox.Show("Slot must be numeric.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        If slot < 0 Then
            MessageBox.Show("Slot cannot be negative.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            txtSlot.Focus()
            Return False
        End If

        Dim polling As Integer

        If Not Integer.TryParse(lblPollingValue.Text.Replace(" ms", ""), polling) Then
            MessageBox.Show("Polling Interval is invalid.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            Return False
        End If

        If polling < 100 OrElse polling > 60000 Then
            MessageBox.Show("Polling Interval must be between 100 and 60000 ms.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            Return False
        End If

        Return True

    End Function

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click

        DisconnectFromPLC()

    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        loggingService.LogInfo("Application Closed", "Application")
        DisconnectFromPLC(showMessage:=False, askConfirmation:=False)

        ' TIA Openness Out-of-Process Host Task: TiaOpennessHost.exe is a
        ' separate child process (only ever launched lazily, the first time
        ' a TIA operation is requested) - Shutdown() is a no-op if it was
        ' never started, and otherwise asks it to close its own
        ' TiaPortal/Project and exit before this process does.
        tiaProjectService.Shutdown()

    End Sub

    Private Sub ConnectToPLC()

        If plcService.IsConnected Then

            MessageBox.Show("PLC already connected.")
            Return

        End If

        If String.IsNullOrWhiteSpace(txtIP.Text) Then

            MessageBox.Show("Please enter an IP Address.")
            txtIP.Focus()
            Return

        End If

        Dim rack As Integer

        If Not Integer.TryParse(txtRack.Text, rack) Then

            MessageBox.Show("Rack must be a valid number.")
            txtRack.Focus()
            Return

        End If

        Dim slot As Integer

        If Not Integer.TryParse(txtSlot.Text, slot) Then

            MessageBox.Show("Slot must be a valid number.")
            txtSlot.Focus()
            Return

        End If



        Dim currentSettings As PLCSettings = settingsService.Load()
        Dim cpu As CpuType = PLCService.ParseCpuType(currentSettings.CpuType)

        diagnosticsPage.PLCConnecting()

        Dim connected As Boolean =
        plcService.Connect(cpu,
                           txtIP.Text.Trim(),
                           rack,
                           slot,
                           currentSettings.CommunicationTimeoutMs,
                           currentSettings.EnableKeepAlive,
                           reason:=ConnectReason.Manual)

        If connected Then

            UpdateConnectionUI(True)

            connectionStartTime = System.DateTime.Now
            pollingService.Start()

            UpdateHealthStatus()

            MessageBox.Show("PLC connected successfully.")

        Else

            UpdateConnectionUI(False)
            loggingService.LogError("PLC connection failed.", "PLCService")
            diagnosticsPage.PLCFault("PLC connection failed.")
            MessageBox.Show("PLC connection failed.")

        End If

    End Sub


    Private Sub DisconnectFromPLC(Optional showMessage As Boolean = True,
                                   Optional askConfirmation As Boolean = True)

        Try

            If plcService.IsConnected Then

                If askConfirmation AndAlso settingsService.Load().ConfirmBeforeDisconnect Then

                    Dim confirm As DialogResult = MessageBox.Show(
                        "Disconnect from the PLC?",
                        "Confirm Disconnect",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)

                    If confirm = DialogResult.No Then
                        Return
                    End If

                End If

                pollingService.Stop()
                plcService.Disconnect()
                connectionStartTime = Nothing
                lblConnectionTimeValue.Text = "00:00:00"

            End If

            UpdateConnectionUI(False)



            If showMessage Then
                MessageBox.Show("PLC connection has been disconnected.")
            End If

        Catch ex As Exception

            loggingService.LogException(ex, "PLCService")
            MessageBox.Show(ex.Message)

        End Try
        UpdateHealthStatus()


    End Sub

    Private Sub UpdateConnectionUI(isConnected As Boolean)

        If isConnected Then

            lblStatus.Text = "PLC Connected"
            lblStatus.ForeColor = Color.ForestGreen

            btnConnect.Enabled = False
            btnDisconnect.Enabled = True
            btnRead.Enabled = True
            btnWrite.Enabled = True

        Else

            lblStatus.Text = "PLC Disconnected"
            lblStatus.ForeColor = Color.Red

            btnConnect.Enabled = True
            btnDisconnect.Enabled = False
            btnRead.Enabled = False
            btnWrite.Enabled = False

        End If

    End Sub





    Private Sub ReadPLCData()

        Try

            ExecuteReadTask()
            ExecuteAlarmTask()
            ExecuteUiUpdateTask()

            ' A successful read produces no log entry - only the recovery
            ' from a prior failure is newsworthy.
            If connectionLost Then

                loggingService.LogInfo("Connection restored.", "PLCService")
                connectionLost = False

                ' IsConnected never actually dropped for this to have been a
                ' transient read glitch (otherwise the polling guard would
                ' have routed through AttemptAutomaticReconnect instead), so
                ' just move the indicator back to Connected without
                ' resetting the connection duration timer.
                diagnosticsPage.PLCCommunicationRestored()

            End If

            plcApplicationErrorLogged = False

        Catch ex As Exception

            ' Flapping-loop fix: an S7.Net exception this specific
            ' ("Received N bytes... expected M bytes" wrapping a complete,
            ' well-formed S7COMM error acknowledgement, Protocol ID 0x32 /
            ' ROSCTR 0x02) means the PLC actually replied - the socket is
            ' provably fine, only the requested item was rejected (e.g.
            ' "Object does not exist" for a DB/address that doesn't exist
            ' on this PLC/project). Treating that as "connection lost" and
            ' calling AttemptAutomaticReconnect cannot fix a rejected
            ' address - it only tears down and instantly re-establishes a
            ' perfectly healthy connection, which is exactly the
            ' Connected -> Reconnecting -> Connected flapping this branch
            ' exists to stop. connectionLost/AttemptAutomaticReconnect are
            ' deliberately never touched here.
            If S7ErrorResponseClassifier.IsApplicationErrorResponse(ex.Message) Then

                If Not plcApplicationErrorLogged Then
                    loggingService.LogError($"PLC rejected a read request (connection unaffected): {ex.Message}", "PLCService")
                    plcApplicationErrorLogged = True
                End If

                If connectionLost Then
                    loggingService.LogInfo("Connection restored.", "PLCService")
                    connectionLost = False
                    diagnosticsPage.PLCCommunicationRestored()
                End If

            ' Only log the transition into a failed state, not every
            ' failed cycle while the connection stays down. No MessageBox
            ' here: ReadPLCData() runs on a background thread during every
            ' polling cycle, and a modal dialog with no owner, popped from
            ' a ThreadPool thread once per failed cycle, is exactly what
            ' was stacking up dozens of unowned dialogs and making the
            ' whole app look hung whenever the PLC connection dropped. The
            ' Connection Lost/Restored log entries already communicate
            ' this via the Logs page and the health indicator.
            ElseIf Not connectionLost Then

                plcApplicationErrorLogged = False
                loggingService.LogError($"Connection lost: {ex.Message}", "PLCService")
                connectionLost = True
                diagnosticsPage.PLCFault($"Connection lost: {ex.Message}")

                ' Root-cause fix: waiting for the *next* poll cycle's
                ' "plcService.IsConnected" check to notice the drop is not
                ' reliable - per S7.Net's own documented behavior, IsConnected
                ' only updates "after a message send fails," and a plain
                ' timeout (as opposed to a connection reset) does not always
                ' count as that for the underlying socket - exactly the
                ' silent-failure case a physically unplugged Ethernet cable
                ' produces. This read attempt just failed for certain (we are
                ' in its Catch block), so that is used as the definitive
                ' "start reconnecting now" signal instead, rather than
                ' trusting IsConnected to have already flipped by the next
                ' tick.
                loggingService.LogWarning("Read failure confirmed - invoking AttemptAutomaticReconnect.", "PLCService")

                Try

                    AttemptAutomaticReconnect()

                Catch reconnectEx As Exception

                    ' Diagnostic safety net: a failure anywhere inside the
                    ' reconnect/UI-sync sequence must never look like "nothing
                    ' happened" - it is now always visible on the Logs page
                    ' even if some later step (e.g. touching a page's UI)
                    ' breaks.
                    loggingService.LogException(reconnectEx, "AttemptAutomaticReconnect")

                End Try

            End If

            diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=False)
            diagnosticsPage.RecordReadFailure()

        End Try

    End Sub

    Private Sub ExecuteReadTask()

        plcService.ReadAllTags(PLCTags.All)

    End Sub

    Private Sub ExecuteAlarmTask()

        plcService.alarmService.CheckForAlarms(PLCTags.All)

    End Sub

    Private Sub ExecuteUiUpdateTask()

        ReadIntegers()
        ReadBooleans()
        ReadStrings()

        lblLastReadValue.Text =
        System.DateTime.Now.ToString("HH:mm:ss")

        '--------------------------
        ' Ping Scheduler
        '--------------------------
        pingCounter += 1

        If pingCounter >= 10 Then

            UpdatePing()

            pingCounter = 0

        End If

        '--------------------------
        ' Connection Time Scheduler
        '--------------------------
        connectionCounter += 1

        If connectionCounter >= 1 Then

            If connectionStartTime.HasValue Then

                Dim elapsed As TimeSpan =
            System.DateTime.Now - connectionStartTime.Value

                lblConnectionTimeValue.Text =
            elapsed.ToString("hh\:mm\:ss")

            End If

            connectionCounter = 0

        End If

    End Sub



    Private Sub ReadIntegers()

        Dim hatNo As Short = CShort(PLCTags.HatNo.Value)
        lblHatNoValue.Text = hatNo.ToString()

        Dim istNo As Short = CShort(PLCTags.IstNo.Value)
        lblIstNoValue.Text = istNo.ToString()

        Dim pcBaslangicIstNo As Short =
    CShort(PLCTags.PCBaslangicIstNo.Value)
        lblPC_Baslangic_IstNoValue.Text = pcBaslangicIstNo.ToString()

    End Sub

    Private Sub ReadBooleans()

        Dim isEmri As Boolean = CBool(PLCTags.IsEmri.Value)
        lblIsEmriValue.Text = If(isEmri, "ON", "OFF")

        Dim rfidVar As Boolean = CBool(PLCTags.RfidVar.Value)
        lblRdifvarValue.Text = If(rfidVar, "YES", "NO")

        Dim harici As Boolean = CBool(PLCTags.Harici.Value)
        lblHariciValue.Text = If(harici, "YES", "NO")

        Dim paletVar As Boolean = CBool(PLCTags.PaletVar.Value)
        lblPaletVarValue.Text = If(paletVar, "YES", "NO")

        Dim otoCalismaIzni As Boolean = CBool(PLCTags.OtoCalismaIzni.Value)
        lblOtoCalismaİzniValue.Text = If(otoCalismaIzni, "YES", "NO")

    End Sub

    Private Sub ReadStrings()

        Dim seriNo As String = CStr(PLCTags.SeriNo.Value)
        lblSerinoValue.Text = seriNo

        Dim tipKodu As String = CStr(PLCTags.TipKodu.Value)
        lblTipkoduValue.Text = tipKodu

    End Sub














    Private Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        If Not plcService.IsConnected Then

            MessageBox.Show("PLC is not connected.")
            Return

        End If

        If String.IsNullOrWhiteSpace(txtWriteValue.Text) Then

            MessageBox.Show("Please enter a value.")
            Return

        End If

        Try

            Select Case cmbWriteVariable.Text

                Case "HatNo"

                    If Not WriteInteger(PLCTags.HatNo,
                        txtWriteValue.Text,
                        "Invalid HatNo value.") Then
                        Return
                    End If

                Case "IstNo"

                    If Not WriteInteger(PLCTags.IstNo,
                        txtWriteValue.Text,
                        "Invalid IstNo value.") Then
                        Return
                    End If

                Case "PC_Baslangic_IstNo"

                    If Not WriteInteger(PLCTags.PCBaslangicIstNo,
                        txtWriteValue.Text,
                        "Invalid PC_Baslangic_IstNo value.") Then
                        Return
                    End If

                Case "IsEmri"

                    If Not WriteBoolean(PLCTags.IsEmri,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "RfidVar"

                    If Not WriteBoolean(PLCTags.RfidVar,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "Harici"

                    If Not WriteBoolean(PLCTags.Harici,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "OtoCalismaIzni"

                    If Not WriteBoolean(PLCTags.OtoCalismaIzni,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "PaletVar"

                    If Not WriteBoolean(PLCTags.PaletVar,
                        txtWriteValue.Text,
                        "Please enter ON/OFF, TRUE/FALSE, YES/NO or 1/0.") Then
                        Return
                    End If

                Case "Seri_No"

                    Dim seriNoValue As String = txtWriteValue.Text.Trim()

                    If String.IsNullOrWhiteSpace(seriNoValue) Then
                        MessageBox.Show("Please enter a serial number.")
                        Return
                    End If

                    WriteString(PLCTags.SeriNo,
                seriNoValue)

                Case "Tip_Kodu"

                    Dim tipKoduValue As String = txtWriteValue.Text.Trim()

                    If String.IsNullOrWhiteSpace(tipKoduValue) Then
                        MessageBox.Show("Please enter a type code.")
                        Return
                    End If

                    WriteString(PLCTags.TipKodu,
                tipKoduValue)

                Case Else

                    MessageBox.Show("Please select a variable.")
                    Return

            End Select

            MessageBox.Show("Write successful.")

            ReadPLCData()

        Catch ex As Exception

            loggingService.LogException(ex, "PLCService")
            diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=True)

            MessageBox.Show("Write Error : " & ex.Message)

        End Try
    End Sub


    Private Function WriteInteger(tag As PLCTag,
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


    Private Function WriteBoolean(tag As PLCTag,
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


    Private Sub WriteString(tag As PLCTag,
                        value As String)

        EnqueueWrite(tag, value)



    End Sub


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

    Private Sub EnqueueWrite(tag As PLCTag, value As Object)

        Dim request As New WriteRequest(tag, value)

        writeQueueService.Enqueue(request)
        loggingService.LogInfo(
    $"Write queued : {tag.Name} = {value}", "WriteQueueService")

        ' Request an immediate poll so the queued write will be processed
        pollingService.RequestImmediatePoll()

    End Sub



    ' Private Sub plcTimer_Tick(sender As Object, e As EventArgs) Handles plcTimer.Tick

    ' If Not plcService.IsConnected Then
    'Return
    '  End If

    '   ReadPLCData()

    ' End Sub


    Private Async Sub UpdatePing()

        ' Ping.Send() blocks for up to 1000ms; SendPingAsync keeps whichever
        ' thread called this (UI thread on the very first read after
        ' Connect) from stalling.

        Try

            Dim ip As String = txtIP.Text.Trim()

            Using ping As New Ping()

                Dim reply = Await ping.SendPingAsync(ip, 1000)

                If reply.Status = IPStatus.Success Then

                    lblPingValue.Text = reply.RoundtripTime & " ms"

                Else

                    lblPingValue.Text = "Timeout"

                End If

            End Using

        Catch

            lblPingValue.Text = "Error"

        End Try

    End Sub




    Private Sub OnLogGenerated(entry As LogEntry)

        If InvokeRequired Then
            Invoke(Sub() OnLogGenerated(entry))
            Return
        End If

        allLogs.Add(entry)

        If allLogs.Count > maxStoredLogs Then
            allLogs.RemoveAt(0)
        End If

        ' Append just the new entry instead of clearing and rebuilding the
        ' whole ListBox (RefreshLogList did that on every single log event,
        ' which is O(allLogs.Count) and got slower the longer the app ran).
        ' A full rebuild is still used - and still cheap, now that allLogs
        ' is bounded - when the level filter changes; see
        ' cmbLogLevel_SelectedIndexChanged.
        If Not currentLogLevel.HasValue OrElse entry.Severity = currentLogLevel.Value Then

            lstLogs.Items.Add(
                $"{entry.Time:HH:mm:ss.fff} [{entry.Severity}] {entry.Message}")

            If lstLogs.Items.Count > maxStoredLogs Then
                lstLogs.Items.RemoveAt(0)
            End If

            lstLogs.TopIndex = lstLogs.Items.Count - 1

        End If

    End Sub




    Private Async Sub PollingService_PollRequested()

        If pollCycleInProgress Then
            Return
        End If

        pollCycleInProgress = True

        Try

            Await Task.Run(
            Sub()

                If Not plcService.IsConnected Then
                    AttemptAutomaticReconnect()
                    Return
                End If

                Dim hasPendingWrite As Boolean = writeQueueService.HasItems

                If hasPendingWrite Then

                    ' Times only the existing queued-write execution below -
                    ' the one place a queued write is actually sent to the
                    ' PLC, regardless of which page enqueued it. No extra
                    ' write, no new timer.
                    Dim writeStopwatch As Stopwatch = Stopwatch.StartNew()

                    Try

                        loggingService.LogInfo("Write started.", "PLCService")
                        plcService.ProcessWriteQueue(writeQueueService)
                        loggingService.LogInfo("Write completed.", "PLCService")

                        writeStopwatch.Stop()
                        diagnosticsPage.RecordWriteSuccess(writeStopwatch.ElapsedMilliseconds)

                    Catch ex As Exception

                        writeStopwatch.Stop()
                        loggingService.LogError($"Write failed: {ex.Message}", "PLCService")
                        diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=True)
                        diagnosticsPage.RecordWriteFailure()

                    End Try

                End If

                ReadPLCData()

            End Sub)

        Catch ex As Exception

            loggingService.LogException(ex, "PollingService")

        Finally

            pollCycleInProgress = False

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' Reconnect Automatically - runs on the polling background thread
    ' (already inside Task.Run), so the attempt/delay loop below never
    ' touches the UI thread. pollCycleInProgress stays True for the whole
    ' sequence, so ticks that fire while reconnecting are simply skipped
    ' rather than starting an overlapping attempt.
    ' -----------------------------------------------------------------

    ' PLC Monitor / PLC Manager Connection Sync fix: matches ip/rack/slot
    ' against the saved PLCConfigurations the same way PLCMonitorControl's
    ' own ResolveCurrentPlcId() already does, so AttemptAutomaticReconnect
    ' can tell plcConnectionManager about a reconnect of the shared
    ' plcService without duplicating a second matching rule.
    Private Function ResolveConfiguredPlcId(ipAddress As String, rack As Integer, slot As Integer) As Guid?

        For Each config As PLCConfiguration In plcConfigurationRepository.GetAll()

            If String.Equals(config.IPAddress, ipAddress, StringComparison.OrdinalIgnoreCase) AndAlso
               config.Rack = rack AndAlso config.Slot = slot Then

                Return config.Id

            End If

        Next

        Return Nothing

    End Function

    Private Sub AttemptAutomaticReconnect()

        Dim settings As PLCSettings = settingsService.Load()

        loggingService.LogInfo(
            $"AttemptAutomaticReconnect entered. Ip={settings.IpAddress}, Rack={settings.Rack}, Slot={settings.Slot}.",
            "PLCService")

        ' By explicit user choice, a detected drop always shows "Bağlantı
        ' koptu - tekrar bağlanılıyor..." and always retries, regardless of
        ' Settings' "Reconnect Automatically" toggle - that setting no
        ' longer gates this call. MaxReconnectAttempts/ReconnectDelaySeconds
        ' below still come from Settings, so retry count/pacing stays
        ' configurable even though whether to retry at all no longer is.
        loggingService.LogWarning("Attempting automatic reconnect...", "PLCService")
        diagnosticsPage.PLCReconnecting()
        plcMonitorPage.ShowReconnecting()

        Dim cpu As CpuType = PLCService.ParseCpuType(settings.CpuType)
        Dim attempt As Integer = 0
        Dim connected As Boolean = False

        While attempt < settings.MaxReconnectAttempts AndAlso Not connected

            attempt += 1

            connected = plcService.Connect(
                cpu,
                settings.IpAddress,
                settings.Rack,
                settings.Slot,
                settings.CommunicationTimeoutMs,
                settings.EnableKeepAlive,
                reason:=ConnectReason.AutomaticReconnect)

            If Not connected AndAlso attempt < settings.MaxReconnectAttempts Then
                Threading.Thread.Sleep(settings.ReconnectDelaySeconds * 1000)
            End If

        End While

        Dim plcId As Guid? = ResolveConfiguredPlcId(settings.IpAddress, settings.Rack, settings.Slot)

        If connected Then

            loggingService.LogInfo("Connection restored.", "PLCService")
            connectionLost = False

            ' PLC Monitor / PLC Manager Connection Sync fix: re-registers the
            ' now-reconnected shared plcService with plcConnectionManager
            ' (RegisterExternalConnection is safe to call again - it only
            ' updates tracking, never opens a second connection) so
            ' PLCManagerControl's grid reflects the recovery immediately,
            ' exactly like a fresh manual connect from PLC Monitor already
            ' does in PLCMonitorControl.ConnectToPLC.
            If plcId.HasValue Then
                plcConnectionManager.RegisterExternalConnection(plcId.Value, plcService)
            End If

        Else

            Dim failureReason As String =
                $"Automatic reconnect failed after {settings.MaxReconnectAttempts} attempt(s)."

            loggingService.LogError(failureReason, "PLCService")
            diagnosticsPage.PLCFault(failureReason)
            diagnosticsPage.RecordCommunicationError(CommErrorType.ReconnectFailed, failureReason)
            plcMonitorPage.ShowReconnectFailed()

            ' Brings plcConnectionManager's tracked state back in sync with
            ' reality now that recovery has definitively given up - the same
            ' fix PLCRecoveryManager.RunRecovery's own failure branch already
            ' applies for manager-owned connections.
            If plcId.HasValue AndAlso plcConnectionManager.IsConnected(plcId.Value) Then
                plcConnectionManager.Disconnect(plcId.Value)
            End If

        End If

    End Sub

    Private Sub PlcService_Connected()

        ' Root-cause fix: PLCService.Connected can now be raised from a
        ' background thread (PLCMonitorControl.ConnectToPLC and
        ' AttemptAutomaticReconnect both call plcService.Connect() inside
        ' Task.Run) - this handler used to run entirely on whatever thread
        ' raised the event. pollingService.Start() (System.Windows.Forms.
        ' Timer.Enabled = True) creates its hidden timer window on the FIRST
        ' thread that ever calls it; a ThreadPool thread has no message
        ' pump, so a timer whose handle was created there never actually
        ' ticks again for the rest of the app's lifetime - silently, with no
        ' exception - which is exactly why polling (and therefore every
        ' later drop-detection/reconnect check that depends on it) could
        ' stop working the very first time a PLC was connected from
        ' PLCMonitorControl instead of Form1's own (UI-thread, synchronous)
        ' Connect button. Marshaling the whole handler to the UI thread
        ' guarantees the timer is always started from there.
        If InvokeRequired Then
            Invoke(Sub() PlcService_Connected())
            Return
        End If

        loggingService.LogInfo("PLC connected.", "PLCService")

        pollingService.Start()
        ReadPLCData()

        diagnosticsPage.PLCConnected()
        diagnosticsPage.RecordConnectionSuccess(plcService.LastConnectReason)

        ' PLC Monitor / PLC Manager Connection Sync fix: fires for every
        ' successful connect of the shared plcService, regardless of which
        ' page or mechanism triggered it (PLCMonitorControl's own Connect
        ' button already sets this same visual state itself, so this is a
        ' harmless refresh there; for AttemptAutomaticReconnect's reconnect
        ' success, this is the only place that sets it).
        plcMonitorPage.ShowConnected()

    End Sub

    Private Sub PlcService_Disconnected()

        If InvokeRequired Then
            Invoke(Sub() PlcService_Disconnected())
            Return
        End If

        loggingService.LogInfo("PLC disconnected.", "PLCService")

        diagnosticsPage.PLCDisconnected()

    End Sub
    Private Sub PlcService_PingUpdated(ping As String)

        diagnosticsPage.UpdatePingValue(ping)

    End Sub

    Private Sub PlcService_TagWritten(tag As PLCTag)

        ' Per-tag detail is development-only noise now that "Write Started" /
        ' "Write Completed" already cover the write operation itself.
        diagnosticsPage.PLCTagWritten()

    End Sub

    ' Sprint 3.3A - Unified Write Engine: WriteEngine.WriteSucceeded/
    ' WriteFailed fire for every write in the app regardless of source
    ' (PLC Monitor, Watch Write, Batch Write, RetryPolicyService) or
    ' calling thread - RecordWriteSuccess/RecordWriteFailure already
    ' self-marshal to the UI thread (InvokeRequired/Invoke guards inside
    ' DiagnosticsControl), so no extra thread handling is needed here.
    Private Sub WriteEngine_WriteSucceeded(plcService As PLCService, tag As Tag, value As Object, durationMs As Long)

        diagnosticsPage.RecordWriteSuccess(durationMs)
        tagWriteHistoryService.RecordFromWriteEngine(tag, value, durationMs, success:=True)

    End Sub

    Private Sub WriteEngine_WriteFailed(plcService As PLCService, tag As Tag, value As Object, errorMessage As String)

        diagnosticsPage.RecordWriteFailure()
        tagWriteHistoryService.RecordFromWriteEngine(tag, value, durationMs:=0, success:=False)

    End Sub

    Private Sub PlcService_ReadCompleted()

        diagnosticsPage.PLCReadCompleted()

    End Sub

    Private Sub PlcService_ErrorOccurred(message As String)

        If InvokeRequired Then
            Invoke(Sub() PlcService_ErrorOccurred(message))
            Return
        End If

        loggingService.LogError(message, "PLCService")

        ' PLCService.ErrorOccurred fires for every failed Connect() attempt
        ' regardless of which page initiated it (Form1's own Connect button
        ' or PLCMonitorControl's), so this is the one place that needs to
        ' catch PLCMonitorControl's connect failures for the indicator too,
        ' without giving that page its own DiagnosticsControl reference.
        diagnosticsPage.PLCFault(message)

        ' Same reasoning applies to the Communication Errors panel: this is
        ' the one place that sees every failed Connect() attempt (manual,
        ' auto-startup, or a single attempt inside the reconnect loop),
        ' regardless of which page or sequence triggered it.
        diagnosticsPage.RecordCommunicationError(CommErrorType.ConnectionLost, message)

    End Sub

    ' PLCMonitorControl's Read button runs its own independent read pipeline
    ' (not Form1's polling-cycle ReadPLCData), so it cannot reach
    ' RecordCommunicationError on its own without a DiagnosticsControl
    ' reference. It already logs and shows the error itself; this handler
    ' only adds the Communication Errors panel reporting, exactly once per
    ' real failed read, via the same RecordCommunicationError used by
    ' Form1's own read cycle.
    Private Sub PlcMonitorPage_ReadFailed(ex As Exception)

        diagnosticsPage.RecordCommunicationError(ex, isWriteContext:=False)
        diagnosticsPage.RecordReadFailure()

    End Sub

    Private Sub PollingService_Started()

        loggingService.LogInfo("Polling started.", "PollingService")
        diagnosticsPage.PollingStarted()

    End Sub

    Private Sub PollingService_Stopped()

        loggingService.LogInfo("Polling stopped.", "PollingService")
        diagnosticsPage.PollingStopped()

    End Sub

    Private Sub cmbLogLevel_SelectedIndexChanged(
    sender As Object,
    e As EventArgs) _
    Handles cmbLogLevel.SelectedIndexChanged

        If cmbLogLevel.SelectedItem.ToString() = "All" Then

            currentLogLevel = Nothing

        Else

            currentLogLevel =
            CType(cmbLogLevel.SelectedItem, LogLevel)

        End If

        RefreshLogList()

    End Sub


    Private Sub RefreshLogList()

        lstLogs.Items.Clear()

        For Each log In allLogs

            If currentLogLevel.HasValue Then

                If log.Severity <> currentLogLevel.Value Then
                    Continue For
                End If

            End If

            lstLogs.Items.Add(
                $"{log.Time:HH:mm:ss.fff} [{log.Severity}] {log.Message}")

        Next

        If lstLogs.Items.Count > 0 Then
            lstLogs.TopIndex = lstLogs.Items.Count - 1
        End If

    End Sub


    Private Sub PlcService_TagChanged(change As TagChange)

        If InvokeRequired Then
            Invoke(Sub() PlcService_TagChanged(change))
            Return
        End If

        dgvTagHistory.Rows.Insert(
            0,
            change.Time.ToString("HH:mm:ss"),
            change.TagName,
            change.OldValue,
            change.NewValue
        )

        If dgvTagHistory.Rows.Count > 100 Then
            dgvTagHistory.Rows.RemoveAt(dgvTagHistory.Rows.Count - 1)
        End If

    End Sub




    Private Sub UpdateHealthStatus()

        If Not plcService.IsConnected Then

            lblHealthStatus.Text = "Critical"
            lblHealthStatus.ForeColor = Color.Red
            Return

        End If

        If plcService.ActiveAlarmCount > 0 Then

            lblHealthStatus.Text = "Warning"
            lblHealthStatus.ForeColor = Color.DarkOrange
            Return

        End If

        lblHealthStatus.Text = "Healthy"
        lblHealthStatus.ForeColor = Color.Green

    End Sub



    Private Sub PlcService_AlarmRaised(alarm As PLCAlarm)

        Dim oldValue As String =
            If(alarm.OldValue Is Nothing, "(null)", alarm.OldValue.ToString())

        Dim newValue As String =
            If(alarm.NewValue Is Nothing, "(null)", alarm.NewValue.ToString())

        loggingService.LogWarning(
            $"Alarm raised: {alarm.Message}", "AlarmService")

        dgvAlarms.Rows.Insert(
            0,
            alarm.Time.ToString("HH:mm:ss"),
            alarm.Severity.ToString(),
            alarm.TagName,
            oldValue,
            newValue)

        Dim row As DataGridViewRow = dgvAlarms.Rows(0)

        Select Case alarm.Severity
            Case AlarmSeverity.Info
                row.DefaultCellStyle.BackColor = Color.LightGreen

            Case AlarmSeverity.Warning
                row.DefaultCellStyle.BackColor = Color.Khaki

            Case AlarmSeverity.Error
                row.DefaultCellStyle.BackColor = Color.LightCoral
        End Select

        lblAlarmStatus.Text = "Alarm Status : ACTIVE"
        lblAlarmStatus.ForeColor = Color.Red
        SystemSounds.Exclamation.Play()

        lblActiveAlarmCount.Text = $"Active Alarms : {plcService.ActiveAlarmCount}"

        UpdateHealthStatus()
        diagnosticsPage.AlarmRaised()
    End Sub


    Private Sub PlcService_AlarmCleared(alarm As PLCAlarm)

        loggingService.LogInfo(
            $"Alarm cleared: {alarm.Message}", "AlarmService")

        For Each row As DataGridViewRow In dgvAlarms.Rows

            If row.IsNewRow Then Continue For

            If row.Cells(2).Value IsNot Nothing AndAlso
               row.Cells(2).Value.ToString() = alarm.TagName Then

                dgvAlarms.Rows.Remove(row)
                Exit For

            End If

        Next

        lblActiveAlarmCount.Text = $"Active Alarms : {plcService.ActiveAlarmCount}"

        If dgvAlarms.Rows.Count = 0 Then

            lblAlarmStatus.Text = "Alarm Status : NORMAL"
            lblAlarmStatus.ForeColor = Color.Green

        End If

        UpdateHealthStatus()

        diagnosticsPage.AlarmCleared()
    End Sub


    Private Sub LoadPage(page As UserControl)

        If pnlContent.Controls.Contains(page) Then
            Return
        End If

        pnlContent.SuspendLayout()

        pnlContent.Controls.Clear()

        page.Dock = DockStyle.Fill

        pnlContent.Controls.Add(page)

        pnlContent.ResumeLayout()

        ' Every nav page is constructed once and kept alive off-tree while
        ' some other page is docked (see each page's own "never disposed,
        ' just docked/undocked" VisibleChanged handlers) - a theme/language
        ' change that happens while THIS page isn't the one docked never
        ' reaches it, since ThemeService.ApplyTheme/LocalizationService.
        ' ApplyLanguage only walk Application.OpenForms (Form1 and whatever
        ' currently sits inside pnlContent). Catching it up here, the
        ' moment it's actually shown, mirrors SettingsForm.ShowCategory's
        ' identical fix for its own category pages.
        ThemeService.Instance.ApplyThemeToControl(page)
        LocalizationService.Instance.ApplyLanguageToControl(page)

        Dim navLabel As Label = Nothing

        If _pageToNavLabel.TryGetValue(page, navLabel) Then
            SetActiveNav(navLabel)
        End If

    End Sub

    ' The sidebar previously had no way to tell which page was currently
    ' open - every nav Label sat at the same flat color regardless. Resets
    ' whatever was previously active back to the default (never the hover
    ' color, even if the mouse happens to still be over it) before applying
    ' the new highlight.
    Private Sub SetActiveNav(navLabel As Label)

        If _activeNavLabel IsNot Nothing Then
            _activeNavLabel.BackColor = Color.Transparent
            _activeNavLabel.Font = New Font(_activeNavLabel.Font, FontStyle.Regular)
        End If

        navLabel.BackColor = NavActiveColor
        navLabel.Font = New Font(navLabel.Font, FontStyle.Bold)
        _activeNavLabel = navLabel

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click

        LoadPage(dashboardPage)

    End Sub

    Private Sub btnPLCMonitor_Click(sender As Object, e As EventArgs) Handles btnPLCMonitor.Click

        LoadPage(plcMonitorPage)

    End Sub

    Private Sub btnDiagnostics_Click(sender As Object, e As EventArgs) Handles btnDiagnostics.Click

        LoadPage(diagnosticsPage)

    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click

        LoadPage(settingsPage)

    End Sub

    Private Sub btnAlarms_Click(sender As Object, e As EventArgs) Handles btnAlarms.Click

        LoadPage(alarmPage)
        SetAlarmSubmenuExpanded(True)

    End Sub

    Private Sub btnTagManager_Click(sender As Object, e As EventArgs) Handles btnTagManager.Click

        LoadPage(tagManagerPage)

    End Sub

    Private Sub btnWatchTable_Click(sender As Object, e As EventArgs) Handles btnWatchTable.Click

        LoadPage(watchTablePage)

    End Sub

    Private Sub btnPlcManager_Click(sender As Object, e As EventArgs) Handles btnPlcManager.Click

        LoadPage(plcManagerPage)

    End Sub

    Private Sub btnTrend_Click(sender As Object, e As EventArgs) Handles btnTrend.Click

        LoadPage(trendPage)

    End Sub

    Private Sub btnAlarmHistory_Click(sender As Object, e As EventArgs) Handles btnAlarmHistory.Click

        LoadPage(alarmHistoryPage)

    End Sub

    Private Sub btnAlarmTimeline_Click(sender As Object, e As EventArgs) Handles btnAlarmTimeline.Click

        LoadPage(alarmTimelinePage)

    End Sub

    Private Sub btnAlarmStatistics_Click(sender As Object, e As EventArgs) Handles btnAlarmStatistics.Click

        LoadPage(alarmStatisticsPage)

    End Sub

    Private Sub btnAlarmReports_Click(sender As Object, e As EventArgs) Handles btnAlarmReports.Click

        LoadPage(alarmReportPage)

    End Sub

    Private Sub btnAlarmRules_Click(sender As Object, e As EventArgs) Handles btnAlarmRules.Click

        LoadPage(alarmRulePage)
        SetAlarmSubmenuExpanded(True)

    End Sub

    Private Sub btnLogViewer_Click(sender As Object, e As EventArgs) Handles btnLogViewer.Click

        LoadPage(logViewerPage)

    End Sub

    Private Sub btnSnapshots_Click(sender As Object, e As EventArgs) Handles btnSnapshots.Click

        LoadPage(snapshotPage)

    End Sub

    Private Sub btnWriteHistory_Click(sender As Object, e As EventArgs) Handles btnWriteHistory.Click

        LoadPage(writeHistoryPage)

    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click

        LoadPage(reportsPage)

    End Sub

    Private Sub btnUsers_Click(sender As Object, e As EventArgs) Handles btnUsers.Click

        LoadPage(userManagementPage)

    End Sub

    Private Sub btnEmailNotifications_Click(sender As Object, e As EventArgs) Handles btnEmailNotifications.Click

        LoadPage(emailNotificationsPage)

    End Sub

End Class




