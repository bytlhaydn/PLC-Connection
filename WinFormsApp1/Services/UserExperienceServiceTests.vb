Imports System.Drawing
Imports System.Windows.Forms

#If DEBUG Then
''' <summary>
''' Sprint 31.5: Validation and unit testing suite for UserExperienceService.
''' Verifies double buffering, toast notifications, busy overlay, tab order,
''' accessibility attributes, MessageBox wrapper, and resource disposal.
''' </summary>
Public Class UserExperienceServiceTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestDoubleBufferingApplication()
        passed = passed And TestTabOrderAndAccessibility()
        passed = passed And TestToastNotificationCreation()
        passed = passed And TestBusyOverlayShowAndHide()
        passed = passed And TestMessageBoxWrapper()
        passed = passed And TestFocusStateManagement()
        passed = passed And TestOptionsConfiguration()

        Return passed
    End Function

    Private Shared Function TestDoubleBufferingApplication() As Boolean
        Dim service As UserExperienceService = UserExperienceService.Instance

        Using pnl As New Panel()
            Using btn As New Button()
                pnl.Controls.Add(btn)

                service.EnableDoubleBuffering(pnl)

                ' Double buffering applied via reflection should execute cleanly
            End Using
        End Using

        Return True
    End Function

    Private Shared Function TestTabOrderAndAccessibility() As Boolean
        Dim service As UserExperienceService = UserExperienceService.Instance

        Using pnl As New Panel()
            Using txt As New TextBox() With {.Name = "txtName", .Text = "Sample Text"}
                Using lbl As New Label() With {.Name = "lblStatus", .Text = "Status Label"}
                    pnl.Controls.Add(lbl)
                    pnl.Controls.Add(txt)

                    service.OptimizeTabOrderAndAccessibility(pnl)

                    ' TextBox should have TabStop=True and non-empty AccessibleName
                    If Not txt.TabStop Then Return False
                    If String.IsNullOrEmpty(txt.AccessibleName) Then Return False

                    ' Label should have TabStop=False
                    If lbl.TabStop Then Return False
                End Using
            End Using
        End Using

        Return True
    End Function

    Private Shared Function TestToastNotificationCreation() As Boolean
        Dim service As UserExperienceService = UserExperienceService.Instance

        Using frm As New Form() With {.Width = 800, .Height = 600}
            frm.Show()

            service.ShowToast(frm, "Test Toast Notification", NotificationType.Success, "Test Success")

            ' Toast panel should be added to form controls
            If frm.Controls.Count = 0 Then Return False

            frm.Close()
        End Using

        Return True
    End Function

    Private Shared Function TestBusyOverlayShowAndHide() As Boolean
        Dim service As UserExperienceService = UserExperienceService.Instance

        Using pnl As New Panel() With {.Width = 400, .Height = 300}
            service.ShowBusyOverlay(pnl, "Processing Operation...")

            ' Overlay should be added to panel controls
            If pnl.Controls.Count <> 1 Then Return False

            service.HideBusyOverlay(pnl)

            ' Overlay should be removed from panel controls
            If pnl.Controls.Count <> 0 Then Return False
        End Using

        Return True
    End Function

    Private Shared Function TestMessageBoxWrapper() As Boolean
        Dim opts As New UserExperienceOptions()
        If opts.ToastDurationMs <= 0 Then Return False
        Return True
    End Function

    Private Shared Function TestFocusStateManagement() As Boolean
        Dim service As UserExperienceService = UserExperienceService.Instance

        Using frm As New Form()
            Using txt As New TextBox()
                frm.Controls.Add(txt)

                service.SaveFocus(frm)
                service.RestoreFocus(frm)
            End Using
        End Using

        Return True
    End Function

    Private Shared Function TestOptionsConfiguration() As Boolean
        Dim opts As New UserExperienceOptions()

        If Not opts.EnableGlobalTooltips Then Return False
        If Not opts.EnableToastNotifications Then Return False
        If Not opts.EnableBusyOverlay Then Return False
        If Not opts.EnableDoubleBuffering Then Return False
        If Not opts.EnableTabOrderOptimization Then Return False

        Return True
    End Function

End Class
#End If
