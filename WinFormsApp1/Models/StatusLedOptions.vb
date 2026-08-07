Imports System

''' <summary>
''' Represents the visual status state of a Status LED indicator.
''' </summary>
Public Enum LedState
    OffGray = 0
    SuccessGreen = 1
    WarningYellow = 2
    CriticalRed = 3
End Enum

''' <summary>
''' Sprint 31.2: Options configuration for customizing StatusLedControl rendering and animation.
''' </summary>
Public Class StatusLedOptions

    ''' <summary>
    ''' Current LED visual status state. Defaults to LedState.OffGray.
    ''' </summary>
    Public Property State As LedState = LedState.OffGray

    ''' <summary>
    ''' If True, enables blinking animation for WarningYellow or CriticalRed states. Defaults to False.
    ''' </summary>
    Public Property EnableBlinking As Boolean = False

    ''' <summary>
    ''' Diameter of the LED circle in pixels. Defaults to 16 px.
    ''' </summary>
    Public Property LedSize As Integer = 16

    ''' <summary>
    ''' Optional text caption displayed next to the LED indicator.
    ''' </summary>
    Public Property Caption As String

    ''' <summary>
    ''' Optional tooltip text displayed on mouse hover.
    ''' </summary>
    Public Property ToolTipText As String

    ''' <summary>
    ''' Blink interval in milliseconds when blinking is enabled. Defaults to 500 ms.
    ''' </summary>
    Public Property BlinkIntervalMs As Integer = 500

End Class
