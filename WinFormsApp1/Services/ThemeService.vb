Imports System.Linq
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms.DataVisualization.Charting
Imports Microsoft.Win32

' Sprint 24.1: the single authority for application theme management. No
' other class ever sets a themed control's BackColor/ForeColor directly -
' Form1/SettingsForm/dialogs only ever ask this service to apply the
' current (or a new) theme to a control tree; ThemeSettingsService only
' ever calls ApplyTheme() after a successful Save().
'
' Coverage strategy ("update all currently open forms... do not recreate
' forms"): ApplyTheme() re-walks every Form in Application.OpenForms - a
' collection WinForms itself already maintains for every currently-shown
' Form in the process, so no manual registration/bookkeeping list is
' needed and no Form can be "forgotten" or leak a stale reference. Pages
' that are UserControls, not Forms (Form1's own navigable pages, and each
' Settings category page), are not part of OpenForms - those are covered
' by the two call sites that dock a page into a visible panel
' (Form1.LoadPage, SettingsForm.ShowCategory), each of which calls
' ApplyThemeToControl(page) right after adding it. Together these two
' mechanisms reach every screen named in the Theme Coverage requirement:
' whatever page is CURRENTLY docked gets live updates for free (it is a
' descendant of a registered Form, reached by recursion), and whatever
' page becomes NEWLY docked is caught up explicitly at that moment.
'
' Sprint 24.1A: a brand-new Form (a dialog the user hasn't opened yet this
' session) is by definition not part of Application.OpenForms until it is
' shown - Forms/ThemedForm.vb is the complementary mechanism for that case,
' theming a Form exactly once as soon as its handle exists, before it is
' ever visible. This class has no dependency on ThemedForm and does not
' call it; the relationship is one-directional (ThemedForm calls
' ApplyThemeToControl on itself), which is why introducing it required no
' change to ApplyTheme/ApplyThemeToControl/GetPalette or anything else in
' this file.
'
' Color classification ("every visible control should follow the selected
' theme" without hand-editing every screen): ApplyToControl recurses into
' every child of every control it is given, and decides each control's
' role primarily by TYPE (input controls, buttons, grids, ...). For
' Panels/Labels/Buttons, whose role varies screen to screen, the role is
' inferred ONCE per control instance - the first time this service ever
' sees it - from whichever of a small fixed set of colors already hardcoded
' in that control's Designer.vb it currently has (White marks a page body,
' WhiteSmoke marks a header panel, DimGray/ControlDarkDark marks nav
' chrome, DimGray/Gray/Black text marks caption/muted/value text). That
' classification is cached (_roleCache) and reused on every later theme
' switch, rather than re-derived from the control's current (possibly
' already-retheme) color. Any color outside that small known set - alarm
' severity red/orange/green, connection-health colors, validation-error
' Firebrick, chart series colors - is never touched, by construction:
' those are runtime/semantic colors, not theme chrome, and inverting them
' would be actively wrong, not an omission.
Public Class ThemeService

    Public Shared ReadOnly Instance As New ThemeService()

    Private Sub New()
    End Sub

    ' Raised after every successful ApplyTheme() call, with the resolved
    ' (never AppTheme.System) effective theme.
    Public Event ThemeChanged(effectiveTheme As AppTheme)

    Private _currentSettings As New ThemeSettings()
    Private _currentEffectiveTheme As AppTheme = AppTheme.Light

    Private ReadOnly _roleCache As New ConditionalWeakTable(Of Control, RoleBox)

    Public ReadOnly Property CurrentEffectiveTheme As AppTheme
        Get
            Return _currentEffectiveTheme
        End Get
    End Property

    ' Called once at startup (Form1_Load) with the persisted settings -
    ' caches the theme without touching any control, since no window exists
    ' yet to theme. Each Form/page themes itself on construction/first show
    ' via ApplyThemeToControl, reading this cached value.
    Public Sub Initialize(settings As ThemeSettings)

        _currentSettings = If(settings, New ThemeSettings())
        _currentEffectiveTheme = ResolveEffectiveTheme(_currentSettings)

    End Sub

    Public Function ResolveEffectiveTheme(settings As ThemeSettings) As AppTheme

        If settings.FollowSystemTheme OrElse settings.Theme = AppTheme.System Then
            Return ResolveSystemTheme()
        End If

        Return settings.Theme

    End Function

    ' Reads the current Windows light/dark setting once, at the moment the
    ' theme is (re)applied. Deliberately not tracked continuously while
    ' running ("no polling, no timer") - a live OS theme change is picked
    ' up the next time the theme is (re)applied (app restart, or reopening
    ' the Theme settings page and saving), not the instant Windows changes.
    Private Function ResolveSystemTheme() As AppTheme

        Try

            Dim value As Object = Registry.GetValue(
                "HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme", 1)

            If value IsNot Nothing AndAlso Convert.ToInt32(value) = 0 Then
                Return AppTheme.Dark
            End If

            Return AppTheme.Light

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ThemeService")
            Return AppTheme.Light

        End Try

    End Function

    Public Function GetPalette(theme As AppTheme) As ThemePalette

        Select Case theme

            Case AppTheme.Dark
                Return DarkPalette

            Case AppTheme.System
                Return GetPalette(ResolveSystemTheme())

            Case Else
                Return LightPalette

        End Select

    End Function

    ' The single authority for changing the application's theme -
    ' ThemeSettingsService calls this after a successful Save(). Re-walks
    ' every currently open Form (Application.OpenForms) so open windows
    ' update in place, with no restart and no form recreated. "Theme
    ' failures: revert to the previous theme, never leave the application
    ' partially themed" - a failure walking ANY one form aborts the whole
    ' attempt (see BroadcastToOpenForms' isRevert:=False pass, which lets
    ' the exception propagate rather than skipping just the broken form),
    ' because letting every OTHER form keep its new colors while one form
    ' failed partway would itself BE "partially themed" at the application
    ' level. The old theme is then re-broadcast best-effort (isRevert:=True)
    ' to restore a consistent look; the cached settings/effective theme are
    ' only committed once the new theme has been broadcast to every open
    ' form without error.
    Public Function ApplyTheme(settings As ThemeSettings) As Boolean

        Dim newEffectiveTheme As AppTheme = ResolveEffectiveTheme(settings)
        Dim previousSettings As ThemeSettings = _currentSettings
        Dim previousEffectiveTheme As AppTheme = _currentEffectiveTheme

        Try

            BroadcastToOpenForms(newEffectiveTheme, isRevert:=False)

            _currentSettings = settings
            _currentEffectiveTheme = newEffectiveTheme

            RaiseEvent ThemeChanged(newEffectiveTheme)

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ThemeService")

            BroadcastToOpenForms(previousEffectiveTheme, isRevert:=True)

            _currentSettings = previousSettings
            _currentEffectiveTheme = previousEffectiveTheme

            Return False

        End Try

    End Function

    ' isRevert:=False (a genuine theme change attempt) lets any exception
    ' from walking a single form propagate straight out to ApplyTheme's
    ' Catch, which aborts and reverts every form - see remarks above.
    ' isRevert:=True (restoring the previous theme after that abort) is
    ' best-effort instead: a second failure while reverting must not
    ' prevent every OTHER form from at least being restored, since there is
    ' no further fallback theme to revert to beyond this one.
    Private Sub BroadcastToOpenForms(theme As AppTheme, isRevert As Boolean)

        Dim palette As ThemePalette = GetPalette(theme)

        ' Snapshot first - OpenForms is a live view, and walking it while a
        ' Paint/Layout side effect mutates the Controls collection
        ' mid-enumeration would throw.
        Dim openForms As Form() = Application.OpenForms.Cast(Of Form)().ToArray()

        For Each form As Form In openForms

            If form.IsDisposed Then Continue For

            If isRevert Then

                Try
                    ApplyToControl(form, palette)
                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "ThemeService")
                End Try

            Else

                ApplyToControl(form, palette)

            End If

        Next

    End Sub

    ' Applies the CURRENT cached theme to a single control tree on demand -
    ' used the moment a page/dialog is first shown (Form1.LoadPage,
    ' SettingsForm.ShowCategory, dialog constructors), so it is correctly
    ' themed immediately even if it was not part of Application.OpenForms
    ' (a UserControl page) or did not exist yet (a fresh dialog) during the
    ' most recent ApplyTheme() broadcast.
    Public Sub ApplyThemeToControl(root As Control)

        If root Is Nothing Then Return

        Try
            ApplyToControl(root, GetPalette(_currentEffectiveTheme))
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemeService")
        End Try

    End Sub

    ' The generic recursive applier - the engine every entry point above
    ' funnels through. See the class remarks for the classification
    ' strategy. Every branch recurses into control.Controls at the end, so
    ' no descendant is structurally exempt.
    Private Sub ApplyToControl(control As Control, palette As ThemePalette)

        Select Case True

            Case TypeOf control Is Form
                SetBackColor(control, palette.WindowBackColor)
                SetForeColor(control, palette.WindowForeColor)

            Case TypeOf control Is DataGridView
                ApplyToDataGridView(CType(control, DataGridView), palette)

            Case TypeOf control Is TextBoxBase,
                 TypeOf control Is NumericUpDown,
                 TypeOf control Is ComboBox,
                 TypeOf control Is ListBox,
                 TypeOf control Is ListView,
                 TypeOf control Is TreeView

                SetBackColor(control, palette.InputBackColor)
                SetForeColor(control, palette.InputForeColor)

            Case TypeOf control Is Button
                ' Deliberately no explicit BackColor/ForeColor recolor here.
                ' Empirically (see Sprint 24.1 validation), none of this
                ' app's buttons set an explicit Designer BackColor/ForeColor
                ' (FlatStyle.System plus WinForms' own ambient color
                ' inheritance is what they rely on already) - so a Button
                ' already picks up its parent panel's newly-themed color
                ' automatically the moment that parent is recolored above/
                ' before it in this same recursive walk. A button that WAS
                ' given an explicit custom color would also correctly be
                ' left alone here, matching "never touch a semantic/custom
                ' color."
                '
                ' Sprint 32.2: FlatAppearance hover/pressed colors ARE
                ' still worth theming for any Button using FlatStyle.Flat/
                ' Popup - FlatAppearance has no effect at all on
                ' FlatStyle.Standard/System buttons (the case above), so
                ' this can never touch or interfere with them.
                If LightThemeService.Instance.Options.EnableHoverPressedStyling Then
                    ApplyButtonHoverPressedTheme(CType(control, Button), palette)
                End If

            Case TypeOf control Is CheckBox, TypeOf control Is RadioButton
                ApplyThemedForeColorOnly(control, palette)

                ' Sprint 32.2: CheckBox/RadioButton also inherit ButtonBase
                ' and expose the same FlatAppearance surface as Button.
                If LightThemeService.Instance.Options.EnableHoverPressedStyling Then
                    ApplyButtonHoverPressedTheme(CType(control, ButtonBase), palette)
                End If

            Case TypeOf control Is Label
                ApplyThemedForeColorOnly(control, palette)

            Case TypeOf control Is GroupBox
                ApplyThemedForeColorOnly(control, palette)
                ApplyToContainer(control, palette)

            Case TypeOf control Is TabControl
                SetBackColor(control, palette.WindowBackColor)
                SetForeColor(control, palette.WindowForeColor)

                ' Sprint 32.1: plain BackColor/ForeColor has no visual
                ' effect on a TabControl's native tab HEADERS (only the
                ' page body area) - owner-draw is the only way to make the
                ' tab strip itself follow the theme.
                If DarkModeService.Instance.Options.EnableDarkModeForTabHeaders Then
                    ApplyTabControlHeaderTheme(CType(control, TabControl))
                End If

            Case TypeOf control Is Chart
                If DarkModeService.Instance.Options.EnableDarkModeForCharts Then
                    ApplyToChart(CType(control, Chart), palette)
                End If

            Case TypeOf control Is ToolStrip
                ' Covers MenuStrip/ContextMenuStrip/StatusStrip (all
                ' inherit ToolStrip) if any are ever added as a child of a
                ' themed control tree - none exist in this app today.
                If DarkModeService.Instance.Options.EnableDarkModeForMenus Then
                    ApplyToToolStrip(CType(control, ToolStrip), palette)
                End If

            Case TypeOf control Is Panel,
                 TypeOf control Is TableLayoutPanel,
                 TypeOf control Is FlowLayoutPanel,
                 TypeOf control Is TabPage,
                 TypeOf control Is UserControl

                ApplyToContainer(control, palette)

            Case Else
                ' Unknown/custom control type - never guess at its colors,
                ' but still recurse into whatever it contains below.

        End Select

        For Each child As Control In control.Controls
            ApplyToControl(child, palette)
        Next

    End Sub

    Private Sub ApplyToContainer(control As Control, palette As ThemePalette)

        Dim role As ControlRole = GetOrClassify(control, Function(c) ClassifyContainerRole(c.BackColor))

        Select Case role

            Case ControlRole.Header
                SetBackColor(control, palette.HeaderBackColor)

            Case ControlRole.Body
                SetBackColor(control, palette.PanelBackColor)

            Case ControlRole.PageCanvas
                SetBackColor(control, palette.CanvasBackColor)

            Case Else
                ' Chrome (nav panels - deliberately constant across themes,
                ' see class remarks) or Unstyled (a custom/status color) -
                ' never touched either way.

        End Select

    End Sub

    ' Shared by Label/CheckBox/RadioButton/GroupBox - all of them only ever
    ' need their text color themed (their BackColor, when set at all, is
    ' handled as a container above for GroupBox, or is intentionally left
    ' alone for Label/CheckBox/RadioButton, which are transparent/parent-
    ' colored in every screen in this app).
    Private Sub ApplyThemedForeColorOnly(control As Control, palette As ThemePalette)

        Dim role As ControlRole = GetOrClassify(control, Function(c) ClassifyTextRole(c.ForeColor))
        Dim targetColor As Color

        Select Case role

            Case ControlRole.Caption
                targetColor = palette.HeaderForeColor

            Case ControlRole.Muted
                targetColor = palette.MutedForeColor

            Case ControlRole.Value
                targetColor = palette.PanelForeColor

            Case Else
                ' Unstyled - White nav/chrome text, Firebrick validation
                ' errors, alarm severity/connection-health colors, etc.
                ' Never touched, not even when disabled (its color already
                ' carries meaning this service must not guess at).
                Return

        End Select

        ' Sprint 32.2: WinForms does not automatically dim Label/CheckBox/
        ' RadioButton text when Enabled=False (unlike TextBox/Button, which
        ' already gray out natively) - substitute the palette's muted color
        ' so a disabled field actually reads as disabled.
        If Not control.Enabled AndAlso LightThemeService.Instance.Options.EnableDisabledStateDimming Then
            targetColor = palette.MutedForeColor
        End If

        SetForeColor(control, targetColor)

    End Sub

    ' Sprint 32.2: FlatAppearance.MouseOverBackColor/MouseDownBackColor/
    ' BorderColor only have any visual effect on FlatStyle.Flat/Popup
    ' buttons - Standard/System-styled buttons (every real Button in this
    ' app today) ignore FlatAppearance entirely and are correctly left
    ' untouched here, matching the no-op comment on the Button Case above.
    '
    ' Later sprints (Alarms/Logs/Tag Manager/Watch Table/Settings/PLC
    ' Monitor's own colored action buttons - Save/Delete/Connect/etc, each
    ' with an explicit BackColor and white text) exposed a real bug here:
    ' unconditionally hovering to palette.HeaderBackColor replaces a
    ' button's own accent color with a near-white (Light theme) or
    ' near-black (Dark theme) chrome color the instant the mouse enters it
    ' - exactly the "turns full white and unreadable on hover" report. A
    ' button with its own explicit accent color must keep that identity on
    ' hover/press (a darkened/lightened variant of ITS OWN color); only a
    ' button relying on ambient/theme-neutral coloring (no custom
    ' BackColor - this app's original, pre-color-polish buttons) still
    ' gets the generic palette-driven hover this always used.
    Private Sub ApplyButtonHoverPressedTheme(button As ButtonBase, palette As ThemePalette)

        If button.FlatStyle <> FlatStyle.Flat AndAlso button.FlatStyle <> FlatStyle.Popup Then Return

        If IsCustomAccentColor(button.BackColor, palette) Then

            button.FlatAppearance.MouseOverBackColor = AdjustBrightness(button.BackColor, 0.85F)
            button.FlatAppearance.MouseDownBackColor = AdjustBrightness(button.BackColor, 0.7F)
            button.FlatAppearance.BorderColor = AdjustBrightness(button.BackColor, 0.7F)

        Else

            button.FlatAppearance.MouseOverBackColor = palette.HeaderBackColor
            button.FlatAppearance.MouseDownBackColor = palette.AccentColor
            button.FlatAppearance.BorderColor = palette.BorderColor

        End If

    End Sub

    ' A button opts into "keep my own color on hover" simply by having a
    ' BackColor that isn't one of the ambient/neutral colors a theme-
    ' following button would have (the palette's own body/header/window
    ' shades, or the WinForms default control face) - the same "infer role
    ' from the specific color already there" approach ClassifyContainerRole/
    ' ClassifyTextRole use elsewhere in this class.
    Private Shared Function IsCustomAccentColor(color As Color, palette As ThemePalette) As Boolean

        Return color.ToArgb() <> palette.PanelBackColor.ToArgb() AndAlso
               color.ToArgb() <> palette.HeaderBackColor.ToArgb() AndAlso
               color.ToArgb() <> palette.WindowBackColor.ToArgb() AndAlso
               color.ToArgb() <> SystemColors.Control.ToArgb() AndAlso
               color.ToArgb() <> Color.Transparent.ToArgb()

    End Function

    ' factor < 1 darkens, factor > 1 lightens - multiplies each RGB
    ' channel and clamps, the simplest possible "shade of this exact
    ' color" transform, so a hover/pressed state always visibly relates
    ' back to the button's own accent color instead of being an unrelated
    ' theme color.
    Private Shared Function AdjustBrightness(color As Color, factor As Single) As Color

        Return Color.FromArgb(
            color.A,
            Math.Max(0, Math.Min(255, CInt(color.R * factor))),
            Math.Max(0, Math.Min(255, CInt(color.G * factor))),
            Math.Max(0, Math.Min(255, CInt(color.B * factor))))

    End Function

    ' Sprint 32.1: TabControl headers are natively drawn by Windows and
    ' ignore BackColor/ForeColor entirely - OwnerDrawFixed plus a DrawItem
    ' handler is the only way to theme them. TabControl_DrawItem is an
    ' INSTANCE method (reads _currentEffectiveTheme directly, always the
    ' live value - never a captured/stale palette), and since ThemeService
    ' itself is a singleton, AddressOf always binds to the same delegate
    ' target - RemoveHandler-then-AddHandler here reliably prevents this
    ' from stacking a second DrawItem subscription on a TabControl that
    ' lives through multiple theme switches.
    Private Sub ApplyTabControlHeaderTheme(tabControl As TabControl)

        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed

        RemoveHandler tabControl.DrawItem, AddressOf TabControl_DrawItem
        AddHandler tabControl.DrawItem, AddressOf TabControl_DrawItem

        tabControl.Invalidate()

    End Sub

    Private Sub TabControl_DrawItem(sender As Object, e As DrawItemEventArgs)

        Dim tabControl As TabControl = TryCast(sender, TabControl)
        If tabControl Is Nothing OrElse e.Index < 0 OrElse e.Index >= tabControl.TabPages.Count Then Return

        Dim palette As ThemePalette = GetPalette(_currentEffectiveTheme)
        Dim tabPage As TabPage = tabControl.TabPages(e.Index)
        Dim tabRect As Rectangle = tabControl.GetTabRect(e.Index)
        Dim isSelected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected

        Using backBrush As New SolidBrush(If(isSelected, palette.PanelBackColor, palette.HeaderBackColor))
            e.Graphics.FillRectangle(backBrush, tabRect)
        End Using

        Using textBrush As New SolidBrush(If(isSelected, palette.PanelForeColor, palette.MutedForeColor)),
              sf As New StringFormat() With {
                  .Alignment = StringAlignment.Center,
                  .LineAlignment = StringAlignment.Center}

            e.Graphics.DrawString(tabPage.Text, tabControl.Font, textBrush, tabRect, sf)

        End Using

    End Sub

    ' Sprint 32.1: recolors chrome only (background, ChartArea, axes,
    ' gridlines, legend) - Series colors are never touched, matching this
    ' service's own established rule for every other semantic/status color
    ' (alarm severity, connection health): a chart series' color usually
    ' carries meaning (which tag, which severity) that theme switching must
    ' never silently alter.
    Private Sub ApplyToChart(chart As Chart, palette As ThemePalette)

        chart.BackColor = palette.PanelBackColor

        For Each area As ChartArea In chart.ChartAreas

            area.BackColor = palette.PanelBackColor

            area.AxisX.LineColor = palette.BorderColor
            area.AxisX.LabelStyle.ForeColor = palette.PanelForeColor
            area.AxisX.MajorGrid.LineColor = palette.BorderColor
            area.AxisX.TitleForeColor = palette.PanelForeColor

            area.AxisY.LineColor = palette.BorderColor
            area.AxisY.LabelStyle.ForeColor = palette.PanelForeColor
            area.AxisY.MajorGrid.LineColor = palette.BorderColor
            area.AxisY.TitleForeColor = palette.PanelForeColor

        Next

        For Each legend As Legend In chart.Legends
            legend.BackColor = palette.PanelBackColor
            legend.ForeColor = palette.PanelForeColor
        Next

        For Each title As Title In chart.Titles
            title.ForeColor = palette.PanelForeColor
        Next

    End Sub

    ' Sprint 32.1: ToolStripProfessionalRenderer + a theme-derived
    ' ProfessionalColorTable is the standard WinForms mechanism for
    ' recoloring a ToolStrip-family control (MenuStrip/ContextMenuStrip/
    ' StatusStrip all inherit ToolStrip) - plain BackColor alone does not
    ' reach dropdown/menu-item/border colors.
    Private Sub ApplyToToolStrip(toolStrip As ToolStrip, palette As ThemePalette)

        toolStrip.BackColor = palette.HeaderBackColor
        toolStrip.ForeColor = palette.HeaderForeColor
        toolStrip.Renderer = New ToolStripProfessionalRenderer(New ThemedToolStripColorTable(palette))

    End Sub

    Private Sub ApplyToDataGridView(grid As DataGridView, palette As ThemePalette)

        ' DataGridView.BackgroundColor - not the inherited Control.BackColor
        ' - is what actually paints the area behind/around cells.
        If grid.BackgroundColor <> palette.GridBackColor Then
            grid.BackgroundColor = palette.GridBackColor
        End If

        If grid.GridColor <> palette.BorderColor Then
            grid.GridColor = palette.BorderColor
        End If

        If grid.DefaultCellStyle.BackColor <> palette.GridBackColor OrElse grid.DefaultCellStyle.ForeColor <> palette.GridForeColor Then

            grid.DefaultCellStyle.BackColor = palette.GridBackColor
            grid.DefaultCellStyle.ForeColor = palette.GridForeColor
            grid.DefaultCellStyle.SelectionBackColor = palette.AccentColor
            grid.DefaultCellStyle.SelectionForeColor = palette.WindowForeColor

        End If

        ' Grid-level defaults only - a row's own DefaultCellStyle (used
        ' elsewhere in this app for alarm-severity row coloring) is never
        ' touched here, so semantic per-row colors survive a theme change.
        grid.ColumnHeadersDefaultCellStyle.BackColor = palette.GridHeaderBackColor
        grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.GridHeaderForeColor
        grid.AlternatingRowsDefaultCellStyle.BackColor = palette.GridAltRowColor
        grid.RowHeadersDefaultCellStyle.BackColor = palette.GridBackColor
        grid.RowHeadersDefaultCellStyle.ForeColor = palette.GridForeColor

        ' Required for ColumnHeadersDefaultCellStyle to actually take
        ' effect instead of the native OS header visual style.
        grid.EnableHeadersVisualStyles = False

    End Sub

    Private Function GetOrClassify(control As Control, classifier As Func(Of Control, ControlRole)) As ControlRole

        Dim box As RoleBox = Nothing

        If _roleCache.TryGetValue(control, box) Then
            Return box.Role
        End If

        Dim role As ControlRole = classifier(control)
        _roleCache.Add(control, New RoleBox With {.Role = role})

        Return role

    End Function

    Private Shared Function ClassifyContainerRole(originalBackColor As Color) As ControlRole

        If originalBackColor = Color.WhiteSmoke Then Return ControlRole.Header
        If originalBackColor = Color.White Then Return ControlRole.Body
        If originalBackColor = Color.DimGray OrElse originalBackColor = SystemColors.ControlDarkDark Then Return ControlRole.Chrome
        If originalBackColor = Color.FromArgb(214, 230, 250) Then Return ControlRole.PageCanvas

        Return ControlRole.Unstyled

    End Function

    Private Shared Function ClassifyTextRole(originalForeColor As Color) As ControlRole

        If originalForeColor = Color.DimGray Then Return ControlRole.Caption
        If originalForeColor = Color.Gray Then Return ControlRole.Muted
        If originalForeColor = Color.Black Then Return ControlRole.Value

        Return ControlRole.Unstyled

    End Function

    Private Shared Sub SetBackColor(control As Control, color As Color)

        If control.BackColor <> color Then
            control.BackColor = color
        End If

    End Sub

    Private Shared Sub SetForeColor(control As Control, color As Color)

        If control.ForeColor <> color Then
            control.ForeColor = color
        End If

    End Sub

    Private Enum ControlRole
        Header
        Body
        Chrome
        Caption
        Muted
        Value
        PageCanvas
        Unstyled
    End Enum

    Private Class RoleBox
        Public Property Role As ControlRole
    End Class

    ' Built once, reused for every ApplyTheme/ApplyThemeToControl call -
    ' "reuse colors where possible."
    '
    ' Sprint 32.2: MutedForeColor and BorderColor were refined for
    ' professional contrast/visibility, verified against WCAG 2.1's 4.5:1
    ' normal-text contrast ratio:
    ' - MutedForeColor was Color.Gray (128,128,128) on White, which
    '   measures ~3.95:1 - FAILS the 4.5:1 minimum for normal-size text
    '   (this app's "subtext"/caption labels render at 8-9pt). FromArgb(89,
    '   89,89) measures ~7.0:1, comfortably passing while still reading as
    '   a distinctly muted/secondary gray next to WindowForeColor's black.
    ' - BorderColor was Gainsboro (220,220,220) on White, ~1.5:1 - fine for
    '   WCAG (non-text borders/gridlines have no contrast minimum) but
    '   often too faint to visually register as a border on typical
    '   monitors. FromArgb(200,200,200) is a modest, still-subtle increase.
    ' HeaderForeColor (DimGray, ~4.9:1) already passes 4.5:1 and is left
    ' unchanged. No DarkPalette value is touched by this sprint.
    Private Shared ReadOnly LightPalette As New ThemePalette With {
        .WindowBackColor = Color.White,
        .WindowForeColor = Color.Black,
        .PanelBackColor = Color.White,
        .PanelForeColor = Color.Black,
        .HeaderBackColor = Color.WhiteSmoke,
        .HeaderForeColor = Color.DimGray,
        .MutedForeColor = Color.FromArgb(89, 89, 89),
        .InputBackColor = Color.White,
        .InputForeColor = Color.Black,
        .GridBackColor = Color.White,
        .GridForeColor = Color.Black,
        .GridHeaderBackColor = Color.WhiteSmoke,
        .GridHeaderForeColor = Color.DimGray,
        .GridAltRowColor = Color.FromArgb(245, 245, 245),
        .BorderColor = Color.FromArgb(200, 200, 200),
        .AccentColor = SystemColors.Highlight,
        .CanvasBackColor = Color.FromArgb(214, 230, 250)
    }

    Private Shared ReadOnly DarkPalette As New ThemePalette With {
        .WindowBackColor = Color.FromArgb(30, 30, 30),
        .WindowForeColor = Color.FromArgb(230, 230, 230),
        .PanelBackColor = Color.FromArgb(37, 37, 38),
        .PanelForeColor = Color.FromArgb(230, 230, 230),
        .HeaderBackColor = Color.FromArgb(45, 45, 48),
        .HeaderForeColor = Color.FromArgb(230, 230, 230),
        .MutedForeColor = Color.Silver,
        .InputBackColor = Color.FromArgb(51, 51, 55),
        .InputForeColor = Color.FromArgb(230, 230, 230),
        .GridBackColor = Color.FromArgb(37, 37, 38),
        .GridForeColor = Color.FromArgb(230, 230, 230),
        .GridHeaderBackColor = Color.FromArgb(45, 45, 48),
        .GridHeaderForeColor = Color.FromArgb(230, 230, 230),
        .GridAltRowColor = Color.FromArgb(42, 42, 43),
        .BorderColor = Color.FromArgb(63, 63, 70),
        .AccentColor = Color.SteelBlue,
        .CanvasBackColor = Color.FromArgb(45, 45, 48)
    }

End Class

' Sprint 24.1: a plain color role lookup table, two of which
' (LightPalette/DarkPalette) are built once as Shared ReadOnly fields on
' ThemeService. Not persisted, not user-editable - "custom color editor /
' user-defined themes" are explicitly out of scope this sprint.
Public Class ThemePalette

    Public Property WindowBackColor As Color
    Public Property WindowForeColor As Color

    Public Property PanelBackColor As Color
    Public Property PanelForeColor As Color

    Public Property HeaderBackColor As Color
    Public Property HeaderForeColor As Color

    Public Property MutedForeColor As Color

    Public Property InputBackColor As Color
    Public Property InputForeColor As Color

    Public Property GridBackColor As Color
    Public Property GridForeColor As Color
    Public Property GridHeaderBackColor As Color
    Public Property GridHeaderForeColor As Color
    Public Property GridAltRowColor As Color
    Public Property BorderColor As Color

    Public Property AccentColor As Color

    ' Professional/color polish pass: the light-blue backdrop every
    ' redesigned nav page's content canvas now uses (behind its White
    ' header/cards), replacing the flat WhiteSmoke every page used before.
    ' Kept as its own role/property rather than folding it into HeaderColor
    ' - WhiteSmoke is still used by several un-redesigned dialog Forms, and
    ' those must keep rendering exactly as before.
    Public Property CanvasBackColor As Color

End Class

' Sprint 32.1: drives ToolStripProfessionalRenderer for MenuStrip/
' ContextMenuStrip/StatusStrip from the same ThemePalette every other
' control is themed from - only the properties that visibly matter for a
' flat, borderless strip are overridden; everything else falls back to
' ProfessionalColorTable's own defaults.
Friend Class ThemedToolStripColorTable
    Inherits ProfessionalColorTable

    Private ReadOnly _palette As ThemePalette

    Public Sub New(palette As ThemePalette)
        _palette = palette
    End Sub

    Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
        Get
            Return _palette.PanelBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuStripGradientBegin As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuStripGradientEnd As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
        Get
            Return _palette.PanelBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
        Get
            Return _palette.PanelBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
        Get
            Return _palette.PanelBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuBorder As Color
        Get
            Return _palette.BorderColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemBorder As Color
        Get
            Return _palette.AccentColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelected As Color
        Get
            Return _palette.AccentColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
        Get
            Return _palette.AccentColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
        Get
            Return _palette.AccentColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemPressedGradientBegin As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemPressedGradientEnd As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property SeparatorDark As Color
        Get
            Return _palette.BorderColor
        End Get
    End Property

    Public Overrides ReadOnly Property SeparatorLight As Color
        Get
            Return _palette.BorderColor
        End Get
    End Property

    Public Overrides ReadOnly Property StatusStripGradientBegin As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property StatusStripGradientEnd As Color
        Get
            Return _palette.HeaderBackColor
        End Get
    End Property

    Public Overrides ReadOnly Property ToolStripBorder As Color
        Get
            Return _palette.BorderColor
        End Get
    End Property

End Class
