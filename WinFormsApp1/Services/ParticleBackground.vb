' The literal "hareket eden parçacıklar" (moving particles) half of a
' "dynamic" background - GradientBackground.Apply only ever paints a
' static gradient, which reads as "dynamic" in name only. This adds a
' small set of faint dots that slowly drift upward and wrap back in at the
' bottom, repainted on a WinForms Timer tick.
'
' A real Class, not a singleton Module (an earlier version was a Module,
' shared by every caller through the same handful of Shared fields - fine
' for the one sidebar it originally targeted, but a second caller
' (LoginForm's brand panel) would have silently stolen the first caller's
' Timer/particle list via those same Shared fields the moment it called
' Start, corrupting or crashing both). Each New ParticleBackground() owns
' its own Timer and particle list, so any number of panels can each run
' their own independent animation at once.
Public Class ParticleBackground

    Private Class Particle
        Public X As Single
        Public Y As Single
        Public VX As Single
        Public VY As Single
        Public Radius As Single
    End Class

    Private ReadOnly _rng As New Random()
    Private ReadOnly _particles As New List(Of Particle)
    Private _timer As Timer
    Private _target As Control
    Private _particleColor As Color

    ''' <summary>
    ''' Starts the particle animation over target's already-painted
    ''' background (a gradient, typically) - always added as a Paint
    ''' handler AFTER whatever already draws that background, so this
    ''' draws on top of it (WinForms fires same-control Paint handlers in
    ''' subscription order).
    ''' </summary>
    Public Sub Start(target As Control, Optional particleCount As Integer = 24, Optional particleColor As Color? = Nothing)

        _target = target
        _particleColor = If(particleColor.HasValue, particleColor.Value, Color.FromArgb(30, 191, 219, 254))

        EnableDoubleBuffering(target)

        _particles.Clear()
        For i As Integer = 0 To particleCount - 1
            _particles.Add(NewParticle(randomizeY:=True))
        Next

        AddHandler target.Paint, AddressOf OnPaint

        _timer = New Timer() With {.Interval = 45}
        AddHandler _timer.Tick, Sub(s, e) Tick()
        _timer.Start()

        ' Stops the Timer once the target's handle goes away (dialog
        ' closed, or - for a page never disposed like Form1's own pnlMenu -
        ' the whole process exiting) so a Tick can never fire an
        ' Invalidate() against a Control that's already gone.
        AddHandler target.HandleDestroyed, Sub(s, e) _timer.Stop()

    End Sub

    Private Function NewParticle(randomizeY As Boolean) As Particle

        Dim width As Integer = Math.Max(1, _target.Width)
        Dim height As Integer = Math.Max(1, _target.Height)

        Return New Particle With {
            .X = CSng(_rng.NextDouble() * width),
            .Y = If(randomizeY, CSng(_rng.NextDouble() * height), height + 10),
            .VX = CSng((_rng.NextDouble() - 0.5) * 0.25),
            .VY = CSng(-0.18 - _rng.NextDouble() * 0.32),
            .Radius = CSng(1.5 + _rng.NextDouble() * 2.5)
        }

    End Function

    Private Sub Tick()

        If _target Is Nothing OrElse Not _target.IsHandleCreated OrElse _target.Width <= 0 OrElse _target.Height <= 0 Then
            Return
        End If

        For Each p As Particle In _particles

            p.X += p.VX
            p.Y += p.VY

            ' Drifted off the top (or sideways) - recycle it back in at the
            ' bottom instead of growing the list, so particleCount stays
            ' constant forever.
            If p.Y < -10 OrElse p.X < -10 OrElse p.X > _target.Width + 10 Then

                p.X = CSng(_rng.NextDouble() * _target.Width)
                p.Y = _target.Height + 10

            End If

        Next

        ' Invalidate(True) - not the parameterless overload - so every
        ' Color.Transparent child sitting on top (nav Labels, brand title/
        ' tagline) is forced to redraw its own transparent backdrop in the
        ' same pass. Invalidating only the parent left those children
        ' showing a stale, ghosted rectangle of whatever frame happened to
        ' be underneath them the last time THEY repainted, one tick behind
        ' the continuously-moving gradient/particles everywhere else -
        ' exactly the "boxed-in" look reported around the sidebar title and
        ' the login brand panel's title/tagline.
        _target.Invalidate(True)

    End Sub

    Private Sub OnPaint(sender As Object, e As PaintEventArgs)

        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Using brush As New SolidBrush(_particleColor)

            For Each p As Particle In _particles
                e.Graphics.FillEllipse(brush, p.X - p.Radius, p.Y - p.Radius, p.Radius * 2.0F, p.Radius * 2.0F)
            Next

        End Using

    End Sub

    ' Plain Panel/UserControl don't expose DoubleBuffered publicly - without
    ' it, a Timer-driven Invalidate() at ~22fps visibly flickers. Reflection
    ' is the standard, safe way to flip the Protected property from outside
    ' the Control's own class; harmless no-op (caught) for a target that's
    ' already double-buffered its own way (e.g. LoginForm's own
    ' DoubleBufferedPanel already sets this directly).
    Private Sub EnableDoubleBuffering(control As Control)

        Try

            Dim prop = control.GetType().GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
            prop?.SetValue(control, True, Nothing)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "ParticleBackground")

        End Try

    End Sub

End Class
