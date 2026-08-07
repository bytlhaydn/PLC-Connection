''' <summary>
''' Sprint 32.2: policy toggles consulted by ThemeService's Light-Theme-
''' refinement handling (Button hover/pressed FlatAppearance colors,
''' disabled-control text dimming). ThemeService remains the sole owner of
''' HOW each control is actually recolored (its ThemePalette, its
''' ApplyToControl walker) - this class only decides WHETHER a given
''' refinement runs, exactly mirroring DarkModeOptions' role from Sprint
''' 32.1. Both refinements are palette-driven (read whichever theme -
''' Light or Dark - is currently active), not literally restricted to
''' Light Mode; they are named/owned here because this is the sprint that
''' introduced them.
''' </summary>
Public Class LightThemeOptions

    ''' <summary>
    ''' Colors FlatAppearance.MouseOverBackColor/MouseDownBackColor/
    ''' BorderColor from the active palette for any Button/CheckBox/
    ''' RadioButton using FlatStyle.Flat or FlatStyle.Popup. Buttons using
    ''' FlatStyle.Standard/System (native OS rendering) are never touched -
    ''' FlatAppearance has no effect on them.
    ''' </summary>
    Public Property EnableHoverPressedStyling As Boolean = True

    ''' <summary>
    ''' Dims Label/CheckBox/RadioButton text color when the control is
    ''' disabled (Control.Enabled = False) - WinForms does not do this
    ''' automatically for these three types (unlike TextBox/Button, which
    ''' already gray out natively).
    ''' </summary>
    Public Property EnableDisabledStateDimming As Boolean = True

End Class
