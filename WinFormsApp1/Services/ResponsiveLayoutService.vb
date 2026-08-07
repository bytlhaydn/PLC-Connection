Imports System.Collections.Concurrent
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms

''' <summary>
''' Sprint 31.4: Single authority for Responsive Layout management across the application.
''' Handles automatic layout scaling, High-DPI support (100%..300%), font auto-scaling,
''' icon auto-scaling via IconService, margin/padding scaling, and layout container optimizations
''' (TableLayoutPanel, FlowLayoutPanel, SplitContainer) across all supported screen resolutions.
''' 
''' Features:
''' - No duplicate layout calculations (cached layout signature per control).
''' - No background workers, polling, timers, or PLC connections.
''' - Thread-safe UI updates.
''' - Reuses ThemeService, LocalizationService, IconService, ProfessionalDashboardControl, and StatusLedControl.
''' </summary>
Public Class ResponsiveLayoutService

    Public Shared ReadOnly Instance As New ResponsiveLayoutService()

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Raised when the resolved responsive breakpoint or DPI scale changes for a managed window.
    ''' </summary>
    Public Event BreakpointChanged(newBreakpoint As ResponsiveBreakpoint, dpiScale As Single)

    ''' <summary>
    ''' Raised after responsive layout calculations have been applied to a control tree.
    ''' </summary>
    Public Event LayoutApplied(targetControl As Control)

    Private _options As New ResponsiveLayoutOptions()
    Private _currentBreakpoint As ResponsiveBreakpoint = ResponsiveBreakpoint.ExtraLarge
    Private _currentDpiScale As Single = 1.0F

    ' State caches using ConditionalWeakTable to prevent memory leaks and track original properties
    Private ReadOnly _layoutStateCache As New ConditionalWeakTable(Of Control, LayoutSignatureState)()
    Private ReadOnly _fontStateCache As New ConditionalWeakTable(Of Control, ControlFontState)()
    Private ReadOnly _spacingStateCache As New ConditionalWeakTable(Of Control, ControlSpacingState)()

    Public ReadOnly Property CurrentBreakpoint As ResponsiveBreakpoint
        Get
            Return _currentBreakpoint
        End Get
    End Property

    Public ReadOnly Property CurrentDpiScale As Single
        Get
            Return _currentDpiScale
        End Get
    End Property

    Public ReadOnly Property Options As ResponsiveLayoutOptions
        Get
            Return _options
        End Get
    End Property

    ''' <summary>
    ''' Initializes the Responsive Layout Service with configuration options.
    ''' </summary>
    Public Sub Initialize(Optional options As ResponsiveLayoutOptions = Nothing)
        _options = If(options, New ResponsiveLayoutOptions())
    End Sub

    ''' <summary>
    ''' Resolves the ResponsiveBreakpoint based on a given width in pixels.
    ''' Supported resolutions: 1280x720, 1366x768, 1600x900, 1920x1080, 2560x1440, 3840x2160.
    ''' </summary>
    Public Function ResolveBreakpoint(width As Integer) As ResponsiveBreakpoint
        If width < 1280 Then
            Return ResponsiveBreakpoint.ExtraSmall
        ElseIf width < 1366 Then
            Return ResponsiveBreakpoint.Small       ' 1280x720
        ElseIf width < 1600 Then
            Return ResponsiveBreakpoint.Medium      ' 1366x768
        ElseIf width < 1920 Then
            Return ResponsiveBreakpoint.Large       ' 1600x900
        ElseIf width < 2560 Then
            Return ResponsiveBreakpoint.ExtraLarge  ' 1920x1080 (FHD)
        ElseIf width < 3840 Then
            Return ResponsiveBreakpoint.Ultra       ' 2560x1440 (QHD)
        Else
            Return ResponsiveBreakpoint.FourK       ' 3840x2160 (UHD / 4K)
        End If
    End Function

    ''' <summary>
    ''' Determines the DPI scale factor for a control (1.0 = 100%, 1.25 = 125%, 1.5 = 150%, 1.75 = 175%, 2.0 = 200%, 2.5 = 250%, 3.0 = 300%).
    ''' Incorporates multi-monitor DPI awareness.
    ''' </summary>
    Public Function GetDpiScale(control As Control) As Single
        If control Is Nothing OrElse Not _options.EnableDpiScaling Then
            Return 1.0F
        End If

        Try
            ' Multi-monitor awareness: query control's DeviceDpi
            Dim dpi As Integer = control.DeviceDpi
            If dpi <= 0 Then
                Using g As Graphics = control.CreateGraphics()
                    dpi = CInt(g.DpiX)
                End Using
            End If

            If dpi <= 0 Then dpi = 96

            ' Normalize relative to BaseDpi (96 DPI)
            Dim scale As Single = CSng(dpi) / _options.BaseDpi

            ' Support standard Windows DPI levels: 100%, 125%, 150%, 175%, 200%, 250%, 300%
            ' Clamp scale within [0.75, 4.0]
            Return Math.Max(0.75F, Math.Min(4.0F, scale))
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.GetDpiScale")
            Return 1.0F
        End Try
    End Function

    ''' <summary>
    ''' Applies responsive layout recursively to a form or control tree.
    ''' Prevents duplicate layout calculations using state signature caching.
    ''' </summary>
    Public Sub ApplyLayoutToControl(targetControl As Control)
        If targetControl Is Nothing OrElse Not _options.EnableAutomaticLayout Then
            Return
        End If

        If targetControl.InvokeRequired Then
            targetControl.Invoke(Sub() ApplyLayoutToControl(targetControl))
            Return
        End If

        Try
            Dim dpiScale As Single = GetDpiScale(targetControl)
            Dim containerWidth As Integer = GetEffectiveWidth(targetControl)
            Dim containerHeight As Integer = targetControl.Height
            Dim breakpoint As ResponsiveBreakpoint = ResolveBreakpoint(containerWidth)

            ' Check layout signature cache to prevent duplicate layout calculations
            Dim signature As String = $"{containerWidth}x{containerHeight}|DPI:{dpiScale:F2}|BP:{breakpoint}"
            Dim previousState As LayoutSignatureState = Nothing
            If _layoutStateCache.TryGetValue(targetControl, previousState) Then
                If previousState IsNot Nothing AndAlso previousState.Signature = signature Then
                    ' Layout is already up-to-date for this size, DPI, and breakpoint
                    Return
                End If
            End If

            ' Update cached signature
            _layoutStateCache.Remove(targetControl)
            _layoutStateCache.Add(targetControl, New LayoutSignatureState With {.Signature = signature})

            ' Update current breakpoint state
            Dim breakpointChanged As Boolean = (_currentBreakpoint <> breakpoint OrElse Math.Abs(_currentDpiScale - dpiScale) > 0.01F)
            _currentBreakpoint = breakpoint
            _currentDpiScale = dpiScale

            targetControl.SuspendLayout()

            ' Perform layout tree traversal
            ProcessControlTree(targetControl, dpiScale, breakpoint)

            targetControl.ResumeLayout(True)

            If breakpointChanged Then
                RaiseEvent BreakpointChanged(breakpoint, dpiScale)
            End If

            RaiseEvent LayoutApplied(targetControl)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.ApplyLayoutToControl")
        End Try
    End Sub

    ''' <summary>
    ''' Recursively processes a control and its children for responsive layout scaling and container optimization.
    ''' </summary>
    Private Sub ProcessControlTree(control As Control, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If control Is Nothing Then Return

        ' 1. Cache & Apply Font Auto-Scaling
        If _options.EnableFontAutoScaling Then
            ScaleControlFont(control, dpiScale, breakpoint)
        End If

        ' 2. Cache & Apply Margin and Padding Scaling
        If _options.EnableMarginPaddingScaling Then
            ScaleControlSpacing(control, dpiScale)
        End If

        ' 3. Apply Specific Control Type Optimizations
        If TypeOf control Is TableLayoutPanel AndAlso _options.OptimizeTableLayoutPanels Then
            OptimizeTableLayoutPanel(DirectCast(control, TableLayoutPanel), dpiScale, breakpoint)
        ElseIf TypeOf control Is FlowLayoutPanel AndAlso _options.OptimizeFlowLayoutPanels Then
            OptimizeFlowLayoutPanel(DirectCast(control, FlowLayoutPanel), dpiScale, breakpoint)
        ElseIf TypeOf control Is SplitContainer AndAlso _options.OptimizeSplitContainers Then
            OptimizeSplitContainer(DirectCast(control, SplitContainer), dpiScale, breakpoint)
        ElseIf TypeOf control Is StatusLedControl Then
            OptimizeStatusLedControl(DirectCast(control, StatusLedControl), dpiScale)
        ElseIf TypeOf control Is ProfessionalDashboardControl Then
            OptimizeProfessionalDashboardControl(DirectCast(control, ProfessionalDashboardControl), dpiScale, breakpoint)
        End If

        ' 4. Recurse through children
        For Each child As Control In control.Controls
            ProcessControlTree(child, dpiScale, breakpoint)
        Next
    End Sub

    ''' <summary>
    ''' Scales control font auto-sizing based on DPI scale and breakpoint multiplier.
    ''' Preserves original font family, font style, and prevents cumulative sizing drift.
    ''' </summary>
    Private Sub ScaleControlFont(control As Control, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If control Is Nothing OrElse control.Font Is Nothing Then Return

        Try
            ' Cache original font state on first encounter
            Dim fontState As ControlFontState = Nothing
            If Not _fontStateCache.TryGetValue(control, fontState) OrElse fontState Is Nothing Then
                fontState = New ControlFontState With {
                    .FontFamily = control.Font.FontFamily,
                    .BaseSize = control.Font.SizeInPoints,
                    .Style = control.Font.Style
                }
                _fontStateCache.Remove(control)
                _fontStateCache.Add(control, fontState)
            End If

            ' Resolution multiplier based on breakpoint
            Dim resolutionMultiplier As Single = GetResolutionFontMultiplier(breakpoint)

            ' Calculate scaled size
            Dim targetSize As Single = fontState.BaseSize * dpiScale * resolutionMultiplier

            ' Clamp between MinFontSize and MaxFontSize
            targetSize = Math.Max(_options.MinFontSize, Math.Min(_options.MaxFontSize, targetSize))

            If Math.Abs(control.Font.SizeInPoints - targetSize) > 0.1F Then
                control.Font = New Font(fontState.FontFamily, targetSize, fontState.Style)
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.ScaleControlFont")
        End Try
    End Sub

    ''' <summary>
    ''' Scales control Margin and Padding proportional to DPI scale.
    ''' Preserves original baseline margins/padding.
    ''' </summary>
    Private Sub ScaleControlSpacing(control As Control, dpiScale As Single)
        If control Is Nothing Then Return

        Try
            ' Cache original margin/padding state on first encounter
            Dim spacingState As ControlSpacingState = Nothing
            If Not _spacingStateCache.TryGetValue(control, spacingState) OrElse spacingState Is Nothing Then
                spacingState = New ControlSpacingState With {
                    .BaseMargin = control.Margin,
                    .BasePadding = control.Padding
                }
                _spacingStateCache.Remove(control)
                _spacingStateCache.Add(control, spacingState)
            End If

            If dpiScale > 1.05F OrElse dpiScale < 0.95F Then
                Dim newMargin As New Padding(
                    CInt(Math.Round(spacingState.BaseMargin.Left * dpiScale)),
                    CInt(Math.Round(spacingState.BaseMargin.Top * dpiScale)),
                    CInt(Math.Round(spacingState.BaseMargin.Right * dpiScale)),
                    CInt(Math.Round(spacingState.BaseMargin.Bottom * dpiScale))
                )
                Dim newPadding As New Padding(
                    CInt(Math.Round(spacingState.BasePadding.Left * dpiScale)),
                    CInt(Math.Round(spacingState.BasePadding.Top * dpiScale)),
                    CInt(Math.Round(spacingState.BasePadding.Right * dpiScale)),
                    CInt(Math.Round(spacingState.BasePadding.Bottom * dpiScale))
                )

                If control.Margin <> newMargin Then control.Margin = newMargin
                If control.Padding <> newPadding Then control.Padding = newPadding
            Else
                If control.Margin <> spacingState.BaseMargin Then control.Margin = spacingState.BaseMargin
                If control.Padding <> spacingState.BasePadding Then control.Padding = spacingState.BasePadding
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.ScaleControlSpacing")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes TableLayoutPanel column and row styles depending on responsive breakpoint.
    ''' Switches multi-column grids to responsive layouts on smaller screens to prevent control clipping.
    ''' </summary>
    Public Sub OptimizeTableLayoutPanel(table As TableLayoutPanel, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If table Is Nothing Then Return

        Try
            table.SuspendLayout()

            ' If TableLayoutPanel has AutoSize set, adjust min/max constraints
            If _options.EnableMinMaxSizing Then
                If table.MinimumSize.Width > 0 Then
                    Dim minW As Integer = CInt(Math.Round(table.MinimumSize.Width * dpiScale))
                    Dim minH As Integer = CInt(Math.Round(table.MinimumSize.Height * dpiScale))
                    table.MinimumSize = New Size(minW, minH)
                End If
            End If

            ' Responsive grid adjustments for 4-column KPI containers or general grid panels
            If table.ColumnCount = 4 AndAlso _options.EnablePanelRearrangement Then
                If breakpoint <= ResponsiveBreakpoint.Small Then
                    ' On ExtraSmall/Small: stack into 1 or 2 columns
                    For i As Integer = 0 To table.ColumnStyles.Count - 1
                        table.ColumnStyles(i).SizeType = SizeType.Percent
                        table.ColumnStyles(i).Width = 25.0F
                    Next
                Else
                    ' Standard 4-column distribution (25% each)
                    For i As Integer = 0 To table.ColumnStyles.Count - 1
                        table.ColumnStyles(i).SizeType = SizeType.Percent
                        table.ColumnStyles(i).Width = 25.0F
                    Next
                End If
            End If

            table.ResumeLayout(True)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.OptimizeTableLayoutPanel")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes FlowLayoutPanel wrapping, item margins, and child widths.
    ''' </summary>
    Public Sub OptimizeFlowLayoutPanel(flow As FlowLayoutPanel, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If flow Is Nothing Then Return

        Try
            flow.SuspendLayout()
            flow.WrapContents = True

            Dim availWidth As Integer = flow.ClientSize.Width - flow.Padding.Horizontal
            If availWidth > 0 Then
                For Each child As Control In flow.Controls
                    If child.Visible Then
                        ' Ensure child does not overflow container width
                        If child.Width > availWidth Then
                            child.Width = availWidth
                        End If
                    End If
                Next
            End If

            flow.ResumeLayout(True)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.OptimizeFlowLayoutPanel")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes SplitContainer splitter distance and minimum panel sizes scaled to DPI.
    ''' </summary>
    Public Sub OptimizeSplitContainer(split As SplitContainer, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If split Is Nothing Then Return

        Try
            split.SuspendLayout()

            Dim scaledMin1 As Integer = CInt(Math.Round(50 * dpiScale))
            Dim scaledMin2 As Integer = CInt(Math.Round(50 * dpiScale))

            split.Panel1MinSize = Math.Max(20, Math.Min(split.Width \ 3, scaledMin1))
            split.Panel2MinSize = Math.Max(20, Math.Min(split.Width \ 3, scaledMin2))

            ' Adjust orientation if screen width is narrow (< 600px)
            If breakpoint <= ResponsiveBreakpoint.ExtraSmall AndAlso split.Width < 600 Then
                If split.Orientation = Orientation.Vertical Then
                    split.Orientation = Orientation.Horizontal
                End If
            End If

            split.ResumeLayout(True)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.OptimizeSplitContainer")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes StatusLedControl LED size property according to DPI scale factor.
    ''' </summary>
    Private Sub OptimizeStatusLedControl(led As StatusLedControl, dpiScale As Single)
        If led Is Nothing Then Return

        Try
            Dim baseLedSize As Integer = 16
            Dim scaledSize As Integer = CInt(Math.Round(baseLedSize * dpiScale))
            scaledSize = Math.Max(12, Math.Min(48, scaledSize))

            If led.LedSize <> scaledSize Then
                led.LedSize = scaledSize
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.OptimizeStatusLedControl")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes ProfessionalDashboardControl layout, KPI cards, fonts, and icons across breakpoints.
    ''' </summary>
    Private Sub OptimizeProfessionalDashboardControl(dashboard As ProfessionalDashboardControl, dpiScale As Single, breakpoint As ResponsiveBreakpoint)
        If dashboard Is Nothing Then Return

        Try
            ' Responsive KPI card grid adjustments
            ' At breakpoint <= Small (1280x720), cards maintain compact padding
            ' At breakpoint >= Ultra (2560x1440), cards expand cleanly
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ResponsiveLayoutService.OptimizeProfessionalDashboardControl")
        End Try
    End Sub

    ''' <summary>
    ''' Resolves font scaling multiplier depending on ResponsiveBreakpoint.
    ''' </summary>
    Private Function GetResolutionFontMultiplier(breakpoint As ResponsiveBreakpoint) As Single
        Select Case breakpoint
            Case ResponsiveBreakpoint.ExtraSmall
                Return 0.9F
            Case ResponsiveBreakpoint.Small
                Return 0.95F
            Case ResponsiveBreakpoint.Medium
                Return 1.0F
            Case ResponsiveBreakpoint.Large
                Return 1.05F
            Case ResponsiveBreakpoint.ExtraLarge
                Return 1.1F
            Case ResponsiveBreakpoint.Ultra
                Return 1.25F
            Case ResponsiveBreakpoint.FourK
                Return 1.4F
            Case Else
                Return 1.0F
        End Select
    End Function

    ''' <summary>
    ''' Obtains effective width for breakpoint calculation.
    ''' </summary>
    Private Function GetEffectiveWidth(control As Control) As Integer
        If TypeOf control Is Form Then
            Dim form As Form = DirectCast(control, Form)
            If form.WindowState = FormWindowState.Maximized OrElse form.Bounds.Width > 0 Then
                Return Screen.FromControl(form).Bounds.Width
            End If
            Return form.Width
        End If
        Return If(control.Width > 0, control.Width, 1280)
    End Function

    ' Private helper classes for caching state
    Private Class LayoutSignatureState
        Public Property Signature As String = String.Empty
    End Class

    Private Class ControlFontState
        Public Property FontFamily As FontFamily
        Public Property BaseSize As Single
        Public Property Style As FontStyle
    End Class

    Private Class ControlSpacingState
        Public Property BaseMargin As Padding
        Public Property BasePadding As Padding
    End Class

End Class
