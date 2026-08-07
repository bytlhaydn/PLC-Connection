<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WatchTagPickerForm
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
        lblInstructions = New Label()
        clbTags = New CheckedListBox()
        btnAdd = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblInstructions
        '
        lblInstructions.AutoSize = True
        lblInstructions.Font = New Font("Segoe UI", 9.0F)
        lblInstructions.Location = New Point(20, 20)
        lblInstructions.Name = "lblInstructions"
        lblInstructions.Size = New Size(240, 15)
        lblInstructions.TabIndex = 0
        lblInstructions.Tag = "WatchPickLblInstructions"
        lblInstructions.Text = "Select one or more Tags to add :"
        '
        ' clbTags
        '
        clbTags.CheckOnClick = True
        clbTags.Font = New Font("Segoe UI", 9.0F)
        clbTags.FormattingEnabled = True
        clbTags.Location = New Point(20, 45)
        clbTags.Name = "clbTags"
        clbTags.Size = New Size(360, 214)
        clbTags.TabIndex = 1
        '
        ' btnAdd
        '
        btnAdd.Font = New Font("Segoe UI", 9.0F)
        btnAdd.Location = New Point(215, 270)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(80, 32)
        btnAdd.TabIndex = 2
        btnAdd.Tag = "WatchPickBtnAdd"
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(300, 270)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(80, 32)
        btnCancel.TabIndex = 3
        btnCancel.Tag = "WatchPickBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' WatchTagPickerForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(400, 320)
        Controls.Add(lblInstructions)
        Controls.Add(clbTags)
        Controls.Add(btnAdd)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "WatchTagPickerForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "WatchPickFormTitle"
        Text = "Add Tag to Watch List"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblInstructions As Label
    Friend WithEvents clbTags As CheckedListBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnCancel As Button

End Class
