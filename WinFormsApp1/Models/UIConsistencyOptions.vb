Imports System.Windows.Forms

''' <summary>
''' Sprint 32.3: standards + tolerances for UIConsistencyService.
''' Normalization (ApplyConsistency) only ever fills in a control's value
''' when it is still at the WinForms framework default (nobody ever
''' deliberately set it) - a control with any other value is read by
''' UIConsistencyService as an intentional choice and is never overridden,
''' the same "never override a deliberate value" rule ThemeService's own
''' role-classification cache already follows. Audit (AuditControl) never
''' mutates anything; the tolerances below only control how sensitive its
''' findings are.
''' </summary>
Public Class UIConsistencyOptions

    ''' <summary>Applied to a container's Padding only when it is still Padding.Empty (the WinForms default for Panel/GroupBox).</summary>
    Public Property StandardContainerPadding As Padding = New Padding(8)

    ''' <summary>Applied to a control's Margin only when it is still the WinForms framework default, New Padding(3).</summary>
    Public Property StandardControlMargin As Padding = New Padding(3)

    ''' <summary>The font family every themed screen in this app already uses ("Segoe UI") - InconsistentFontFamily audits against this, never rewrites a control's Font.</summary>
    Public Property StandardFontFamily As String = "Segoe UI"

    ''' <summary>Pixel tolerance (at 96 DPI) for treating two sibling controls' vertical centers as "the same row" for InconsistentRowAlignment.</summary>
    Public Property RowAlignmentTolerancePx As Integer = 4

    ''' <summary>Pixel tolerance for InconsistentButtonSize / InconsistentSpacing deviation from the sibling-group mode.</summary>
    Public Property SpacingTolerancePx As Integer = 4

    Public Property EnableMarginNormalization As Boolean = True
    Public Property EnablePaddingNormalization As Boolean = True
    Public Property EnableAudit As Boolean = True

End Class
