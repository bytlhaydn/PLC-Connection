Imports System.Linq

' Shown at every application startup, and again whenever the sidebar's
' "Log Out" is used (see Form1.AuthenticateUser) - always offers both Sign
' In and Register, toggled in place via lnkToggleMode rather than two
' separate dialogs.
'
' Enterprise SCADA-style split layout (pnlBrand left 35% / pnlFormArea
' right 65%) - flat colors (no gradients), rounded-corner input fields
' with icons and a focus-color border, a full-width rounded primary
' button, and a one-time fade-in on open. No business logic lives in this
' file's presentation layer at all: SubmitLogin/SubmitRegister/
' SubmitPasswordChange below are byte-for-byte the same validation/
' UserRepository/PasswordHasher calls this dialog always made - only how
' the fields are built, colored, and positioned changed.
'
' Three modes share one fixed set of controls inside pnlFormArea,
' relabeled and repositioned by SwitchMode()/LayoutForCurrentMode():
'
'   - Register: Full Name, Email, Company Name, Username, Password,
'     Confirm Password. The very first account ever created (UserRepository
'     empty) becomes Admin; every account registered after that defaults
'     to Operator, the least-privileged role - an Admin promotes it later
'     from the Users Settings page if the account needs more access. No
'     hardcoded default admin/password ships with this app.
'   - Login: Username + Password, verified against UserRepository. If the
'     matched account has MustChangePassword set (every Admin-reset
'     account), successful verification switches into ChangePassword mode
'     instead of closing the dialog.
'   - ChangePassword: New Password + Confirm Password only.
'
' AuthenticatedUser is only ever set right before DialogResult = OK, so a
' caller only needs to check DialogResult, never Nothing-check separately.
Public Class LoginForm

    Private Enum LoginFormMode
        Login
        Register
        ChangePassword
    End Enum

    Private Enum FieldIconKind
        Person
        Email
        Building
        Lock
    End Enum

    ' Per-wrapper state (focused/password-visible) - stashed on the
    ' wrapper Panel's own Tag instead of a parallel Dictionary, so each
    ' wrapper's Paint/Click handler can read its own state with no lookup.
    Private Class FieldWrapperInfo
        Public Property Icon As FieldIconKind
        Public Property TargetTextBox As TextBox
        Public Property IsFocused As Boolean
        Public Property IsPasswordField As Boolean
        Public Property PasswordVisible As Boolean
    End Class

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property AuthenticatedUser As User

    Private ReadOnly _userRepository As UserRepository

    Private _mode As LoginFormMode

    ' Set once normal login succeeds for an account with MustChangePassword -
    ' from that point on SwitchMode(ChangePassword) drives the same fields
    ' toward "choose a new password" for this specific User.
    Private _userAwaitingPasswordChange As User

    ' -----------------------------------------------------------------
    ' Layout constants - an 8px spacing system throughout.
    ' -----------------------------------------------------------------
    Private Const DialogWidth As Integer = 1000

    ' Must be tall enough for pnlBrand's OWN fixed content, not just
    ' whichever mode's right-side field count happens to be driving
    ' LayoutForCurrentMode's dialogHeight calculation below - the brand
    ' panel's logo (ends y=220) + title/tagline (ends y=308) + 6 feature
    ' rows (ends y=528) + the Dock=Bottom footer (56px) need at least 584px
    ' of pnlBrand height before the footer's own top edge reaches the last
    ' feature row. Login mode (fewer fields than Register) used to compute
    ' a shorter dialogHeight than that, so switching to it (or opening
    ' straight into it, whenever a User already exists) squeezed the
    ' Version/© footer text up under the last feature row - readable in
    ' Register's taller layout, gone in Login's shorter one.
    Private Const MinDialogHeight As Integer = 600
    Private Const BrandPanelWidth As Integer = 350
    Private ReadOnly ContentWidth As Integer = 380
    Private ReadOnly FieldHeight As Integer = 46

    ' -----------------------------------------------------------------
    ' Palette - flat colors only, no gradients (per design spec).
    ' -----------------------------------------------------------------
    Private ReadOnly PrimaryColor As Color = Color.FromArgb(25, 118, 210)     ' #1976D2
    Private ReadOnly AccentColor As Color = Color.FromArgb(66, 165, 245)      ' #42A5F5
    Private ReadOnly ButtonColor As Color = Color.FromArgb(30, 136, 229)      ' #1E88E5
    Private ReadOnly BackgroundColor As Color = Color.FromArgb(244, 247, 250) ' #F4F7FA
    Private ReadOnly DarkPanelColor As Color = Color.FromArgb(22, 37, 54)     ' #162536
    Private ReadOnly TextColor As Color = Color.FromArgb(31, 41, 55)          ' #1F2937
    Private ReadOnly SecondaryTextColor As Color = Color.FromArgb(107, 114, 128) ' #6B7280
    Private ReadOnly BorderColor As Color = Color.FromArgb(209, 217, 226)
    Private ReadOnly ErrorColor As Color = Color.FromArgb(211, 47, 47)

    Private pnlBrand As Panel
    Private _brandParticles As ParticleBackground
    Private lblBrandTitle As Label
    Private lblBrandTagline As Label
    Private pnlBrandFeatures As Panel
    Private pnlFormArea As Panel
    Private _fadeTimer As Timer

    Private lblTitle As Label
    Private lblSubtitle As Label
    Private lblFullName As Label
    Private txtFullName As TextBox
    Private lblCompanyName As Label
    Private txtCompanyName As TextBox
    Private lblEmail As Label
    Private txtEmail As TextBox
    Private lblUsername As Label
    Private txtUsername As TextBox
    Private lblPassword As Label
    Private txtPassword As TextBox
    Private chkRememberMe As CheckBox
    Private lblConfirmPassword As Label
    Private txtConfirmPassword As TextBox
    Private lblError As Label
    Private btnPrimary As Button
    Private lnkToggleMode As LinkLabel
    Private lnkExit As Label

    ' The wrapper Panels are what LayoutForCurrentMode actually positions/
    ' shows-or-hides - each TextBox above sits inside its own wrapper at a
    ' fixed relative offset that never moves again after CreateInputWrapper
    ' builds it.
    Private pnlFullNameWrap As Panel
    Private pnlCompanyNameWrap As Panel
    Private pnlEmailWrap As Panel
    Private pnlUsernameWrap As Panel
    Private pnlPasswordWrap As Panel
    Private pnlConfirmPasswordWrap As Panel

    Public Sub New(userRepository As UserRepository)

        InitializeComponent()

        _userRepository = userRepository

        BuildUi()

        SwitchMode(If(_userRepository.Count() = 0, LoginFormMode.Register, LoginFormMode.Login))

        AddHandler MyBase.Shown, AddressOf LoginForm_Shown

    End Sub

    ' A single smooth fade-in (Opacity 0 -> 1 over ~200ms) the one time
    ' this dialog appears - "no flashy animations" elsewhere, this is the
    ' only motion besides hover states.
    Private Sub LoginForm_Shown(sender As Object, e As EventArgs)

        Opacity = 0.0R

        _fadeTimer = New Timer(components) With {.Interval = 15}

        AddHandler _fadeTimer.Tick, Sub()

                                         Dim next_ As Double = Opacity + 0.09

                                         If next_ >= 1.0R Then
                                             Opacity = 1.0R
                                             _fadeTimer.Stop()
                                         Else
                                             Opacity = next_
                                         End If

                                     End Sub

        _fadeTimer.Start()

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction - every control is created once here; SwitchMode/
    ' LayoutForCurrentMode only ever toggle Visible/Text/Location, never
    ' add or remove a control.
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        BuildBrandPanel()
        BuildFormPanel()

        ' pnlFormArea must be added first - Dock = Fill only ever claims
        ' whatever pnlBrand's Dock = Left hasn't already taken, regardless
        ' of add order for THIS pair (Fill always resolves last), but
        ' keeping Fill first here matches this app's own established
        ' "Fill-docked control added first" convention throughout Form1.
        Controls.Add(pnlFormArea)
        Controls.Add(pnlBrand)

    End Sub

    ' -----------------------------------------------------------------
    ' Left brand panel (35%) - flat dark industrial background, logo,
    ' title, tagline, six feature bullets, version/copyright footer.
    ' Never touched again by SwitchMode - identical across all three modes.
    ' -----------------------------------------------------------------
    Private Sub BuildBrandPanel()

        pnlBrand = New DoubleBufferedPanel() With {
            .Dock = DockStyle.Left,
            .Width = BrandPanelWidth,
            .BackColor = DarkPanelColor
        }

        ' Same dark-navy gradient + drifting-particle treatment as Form1's
        ' own sidebar (Sub New there) - the two are visually the same
        ' "dark chrome" surface in this app, so they share the exact same
        ' two gradient colors rather than each inventing their own.
        GradientBackground.Apply(pnlBrand, Color.FromArgb(15, 23, 42), Color.FromArgb(51, 65, 100), Drawing2D.LinearGradientMode.Vertical)

        _brandParticles = New ParticleBackground()
        _brandParticles.Start(pnlBrand, particleCount:=18)

        ' Logo - ~40% larger than this dialog's previous size, matching
        ' the source image's own ~1.51:1 aspect ratio so Zoom never
        ' letterboxes or crops it. A soft multi-layer shadow (three
        ' descending-opacity offsets) gives it "breathing room" instead of
        ' sitting flush against the dark panel.
        Dim logoSize As New Size(272, 180)
        Dim logoX As Integer = (BrandPanelWidth - logoSize.Width) \ 2
        Dim logoPanel As New DoubleBufferedPanel() With {
            .Location = New Point(logoX, 40),
            .Size = logoSize,
            .BackColor = Color.Transparent
        }
        AddHandler logoPanel.Paint, AddressOf LogoPanel_Paint

        Dim badgePicture As New PictureBox() With {
            .Location = New Point(8, 8),
            .Size = New Size(logoSize.Width - 16, logoSize.Height - 16),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent,
            .Image = If(AppLogoProvider.TryLoad(), CreateFallbackBadge(96))
        }
        logoPanel.Controls.Add(badgePicture)

        lblBrandTitle = New Label() With {
            .AutoSize = False,
            .UseMnemonic = False,
            .BackColor = Color.Transparent,
            .Location = New Point(20, 236),
            .Size = New Size(BrandPanelWidth - 40, 40),
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .TextAlign = ContentAlignment.TopCenter
        }

        ' UseMnemonic = False everywhere in this Form matters for real
        ' content, not just style - "PLC Diagnostic & Monitoring Platform"
        ' silently ate its own "&" and rendered without it otherwise:
        ' Label/LinkLabel treat a lone "&" as a keyboard-accelerator prefix
        ' by default and never paint it. None of these Labels have an
        ' associated control for a mnemonic to focus anyway.
        lblBrandTagline = New Label() With {
            .AutoSize = False,
            .UseMnemonic = False,
            .BackColor = Color.Transparent,
            .Location = New Point(30, 284),
            .Size = New Size(BrandPanelWidth - 60, 24),
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = Color.FromArgb(148, 163, 184),
            .TextAlign = ContentAlignment.TopCenter
        }

        pnlBrandFeatures = New Panel() With {
            .Location = New Point(45, 336),
            .Size = New Size(BrandPanelWidth - 90, 6 * 32),
            .BackColor = Color.Transparent
        }

        Dim checkBadge As Bitmap = CreateCheckBadge(18)
        Dim featureKeys As String() = {
            StringKeys.LoginBrandFeature1, StringKeys.LoginBrandFeature2, StringKeys.LoginBrandFeature3,
            StringKeys.LoginBrandFeature4, StringKeys.LoginBrandFeature5, StringKeys.LoginBrandFeature6
        }
        Dim featureY As Integer = 0

        For Each key As String In featureKeys

            Dim pic As New PictureBox() With {.Image = checkBadge, .Location = New Point(0, featureY + 2), .Size = New Size(18, 18), .SizeMode = PictureBoxSizeMode.CenterImage, .BackColor = Color.Transparent}
            Dim lbl As New Label() With {.Tag = key, .UseMnemonic = False, .BackColor = Color.Transparent, .Location = New Point(28, featureY), .Size = New Size(BrandPanelWidth - 90 - 28, 22), .Font = New Font("Segoe UI", 9.5F), .ForeColor = Color.FromArgb(203, 213, 225)}

            pnlBrandFeatures.Controls.Add(pic)
            pnlBrandFeatures.Controls.Add(lbl)

            featureY += 32

        Next

        Dim pnlFooter As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 56,
            .BackColor = Color.Transparent
        }

        Dim lblVersion As New Label() With {
            .Tag = StringKeys.LoginVersionText,
            .UseMnemonic = False,
            .AutoSize = False,
            .BackColor = Color.Transparent,
            .Location = New Point(0, 6),
            .Size = New Size(BrandPanelWidth, 18),
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = Color.FromArgb(196, 206, 220),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim lblCopyright As New Label() With {
            .Tag = StringKeys.LoginCopyrightText,
            .UseMnemonic = False,
            .AutoSize = False,
            .BackColor = Color.Transparent,
            .Location = New Point(0, 26),
            .Size = New Size(BrandPanelWidth, 18),
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = Color.FromArgb(196, 206, 220),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        pnlFooter.Controls.AddRange({lblVersion, lblCopyright})

        pnlBrand.Controls.AddRange({logoPanel, lblBrandTitle, lblBrandTagline, pnlBrandFeatures, pnlFooter})

    End Sub

    ' Three descending-opacity offset copies of the same rounded rectangle
    ' behind the logo, cheapest possible approximation of a soft drop
    ' shadow without a compositing/blur API.
    Private Sub LogoPanel_Paint(sender As Object, e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim shadowRect As New Rectangle(4, 10, CType(sender, Panel).Width - 8, CType(sender, Panel).Height - 8)

        For i As Integer = 3 To 1 Step -1

            Dim offset As Integer = i * 3
            Dim alpha As Integer = 10 * i

            Using path = RoundedRect(New Rectangle(shadowRect.X + offset - 6, shadowRect.Y + offset - 6, shadowRect.Width, shadowRect.Height), 16)
            Using brush As New SolidBrush(Color.FromArgb(alpha, Color.Black))
                g.FillPath(brush, path)
            End Using
            End Using

        Next

    End Sub

    ' Only ever drawn if AppLogoProvider.TryLoad() returns Nothing (the
    ' branding file is missing/unreadable) - a flat accent circle with the
    ' app's own PlcDevice glyph centered on it, so this dialog never shows
    ' a blank badge.
    Private Function CreateFallbackBadge(diameter As Integer) As Bitmap

        Dim bmp As New Bitmap(diameter, diameter)

        Using g As Graphics = Graphics.FromImage(bmp)

            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Using brush As New SolidBrush(PrimaryColor)
                g.FillEllipse(brush, 0, 0, diameter, diameter)
            End Using

            Dim options As New IconOptions With {.Size = IconSize.Size32, .TintColor = Color.White}
            Dim glyph As Image = IconService.Instance.GetIcon(IconType.PlcDevice, options)

            Dim glyphX As Integer = (diameter - glyph.Width) \ 2
            Dim glyphY As Integer = (diameter - glyph.Height) \ 2

            g.DrawImage(glyph, glyphX, glyphY)

        End Using

        Return bmp

    End Function

    ' A small filled accent circle with a white checkmark - the "modern
    ' icon" for each of the six feature bullets. Created once and shared
    ' across all six PictureBoxes (never disposed individually), not
    ' redrawn per row.
    Private Function CreateCheckBadge(diameter As Integer) As Bitmap

        Dim bmp As New Bitmap(diameter, diameter)

        Using g As Graphics = Graphics.FromImage(bmp)

            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Using brush As New SolidBrush(AccentColor)
                g.FillEllipse(brush, 0, 0, diameter, diameter)
            End Using

            Using pen As New Pen(Color.White, 1.8F) With {.StartCap = Drawing2D.LineCap.Round, .EndCap = Drawing2D.LineCap.Round, .LineJoin = Drawing2D.LineJoin.Round}

                g.DrawLines(pen, {
                    New Point(CInt(diameter * 0.27F), CInt(diameter * 0.52F)),
                    New Point(CInt(diameter * 0.43F), CInt(diameter * 0.68F)),
                    New Point(CInt(diameter * 0.76F), CInt(diameter * 0.32F))
                })

            End Using

        End Using

        Return bmp

    End Function

    ' -----------------------------------------------------------------
    ' Right form panel (65%) - flat pale background with a barely-there
    ' blueprint grid, every field this dialog ever needs across all three
    ' modes (all created once), positioned/relabeled per mode by
    ' LayoutForCurrentMode()/ApplyModeText().
    ' -----------------------------------------------------------------
    Private Sub BuildFormPanel()

        pnlFormArea = New DoubleBufferedPanel() With {
            .Dock = DockStyle.Fill,
            .BackColor = BackgroundColor
        }
        AddHandler pnlFormArea.Paint, AddressOf PnlFormArea_Paint

        ' A real window-style "X" close button, not a text link - this
        ' Form's own ControlBox is False (see LoginForm.Designer.vb), so
        ' this is the only way to close the dialog without logging in;
        ' BackColor stays Transparent (showing the panel background behind
        ' it) until hovered, matching a native title-bar close button's
        ' own red-on-hover convention.
        lnkExit = New Label() With {
            .Text = "✕",
            .Size = New Size(32, 32),
            .UseMnemonic = False,
            .Font = New Font("Segoe UI", 12.0F),
            .ForeColor = SecondaryTextColor,
            .BackColor = Color.Transparent,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Cursor = Cursors.Hand
        }
        AddHandler lnkExit.Click, Sub() Application.Exit()
        AddHandler lnkExit.MouseEnter, Sub(s, ev)
                                            lnkExit.BackColor = ErrorColor
                                            lnkExit.ForeColor = Color.White
                                        End Sub
        AddHandler lnkExit.MouseLeave, Sub(s, ev)
                                            lnkExit.BackColor = Color.Transparent
                                            lnkExit.ForeColor = SecondaryTextColor
                                        End Sub

        lblTitle = New Label() With {.AutoSize = False, .UseMnemonic = False, .Size = New Size(ContentWidth, 44), .Font = New Font("Segoe UI", 22.0F, FontStyle.Bold), .ForeColor = TextColor}
        lblSubtitle = New Label() With {.AutoSize = False, .UseMnemonic = False, .Size = New Size(ContentWidth, 44), .ForeColor = SecondaryTextColor, .Font = New Font("Segoe UI", 10.0F)}

        lblFullName = BuildFieldLabel()
        txtFullName = BuildTextBox()
        pnlFullNameWrap = CreateInputWrapper(FieldIconKind.Person, txtFullName)

        lblCompanyName = BuildFieldLabel()
        txtCompanyName = BuildTextBox()
        pnlCompanyNameWrap = CreateInputWrapper(FieldIconKind.Building, txtCompanyName)

        lblEmail = BuildFieldLabel()
        txtEmail = BuildTextBox()
        pnlEmailWrap = CreateInputWrapper(FieldIconKind.Email, txtEmail)

        lblUsername = BuildFieldLabel()
        txtUsername = BuildTextBox()
        pnlUsernameWrap = CreateInputWrapper(FieldIconKind.Person, txtUsername)

        lblPassword = BuildFieldLabel()
        txtPassword = BuildTextBox()
        txtPassword.UseSystemPasswordChar = True
        pnlPasswordWrap = CreateInputWrapper(FieldIconKind.Lock, txtPassword, isPassword:=True)

        ' Login mode only (LayoutForCurrentMode gates its Visible) - "stay
        ' signed in," not a Register/ChangePassword concept.
        chkRememberMe = New CheckBox() With {
            .AutoSize = False,
            .UseMnemonic = False,
            .Size = New Size(ContentWidth, 24),
            .ForeColor = SecondaryTextColor,
            .Font = New Font("Segoe UI", 9.5F),
            .Cursor = Cursors.Hand
        }

        lblConfirmPassword = BuildFieldLabel()
        txtConfirmPassword = BuildTextBox()
        txtConfirmPassword.UseSystemPasswordChar = True
        pnlConfirmPasswordWrap = CreateInputWrapper(FieldIconKind.Lock, txtConfirmPassword, isPassword:=True)

        lnkToggleMode = New LinkLabel() With {.AutoSize = False, .UseMnemonic = False, .Size = New Size(ContentWidth, 22), .TextAlign = ContentAlignment.MiddleCenter, .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold), .LinkColor = PrimaryColor, .LinkBehavior = LinkBehavior.HoverUnderline}
        AddHandler lnkToggleMode.LinkClicked, AddressOf LnkToggleMode_LinkClicked

        lblError = New Label() With {.AutoSize = False, .UseMnemonic = False, .Size = New Size(ContentWidth, 20), .ForeColor = ErrorColor, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)}

        ' Full width, rounded (Region), Fluent hover/press via the native
        ' FlatAppearance color properties - no custom paint loop needed for
        ' that part.
        btnPrimary = New Button() With {
            .Size = New Size(ContentWidth, 48),
            .BackColor = ButtonColor,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btnPrimary.FlatAppearance.BorderSize = 0
        btnPrimary.FlatAppearance.MouseOverBackColor = Lighten(ButtonColor, 0.12F)
        btnPrimary.FlatAppearance.MouseDownBackColor = Darken(ButtonColor, 0.12F)
        btnPrimary.Region = New Region(RoundedRect(New Rectangle(0, 0, ContentWidth, 48), 10))
        AddHandler btnPrimary.Click, AddressOf BtnPrimary_Click

        pnlFormArea.Controls.AddRange({lnkExit, lblTitle, lblSubtitle,
                                        lblFullName, pnlFullNameWrap, lblEmail, pnlEmailWrap, lblCompanyName, pnlCompanyNameWrap,
                                        lblUsername, pnlUsernameWrap, lblPassword, pnlPasswordWrap, chkRememberMe,
                                        lblConfirmPassword, pnlConfirmPasswordWrap,
                                        lblError, btnPrimary, lnkToggleMode})

        AcceptButton = btnPrimary

    End Sub

    ' A very faint (< 5% opacity) static "blueprint" grid - the industrial
    ' texture the design calls for, drawn once per Paint (no Timer, no
    ' motion: only Opacity fade-in and hover states are ever animated in
    ' this dialog).
    Private Sub PnlFormArea_Paint(sender As Object, e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        Dim panel As Panel = CType(sender, Panel)

        Using pen As New Pen(Color.FromArgb(10, PrimaryColor), 1.0F)

            Dim gridStep As Integer = 24
            Dim x As Integer = 0

            While x < panel.Width
                g.DrawLine(pen, x, 0, x, panel.Height)
                x += gridStep
            End While

            Dim y As Integer = 0

            While y < panel.Height
                g.DrawLine(pen, 0, y, panel.Width, y)
                y += gridStep
            End While

        End Using

    End Sub

    Private Function BuildFieldLabel() As Label

        Return New Label() With {.AutoSize = False, .UseMnemonic = False, .Size = New Size(ContentWidth, 18), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = SecondaryTextColor}

    End Function

    Private Function BuildTextBox() As TextBox

        Return New TextBox() With {
            .Font = New Font("Segoe UI", 10.5F),
            .BorderStyle = BorderStyle.None,
            .BackColor = Color.White
        }

    End Function

    ' -----------------------------------------------------------------
    ' Rounded, icon-prefixed input wrapper - the actual TextBox (borderless,
    ' white) sits inside this Panel at a fixed offset that clears the icon;
    ' this Panel is the one LayoutForCurrentMode positions/shows-or-hides,
    ' never the TextBox directly. Hiding the wrapper implicitly hides its
    ' child TextBox (WinForms never renders a visible child of a hidden
    ' parent), and reading/writing the TextBox's own .Text is completely
    ' unaffected either way - Submit* methods below still only ever touch
    ' txtUsername.Text/txtPassword.Text/etc. directly, exactly as before.
    ' -----------------------------------------------------------------
    Private Function CreateInputWrapper(icon As FieldIconKind, targetTextBox As TextBox, Optional isPassword As Boolean = False) As Panel

        Dim info As New FieldWrapperInfo With {
            .Icon = icon,
            .TargetTextBox = targetTextBox,
            .IsPasswordField = isPassword,
            .PasswordVisible = False
        }

        Dim wrapper As New DoubleBufferedPanel() With {
            .Size = New Size(ContentWidth, FieldHeight),
            .Tag = info
        }
        AddHandler wrapper.Paint, AddressOf InputWrapper_Paint

        targetTextBox.Location = New Point(38, (FieldHeight - targetTextBox.PreferredHeight) \ 2)
        targetTextBox.Width = ContentWidth - 38 - If(isPassword, 34, 14)
        wrapper.Controls.Add(targetTextBox)

        AddHandler targetTextBox.Enter, Sub()
                                             info.IsFocused = True
                                             wrapper.Invalidate()
                                         End Sub
        AddHandler targetTextBox.Leave, Sub()
                                             info.IsFocused = False
                                             wrapper.Invalidate()
                                         End Sub

        If isPassword Then

            Dim toggle As New Label() With {
                .Size = New Size(24, 24),
                .Location = New Point(ContentWidth - 32, (FieldHeight - 24) \ 2),
                .BackColor = Color.Transparent,
                .Cursor = Cursors.Hand
            }
            AddHandler toggle.Paint, Sub(s, ev)
                                          ev.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                                          DrawEyeIcon(ev.Graphics, New Rectangle(3, 3, 18, 18), info.PasswordVisible, SecondaryTextColor)
                                      End Sub
            AddHandler toggle.Click, Sub()
                                          info.PasswordVisible = Not info.PasswordVisible
                                          targetTextBox.UseSystemPasswordChar = Not info.PasswordVisible
                                          toggle.Invalidate()
                                      End Sub

            wrapper.Controls.Add(toggle)

        End If

        Return wrapper

    End Function

    ' Rounded white card + a left-side field icon, border color/width
    ' switching between BorderColor (resting) and PrimaryColor (focused) -
    ' the "blue focused border" from the design spec. Reads its own state
    ' off the wrapper's own Tag (FieldWrapperInfo), set by the target
    ' TextBox's Enter/Leave handlers above.
    Private Sub InputWrapper_Paint(sender As Object, e As PaintEventArgs)

        Dim wrapper As Panel = CType(sender, Panel)
        Dim info As FieldWrapperInfo = CType(wrapper.Tag, FieldWrapperInfo)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim borderColor As Color = If(info.IsFocused, PrimaryColor, BorderColor)
        Dim borderWidth As Single = If(info.IsFocused, 2.0F, 1.0F)

        Using path = RoundedRect(New Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1), 8)

            Using bgBrush As New SolidBrush(Color.White)
                g.FillPath(bgBrush, path)
            End Using

            Using pen As New Pen(borderColor, borderWidth)
                g.DrawPath(pen, path)
            End Using

        End Using

        DrawFieldIcon(g, New Rectangle(12, (wrapper.Height - 18) \ 2, 18, 18), info.Icon, If(info.IsFocused, PrimaryColor, SecondaryTextColor))

    End Sub

    ' Minimal line-art icons drawn with plain GDI+ primitives - guaranteed
    ' to render correctly on any machine regardless of installed icon
    ' fonts, unlike a symbol-font glyph that risks showing as a "tofu" box
    ' if the expected codepoint isn't mapped the way assumed.
    Private Sub DrawFieldIcon(g As Graphics, r As Rectangle, kind As FieldIconKind, color As Color)

        Using pen As New Pen(color, 1.6F) With {.StartCap = Drawing2D.LineCap.Round, .EndCap = Drawing2D.LineCap.Round}

            Select Case kind

                Case FieldIconKind.Person

                    g.DrawEllipse(pen, r.X + r.Width \ 2 - 4, r.Y, 8, 8)
                    g.DrawArc(pen, r.X, r.Y + 8, r.Width, r.Height, 200, 140)

                Case FieldIconKind.Email

                    g.DrawRectangle(pen, r.X, r.Y + 2, r.Width - 1, r.Height - 5)
                    g.DrawLine(pen, r.X, r.Y + 2, r.X + r.Width \ 2, r.Y + r.Height \ 2)
                    g.DrawLine(pen, r.X + r.Width - 1, r.Y + 2, r.X + r.Width \ 2, r.Y + r.Height \ 2)

                Case FieldIconKind.Building

                    g.DrawRectangle(pen, r.X + 2, r.Y, r.Width - 5, r.Height - 1)
                    g.DrawLine(pen, r.X + 2, r.Y + r.Height \ 3, r.X + r.Width - 3, r.Y + r.Height \ 3)
                    g.DrawLine(pen, r.X + 2, r.Y + 2 * r.Height \ 3, r.X + r.Width - 3, r.Y + 2 * r.Height \ 3)
                    g.DrawLine(pen, r.X + r.Width \ 2, r.Y, r.X + r.Width \ 2, r.Y + r.Height - 1)

                Case FieldIconKind.Lock

                    g.DrawRectangle(pen, r.X, r.Y + r.Height \ 2 - 1, r.Width - 1, r.Height \ 2)
                    g.DrawArc(pen, r.X + 2, r.Y, r.Width - 5, r.Height \ 2 + 2, 180, 180)

            End Select

        End Using

    End Sub

    Private Sub DrawEyeIcon(g As Graphics, r As Rectangle, visible As Boolean, color As Color)

        Using pen As New Pen(color, 1.6F) With {.StartCap = Drawing2D.LineCap.Round, .EndCap = Drawing2D.LineCap.Round}

            g.DrawEllipse(pen, r.X, r.Y + r.Height \ 4, r.Width, r.Height \ 2)

            Using brush As New SolidBrush(color)
                g.FillEllipse(brush, r.X + r.Width \ 2 - 2, r.Y + r.Height \ 2 - 2, 4, 4)
            End Using

            If Not visible Then
                g.DrawLine(pen, r.X, r.Y + r.Height, r.X + r.Width, r.Y)
            End If

        End Using

    End Sub

    Private Function RoundedRect(bounds As Rectangle, radius As Integer) As Drawing2D.GraphicsPath

        Dim path As New Drawing2D.GraphicsPath()
        Dim d As Integer = radius * 2

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90)
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90)
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Return path

    End Function

    Private Function Lighten(color As Color, amount As Single) As Color

        Return Color.FromArgb(
            color.A,
            CInt(Math.Min(255, color.R + (255 - color.R) * amount)),
            CInt(Math.Min(255, color.G + (255 - color.G) * amount)),
            CInt(Math.Min(255, color.B + (255 - color.B) * amount)))

    End Function

    Private Function Darken(color As Color, amount As Single) As Color

        Return Color.FromArgb(
            color.A,
            CInt(color.R * (1 - amount)),
            CInt(color.G * (1 - amount)),
            CInt(color.B * (1 - amount)))

    End Function

    ' -----------------------------------------------------------------
    ' Mode switching
    ' -----------------------------------------------------------------

    Private Sub LnkToggleMode_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)

        SwitchMode(If(_mode = LoginFormMode.Register, LoginFormMode.Login, LoginFormMode.Register))

    End Sub

    Private Sub SwitchMode(mode As LoginFormMode)

        _mode = mode
        _userAwaitingPasswordChange = Nothing
        lblError.Text = ""

        txtFullName.Text = ""
        txtCompanyName.Text = ""
        txtEmail.Text = ""
        txtPassword.Text = ""
        txtConfirmPassword.Text = ""

        ApplyModeText()
        LayoutForCurrentMode()

    End Sub

    Private Sub ApplyModeText()

        Dim t = LocalizationService.Instance

        lblBrandTitle.Text = t.Translate(StringKeys.LoginWelcomeTitle)
        lblBrandTagline.Text = t.Translate(StringKeys.LoginBrandTagline)

        For Each child As Control In pnlBrandFeatures.Controls
            If TypeOf child Is Label AndAlso child.Tag IsNot Nothing Then
                DirectCast(child, Label).Text = t.Translate(CStr(child.Tag))
            End If
        Next

        For Each child As Control In pnlBrand.Controls
            If TypeOf child Is Panel Then
                For Each footerChild As Control In child.Controls
                    If TypeOf footerChild Is Label AndAlso footerChild.Tag IsNot Nothing Then
                        DirectCast(footerChild, Label).Text = t.Translate(CStr(footerChild.Tag))
                    End If
                Next
            End If
        Next

        lblFullName.Text = t.Translate(StringKeys.LoginLblFullName)
        lblCompanyName.Text = t.Translate(StringKeys.LoginLblCompanyName)
        lblEmail.Text = t.Translate(StringKeys.LoginLblEmail)
        lblUsername.Text = t.Translate(StringKeys.LoginLblUsername)

        Select Case _mode

            Case LoginFormMode.Register

                Text = t.Translate(StringKeys.LoginRegisterTitle)
                lblTitle.Text = t.Translate(StringKeys.LoginRegisterTitle)
                lblSubtitle.Text = t.Translate(StringKeys.LoginRegisterSubtitle)
                lblPassword.Text = t.Translate(StringKeys.LoginLblPassword)
                lblConfirmPassword.Text = t.Translate(StringKeys.LoginLblConfirmPassword)
                btnPrimary.Text = t.Translate(StringKeys.LoginBtnRegister)
                lnkToggleMode.Text = t.Translate(StringKeys.LoginLinkGoToLogin)

            Case LoginFormMode.Login

                Text = t.Translate(StringKeys.LoginTitle)
                lblTitle.Text = t.Translate(StringKeys.LoginTitle)
                lblSubtitle.Text = t.Translate(StringKeys.LoginSubtitle)
                lblPassword.Text = t.Translate(StringKeys.LoginLblPassword)
                chkRememberMe.Text = t.Translate(StringKeys.LoginChkRememberMe)
                btnPrimary.Text = t.Translate(StringKeys.LoginBtnLogin)
                lnkToggleMode.Text = t.Translate(StringKeys.LoginLinkGoToRegister)

            Case LoginFormMode.ChangePassword

                Text = t.Translate(StringKeys.LoginChangePasswordTitle)
                lblTitle.Text = t.Translate(StringKeys.LoginChangePasswordTitle)
                lblSubtitle.Text = t.Translate(StringKeys.LoginChangePasswordSubtitle)
                lblPassword.Text = t.Translate(StringKeys.LoginLblNewPassword)
                lblConfirmPassword.Text = t.Translate(StringKeys.LoginLblConfirmPassword)
                btnPrimary.Text = t.Translate(StringKeys.LoginBtnChangePassword)

        End Select

    End Sub

    ' Lays out only the fields relevant to the current mode as one
    ' sequential column (an 8px-multiple gap after each item), then
    ' resizes the dialog's height to fit and vertically centers that whole
    ' column within it - "Everything centered vertically," never a fixed
    ' top offset sized for whichever mode happens to have the most fields
    ' (Register).
    Private Sub LayoutForCurrentMode()

        Dim showRegisterFields As Boolean = (_mode = LoginFormMode.Register)
        Dim showUsername As Boolean = (_mode <> LoginFormMode.ChangePassword)
        Dim showConfirmPassword As Boolean = (_mode <> LoginFormMode.Login)
        Dim showToggleLink As Boolean = (_mode <> LoginFormMode.ChangePassword)
        Dim showRememberMe As Boolean = (_mode = LoginFormMode.Login)

        SetFieldVisible(lblFullName, pnlFullNameWrap, showRegisterFields)
        SetFieldVisible(lblEmail, pnlEmailWrap, showRegisterFields)
        SetFieldVisible(lblCompanyName, pnlCompanyNameWrap, showRegisterFields)
        SetFieldVisible(lblUsername, pnlUsernameWrap, showUsername)
        SetFieldVisible(lblConfirmPassword, pnlConfirmPasswordWrap, showConfirmPassword)
        lnkToggleMode.Visible = showToggleLink
        chkRememberMe.Visible = showRememberMe

        Dim items As New List(Of (Ctrl As Control, GapAfter As Integer)) From {
            (lblTitle, 8),
            (lblSubtitle, 28)
        }

        ' Field order matches what was asked for at registration: Full
        ' Name, Email, Company Name, then Username (still required - it's
        ' the Login identifier) and Password.
        If showRegisterFields Then
            items.Add((lblFullName, 4))
            items.Add((pnlFullNameWrap, 16))
            items.Add((lblEmail, 4))
            items.Add((pnlEmailWrap, 16))
            items.Add((lblCompanyName, 4))
            items.Add((pnlCompanyNameWrap, 16))
        End If

        If showUsername Then
            items.Add((lblUsername, 4))
            items.Add((pnlUsernameWrap, 16))
        End If

        items.Add((lblPassword, 4))
        items.Add((pnlPasswordWrap, 16))

        If showRememberMe Then
            items.Add((chkRememberMe, 16))
        End If

        If showConfirmPassword Then
            items.Add((lblConfirmPassword, 4))
            items.Add((pnlConfirmPasswordWrap, 16))
        End If

        items.Add((lblError, 12))
        items.Add((btnPrimary, 20))

        If showToggleLink Then
            items.Add((lnkToggleMode, 0))
        End If

        Dim contentHeight As Integer = items.Sum(Function(i) i.Ctrl.Height + i.GapAfter)
        Dim dialogHeight As Integer = Math.Max(contentHeight + 160, MinDialogHeight)

        ClientSize = New Size(DialogWidth, dialogHeight)

        Dim contentX As Integer = (pnlFormArea.Width - ContentWidth) \ 2
        Dim y As Integer = Math.Max(40, (dialogHeight - contentHeight) \ 2)

        lnkExit.Location = New Point(pnlFormArea.Width - lnkExit.Width - 16, 16)

        For Each item In items
            item.Ctrl.Location = New Point(contentX, y)
            y += item.Ctrl.Height + item.GapAfter
        Next

        If _mode = LoginFormMode.Register Then
            txtFullName.Focus()
        ElseIf showUsername Then
            txtUsername.Focus()
        Else
            txtPassword.Focus()
        End If

    End Sub

    Private Sub SetFieldVisible(lbl As Label, wrap As Panel, visible As Boolean)

        lbl.Visible = visible
        wrap.Visible = visible

    End Sub

    ' -----------------------------------------------------------------
    ' Submit handling - unchanged business logic (validation rules,
    ' UserRepository/PasswordHasher calls, role assignment) from before
    ' this redesign; only the presentation layer above changed.
    ' -----------------------------------------------------------------

    Private Sub BtnPrimary_Click(sender As Object, e As EventArgs)

        Select Case _mode
            Case LoginFormMode.Login : SubmitLogin()
            Case LoginFormMode.Register : SubmitRegister()
            Case LoginFormMode.ChangePassword : SubmitPasswordChange()
        End Select

    End Sub

    Private Sub SubmitLogin()

        Dim t = LocalizationService.Instance
        Dim username As String = txtUsername.Text.Trim()

        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrEmpty(txtPassword.Text) Then
            lblError.Text = t.Translate(StringKeys.LoginErrCredentialsRequired)
            Return
        End If

        Dim user As User = _userRepository.FindByUsername(username)

        ' Deliberately the same error text whether the username doesn't
        ' exist, the account is disabled, or the password is wrong - never
        ' reveals which one, so this dialog can't be used to enumerate
        ' valid usernames.
        If user Is Nothing OrElse Not user.IsActive OrElse
           Not PasswordHasher.Verify(txtPassword.Text, user.PasswordHash, user.PasswordSalt) Then

            lblError.Text = t.Translate(StringKeys.LoginErrInvalidCredentials)
            txtPassword.Text = ""
            txtPassword.Focus()
            Return

        End If

        If user.MustChangePassword Then

            _userAwaitingPasswordChange = user
            SwitchMode(LoginFormMode.ChangePassword)
            Return

        End If

        If chkRememberMe.Checked Then
            RememberedSessionService.Instance.Remember(user.Username)
        Else
            RememberedSessionService.Instance.Forget()
        End If

        AuthenticatedUser = user
        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub SubmitPasswordChange()

        Dim t = LocalizationService.Instance

        If String.IsNullOrEmpty(txtPassword.Text) OrElse txtPassword.Text.Length < 6 Then
            lblError.Text = t.Translate(StringKeys.LoginErrPasswordTooShort)
            Return
        End If

        If txtPassword.Text <> txtConfirmPassword.Text Then
            lblError.Text = t.Translate(StringKeys.LoginErrPasswordMismatch)
            Return
        End If

        Dim result = PasswordHasher.Hash(txtPassword.Text)

        _userAwaitingPasswordChange.PasswordHash = result.Hash
        _userAwaitingPasswordChange.PasswordSalt = result.Salt
        _userAwaitingPasswordChange.MustChangePassword = False

        _userRepository.Update(_userAwaitingPasswordChange)

        AuthenticatedUser = _userAwaitingPasswordChange
        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub SubmitRegister()

        Dim t = LocalizationService.Instance

        Dim fullName As String = txtFullName.Text.Trim()
        Dim companyName As String = txtCompanyName.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()

        If String.IsNullOrWhiteSpace(fullName) Then
            lblError.Text = t.Translate(StringKeys.LoginErrFullNameRequired)
            Return
        End If

        If String.IsNullOrWhiteSpace(companyName) Then
            lblError.Text = t.Translate(StringKeys.LoginErrCompanyNameRequired)
            Return
        End If

        ' Minimal shape check only, matching this app's "don't over-engineer
        ' validation" convention elsewhere - not a full RFC 5322 parser.
        If String.IsNullOrWhiteSpace(email) OrElse Not email.Contains("@"c) OrElse Not email.Contains("."c) Then
            lblError.Text = t.Translate(StringKeys.LoginErrEmailRequired)
            Return
        End If

        If String.IsNullOrWhiteSpace(username) Then
            lblError.Text = t.Translate(StringKeys.LoginErrUsernameRequired)
            Return
        End If

        If _userRepository.FindByUsername(username) IsNot Nothing Then
            lblError.Text = t.Translate(StringKeys.UsrMgrErrUsernameTaken)
            Return
        End If

        If String.IsNullOrEmpty(txtPassword.Text) OrElse txtPassword.Text.Length < 6 Then
            lblError.Text = t.Translate(StringKeys.LoginErrPasswordTooShort)
            Return
        End If

        If txtPassword.Text <> txtConfirmPassword.Text Then
            lblError.Text = t.Translate(StringKeys.LoginErrPasswordMismatch)
            Return
        End If

        ' The very first account ever created becomes Admin (someone has to
        ' be able to manage Users/Settings); every account registered after
        ' that starts as the least-privileged Operator role - an Admin
        ' promotes it later from the Users Settings page if it needs more
        ' access. Never decided by anything the registering user submits.
        Dim role As UserRole = If(_userRepository.Count() = 0, UserRole.Admin, UserRole.[Operator])

        Dim hashResult = PasswordHasher.Hash(txtPassword.Text)

        Dim newUser As New User With {
            .Username = username,
            .CompanyName = companyName,
            .Email = email,
            .PasswordHash = hashResult.Hash,
            .PasswordSalt = hashResult.Salt,
            .Role = role,
            .DisplayName = fullName,
            .IsActive = True,
            .MustChangePassword = False
        }

        _userRepository.Add(newUser)

        AuthenticatedUser = newUser
        DialogResult = DialogResult.OK
        Close()

    End Sub

    ' Plain Panel skips OptimizedDoubleBuffer (Protected, so it can't be
    ' enabled from outside the class) - every wrapper here repaints on
    ' focus change, and the logo/grid panels are large fills; without this
    ' those redraws tear/flicker visibly.
    Private Class DoubleBufferedPanel
        Inherits Panel

        Public Sub New()
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)
            UpdateStyles()
        End Sub

    End Class

End Class
