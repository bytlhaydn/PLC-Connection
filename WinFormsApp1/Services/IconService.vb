Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

''' <summary>
''' Sprint 31.3: the single authority for application icons. No other class
''' ever loads or draws an icon image directly - every screen asks this
''' service for a ready-to-use Bitmap via GetIcon(iconType, options).
''' Mirrors ThemeService/LocalizationService's singleton-service shape
''' (Public Shared ReadOnly Instance, Private Sub New) and StatusLedControl's
''' rendering approach (procedurally-drawn GDI+ vector glyphs, not bitmap
''' assets) - there are no .png/.ico files anywhere in this project and no
''' SVG-rendering package referenced, so every icon is drawn with Graphics
''' primitives directly into an in-memory Bitmap. That makes every icon a
''' true vector at heart: identical drawing code renders crisply at 16, 20,
''' 24, 32, 48 px and at any DPI scale, with no raster source to blur.
'''
''' Caching: a request is keyed by (icon, pixel size, theme, enabled state,
''' tint color) - GetIcon never redraws or reloads a combination it has
''' already produced, and never touches a control's/theme's request it
''' hasn't been asked for. Renders happen lazily, on first request only.
'''
''' Disposal: every cached Bitmap is a GDI resource this service itself
''' created, so it - not any caller - owns disposing them. DisposeAll() is
''' called once from Form1's own shutdown path (mirroring how other
''' singleton services are torn down there); callers must never call
''' Dispose() on a Bitmap GetIcon returned; a page that closes/reopens shows
''' the same cached instance again rather than leaking a fresh Bitmap.
''' </summary>
Public Class IconService

    Public Shared ReadOnly Instance As New IconService()

    Private Sub New()
    End Sub

    Private ReadOnly _cache As New Dictionary(Of String, Bitmap)
    Private ReadOnly _cacheLock As New Object()

    ' Logical drawing grid every glyph is authored against - ScaleTransform
    ' in RenderIcon maps this 24x24 space onto whatever pixel size was
    ' actually requested, so drawing code below is written exactly once per
    ' glyph regardless of the five standard sizes.
    Private Const GridSize As Single = 24.0F

    ''' <summary>
    ''' Returns a cached, ready-to-draw icon Bitmap for iconType. The
    ''' returned Bitmap is owned by IconService - never Dispose() it.
    ''' </summary>
    Public Function GetIcon(iconType As IconType, Optional options As IconOptions = Nothing) As Bitmap

        Dim effectiveOptions As IconOptions = If(options, New IconOptions())

        Dim theme As AppTheme = If(effectiveOptions.Theme.HasValue, effectiveOptions.Theme.Value, ThemeService.Instance.CurrentEffectiveTheme)
        Dim pixelSize As Integer = Math.Max(8, CInt(Math.Round(effectiveOptions.Size * effectiveOptions.DpiScale)))
        Dim tintKey As String = If(effectiveOptions.TintColor.HasValue, effectiveOptions.TintColor.Value.ToArgb().ToString(), "auto")

        Dim cacheKey As String = $"{iconType}|{pixelSize}|{theme}|{effectiveOptions.Enabled}|{tintKey}"

        SyncLock _cacheLock

            Dim cached As Bitmap = Nothing

            If _cache.TryGetValue(cacheKey, cached) Then
                Return cached
            End If

            Dim rendered As Bitmap = RenderIcon(iconType, pixelSize, theme, effectiveOptions)
            _cache(cacheKey) = rendered

            Return rendered

        End SyncLock

    End Function

    ''' <summary>
    ''' Disposes every cached Bitmap and empties the cache - called once at
    ''' application shutdown (Form1) so this process-lifetime cache never
    ''' shows up as a GDI handle leak.
    ''' </summary>
    Public Sub DisposeAll()

        SyncLock _cacheLock

            For Each entry As KeyValuePair(Of String, Bitmap) In _cache
                entry.Value.Dispose()
            Next

            _cache.Clear()

        End SyncLock

    End Sub

    ''' <summary>
    ''' Cached icon count - exposed for validation/diagnostics only (proving
    ''' the cache is actually being reused, not re-rendering every call).
    ''' </summary>
    Public ReadOnly Property CachedCount As Integer
        Get
            SyncLock _cacheLock
                Return _cache.Count
            End SyncLock
        End Get
    End Property

    ''' <summary>
    ''' Convenience wrapper for the common "toolbar/action Button with an
    ''' icon before its text" case - Button (unlike Label) natively supports
    ''' TextImageRelation, so this needs no PictureBox workaround.
    ''' </summary>
    Public Sub ApplyToButton(btn As Button, iconType As IconType, Optional size As Integer = IconSize.Size20, Optional dpiScale As Single = 1.0F)

        Dim options As New IconOptions With {.Size = size, .DpiScale = dpiScale}

        btn.Image = GetIcon(iconType, options)
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText

    End Sub

    Private Function RenderIcon(iconType As IconType, pixelSize As Integer, theme As AppTheme, options As IconOptions) As Bitmap

        Dim bmp As New Bitmap(pixelSize, pixelSize, PixelFormat.Format32bppArgb)

        Using g As Graphics = Graphics.FromImage(bmp)

            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.CompositingQuality = CompositingQuality.HighQuality
            g.Clear(Color.Transparent)

            Dim scale As Single = pixelSize / GridSize
            g.ScaleTransform(scale, scale)

            Dim palette As ThemePalette = ThemeService.Instance.GetPalette(theme)
            Dim iconColor As Color

            If options.TintColor.HasValue Then
                iconColor = options.TintColor.Value
            ElseIf Not options.Enabled Then
                iconColor = palette.MutedForeColor
            Else
                iconColor = palette.WindowForeColor
            End If

            If Not options.Enabled Then
                iconColor = Color.FromArgb(120, iconColor)
            End If

            Using pen As New Pen(iconColor, 1.6F) With {
                .LineJoin = LineJoin.Round,
                .StartCap = LineCap.Round,
                .EndCap = LineCap.Round}

                Using brush As New SolidBrush(iconColor)
                    DrawGlyph(g, iconType, pen, brush, iconColor)
                End Using

            End Using

        End Using

        Return bmp

    End Function

    ' The one dispatcher every request funnels through - each Case draws
    ' exactly one glyph, in the 24x24 logical grid, using only pen/brush
    ' (both already colored for the current theme/tint by RenderIcon).
    Private Shared Sub DrawGlyph(g As Graphics, iconType As IconType, pen As Pen, brush As SolidBrush, color As Color)

        Select Case iconType

            ' Navigation
            Case IconType.NavDashboard : DrawGrid(g, pen)
            Case IconType.NavPlcMonitor : DrawGauge(g, pen)
            Case IconType.NavDiagnostics : DrawPulse(g, pen)
            Case IconType.NavAlarms : DrawBell(g, pen, brush, badge:=False, check:=False)
            Case IconType.NavLogs : DrawDocumentLines(g, pen, brush, arrow:=0)
            Case IconType.NavTagManager : DrawTag(g, pen, brush)
            Case IconType.NavWatchTable : DrawEye(g, pen, brush)
            Case IconType.NavPlcManager : DrawChip(g, pen, brush)
            Case IconType.NavTrend : DrawTrendLine(g, pen)
            Case IconType.NavSettings : DrawGear(g, pen, brush)
            Case IconType.NavUsers : DrawPerson(g, pen, brush)
            Case IconType.NavEmail : DrawEnvelope(g, pen, brush)
            Case IconType.NavReports : DrawReportSheet(g, pen, brush)

            ' Dashboard / KPI
            Case IconType.KpiConnectedPlcs : DrawPlug(g, pen, brush, connected:=True)
            Case IconType.KpiActiveAlarms : DrawBell(g, pen, brush, badge:=True, check:=False)
            Case IconType.KpiThroughput : DrawActivityArrows(g, pen)
            Case IconType.KpiSystemHealth : DrawPulseHeart(g, pen, brush)

            ' Status
            Case IconType.StatusConnected : DrawCircleCheck(g, pen, brush, color)
            Case IconType.StatusDisconnected : DrawCircleSlash(g, pen, brush, color)
            Case IconType.StatusWarning : DrawTriangleExclaim(g, pen, brush)
            Case IconType.StatusError : DrawCircleX(g, pen, brush, color)
            Case IconType.StatusSuccess : DrawCircleCheck(g, pen, brush, color)
            Case IconType.StatusInfo : DrawCircleGlyphI(g, pen, brush, color)

            ' Alarm
            Case IconType.AlarmBell : DrawBell(g, pen, brush, badge:=False, check:=False)
            Case IconType.AlarmActive : DrawBell(g, pen, brush, badge:=True, check:=False)
            Case IconType.AlarmCleared : DrawBell(g, pen, brush, badge:=False, check:=True)
            Case IconType.AlarmAcknowledge : DrawCircleCheck(g, pen, brush, color)

            ' PLC
            Case IconType.PlcDevice : DrawChip(g, pen, brush)
            Case IconType.PlcConnect : DrawPlug(g, pen, brush, connected:=True)
            Case IconType.PlcDisconnect : DrawPlug(g, pen, brush, connected:=False)
            Case IconType.PlcCpu : DrawChip(g, pen, brush)

            ' Report
            Case IconType.ReportDocument : DrawDocumentLines(g, pen, brush, arrow:=0)
            Case IconType.ReportExport : DrawDocumentLines(g, pen, brush, arrow:=-1)
            Case IconType.ReportPrint : DrawPrinter(g, pen, brush)
            Case IconType.ReportChart : DrawBarChart(g, pen, brush)

            ' Settings
            Case IconType.SettingsGear : DrawGear(g, pen, brush)
            Case IconType.SettingsCommunication : DrawSignalBars(g, pen, brush)
            Case IconType.SettingsDatabase : DrawCylinder(g, pen, brush)
            Case IconType.SettingsLanguage : DrawGlobe(g, pen)
            Case IconType.SettingsTheme : DrawThemeHalfCircle(g, pen, brush)

            ' Toolbar / actions
            Case IconType.ActionAdd : DrawPlus(g, pen)
            Case IconType.ActionEdit : DrawPencil(g, pen, brush)
            Case IconType.ActionDelete : DrawTrash(g, pen, brush)
            Case IconType.ActionRefresh : DrawRefreshArrows(g, pen)
            Case IconType.ActionSave : DrawFloppy(g, pen, brush)
            Case IconType.ActionCancel : DrawX(g, pen)
            Case IconType.ActionExport : DrawDocumentLines(g, pen, brush, arrow:=-1)
            Case IconType.ActionImport : DrawDocumentLines(g, pen, brush, arrow:=1)
            Case IconType.ActionSearch : DrawMagnifier(g, pen)
            Case IconType.ActionFilter : DrawFunnel(g, pen, brush)
            Case IconType.ActionClose : DrawX(g, pen)
            Case IconType.ActionPlay : DrawTriangle(g, brush)
            Case IconType.ActionStop : DrawSquare(g, brush)

            ' Menu
            Case IconType.MenuAbout : DrawCircleGlyphI(g, pen, brush, color)
            Case IconType.MenuHelp : DrawCircleQuestion(g, pen, brush, color)
            Case IconType.MenuExit : DrawExitArrow(g, pen)

            Case Else
                ' Unknown icon type - draw nothing rather than guess.

        End Select

    End Sub

    ' ---- Individual glyph drawers, all authored in the 24x24 logical grid ----

    Private Shared Sub DrawGrid(g As Graphics, pen As Pen)
        For Each r As RectangleF In {
            New RectangleF(4, 4, 7, 7), New RectangleF(13, 4, 7, 7),
            New RectangleF(4, 13, 7, 7), New RectangleF(13, 13, 7, 7)}
            g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height)
        Next
    End Sub

    Private Shared Sub DrawGauge(g As Graphics, pen As Pen)
        g.DrawArc(pen, 3, 5, 18, 18, 180, 180)
        g.DrawLine(pen, 12, 14, 18, 8)
        g.DrawEllipse(pen, 10.5F, 12.5F, 3, 3)
    End Sub

    Private Shared Sub DrawPulse(g As Graphics, pen As Pen)
        Dim pts As PointF() = {
            New PointF(2, 13), New PointF(7, 13), New PointF(9, 6),
            New PointF(12, 19), New PointF(15, 10), New PointF(17, 13), New PointF(22, 13)}
        g.DrawLines(pen, pts)
    End Sub

    Private Shared Sub DrawBell(g As Graphics, pen As Pen, brush As SolidBrush, badge As Boolean, check As Boolean)
        g.DrawArc(pen, 6, 4, 12, 12, 180, 180)
        g.DrawLine(pen, 6, 10, 5, 17)
        g.DrawLine(pen, 18, 10, 19, 17)
        g.DrawLine(pen, 5, 17, 19, 17)
        g.DrawArc(pen, 9, 17, 6, 5, 0, 180)
        If badge Then
            g.FillEllipse(brush, 16, 3, 5, 5)
        End If
        If check Then
            g.DrawLines(pen, {New PointF(3, 20), New PointF(6, 23), New PointF(12, 15)})
        End If
    End Sub

    Private Shared Sub DrawDocumentLines(g As Graphics, pen As Pen, brush As SolidBrush, arrow As Integer)
        g.DrawRectangle(pen, 5, 3, 14, 18)
        For Each y As Single In {8, 12, 16}
            g.DrawLine(pen, 8, y, 16, y)
        Next
        If arrow = -1 Then
            g.DrawLine(pen, 12, 19, 12, 24)
            g.DrawLine(pen, 9, 21, 12, 24)
            g.DrawLine(pen, 15, 21, 12, 24)
        ElseIf arrow = 1 Then
            g.DrawLine(pen, 12, 19, 12, 24)
            g.DrawLine(pen, 9, 22, 12, 19)
            g.DrawLine(pen, 15, 22, 12, 19)
        End If
    End Sub

    Private Shared Sub DrawTag(g As Graphics, pen As Pen, brush As SolidBrush)
        Dim pts As PointF() = {
            New PointF(3, 12), New PointF(11, 3), New PointF(21, 3),
            New PointF(21, 13), New PointF(13, 21)}
        g.DrawPolygon(pen, pts)
        g.DrawEllipse(pen, 15, 6, 3, 3)
    End Sub

    Private Shared Sub DrawEye(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawArc(pen, 2, 5, 20, 14, 20, 140)
        g.DrawArc(pen, 2, 5, 20, 14, 200, 140)
        g.DrawEllipse(pen, 9.5F, 9.5F, 5, 5)
    End Sub

    Private Shared Sub DrawChip(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 6, 6, 12, 12)
        For Each pos As Single In {8, 12, 16}
            g.DrawLine(pen, pos, 2, pos, 6)
            g.DrawLine(pen, pos, 18, pos, 22)
            g.DrawLine(pen, 2, pos, 6, pos)
            g.DrawLine(pen, 18, pos, 22, pos)
        Next
    End Sub

    Private Shared Sub DrawTrendLine(g As Graphics, pen As Pen)
        g.DrawLines(pen, {New PointF(3, 19), New PointF(9, 12), New PointF(13, 15), New PointF(21, 5)})
        g.DrawLine(pen, 15, 5, 21, 5)
        g.DrawLine(pen, 21, 5, 21, 11)
    End Sub

    Private Shared Sub DrawGear(g As Graphics, pen As Pen, brush As SolidBrush)
        Dim cx As Single = 12 : Dim cy As Single = 12
        For i As Integer = 0 To 7
            Dim angle As Double = i * (Math.PI / 4)
            Dim x1 As Single = cx + CSng(Math.Cos(angle) * 8)
            Dim y1 As Single = cy + CSng(Math.Sin(angle) * 8)
            Dim x2 As Single = cx + CSng(Math.Cos(angle) * 10.5)
            Dim y2 As Single = cy + CSng(Math.Sin(angle) * 10.5)
            g.DrawLine(pen, x1, y1, x2, y2)
        Next
        g.DrawEllipse(pen, 5, 5, 14, 14)
        g.DrawEllipse(pen, 9.5F, 9.5F, 5, 5)
    End Sub

    Private Shared Sub DrawPerson(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawEllipse(pen, 8, 3, 8, 8)
        g.DrawArc(pen, 3, 13, 18, 16, 180, 180)
    End Sub

    Private Shared Sub DrawEnvelope(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 2, 5, 20, 14)
        g.DrawLine(pen, 2, 5, 12, 14)
        g.DrawLine(pen, 22, 5, 12, 14)
    End Sub

    Private Shared Sub DrawReportSheet(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 4, 3, 16, 18)
        g.DrawLine(pen, 8, 18, 8, 13)
        g.DrawLine(pen, 12, 18, 12, 9)
        g.DrawLine(pen, 16, 18, 16, 6)
    End Sub

    Private Shared Sub DrawPlug(g As Graphics, pen As Pen, brush As SolidBrush, connected As Boolean)
        g.DrawRectangle(pen, 4, 9, 7, 6)
        g.DrawLine(pen, 6, 9, 6, 6)
        g.DrawLine(pen, 9, 9, 9, 6)
        If connected Then
            g.DrawLine(pen, 11, 12, 17, 12)
            g.DrawRectangle(pen, 17, 9, 4, 6)
        Else
            g.DrawLine(pen, 13, 6, 20, 18)
            g.DrawRectangle(pen, 17, 9, 4, 6)
        End If
    End Sub

    Private Shared Sub DrawActivityArrows(g As Graphics, pen As Pen)
        g.DrawLines(pen, {New PointF(3, 15), New PointF(8, 15), New PointF(11, 8), New PointF(14, 18), New PointF(17, 10), New PointF(21, 10)})
        g.DrawLine(pen, 18, 8, 21, 10)
        g.DrawLine(pen, 18, 12, 21, 10)
    End Sub

    Private Shared Sub DrawPulseHeart(g As Graphics, pen As Pen, brush As SolidBrush)
        Using path As New GraphicsPath()
            path.AddBezier(New PointF(12, 21), New PointF(1, 12), New PointF(4, 3), New PointF(12, 8))
            path.AddBezier(New PointF(12, 8), New PointF(20, 3), New PointF(23, 12), New PointF(12, 21))
            g.DrawPath(pen, path)
        End Using
    End Sub

    Private Shared Sub DrawCircleCheck(g As Graphics, pen As Pen, brush As SolidBrush, color As Color)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.DrawLines(pen, {New PointF(7, 12), New PointF(10.5F, 16), New PointF(17, 8)})
    End Sub

    Private Shared Sub DrawCircleX(g As Graphics, pen As Pen, brush As SolidBrush, color As Color)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.DrawLine(pen, 8, 8, 16, 16)
        g.DrawLine(pen, 16, 8, 8, 16)
    End Sub

    Private Shared Sub DrawCircleSlash(g As Graphics, pen As Pen, brush As SolidBrush, color As Color)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.DrawLine(pen, 6, 18, 18, 6)
    End Sub

    Private Shared Sub DrawCircleGlyphI(g As Graphics, pen As Pen, brush As SolidBrush, color As Color)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.FillEllipse(brush, 10.5F, 6, 3, 3)
        g.DrawLine(pen, 12, 11, 12, 18)
    End Sub

    Private Shared Sub DrawCircleQuestion(g As Graphics, pen As Pen, brush As SolidBrush, color As Color)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.DrawArc(pen, 8, 6, 8, 8, 180, 200)
        g.DrawLine(pen, 12, 13, 12, 15)
        g.FillEllipse(brush, 10.7F, 17, 2.6F, 2.6F)
    End Sub

    Private Shared Sub DrawTriangleExclaim(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawPolygon(pen, {New PointF(12, 2), New PointF(22, 21), New PointF(2, 21)})
        g.DrawLine(pen, 12, 9, 12, 15)
        g.FillEllipse(brush, 10.8F, 17, 2.4F, 2.4F)
    End Sub

    Private Shared Sub DrawPrinter(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 5, 8, 14, 8)
        g.DrawRectangle(pen, 7, 3, 10, 6)
        g.DrawRectangle(pen, 7, 16, 10, 6)
    End Sub

    Private Shared Sub DrawBarChart(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 4, 14, 4, 7)
        g.DrawRectangle(pen, 10, 9, 4, 12)
        g.DrawRectangle(pen, 16, 4, 4, 17)
    End Sub

    Private Shared Sub DrawSignalBars(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 3, 17, 3, 4)
        g.DrawRectangle(pen, 9, 12, 3, 9)
        g.DrawRectangle(pen, 15, 7, 3, 14)
        g.DrawArc(pen, 12, 2, 10, 10, 300, 60)
    End Sub

    Private Shared Sub DrawCylinder(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawEllipse(pen, 5, 3, 14, 5)
        g.DrawLine(pen, 5, 5.5F, 5, 18.5F)
        g.DrawLine(pen, 19, 5.5F, 19, 18.5F)
        g.DrawArc(pen, 5, 16, 14, 5, 0, 180)
    End Sub

    Private Shared Sub DrawGlobe(g As Graphics, pen As Pen)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        g.DrawEllipse(pen, 8, 2, 8, 20)
        g.DrawLine(pen, 2, 12, 22, 12)
    End Sub

    Private Shared Sub DrawThemeHalfCircle(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawEllipse(pen, 2, 2, 20, 20)
        Using path As New GraphicsPath()
            path.AddPie(2, 2, 20, 20, 90, 180)
            g.FillPath(brush, path)
        End Using
    End Sub

    Private Shared Sub DrawPlus(g As Graphics, pen As Pen)
        g.DrawLine(pen, 12, 3, 12, 21)
        g.DrawLine(pen, 3, 12, 21, 12)
    End Sub

    Private Shared Sub DrawPencil(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawLine(pen, 5, 19, 16, 8)
        g.DrawPolygon(pen, {New PointF(16, 8), New PointF(19, 5), New PointF(21, 7), New PointF(18, 10)})
        g.DrawPolygon(pen, {New PointF(3, 21), New PointF(5, 19), New PointF(7, 21)})
    End Sub

    Private Shared Sub DrawTrash(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 6, 7, 12, 14)
        g.DrawLine(pen, 4, 7, 20, 7)
        g.DrawLine(pen, 9, 4, 15, 4)
        g.DrawLine(pen, 9, 4, 9, 7)
        g.DrawLine(pen, 15, 4, 15, 7)
        g.DrawLine(pen, 10, 10, 10, 18)
        g.DrawLine(pen, 14, 10, 14, 18)
    End Sub

    Private Shared Sub DrawRefreshArrows(g As Graphics, pen As Pen)
        g.DrawArc(pen, 3, 3, 18, 18, -30, 210)
        g.DrawLine(pen, 20, 4, 20, 9)
        g.DrawLine(pen, 15, 4, 20, 4)
        g.DrawArc(pen, 3, 3, 18, 18, 150, 210)
        g.DrawLine(pen, 4, 20, 4, 15)
        g.DrawLine(pen, 9, 20, 4, 20)
    End Sub

    Private Shared Sub DrawFloppy(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawRectangle(pen, 4, 4, 16, 16)
        g.DrawRectangle(pen, 7, 4, 9, 6)
        g.DrawRectangle(pen, 7, 14, 10, 6)
    End Sub

    Private Shared Sub DrawX(g As Graphics, pen As Pen)
        g.DrawLine(pen, 5, 5, 19, 19)
        g.DrawLine(pen, 19, 5, 5, 19)
    End Sub

    Private Shared Sub DrawMagnifier(g As Graphics, pen As Pen)
        g.DrawEllipse(pen, 3, 3, 12, 12)
        g.DrawLine(pen, 13, 13, 21, 21)
    End Sub

    Private Shared Sub DrawFunnel(g As Graphics, pen As Pen, brush As SolidBrush)
        g.DrawPolygon(pen, {New PointF(3, 4), New PointF(21, 4), New PointF(14, 13), New PointF(14, 20), New PointF(10, 17), New PointF(10, 13)})
    End Sub

    Private Shared Sub DrawTriangle(g As Graphics, brush As SolidBrush)
        g.FillPolygon(brush, {New PointF(6, 4), New PointF(6, 20), New PointF(20, 12)})
    End Sub

    Private Shared Sub DrawSquare(g As Graphics, brush As SolidBrush)
        g.FillRectangle(brush, 5, 5, 14, 14)
    End Sub

    Private Shared Sub DrawExitArrow(g As Graphics, pen As Pen)
        g.DrawRectangle(pen, 3, 4, 8, 16)
        g.DrawLine(pen, 9, 12, 21, 12)
        g.DrawLine(pen, 16, 7, 21, 12)
        g.DrawLine(pen, 16, 17, 21, 12)
    End Sub

End Class
