<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CommunicationSettingsControl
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
        lblConnectionTimeoutCaption = New Label()
        numConnectionTimeout = New NumericUpDown()
        lblConnectionTimeoutUnits = New Label()
        lblReadTimeoutCaption = New Label()
        numReadTimeout = New NumericUpDown()
        lblReadTimeoutUnits = New Label()
        lblWriteTimeoutCaption = New Label()
        numWriteTimeout = New NumericUpDown()
        lblWriteTimeoutUnits = New Label()
        lblRetryCountCaption = New Label()
        numRetryCount = New NumericUpDown()
        lblRetryCountUnits = New Label()
        lblRetryDelayCaption = New Label()
        numRetryDelay = New NumericUpDown()
        lblRetryDelayUnits = New Label()
        chkAutoReconnect = New CheckBox()
        lblValidationError = New Label()
        pnlHeader.SuspendLayout()
        tblFields.SuspendLayout()
        CType(numConnectionTimeout, ComponentModel.ISupportInitialize).BeginInit()
        CType(numReadTimeout, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWriteTimeout, ComponentModel.ISupportInitialize).BeginInit()
        CType(numRetryCount, ComponentModel.ISupportInitialize).BeginInit()
        CType(numRetryDelay, ComponentModel.ISupportInitialize).BeginInit()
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
        lblPageDescription.Tag = "PageCommunicationDescription"
        lblPageDescription.Text = "PLC connection timeouts and retry behavior."
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(220, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PageCommunicationTitle"
        lblPageTitle.Text = "Communication"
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
        tblFields.RowCount = 7
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tblFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tblFields.Size = New Size(800, 260)
        tblFields.TabIndex = 1
        tblFields.Controls.Add(lblConnectionTimeoutCaption, 0, 0)
        tblFields.Controls.Add(numConnectionTimeout, 1, 0)
        tblFields.Controls.Add(lblConnectionTimeoutUnits, 2, 0)
        tblFields.Controls.Add(lblReadTimeoutCaption, 0, 1)
        tblFields.Controls.Add(numReadTimeout, 1, 1)
        tblFields.Controls.Add(lblReadTimeoutUnits, 2, 1)
        tblFields.Controls.Add(lblWriteTimeoutCaption, 0, 2)
        tblFields.Controls.Add(numWriteTimeout, 1, 2)
        tblFields.Controls.Add(lblWriteTimeoutUnits, 2, 2)
        tblFields.Controls.Add(lblRetryCountCaption, 0, 3)
        tblFields.Controls.Add(numRetryCount, 1, 3)
        tblFields.Controls.Add(lblRetryCountUnits, 2, 3)
        tblFields.Controls.Add(lblRetryDelayCaption, 0, 4)
        tblFields.Controls.Add(numRetryDelay, 1, 4)
        tblFields.Controls.Add(lblRetryDelayUnits, 2, 4)
        tblFields.Controls.Add(chkAutoReconnect, 0, 5)
        tblFields.SetColumnSpan(chkAutoReconnect, 3)
        tblFields.Controls.Add(lblValidationError, 0, 6)
        tblFields.SetColumnSpan(lblValidationError, 3)
        '
        ' lblConnectionTimeoutCaption
        '
        lblConnectionTimeoutCaption.Anchor = AnchorStyles.Left
        lblConnectionTimeoutCaption.AutoSize = True
        lblConnectionTimeoutCaption.Font = New Font("Segoe UI", 9.75F)
        lblConnectionTimeoutCaption.Location = New Point(3, 11)
        lblConnectionTimeoutCaption.Name = "lblConnectionTimeoutCaption"
        lblConnectionTimeoutCaption.Size = New Size(150, 17)
        lblConnectionTimeoutCaption.TabIndex = 0
        lblConnectionTimeoutCaption.Tag = "CommConnectionTimeoutLabel"
        lblConnectionTimeoutCaption.Text = "Connection Timeout"
        '
        ' numConnectionTimeout
        '
        numConnectionTimeout.Anchor = AnchorStyles.Left
        numConnectionTimeout.Font = New Font("Segoe UI", 9.75F)
        numConnectionTimeout.Increment = New Decimal(New Integer() {500, 0, 0, 0})
        numConnectionTimeout.Location = New Point(163, 8)
        numConnectionTimeout.Maximum = New Decimal(New Integer() {60000, 0, 0, 0})
        numConnectionTimeout.Minimum = New Decimal(New Integer() {1000, 0, 0, 0})
        numConnectionTimeout.Name = "numConnectionTimeout"
        numConnectionTimeout.Size = New Size(90, 25)
        numConnectionTimeout.TabIndex = 1
        numConnectionTimeout.Value = New Decimal(New Integer() {5000, 0, 0, 0})
        '
        ' lblConnectionTimeoutUnits
        '
        lblConnectionTimeoutUnits.Anchor = AnchorStyles.Left
        lblConnectionTimeoutUnits.AutoSize = True
        lblConnectionTimeoutUnits.Font = New Font("Segoe UI", 9.75F)
        lblConnectionTimeoutUnits.ForeColor = Color.Gray
        lblConnectionTimeoutUnits.Location = New Point(263, 11)
        lblConnectionTimeoutUnits.Name = "lblConnectionTimeoutUnits"
        lblConnectionTimeoutUnits.Size = New Size(180, 17)
        lblConnectionTimeoutUnits.TabIndex = 2
        lblConnectionTimeoutUnits.Tag = "CommConnectionTimeoutUnits"
        lblConnectionTimeoutUnits.Text = "ms  (1000 - 60000)"
        '
        ' lblReadTimeoutCaption
        '
        lblReadTimeoutCaption.Anchor = AnchorStyles.Left
        lblReadTimeoutCaption.AutoSize = True
        lblReadTimeoutCaption.Font = New Font("Segoe UI", 9.75F)
        lblReadTimeoutCaption.Location = New Point(3, 51)
        lblReadTimeoutCaption.Name = "lblReadTimeoutCaption"
        lblReadTimeoutCaption.Size = New Size(110, 17)
        lblReadTimeoutCaption.TabIndex = 3
        lblReadTimeoutCaption.Tag = "CommReadTimeoutLabel"
        lblReadTimeoutCaption.Text = "Read Timeout"
        '
        ' numReadTimeout
        '
        numReadTimeout.Anchor = AnchorStyles.Left
        numReadTimeout.Font = New Font("Segoe UI", 9.75F)
        numReadTimeout.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numReadTimeout.Location = New Point(163, 48)
        numReadTimeout.Maximum = New Decimal(New Integer() {30000, 0, 0, 0})
        numReadTimeout.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        numReadTimeout.Name = "numReadTimeout"
        numReadTimeout.Size = New Size(90, 25)
        numReadTimeout.TabIndex = 4
        numReadTimeout.Value = New Decimal(New Integer() {3000, 0, 0, 0})
        '
        ' lblReadTimeoutUnits
        '
        lblReadTimeoutUnits.Anchor = AnchorStyles.Left
        lblReadTimeoutUnits.AutoSize = True
        lblReadTimeoutUnits.Font = New Font("Segoe UI", 9.75F)
        lblReadTimeoutUnits.ForeColor = Color.Gray
        lblReadTimeoutUnits.Location = New Point(263, 51)
        lblReadTimeoutUnits.Name = "lblReadTimeoutUnits"
        lblReadTimeoutUnits.Size = New Size(170, 17)
        lblReadTimeoutUnits.TabIndex = 5
        lblReadTimeoutUnits.Tag = "CommReadTimeoutUnits"
        lblReadTimeoutUnits.Text = "ms  (100 - 30000)"
        '
        ' lblWriteTimeoutCaption
        '
        lblWriteTimeoutCaption.Anchor = AnchorStyles.Left
        lblWriteTimeoutCaption.AutoSize = True
        lblWriteTimeoutCaption.Font = New Font("Segoe UI", 9.75F)
        lblWriteTimeoutCaption.Location = New Point(3, 91)
        lblWriteTimeoutCaption.Name = "lblWriteTimeoutCaption"
        lblWriteTimeoutCaption.Size = New Size(110, 17)
        lblWriteTimeoutCaption.TabIndex = 6
        lblWriteTimeoutCaption.Tag = "CommWriteTimeoutLabel"
        lblWriteTimeoutCaption.Text = "Write Timeout"
        '
        ' numWriteTimeout
        '
        numWriteTimeout.Anchor = AnchorStyles.Left
        numWriteTimeout.Font = New Font("Segoe UI", 9.75F)
        numWriteTimeout.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numWriteTimeout.Location = New Point(163, 88)
        numWriteTimeout.Maximum = New Decimal(New Integer() {30000, 0, 0, 0})
        numWriteTimeout.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        numWriteTimeout.Name = "numWriteTimeout"
        numWriteTimeout.Size = New Size(90, 25)
        numWriteTimeout.TabIndex = 7
        numWriteTimeout.Value = New Decimal(New Integer() {3000, 0, 0, 0})
        '
        ' lblWriteTimeoutUnits
        '
        lblWriteTimeoutUnits.Anchor = AnchorStyles.Left
        lblWriteTimeoutUnits.AutoSize = True
        lblWriteTimeoutUnits.Font = New Font("Segoe UI", 9.75F)
        lblWriteTimeoutUnits.ForeColor = Color.Gray
        lblWriteTimeoutUnits.Location = New Point(263, 91)
        lblWriteTimeoutUnits.Name = "lblWriteTimeoutUnits"
        lblWriteTimeoutUnits.Size = New Size(170, 17)
        lblWriteTimeoutUnits.TabIndex = 8
        lblWriteTimeoutUnits.Tag = "CommWriteTimeoutUnits"
        lblWriteTimeoutUnits.Text = "ms  (100 - 30000)"
        '
        ' lblRetryCountCaption
        '
        lblRetryCountCaption.Anchor = AnchorStyles.Left
        lblRetryCountCaption.AutoSize = True
        lblRetryCountCaption.Font = New Font("Segoe UI", 9.75F)
        lblRetryCountCaption.Location = New Point(3, 131)
        lblRetryCountCaption.Name = "lblRetryCountCaption"
        lblRetryCountCaption.Size = New Size(100, 17)
        lblRetryCountCaption.TabIndex = 9
        lblRetryCountCaption.Tag = "CommRetryCountLabel"
        lblRetryCountCaption.Text = "Retry Count"
        '
        ' numRetryCount
        '
        numRetryCount.Anchor = AnchorStyles.Left
        numRetryCount.Font = New Font("Segoe UI", 9.75F)
        numRetryCount.Location = New Point(163, 128)
        numRetryCount.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numRetryCount.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        numRetryCount.Name = "numRetryCount"
        numRetryCount.Size = New Size(90, 25)
        numRetryCount.TabIndex = 10
        numRetryCount.Value = New Decimal(New Integer() {3, 0, 0, 0})
        '
        ' lblRetryCountUnits
        '
        lblRetryCountUnits.Anchor = AnchorStyles.Left
        lblRetryCountUnits.AutoSize = True
        lblRetryCountUnits.Font = New Font("Segoe UI", 9.75F)
        lblRetryCountUnits.ForeColor = Color.Gray
        lblRetryCountUnits.Location = New Point(263, 131)
        lblRetryCountUnits.Name = "lblRetryCountUnits"
        lblRetryCountUnits.Size = New Size(110, 17)
        lblRetryCountUnits.TabIndex = 11
        lblRetryCountUnits.Tag = "CommRetryCountUnits"
        lblRetryCountUnits.Text = "attempts  (0 - 10)"
        '
        ' lblRetryDelayCaption
        '
        lblRetryDelayCaption.Anchor = AnchorStyles.Left
        lblRetryDelayCaption.AutoSize = True
        lblRetryDelayCaption.Font = New Font("Segoe UI", 9.75F)
        lblRetryDelayCaption.Location = New Point(3, 171)
        lblRetryDelayCaption.Name = "lblRetryDelayCaption"
        lblRetryDelayCaption.Size = New Size(100, 17)
        lblRetryDelayCaption.TabIndex = 12
        lblRetryDelayCaption.Tag = "CommRetryDelayLabel"
        lblRetryDelayCaption.Text = "Retry Delay"
        '
        ' numRetryDelay
        '
        numRetryDelay.Anchor = AnchorStyles.Left
        numRetryDelay.Font = New Font("Segoe UI", 9.75F)
        numRetryDelay.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numRetryDelay.Location = New Point(163, 168)
        numRetryDelay.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        numRetryDelay.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        numRetryDelay.Name = "numRetryDelay"
        numRetryDelay.Size = New Size(90, 25)
        numRetryDelay.TabIndex = 13
        numRetryDelay.Value = New Decimal(New Integer() {1000, 0, 0, 0})
        '
        ' lblRetryDelayUnits
        '
        lblRetryDelayUnits.Anchor = AnchorStyles.Left
        lblRetryDelayUnits.AutoSize = True
        lblRetryDelayUnits.Font = New Font("Segoe UI", 9.75F)
        lblRetryDelayUnits.ForeColor = Color.Gray
        lblRetryDelayUnits.Location = New Point(263, 171)
        lblRetryDelayUnits.Name = "lblRetryDelayUnits"
        lblRetryDelayUnits.Size = New Size(170, 17)
        lblRetryDelayUnits.TabIndex = 14
        lblRetryDelayUnits.Tag = "CommRetryDelayUnits"
        lblRetryDelayUnits.Text = "ms  (100 - 10000)"
        '
        ' chkAutoReconnect
        '
        chkAutoReconnect.Anchor = AnchorStyles.Left
        chkAutoReconnect.AutoSize = True
        chkAutoReconnect.Font = New Font("Segoe UI", 9.75F)
        chkAutoReconnect.Location = New Point(3, 208)
        chkAutoReconnect.Name = "chkAutoReconnect"
        chkAutoReconnect.Size = New Size(140, 24)
        chkAutoReconnect.TabIndex = 15
        chkAutoReconnect.Tag = "CommAutoReconnect"
        chkAutoReconnect.Text = "Auto Reconnect"
        '
        ' lblValidationError
        '
        lblValidationError.Anchor = AnchorStyles.Left
        lblValidationError.AutoSize = True
        lblValidationError.Font = New Font("Segoe UI", 9.0F)
        lblValidationError.ForeColor = Color.Firebrick
        lblValidationError.Location = New Point(3, 248)
        lblValidationError.Name = "lblValidationError"
        lblValidationError.Size = New Size(0, 15)
        lblValidationError.TabIndex = 16
        '
        ' CommunicationSettingsControl
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(tblFields)
        Controls.Add(pnlHeader)
        Name = "CommunicationSettingsControl"
        Size = New Size(800, 500)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblFields.ResumeLayout(False)
        tblFields.PerformLayout()
        CType(numConnectionTimeout, ComponentModel.ISupportInitialize).EndInit()
        CType(numReadTimeout, ComponentModel.ISupportInitialize).EndInit()
        CType(numWriteTimeout, ComponentModel.ISupportInitialize).EndInit()
        CType(numRetryCount, ComponentModel.ISupportInitialize).EndInit()
        CType(numRetryDelay, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents tblFields As TableLayoutPanel
    Friend WithEvents lblConnectionTimeoutCaption As Label
    Friend WithEvents numConnectionTimeout As NumericUpDown
    Friend WithEvents lblConnectionTimeoutUnits As Label
    Friend WithEvents lblReadTimeoutCaption As Label
    Friend WithEvents numReadTimeout As NumericUpDown
    Friend WithEvents lblReadTimeoutUnits As Label
    Friend WithEvents lblWriteTimeoutCaption As Label
    Friend WithEvents numWriteTimeout As NumericUpDown
    Friend WithEvents lblWriteTimeoutUnits As Label
    Friend WithEvents lblRetryCountCaption As Label
    Friend WithEvents numRetryCount As NumericUpDown
    Friend WithEvents lblRetryCountUnits As Label
    Friend WithEvents lblRetryDelayCaption As Label
    Friend WithEvents numRetryDelay As NumericUpDown
    Friend WithEvents lblRetryDelayUnits As Label
    Friend WithEvents chkAutoReconnect As CheckBox
    Friend WithEvents lblValidationError As Label

End Class
