''' <summary>
''' Sprint 32.3: the finding types UIConsistencyService.AuditControl can
''' report. Each value corresponds to one of the "Verify" checklist items
''' (spacing, margins/padding, button sizing, icon sizing, fonts,
''' alignment, overlap, clipping, GroupBox padding) - screen-specific items
''' from the spec (Dashboard cards, Dialogs, Toolbars, DataGridView) are
''' deliberately not separate rules: those screens are audited using these
''' same generic rules rather than one bespoke rule per named UI region.
''' </summary>
Public Enum UIConsistencyRule

    ''' <summary>Two sibling controls' bounds intersect.</summary>
    OverlappingControls

    ''' <summary>A control's bounds extend beyond its parent's client area.</summary>
    ClippedControl

    ''' <summary>A control's Font.Name is not the app's standard font family.</summary>
    InconsistentFontFamily

    ''' <summary>Sibling controls sharing a visual "row" have mismatched vertical centers.</summary>
    InconsistentRowAlignment

    ''' <summary>Sibling Buttons in the same container have inconsistent Height.</summary>
    InconsistentButtonSize

    ''' <summary>Sibling controls of the same type have inconsistent Margin.</summary>
    InconsistentSpacing

    ''' <summary>A PictureBox's Image does not match one of IconService's standard sizes.</summary>
    NonStandardIconSize

    ''' <summary>A GroupBox's Padding deviates from the rest of the screen's GroupBoxes.</summary>
    InconsistentGroupBoxPadding

End Enum
