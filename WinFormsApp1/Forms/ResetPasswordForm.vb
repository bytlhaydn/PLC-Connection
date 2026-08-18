' Small dedicated dialog for UserManagementControl's "Reset Password" action -
' kept separate from UserEditorForm since it applies to exactly one field
' (a fresh password), on an already-existing account, and always forces
' MustChangePassword the same way LoginForm's first-run flow does: the Admin
' picks a temporary password here, the account owner must replace it with
' their own on next login.
Public Class ResetPasswordForm

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property NewPassword As String

    Private lblUsername As Label
    Private lblPassword As Label
    Private txtPassword As TextBox
    Private lblConfirmPassword As Label
    Private txtConfirmPassword As TextBox
    Private lblValidation As Label
    Private btnSave As Button
    Private btnCancel As Button

    Public Sub New(username As String)

        InitializeComponent()

        BuildUi()
        ApplyLocalizedText()

        lblUsername.Text = String.Format(LocalizationService.Instance.Translate(StringKeys.UsrMgrResetPasswordForFormat), username)

    End Sub

    Private Sub BuildUi()

        Dim y As Integer = 16
        Const rowHeight As Integer = 34
        Const controlX As Integer = 16
        Const controlWidth As Integer = 320

        lblUsername = New Label() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 20), .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)}
        y += 28

        lblPassword = New Label() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 18)}
        y += 20
        txtPassword = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .UseSystemPasswordChar = True}
        y += rowHeight

        lblConfirmPassword = New Label() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 18)}
        y += 20
        txtConfirmPassword = New TextBox() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 23), .UseSystemPasswordChar = True}
        y += rowHeight

        lblValidation = New Label() With {.Location = New Point(controlX, y), .Size = New Size(controlWidth, 32), .ForeColor = Color.Firebrick}
        y += 36

        btnSave = New Button() With {
            .Location = New Point(controlX, y),
            .Size = New Size(150, 32),
            .BackColor = Color.FromArgb(37, 99, 235),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnSave.FlatAppearance.BorderSize = 0
        AddHandler btnSave.Click, AddressOf BtnSave_Click

        btnCancel = New Button() With {
            .Location = New Point(controlX + 166, y),
            .Size = New Size(154, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        ClientSize = New Size(360, y + 48)

        Controls.AddRange({lblUsername, lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword, lblValidation, btnSave, btnCancel})

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        Text = t.Translate(StringKeys.UsrMgrBtnResetPassword)
        lblPassword.Text = t.Translate(StringKeys.LoginLblNewPassword)
        lblConfirmPassword.Text = t.Translate(StringKeys.LoginLblConfirmPassword)
        btnSave.Text = t.Translate(StringKeys.UsrMgrBtnResetPassword)
        btnCancel.Text = t.Translate(StringKeys.BtnCancel)

    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)

        Dim t = LocalizationService.Instance

        If String.IsNullOrEmpty(txtPassword.Text) OrElse txtPassword.Text.Length < 6 Then
            lblValidation.Text = t.Translate(StringKeys.LoginErrPasswordTooShort)
            Return
        End If

        If txtPassword.Text <> txtConfirmPassword.Text Then
            lblValidation.Text = t.Translate(StringKeys.LoginErrPasswordMismatch)
            Return
        End If

        NewPassword = txtPassword.Text

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

End Class
