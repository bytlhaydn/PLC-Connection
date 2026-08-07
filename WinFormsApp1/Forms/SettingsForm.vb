' Sprint 23.1: the application's centralized Settings window - a separate,
' modal Form (not a page swapped into Form1's own pnlContent), distinct
' from the existing left-nav "Settings" button/SettingsControl (PLC
' connection config, untouched by this sprint). Opened via ShowDialog(),
' which also gives "only one Settings window may be open at a time" for
' free: Form1's own launcher button can't be re-clicked to spawn a second
' instance while the modal dialog already owns the message loop.
'
' Navigation is data-driven, not hardcoded per category: _categories holds
' one (Name, PageFactory) pair per category, and a single shared handler
' (NavLabel_Click) drives every nav entry via a closure over its own page -
' adding a seventh category later means adding one more AddCategory(...)
' call, never a new Sub or a new Case in a Select statement.
'
' Sprint 23.2: Apply/OK/Cancel act on whichever page is currently displayed
' through ISettingsPage - SettingsForm never knows Polling settings exist,
' only that _activePage might implement that interface. A page that
' doesn't (every Sprint 23.1 placeholder, plus General, which is display-
' only) is simply skipped.
Public Class SettingsForm

    Private ReadOnly _categories As New List(Of (Name As String, TranslationKey As String, Page As UserControl))
    Private ReadOnly _databaseManager As DatabaseManager
    Private ReadOnly _logFileService As LogFileService
    Private ReadOnly _pollingSettingsService As PollingSettingsService
    Private ReadOnly _communicationSettingsService As CommunicationSettingsService
    Private ReadOnly _loggingSettingsService As LoggingSettingsService
    Private ReadOnly _databaseSettingsService As DatabaseSettingsService
    Private ReadOnly _backupService As BackupService
    Private ReadOnly _themeSettingsService As ThemeSettingsService
    Private ReadOnly _languageSettingsService As LanguageSettingsService

    Private _activePage As UserControl

    Public Sub New(databaseManager As DatabaseManager,
                   logFileService As LogFileService,
                   pollingSettingsService As PollingSettingsService,
                   communicationSettingsService As CommunicationSettingsService,
                   loggingSettingsService As LoggingSettingsService,
                   databaseSettingsService As DatabaseSettingsService,
                   backupService As BackupService,
                   themeSettingsService As ThemeSettingsService,
                   languageSettingsService As LanguageSettingsService)

        InitializeComponent()

        _databaseManager = databaseManager
        _logFileService = logFileService
        _pollingSettingsService = pollingSettingsService
        _communicationSettingsService = communicationSettingsService
        _loggingSettingsService = loggingSettingsService
        _databaseSettingsService = databaseSettingsService
        _backupService = backupService
        _themeSettingsService = themeSettingsService
        _languageSettingsService = languageSettingsService

        ' Sprint 24.1A: this window's own chrome (nav/header/buttons) no
        ' longer needs a manual theming/language call here - SettingsForm
        ' inherits ThemedForm, which applies both automatically
        ' (OnHandleCreated) once its handle exists, always before it is
        ' ever shown to the user.
        btnOK.Tag = StringKeys.BtnOK
        btnCancel.Tag = StringKeys.BtnCancel
        btnApply.Tag = StringKeys.BtnApply

        BuildCategories()

        If _categories.Count > 0 Then
            ShowCategory(_categories(0))
        End If

    End Sub

    ' Builds every category's page up front (rather than lazily on first
    ' navigation) so a failure surfaces once, at window-open time, and is
    ' handled the same way regardless of which category the user happens to
    ' click first.
    Private Sub BuildCategories()

        AddCategory("General", StringKeys.CatGeneral, Function() New GeneralSettingsControl(_databaseManager, _logFileService))
        AddCategory("Polling", StringKeys.CatPolling, Function() New PollingSettingsControl(_pollingSettingsService))
        AddCategory("Communication", StringKeys.CatCommunication, Function() New CommunicationSettingsControl(_communicationSettingsService))
        AddCategory("Logging", StringKeys.CatLogging, Function() New LoggingSettingsControl(_loggingSettingsService))
        AddCategory("Database", StringKeys.CatDatabase, Function() New DatabaseSettingsControl(_databaseSettingsService))
        AddCategory("Backup", StringKeys.CatBackup, Function() New BackupSettingsControl(_backupService))
        AddCategory("Theme", StringKeys.CatTheme, Function() New ThemeSettingsControl(_themeSettingsService))
        AddCategory("Language", StringKeys.CatLanguage, Function() New LanguageSettingsControl(_languageSettingsService))
        AddCategory("About", StringKeys.CatAbout, Function() New AboutSettingsControl())

        ' Reverse-add for Dock = Top: the same "last-added ends up
        ' outermost/closest to the edge" convention already used
        ' throughout this app's nav panels (e.g. Form1.pnlMenu), so the
        ' categories still read top-to-bottom in the order AddCategory was
        ' called above.
        For i As Integer = _categories.Count - 1 To 0 Step -1

            Dim category = _categories(i)
            Dim navLabel As Label = BuildNavLabel(category.Name, category.TranslationKey)

            AddHandler navLabel.Click, Sub() ShowCategory(category)

            pnlSettingsNav.Controls.Add(navLabel)

        Next

    End Sub

    ' A page that throws during construction never takes down the whole
    ' Settings window - it is logged and replaced with a small inline
    ' placeholder control instead, so every other category still opens and
    ' works normally.
    Private Sub AddCategory(name As String, translationKey As String, pageFactory As Func(Of UserControl))

        Dim page As UserControl

        Try

            page = pageFactory()

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "SettingsForm")
            page = BuildFailedPagePlaceholder()

        End Try

        _categories.Add((name, translationKey, page))

    End Sub

    ' Sprint 24.2: translationKey becomes this label's Tag, so it is
    ' retranslated automatically like any other tagged control the moment
    ' a language change broadcasts to this open SettingsForm - nothing in
    ' this method itself needs to know or care about the active language.
    Private Shared Function BuildNavLabel(text As String, translationKey As String) As Label

        ' Same nav-button styling Form1.pnlMenu already uses (BackColor/
        ' Font/ForeColor/FlatStyle/Cursor/Padding) - "follow the same
        ' fonts, spacing, icons, and colors used elsewhere."
        Return New Label With {
            .Text = text,
            .Tag = translationKey,
            .Dock = DockStyle.Top,
            .BackColor = Color.DimGray,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10.0F),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Padding = New Padding(20, 15, 0, 0),
            .Size = New Size(200, 46)
        }

    End Function

    Private Shared Function BuildFailedPagePlaceholder() As UserControl

        Dim placeholder As New UserControl()

        placeholder.Controls.Add(New Label With {
            .Text = "This page could not be loaded.",
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 11.0F),
            .ForeColor = Color.Gray
        })

        Return placeholder

    End Function

    Private Sub ShowCategory(category As (Name As String, TranslationKey As String, Page As UserControl))

        _activePage = category.Page

        ' "Apply" only means something on a page with real settings -
        ' greyed out on General/placeholders rather than left clickable
        ' with nothing to do.
        btnApply.Enabled = TypeOf category.Page Is ISettingsPage

        If pnlSettingsContent.Controls.Contains(category.Page) Then
            Return
        End If

        pnlSettingsContent.SuspendLayout()

        pnlSettingsContent.Controls.Clear()
        category.Page.Dock = DockStyle.Fill
        pnlSettingsContent.Controls.Add(category.Page)

        pnlSettingsContent.ResumeLayout()

        ' Sprint 24.1: catches this page up to the current theme the moment
        ' it is first shown - it may have been built (AddCategory, above)
        ' before the most recent theme change, while detached from any
        ' visible window.
        ThemeService.Instance.ApplyThemeToControl(category.Page)

        ' Sprint 24.2: same reasoning, for language.
        LocalizationService.Instance.ApplyLanguageToControl(category.Page)

    End Sub

    ' Validates the active page (if it has settings at all), shows any
    ' errors, and applies+persists only if valid. Returns True when there
    ' was nothing to apply or the apply succeeded - False only when
    ' validation failed and the caller (OK) should not proceed to close.
    Private Function ApplyActivePage() As Boolean

        Dim page = TryCast(_activePage, ISettingsPage)

        If page Is Nothing Then
            Return True
        End If

        Dim errors As List(Of String) = page.ValidateChanges()

        If errors.Count > 0 Then

            MessageBox.Show(
                String.Join(Environment.NewLine, errors),
                LocalizationService.Instance.Translate(StringKeys.MsgInvalidSettingsTitle),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return False

        End If

        page.ApplyChanges()

        Return True

    End Function

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        ApplyActivePage()

    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        If Not ApplyActivePage() Then
            Return
        End If

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        Dim page = TryCast(_activePage, ISettingsPage)
        page?.DiscardChanges()

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
