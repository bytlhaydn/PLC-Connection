<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCMonitorControl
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

    ' Only the root containers and the controls the code-behind's existing,
    ' unmodified business logic (ValidateSettings/ConnectToPLC/
    ' DisconnectFromPLC/btnWrite_Click/etc.) already reads by name are
    ' declared here. Every repeated/generated element (status bar KPI
    ' cards, DataGridView columns, grid rows) is built in code - see
    ' PLCMonitorControl.vb's SetupTagGrid()/BuildStatusBar() - the same
    ' approach already used for Form1's nav icons, since hand-authoring many
    ' near-identical Designer.vb blocks is what produced this file's
    ' earlier duplication bugs.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlConnectionBar = New Panel()
        btnDisconnect = New Button()
        btnConnect = New Button()
        cmbPlc = New ComboBox()
        lblPlcSelect = New Label()
        cmbDataBlock = New ComboBox()
        lblDataBlockSelect = New Label()
        lblConnectionStateValue = New Label()
        lblPlcNameValue = New Label()
        lblPlcNameCaption = New Label()
        ledConnection = New StatusLedControl()
        tblMainSplit = New TableLayoutPanel()
        pnlReadPanel = New Panel()
        dgvTags = New DataGridView()
        btnRead = New Button()
        lblReadHeader = New Label()
        pnlWritePanel = New Panel()
        lblValidationFeedback = New Label()
        btnWrite = New Button()
        txtWriteValue = New TextBox()
        lblWriteValue = New Label()
        btnReadTag = New Button()
        lblCurrentValueValue = New Label()
        lblCurrentValueCaption = New Label()
        cmbWriteVariable = New ComboBox()
        lblWriteVariable = New Label()
        lblWriteHeader = New Label()
        pnlStatusBar = New Panel()
        pnlHeader = New Panel()
        lblPageTitle = New Label()
        lblPageDescription = New Label()
        pnlConnectionBar.SuspendLayout()
        tblMainSplit.SuspendLayout()
        pnlReadPanel.SuspendLayout()
        CType(dgvTags, ComponentModel.ISupportInitialize).BeginInit()
        pnlWritePanel.SuspendLayout()
        SuspendLayout()
        '
        ' pnlConnectionBar
        '
        pnlConnectionBar.BackColor = Color.White
        pnlConnectionBar.Controls.Add(btnDisconnect)
        pnlConnectionBar.Controls.Add(btnConnect)
        pnlConnectionBar.Controls.Add(cmbPlc)
        pnlConnectionBar.Controls.Add(lblPlcSelect)
        pnlConnectionBar.Controls.Add(cmbDataBlock)
        pnlConnectionBar.Controls.Add(lblDataBlockSelect)
        pnlConnectionBar.Controls.Add(lblConnectionStateValue)
        pnlConnectionBar.Controls.Add(lblPlcNameValue)
        pnlConnectionBar.Controls.Add(lblPlcNameCaption)
        pnlConnectionBar.Controls.Add(ledConnection)
        pnlConnectionBar.Dock = DockStyle.Top
        pnlConnectionBar.Location = New Point(0, 0)
        pnlConnectionBar.Name = "pnlConnectionBar"
        pnlConnectionBar.Padding = New Padding(20, 12, 20, 12)
        pnlConnectionBar.Size = New Size(1300, 84)
        pnlConnectionBar.TabIndex = 0
        '
        ' btnDisconnect
        '
        btnDisconnect.BackColor = AppColors.Danger
        btnDisconnect.Cursor = Cursors.Hand
        btnDisconnect.FlatStyle = FlatStyle.Flat
        btnDisconnect.Font = New Font("Segoe UI", 9.5F)
        btnDisconnect.ForeColor = Color.White
        btnDisconnect.Location = New Point(700, 24)
        btnDisconnect.Name = "btnDisconnect"
        btnDisconnect.Size = New Size(120, 36)
        btnDisconnect.TabIndex = 8
        btnDisconnect.Tag = "PlcMonBtnDisconnect"
        btnDisconnect.Text = "  Disconnect"
        btnDisconnect.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDisconnect.UseVisualStyleBackColor = False
        '
        ' btnConnect
        '
        btnConnect.BackColor = Color.SeaGreen
        btnConnect.Cursor = Cursors.Hand
        btnConnect.FlatStyle = FlatStyle.Flat
        btnConnect.Font = New Font("Segoe UI", 9.5F)
        btnConnect.ForeColor = Color.White
        btnConnect.Location = New Point(570, 24)
        btnConnect.Name = "btnConnect"
        btnConnect.Size = New Size(120, 36)
        btnConnect.TabIndex = 7
        btnConnect.Tag = "PlcMonBtnConnect"
        btnConnect.Text = "  Connect"
        btnConnect.TextImageRelation = TextImageRelation.ImageBeforeText
        btnConnect.UseVisualStyleBackColor = False
        '
        ' cmbPlc
        '
        cmbPlc.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPlc.Font = New Font("Segoe UI", 9.5F)
        cmbPlc.FormattingEnabled = True
        cmbPlc.Location = New Point(280, 30)
        cmbPlc.Name = "cmbPlc"
        cmbPlc.Size = New Size(270, 25)
        cmbPlc.TabIndex = 2
        '
        ' lblPlcSelect
        '
        lblPlcSelect.AutoSize = True
        lblPlcSelect.Font = New Font("Segoe UI", 8.5F)
        lblPlcSelect.ForeColor = Color.Gray
        lblPlcSelect.Location = New Point(280, 12)
        lblPlcSelect.Name = "lblPlcSelect"
        lblPlcSelect.Size = New Size(29, 15)
        lblPlcSelect.TabIndex = 1
        lblPlcSelect.Tag = "PlcMonLblPlcSelect"
        lblPlcSelect.Text = "PLC"
        '
        ' cmbDataBlock
        '
        cmbDataBlock.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDataBlock.Font = New Font("Segoe UI", 9.5F)
        cmbDataBlock.FormattingEnabled = True
        cmbDataBlock.Location = New Point(860, 30)
        cmbDataBlock.Name = "cmbDataBlock"
        cmbDataBlock.Size = New Size(270, 25)
        cmbDataBlock.TabIndex = 13
        '
        ' lblDataBlockSelect
        '
        lblDataBlockSelect.AutoSize = True
        lblDataBlockSelect.Font = New Font("Segoe UI", 8.5F)
        lblDataBlockSelect.ForeColor = Color.Gray
        lblDataBlockSelect.Location = New Point(860, 12)
        lblDataBlockSelect.Name = "lblDataBlockSelect"
        lblDataBlockSelect.Size = New Size(66, 15)
        lblDataBlockSelect.TabIndex = 14
        lblDataBlockSelect.Tag = "PlcMonLblDataBlockSelect"
        lblDataBlockSelect.Text = "Data Block"
        '
        ' lblConnectionStateValue
        '
        lblConnectionStateValue.AutoSize = True
        lblConnectionStateValue.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblConnectionStateValue.ForeColor = Color.Firebrick
        lblConnectionStateValue.Location = New Point(60, 40)
        lblConnectionStateValue.Name = "lblConnectionStateValue"
        lblConnectionStateValue.Size = New Size(93, 17)
        lblConnectionStateValue.TabIndex = 9
        lblConnectionStateValue.Text = "Disconnected"
        '
        ' lblPlcNameValue
        '
        lblPlcNameValue.AutoSize = True
        lblPlcNameValue.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblPlcNameValue.ForeColor = Color.Black
        lblPlcNameValue.Location = New Point(60, 12)
        lblPlcNameValue.Name = "lblPlcNameValue"
        lblPlcNameValue.Size = New Size(120, 20)
        lblPlcNameValue.TabIndex = 10
        lblPlcNameValue.Text = "Not Configured"
        '
        ' lblPlcNameCaption
        '
        lblPlcNameCaption.AutoSize = True
        lblPlcNameCaption.Font = New Font("Segoe UI", 8.0F)
        lblPlcNameCaption.ForeColor = Color.Silver
        lblPlcNameCaption.Location = New Point(280, 60)
        lblPlcNameCaption.Name = "lblPlcNameCaption"
        lblPlcNameCaption.Size = New Size(0, 13)
        lblPlcNameCaption.TabIndex = 11
        lblPlcNameCaption.Visible = False
        '
        ' ledConnection
        '
        ledConnection.BackColor = Color.Transparent
        ledConnection.Location = New Point(20, 20)
        ledConnection.LedSize = 28
        ledConnection.Name = "ledConnection"
        ledConnection.Size = New Size(34, 34)
        ledConnection.TabIndex = 12
        '
        ' tblMainSplit
        '
        tblMainSplit.ColumnCount = 2
        tblMainSplit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70.0F))
        tblMainSplit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30.0F))
        tblMainSplit.Controls.Add(pnlReadPanel, 0, 0)
        tblMainSplit.Controls.Add(pnlWritePanel, 1, 0)
        tblMainSplit.Dock = DockStyle.Fill
        tblMainSplit.Location = New Point(0, 84)
        tblMainSplit.Name = "tblMainSplit"
        tblMainSplit.Padding = New Padding(16)
        tblMainSplit.RowCount = 1
        tblMainSplit.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblMainSplit.Size = New Size(1300, 613)
        tblMainSplit.TabIndex = 1
        '
        ' pnlReadPanel
        '
        pnlReadPanel.BackColor = Color.White
        pnlReadPanel.Controls.Add(dgvTags)
        pnlReadPanel.Controls.Add(btnRead)
        pnlReadPanel.Controls.Add(lblReadHeader)
        pnlReadPanel.Dock = DockStyle.Fill
        pnlReadPanel.Location = New Point(19, 19)
        pnlReadPanel.Margin = New Padding(3, 3, 8, 3)
        pnlReadPanel.Name = "pnlReadPanel"
        pnlReadPanel.Padding = New Padding(16)
        pnlReadPanel.Size = New Size(875, 575)
        pnlReadPanel.TabIndex = 0
        '
        ' dgvTags
        '
        dgvTags.AllowUserToAddRows = False
        dgvTags.AllowUserToDeleteRows = False
        dgvTags.AllowUserToResizeRows = False
        dgvTags.BackgroundColor = Color.White
        dgvTags.BorderStyle = BorderStyle.None
        dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvTags.Dock = DockStyle.Fill
        dgvTags.Location = New Point(16, 52)
        dgvTags.Name = "dgvTags"
        dgvTags.ReadOnly = True
        dgvTags.RowHeadersVisible = False
        dgvTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTags.Size = New Size(843, 507)
        dgvTags.TabIndex = 2
        '
        ' btnRead
        '
        btnRead.BackColor = AppColors.Primary
        btnRead.Cursor = Cursors.Hand
        btnRead.FlatStyle = FlatStyle.Flat
        btnRead.Font = New Font("Segoe UI", 9.0F)
        btnRead.ForeColor = Color.White
        btnRead.Location = New Point(731, 12)
        btnRead.Name = "btnRead"
        btnRead.Size = New Size(128, 32)
        btnRead.TabIndex = 1
        btnRead.Tag = "PlcMonBtnRead"
        btnRead.Text = "  Refresh"
        btnRead.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRead.UseVisualStyleBackColor = False
        '
        ' lblReadHeader
        '
        lblReadHeader.AutoSize = True
        lblReadHeader.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblReadHeader.ForeColor = Color.Black
        lblReadHeader.Location = New Point(16, 16)
        lblReadHeader.Name = "lblReadHeader"
        lblReadHeader.Size = New Size(146, 25)
        lblReadHeader.TabIndex = 0
        lblReadHeader.Text = "Live Tag Monitor"
        '
        ' pnlWritePanel
        '
        pnlWritePanel.BackColor = Color.White
        pnlWritePanel.Controls.Add(lblValidationFeedback)
        pnlWritePanel.Controls.Add(btnWrite)
        pnlWritePanel.Controls.Add(txtWriteValue)
        pnlWritePanel.Controls.Add(lblWriteValue)
        pnlWritePanel.Controls.Add(btnReadTag)
        pnlWritePanel.Controls.Add(lblCurrentValueValue)
        pnlWritePanel.Controls.Add(lblCurrentValueCaption)
        pnlWritePanel.Controls.Add(cmbWriteVariable)
        pnlWritePanel.Controls.Add(lblWriteVariable)
        pnlWritePanel.Controls.Add(lblWriteHeader)
        pnlWritePanel.Dock = DockStyle.Fill
        pnlWritePanel.Location = New Point(902, 19)
        pnlWritePanel.Margin = New Padding(8, 3, 3, 3)
        pnlWritePanel.Name = "pnlWritePanel"
        pnlWritePanel.Padding = New Padding(16)
        pnlWritePanel.Size = New Size(379, 575)
        pnlWritePanel.TabIndex = 1
        '
        ' lblValidationFeedback
        '
        lblValidationFeedback.AutoSize = True
        lblValidationFeedback.Font = New Font("Segoe UI", 8.5F)
        lblValidationFeedback.ForeColor = Color.Firebrick
        lblValidationFeedback.Location = New Point(20, 291)
        lblValidationFeedback.MaximumSize = New Size(330, 0)
        lblValidationFeedback.Name = "lblValidationFeedback"
        lblValidationFeedback.Size = New Size(0, 17)
        lblValidationFeedback.TabIndex = 8
        '
        ' btnWrite
        '
        btnWrite.BackColor = Color.FromArgb(230, 126, 34)
        btnWrite.Cursor = Cursors.Hand
        btnWrite.FlatStyle = FlatStyle.Flat
        btnWrite.Font = New Font("Segoe UI", 9.5F)
        btnWrite.ForeColor = Color.White
        btnWrite.Location = New Point(20, 320)
        btnWrite.Name = "btnWrite"
        btnWrite.Size = New Size(339, 42)
        btnWrite.TabIndex = 7
        btnWrite.Tag = "PlcMonBtnWrite"
        btnWrite.Text = "  Write"
        btnWrite.TextImageRelation = TextImageRelation.ImageBeforeText
        btnWrite.UseVisualStyleBackColor = False
        '
        ' txtWriteValue
        '
        txtWriteValue.Font = New Font("Segoe UI", 10.0F)
        txtWriteValue.Location = New Point(20, 258)
        txtWriteValue.Name = "txtWriteValue"
        txtWriteValue.Size = New Size(339, 27)
        txtWriteValue.TabIndex = 6
        '
        ' lblWriteValue
        '
        lblWriteValue.AutoSize = True
        lblWriteValue.Font = New Font("Segoe UI", 9.5F)
        lblWriteValue.Location = New Point(20, 233)
        lblWriteValue.Name = "lblWriteValue"
        lblWriteValue.Size = New Size(76, 17)
        lblWriteValue.TabIndex = 5
        lblWriteValue.Tag = "PlcMonLblWriteValue"
        lblWriteValue.Text = "New Value :"
        '
        ' btnReadTag
        '
        btnReadTag.BackColor = AppColors.Primary
        btnReadTag.Cursor = Cursors.Hand
        btnReadTag.FlatStyle = FlatStyle.Flat
        btnReadTag.Font = New Font("Segoe UI", 9.0F)
        btnReadTag.ForeColor = Color.White
        btnReadTag.Location = New Point(20, 132)
        btnReadTag.Name = "btnReadTag"
        btnReadTag.Size = New Size(339, 32)
        btnReadTag.TabIndex = 9
        btnReadTag.Tag = "PlcMonBtnReadTag"
        btnReadTag.Text = "  Read"
        btnReadTag.TextImageRelation = TextImageRelation.ImageBeforeText
        btnReadTag.UseVisualStyleBackColor = False
        '
        ' lblCurrentValueValue
        '
        lblCurrentValueValue.AutoSize = True
        lblCurrentValueValue.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblCurrentValueValue.ForeColor = Color.RoyalBlue
        lblCurrentValueValue.Location = New Point(20, 195)
        lblCurrentValueValue.Name = "lblCurrentValueValue"
        lblCurrentValueValue.Size = New Size(17, 19)
        lblCurrentValueValue.TabIndex = 4
        lblCurrentValueValue.Text = "-"
        '
        ' lblCurrentValueCaption
        '
        lblCurrentValueCaption.AutoSize = True
        lblCurrentValueCaption.Font = New Font("Segoe UI", 8.5F)
        lblCurrentValueCaption.ForeColor = Color.Gray
        lblCurrentValueCaption.Location = New Point(20, 176)
        lblCurrentValueCaption.Name = "lblCurrentValueCaption"
        lblCurrentValueCaption.Size = New Size(84, 15)
        lblCurrentValueCaption.TabIndex = 3
        lblCurrentValueCaption.Text = "Current Value"
        '
        ' cmbWriteVariable
        '
        cmbWriteVariable.DropDownStyle = ComboBoxStyle.DropDownList
        cmbWriteVariable.Font = New Font("Segoe UI", 10.0F)
        cmbWriteVariable.FormattingEnabled = True
        cmbWriteVariable.Location = New Point(20, 100)
        cmbWriteVariable.Name = "cmbWriteVariable"
        cmbWriteVariable.Size = New Size(339, 28)
        cmbWriteVariable.TabIndex = 2
        '
        ' lblWriteVariable
        '
        lblWriteVariable.AutoSize = True
        lblWriteVariable.Font = New Font("Segoe UI", 9.5F)
        lblWriteVariable.Location = New Point(20, 75)
        lblWriteVariable.Name = "lblWriteVariable"
        lblWriteVariable.Size = New Size(61, 17)
        lblWriteVariable.TabIndex = 1
        lblWriteVariable.Tag = "PlcMonLblWriteVar"
        lblWriteVariable.Text = "Tag :"
        '
        ' lblWriteHeader
        '
        lblWriteHeader.AutoSize = True
        lblWriteHeader.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblWriteHeader.ForeColor = Color.Black
        lblWriteHeader.Location = New Point(16, 16)
        lblWriteHeader.Name = "lblWriteHeader"
        lblWriteHeader.Size = New Size(112, 25)
        lblWriteHeader.TabIndex = 0
        lblWriteHeader.Text = "Write Value"
        '
        ' pnlStatusBar
        '
        pnlStatusBar.BackColor = Color.White
        pnlStatusBar.Dock = DockStyle.Bottom
        pnlStatusBar.Location = New Point(0, 697)
        pnlStatusBar.Name = "pnlStatusBar"
        pnlStatusBar.Padding = New Padding(16, 8, 16, 8)
        pnlStatusBar.Size = New Size(1300, 76)
        pnlStatusBar.TabIndex = 2
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(214, 230, 250)
        pnlHeader.Controls.Add(lblPageTitle)
        pnlHeader.Controls.Add(lblPageDescription)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1300, 70)
        pnlHeader.TabIndex = 3
        '
        ' lblPageTitle
        '
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.DimGray
        lblPageTitle.Location = New Point(20, 8)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(105, 30)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Tag = "PlcMonPageTitle"
        lblPageTitle.Text = "PLC Monitor"
        '
        ' lblPageDescription
        '
        lblPageDescription.AutoSize = True
        lblPageDescription.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic)
        lblPageDescription.ForeColor = Color.Gray
        lblPageDescription.Location = New Point(22, 42)
        lblPageDescription.Name = "lblPageDescription"
        lblPageDescription.Size = New Size(390, 15)
        lblPageDescription.TabIndex = 1
        lblPageDescription.Tag = "PlcMonPageDescription"
        lblPageDescription.Text = "Connect to a PLC and read or write tag values live."
        '
        ' PLCMonitorControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(214, 230, 250)
        Controls.Add(tblMainSplit)
        Controls.Add(pnlStatusBar)
        Controls.Add(pnlConnectionBar)
        Controls.Add(pnlHeader)
        Name = "PLCMonitorControl"
        Size = New Size(1300, 773)
        pnlConnectionBar.ResumeLayout(False)
        pnlConnectionBar.PerformLayout()
        tblMainSplit.ResumeLayout(False)
        pnlReadPanel.ResumeLayout(False)
        pnlReadPanel.PerformLayout()
        CType(dgvTags, ComponentModel.ISupportInitialize).EndInit()
        pnlWritePanel.ResumeLayout(False)
        pnlWritePanel.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlConnectionBar As Panel
    Friend WithEvents ledConnection As StatusLedControl
    Friend WithEvents lblPlcNameCaption As Label
    Friend WithEvents lblPlcNameValue As Label
    Friend WithEvents lblConnectionStateValue As Label
    Friend WithEvents lblPlcSelect As Label
    Friend WithEvents cmbPlc As ComboBox
    Friend WithEvents lblDataBlockSelect As Label
    Friend WithEvents cmbDataBlock As ComboBox
    Friend WithEvents btnConnect As Button
    Friend WithEvents btnDisconnect As Button
    Friend WithEvents tblMainSplit As TableLayoutPanel
    Friend WithEvents pnlReadPanel As Panel
    Friend WithEvents lblReadHeader As Label
    Friend WithEvents btnRead As Button
    Friend WithEvents dgvTags As DataGridView
    Friend WithEvents pnlWritePanel As Panel
    Friend WithEvents lblWriteHeader As Label
    Friend WithEvents lblWriteVariable As Label
    Friend WithEvents cmbWriteVariable As ComboBox
    Friend WithEvents lblCurrentValueCaption As Label
    Friend WithEvents lblCurrentValueValue As Label
    Friend WithEvents lblWriteValue As Label
    Friend WithEvents txtWriteValue As TextBox
    Friend WithEvents btnReadTag As Button
    Friend WithEvents lblValidationFeedback As Label
    Friend WithEvents btnWrite As Button
    Friend WithEvents pnlStatusBar As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label

End Class
