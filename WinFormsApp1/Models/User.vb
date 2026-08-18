''' <summary>
''' A local application account, gating PLC writes/force actions and Tag/Alarm
''' Rule editing behind UserRole (see UserRole.vb). Persisted via
''' UserRepository. PasswordHash/PasswordSalt are produced by PasswordHasher -
''' the plaintext password is never stored or logged anywhere.
''' </summary>
Public Class User

    Public Property Id As Guid = Guid.NewGuid()

    Public Property Username As String

    Public Property CompanyName As String

    Public Property Email As String

    Public Property PasswordHash As String

    Public Property PasswordSalt As String

    Public Property Role As UserRole = UserRole.Operator

    Public Property DisplayName As String

    Public Property CreatedAt As DateTime = DateTime.Now

    Public Property IsActive As Boolean = True

    ' Forces LoginForm into its password-change flow on next successful
    ' login - set True for the account created by the first-run setup flow,
    ' and by an Admin resetting another user's password.
    Public Property MustChangePassword As Boolean = False

End Class
