' Shared "soft gradient instead of a flat fill" background for any Panel -
' the visual-polish pass's answer to "renkli canlı dinamik arka plan"
' (colorful, lively, dynamic background): every page's canvas/header was a
' single flat Color.FromArgb(214,230,250) before this, which read as plain/
' corporate. A gradient always repaints against the panel's CURRENT
' ClientRectangle (never a size captured once at construction), so it stays
' correct across resizes, DPI changes, and - for an AutoScroll panel like
' pnlContent - stays anchored to the visible viewport rather than scrolling
' with the content, which is the expected "fixed backdrop" look.
Public Module GradientBackground

    ' Control, not Panel - applies equally to a page's own header/content
    ' Panels and to the page's own root UserControl (Me), which is what
    ' most pages other than Dashboard/Diagnostics use directly as their
    ' single body surface instead of a separate pnlContent.
    Public Sub Apply(target As Control, startColor As Color, endColor As Color, Optional mode As Drawing2D.LinearGradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal)

        AddHandler target.Paint,
            Sub(sender As Object, e As PaintEventArgs)

                If target.ClientRectangle.Width <= 0 OrElse target.ClientRectangle.Height <= 0 Then
                    Return
                End If

                Using brush As New Drawing2D.LinearGradientBrush(target.ClientRectangle, startColor, endColor, mode)
                    e.Graphics.FillRectangle(brush, target.ClientRectangle)
                End Using

            End Sub

    End Sub

End Module
