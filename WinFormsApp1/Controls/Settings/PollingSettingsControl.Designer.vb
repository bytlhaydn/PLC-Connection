<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PollingSettingsControl
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblPageDescription = New Label()
        lblPageTitle = New Label()
        tblFields = New TableLayoutPanel()
        chkPollingEnabled = New CheckBox()
        lblPollingIntervalCaption = New Label()
        numPollingInterval = New NumericUpDown()
        lblPollingIntervalUnits = New Label()
        chkAutoStartPolling = New CheckBox()
        chkPauseWhenDisconnected = New CheckBox()
        lblValidationError = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
        CType(numPollingInterval, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.WhiteSmoke
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(800, 70)
        pnlHeader.TabIndex = 0
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(300, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PagePollingDescription"
        lblPageDescription.Text = "Polling interval and reconnect behavior."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(120, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PagePollingTitle"
        lblPageTitle.Text = "Polling"
        '
        ' tblFields
        '
        tblFields.ColumnCount = 3
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100.0F))
        tblFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFields.Dock = DockStyle.Top
        tblFields.Location = New Point(0, 70)
        tblFields.Name = "tblFields"
        tblFields.Padding = New Padding(20, 20, 20, 0)
        tblFields.RowCount = 5
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 220)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(chkPollingEnabled, 0, 0)
        tblFields.SetColumnSpan(chkPollingEnabled, 3)
        tblFields.Controls.Add(lblPollingIntervalCaption, 0, 1)
        tblFields.Controls.Add(numPollingInterval, 1, 1)
        tblFields.Controls.Add(lblPollingIntervalUnits, 2, 1)
        tblFields.Controls.Add(chkAutoStartPolling, 0, 2)
        tblFields.SetColumnSpan(chkAutoStartPolling, 3)
        tblFields.Controls.Add(chkPauseWhenDisconnected, 0, 3)
        tblFields.SetColumnSpan(chkPauseWhenDisconnected, 3)
        tblFields.Controls.Add(lblValidationError, 0, 4)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' chkPollingEnabled
        '
        chkPollingEnabled.Anchor = AnchorStyles.Left
        chkPollingEnabled.AutoSize = True
        chkPollingEnabled.Font = New Font("Segoe UI", 9.75F)
        chkPollingEnabled.Location = New Point(3, 8)
        chkPollingEnabled.Name = "chkPollingEnabled"
        chkPollingEnabled.Size = New Size(110, 24)
        chkPollingEnabled.TabIndex = 0
        chkPollingEnabled.Tag = "PollingEnableCheckbox"
        chkPollingEnabled.Text = "Enable Polling"
        '
        ' lblPollingIntervalCaption
        '
        lblPollingIntervalCaption.Anchor = AnchorStyles.Left
        lblPollingIntervalCaption.AutoSize = True
        lblPollingIntervalCaption.Font = New Font("Segoe UI", 9.75F)
        lblPollingIntervalCaption.Location = New Point(3, 51)
        lblPollingIntervalCaption.Name = "lblPollingIntervalCaption"
        lblPollingIntervalCaption.Size = New Size(150, 17)
        lblPollingIntervalCaption.TabIndex = 1
        lblPollingIntervalCaption.Tag = "PollingIntervalLabel"
        lblPollingIntervalCaption.Text = "Polling Interval"
        '
        ' numPollingInterval
        '
        numPollingInterval.Anchor = AnchorStyles.Left
        numPollingInterval.Font = New Font("Segoe UI", 9.75F)
        numPollingInterval.Increment = New Decimal(New Integer() {250, 0, 0, 0})
        numPollingInterval.Location = New Point(163, 47)
        numPollingInterval.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        numPollingInterval.Minimum = New Decimal(New Integer() {250, 0, 0, 0})
        numPollingInterval.Name = "numPollingInterval"
        numPollingInterval.Size = New Size(90, 25)
        numPollingInterval.TabIndex = 2
        numPollingInterval.Value = New Decimal(New Integer() {1000, 0, 0, 0})
        '
        ' lblPollingIntervalUnits
        '
        lblPollingIntervalUnits.Anchor = AnchorStyles.Left
        lblPollingIntervalUnits.AutoSize = True
        lblPollingIntervalUnits.Font = New Font("Segoe UI", 9.75F)
        lblPollingIntervalUnits.ForeColor = Color.Gray
        lblPollingIntervalUnits.Location = New Point(263, 51)
        lblPollingIntervalUnits.Name = "lblPollingIntervalUnits"
        lblPollingIntervalUnits.Size = New Size(160, 17)
        lblPollingIntervalUnits.TabIndex = 3
        lblPollingIntervalUnits.Tag = "PollingIntervalUnits"
        lblPollingIntervalUnits.Text = "ms  (250 - 10000)"
        '
        ' chkAutoStartPolling
        '
        chkAutoStartPolling.Anchor = AnchorStyles.Left
        chkAutoStartPolling.AutoSize = True
        chkAutoStartPolling.Font = New Font("Segoe UI", 9.75F)
        chkAutoStartPolling.Location = New Point(3, 88)
        chkAutoStartPolling.Name = "chkAutoStartPolling"
        chkAutoStartPolling.Size = New Size(150, 24)
        chkAutoStartPolling.TabIndex = 4
        chkAutoStartPolling.Tag = "PollingAutoStart"
        chkAutoStartPolling.Text = "Auto Start Polling"
        '
        ' chkPauseWhenDisconnected
        '
        chkPauseWhenDisconnected.Anchor = AnchorStyles.Left
        chkPauseWhenDisconnected.AutoSize = True
        chkPauseWhenDisconnected.Font = New Font("Segoe UI", 9.75F)
        chkPauseWhenDisconnected.Location = New Point(3, 128)
        chkPauseWhenDisconnected.Name = "chkPauseWhenDisconnected"
        chkPauseWhenDisconnected.Size = New Size(240, 24)
        chkPauseWhenDisconnected.TabIndex = 5
        chkPauseWhenDisconnected.Tag = "PollingPauseWhenDisconnected"
        chkPauseWhenDisconnected.Text = "Pause Polling While Disconnected"
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 168)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 6
        '
        ' PollingSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "PollingSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        CType(numPollingInterval, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents chkPollingEnabled As CheckBox
    Friend WithEvents lblPollingIntervalCaption As Label
    Friend WithEvents numPollingInterval As NumericUpDown
    Friend WithEvents lblPollingIntervalUnits As Label
    Friend WithEvents chkAutoStartPolling As CheckBox
    Friend WithEvents chkPauseWhenDisconnected As CheckBox
    Friend WithEvents lblValidationError As Label

End Class
