' Add/Edit dialog for a single User - same two-mode shape AlarmRuleEditorForm
' already uses (Add mode is the constructor's default state; LoadUser(user)
' switches into Edit mode). Add mode collects an initial password (the new
' account's MustChangePassword is always set True, since the Admin creating
' it - not the account's own owner - is the one choosing that first
' password); Edit mode never touches PasswordHash/Salt/MustChangePassword at
' all - password changes only ever happen through the account owner's own
' LoginForm flow or UserManagementControl's separate "Reset Password" action.
Public Class UserEditorForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultUser As User

    Private ReadOnly _userRepository As UserRepository

    ' Nothing = Add mode. Set by LoadUser() to switch into Edit mode.
    Private _editingUser As User

    Private lblUsername As Label
    Private txtUsername As TextBox
    Private lblPassword As Label
    Private txtPassword As TextBox
    Private lblConfirmPassword As Label
    Private txtConfirmPassword As TextBox
    Private lblDisplayName As Label
    Private txtDisplayName As TextBox
    Private lblRole As Label
    Private cmbRole As ComboBox
    Private chkActive As CheckBox
    Private lblValidation As Label
    Private btnSave As Button
    Private btnCancel As Button

    Public Sub New(userRepository As UserRepository)

        InitializeComponent()

        _userRepository = userRepository

        BuildUi()
        ApplyLocalizedText()

    End Sub

    Public Sub LoadUser(user As User)

        _editingUser = user
        Text = LocalizationService.Instance.Translate(StringKeys.UsrMgrEditTitle)

        txtUsername.Text = user.Username
        txtUsername.Enabled = False
        lblPassword.Visible = False
        txtPassword.Visible = False
        lblConfirmPassword.Visible = False
        txtConfirmPassword.Visible = False
        txtDisplayName.Text = user.DisplayName
        cmbRole.SelectedItem = user.Role
        chkActive.Visible = True
        chkActive.Checked = user.IsActive

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        Dim y As Integer = 16
        Const rowHeight As Integer = 34
        Const labelWidth As Integer = 110
        Const controlX As Integer = 130
        Const controlWidth As Integer = 250

        lblUsername = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtUsername = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23)}
        y += rowHeight

        lblPassword = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtPassword = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .UseSystemPasswordChar = True}
        y += rowHeight

        lblConfirmPassword = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtConfirmPassword = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .UseSystemPasswordChar = True}
        y += rowHeight

        lblDisplayName = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        txtDisplayName = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23)}
        y += rowHeight

        lblRole = New Label() With {.Location = New Point(16, y + 3), .Size = New Size(labelWidth, 23)}
        cmbRole = New ComboBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbRole.Items.AddRange(New Object() {UserRole.[Operator], UserRole.Engineer, UserRole.Admin})
        cmbRole.SelectedItem = UserRole.[Operator]
        y += rowHeight

        chkActive = New CheckBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .Checked = True, .Visible = False}
        y += rowHeight + 8

        lblValidation = New Label() With {.Location = New Point(16, y), .Size = New Size(360, 36), .ForeColor = Color.Firebrick}
        y += 40

        btnSave = New Button() With {
            .Location = New Point(controlX, y),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(37, 99, 235),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnSave.FlatAppearance.BorderSize = 0
        AddHandler btnSave.Click, AddressOf BtnSave_Click

        btnCancel = New Button() With {
            .Location = New Point(controlX + 116, y),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        ClientSize = New Size(400, y + 48)

        Controls.AddRange({lblUsername, txtUsername, lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword,
                            lblDisplayName, txtDisplayName, lblRole, cmbRole, chkActive, lblValidation, btnSave, btnCancel})

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        Text = t.Translate(StringKeys.UsrMgrAddTitle)
        lblUsername.Text = t.Translate(StringKeys.LoginLblUsername)
        lblPassword.Text = t.Translate(StringKeys.LoginLblPassword)
        lblConfirmPassword.Text = t.Translate(StringKeys.LoginLblConfirmPassword)
        lblDisplayName.Text = t.Translate(StringKeys.UsrMgrLblDisplayName)
        lblRole.Text = t.Translate(StringKeys.UsrMgrLblRole)
        chkActive.Text = t.Translate(StringKeys.UsrMgrLblActive)
        btnSave.Text = t.Translate(StringKeys.AlmRuleBtnSave)
        btnCancel.Text = t.Translate(StringKeys.BtnCancel)

    End Sub

    ' -----------------------------------------------------------------
    ' Save / Cancel
    ' -----------------------------------------------------------------

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)

        Dim t = LocalizationService.Instance

        If _editingUser Is Nothing Then

            Dim username As String = txtUsername.Text.Trim()

            If String.IsNullOrWhiteSpace(username) Then
                lblValidation.Text = t.Translate(StringKeys.LoginErrUsernameRequired)
                Return
            End If

            If _userRepository.FindByUsername(username) IsNot Nothing Then
                lblValidation.Text = t.Translate(StringKeys.UsrMgrErrUsernameTaken)
                Return
            End If

            If String.IsNullOrEmpty(txtPassword.Text) OrElse txtPassword.Text.Length < 6 Then
                lblValidation.Text = t.Translate(StringKeys.LoginErrPasswordTooShort)
                Return
            End If

            If txtPassword.Text <> txtConfirmPassword.Text Then
                lblValidation.Text = t.Translate(StringKeys.LoginErrPasswordMismatch)
                Return
            End If

            Dim hashResult = PasswordHasher.Hash(txtPassword.Text)

            ResultUser = New User With {
                .Username = username,
                .PasswordHash = hashResult.Hash,
                .PasswordSalt = hashResult.Salt,
                .Role = CType(cmbRole.SelectedItem, UserRole),
                .DisplayName = If(String.IsNullOrWhiteSpace(txtDisplayName.Text), username, txtDisplayName.Text.Trim()),
                .IsActive = True,
                .MustChangePassword = True
            }

        Else

            _editingUser.DisplayName = If(String.IsNullOrWhiteSpace(txtDisplayName.Text), _editingUser.Username, txtDisplayName.Text.Trim())
            _editingUser.Role = CType(cmbRole.SelectedItem, UserRole)
            _editingUser.IsActive = chkActive.Checked

            ResultUser = _editingUser

        End If

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
