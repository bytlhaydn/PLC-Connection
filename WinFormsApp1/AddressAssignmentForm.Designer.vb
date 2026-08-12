<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddressAssignmentForm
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
        lblProgress = New Label()
        lblTagNameCaption = New Label()
        lblTagNameValue = New Label()
        lblDataTypeCaption = New Label()
        lblDataTypeValue = New Label()
        lblGroupCaption = New Label()
        lblGroupValue = New Label()
        lblDescriptionCaption = New Label()
        lblDescriptionValue = New Label()
        lblCurrentAddressCaption = New Label()
        txtAddress = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblProgress
        '
        lblProgress.AutoSize = True
        lblProgress.Font = New Font("Segoe UI", 8.5F, FontStyle.Italic)
        lblProgress.ForeColor = Color.Gray
        lblProgress.Location = New Point(20, 15)
        lblProgress.Name = "lblProgress"
        lblProgress.Size = New Size(120, 15)
        lblProgress.TabIndex = 0
        lblProgress.Text = "Assign Address (1 of 1)"
        lblProgress.Visible = False
        '
        ' lblTagNameCaption
        '
        lblTagNameCaption.AutoSize = True
        lblTagNameCaption.Font = New Font("Segoe UI", 9.0F)
        lblTagNameCaption.Location = New Point(20, 45)
        lblTagNameCaption.Name = "lblTagNameCaption"
        lblTagNameCaption.Size = New Size(66, 15)
        lblTagNameCaption.TabIndex = 1
        lblTagNameCaption.Tag = "AddrAsgnLblTagName"
        lblTagNameCaption.Text = "Tag Name :"
        '
        ' lblTagNameValue
        '
        lblTagNameValue.AutoEllipsis = True
        lblTagNameValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTagNameValue.Location = New Point(150, 45)
        lblTagNameValue.Name = "lblTagNameValue"
        lblTagNameValue.Size = New Size(240, 18)
        lblTagNameValue.TabIndex = 2
        '
        ' lblDataTypeCaption
        '
        lblDataTypeCaption.AutoSize = True
        lblDataTypeCaption.Font = New Font("Segoe UI", 9.0F)
        lblDataTypeCaption.Location = New Point(20, 75)
        lblDataTypeCaption.Name = "lblDataTypeCaption"
        lblDataTypeCaption.Size = New Size(72, 15)
        lblDataTypeCaption.TabIndex = 3
        lblDataTypeCaption.Tag = "AddrAsgnLblDataType"
        lblDataTypeCaption.Text = "Data Type :"
        '
        ' lblDataTypeValue
        '
        lblDataTypeValue.AutoEllipsis = True
        lblDataTypeValue.Font = New Font("Segoe UI", 9.0F)
        lblDataTypeValue.Location = New Point(150, 75)
        lblDataTypeValue.Name = "lblDataTypeValue"
        lblDataTypeValue.Size = New Size(240, 18)
        lblDataTypeValue.TabIndex = 4
        '
        ' lblGroupCaption
        '
        lblGroupCaption.AutoSize = True
        lblGroupCaption.Font = New Font("Segoe UI", 9.0F)
        lblGroupCaption.Location = New Point(20, 105)
        lblGroupCaption.Name = "lblGroupCaption"
        lblGroupCaption.Size = New Size(50, 15)
        lblGroupCaption.TabIndex = 5
        lblGroupCaption.Tag = "AddrAsgnLblGroup"
        lblGroupCaption.Text = "Group :"
        '
        ' lblGroupValue
        '
        lblGroupValue.AutoEllipsis = True
        lblGroupValue.Font = New Font("Segoe UI", 9.0F)
        lblGroupValue.Location = New Point(150, 105)
        lblGroupValue.Name = "lblGroupValue"
        lblGroupValue.Size = New Size(240, 18)
        lblGroupValue.TabIndex = 6
        '
        ' lblDescriptionCaption
        '
        lblDescriptionCaption.AutoSize = True
        lblDescriptionCaption.Font = New Font("Segoe UI", 9.0F)
        lblDescriptionCaption.Location = New Point(20, 135)
        lblDescriptionCaption.Name = "lblDescriptionCaption"
        lblDescriptionCaption.Size = New Size(83, 15)
        lblDescriptionCaption.TabIndex = 7
        lblDescriptionCaption.Tag = "AddrAsgnLblDescription"
        lblDescriptionCaption.Text = "Description :"
        '
        ' lblDescriptionValue
        '
        lblDescriptionValue.AutoEllipsis = True
        lblDescriptionValue.Font = New Font("Segoe UI", 9.0F)
        lblDescriptionValue.Location = New Point(150, 135)
        lblDescriptionValue.Name = "lblDescriptionValue"
        lblDescriptionValue.Size = New Size(240, 18)
        lblDescriptionValue.TabIndex = 8
        '
        ' lblCurrentAddressCaption
        '
        lblCurrentAddressCaption.AutoSize = True
        lblCurrentAddressCaption.Font = New Font("Segoe UI", 9.0F)
        lblCurrentAddressCaption.Location = New Point(20, 172)
        lblCurrentAddressCaption.Name = "lblCurrentAddressCaption"
        lblCurrentAddressCaption.Size = New Size(112, 15)
        lblCurrentAddressCaption.TabIndex = 9
        lblCurrentAddressCaption.Tag = "AddrAsgnLblCurrentAddress"
        lblCurrentAddressCaption.Text = "Current Address :"
        '
        ' txtAddress
        '
        txtAddress.Font = New Font("Segoe UI", 9.0F)
        txtAddress.Location = New Point(150, 169)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(240, 23)
        txtAddress.TabIndex = 10
        '
        ' btnSave
        '
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.Location = New Point(190, 212)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 32)
        btnSave.TabIndex = 11
        btnSave.Tag = "AddrAsgnBtnSave"
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(300, 212)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(100, 32)
        btnCancel.TabIndex = 12
        btnCancel.Tag = "AddrAsgnBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' AddressAssignmentForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(420, 264)
        Controls.Add(lblProgress)
        Controls.Add(lblTagNameCaption)
        Controls.Add(lblTagNameValue)
        Controls.Add(lblDataTypeCaption)
        Controls.Add(lblDataTypeValue)
        Controls.Add(lblGroupCaption)
        Controls.Add(lblGroupValue)
        Controls.Add(lblDescriptionCaption)
        Controls.Add(lblDescriptionValue)
        Controls.Add(lblCurrentAddressCaption)
        Controls.Add(txtAddress)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "AddressAssignmentForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "AddrAsgnFormTitle"
        Text = "Assign Address"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblProgress As Label
    Friend WithEvents lblTagNameCaption As Label
    Friend WithEvents lblTagNameValue As Label
    Friend WithEvents lblDataTypeCaption As Label
    Friend WithEvents lblDataTypeValue As Label
    Friend WithEvents lblGroupCaption As Label
    Friend WithEvents lblGroupValue As Label
    Friend WithEvents lblDescriptionCaption As Label
    Friend WithEvents lblDescriptionValue As Label
    Friend WithEvents lblCurrentAddressCaption As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
