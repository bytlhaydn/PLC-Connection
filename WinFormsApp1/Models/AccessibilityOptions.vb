''' <summary>
''' Sprint 32.4: options for AccessibilityService. Mirrors
''' UIConsistencyOptions' shape - toggles decide WHETHER a refinement
''' runs; AccessibilityService itself decides HOW, and never duplicates
''' UserExperienceService's existing AccessibleName/AccessibleDescription/
''' TabIndex work (OptimizeTabOrderAndAccessibility), only extends it.
''' </summary>
Public Class AccessibilityOptions

    Public Property Level As AccessibilityLevel = AccessibilityLevel.Enhanced

    ''' <summary>Assigns AccessibleRole from control type when a control is still at AccessibleRole.Default (nobody set it).</summary>
    Public Property EnableRoleAssignment As Boolean = True

    ''' <summary>Enables AnnounceLiveStatus (UI Automation live-region notification) for status/alarm-style changes.</summary>
    Public Property EnableLiveAnnouncements As Boolean = True

    ''' <summary>Enables IsHighContrastActive detection and its use during ApplyAccessibility.</summary>
    Public Property EnableHighContrastAwareness As Boolean = True

    Public Property EnableAudit As Boolean = True

End Class
