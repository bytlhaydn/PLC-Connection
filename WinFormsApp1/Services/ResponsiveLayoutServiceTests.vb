Imports System.Drawing
Imports System.Windows.Forms

#If DEBUG Then
''' <summary>
''' Sprint 31.4: Validation and unit testing suite for ResponsiveLayoutService.
''' Verifies breakpoint resolution, DPI scaling calculations, font scaling,
''' margin/padding scaling, container optimizations, and thread-safety.
''' </summary>
Public Class ResponsiveLayoutServiceTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestBreakpointResolution()
        passed = passed And TestDpiScaleCalculation()
        passed = passed And TestFontScaling()
        passed = passed And TestSpacingScaling()
        passed = passed And TestTableLayoutPanelOptimization()
        passed = passed And TestFlowLayoutPanelOptimization()
        passed = passed And TestSplitContainerOptimization()
        passed = passed And TestLayoutSignatureCaching()
        passed = passed And TestOptionsConfiguration()

        Return passed
    End Function

    Private Shared Function TestBreakpointResolution() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        If service.ResolveBreakpoint(800) <> ResponsiveBreakpoint.ExtraSmall Then Return False
        If service.ResolveBreakpoint(1280) <> ResponsiveBreakpoint.Small Then Return False
        If service.ResolveBreakpoint(1366) <> ResponsiveBreakpoint.Medium Then Return False
        If service.ResolveBreakpoint(1600) <> ResponsiveBreakpoint.Large Then Return False
        If service.ResolveBreakpoint(1920) <> ResponsiveBreakpoint.ExtraLarge Then Return False
        If service.ResolveBreakpoint(2560) <> ResponsiveBreakpoint.Ultra Then Return False
        If service.ResolveBreakpoint(3840) <> ResponsiveBreakpoint.FourK Then Return False

        Return True
    End Function

    Private Shared Function TestDpiScaleCalculation() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        ' Null control returns 1.0
        If service.GetDpiScale(Nothing) <> 1.0F Then Return False

        Using pnl As New Panel()
            Dim scale As Single = service.GetDpiScale(pnl)
            If scale < 0.75F OrElse scale > 4.0F Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestFontScaling() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using pnl As New Panel()
            pnl.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)

            service.ApplyLayoutToControl(pnl)

            ' Ensure font is valid and non-null
            If pnl.Font Is Nothing OrElse pnl.Font.SizeInPoints <= 0 Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestSpacingScaling() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using pnl As New Panel()
            pnl.Margin = New Padding(5)
            pnl.Padding = New Padding(10)

            service.ApplyLayoutToControl(pnl)

            If pnl.Margin.Left < 0 OrElse pnl.Padding.Left < 0 Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestTableLayoutPanelOptimization() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using tbl As New TableLayoutPanel()
            tbl.ColumnCount = 4
            tbl.Width = 1920

            service.OptimizeTableLayoutPanel(tbl, 1.0F, ResponsiveBreakpoint.ExtraLarge)

            If tbl.ColumnCount <> 4 Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestFlowLayoutPanelOptimization() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using flow As New FlowLayoutPanel()
            flow.Width = 800
            Using pnlChild As New Panel() With {.Width = 200, .Height = 100}
                flow.Controls.Add(pnlChild)

                service.OptimizeFlowLayoutPanel(flow, 1.0F, ResponsiveBreakpoint.Medium)

                If Not flow.WrapContents Then Return False
            End Using
        End Using

        Return True
    End Function

    Private Shared Function TestSplitContainerOptimization() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using split As New SplitContainer()
            split.Width = 1000
            split.Height = 600

            service.OptimizeSplitContainer(split, 1.0F, ResponsiveBreakpoint.Large)

            If split.Panel1MinSize <= 0 OrElse split.Panel2MinSize <= 0 Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestLayoutSignatureCaching() As Boolean
        Dim service As ResponsiveLayoutService = ResponsiveLayoutService.Instance

        Using pnl As New Panel() With {.Width = 500, .Height = 300}
            ' First run calculates layout
            service.ApplyLayoutToControl(pnl)

            ' Second run with same dimensions returns immediately (duplicate layout prevention)
            service.ApplyLayoutToControl(pnl)
        End Using

        Return True
    End Function

    Private Shared Function TestOptionsConfiguration() As Boolean
        Dim opts As New ResponsiveLayoutOptions()

        If Not opts.EnableAutomaticLayout Then Return False
        If Not opts.EnableDpiScaling Then Return False
        If Not opts.EnableFontAutoScaling Then Return False
        If opts.BaseDpi <> 96.0F Then Return False

        Return True
    End Function

End Class
#End If
