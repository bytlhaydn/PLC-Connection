<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignPLCForm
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
        lstPlcs = New ListBox()
        btnAssign = New Button()
        btnRemoveAssignment = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblInstructions
        '
        lblInstructions.AutoSize = True
        lblInstructions.Font = New Font("Segoe UI", 9.0F)
        lblInstructions.Location = New Point(20, 20)
        lblInstructions.Name = "lblInstructions"
        lblInstructions.Size = New Size(140, 15)
        lblInstructions.TabIndex = 0
        lblInstructions.Tag = "AssignPlcLblInstructions"
        lblInstructions.Text = "Select a PLC to assign :"
        '
        ' lstPlcs
        '
        lstPlcs.Font = New Font("Segoe UI", 9.0F)
        lstPlcs.FormattingEnabled = True
        lstPlcs.ItemHeight = 15
        lstPlcs.Location = New Point(20, 45)
        lstPlcs.Name = "lstPlcs"
        lstPlcs.Size = New Size(340, 154)
        lstPlcs.TabIndex = 1
        '
        ' btnAssign
        '
        btnAssign.Font = New Font("Segoe UI", 9.0F)
        btnAssign.Location = New Point(20, 215)
        btnAssign.Name = "btnAssign"
        btnAssign.Size = New Size(105, 32)
        btnAssign.TabIndex = 2
        btnAssign.Tag = "AssignPlcBtnAssign"
        btnAssign.Text = "Assign"
        btnAssign.UseVisualStyleBackColor = True
        '
        ' btnRemoveAssignment
        '
        btnRemoveAssignment.Font = New Font("Segoe UI", 9.0F)
        btnRemoveAssignment.Location = New Point(135, 215)
        btnRemoveAssignment.Name = "btnRemoveAssignment"
        btnRemoveAssignment.Size = New Size(140, 32)
        btnRemoveAssignment.TabIndex = 3
        btnRemoveAssignment.Tag = "AssignPlcBtnRemove"
        btnRemoveAssignment.Text = "Remove Assignment"
        btnRemoveAssignment.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(285, 215)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 32)
        btnCancel.TabIndex = 4
        btnCancel.Tag = "AssignPlcBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' AssignPLCForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(380, 267)
        Controls.Add(lblInstructions)
        Controls.Add(lstPlcs)
        Controls.Add(btnAssign)
        Controls.Add(btnRemoveAssignment)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "AssignPLCForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "AssignPlcFormTitle"
        Text = "Assign PLC"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblInstructions As Label
    Friend WithEvents lstPlcs As ListBox
    Friend WithEvents btnAssign As Button
    Friend WithEvents btnRemoveAssignment As Button
    Friend WithEvents btnCancel As Button

End Class
