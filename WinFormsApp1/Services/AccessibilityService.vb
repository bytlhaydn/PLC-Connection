Imports System.Linq
Imports System.Runtime.CompilerServices

''' <summary>
''' Sprint 32.4: the single authority for accessibility metadata, mirroring
''' every other cross-cutting service's singleton shape. Deliberately does
''' NOT duplicate UserExperienceService.OptimizeTabOrderAndAccessibility,
''' which already fills AccessibleName/AccessibleDescription and TabIndex/
''' TabStop and already runs from the same ThemedForm/Form1 call sites
''' this service hooks into - this class only adds the pieces that pass
''' does not cover:
''' - AccessibleRole (UserExperienceService never sets this)
''' - StatusLedControl/dashboard-aware AccessibleName refinement
''' - Live status announcements (UI Automation live-region notification)
''' - High Contrast Mode detection
''' - A read-only accessibility audit + report
'''
''' Two entry points, mirroring UIConsistencyService's exact split for the
''' exact same reason: ApplyAccessibility is a SAFE, gap-fill mutating pass
''' (never overrides a value already set - AccessibleRole <> Default,
''' AccessibleName already non-empty, etc. are left alone); AuditControl is
''' READ-ONLY and never mutates anything, since forcibly rewriting
''' accessibility metadata across every screen without a human reviewing
''' it first is exactly the kind of change "reuse existing infrastructure
''' only" / "do not modify business logic" rules out.
''' </summary>
Public Class AccessibilityService

    Public Shared ReadOnly Instance As New AccessibilityService()

    Private ReadOnly _options As New AccessibilityOptions()
    Private ReadOnly _signatureCache As New ConditionalWeakTable(Of Control, StrongBox(Of String))

    Private Sub New()
    End Sub

    Public ReadOnly Property Options As AccessibilityOptions
        Get
            Return _options
        End Get
    End Property

    Public Sub Initialize(Optional options As AccessibilityOptions = Nothing)

        If options IsNot Nothing Then
            _options.Level = options.Level
            _options.EnableRoleAssignment = options.EnableRoleAssignment
            _options.EnableLiveAnnouncements = options.EnableLiveAnnouncements
            _options.EnableHighContrastAwareness = options.EnableHighContrastAwareness
            _options.EnableAudit = options.EnableAudit
        End If

    End Sub

    ''' <summary>
    ''' True when Windows High Contrast Mode is active - read on demand
    ''' (SystemInformation.HighContrast), never polled/cached across calls,
    ''' matching ThemeService.ResolveSystemTheme's own "read the OS setting
    ''' at the moment it's needed, no timer" approach.
    ''' </summary>
    Public ReadOnly Property IsHighContrastActive As Boolean
        Get
            Return SystemInformation.HighContrast
        End Get
    End Property

    ''' <summary>
    ''' Fills in accessibility gaps (see class remarks) across a control
    ''' tree. Safe to call repeatedly - a per-control signature cached in a
    ''' ConditionalWeakTable (mirroring UIConsistencyService's own
    ''' technique) skips re-processing a control whose accessibility-
    ''' relevant properties have not changed since the last pass.
    ''' </summary>
    Public Sub ApplyAccessibility(root As Control)

        If root Is Nothing Then Return

        Try
            ApplyToControl(root)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "AccessibilityService.ApplyAccessibility")
        End Try

    End Sub

    Private Sub ApplyToControl(control As Control)

        Dim signature As String = ComputeSignature(control)
        Dim cached As StrongBox(Of String) = Nothing

        If _signatureCache.TryGetValue(control, cached) Then

            If cached.Value = signature Then
                For Each child As Control In control.Controls
                    ApplyToControl(child)
                Next
                Return
            End If

        Else
            cached = New StrongBox(Of String)()
            _signatureCache.Add(control, cached)
        End If

        NormalizeControl(control)
        cached.Value = ComputeSignature(control)

        For Each child As Control In control.Controls
            ApplyToControl(child)
        Next

    End Sub

    Private Function ComputeSignature(control As Control) As String
        Return $"{control.AccessibleRole}|{control.AccessibleName}|{control.AccessibleDescription}|{control.TabIndex}"
    End Function

    Private Sub NormalizeControl(control As Control)

        If _options.EnableRoleAssignment AndAlso control.AccessibleRole = AccessibleRole.Default Then

            Dim inferredRole As AccessibleRole = InferRole(control)
            If inferredRole <> AccessibleRole.Default Then
                control.AccessibleRole = inferredRole
            End If

        End If

        If _options.Level <> AccessibilityLevel.Basic AndAlso TypeOf control Is StatusLedControl Then
            ApplyStatusLedAccessibility(CType(control, StatusLedControl))
        End If

    End Sub

    ' Gap-fill only: a control whose AccessibleRole is anything other than
    ' the framework default (AccessibleRole.Default) was either already
    ' correctly inferred by WinForms itself for a stock type, or was
    ' deliberately set by that screen's own code - either way, never
    ' overridden here (see NormalizeControl's guard above).
    Private Shared Function InferRole(control As Control) As AccessibleRole

        Select Case True

            Case TypeOf control Is StatusLedControl : Return AccessibleRole.Indicator
            Case TypeOf control Is Button : Return AccessibleRole.PushButton
            Case TypeOf control Is CheckBox : Return AccessibleRole.CheckButton
            Case TypeOf control Is RadioButton : Return AccessibleRole.RadioButton
            Case TypeOf control Is TextBoxBase : Return AccessibleRole.Text
            Case TypeOf control Is ComboBox : Return AccessibleRole.ComboBox
            Case TypeOf control Is ListBox : Return AccessibleRole.List
            Case TypeOf control Is DataGridView : Return AccessibleRole.Table
            Case TypeOf control Is TreeView : Return AccessibleRole.Outline
            Case TypeOf control Is TabControl : Return AccessibleRole.PageTabList
            Case TypeOf control Is GroupBox : Return AccessibleRole.Grouping
            Case TypeOf control Is PictureBox : Return AccessibleRole.Graphic
            Case TypeOf control Is ProgressBar : Return AccessibleRole.ProgressBar
            Case TypeOf control Is Label : Return AccessibleRole.StaticText

            Case Else : Return AccessibleRole.Default

        End Select

    End Function

    ' StatusLedControl's own .Text is typically empty (it draws its
    ' caption via GDI+ in OnPaint, not via the Label-style Text property),
    ' so the generic Text/Name fallback UserExperienceService already uses
    ' for AccessibleName would produce nothing useful here - this reads its
    ' actual Caption/State instead, translating the enum into a screen-
    ' reader-friendly word rather than the raw member name (e.g.
    ' "SuccessGreen" read aloud is not meaningful; "Normal" is).
    Private Shared Sub ApplyStatusLedAccessibility(led As StatusLedControl)

        If String.IsNullOrEmpty(led.AccessibleName) Then

            Dim stateWord As String = DescribeLedState(led.State)

            led.AccessibleName = If(String.IsNullOrEmpty(led.Caption),
                                     $"Status indicator: {stateWord}",
                                     $"{led.Caption}: {stateWord}")

        End If

    End Sub

    Private Shared Function DescribeLedState(state As LedState) As String

        Select Case state
            Case LedState.SuccessGreen : Return "Normal"
            Case LedState.WarningYellow : Return "Warning"
            Case LedState.CriticalRed : Return "Critical"
            Case Else : Return "Off"
        End Select

    End Function

    ''' <summary>
    ''' Raises a UI Automation live-region notification so an active
    ''' screen reader (Narrator/NVDA/JAWS) announces a status change
    ''' without the user needing to move focus - e.g. an alarm being
    ''' raised/cleared, or a PLC connection state changing. Sets
    ''' AccessibleName first (so the announced text and the name a screen
    ''' reader reports on next focus stay in sync), then notifies clients
    ''' via the long-standing AccessibleObject.NotifyClients API.
    ''' </summary>
    Public Sub AnnounceLiveStatus(control As Control, message As String)

        If control Is Nothing OrElse control.IsDisposed OrElse String.IsNullOrEmpty(message) Then Return
        If Not _options.EnableLiveAnnouncements Then Return

        Try

            If control.InvokeRequired Then
                control.Invoke(Sub() AnnounceLiveStatus(control, message))
                Return
            End If

            control.AccessibleName = message
            control.AccessibilityObject?.RaiseLiveRegionChanged()

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "AccessibilityService.AnnounceLiveStatus")
        End Try

    End Sub

    ''' <summary>
    ''' Read-only accessibility audit - never mutates any control. Findings
    ''' are capped at maxFindings so a large tree cannot produce an
    ''' unbounded report.
    ''' </summary>
    Public Function AuditControl(root As Control, Optional maxFindings As Integer = 500) As List(Of AccessibilityFinding)

        Dim findings As New List(Of AccessibilityFinding)()

        If root Is Nothing OrElse Not _options.EnableAudit Then Return findings

        Try

            Dim allControls As New List(Of Control)()
            CollectControls(root, allControls)

            CheckMissingName(allControls, findings, maxFindings)
            CheckMissingDescription(allControls, findings, maxFindings)
            CheckUnassignedRole(allControls, findings, maxFindings)
            CheckDuplicateTabIndex(allControls, findings, maxFindings)
            CheckFocusableZeroSize(allControls, findings, maxFindings)
            CheckTooltipWithoutDescription(allControls, findings, maxFindings)

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "AccessibilityService.AuditControl")
        End Try

        Return findings

    End Function

    ''' <summary>
    ''' Runs AuditControl and formats the results as a human-readable
    ''' report string - the exact same finding data, just formatted, so
    ''' this can never drift from what AuditControl itself reports.
    ''' </summary>
    Public Function GenerateReport(root As Control, Optional maxFindings As Integer = 500) As String

        Dim findings As List(Of AccessibilityFinding) = AuditControl(root, maxFindings)

        If findings.Count = 0 Then
            Return "Accessibility audit: no issues found."
        End If

        Dim sb As New Text.StringBuilder()
        sb.AppendLine($"Accessibility audit: {findings.Count} finding(s).")
        sb.AppendLine()

        For Each group In findings.GroupBy(Function(f) f.IssueType).OrderByDescending(Function(g) g.Count())
            sb.AppendLine($"{group.Key} ({group.Count()}):")
            For Each finding As AccessibilityFinding In group
                sb.AppendLine($"  - {finding.ControlDescription}: {finding.Message}")
            Next
        Next

        Return sb.ToString()

    End Function

    Private Sub CollectControls(control As Control, results As List(Of Control))

        For Each child As Control In control.Controls
            results.Add(child)
            If child.HasChildren Then
                CollectControls(child, results)
            End If
        Next

    End Sub

    ' Only flags interactive controls (TabStop-eligible types) - a purely
    ' decorative Panel/PictureBox with no AccessibleName is not a real
    ' accessibility gap, unlike a Button/TextBox/ComboBox a screen reader
    ' user actually needs to identify.
    Private Shared Function IsInteractive(control As Control) As Boolean
        Return TypeOf control Is Button OrElse TypeOf control Is CheckBox OrElse TypeOf control Is RadioButton OrElse
               TypeOf control Is TextBoxBase OrElse TypeOf control Is ComboBox OrElse TypeOf control Is ListBox OrElse
               TypeOf control Is DataGridView OrElse TypeOf control Is TreeView OrElse TypeOf control Is StatusLedControl
    End Function

    Private Sub CheckMissingName(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return
            If Not c.Visible OrElse Not IsInteractive(c) Then Continue For

            If String.IsNullOrEmpty(c.AccessibleName) Then
                findings.Add(New AccessibilityFinding With {
                    .IssueType = AccessibilityIssueType.MissingAccessibleName,
                    .ControlDescription = Describe(c),
                    .Message = "Interactive control has no AccessibleName - a screen reader cannot identify it."
                })
            End If

        Next

    End Sub

    Private Sub CheckMissingDescription(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return
            If Not c.Visible OrElse Not IsInteractive(c) Then Continue For

            If String.IsNullOrEmpty(c.AccessibleDescription) Then
                findings.Add(New AccessibilityFinding With {
                    .IssueType = AccessibilityIssueType.MissingAccessibleDescription,
                    .ControlDescription = Describe(c),
                    .Message = "Interactive control has no AccessibleDescription."
                })
            End If

        Next

    End Sub

    Private Sub CheckUnassignedRole(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return
            If Not c.Visible OrElse Not IsInteractive(c) Then Continue For

            If c.AccessibleRole = AccessibleRole.Default Then
                findings.Add(New AccessibilityFinding With {
                    .IssueType = AccessibilityIssueType.UnassignedAccessibleRole,
                    .ControlDescription = Describe(c),
                    .Message = "AccessibleRole is still Default - a screen reader will announce a generic/incorrect role."
                })
            End If

        Next

    End Sub

    Private Sub CheckDuplicateTabIndex(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each group In allControls.Where(Function(c) c.Visible AndAlso c.TabStop AndAlso c.Parent IsNot Nothing).GroupBy(Function(c) c.Parent)

            For Each dupGroup In group.GroupBy(Function(c) c.TabIndex).Where(Function(g) g.Count() > 1)

                For Each c As Control In dupGroup

                    If findings.Count >= maxFindings Then Return

                    findings.Add(New AccessibilityFinding With {
                        .IssueType = AccessibilityIssueType.DuplicateTabIndex,
                        .ControlDescription = Describe(c),
                        .Message = $"TabIndex {c.TabIndex} is shared by {dupGroup.Count()} sibling controls - tab order is not deterministic."
                    })

                Next

            Next

        Next

    End Sub

    Private Sub CheckFocusableZeroSize(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return
            If Not c.TabStop Then Continue For

            If c.Width <= 0 OrElse c.Height <= 0 Then
                findings.Add(New AccessibilityFinding With {
                    .IssueType = AccessibilityIssueType.FocusableZeroSizeControl,
                    .ControlDescription = Describe(c),
                    .Message = $"TabStop=True but Size={c.Size} - keyboard focus could land on a control with no visible focus indicator."
                })
            End If

        Next

    End Sub

    ' "Tooltips complement accessibility without replacing
    ' AccessibleDescription" - UserExperienceService.ApplyToolTips only
    ' sets a tooltip for controls whose Tag is a String ending in "Tip";
    ' a control relying SOLELY on that (empty AccessibleDescription) has
    ' no keyboard/screen-reader-accessible equivalent of its tooltip text.
    Private Sub CheckTooltipWithoutDescription(allControls As List(Of Control), findings As List(Of AccessibilityFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return

            Dim tag As String = TryCast(c.Tag, String)
            If tag Is Nothing OrElse Not tag.EndsWith("Tip") Then Continue For

            If String.IsNullOrEmpty(c.AccessibleDescription) Then
                findings.Add(New AccessibilityFinding With {
                    .IssueType = AccessibilityIssueType.TooltipWithoutDescription,
                    .ControlDescription = Describe(c),
                    .Message = "Has a mouse-hover tooltip (Tag ends with 'Tip') but no AccessibleDescription - keyboard/screen-reader users get no equivalent."
                })
            End If

        Next

    End Sub

    Private Shared Function Describe(control As Control) As String
        Dim name As String = If(String.IsNullOrEmpty(control.Name), "(unnamed)", control.Name)
        Return $"{control.GetType().Name} '{name}'"
    End Function

End Class

''' <summary>
''' Sprint 32.4: the finding categories AccessibilityService.AuditControl
''' can report.
''' </summary>
Public Enum AccessibilityIssueType
    MissingAccessibleName
    MissingAccessibleDescription
    UnassignedAccessibleRole
    DuplicateTabIndex
    FocusableZeroSizeControl
    TooltipWithoutDescription
End Enum

''' <summary>
''' Sprint 32.4: one audit result from AccessibilityService.AuditControl.
''' Holds only a description string, never a Control reference, mirroring
''' UIConsistencyFinding's own reasoning exactly.
''' </summary>
Public Class AccessibilityFinding

    Public Property IssueType As AccessibilityIssueType
    Public Property ControlDescription As String
    Public Property Message As String

    Public Overrides Function ToString() As String
        Return $"[{IssueType}] {ControlDescription}: {Message}"
    End Function

End Class
