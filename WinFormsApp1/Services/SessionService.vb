' Holds the currently logged-in User for the lifetime of the process - same
' singleton shape as ThemeService.Instance/LoggingService.Instance, so any
' page or service can read/gate on CurrentUser.Role without threading a new
' dependency through every constructor. Set exactly once per session, right
' after LoginForm succeeds (see Form1_Load); never touched again until the
' next application launch (no logout flow exists yet).
Public Class SessionService

    Public Shared ReadOnly Instance As New SessionService()

    Private Sub New()
    End Sub

    Public Property CurrentUser As User

    Public ReadOnly Property CurrentUsername As String
        Get
            Return If(CurrentUser Is Nothing, Nothing, CurrentUser.Username)
        End Get
    End Property

    ' The single comparison every Write/Force/Tag-edit/Alarm-Rule-edit gate
    ' in the app performs - UserRole's own ordering (Operator < Engineer <
    ' Admin) makes ">=" the whole rule, no separate PermissionService needed.
    Public Function HasAtLeastRole(requiredRole As UserRole) As Boolean

        Return CurrentUser IsNot Nothing AndAlso CurrentUser.Role >= requiredRole

    End Function

    ' The one-line guard every Write/Force/Tag-edit/Alarm-Rule-edit Click
    ' handler starts with: "If Not SessionService.Instance.RequireRole(
    ' UserRole.Engineer, Me) Then Return". Shows the same Access Denied
    ' message everywhere instead of each call site building its own
    ' MessageBox, and returns whether the caller should proceed.
    Public Function RequireRole(requiredRole As UserRole, owner As IWin32Window) As Boolean

        If HasAtLeastRole(requiredRole) Then
            Return True
        End If

        Dim t = LocalizationService.Instance

        MessageBox.Show(owner,
            t.Translate(StringKeys.MsgAccessDeniedBody),
            t.Translate(StringKeys.MsgAccessDeniedTitle),
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning)

        Return False

    End Function

End Class
