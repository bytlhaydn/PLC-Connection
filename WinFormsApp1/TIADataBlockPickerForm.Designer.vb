<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TIADataBlockPickerForm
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
        lstDataBlocks = New ListBox()
        btnImport = New Button()
        btnCancel = New Button()
        SuspendLayout()
        '
        ' lblInstructions
        '
        lblInstructions.AutoSize = True
        lblInstructions.Font = New Font("Segoe UI", 9.0F)
        lblInstructions.Location = New Point(20, 20)
        lblInstructions.Name = "lblInstructions"
        lblInstructions.Size = New Size(220, 15)
        lblInstructions.TabIndex = 0
        lblInstructions.Tag = "TiaDbPickerLblInstructions"
        lblInstructions.Text = "Select a Data Block to import :"
        '
        ' lstDataBlocks
        '
        lstDataBlocks.Font = New Font("Segoe UI", 9.0F)
        lstDataBlocks.FormattingEnabled = True
        lstDataBlocks.ItemHeight = 15
        lstDataBlocks.Location = New Point(20, 45)
        lstDataBlocks.Name = "lstDataBlocks"
        lstDataBlocks.Size = New Size(340, 244)
        lstDataBlocks.TabIndex = 1
        '
        ' btnImport
        '
        btnImport.Font = New Font("Segoe UI", 9.0F)
        btnImport.Location = New Point(150, 305)
        btnImport.Name = "btnImport"
        btnImport.Size = New Size(105, 32)
        btnImport.TabIndex = 2
        btnImport.Tag = "TiaDbPickerBtnImport"
        btnImport.Text = "Import"
        btnImport.UseVisualStyleBackColor = True
        '
        ' btnCancel
        '
        btnCancel.Font = New Font("Segoe UI", 9.0F)
        btnCancel.Location = New Point(265, 305)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(95, 32)
        btnCancel.TabIndex = 3
        btnCancel.Tag = "TiaDbPickerBtnCancel"
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' TIADataBlockPickerForm
        '
        AcceptButton = btnImport
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        CancelButton = btnCancel
        ClientSize = New Size(380, 357)
        Controls.Add(lblInstructions)
        Controls.Add(lstDataBlocks)
        Controls.Add(btnImport)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "TIADataBlockPickerForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "TiaDbPickerFormTitle"
        Text = "Select Data Block"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblInstructions As Label
    Friend WithEvents lstDataBlocks As ListBox
    Friend WithEvents btnImport As Button
    Friend WithEvents btnCancel As Button

End Class
