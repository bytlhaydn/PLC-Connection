''' <summary>
''' Sprint 31.4: Configuration options for ResponsiveLayoutService.
''' Controls responsive layout management, DPI scaling, font auto-scaling, icon scaling,
''' margin/padding adjustments, and container optimizations.
''' </summary>
Public Class ResponsiveLayoutOptions

    ''' <summary>
    ''' Enable or disable automatic responsive layout calculations across forms and controls.
    ''' </summary>
    Public Property EnableAutomaticLayout As Boolean = True

    ''' <summary>
    ''' Enable dynamic control bounds resizing based on resolution and DPI scale.
    ''' </summary>
    Public Property EnableDynamicResizing As Boolean = True

    ''' <summary>
    ''' Enable intelligent panel rearrangement when switching resolution breakpoints.
    ''' </summary>
    Public Property EnablePanelRearrangement As Boolean = True

    ''' <summary>
    ''' Enforce minimum and maximum control sizing constraints during scaling.
    ''' </summary>
    Public Property EnableMinMaxSizing As Boolean = True

    ''' <summary>
    ''' Enable High-DPI scaling support (100%, 125%, 150%, 175%, 200%, 250%, 300% DPI).
    ''' </summary>
    Public Property EnableDpiScaling As Boolean = True

    ''' <summary>
    ''' Enable multi-monitor awareness by calculating scaling factors relative to specific monitor DPI.
    ''' </summary>
    Public Property EnableMultiMonitorAwareness As Boolean = True

    ''' <summary>
    ''' Enable font auto-scaling according to screen resolution and DPI.
    ''' </summary>
    Public Property EnableFontAutoScaling As Boolean = True

    ''' <summary>
    ''' Enable icon auto-scaling integration with IconService.
    ''' </summary>
    Public Property EnableIconAutoScaling As Boolean = True

    ''' <summary>
    ''' Enable margin and padding scaling proportional to DPI scale factor.
    ''' </summary>
    Public Property EnableMarginPaddingScaling As Boolean = True

    ''' <summary>
    ''' Enable dynamic TableLayoutPanel column/row optimization for responsive breakpoints.
    ''' </summary>
    Public Property OptimizeTableLayoutPanels As Boolean = True

    ''' <summary>
    ''' Enable dynamic FlowLayoutPanel wrapping and child width optimization.
    ''' </summary>
    Public Property OptimizeFlowLayoutPanels As Boolean = True

    ''' <summary>
    ''' Enable dynamic SplitContainer splitter distance and min-size optimization.
    ''' </summary>
    Public Property OptimizeSplitContainers As Boolean = True

    ''' <summary>
    ''' Base reference DPI (96.0 DPI = 100% scaling).
    ''' </summary>
    Public Property BaseDpi As Single = 96.0F

    ''' <summary>
    ''' Base reference font size in points (9.0 pt).
    ''' </summary>
    Public Property BaseFontSize As Single = 9.0F

    ''' <summary>
    ''' Minimum allowable font size in points to prevent illegible text.
    ''' </summary>
    Public Property MinFontSize As Single = 8.0F

    ''' <summary>
    ''' Maximum allowable font size in points to prevent text clipping.
    ''' </summary>
    Public Property MaxFontSize As Single = 28.0F

End Class
