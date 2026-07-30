<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DiagnosticsControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        GroupConnection = New GroupBox()
        lblHealthStatus = New Label()
        lblHealthTitle = New Label()
        lblActiveAlarmCount = New Label()
        lblAlarmStatus = New Label()
        lblConnectionTimeValue = New Label()
        lblConnectionTimeTitle = New Label()
        lblPollingValue = New Label()
        lblPollingTitle = New Label()
        lblLastReadValue = New Label()
        lblLastReadTitle = New Label()
        lblPingValue = New Label()
        lblPingTitle = New Label()
        lblStatus = New Label()
        GroupConnection.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupConnection
        ' 
        GroupConnection.Controls.Add(lblHealthStatus)
        GroupConnection.Controls.Add(lblHealthTitle)
        GroupConnection.Controls.Add(lblActiveAlarmCount)
        GroupConnection.Controls.Add(lblAlarmStatus)
        GroupConnection.Controls.Add(lblConnectionTimeValue)
        GroupConnection.Controls.Add(lblConnectionTimeTitle)
        GroupConnection.Controls.Add(lblPollingValue)
        GroupConnection.Controls.Add(lblPollingTitle)
        GroupConnection.Controls.Add(lblLastReadValue)
        GroupConnection.Controls.Add(lblLastReadTitle)
        GroupConnection.Controls.Add(lblPingValue)
        GroupConnection.Controls.Add(lblPingTitle)
        GroupConnection.Controls.Add(lblStatus)
        GroupConnection.Location = New Point(449, 102)
        GroupConnection.Name = "GroupConnection"
        GroupConnection.Size = New Size(224, 317)
        GroupConnection.TabIndex = 11
        GroupConnection.TabStop = False
        GroupConnection.Text = "PLC Diagnostics"
        ' 
        ' lblHealthStatus
        ' 
        lblHealthStatus.AutoSize = True
        lblHealthStatus.ForeColor = Color.Green
        lblHealthStatus.Location = New Point(101, 137)
        lblHealthStatus.Name = "lblHealthStatus"
        lblHealthStatus.Size = New Size(51, 15)
        lblHealthStatus.TabIndex = 20
        lblHealthStatus.Text = " Healthy"
        ' 
        ' lblHealthTitle
        ' 
        lblHealthTitle.AutoSize = True
        lblHealthTitle.Location = New Point(6, 137)
        lblHealthTitle.Name = "lblHealthTitle"
        lblHealthTitle.Size = New Size(89, 15)
        lblHealthTitle.TabIndex = 20
        lblHealthTitle.Text = "System Health :"
        ' 
        ' lblActiveAlarmCount
        ' 
        lblActiveAlarmCount.AutoSize = True
        lblActiveAlarmCount.Font = New Font("Bernard MT Condensed", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblActiveAlarmCount.Location = New Point(6, 105)
        lblActiveAlarmCount.Name = "lblActiveAlarmCount"
        lblActiveAlarmCount.Size = New Size(78, 13)
        lblActiveAlarmCount.TabIndex = 26
        lblActiveAlarmCount.Text = "Active alarms : 0"
        ' 
        ' lblAlarmStatus
        ' 
        lblAlarmStatus.AutoSize = True
        lblAlarmStatus.Font = New Font("Bernard MT Condensed", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAlarmStatus.ForeColor = Color.Green
        lblAlarmStatus.Location = New Point(6, 67)
        lblAlarmStatus.Name = "lblAlarmStatus"
        lblAlarmStatus.Size = New Size(112, 15)
        lblAlarmStatus.TabIndex = 22
        lblAlarmStatus.Text = "Alarm Status : NORMAL"
        ' 
        ' lblConnectionTimeValue
        ' 
        lblConnectionTimeValue.AutoSize = True
        lblConnectionTimeValue.Location = New Point(117, 286)
        lblConnectionTimeValue.Name = "lblConnectionTimeValue"
        lblConnectionTimeValue.Size = New Size(49, 15)
        lblConnectionTimeValue.TabIndex = 24
        lblConnectionTimeValue.Text = "00:00:00"
        ' 
        ' lblConnectionTimeTitle
        ' 
        lblConnectionTimeTitle.AutoSize = True
        lblConnectionTimeTitle.Location = New Point(6, 286)
        lblConnectionTimeTitle.Name = "lblConnectionTimeTitle"
        lblConnectionTimeTitle.Size = New Size(105, 15)
        lblConnectionTimeTitle.TabIndex = 23
        lblConnectionTimeTitle.Text = "Connection Time :"
        ' 
        ' lblPollingValue
        ' 
        lblPollingValue.AutoSize = True
        lblPollingValue.Location = New Point(78, 245)
        lblPollingValue.Name = "lblPollingValue"
        lblPollingValue.Size = New Size(50, 15)
        lblPollingValue.TabIndex = 22
        lblPollingValue.Text = "1000 ms"
        ' 
        ' lblPollingTitle
        ' 
        lblPollingTitle.AutoSize = True
        lblPollingTitle.Location = New Point(6, 245)
        lblPollingTitle.Name = "lblPollingTitle"
        lblPollingTitle.Size = New Size(50, 15)
        lblPollingTitle.TabIndex = 21
        lblPollingTitle.Text = "Polling :"
        ' 
        ' lblLastReadValue
        ' 
        lblLastReadValue.AutoSize = True
        lblLastReadValue.Location = New Point(78, 206)
        lblLastReadValue.Name = "lblLastReadValue"
        lblLastReadValue.Size = New Size(17, 15)
        lblLastReadValue.TabIndex = 20
        lblLastReadValue.Text = "--"
        ' 
        ' lblLastReadTitle
        ' 
        lblLastReadTitle.AutoSize = True
        lblLastReadTitle.Location = New Point(6, 206)
        lblLastReadTitle.Name = "lblLastReadTitle"
        lblLastReadTitle.Size = New Size(63, 15)
        lblLastReadTitle.TabIndex = 19
        lblLastReadTitle.Text = "Last Read :"
        ' 
        ' lblPingValue
        ' 
        lblPingValue.AutoSize = True
        lblPingValue.Location = New Point(67, 168)
        lblPingValue.Name = "lblPingValue"
        lblPingValue.Size = New Size(17, 15)
        lblPingValue.TabIndex = 18
        lblPingValue.Text = "--"
        ' 
        ' lblPingTitle
        ' 
        lblPingTitle.AutoSize = True
        lblPingTitle.Location = New Point(6, 168)
        lblPingTitle.Name = "lblPingTitle"
        lblPingTitle.Size = New Size(37, 15)
        lblPingTitle.TabIndex = 17
        lblPingTitle.Text = "Ping :"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(6, 33)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(144, 15)
        lblStatus.TabIndex = 3
        lblStatus.Text = "PLC Status : Disconnected"
        ' 
        ' DiagnosticsControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(GroupConnection)
        Name = "DiagnosticsControl"
        Size = New Size(1611, 754)
        GroupConnection.ResumeLayout(False)
        GroupConnection.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupConnection As GroupBox
    Friend WithEvents lblHealthStatus As Label
    Friend WithEvents lblHealthTitle As Label
    Friend WithEvents lblActiveAlarmCount As Label
    Friend WithEvents lblAlarmStatus As Label
    Friend WithEvents lblConnectionTimeValue As Label
    Friend WithEvents lblConnectionTimeTitle As Label
    Friend WithEvents lblPollingValue As Label
    Friend WithEvents lblPollingTitle As Label
    Friend WithEvents lblLastReadValue As Label
    Friend WithEvents lblLastReadTitle As Label
    Friend WithEvents lblPingValue As Label
    Friend WithEvents lblPingTitle As Label
    Friend WithEvents lblStatus As Label

End Class
