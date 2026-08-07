<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WatchListEditorForm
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
        lblName = New Label()
        txtName = New TextBox()
        lblDescription = New Label()
        txtDescription = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblName
        '
        lblName.AutoSize = True
        lblName.Font = New Font("Segoe UI", 9.0F)
        lblName.Location = New Point(20, 23)
        lblName.Name = "lblName"
        lblName.Size = New Size(46, 15)
        lblName.TabIndex = 0
        lblName.Tag = "WatchEdLblName"
        lblName.Text = "Name :"
        '
        ' txtName
        '
        txtName.Font = New Font("Segoe UI", 9.0F)
        txtName.Location = New Point(140, 20)
        txtName.Name = "txtName"
        txtName.Size = New Size(230, 23)
        txtName.TabIndex = 1
        '
        ' lblDescription
        '
        lblDescription.AutoSize = True
        lblDescription.Font = New Font("Segoe UI", 9.0F)
        lblDescription.Location = New Point(20, 58)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(83, 15)
        lblDescription.TabIndex = 2
        lblDescription.Tag = "WatchEdLblDescription"
        lblDescription.Text = "Description :"
        '
        ' txtDescription
        '
        txtDescription.Font = New Font("Segoe UI", 9.0F)
        txtDescription.Location = New Point(140, 55)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(230, 60)
        txtDescription.TabIndex = 3
        '
        ' btnSave
        '
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.Location = New Point(190, 135)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(90, 32)
        btnSave.TabIndex = 4
        btnSave.Tag = "WatchEdBtnSave"
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(290, 135)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(90, 32)
        btnCancel.TabIndex = 5
        btnCancel.Tag = "WatchEdBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' WatchListEditorForm
        '
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(400, 187)
        Controls.Add(lblName)
        Controls.Add(txtName)
        Controls.Add(lblDescription)
        Controls.Add(txtDescription)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "WatchListEditorForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "WatchEdFormTitle"
        Text = "New Watch List"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
