Imports System

''' <summary>
''' Sprint 31.1: Options configuration for customizing ProfessionalDashboardControl layout and rendering.
''' </summary>
Public Class DashboardLayoutOptions

    ''' <summary>
    ''' If True, renders top KPI Summary cards. Defaults to True.
    ''' </summary>
    Public Property ShowKpiCards As Boolean = True

    ''' <summary>
    ''' If True, renders the PLC Overview panel. Defaults to True.
    ''' </summary>
    Public Property ShowPlcOverview As Boolean = True

    ''' <summary>
    ''' If True, renders the Alarm Summary panel. Defaults to True.
    ''' </summary>
    Public Property ShowAlarmSummary As Boolean = True

    ''' <summary>
    ''' If True, renders the Runtime Statistics panel. Defaults to True.
    ''' </summary>
    Public Property ShowRuntimeStatistics As Boolean = True

    ''' <summary>
    ''' Refresh interval in milliseconds for live dashboard UI updates. Defaults to 1000 ms.
    ''' </summary>
    Public Property AutoRefreshIntervalMs As Integer = 1000

    ''' <summary>
    ''' If True, applies High-DPI auto-scaling. Defaults to True.
    ''' </summary>
    Public Property EnableHighDpiScaling As Boolean = True

    ''' <summary>
    ''' Theme mode ("Dark" or "Light"). Defaults to "Dark".
    ''' </summary>
    Public Property Theme As String = "Dark"

End Class
