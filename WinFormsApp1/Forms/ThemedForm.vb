' Sprint 24.1A - Theme Coverage Alignment: the "common base form" mechanism
' that gives every dialog automatic initial theming without any per-dialog
' call site. Every Form in this app except Form1 inherits this instead of
' System.Windows.Forms.Form directly (a mechanical one-line Inherits change
' in each Designer.vb, not a new theming call written per file).
'
' Form1 is the deliberate exception: it is the class that BOOTSTRAPS the
' theme system itself (constructs ThemeSettingsService, calls
' ThemeService.Instance.Initialize(...)), all of which happens inside
' Form1_Load - AFTER a Form's handle is already created and BEFORE OnLoad,
' OnHandleCreated fires too early for Form1 specifically and would apply
' whatever theme happened to be cached (the hardcoded Light default)
' rather than the persisted one. Every other Form in the app is only ever
' constructed later, by user interaction with an already-fully-initialized
' Form1, so ThemeService.Instance already reflects the real persisted
' theme by the time OnHandleCreated fires for any of them.
'
' OnHandleCreated (not the constructor, not OnLoad) is deliberately the
' hook used: it fires once the real Win32 window handle exists, which is
' always AFTER the derived class's own constructor - including
' InitializeComponent() and any semantic/status color code a specific
' dialog sets afterward (e.g. AlarmDetailsForm's severity-color labels).
' That ordering is exactly what keeps ThemeService's classify-by-original-
' color caching correct: by the time this runs, "original" already means
' whatever color the dialog's own logic actually intends to show, so a
' semantic color set during construction is classified as Unstyled (never
' one of ThemeService's known structural colors) and is never touched.
'
' This does not replace ThemeService.ApplyTheme()'s existing
' Application.OpenForms broadcast, which still keeps every open window
' live-updated when the user changes the theme - this class only handles
' the moment a NEW window is first created, before it has ever been part
' of that broadcast.
Public Class ThemedForm
    Inherits Form

    Private _initialThemeApplied As Boolean = False

    Protected Overrides Sub OnHandleCreated(e As EventArgs)

        MyBase.OnHandleCreated(e)

        ' "Execute only once per newly created window" - OnHandleCreated
        ' can fire again later if this Form's handle is ever recreated
        ' (RecreateHandle, rare), which must not re-walk the whole tree a
        ' second time.
        If _initialThemeApplied Then
            Return
        End If

        _initialThemeApplied = True

        If DesignMode Then
            Return
        End If

        Try
            ThemeService.Instance.ApplyThemeToControl(Me)
        Catch ex As Exception
            ' Never let a theming failure prevent the window from opening.
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Every dialog Form gets the same title-bar/Alt-Tab icon Form1
        ' sets on itself (AppLogoProvider.TryLoadAppIcon) - a dialog with
        ' no explicit Icon falls back to WinForms' own default rather than
        ' inheriting the exe's embedded ApplicationIcon.
        Try
            Me.Icon = AppLogoProvider.TryLoadAppIcon()
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Sprint 24.2: same automatic-coverage reasoning as the theme call
        ' above, reusing this same base class per that sprint's explicit
        ' instruction to "reuse the same architecture established for
        ' ThemeService where appropriate" - a newly created window gets
        ' both cross-cutting concerns applied once, before it is ever
        ' shown, with zero per-dialog code required for either.
        Try
            LocalizationService.Instance.ApplyLanguageToControl(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Sprint 31.4: Responsive Layout initial application and dynamic event handlers
        Try
            ResponsiveLayoutService.Instance.ApplyLayoutToControl(Me)

            AddHandler Me.Resize, AddressOf OnFormResizedOrDpiChanged
            AddHandler Me.DpiChanged, AddressOf OnFormResizedOrDpiChanged
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Sprint 31.5: User Experience Improvements (Double Buffering, Tooltips, Tab Order, Focus, Shortcuts)
        Try
            UserExperienceService.Instance.ApplyUXEnhancements(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Sprint 32.3: UI Consistency normalization - same automatic-
        ' coverage reasoning as every cross-cutting service above.
        Try
            UIConsistencyService.Instance.ApplyConsistency(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

        ' Sprint 32.4: Accessibility - runs after UserExperienceService's
        ' own AccessibleName/AccessibleDescription/TabIndex pass above, so
        ' it only ever fills the gaps that pass leaves (AccessibleRole,
        ' StatusLedControl-specific naming).
        Try
            AccessibilityService.Instance.ApplyAccessibility(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm")
        End Try

    End Sub

    Private Sub OnFormResizedOrDpiChanged(sender As Object, e As EventArgs)
        Try
            ResponsiveLayoutService.Instance.ApplyLayoutToControl(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm.OnFormResizedOrDpiChanged")
        End Try

        Try
            UIConsistencyService.Instance.ApplyConsistency(Me)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "ThemedForm.OnFormResizedOrDpiChanged")
        End Try
    End Sub

End Class
