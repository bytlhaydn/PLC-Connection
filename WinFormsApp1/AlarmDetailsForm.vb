' Sprint 18.4: pure presentation - every control here is a read-only Label,
' so "No editing. No acknowledgement. No delete" holds structurally rather
' than by convention. Takes an already-built AlarmDetails (the caller has
' already resolved AlarmId -> AlarmHistoryEntry -> AlarmDetails via
' AlarmDetailsService, including the "Unknown Alarm" check), so this class
' never references AlarmHistoryService, AlarmDetailsService, TagRepository,
' or PLCConnectionManager itself - matching "AlarmDetailsForm is
' responsible only for presentation."
Public Class AlarmDetailsForm

    Private ReadOnly _details As AlarmDetails

    ' Only ever started for a still-Active alarm - recomputes and displays
    ' "Now - RaisedTime" once a second, but never writes the recomputed
    ' value back to _details.Duration or anywhere in Alarm History ("Do not
    ' modify Alarm History").
    Private WithEvents _durationTimer As New Timer With {.Interval = 1000}

    Public Sub New(details As AlarmDetails)

        InitializeComponent()

        _details = details

        PopulateFields()

    End Sub

    Private Sub AlarmDetailsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoggingService.Instance.LogInfo($"Alarm details opened ({_details.TagName}).", "AlarmDetailsForm")

        If _details.State = AlarmHistoryState.Active Then
            _durationTimer.Start()
        End If

    End Sub

    Private Sub AlarmDetailsForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed

        _durationTimer.Stop()
        _durationTimer.Dispose()

        LoggingService.Instance.LogInfo($"Alarm details closed ({_details.TagName}).", "AlarmDetailsForm")

    End Sub

    Private Sub PopulateFields()

        ' General
        lblAlarmNameValue.Text = _details.AlarmName
        lblMessageValue.Text = _details.Message
        lblSeverityValue.Text = LocalizationService.Instance.TranslateSeverity(_details.Severity)
        lblSeverityValue.ForeColor = SeverityColor(_details.Severity)
        lblStateValue.Text = LocalizationService.Instance.TranslateAlarmHistoryState(_details.State)
        lblStateValue.ForeColor = StateColor(_details.State)

        ' Tag
        lblPlcValue.Text = _details.PLCName
        lblTagNameValue.Text = _details.TagName
        lblAddressValue.Text = _details.Address
        lblDataTypeValue.Text = _details.DataType
        lblCurrentValueValue.Text = _details.CurrentValue

        ' Timing
        lblRaisedTimeValue.Text = _details.RaisedTime.ToString("yyyy-MM-dd HH:mm:ss")
        lblClearedTimeValue.Text = If(_details.ClearedTime.HasValue, _details.ClearedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), "--")
        UpdateDurationLabel()

    End Sub

    ' "If the alarm is still active, Duration updates dynamically using
    ' Current Time - Raised Time." For a Cleared alarm, the snapshot
    ' Duration already computed by AlarmHistoryService is shown instead and
    ' never recomputed.
    Private Sub UpdateDurationLabel()

        If _details.State = AlarmHistoryState.Active Then
            lblDurationValue.Text = (DateTime.Now - _details.RaisedTime).ToString("hh\:mm\:ss")
        Else
            lblDurationValue.Text = If(_details.Duration.HasValue, _details.Duration.Value.ToString("hh\:mm\:ss"), "--")
        End If

    End Sub

    Private Sub _durationTimer_Tick(sender As Object, e As EventArgs) Handles _durationTimer.Tick

        UpdateDurationLabel()

    End Sub

    Private Function SeverityColor(severity As AlarmSeverity) As Color

        Select Case severity
            Case AlarmSeverity.Warning
                Return Color.DarkOrange
            Case AlarmSeverity.Error
                Return Color.Firebrick
            Case Else
                Return Color.DimGray
        End Select

    End Function

    Private Function StateColor(state As AlarmHistoryState) As Color

        Select Case state
            Case AlarmHistoryState.Active
                Return Color.Firebrick
            Case AlarmHistoryState.Cleared
                Return Color.SeaGreen
            Case Else
                Return Color.DimGray
        End Select

    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Close()

    End Sub

End Class
