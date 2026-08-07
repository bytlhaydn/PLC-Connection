Imports System.Globalization
Imports System.Linq
Imports System.Resources

' Sprint 24.2: the single authority for application localization. No other
' class ever reads a resource or sets translated text directly -
' Form1/SettingsForm/dialogs only ever ask this service to translate a key
' or apply the current language to a control tree; LanguageSettingsService
' only ever calls ApplyLanguage() after a successful Save(). Deliberately
' mirrors ThemeService's architecture end to end (per this sprint's
' requirement to reuse it where appropriate):
'
' - Coverage: ApplyLanguage() re-walks every Form in Application.OpenForms,
'   exactly like ThemeService.ApplyTheme() - no manual registration list,
'   no Form ever "forgotten." UserControl pages are covered the same way
'   Theme pages are: Form1.LoadPage and SettingsForm.ShowCategory each
'   call ApplyLanguageToControl(page) right after showing it, and
'   Forms/ThemedForm.vb calls ApplyLanguageToControl(Me) for every newly
'   created window alongside its existing theme call.
' - Failure semantics: ApplyLanguage() has the exact same abort-the-whole-
'   attempt-and-revert-every-form structure as ThemeService.ApplyTheme(),
'   for the same reason - a single form left half-retranslated while every
'   other form already shows the new language IS "partially localized" at
'   the application level, so a failure anywhere reverts everything.
'
' Translation strategy ("every user-visible string must come from
' resources" without hand-editing every screen's Designer.vb to call
' Translate() directly): a control opts in by having its Tag set to a
' resource key (StringKeys.*) - ApplyToControl walks every control, and
' any control whose Tag is a String is retranslated by setting its .Text
' to Translate(CStr(control.Tag)). This is deliberately the same shape as
' ThemeService's role-classification walker, just keyed by an explicit Tag
' instead of an inferred color, because unlike a color there is no safe
' way to infer "this control's current English text is itself the
' resource key" (English display text often contains spaces/punctuation
' that cannot round-trip through a resx key or a strongly-typed member
' name). A control never opted in this way is left completely untouched -
' exactly like a Panel colored with a semantic/status color ThemeService
' never touches.
Public Class LocalizationService

    Public Shared ReadOnly Instance As New LocalizationService()

    Private Sub New()

        ' VB SDK-style projects do not mirror a .resx file's folder into
        ' its embedded manifest resource name the way C# projects do -
        ' Resources/Strings.resx still compiles to the flat manifest name
        ' "Plc_connection.Strings.resources" (confirmed via
        ' Assembly.GetManifestResourceNames() during Sprint 24.2
        ' validation), not "Plc_connection.Resources.Strings.resources".
        _resourceManager = New ResourceManager("Plc_connection.Strings", GetType(LocalizationService).Assembly)

    End Sub

    ' Raised after every successful ApplyLanguage() call, with the resolved
    ' (never AppLanguage.System) effective language.
    Public Event LanguageChanged(effectiveLanguage As AppLanguage)

    Private ReadOnly _resourceManager As ResourceManager

    Private _currentSettings As New LanguageSettings()
    Private _currentEffectiveLanguage As AppLanguage = AppLanguage.English

    Public ReadOnly Property CurrentEffectiveLanguage As AppLanguage
        Get
            Return _currentEffectiveLanguage
        End Get
    End Property

    ' Called once at startup (Form1_Load) with the persisted settings -
    ' caches the language without touching any control, since no window
    ' exists yet to translate. Each Form/page translates itself on
    ' construction/first show via ApplyLanguageToControl, reading this
    ' cached value - mirrors ThemeService.Initialize exactly.
    Public Sub Initialize(settings As LanguageSettings)

        _currentSettings = If(settings, New LanguageSettings())
        _currentEffectiveLanguage = ResolveEffectiveLanguage(_currentSettings)

    End Sub

    Public Function ResolveEffectiveLanguage(settings As LanguageSettings) As AppLanguage

        If settings.FollowSystemLanguage OrElse settings.SelectedLanguage = AppLanguage.System Then
            Return ResolveSystemLanguage()
        End If

        Return settings.SelectedLanguage

    End Function

    ' Reads the current Windows UI culture once, at the moment the language
    ' is (re)applied. Deliberately not tracked continuously while running
    ' ("no polling, no timer") - a live OS language change is picked up the
    ' next time the language is (re)applied (app restart, or reopening the
    ' Language settings page and saving), not the instant Windows changes.
    Private Function ResolveSystemLanguage() As AppLanguage

        Try

            If CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase) Then
                Return AppLanguage.Turkish
            End If

            Return AppLanguage.English

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LocalizationService")
            Return AppLanguage.English

        End Try

    End Function

    Private Shared Function ResolveCultureInfo(language As AppLanguage) As CultureInfo

        Select Case language

            Case AppLanguage.Turkish
                ' Must match Resources/Strings.tr.resx's culture suffix
                ' exactly ("tr", the neutral Turkish culture) - GetString/
                ' GetResourceSet(culture, ..., tryParents:=False) below
                ' only climbs from a MORE-specific culture (tr-TR) down to
                ' its parent (tr) when tryParents is True, so resolving to
                ' "tr-TR" here would make every lookup silently miss this
                ' satellite entirely.
                Return CultureInfo.GetCultureInfo("tr")

            Case Else
                ' English is this app's neutral/default resx (Strings.resx
                ' with no culture suffix) - InvariantCulture resolves to
                ' exactly that resource set, no "en" satellite needed.
                Return CultureInfo.InvariantCulture

        End Select

    End Function

    ' Translates one resource key using the CURRENT effective language.
    ' "Missing translation: fall back to English, log a warning, continue
    ' running" and "resource loading failure: keep current language, never
    ' crash" both hold here - nothing this method does can propagate an
    ' exception or return Nothing to a caller that just wants text to
    ' display.
    Public Function Translate(key As String) As String

        Return TranslateForLanguage(key, _currentEffectiveLanguage)

    End Function

    ' Sprint 24.2B: shared enum-display helpers. AlarmStatus and
    ' AlarmHistoryState are deliberately separate enum TYPES (see
    ' AlarmHistoryState's own remarks - Alarm History must stay a fully
    ' separate model from the live alarm engine) but share the same
    ' displayed English text ("Active"/"Cleared"), so both translate
    ' through the same two resource keys rather than duplicating them.
    Public Function TranslateSeverity(severity As AlarmSeverity) As String

        Select Case severity

            Case AlarmSeverity.Warning
                Return Translate(StringKeys.SeverityWarning)

            Case AlarmSeverity.Error
                Return Translate(StringKeys.SeverityError)

            Case Else
                Return Translate(StringKeys.SeverityInfo)

        End Select

    End Function

    Public Function TranslateAlarmStatus(status As AlarmStatus) As String

        Return If(status = AlarmStatus.Cleared, Translate(StringKeys.AlarmStateCleared), Translate(StringKeys.AlarmStateActive))

    End Function

    Public Function TranslateAlarmHistoryState(state As AlarmHistoryState) As String

        Return If(state = AlarmHistoryState.Cleared, Translate(StringKeys.AlarmStateCleared), Translate(StringKeys.AlarmStateActive))

    End Function

    Public Function TranslateAlarmEventType(eventType As AlarmEventType) As String

        Return If(eventType = AlarmEventType.Cleared, Translate(StringKeys.AlarmStateCleared), Translate(StringKeys.EventTypeRaised))

    End Function

    Public Function GetLanguageDisplayName(language As AppLanguage) As String

        Select Case language

            Case AppLanguage.Turkish
                Return Translate(StringKeys.NameTurkish)

            Case AppLanguage.System
                Return Translate(StringKeys.NameSystem)

            Case Else
                Return Translate(StringKeys.NameEnglish)

        End Select

    End Function

    ' The single authority for changing the application's language -
    ' LanguageSettingsService calls this after a successful Save(). See
    ' the class remarks for why this mirrors ThemeService.ApplyTheme's
    ' structure exactly, including the abort-and-revert-everything failure
    ' semantics.
    Public Function ApplyLanguage(settings As LanguageSettings) As Boolean

        Dim newEffectiveLanguage As AppLanguage = ResolveEffectiveLanguage(settings)
        Dim previousSettings As LanguageSettings = _currentSettings
        Dim previousEffectiveLanguage As AppLanguage = _currentEffectiveLanguage

        Try

            BroadcastToOpenForms(newEffectiveLanguage, isRevert:=False)

            _currentSettings = settings
            _currentEffectiveLanguage = newEffectiveLanguage

            RaiseEvent LanguageChanged(newEffectiveLanguage)

            Return True

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LocalizationService")

            BroadcastToOpenForms(previousEffectiveLanguage, isRevert:=True)

            _currentSettings = previousSettings
            _currentEffectiveLanguage = previousEffectiveLanguage

            Return False

        End Try

    End Function

    Private Sub BroadcastToOpenForms(language As AppLanguage, isRevert As Boolean)

        Dim openForms As Form() = Application.OpenForms.Cast(Of Form)().ToArray()

        For Each form As Form In openForms

            If form.IsDisposed Then Continue For

            If isRevert Then

                Try
                    ApplyToControl(form, language)
                Catch ex As Exception
                    LoggingService.Instance.LogException(ex, "LocalizationService")
                End Try

            Else

                ApplyToControl(form, language)

            End If

        Next

    End Sub

    ' Applies the CURRENT cached language to a single control tree on
    ' demand - used the moment a page/dialog is first shown, mirroring
    ' ThemeService.ApplyThemeToControl exactly.
    Public Sub ApplyLanguageToControl(root As Control)

        If root Is Nothing Then Return

        Try
            ApplyToControl(root, _currentEffectiveLanguage)
        Catch ex As Exception
            LoggingService.Instance.LogException(ex, "LocalizationService")
        End Try

    End Sub

    ' The generic recursive applier. Unlike ThemeService there is only one
    ' rule, applied uniformly to every control type (Control.Text is a
    ' member of the common Control base class, so Form/Label/Button/
    ' CheckBox/RadioButton/GroupBox/TabPage all work through the same
    ' branch): a control opts in by carrying a resource key in Tag.
    '
    ' Sprint 24.2A: DataGridView column headers are the one exception -
    ' DataGridViewColumn is not a Control (columns are never part of
    ' control.Controls), so they are structurally unreachable by the
    ' recursion below and need their own pass, mirroring how ThemeService
    ' already special-cases DataGridView for its own (different) reasons.
    ' Each column's Tag is read the same way a Control's is.
    '
    ' Sprint 24.2B: ComboBox.Items is the second exception - a plain list
    ' of display strings with no Tag of their own to carry a key. A
    ' ComboBox opts in the same way as everything else, just with an Array
    ' of keys instead of a single one (one key per item, positionally) -
    ' safe specifically because every combo this app translates is read
    ' back via SelectedIndex, never by comparing SelectedItem's string
    ' value, so re-populating Items in place and restoring SelectedIndex
    ' cannot desynchronize a combo from whatever code reacts to its
    ' selection. A combo whose selection IS parsed from the display text
    ' (e.g. WatchTableControl's operating-mode/refresh-interval combos)
    ' is deliberately never given this Tag shape, and so is left alone.
    Private Sub ApplyToControl(control As Control, language As AppLanguage)

        Dim key As String = TryCast(control.Tag, String)

        If key IsNot Nothing Then
            control.Text = TranslateForLanguage(key, language)
        End If

        If TypeOf control Is DataGridView Then

            Dim grid As DataGridView = CType(control, DataGridView)

            For Each column As DataGridViewColumn In grid.Columns

                Dim columnKey As String = TryCast(column.Tag, String)

                If columnKey IsNot Nothing Then
                    column.HeaderText = TranslateForLanguage(columnKey, language)
                End If

            Next

        ElseIf TypeOf control Is ComboBox Then

            Dim combo As ComboBox = CType(control, ComboBox)
            Dim itemKeys As String() = TryCast(combo.Tag, String())

            If itemKeys IsNot Nothing Then

                Dim previousIndex As Integer = combo.SelectedIndex

                combo.Items.Clear()

                For Each itemKey As String In itemKeys
                    combo.Items.Add(TranslateForLanguage(itemKey, language))
                Next

                combo.SelectedIndex = If(previousIndex >= 0 AndAlso previousIndex < combo.Items.Count, previousIndex, -1)

            End If

        End If

        For Each child As Control In control.Controls
            ApplyToControl(child, language)
        Next

    End Sub

    ' The single translation implementation, used both by the public
    ' Translate() (current language) and internally by the recursive
    ' walker (an explicit target language mid-transition, not yet
    ' committed to _currentEffectiveLanguage).
    '
    ' Deliberately does NOT use ResourceManager.GetString(key, culture)'s
    ' own built-in parent-culture fallback for the Turkish lookup - that
    ' API silently climbs from tr-TR up to the neutral (English) resource
    ' on its own, which would mean a key genuinely missing from
    ' Strings.tr.resx falls back to English correctly but WITHOUT ever
    ' logging the warning this sprint's spec requires. Instead,
    ' GetResourceSet(culture, True, False) (tryParents:=False) is asked
    ' for ONLY that exact culture's resource set, so a missing Turkish key
    ' reliably returns Nothing here and this method's own explicit
    ' fallback (with its warning) is what actually runs.
    Private Function TranslateForLanguage(key As String, language As AppLanguage) As String

        Try

            Dim culture As CultureInfo = ResolveCultureInfo(language)
            Dim value As String = GetStringForExactCulture(culture, key)

            If value Is Nothing Then

                If Not culture.Equals(CultureInfo.InvariantCulture) Then
                    LoggingService.Instance.LogWarning(
                        $"Missing translation for key '{key}' in culture '{culture.Name}' - falling back to English.", "LocalizationService")
                End If

                value = GetStringForExactCulture(CultureInfo.InvariantCulture, key)

            End If

            Return If(value, key)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "LocalizationService")
            Return key

        End Try

    End Function

    Private Function GetStringForExactCulture(culture As CultureInfo, key As String) As String

        If culture.Equals(CultureInfo.InvariantCulture) Then
            ' The neutral resx (Strings.resx, English) has no separate
            ' "exact culture" resource set of its own to isolate - this
            ' IS the base/fallback set, so the ordinary GetString already
            ' returns exactly (and only) what is embedded in the main
            ' assembly.
            Return _resourceManager.GetString(key, CultureInfo.InvariantCulture)
        End If

        Dim resourceSet As ResourceSet = _resourceManager.GetResourceSet(culture, createIfNotExists:=True, tryParents:=False)
        Return resourceSet?.GetString(key)

    End Function

End Class
