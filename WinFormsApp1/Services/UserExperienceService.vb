Imports System.Collections.Generic
Imports System.Drawing
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms

''' <summary>
''' Sprint 31.5: Single authority for User Experience (UX) improvements.
''' Provides global tooltip management, toast notifications, loading/busy overlays,
''' progress dialog framework, consistent MessageBox wrapper, keyboard shortcut handling,
''' focus management, tab order optimization, double buffering (flicker reduction),
''' and accessibility enhancements.
''' 
''' Features:
''' - Uses a single shared UI timer for toast notifications (no duplicate timers).
''' - Thread-safe UI updates.
''' - Reuses ThemeService, LocalizationService, ResponsiveLayoutService, IconService, and LoggingService.
''' </summary>
Public Class UserExperienceService
    Implements IDisposable

    Public Shared ReadOnly Instance As New UserExperienceService()

    Private ReadOnly _options As New UserExperienceOptions()
    Private ReadOnly _sharedToolTip As New ToolTip() With {
        .ShowAlways = True,
        .InitialDelay = 400,
        .ReshowDelay = 100,
        .AutoPopDelay = 5000,
        .IsBalloon = False
    }

    ' Single shared UI timer for toast auto-dismissal
    Private ReadOnly _toastTimer As New Timer() With {.Interval = 250}
    Private ReadOnly _activeToasts As New List(Of ToastInfo)()
    Private ReadOnly _toastLock As New Object()

    ' Cache saved focus per control container
    Private ReadOnly _savedFocusCache As New ConditionalWeakTable(Of Control, Control)()

    ' Cache double buffered controls to avoid repeated reflection application
    Private ReadOnly _doubleBufferedCache As New ConditionalWeakTable(Of Control, Object)()

    ' Cache active busy overlay states with ref counting for safe nested calls
    Private Class BusyOverlayState
        Public Property RefCount As Integer = 0
        Public Property OverlayPanel As Panel
    End Class
    Private ReadOnly _busyOverlays As New Dictionary(Of Control, BusyOverlayState)()

    Private _isInitialized As Boolean = False
    Private _disposed As Boolean = False

    Private Sub New()
        _sharedToolTip.UseFading = True
        _sharedToolTip.UseAnimation = True

        ' Sprint 32.1: ToolTip is a Component, not a Control, so it is
        ' structurally unreachable by ThemeService.ApplyToControl's
        ' Controls-tree recursion - this class owns the shared instance, so
        ' it is responsible for keeping it theme-consistent itself, the
        ' same way StatusLedControl already does for its own ToolTip.
        ApplyToolTipTheme()
        Try
            AddHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
        Catch
        End Try
    End Sub

    Private Sub OnThemeChanged(effectiveTheme As AppTheme)
        ApplyToolTipTheme()
    End Sub

    Private Sub ApplyToolTipTheme()
        Try
            If Not DarkModeService.Instance.Options.EnableDarkModeForToolTips Then Return

            Dim palette As ThemePalette = ThemeService.Instance.GetPalette(ThemeService.Instance.CurrentEffectiveTheme)
            _sharedToolTip.BackColor = palette.PanelBackColor
            _sharedToolTip.ForeColor = palette.PanelForeColor
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ApplyToolTipTheme")
        End Try
    End Sub

    Public ReadOnly Property Options As UserExperienceOptions
        Get
            Return _options
        End Get
    End Property

    ''' <summary>
    ''' Initializes the User Experience Service.
    ''' </summary>
    Public Sub Initialize(Optional options As UserExperienceOptions = Nothing)
        If options IsNot Nothing Then
            _options.EnableGlobalTooltips = options.EnableGlobalTooltips
            _options.EnableToastNotifications = options.EnableToastNotifications
            _options.EnableBusyOverlay = options.EnableBusyOverlay
            _options.EnableProgressFramework = options.EnableProgressFramework
            _options.EnableDoubleBuffering = options.EnableDoubleBuffering
            _options.EnableTabOrderOptimization = options.EnableTabOrderOptimization
            _options.EnableAccessibilityEnhancements = options.EnableAccessibilityEnhancements
            _options.EnableKeyboardShortcuts = options.EnableKeyboardShortcuts
            _options.ToastDurationMs = options.ToastDurationMs
            _options.MaxConcurrentToasts = options.MaxConcurrentToasts
        End If

        If Not _isInitialized Then
            _isInitialized = True
            AddHandler _toastTimer.Tick, AddressOf OnToastTimerTick
        End If
    End Sub

    ''' <summary>
    ''' Applies comprehensive UX enhancements recursively to a form or control tree.
    ''' Enables double buffering, optimizes tab order, populates accessibility properties,
    ''' and sets context-sensitive tooltips.
    ''' </summary>
    Public Sub ApplyUXEnhancements(targetControl As Control)
        If targetControl Is Nothing Then Return

        If targetControl.InvokeRequired Then
            targetControl.Invoke(Sub() ApplyUXEnhancements(targetControl))
            Return
        End If

        Try
            ' 1. Enable Double Buffering for Flicker Reduction
            If _options.EnableDoubleBuffering Then
                EnableDoubleBuffering(targetControl)
            End If

            ' 2. Optimize Tab Order and Accessibility
            If _options.EnableTabOrderOptimization OrElse _options.EnableAccessibilityEnhancements Then
                OptimizeTabOrderAndAccessibility(targetControl)
            End If

            ' 3. Apply Context-Sensitive Tooltips
            If _options.EnableGlobalTooltips Then
                ApplyToolTips(targetControl)
            End If

            ' 4. Enable KeyPreview for forms
            If TypeOf targetControl Is Form AndAlso _options.EnableKeyboardShortcuts Then
                DirectCast(targetControl, Form).KeyPreview = True
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ApplyUXEnhancements")
        End Try
    End Sub

    ''' <summary>
    ''' Enables double buffering via reflection on a control and its children to eliminate flickering.
    ''' Avoids repeated application using layout caching.
    ''' </summary>
    Public Sub EnableDoubleBuffering(control As Control)
        If control Is Nothing Then Return

        Try
            Dim dummy As Object = Nothing
            If Not _doubleBufferedCache.TryGetValue(control, dummy) Then
                _doubleBufferedCache.Add(control, Me)
                Dim propertyInfo As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
                If propertyInfo IsNot Nothing Then
                    propertyInfo.SetValue(control, True, Nothing)
                End If
            End If

            For Each child As Control In control.Controls
                EnableDoubleBuffering(child)
            Next
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.EnableDoubleBuffering")
        End Try
    End Sub

    ''' <summary>
    ''' Optimizes sequential tab order and populates accessibility attributes across a control tree.
    ''' </summary>
    Public Sub OptimizeTabOrderAndAccessibility(container As Control)
        If container Is Nothing Then Return

        Try
            Dim tabIndexCounter As Integer = 0
            AssignTabOrderRecursive(container, tabIndexCounter)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.OptimizeTabOrderAndAccessibility")
        End Try
    End Sub

    Private Sub AssignTabOrderRecursive(parent As Control, ByRef tabIndexCounter As Integer)
        If parent Is Nothing Then Return

        For Each child As Control In parent.Controls
            child.TabIndex = tabIndexCounter
            tabIndexCounter += 1

            ' TabStop rules: Input controls get TabStop=True; static containers/labels get TabStop=False
            If TypeOf child Is TextBox OrElse TypeOf child Is ComboBox OrElse TypeOf child Is Button OrElse
               TypeOf child Is CheckBox OrElse TypeOf child Is RadioButton OrElse TypeOf child Is NumericUpDown OrElse
               TypeOf child Is DataGridView Then
                child.TabStop = True
            ElseIf TypeOf child Is Label OrElse TypeOf child Is Panel OrElse TypeOf child Is GroupBox OrElse TypeOf child Is PictureBox Then
                child.TabStop = False
            End If

            ' Accessibility attributes
            If _options.EnableAccessibilityEnhancements Then
                If String.IsNullOrEmpty(child.AccessibleName) Then
                    If Not String.IsNullOrEmpty(child.Text) Then
                        child.AccessibleName = child.Text.Replace("&", "")
                    ElseIf Not String.IsNullOrEmpty(child.Name) Then
                        child.AccessibleName = child.Name
                    End If
                End If

                If String.IsNullOrEmpty(child.AccessibleDescription) AndAlso Not String.IsNullOrEmpty(child.AccessibleName) Then
                    child.AccessibleDescription = $"{child.AccessibleName} Control"
                End If
            End If

            If child.HasChildren Then
                AssignTabOrderRecursive(child, tabIndexCounter)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Sets context-sensitive tooltips on controls using resource key translations or tags.
    ''' </summary>
    Public Sub ApplyToolTips(control As Control)
        If control Is Nothing Then Return

        Try
            If control.Tag IsNot Nothing AndAlso TypeOf control.Tag Is String Then
                Dim key As String = CStr(control.Tag)
                If Not String.IsNullOrEmpty(key) AndAlso key.EndsWith("Tip") Then
                    Dim translated As String = LocalizationService.Instance.Translate(key)
                    If Not String.IsNullOrEmpty(translated) AndAlso translated <> key Then
                        _sharedToolTip.SetToolTip(control, translated)
                    End If
                End If
            End If

            For Each child As Control In control.Controls
                ApplyToolTips(child)
            Next
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ApplyToolTips")
        End Try
    End Sub

    ''' <summary>
    ''' Displays a non-intrusive floating toast notification card on the target form.
    ''' </summary>
    Public Sub ShowToast(owner As Form, message As String, Optional type As NotificationType = NotificationType.Information, Optional title As String = Nothing)
        If owner Is Nothing OrElse String.IsNullOrEmpty(message) OrElse Not _options.EnableToastNotifications Then
            Return
        End If

        If owner.InvokeRequired Then
            owner.Invoke(Sub() ShowToast(owner, message, type, title))
            Return
        End If

        Try
            Dim dpiScale As Single = ResponsiveLayoutService.Instance.GetDpiScale(owner)
            Dim toastWidth As Integer = CInt(Math.Round(320 * dpiScale))
            Dim toastHeight As Integer = CInt(Math.Round(70 * dpiScale))

            Dim toastPanel As New Panel() With {
                .Size = New Size(toastWidth, toastHeight),
                .BorderStyle = BorderStyle.FixedSingle,
                .BackColor = GetToastBgColor(type),
                .ForeColor = Color.White
            }

            ' Header Title
            Dim headerText As String = If(Not String.IsNullOrEmpty(title), title, type.ToString())
            Dim lblTitle As New Label() With {
                .Text = headerText,
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Location = New Point(CInt(40 * dpiScale), CInt(8 * dpiScale)),
                .AutoSize = True
            }
            toastPanel.Controls.Add(lblTitle)

            ' Message Body
            Dim lblMessage As New Label() With {
                .Text = message,
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Location = New Point(CInt(40 * dpiScale), CInt(28 * dpiScale)),
                .Size = New Size(toastWidth - CInt(50 * dpiScale), CInt(36 * dpiScale)),
                .AutoEllipsis = True
            }
            toastPanel.Controls.Add(lblMessage)

            ' Position Toast at bottom-right corner of owner form
            PositionToast(toastPanel, owner)

            owner.Controls.Add(toastPanel)
            toastPanel.BringToFront()

            SyncLock _toastLock
                _activeToasts.Add(New ToastInfo With {
                    .Panel = toastPanel,
                    .Owner = owner,
                    .CreatedTime = DateTime.UtcNow,
                    .DurationMs = _options.ToastDurationMs
                })

                If Not _toastTimer.Enabled Then
                    _toastTimer.Start()
                End If
            End SyncLock
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ShowToast")
        End Try
    End Sub

    Private Sub PositionToast(toastPanel As Panel, owner As Form)
        Dim rightMargin As Integer = 20
        Dim bottomMargin As Integer = 20

        SyncLock _toastLock
            Dim activeCount As Integer = _activeToasts.Count
            Dim yOffset As Integer = owner.ClientSize.Height - bottomMargin - ((activeCount + 1) * (toastPanel.Height + 10))
            yOffset = Math.Max(10, yOffset)

            toastPanel.Location = New Point(owner.ClientSize.Width - toastPanel.Width - rightMargin, yOffset)
        End SyncLock
    End Sub

    Private Sub OnToastTimerTick(sender As Object, e As EventArgs)
        SyncLock _toastLock
            Dim now As DateTime = DateTime.UtcNow
            Dim expiredToasts As New List(Of ToastInfo)()

            For Each toast As ToastInfo In _activeToasts
                If (now - toast.CreatedTime).TotalMilliseconds >= toast.DurationMs Then
                    expiredToasts.Add(toast)
                End If
            Next

            For Each expired As ToastInfo In expiredToasts
                _activeToasts.Remove(expired)
                If expired.Owner IsNot Nothing AndAlso Not expired.Owner.IsDisposed AndAlso expired.Panel IsNot Nothing Then
                    expired.Owner.Controls.Remove(expired.Panel)
                    expired.Panel.Dispose()
                End If
            Next

            If _activeToasts.Count = 0 Then
                _toastTimer.Stop()
            End If
        End SyncLock
    End Sub

    Private Function GetToastBgColor(type As NotificationType) As Color
        Select Case type
            Case NotificationType.Success
                Return Color.FromArgb(40, 140, 70)
            Case NotificationType.Warning
                Return Color.FromArgb(200, 130, 20)
            Case NotificationType.Error
                Return Color.FromArgb(190, 45, 45)
            Case Else
                Return Color.FromArgb(45, 105, 180)
        
        End Select
    End Function

    ''' <summary>
    ''' Shows a semi-transparent loading/busy overlay panel over target control.
    ''' Supports nested calls via ref counting.
    ''' </summary>
    Public Sub ShowBusyOverlay(targetControl As Control, Optional message As String = Nothing)
        If targetControl Is Nothing OrElse Not _options.EnableBusyOverlay Then Return

        If targetControl.InvokeRequired Then
            targetControl.Invoke(Sub() ShowBusyOverlay(targetControl, message))
            Return
        End If

        Try
            SyncLock _busyOverlays
                Dim state As BusyOverlayState = Nothing
                If Not _busyOverlays.TryGetValue(targetControl, state) OrElse state Is Nothing Then
                    state = New BusyOverlayState()
                    _busyOverlays(targetControl) = state
                End If

                state.RefCount += 1

                If state.OverlayPanel Is Nothing OrElse state.OverlayPanel.IsDisposed Then
                    Dim overlay As New Panel() With {
                        .Size = targetControl.Size,
                        .Location = New Point(0, 0),
                        .BackColor = Color.FromArgb(160, 30, 30, 30),
                        .Dock = DockStyle.Fill
                    }

                    Dim statusMsg As String = If(Not String.IsNullOrEmpty(message), message, LocalizationService.Instance.Translate("StatusLoading"))
                    If String.IsNullOrEmpty(statusMsg) Then statusMsg = "Loading, please wait..."

                    Dim lblMessage As New Label() With {
                        .Text = statusMsg,
                        .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
                        .ForeColor = Color.White,
                        .AutoSize = True,
                        .BackColor = Color.Transparent
                    }

                    overlay.Controls.Add(lblMessage)
                    lblMessage.Location = New Point((overlay.Width - lblMessage.PreferredWidth) \ 2, (overlay.Height - lblMessage.PreferredHeight) \ 2)

                    targetControl.Controls.Add(overlay)
                    overlay.BringToFront()

                    state.OverlayPanel = overlay
                ElseIf Not String.IsNullOrEmpty(message) Then
                    For Each child As Control In state.OverlayPanel.Controls
                        If TypeOf child Is Label Then
                            child.Text = message
                            Exit For
                        End If
                    Next
                End If
            End SyncLock
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ShowBusyOverlay")
        End Try
    End Sub

    ''' <summary>
    ''' Removes the busy overlay panel from target control when ref count reaches zero.
    ''' </summary>
    Public Sub HideBusyOverlay(targetControl As Control)
        If targetControl Is Nothing Then Return

        If targetControl.InvokeRequired Then
            targetControl.Invoke(Sub() HideBusyOverlay(targetControl))
            Return
        End If

        Try
            SyncLock _busyOverlays
                Dim state As BusyOverlayState = Nothing
                If _busyOverlays.TryGetValue(targetControl, state) AndAlso state IsNot Nothing Then
                    state.RefCount -= 1
                    If state.RefCount <= 0 Then
                        _busyOverlays.Remove(targetControl)
                        If state.OverlayPanel IsNot Nothing AndAlso Not state.OverlayPanel.IsDisposed Then
                            targetControl.Controls.Remove(state.OverlayPanel)
                            state.OverlayPanel.Dispose()
                        End If
                    End If
                End If
            End SyncLock
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.HideBusyOverlay")
        End Try
    End Sub

    ''' <summary>
    ''' Wraps system MessageBox with consistent localization, titles, and formatting.
    ''' </summary>
    Public Function ShowMessageBox(owner As IWin32Window, message As String, Optional caption As String = Nothing, Optional buttons As MessageBoxButtons = MessageBoxButtons.OK, Optional icon As MessageBoxIcon = MessageBoxIcon.Information) As DialogResult
        Try
            Dim titleText As String = If(Not String.IsNullOrEmpty(caption), caption, LocalizationService.Instance.Translate("AppTitle"))
            If String.IsNullOrEmpty(titleText) Then titleText = "PLC Management System"

            Return MessageBox.Show(owner, message, titleText, buttons, icon)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.ShowMessageBox")
            Return DialogResult.OK
        End Try
    End Function

    ''' <summary>
    ''' Saves current focused control in container for focus restoration later.
    ''' </summary>
    Public Sub SaveFocus(container As Control)
        If container Is Nothing Then Return
        Try
            Dim focused As Control = GetFocusedControl(container)
            If focused IsNot Nothing Then
                _savedFocusCache.Remove(container)
                _savedFocusCache.Add(container, focused)
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.SaveFocus")
        End Try
    End Sub

    ''' <summary>
    ''' Restores previously focused control in container.
    ''' </summary>
    Public Sub RestoreFocus(container As Control)
        If container Is Nothing Then Return
        Try
            Dim savedControl As Control = Nothing
            If _savedFocusCache.TryGetValue(container, savedControl) AndAlso savedControl IsNot Nothing AndAlso Not savedControl.IsDisposed AndAlso savedControl.CanFocus Then
                savedControl.Focus()
            End If
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "UserExperienceService.RestoreFocus")
        End Try
    End Sub

    Private Function GetFocusedControl(container As Control) As Control
        For Each child As Control In container.Controls
            If child.Focused Then Return child
            If child.HasChildren Then
                Dim subFocus As Control = GetFocusedControl(child)
                If subFocus IsNot Nothing Then Return subFocus
            End If
        Next
        Return Nothing
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        If Not _disposed Then
            _disposed = True
            Try
                _toastTimer.Stop()
                RemoveHandler _toastTimer.Tick, AddressOf OnToastTimerTick
                _toastTimer.Dispose()
                RemoveHandler ThemeService.Instance.ThemeChanged, AddressOf OnThemeChanged
                _sharedToolTip.Dispose()
            Catch
            End Try
        End If
    End Sub

    Private Class ToastInfo
        Public Property Panel As Panel
        Public Property Owner As Form
        Public Property CreatedTime As DateTime
        Public Property DurationMs As Integer
    End Class

End Class
