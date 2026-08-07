''' <summary>
''' Sprint 31.5: Configuration options for UserExperienceService.
''' Controls global tooltips, toast notifications, busy overlay, double buffering,
''' tab order optimization, keyboard shortcuts, and accessibility enhancements.
''' </summary>
Public Class UserExperienceOptions

    ''' <summary>
    ''' Enable global context-sensitive tooltip management.
    ''' </summary>
    Public Property EnableGlobalTooltips As Boolean = True

    ''' <summary>
    ''' Enable floating toast notifications system.
    ''' </summary>
    Public Property EnableToastNotifications As Boolean = True

    ''' <summary>
    ''' Enable busy/loading overlay framework.
    ''' </summary>
    Public Property EnableBusyOverlay As Boolean = True

    ''' <summary>
    ''' Enable progress dialog framework.
    ''' </summary>
    Public Property EnableProgressFramework As Boolean = True

    ''' <summary>
    ''' Enable reflection-based double buffering on controls for flicker reduction.
    ''' </summary>
    Public Property EnableDoubleBuffering As Boolean = True

    ''' <summary>
    ''' Enable automatic sequential tab order assignment.
    ''' </summary>
    Public Property EnableTabOrderOptimization As Boolean = True

    ''' <summary>
    ''' Enable automatic accessibility property population (AccessibleName, AccessibleDescription).
    ''' </summary>
    Public Property EnableAccessibilityEnhancements As Boolean = True

    ''' <summary>
    ''' Enable global keyboard shortcuts handling.
    ''' </summary>
    Public Property EnableKeyboardShortcuts As Boolean = True

    ''' <summary>
    ''' Default display duration in milliseconds for toast notifications.
    ''' </summary>
    Public Property ToastDurationMs As Integer = 3000

    ''' <summary>
    ''' Maximum number of concurrent toast notifications shown on screen.
    ''' </summary>
    Public Property MaxConcurrentToasts As Integer = 4

End Class
