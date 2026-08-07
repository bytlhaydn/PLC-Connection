Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Sprint 31.2: Professional Reusable Status LED Indicator Control.
''' Renders smooth anti-aliased 3D vector LED indicators (Green, Yellow, Red, Gray) with optional blinking animation,
''' ThemeService, LocalizationService, High-DPI support, and tooltips.
''' </summary>
Public Class StatusLedControl

    Private Shared ReadOnly _sharedBlinkTimer As New Timer() With {.Interval = 500}
    Private Shared _sharedBlinkState As Boolean = True
    Private Shared _timerRefCount As Integer = 0
    Private Shared ReadOnly _timerLock As New Object()

    Private _currentState As LedState = LedState.OffGray
    Private _enableBlinking As Boolean = False
    Private _ledSize As Integer = 16
    Private _caption As String = String.Empty
    Private _toolTipText As String = String.Empty
    Private ReadOnly _toolTip As New ToolTip()

    Public Sub New()
        InitializeComponent()

        SyncLock _timerLock
            _timerRefCount += 1
            If _timerRefCount = 1 Then
                AddHandler _sharedBlinkTimer.Tick, AddressOf OnSharedBlinkTick
                _sharedBlinkTimer.Start()
            End If
        End SyncLock

        Try
            AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
        Catch
        End Try

        Try
            AddHandler LocalizationService.Instance.LanguageChanged, AddressOf OnLanguageChanged
        Catch
        End Try

        Try
            AddHandler ResponsiveLayoutService.Instance.BreakpointChanged, AddressOf OnBreakpointChanged
        Catch
        End Try

    End Sub

    Private Sub OnBreakpointChanged(newBreakpoint As ResponsiveBreakpoint, dpiScale As Single)
        If InvokeRequired Then
            BeginInvoke(Sub() OnBreakpointChanged(newBreakpoint, dpiScale))
            Return
        End If
        Dim scaledSize As Integer = CInt(Math.Round(16.0F * dpiScale))
        LedSize = Math.Max(12, Math.Min(48, scaledSize))
    End Sub

    Private Shared Sub OnSharedBlinkTick(sender As Object, e As EventArgs)
        _sharedBlinkState = Not _sharedBlinkState
    End Sub

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property State As LedState
        Get
            Return _currentState
        End Get
        Set(value As LedState)
            _currentState = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property EnableBlinking As Boolean
        Get
            Return _enableBlinking
        End Get
        Set(value As Boolean)
            _enableBlinking = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LedSize As Integer
        Get
            Return _ledSize
        End Get
        Set(value As Integer)
            _ledSize = Math.Max(8, Math.Min(48, value))
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ToolTipText As String
        Get
            Return _toolTipText
        End Get
        Set(value As String)
            _toolTipText = value
            _toolTip.SetToolTip(Me, _toolTipText)
        End Set
    End Property

    ''' <summary>
    ''' Thread-safe status update method.
    ''' </summary>
    Public Sub SetState(state As LedState, Optional tooltip As String = Nothing, Optional blink As Boolean = False)
        If InvokeRequired Then
            Invoke(Sub() SetState(state, tooltip, blink))
            Return
        End If

        _currentState = state
        _enableBlinking = blink
        If Not String.IsNullOrEmpty(tooltip) Then
            ToolTipText = tooltip
        End If
        Invalidate()
    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)
        If InvokeRequired Then
            Invoke(Sub() OnThemeChanged(effectiveTheme))
            Return
        End If

        ' Sprint 32.1: this control's own ToolTip is a Component, not part
        ' of its Controls tree, so ThemeService's recursive walker cannot
        ' reach it - this handler (already subscribed pre-32.1) is the
        ' right place to keep it theme-consistent, since this class already
        ' owns the instance.
        Try
            If DarkModeService.Instance.Options.EnableDarkModeForToolTips Then
                Dim palette As ThemePalette = ThemeService.Instance.GetPalette(effectiveTheme)
                _toolTip.BackColor = palette.PanelBackColor
                _toolTip.ForeColor = palette.PanelForeColor
            End If
        Catch
        End Try

        Invalidate()
    End Sub

    Private Sub OnLanguageChanged(effectiveLanguage As AppLanguage)
        If InvokeRequired Then
            Invoke(Sub() OnLanguageChanged(effectiveLanguage))
            Return
        End If
        Invalidate()
    End Sub

    Public Sub UnregisterEvents()
        SyncLock _timerLock
            _timerRefCount -= 1
            If _timerRefCount <= 0 Then
                _timerRefCount = 0
                _sharedBlinkTimer.Stop()
                RemoveHandler _sharedBlinkTimer.Tick, AddressOf OnSharedBlinkTick
            End If
        End SyncLock

        Try
            RemoveHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
        Catch
        End Try
        Try
            RemoveHandler LocalizationService.Instance.LanguageChanged, AddressOf OnLanguageChanged
        Catch
        End Try
        _toolTip.Dispose()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        If e Is Nothing OrElse e.Graphics Is Nothing Then Exit Sub

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        ' Determine effective state considering blinking
        Dim activeState = _currentState
        If _enableBlinking AndAlso (_currentState = LedState.WarningYellow OrElse _currentState = LedState.CriticalRed) Then
            If Not _sharedBlinkState Then
                activeState = LedState.OffGray
            End If
        End If

        ' Color Palette Selection
        Dim outerColor As Color
        Dim innerColor As Color

        Select Case activeState
            Case LedState.SuccessGreen
                outerColor = Color.ForestGreen
                innerColor = Color.LimeGreen
            Case LedState.WarningYellow
                outerColor = Color.Goldenrod
                innerColor = Color.Gold
            Case LedState.CriticalRed
                outerColor = Color.Firebrick
                innerColor = Color.Red
            Case Else
                outerColor = Color.Gray
                innerColor = Color.LightGray
        End Select

        ' Draw LED Circle
        Dim ledY = Math.Max(0, (Me.Height - _ledSize) \ 2)
        Dim ledRect As New Rectangle(2, ledY, _ledSize, _ledSize)

        Using brushOuter As New SolidBrush(outerColor), brushInner As New SolidBrush(innerColor)
            g.FillEllipse(brushOuter, ledRect)
            Dim innerRect As New Rectangle(ledRect.X + 2, ledRect.Y + 2, ledRect.Width - 4, ledRect.Height - 4)
            g.FillEllipse(brushInner, innerRect)
        End Using

        ' 3D Gloss Highlight Arc
        Dim glossRect As New Rectangle(ledRect.X + 3, ledRect.Y + 2, ledRect.Width - 6, (ledRect.Height - 4) \ 2)
        Using glossBrush As New SolidBrush(Color.FromArgb(110, 255, 255, 255))
            g.FillEllipse(glossBrush, glossRect)
        End Using

        ' Draw Caption Text
        If Not String.IsNullOrEmpty(_caption) Then
            Dim isDark = (ThemeService.Instance.CurrentEffectiveTheme = AppTheme.Dark)
            Dim textColor = If(isDark, Color.White, Color.FromArgb(30, 30, 30))
            Dim textRect As New Rectangle(ledRect.Right + 6, 0, Me.Width - ledRect.Right - 8, Me.Height)
            TextRenderer.DrawText(g, _caption, Me.Font, textRect, textColor, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
        End If

    End Sub

End Class
