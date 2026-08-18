''' <summary>
''' Sprint 31.3: catalog of every icon glyph IconService can render, grouped
''' by the UI category the spec named (Navigation/Dashboard/Status/Alarm/
''' PLC/Report/Settings/Toolbar/Menu). Each value maps to exactly one
''' procedurally-drawn vector glyph in IconService - adding a new icon means
''' adding one value here and one Case in IconService's drawer.
''' </summary>
Public Enum IconType

    ' Navigation (Form1's left-hand nav bar; one per page)
    NavDashboard
    NavPlcMonitor
    NavDiagnostics
    NavAlarms
    NavLogs
    NavTagManager
    NavWatchTable
    NavPlcManager
    NavTrend
    NavSettings
    NavUsers
    NavEmail
    NavReports

    ' Dashboard / KPI cards
    KpiConnectedPlcs
    KpiActiveAlarms
    KpiThroughput
    KpiSystemHealth

    ' Status (connection/health indicators)
    StatusConnected
    StatusDisconnected
    StatusWarning
    StatusError
    StatusSuccess
    StatusInfo

    ' Alarm
    AlarmBell
    AlarmActive
    AlarmCleared
    AlarmAcknowledge

    ' PLC
    PlcDevice
    PlcConnect
    PlcDisconnect
    PlcCpu

    ' Report
    ReportDocument
    ReportExport
    ReportPrint
    ReportChart

    ' Settings
    SettingsGear
    SettingsCommunication
    SettingsDatabase
    SettingsLanguage
    SettingsTheme

    ' Toolbar / generic actions (reused across TagManager, PLCManager, Alarm
    ' History, Watch Table, etc.)
    ActionAdd
    ActionEdit
    ActionDelete
    ActionRefresh
    ActionSave
    ActionCancel
    ActionExport
    ActionImport
    ActionSearch
    ActionFilter
    ActionClose
    ActionPlay
    ActionStop

    ' Menu / shell
    MenuAbout
    MenuHelp
    MenuExit

End Enum
