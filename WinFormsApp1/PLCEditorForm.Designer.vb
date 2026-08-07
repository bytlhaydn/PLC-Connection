<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCEditorForm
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
        lblPlcName = New Label()
        txtPlcName = New TextBox()
        lblIpAddress = New Label()
        txtIpAddress = New TextBox()
        lblRack = New Label()
        numRack = New NumericUpDown()
        lblSlot = New Label()
        numSlot = New NumericUpDown()
        lblCpuType = New Label()
        cmbCpuType = New ComboBox()
        lblDescription = New Label()
        txtDescription = New TextBox()
        chkEnabled = New CheckBox()
        btnSave = New Button()
        btnCancel = New Button()
        CType(numRack, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSlot, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' lblPlcName
        '
        lblPlcName.AutoSize = True
        lblPlcName.Font = New Font("Segoe UI", 9.0F)
        lblPlcName.Location = New Point(20, 23)
        lblPlcName.Name = "lblPlcName"
        lblPlcName.Size = New Size(63, 15)
        lblPlcName.TabIndex = 0
        lblPlcName.Tag = "PlcEdLblPlcName"
        lblPlcName.Text = "PLC Name :"
        '
        ' txtPlcName
        '
        txtPlcName.Font = New Font("Segoe UI", 9.0F)
        txtPlcName.Location = New Point(150, 20)
        txtPlcName.Name = "txtPlcName"
        txtPlcName.Size = New Size(230, 23)
        txtPlcName.TabIndex = 1
        '
        ' lblIpAddress
        '
        lblIpAddress.AutoSize = True
        lblIpAddress.Font = New Font("Segoe UI", 9.0F)
        lblIpAddress.Location = New Point(20, 58)
        lblIpAddress.Name = "lblIpAddress"
        lblIpAddress.Size = New Size(85, 15)
        lblIpAddress.TabIndex = 2
        lblIpAddress.Tag = "PlcEdLblIpAddress"
        lblIpAddress.Text = "IP Address :"
        '
        ' txtIpAddress
        '
        txtIpAddress.Font = New Font("Segoe UI", 9.0F)
        txtIpAddress.Location = New Point(150, 55)
        txtIpAddress.Name = "txtIpAddress"
        txtIpAddress.Size = New Size(230, 23)
        txtIpAddress.TabIndex = 3
        '
        ' lblRack
        '
        lblRack.AutoSize = True
        lblRack.Font = New Font("Segoe UI", 9.0F)
        lblRack.Location = New Point(20, 93)
        lblRack.Name = "lblRack"
        lblRack.Size = New Size(38, 15)
        lblRack.TabIndex = 4
        lblRack.Tag = "PlcEdLblRack"
        lblRack.Text = "Rack :"
        '
        ' numRack
        '
        numRack.Font = New Font("Segoe UI", 9.0F)
        numRack.Location = New Point(150, 90)
        numRack.Maximum = New Decimal(New Integer() {32, 0, 0, 0})
        numRack.Name = "numRack"
        numRack.Size = New Size(100, 23)
        numRack.TabIndex = 5
        '
        ' lblSlot
        '
        lblSlot.AutoSize = True
        lblSlot.Font = New Font("Segoe UI", 9.0F)
        lblSlot.Location = New Point(20, 128)
        lblSlot.Name = "lblSlot"
        lblSlot.Size = New Size(30, 15)
        lblSlot.TabIndex = 6
        lblSlot.Tag = "PlcEdLblSlot"
        lblSlot.Text = "Slot :"
        '
        ' numSlot
        '
        numSlot.Font = New Font("Segoe UI", 9.0F)
        numSlot.Location = New Point(150, 125)
        numSlot.Maximum = New Decimal(New Integer() {32, 0, 0, 0})
        numSlot.Name = "numSlot"
        numSlot.Size = New Size(100, 23)
        numSlot.TabIndex = 7
        '
        ' lblCpuType
        '
        lblCpuType.AutoSize = True
        lblCpuType.Font = New Font("Segoe UI", 9.0F)
        lblCpuType.Location = New Point(20, 163)
        lblCpuType.Name = "lblCpuType"
        lblCpuType.Size = New Size(69, 15)
        lblCpuType.TabIndex = 8
        lblCpuType.Tag = "PlcEdLblCpuType"
        lblCpuType.Text = "CPU Type :"
        '
        ' cmbCpuType
        '
        cmbCpuType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCpuType.Font = New Font("Segoe UI", 9.0F)
        cmbCpuType.FormattingEnabled = True
        cmbCpuType.Location = New Point(150, 160)
        cmbCpuType.Name = "cmbCpuType"
        cmbCpuType.Size = New Size(230, 23)
        cmbCpuType.TabIndex = 9
        '
        ' lblDescription
        '
        lblDescription.AutoSize = True
        lblDescription.Font = New Font("Segoe UI", 9.0F)
        lblDescription.Location = New Point(20, 198)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(83, 15)
        lblDescription.TabIndex = 10
        lblDescription.Tag = "PlcEdLblDescription"
        lblDescription.Text = "Description :"
        '
        ' txtDescription
        '
        txtDescription.Font = New Font("Segoe UI", 9.0F)
        txtDescription.Location = New Point(150, 195)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(230, 60)
        txtDescription.TabIndex = 11
        '
        ' chkEnabled
        '
        chkEnabled.AutoSize = True
        chkEnabled.Checked = True
        chkEnabled.CheckState = CheckState.Checked
        chkEnabled.Font = New Font("Segoe UI", 9.0F)
        chkEnabled.Location = New Point(150, 267)
        chkEnabled.Name = "chkEnabled"
        chkEnabled.Size = New Size(72, 19)
        chkEnabled.TabIndex = 12
        chkEnabled.Tag = "PlcEdChkEnabled"
        chkEnabled.Text = "Enabled"
        '
        ' btnSave
        '
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.Location = New Point(190, 307)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 32)
        btnSave.TabIndex = 13
        btnSave.Tag = "PlcEdBtnSave"
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(300, 307)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(100, 32)
        btnCancel.TabIndex = 14
        btnCancel.Tag = "PlcEdBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' PLCEditorForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(420, 359)
        Controls.Add(lblPlcName)
        Controls.Add(txtPlcName)
        Controls.Add(lblIpAddress)
        Controls.Add(txtIpAddress)
        Controls.Add(lblRack)
        Controls.Add(numRack)
        Controls.Add(lblSlot)
        Controls.Add(numSlot)
        Controls.Add(lblCpuType)
        Controls.Add(cmbCpuType)
        Controls.Add(lblDescription)
        Controls.Add(txtDescription)
        Controls.Add(chkEnabled)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "PLCEditorForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "PlcEdFormTitle"
        Text = "Add New PLC"
        CType(numRack, ComponentModel.ISupportInitialize).EndInit()
        CType(numSlot, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPlcName As Label
    Friend WithEvents txtPlcName As TextBox
    Friend WithEvents lblIpAddress As Label
    Friend WithEvents txtIpAddress As TextBox
    Friend WithEvents lblRack As Label
    Friend WithEvents numRack As NumericUpDown
    Friend WithEvents lblSlot As Label
    Friend WithEvents numSlot As NumericUpDown
    Friend WithEvents lblCpuType As Label
    Friend WithEvents cmbCpuType As ComboBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents chkEnabled As CheckBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
