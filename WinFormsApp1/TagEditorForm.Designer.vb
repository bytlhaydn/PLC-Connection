<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TagEditorForm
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
        lblTagName = New Label()
        txtTagName = New TextBox()
        lblAddress = New Label()
        txtAddress = New TextBox()
        lblDataType = New Label()
        cmbDataType = New ComboBox()
        lblGroup = New Label()
        txtGroup = New TextBox()
        lblDescription = New Label()
        txtDescription = New TextBox()
        chkEnabled = New CheckBox()
        btnSave = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblTagName
        '
        lblTagName.AutoSize = True
        lblTagName.Font = New Font("Segoe UI", 9.0F)
        lblTagName.Location = New Point(20, 23)
        lblTagName.Name = "lblTagName"
        lblTagName.Size = New Size(66, 15)
        lblTagName.TabIndex = 0
        lblTagName.Tag = "TagEdLblTagName"
        lblTagName.Text = "Tag Name :"
        '
        ' txtTagName
        '
        txtTagName.Font = New Font("Segoe UI", 9.0F)
        txtTagName.Location = New Point(150, 20)
        txtTagName.Name = "txtTagName"
        txtTagName.Size = New Size(230, 23)
        txtTagName.TabIndex = 1
        '
        ' lblAddress
        '
        lblAddress.AutoSize = True
        lblAddress.Font = New Font("Segoe UI", 9.0F)
        lblAddress.Location = New Point(20, 58)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(85, 15)
        lblAddress.TabIndex = 2
        lblAddress.Tag = "TagEdLblAddress"
        lblAddress.Text = "PLC Address :"
        '
        ' txtAddress
        '
        txtAddress.Font = New Font("Segoe UI", 9.0F)
        txtAddress.Location = New Point(150, 55)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(230, 23)
        txtAddress.TabIndex = 3
        '
        ' lblDataType
        '
        lblDataType.AutoSize = True
        lblDataType.Font = New Font("Segoe UI", 9.0F)
        lblDataType.Location = New Point(20, 93)
        lblDataType.Name = "lblDataType"
        lblDataType.Size = New Size(72, 15)
        lblDataType.TabIndex = 4
        lblDataType.Tag = "TagEdLblDataType"
        lblDataType.Text = "Data Type :"
        '
        ' cmbDataType
        '
        cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDataType.Font = New Font("Segoe UI", 9.0F)
        cmbDataType.FormattingEnabled = True
        cmbDataType.Location = New Point(150, 90)
        cmbDataType.Name = "cmbDataType"
        cmbDataType.Size = New Size(230, 23)
        cmbDataType.TabIndex = 5
        '
        ' lblGroup
        '
        lblGroup.AutoSize = True
        lblGroup.Font = New Font("Segoe UI", 9.0F)
        lblGroup.Location = New Point(20, 128)
        lblGroup.Name = "lblGroup"
        lblGroup.Size = New Size(50, 15)
        lblGroup.TabIndex = 6
        lblGroup.Tag = "TagEdLblGroup"
        lblGroup.Text = "Group :"
        '
        ' txtGroup
        '
        txtGroup.Font = New Font("Segoe UI", 9.0F)
        txtGroup.Location = New Point(150, 125)
        txtGroup.Name = "txtGroup"
        txtGroup.Size = New Size(230, 23)
        txtGroup.TabIndex = 7
        '
        ' lblDescription
        '
        lblDescription.AutoSize = True
        lblDescription.Font = New Font("Segoe UI", 9.0F)
        lblDescription.Location = New Point(20, 163)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(83, 15)
        lblDescription.TabIndex = 8
        lblDescription.Tag = "TagEdLblDescription"
        lblDescription.Text = "Description :"
        '
        ' txtDescription
        '
        txtDescription.Font = New Font("Segoe UI", 9.0F)
        txtDescription.Location = New Point(150, 160)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(230, 60)
        txtDescription.TabIndex = 9
        '
        ' chkEnabled
        '
        chkEnabled.AutoSize = True
        chkEnabled.Checked = True
        chkEnabled.CheckState = CheckState.Checked
        chkEnabled.Font = New Font("Segoe UI", 9.0F)
        chkEnabled.Location = New Point(150, 232)
        chkEnabled.Name = "chkEnabled"
        chkEnabled.Size = New Size(72, 19)
        chkEnabled.TabIndex = 10
        chkEnabled.Tag = "TagEdChkEnabled"
        chkEnabled.Text = "Enabled"
        '
        ' btnSave
        '
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.Location = New Point(190, 272)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 32)
        btnSave.TabIndex = 11
        btnSave.Tag = "TagEdBtnSave"
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(300, 272)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(100, 32)
        btnCancel.TabIndex = 12
        btnCancel.Tag = "TagEdBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' TagEditorForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(420, 324)
        Controls.Add(lblTagName)
        Controls.Add(txtTagName)
        Controls.Add(lblAddress)
        Controls.Add(txtAddress)
        Controls.Add(lblDataType)
        Controls.Add(cmbDataType)
        Controls.Add(lblGroup)
        Controls.Add(txtGroup)
        Controls.Add(lblDescription)
        Controls.Add(txtDescription)
        Controls.Add(chkEnabled)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "TagEditorForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "TagEdFormTitle"
        Text = "Add New Tag"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTagName As Label
    Friend WithEvents txtTagName As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lblDataType As Label
    Friend WithEvents cmbDataType As ComboBox
    Friend WithEvents lblGroup As Label
    Friend WithEvents txtGroup As TextBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents chkEnabled As CheckBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
