Imports System.Linq
Imports System.Runtime.CompilerServices

''' <summary>
''' Sprint 32.3: the single authority for UI consistency, mirroring
''' ThemeService/ResponsiveLayoutService/UserExperienceService's own
''' singleton-service shape. Two distinct entry points, matching the two
''' distinct kinds of work the spec asks for:
'''
''' - ApplyConsistency(root): a SAFE, MUTATING normalization pass. It only
'''   ever fills in a value a control was never given (still at the
'''   WinForms framework default) - a control with any other value is read
'''   as an intentional choice and is never overridden. This app positions
'''   almost everything via fixed Location/Size rather than
'''   Dock/FlowLayoutPanel/TableLayoutPanel-driven auto-layout, so in
'''   practice this pass has a very small visual footprint (Margin/Padding
'''   only visibly matter inside a layout-managed container) - it is safe
'''   specifically because it can essentially never move or resize an
'''   already-positioned control.
''' - AuditControl(root): a READ-ONLY reporting pass. Every "no
'''   overlapping/clipped controls", "buttons use standardized dimensions",
'''   "fonts remain consistent" style requirement is a detection problem,
'''   not a safe-to-auto-fix problem (forcibly resizing/moving 100+ already
'''   hand-tuned controls across 30+ screens would be exactly the kind of
'''   redesign "reuse existing infrastructure only" rules out) - this
''' method reports findings for a human to act on, never mutates anything.
'''
''' Duplicate-pass prevention ("Prevent duplicate consistency passes using
''' cached layout signatures"): ApplyConsistency caches a per-control
''' signature (Bounds+Margin+Padding+Font) in a ConditionalWeakTable,
''' mirroring ResponsiveLayoutService's own signature-cache idea (not its
''' literal private cache, which is inaccessible - the same technique
''' independently applied here) - a control whose signature is unchanged
''' since the last pass is not re-normalized, only still recursed into (a
''' child may have changed even when a parent has not).
''' </summary>
Public Class UIConsistencyService

    Public Shared ReadOnly Instance As New UIConsistencyService()

    Private ReadOnly _options As New UIConsistencyOptions()
    Private ReadOnly _signatureCache As New ConditionalWeakTable(Of Control, StrongBox(Of String))

    ' The WinForms framework default for Control.Margin - Control.
    ' DefaultMargin itself is Protected (unreachable from this class), so
    ' the well-documented universal default is compared against literally.
    Private Shared ReadOnly FrameworkDefaultMargin As New Padding(3)

    Private Sub New()
    End Sub

    Public ReadOnly Property Options As UIConsistencyOptions
        Get
            Return _options
        End Get
    End Property

    Public Sub Initialize(Optional options As UIConsistencyOptions = Nothing)

        If options IsNot Nothing Then
            _options.StandardContainerPadding = options.StandardContainerPadding
            _options.StandardControlMargin = options.StandardControlMargin
            _options.StandardFontFamily = options.StandardFontFamily
            _options.RowAlignmentTolerancePx = options.RowAlignmentTolerancePx
            _options.SpacingTolerancePx = options.SpacingTolerancePx
            _options.EnableMarginNormalization = options.EnableMarginNormalization
            _options.EnablePaddingNormalization = options.EnablePaddingNormalization
            _options.EnableAudit = options.EnableAudit
        End If

    End Sub

    ''' <summary>
    ''' Fills in Margin/Padding gaps (see class remarks) across a control
    ''' tree. Thread-safe the same way ResponsiveLayoutService/ThemeService
    ''' are - callers already only ever invoke this from the UI thread
    ''' (ThemedForm/Form1), and Control property writes are inherently
    ''' UI-thread-only regardless.
    ''' </summary>
    Public Sub ApplyConsistency(root As Control)

        If root Is Nothing Then Return

        Try
            ApplyToControl(root)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UIConsistencyService.ApplyConsistency")
        End Try

    End Sub

    Private Sub ApplyToControl(control As Control)

        Dim signature As String = ComputeSignature(control)
        Dim cached As StrongBox(Of String) = Nothing

        If _signatureCache.TryGetValue(control, cached) Then

            If cached.Value = signature Then
                ' Unchanged since the last pass - skip re-normalizing THIS
                ' control, but a child may still have changed.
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
        Return $"{control.Bounds}|{control.Margin}|{control.Padding}|{control.Font?.Name}|{control.Font?.Size}"
    End Function

    Private Sub NormalizeControl(control As Control)

        If _options.EnableMarginNormalization AndAlso control.Margin.Equals(FrameworkDefaultMargin) AndAlso Not control.Margin.Equals(_options.StandardControlMargin) Then
            control.Margin = _options.StandardControlMargin
        End If

        If _options.EnablePaddingNormalization AndAlso
           (TypeOf control Is Panel OrElse TypeOf control Is GroupBox) AndAlso
           control.Padding.Equals(Padding.Empty) AndAlso
           Not _options.StandardContainerPadding.Equals(Padding.Empty) Then

            control.Padding = _options.StandardContainerPadding

        End If

    End Sub

    ''' <summary>
    ''' Read-only audit - never mutates any control. Returns every finding
    ''' across the 8 rules (UIConsistencyRule), capped at maxFindings so a
    ''' large/broken tree cannot produce an unbounded report.
    ''' </summary>
    Public Function AuditControl(root As Control, Optional maxFindings As Integer = 500) As List(Of UIConsistencyFinding)

        Dim findings As New List(Of UIConsistencyFinding)()

        If root Is Nothing OrElse Not _options.EnableAudit Then Return findings

        Try

            Dim allControls As New List(Of Control)()
            CollectControls(root, allControls)

            CheckOverlapping(allControls, findings, maxFindings)
            CheckClipped(allControls, findings, maxFindings)
            CheckFontFamily(allControls, findings, maxFindings)
            CheckRowAlignment(allControls, findings, maxFindings)
            CheckButtonSize(allControls, findings, maxFindings)
            CheckSpacing(allControls, findings, maxFindings)
            CheckIconSize(allControls, findings, maxFindings)
            CheckGroupBoxPadding(allControls, findings, maxFindings)

        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UIConsistencyService.AuditControl")
        End Try

        Return findings

    End Function

    Private Sub CollectControls(control As Control, results As List(Of Control))

        For Each child As Control In control.Controls
            results.Add(child)
            If child.HasChildren Then
                CollectControls(child, results)
            End If
        Next

    End Sub

    Private Sub CheckOverlapping(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each group In allControls.Where(Function(c) c.Visible AndAlso c.Parent IsNot Nothing).GroupBy(Function(c) c.Parent)

            Dim siblings As Control() = group.ToArray()

            For i As Integer = 0 To siblings.Length - 2
                For j As Integer = i + 1 To siblings.Length - 1

                    If findings.Count >= maxFindings Then Return

                    If siblings(i).Bounds.IntersectsWith(siblings(j).Bounds) Then
                        findings.Add(New UIConsistencyFinding With {
                            .Rule = UIConsistencyRule.OverlappingControls,
                            .ControlDescription = Describe(siblings(i)),
                            .Message = $"Overlaps with {Describe(siblings(j))}"
                        })
                    End If

                Next
            Next

        Next

    End Sub

    Private Sub CheckClipped(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return
            If c.Parent Is Nothing OrElse Not c.Visible Then Continue For

            ' A parent with AutoScroll intentionally allows children to
            ' extend past its client area - that is scrolling, not a bug.
            Dim scrollableParent As ScrollableControl = TryCast(c.Parent, ScrollableControl)
            If scrollableParent IsNot Nothing AndAlso scrollableParent.AutoScroll Then Continue For

            Dim parentClient As Size = c.Parent.ClientSize

            If c.Left < 0 OrElse c.Top < 0 OrElse c.Right > parentClient.Width OrElse c.Bottom > parentClient.Height Then
                findings.Add(New UIConsistencyFinding With {
                    .Rule = UIConsistencyRule.ClippedControl,
                    .ControlDescription = Describe(c),
                    .Message = $"Bounds {c.Bounds} exceed parent client area {parentClient}"
                })
            End If

        Next

    End Sub

    Private Sub CheckFontFamily(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each c As Control In allControls

            If findings.Count >= maxFindings Then Return

            If c.Font IsNot Nothing AndAlso Not String.IsNullOrEmpty(c.Font.Name) AndAlso
               Not c.Font.Name.Equals(_options.StandardFontFamily, StringComparison.OrdinalIgnoreCase) Then

                findings.Add(New UIConsistencyFinding With {
                    .Rule = UIConsistencyRule.InconsistentFontFamily,
                    .ControlDescription = Describe(c),
                    .Message = $"Uses font '{c.Font.Name}', expected '{_options.StandardFontFamily}'"
                })

            End If

        Next

    End Sub

    ' Heuristic: buckets same-parent siblings into "rows" by proximity of
    ' vertical center (a loose 3x-tolerance bucket), then flags any control
    ' within a >=2-member row whose center misses that row's own most
    ' common center by more than the configured tolerance. Like any
    ' proximity heuristic this can occasionally misbucket a genuinely
    ' unrelated pair of controls that happen to sit near the same Y -
    ' expect some false positives, this is an audit aid, not a proof.
    Private Sub CheckRowAlignment(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each group In allControls.Where(Function(c) c.Visible AndAlso c.Parent IsNot Nothing).GroupBy(Function(c) c.Parent)

            Dim siblings As Control() = group.OrderBy(Function(c) c.Top).ToArray()
            Dim rows As New List(Of List(Of Control))()

            For Each c As Control In siblings

                Dim center As Integer = c.Top + c.Height \ 2
                Dim matchedRow As List(Of Control) = rows.FirstOrDefault(
                    Function(r) Math.Abs((r(0).Top + r(0).Height \ 2) - center) <= _options.RowAlignmentTolerancePx * 3)

                If matchedRow IsNot Nothing Then
                    matchedRow.Add(c)
                Else
                    rows.Add(New List(Of Control) From {c})
                End If

            Next

            For Each row As List(Of Control) In rows

                If row.Count < 2 Then Continue For

                Dim modeCenter As Integer = ModeInt(row.Select(Function(c) c.Top + c.Height \ 2))

                For Each c As Control In row

                    If findings.Count >= maxFindings Then Return

                    Dim center As Integer = c.Top + c.Height \ 2
                    If Math.Abs(center - modeCenter) > _options.RowAlignmentTolerancePx Then
                        findings.Add(New UIConsistencyFinding With {
                            .Rule = UIConsistencyRule.InconsistentRowAlignment,
                            .ControlDescription = Describe(c),
                            .Message = $"Vertical center {center}px differs from this row's common center {modeCenter}px by {Math.Abs(center - modeCenter)}px"
                        })
                    End If

                Next

            Next

        Next

    End Sub

    Private Sub CheckButtonSize(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each group In allControls.Where(Function(c) TypeOf c Is Button AndAlso c.Visible).GroupBy(Function(c) c.Parent)

            Dim siblings As Control() = group.ToArray()
            If siblings.Length < 2 Then Continue For

            Dim modeHeight As Integer = ModeInt(siblings.Select(Function(c) c.Height))

            For Each c As Control In siblings

                If findings.Count >= maxFindings Then Return

                If Math.Abs(c.Height - modeHeight) > _options.SpacingTolerancePx Then
                    findings.Add(New UIConsistencyFinding With {
                        .Rule = UIConsistencyRule.InconsistentButtonSize,
                        .ControlDescription = Describe(c),
                        .Message = $"Height {c.Height}px differs from sibling buttons' common height {modeHeight}px"
                    })
                End If

            Next

        Next

    End Sub

    Private Sub CheckSpacing(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        For Each group In allControls.Where(Function(c) c.Visible AndAlso c.Parent IsNot Nothing).
            GroupBy(Function(c) New With {Key .Parent = c.Parent, Key .ControlType = c.GetType()})

            Dim siblings As Control() = group.ToArray()
            If siblings.Length < 2 Then Continue For

            Dim modeMarginLeft As Integer = ModeInt(siblings.Select(Function(c) c.Margin.Left))

            For Each c As Control In siblings

                If findings.Count >= maxFindings Then Return

                If Math.Abs(c.Margin.Left - modeMarginLeft) > _options.SpacingTolerancePx Then
                    findings.Add(New UIConsistencyFinding With {
                        .Rule = UIConsistencyRule.InconsistentSpacing,
                        .ControlDescription = Describe(c),
                        .Message = $"Margin.Left {c.Margin.Left}px differs from sibling {c.GetType().Name}s' common margin {modeMarginLeft}px"
                    })
                End If

            Next

        Next

    End Sub

    Private Sub CheckIconSize(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        Dim acceptedSizes As New HashSet(Of Integer)()
        For Each base As Integer In New Integer() {16, 20, 24, 32, 48}
            For Each mult As Single In New Single() {1.0F, 1.25F, 1.5F, 2.0F, 3.0F}
                acceptedSizes.Add(CInt(Math.Round(base * mult)))
            Next
        Next

        For Each pic As PictureBox In allControls.OfType(Of PictureBox)()

            If findings.Count >= maxFindings Then Return
            If pic.Image Is Nothing Then Continue For

            Dim w As Integer = pic.Image.Width
            Dim isStandard As Boolean = acceptedSizes.Any(Function(s) Math.Abs(s - w) <= 1)

            If Not isStandard Then
                findings.Add(New UIConsistencyFinding With {
                    .Rule = UIConsistencyRule.NonStandardIconSize,
                    .ControlDescription = Describe(pic),
                    .Message = $"Image is {w}px wide - not one of IconService's standard sizes (16/20/24/32/48, or a common DPI multiple)"
                })
            End If

        Next

    End Sub

    Private Sub CheckGroupBoxPadding(allControls As List(Of Control), findings As List(Of UIConsistencyFinding), maxFindings As Integer)

        Dim groupBoxes As GroupBox() = allControls.OfType(Of GroupBox)().Where(Function(g) g.Visible).ToArray()
        If groupBoxes.Length < 2 Then Return

        Dim modeLeft As Integer = ModeInt(groupBoxes.Select(Function(g) g.Padding.Left))

        For Each g As GroupBox In groupBoxes

            If findings.Count >= maxFindings Then Return

            If Math.Abs(g.Padding.Left - modeLeft) > _options.SpacingTolerancePx Then
                findings.Add(New UIConsistencyFinding With {
                    .Rule = UIConsistencyRule.InconsistentGroupBoxPadding,
                    .ControlDescription = Describe(g),
                    .Message = $"Padding.Left {g.Padding.Left}px differs from this screen's common GroupBox padding {modeLeft}px"
                })
            End If

        Next

    End Sub

    Private Shared Function ModeInt(values As IEnumerable(Of Integer)) As Integer
        Return values.GroupBy(Function(v) v).OrderByDescending(Function(g) g.Count()).ThenBy(Function(g) g.Key).First().Key
    End Function

    Private Shared Function Describe(control As Control) As String
        Dim name As String = If(String.IsNullOrEmpty(control.Name), "(unnamed)", control.Name)
        Return $"{control.GetType().Name} '{name}'"
    End Function

End Class

''' <summary>
''' Sprint 32.3: one audit result from UIConsistencyService.AuditControl.
''' Deliberately holds no Control reference - a description string only -
''' so a caller holding onto a returned finding list can never accidentally
''' extend a control's lifetime.
''' </summary>
Public Class UIConsistencyFinding

    Public Property Rule As UIConsistencyRule
    Public Property ControlDescription As String
    Public Property Message As String

    Public Overrides Function ToString() As String
        Return $"[{Rule}] {ControlDescription}: {Message}"
    End Function

End Class
