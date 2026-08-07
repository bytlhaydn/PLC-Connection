<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmDetailsForm
    Inherits ThemedForm

    'Form overrides dispose to clean up the component list.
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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        grpGeneral = New GroupBox()
        lblAlarmNameCaption = New Label()
        lblAlarmNameValue = New Label()
        lblMessageCaption = New Label()
        lblMessageValue = New Label()
        lblSeverityCaption = New Label()
        lblSeverityValue = New Label()
        lblStateCaption = New Label()
        lblStateValue = New Label()
        grpTag = New GroupBox()
        lblPlcCaption = New Label()
        lblPlcValue = New Label()
        lblTagNameCaption = New Label()
        lblTagNameValue = New Label()
        lblAddressCaption = New Label()
        lblAddressValue = New Label()
        lblDataTypeCaption = New Label()
        lblDataTypeValue = New Label()
        lblCurrentValueCaption = New Label()
        lblCurrentValueValue = New Label()
        grpTiming = New GroupBox()
        lblRaisedTimeCaption = New Label()
        lblRaisedTimeValue = New Label()
        lblClearedTimeCaption = New Label()
        lblClearedTimeValue = New Label()
        lblDurationCaption = New Label()
        lblDurationValue = New Label()
        btnClose = New Button()
        grpGeneral.SuspendLayout()
        grpTag.SuspendLayout()
        grpTiming.SuspendLayout()
        SuspendLayout()
        '
        ' grpGeneral
        '
        grpGeneral.Controls.Add(lblAlarmNameCaption)
        grpGeneral.Controls.Add(lblAlarmNameValue)
        grpGeneral.Controls.Add(lblMessageCaption)
        grpGeneral.Controls.Add(lblMessageValue)
        grpGeneral.Controls.Add(lblSeverityCaption)
        grpGeneral.Controls.Add(lblSeverityValue)
        grpGeneral.Controls.Add(lblStateCaption)
        grpGeneral.Controls.Add(lblStateValue)
        grpGeneral.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpGeneral.Location = New Point(15, 15)
        grpGeneral.Name = "grpGeneral"
        grpGeneral.Size = New Size(530, 150)
        grpGeneral.TabIndex = 0
        grpGeneral.TabStop = False
        grpGeneral.Tag = "AlmDetGeneral"
        grpGeneral.Text = "General"
        '
        ' lblAlarmNameCaption
        '
        lblAlarmNameCaption.AutoSize = True
        lblAlarmNameCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAlarmNameCaption.ForeColor = Color.DimGray
        lblAlarmNameCaption.Location = New Point(20, 28)
        lblAlarmNameCaption.Name = "lblAlarmNameCaption"
        lblAlarmNameCaption.Size = New Size(85, 15)
        lblAlarmNameCaption.TabIndex = 0
        lblAlarmNameCaption.Tag = "AlmDetAlarmName"
        lblAlarmNameCaption.Text = "Alarm Name:"
        '
        ' lblAlarmNameValue
        '
        lblAlarmNameValue.AutoSize = True
        lblAlarmNameValue.Font = New Font("Segoe UI", 9.0F)
        lblAlarmNameValue.Location = New Point(150, 28)
        lblAlarmNameValue.Name = "lblAlarmNameValue"
        lblAlarmNameValue.Size = New Size(50, 15)
        lblAlarmNameValue.TabIndex = 1
        lblAlarmNameValue.Text = "--"
        '
        ' lblMessageCaption
        '
        lblMessageCaption.AutoSize = True
        lblMessageCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblMessageCaption.ForeColor = Color.DimGray
        lblMessageCaption.Location = New Point(20, 53)
        lblMessageCaption.Name = "lblMessageCaption"
        lblMessageCaption.Size = New Size(69, 15)
        lblMessageCaption.TabIndex = 2
        lblMessageCaption.Tag = "AlmDetMessage"
        lblMessageCaption.Text = "Message:"
        '
        ' lblMessageValue
        '
        lblMessageValue.AutoSize = False
        lblMessageValue.Font = New Font("Segoe UI", 9.0F)
        lblMessageValue.Location = New Point(150, 53)
        lblMessageValue.Name = "lblMessageValue"
        lblMessageValue.Size = New Size(360, 40)
        lblMessageValue.TabIndex = 3
        lblMessageValue.Text = "--"
        '
        ' lblSeverityCaption
        '
        lblSeverityCaption.AutoSize = True
        lblSeverityCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSeverityCaption.ForeColor = Color.DimGray
        lblSeverityCaption.Location = New Point(20, 98)
        lblSeverityCaption.Name = "lblSeverityCaption"
        lblSeverityCaption.Size = New Size(62, 15)
        lblSeverityCaption.TabIndex = 4
        lblSeverityCaption.Tag = "AlmDetSeverity"
        lblSeverityCaption.Text = "Severity:"
        '
        ' lblSeverityValue
        '
        lblSeverityValue.AutoSize = True
        lblSeverityValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSeverityValue.Location = New Point(150, 98)
        lblSeverityValue.Name = "lblSeverityValue"
        lblSeverityValue.Size = New Size(50, 15)
        lblSeverityValue.TabIndex = 5
        lblSeverityValue.Text = "--"
        '
        ' lblStateCaption
        '
        lblStateCaption.AutoSize = True
        lblStateCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStateCaption.ForeColor = Color.DimGray
        lblStateCaption.Location = New Point(300, 98)
        lblStateCaption.Name = "lblStateCaption"
        lblStateCaption.Size = New Size(42, 15)
        lblStateCaption.TabIndex = 6
        lblStateCaption.Tag = "AlmDetState"
        lblStateCaption.Text = "State:"
        '
        ' lblStateValue
        '
        lblStateValue.AutoSize = True
        lblStateValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStateValue.Location = New Point(360, 98)
        lblStateValue.Name = "lblStateValue"
        lblStateValue.Size = New Size(50, 15)
        lblStateValue.TabIndex = 7
        lblStateValue.Text = "--"
        '
        ' grpTag
        '
        grpTag.Controls.Add(lblPlcCaption)
        grpTag.Controls.Add(lblPlcValue)
        grpTag.Controls.Add(lblTagNameCaption)
        grpTag.Controls.Add(lblTagNameValue)
        grpTag.Controls.Add(lblAddressCaption)
        grpTag.Controls.Add(lblAddressValue)
        grpTag.Controls.Add(lblDataTypeCaption)
        grpTag.Controls.Add(lblDataTypeValue)
        grpTag.Controls.Add(lblCurrentValueCaption)
        grpTag.Controls.Add(lblCurrentValueValue)
        grpTag.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpTag.Location = New Point(15, 175)
        grpTag.Name = "grpTag"
        grpTag.Size = New Size(530, 175)
        grpTag.TabIndex = 1
        grpTag.TabStop = False
        grpTag.Tag = "AlmDetTagGroup"
        grpTag.Text = "Tag"
        '
        ' lblPlcCaption
        '
        lblPlcCaption.AutoSize = True
        lblPlcCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPlcCaption.ForeColor = Color.DimGray
        lblPlcCaption.Location = New Point(20, 28)
        lblPlcCaption.Name = "lblPlcCaption"
        lblPlcCaption.Size = New Size(32, 15)
        lblPlcCaption.TabIndex = 0
        lblPlcCaption.Tag = "AlmDetPlc"
        lblPlcCaption.Text = "PLC:"
        '
        ' lblPlcValue
        '
        lblPlcValue.AutoSize = True
        lblPlcValue.Font = New Font("Segoe UI", 9.0F)
        lblPlcValue.Location = New Point(150, 28)
        lblPlcValue.Name = "lblPlcValue"
        lblPlcValue.Size = New Size(50, 15)
        lblPlcValue.TabIndex = 1
        lblPlcValue.Text = "--"
        '
        ' lblTagNameCaption
        '
        lblTagNameCaption.AutoSize = True
        lblTagNameCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTagNameCaption.ForeColor = Color.DimGray
        lblTagNameCaption.Location = New Point(20, 53)
        lblTagNameCaption.Name = "lblTagNameCaption"
        lblTagNameCaption.Size = New Size(73, 15)
        lblTagNameCaption.TabIndex = 2
        lblTagNameCaption.Tag = "AlmDetTagName"
        lblTagNameCaption.Text = "Tag Name:"
        '
        ' lblTagNameValue
        '
        lblTagNameValue.AutoSize = True
        lblTagNameValue.Font = New Font("Segoe UI", 9.0F)
        lblTagNameValue.Location = New Point(150, 53)
        lblTagNameValue.Name = "lblTagNameValue"
        lblTagNameValue.Size = New Size(50, 15)
        lblTagNameValue.TabIndex = 3
        lblTagNameValue.Text = "--"
        '
        ' lblAddressCaption
        '
        lblAddressCaption.AutoSize = True
        lblAddressCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAddressCaption.ForeColor = Color.DimGray
        lblAddressCaption.Location = New Point(20, 78)
        lblAddressCaption.Name = "lblAddressCaption"
        lblAddressCaption.Size = New Size(60, 15)
        lblAddressCaption.TabIndex = 4
        lblAddressCaption.Tag = "AlmDetAddress"
        lblAddressCaption.Text = "Address:"
        '
        ' lblAddressValue
        '
        lblAddressValue.AutoSize = True
        lblAddressValue.Font = New Font("Segoe UI", 9.0F)
        lblAddressValue.Location = New Point(150, 78)
        lblAddressValue.Name = "lblAddressValue"
        lblAddressValue.Size = New Size(50, 15)
        lblAddressValue.TabIndex = 5
        lblAddressValue.Text = "--"
        '
        ' lblDataTypeCaption
        '
        lblDataTypeCaption.AutoSize = True
        lblDataTypeCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDataTypeCaption.ForeColor = Color.DimGray
        lblDataTypeCaption.Location = New Point(20, 103)
        lblDataTypeCaption.Name = "lblDataTypeCaption"
        lblDataTypeCaption.Size = New Size(70, 15)
        lblDataTypeCaption.TabIndex = 6
        lblDataTypeCaption.Tag = "AlmDetDataType"
        lblDataTypeCaption.Text = "Data Type:"
        '
        ' lblDataTypeValue
        '
        lblDataTypeValue.AutoSize = True
        lblDataTypeValue.Font = New Font("Segoe UI", 9.0F)
        lblDataTypeValue.Location = New Point(150, 103)
        lblDataTypeValue.Name = "lblDataTypeValue"
        lblDataTypeValue.Size = New Size(50, 15)
        lblDataTypeValue.TabIndex = 7
        lblDataTypeValue.Text = "--"
        '
        ' lblCurrentValueCaption
        '
        lblCurrentValueCaption.AutoSize = True
        lblCurrentValueCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCurrentValueCaption.ForeColor = Color.DimGray
        lblCurrentValueCaption.Location = New Point(20, 128)
        lblCurrentValueCaption.Name = "lblCurrentValueCaption"
        lblCurrentValueCaption.Size = New Size(93, 15)
        lblCurrentValueCaption.TabIndex = 8
        lblCurrentValueCaption.Tag = "AlmDetCurrentValue"
        lblCurrentValueCaption.Text = "Current Value:"
        '
        ' lblCurrentValueValue
        '
        lblCurrentValueValue.AutoSize = True
        lblCurrentValueValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCurrentValueValue.Location = New Point(150, 128)
        lblCurrentValueValue.Name = "lblCurrentValueValue"
        lblCurrentValueValue.Size = New Size(50, 15)
        lblCurrentValueValue.TabIndex = 9
        lblCurrentValueValue.Text = "--"
        '
        ' grpTiming
        '
        grpTiming.Controls.Add(lblRaisedTimeCaption)
        grpTiming.Controls.Add(lblRaisedTimeValue)
        grpTiming.Controls.Add(lblClearedTimeCaption)
        grpTiming.Controls.Add(lblClearedTimeValue)
        grpTiming.Controls.Add(lblDurationCaption)
        grpTiming.Controls.Add(lblDurationValue)
        grpTiming.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grpTiming.Location = New Point(15, 360)
        grpTiming.Name = "grpTiming"
        grpTiming.Size = New Size(530, 110)
        grpTiming.TabIndex = 2
        grpTiming.TabStop = False
        grpTiming.Tag = "AlmDetTiming"
        grpTiming.Text = "Timing"
        '
        ' lblRaisedTimeCaption
        '
        lblRaisedTimeCaption.AutoSize = True
        lblRaisedTimeCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblRaisedTimeCaption.ForeColor = Color.DimGray
        lblRaisedTimeCaption.Location = New Point(20, 28)
        lblRaisedTimeCaption.Name = "lblRaisedTimeCaption"
        lblRaisedTimeCaption.Size = New Size(87, 15)
        lblRaisedTimeCaption.TabIndex = 0
        lblRaisedTimeCaption.Tag = "AlmDetRaisedTime"
        lblRaisedTimeCaption.Text = "Raised Time:"
        '
        ' lblRaisedTimeValue
        '
        lblRaisedTimeValue.AutoSize = True
        lblRaisedTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblRaisedTimeValue.Location = New Point(150, 28)
        lblRaisedTimeValue.Name = "lblRaisedTimeValue"
        lblRaisedTimeValue.Size = New Size(50, 15)
        lblRaisedTimeValue.TabIndex = 1
        lblRaisedTimeValue.Text = "--"
        '
        ' lblClearedTimeCaption
        '
        lblClearedTimeCaption.AutoSize = True
        lblClearedTimeCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblClearedTimeCaption.ForeColor = Color.DimGray
        lblClearedTimeCaption.Location = New Point(20, 53)
        lblClearedTimeCaption.Name = "lblClearedTimeCaption"
        lblClearedTimeCaption.Size = New Size(93, 15)
        lblClearedTimeCaption.TabIndex = 2
        lblClearedTimeCaption.Tag = "AlmDetClearedTime"
        lblClearedTimeCaption.Text = "Cleared Time:"
        '
        ' lblClearedTimeValue
        '
        lblClearedTimeValue.AutoSize = True
        lblClearedTimeValue.Font = New Font("Segoe UI", 9.0F)
        lblClearedTimeValue.Location = New Point(150, 53)
        lblClearedTimeValue.Name = "lblClearedTimeValue"
        lblClearedTimeValue.Size = New Size(50, 15)
        lblClearedTimeValue.TabIndex = 3
        lblClearedTimeValue.Text = "--"
        '
        ' lblDurationCaption
        '
        lblDurationCaption.AutoSize = True
        lblDurationCaption.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDurationCaption.ForeColor = Color.DimGray
        lblDurationCaption.Location = New Point(20, 78)
        lblDurationCaption.Name = "lblDurationCaption"
        lblDurationCaption.Size = New Size(66, 15)
        lblDurationCaption.TabIndex = 4
        lblDurationCaption.Tag = "AlmDetDuration"
        lblDurationCaption.Text = "Duration:"
        '
        ' lblDurationValue
        '
        lblDurationValue.AutoSize = True
        lblDurationValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDurationValue.Location = New Point(150, 78)
        lblDurationValue.Name = "lblDurationValue"
        lblDurationValue.Size = New Size(50, 15)
        lblDurationValue.TabIndex = 5
        lblDurationValue.Text = "--"
        '
        ' btnClose
        '
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(455, 485)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(90, 32)
        btnClose.TabIndex = 3
        btnClose.Tag = "AlmDetClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' AlarmDetailsForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnClose
        ClientSize = New Size(560, 535)
        Controls.Add(grpGeneral)
        Controls.Add(grpTag)
        Controls.Add(grpTiming)
        Controls.Add(btnClose)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "AlarmDetailsForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "AlmDetFormTitle"
        Text = "Alarm Details"
        grpGeneral.ResumeLayout(False)
        grpGeneral.PerformLayout()
        grpTag.ResumeLayout(False)
        grpTag.PerformLayout()
        grpTiming.ResumeLayout(False)
        grpTiming.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpGeneral As GroupBox
    Friend WithEvents lblAlarmNameCaption As Label
    Friend WithEvents lblAlarmNameValue As Label
    Friend WithEvents lblMessageCaption As Label
    Friend WithEvents lblMessageValue As Label
    Friend WithEvents lblSeverityCaption As Label
    Friend WithEvents lblSeverityValue As Label
    Friend WithEvents lblStateCaption As Label
    Friend WithEvents lblStateValue As Label
    Friend WithEvents grpTag As GroupBox
    Friend WithEvents lblPlcCaption As Label
    Friend WithEvents lblPlcValue As Label
    Friend WithEvents lblTagNameCaption As Label
    Friend WithEvents lblTagNameValue As Label
    Friend WithEvents lblAddressCaption As Label
    Friend WithEvents lblAddressValue As Label
    Friend WithEvents lblDataTypeCaption As Label
    Friend WithEvents lblDataTypeValue As Label
    Friend WithEvents lblCurrentValueCaption As Label
    Friend WithEvents lblCurrentValueValue As Label
    Friend WithEvents grpTiming As GroupBox
    Friend WithEvents lblRaisedTimeCaption As Label
    Friend WithEvents lblRaisedTimeValue As Label
    Friend WithEvents lblClearedTimeCaption As Label
    Friend WithEvents lblClearedTimeValue As Label
    Friend WithEvents lblDurationCaption As Label
    Friend WithEvents lblDurationValue As Label
    Friend WithEvents btnClose As Button

End Class
