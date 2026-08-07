''' <summary>
''' Sprint 32.4: how much AccessibilityService.ApplyAccessibility does for
''' a control tree, from least to most intrusive. Every level is still
''' strictly additive/gap-fill (never overrides a value someone already
''' set) - the level only controls how MUCH is filled in, never whether an
''' existing value is replaced.
''' </summary>
Public Enum AccessibilityLevel

    ''' <summary>AccessibleRole assignment only - matches what
    ''' UserExperienceService.OptimizeTabOrderAndAccessibility already does
    ''' for AccessibleName/AccessibleDescription, extended with the one
    ''' piece it does not cover.</summary>
    Basic

    ''' <summary>Basic, plus StatusLedControl/dashboard-aware
    ''' AccessibleName refinement and live status announcements.</summary>
    Enhanced

    ''' <summary>Enhanced, plus High Contrast awareness is actively
    ''' consulted and the audit runs at its strictest tolerances.</summary>
    FullCompliance

End Enum
