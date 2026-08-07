''' <summary>
''' Sprint 32.1: policy toggles consulted by ThemeService's Dark-Mode-
''' specific control handling (Chart, TabControl headers, ToolStrip-family
''' controls). ThemeService remains the sole owner of HOW each control is
''' actually recolored (its ThemePalette, its ApplyToControl walker) - this
''' class only decides WHETHER a given enhancement runs, so the palette/
''' painting logic is never duplicated here.
''' </summary>
Public Class DarkModeOptions

    ''' <summary>
    ''' Recolors Chart background/ChartArea/axes/legend to match the active
    ''' theme. Series colors are never touched (semantic data, not chrome).
    ''' </summary>
    Public Property EnableDarkModeForCharts As Boolean = True

    ''' <summary>
    ''' Owner-draws TabControl tab headers so they follow the active theme -
    ''' plain BackColor/ForeColor has no effect on native tab headers.
    ''' </summary>
    Public Property EnableDarkModeForTabHeaders As Boolean = True

    ''' <summary>
    ''' Assigns a theme-derived ToolStripProfessionalRenderer to MenuStrip/
    ''' ContextMenuStrip/StatusStrip (and any other ToolStrip-family
    ''' control reachable from a themed control tree).
    ''' </summary>
    Public Property EnableDarkModeForMenus As Boolean = True

    ''' <summary>
    ''' Recolors the shared UX ToolTip and each StatusLedControl's own
    ''' ToolTip to match the active theme.
    ''' </summary>
    Public Property EnableDarkModeForToolTips As Boolean = True

End Class
