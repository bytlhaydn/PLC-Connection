' Admin-only account management - its own top-level sidebar entry
' (Form1.btnUsers), hidden for non-Admins via UpdateUserProfileCard rather
' than left unconstructed (see Form1's userManagementPage). CRUD against
' UserRepository via UserEditorForm/ResetPasswordForm, mirroring
' AlarmRuleControl's own list+Add/Edit/Delete shape. A logged-in Admin can
' never delete or deactivate their own account here (UpdateSelectionDependentUi
' below) - the one guard against an Admin accidentally locking themselves,
' and everyone else, out of account management entirely.
Public Class UserManagementControl

    Private ReadOnly _userRepository As UserRepository

    Private pnlHeader As Panel
    Private lblPageTitle As Label
    Private lblPageDescription As Label
    Private pnlTop As Panel
    Private dgvUsers As DataGridView
    Private btnAddUser As Button
    Private btnEditUser As Button
    Private btnResetPassword As Button
    Private btnToggleActive As Button
    Private btnDeleteUser As Button

    Public Sub New(userRepository As UserRepository)

        InitializeComponent()

        GradientBackground.Apply(Me, Color.FromArgb(214, 230, 250), Color.FromArgb(242, 247, 255))

        _userRepository = userRepository

        BuildUi()

        GradientBackground.Apply(pnlHeader, Color.FromArgb(191, 216, 249), Color.FromArgb(226, 238, 253))

        ApplyLocalizedText()
        RefreshUserList()

        AddHandler Me.VisibleChanged, AddressOf UserManagementControl_VisibleChanged

    End Sub

    Private Sub UserManagementControl_VisibleChanged(sender As Object, e As EventArgs)

        If Visible Then
            RefreshUserList()
        End If

    End Sub

    ' -----------------------------------------------------------------
    ' UI construction
    ' -----------------------------------------------------------------

    Private Sub BuildUi()

        BackColor = Color.FromArgb(214, 230, 250)

        pnlHeader = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = Color.FromArgb(214, 230, 250)
        }

        lblPageTitle = New Label() With {
            .Location = New Point(20, 8),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.DimGray,
            .Tag = "UsrMgrPageTitle"
        }

        lblPageDescription = New Label() With {
            .Location = New Point(22, 42),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
            .ForeColor = Color.Gray,
            .Tag = "UsrMgrPageDescription"
        }

        pnlHeader.Controls.AddRange({lblPageDescription, lblPageTitle})

        pnlTop = New Panel() With {.Dock = DockStyle.Top, .Height = 48, .BackColor = Color.White}

        btnAddUser = New Button() With {
            .Location = New Point(16, 8),
            .Size = New Size(120, 32),
            .BackColor = AppColors.Primary,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Image = IconService.Instance.GetIcon(IconType.ActionAdd, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnAddUser.FlatAppearance.BorderSize = 0
        AddHandler btnAddUser.Click, AddressOf BtnAddUser_Click

        btnEditUser = New Button() With {
            .Location = New Point(144, 8),
            .Size = New Size(110, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionEdit, New IconOptions With {.Size = 16}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnEditUser.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnEditUser.Click, AddressOf BtnEditUser_Click

        btnResetPassword = New Button() With {
            .Location = New Point(262, 8),
            .Size = New Size(140, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False
        }
        btnResetPassword.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnResetPassword.Click, AddressOf BtnResetPassword_Click

        btnToggleActive = New Button() With {
            .Location = New Point(410, 8),
            .Size = New Size(140, 32),
            .BackColor = Color.FromArgb(241, 245, 249),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False
        }
        btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnToggleActive.Click, AddressOf BtnToggleActive_Click

        btnDeleteUser = New Button() With {
            .Location = New Point(558, 8),
            .Size = New Size(110, 32),
            .BackColor = AppColors.Danger,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Enabled = False,
            .Image = IconService.Instance.GetIcon(IconType.ActionDelete, New IconOptions With {.Size = 16, .TintColor = Color.White}),
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(10, 0, 0, 0)
        }
        btnDeleteUser.FlatAppearance.BorderSize = 0
        AddHandler btnDeleteUser.Click, AddressOf BtnDeleteUser_Click

        pnlTop.Controls.AddRange({btnAddUser, btnEditUser, btnResetPassword, btnToggleActive, btnDeleteUser})

        dgvUsers = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .GridColor = Color.FromArgb(232, 232, 232)
        }
        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 248)
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvUsers.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgvUsers.RowTemplate.Height = 32

        Dim colStatus As New DataGridViewImageColumn() With {.Name = "colUserStatus", .HeaderText = "", .ImageLayout = DataGridViewImageCellLayout.Zoom, .FillWeight = 6}
        dgvUsers.Columns.AddRange(
            colStatus,
            New DataGridViewTextBoxColumn() With {.Name = "colUsername", .FillWeight = 20},
            New DataGridViewTextBoxColumn() With {.Name = "colDisplayName", .FillWeight = 22},
            New DataGridViewTextBoxColumn() With {.Name = "colRole", .FillWeight = 14},
            New DataGridViewTextBoxColumn() With {.Name = "colCreatedAt", .FillWeight = 18})

        AddHandler dgvUsers.SelectionChanged, AddressOf DgvUsers_SelectionChanged
        AddHandler dgvUsers.CellDoubleClick, AddressOf DgvUsers_CellDoubleClick

        Controls.Add(dgvUsers)
        Controls.Add(pnlTop)
        Controls.Add(pnlHeader)

    End Sub

    Private Sub ApplyLocalizedText()

        Dim t = LocalizationService.Instance

        btnAddUser.Text = t.Translate(StringKeys.UsrMgrBtnAdd)
        btnEditUser.Text = t.Translate(StringKeys.UsrMgrBtnEdit)
        btnResetPassword.Text = t.Translate(StringKeys.UsrMgrBtnResetPassword)
        btnToggleActive.Text = t.Translate(StringKeys.UsrMgrBtnToggleActive)
        btnDeleteUser.Text = t.Translate(StringKeys.UsrMgrBtnDelete)

        dgvUsers.Columns("colUsername").HeaderText = t.Translate(StringKeys.LoginLblUsername)
        dgvUsers.Columns("colDisplayName").HeaderText = t.Translate(StringKeys.UsrMgrLblDisplayName)
        dgvUsers.Columns("colRole").HeaderText = t.Translate(StringKeys.UsrMgrLblRole)
        dgvUsers.Columns("colCreatedAt").HeaderText = t.Translate(StringKeys.UsrMgrColCreatedAt)

    End Sub

    ' -----------------------------------------------------------------
    ' List
    ' -----------------------------------------------------------------

    Private Sub RefreshUserList()

        Dim users = _userRepository.GetAll()

        dgvUsers.SuspendLayout()

        Try

            dgvUsers.Rows.Clear()

            For Each user As User In users

                Dim rowIndex As Integer = dgvUsers.Rows.Add()
                Dim row As DataGridViewRow = dgvUsers.Rows(rowIndex)

                row.Tag = user
                row.Cells("colUserStatus").Value = CreateStatusDot(If(user.IsActive, Color.SeaGreen, Color.Gainsboro))
                row.Cells("colUsername").Value = user.Username
                row.Cells("colDisplayName").Value = user.DisplayName
                row.Cells("colRole").Value = user.Role.ToString()
                row.Cells("colCreatedAt").Value = user.CreatedAt.ToString("yyyy-MM-dd HH:mm")

                If Not user.IsActive Then
                    row.DefaultCellStyle.ForeColor = Color.Gray
                End If

            Next

            GridEmptyState.ShowIfEmpty(dgvUsers, LocalizationService.Instance.Translate(StringKeys.UsrMgrNoUsers), messageColumnIndex:=1)

        Finally
            dgvUsers.ResumeLayout(True)
        End Try

        UpdateSelectionDependentUi()

    End Sub

    Private Function CreateStatusDot(color As Color) As Bitmap

        Dim bmp As New Bitmap(16, 16)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using brush As New SolidBrush(color)
                g.FillEllipse(brush, 2, 2, 12, 12)
            End Using
        End Using

        Return bmp

    End Function

    Private Function GetSelectedUser() As User

        Dim row As DataGridViewRow = dgvUsers.CurrentRow
        Return If(row IsNot Nothing, TryCast(row.Tag, User), Nothing)

    End Function

    Private Sub DgvUsers_SelectionChanged(sender As Object, e As EventArgs)

        UpdateSelectionDependentUi()

    End Sub

    Private Sub UpdateSelectionDependentUi()

        Dim t = LocalizationService.Instance
        Dim selected As User = GetSelectedUser()
        Dim hasSelection As Boolean = selected IsNot Nothing

        ' An Admin can never delete/deactivate the account they are
        ' currently signed in as - the one guard against locking every
        ' Admin out of this page at once.
        Dim isSelf As Boolean = hasSelection AndAlso SessionService.Instance.CurrentUser IsNot Nothing AndAlso
                                 selected.Id = SessionService.Instance.CurrentUser.Id

        btnEditUser.Enabled = hasSelection
        btnResetPassword.Enabled = hasSelection
        btnToggleActive.Enabled = hasSelection AndAlso Not isSelf
        btnDeleteUser.Enabled = hasSelection AndAlso Not isSelf

        btnToggleActive.Text =
            If(hasSelection AndAlso Not selected.IsActive,
               t.Translate(StringKeys.UsrMgrBtnActivate),
               t.Translate(StringKeys.UsrMgrBtnToggleActive))

    End Sub

    Private Sub DgvUsers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)

        If e.RowIndex < 0 Then Return

        OpenEditor(GetSelectedUser())

    End Sub

    ' -----------------------------------------------------------------
    ' Add / Edit / Reset Password / Delete / Toggle
    ' -----------------------------------------------------------------

    Private Sub BtnAddUser_Click(sender As Object, e As EventArgs)

        OpenEditor(Nothing)

    End Sub

    Private Sub BtnEditUser_Click(sender As Object, e As EventArgs)

        OpenEditor(GetSelectedUser())

    End Sub

    Private Sub OpenEditor(existingUser As User)

        Using editor As New UserEditorForm(_userRepository)

            If existingUser IsNot Nothing Then
                editor.LoadUser(existingUser)
            End If

            If editor.ShowDialog(Me) = DialogResult.OK AndAlso editor.ResultUser IsNot Nothing Then

                If existingUser IsNot Nothing Then
                    _userRepository.Update(editor.ResultUser)
                Else
                    _userRepository.Add(editor.ResultUser)
                End If

                RefreshUserList()

            End If

        End Using

    End Sub

    Private Sub BtnResetPassword_Click(sender As Object, e As EventArgs)

        Dim user As User = GetSelectedUser()
        If user Is Nothing Then Return

        Using dialog As New ResetPasswordForm(user.Username)

            If dialog.ShowDialog(Me) = DialogResult.OK AndAlso Not String.IsNullOrEmpty(dialog.NewPassword) Then

                Dim hashResult = PasswordHasher.Hash(dialog.NewPassword)

                user.PasswordHash = hashResult.Hash
                user.PasswordSalt = hashResult.Salt
                user.MustChangePassword = True

                _userRepository.Update(user)

            End If

        End Using

    End Sub

    Private Sub BtnToggleActive_Click(sender As Object, e As EventArgs)

        Dim user As User = GetSelectedUser()
        If user Is Nothing Then Return

        user.IsActive = Not user.IsActive
        _userRepository.Update(user)

        RefreshUserList()

    End Sub

    Private Sub BtnDeleteUser_Click(sender As Object, e As EventArgs)

        Dim user As User = GetSelectedUser()
        If user Is Nothing Then Return

        Dim t = LocalizationService.Instance

        Dim confirm = MessageBox.Show(
            String.Format(t.Translate(StringKeys.UsrMgrMsgConfirmDeleteFormat), user.Username),
            t.Translate(StringKeys.UsrMgrMsgConfirmDeleteTitle),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        _userRepository.Remove(user.Id)

        RefreshUserList()

    End Sub

End Class
