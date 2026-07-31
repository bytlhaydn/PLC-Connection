Imports System.Timers

Public Class PollingService

    Public Event PollRequested()
    Public Event Started()
    Public Event Stopped()

    Private ReadOnly pollTimer As New System.Windows.Forms.Timer()
    Private isPolling As Boolean = False
    Private isStopping As Boolean = False

    Public Sub New()

        pollTimer.Interval = 1000
        AddHandler pollTimer.Tick, AddressOf PollTimer_Tick

    End Sub

    '-------------------------------
    ' Polling Status
    '-------------------------------
    Public ReadOnly Property IsRunning As Boolean
        Get
            Return pollTimer.Enabled
        End Get
    End Property

    '-------------------------------
    ' Polling Interval
    '-------------------------------
    Public Property Interval As Integer
        Get
            Return pollTimer.Interval
        End Get
        Set(value As Integer)
            pollTimer.Interval = value
        End Set
    End Property

    '-------------------------------
    ' Start Polling
    '-------------------------------
    Public Sub Start()

        isStopping = False

        If pollTimer.Enabled Then Return

        pollTimer.Start()

        RaiseEvent Started()

    End Sub

    '-------------------------------
    ' Stop Polling
    '-------------------------------
    Public Sub [Stop]()

        isStopping = True

        If Not pollTimer.Enabled Then Return

        pollTimer.Stop()

        RaiseEvent Stopped()

    End Sub

    '-------------------------------
    ' Restart Polling
    '-------------------------------
    Public Sub Restart()

        Me.[Stop]()
        Start()

    End Sub

    '-------------------------------
    ' Request Immediate Poll
    '-------------------------------
    Public Sub RequestImmediatePoll()

        If isStopping Then
            Return
        End If

        If isPolling Then
            Return
        End If

        Try

            isPolling = True

            RaiseEvent PollRequested()

        Finally

            isPolling = False

        End Try

    End Sub

    '-------------------------------
    ' Timer Tick
    '-------------------------------
    Private Sub PollTimer_Tick(sender As Object, e As EventArgs)
        If isStopping Then
            Return
        End If

        If isPolling Then
            Return
        End If

        Try

            isPolling = True

            RaiseEvent PollRequested()

        Finally

            isPolling = False

        End Try

    End Sub

End Class

