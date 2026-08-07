Imports System.Drawing

''' <summary>
''' Sprint 31.3: standard icon pixel sizes. Values are the logical (96 DPI)
''' pixel size - IconService itself applies DpiScale on top of this.
''' </summary>
Public Enum IconSize
    Size16 = 16
    Size20 = 20
    Size24 = 24
    Size32 = 32
    Size48 = 48
End Enum

''' <summary>
''' Sprint 31.3: render options for IconService.GetIcon - mirrors
''' StatusLedOptions' shape (a small options object, sensible defaults,
''' nothing persisted). Theme defaults to Nothing, meaning "use
''' ThemeService.Instance.CurrentEffectiveTheme at render time" rather than
''' a caller-frozen value, so a cached icon automatically matches whichever
''' theme is active when a control asks for it.
''' </summary>
Public Class IconOptions

    ''' <summary>
    ''' Logical (96 DPI) pixel size. Defaults to 24 px.
    ''' </summary>
    Public Property Size As Integer = IconSize.Size24

    ''' <summary>
    ''' Theme to render for. Nothing (default) resolves to
    ''' ThemeService.Instance.CurrentEffectiveTheme at request time.
    ''' </summary>
    Public Property Theme As AppTheme?

    ''' <summary>
    ''' Optional override color for the glyph's stroke/fill - used for
    ''' semantic/status coloring (e.g. a red alarm icon) instead of the
    ''' theme's normal icon foreground color. Nothing (default) uses the
    ''' theme-derived color.
    ''' </summary>
    Public Property TintColor As Color?

    ''' <summary>
    ''' Disabled/inactive rendering - dims the glyph. Defaults to True
    ''' (enabled/normal).
    ''' </summary>
    Public Property Enabled As Boolean = True

    ''' <summary>
    ''' Multiplies Size to account for the control's actual DPI
    ''' (Control.DeviceDpi / 96.0F). Defaults to 1.0 (96 DPI, no scaling).
    ''' </summary>
    Public Property DpiScale As Single = 1.0F

End Class
