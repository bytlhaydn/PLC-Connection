<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ValidationResultsForm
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
        dgvErrors = New DataGridView()
        colErrTagName = New DataGridViewTextBoxColumn()
        colErrAddress = New DataGridViewTextBoxColumn()
        colErrMessage = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvErrors, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvErrors
        '
        dgvErrors.AllowUserToAddRows = False
        dgvErrors.AllowUserToDeleteRows = False
        dgvErrors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvErrors.BackgroundColor = Color.White
        dgvErrors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvErrors.Columns.AddRange(New DataGridViewColumn() {colErrTagName, colErrAddress, colErrMessage})
        dgvErrors.Dock = DockStyle.Fill
        dgvErrors.Location = New Point(0, 0)
        dgvErrors.MultiSelect = False
        dgvErrors.Name = "dgvErrors"
        dgvErrors.ReadOnly = True
        dgvErrors.RowHeadersVisible = False
        dgvErrors.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvErrors.Size = New Size(700, 350)
        dgvErrors.TabIndex = 0
        '
        ' colErrTagName
        '
        colErrTagName.HeaderText = "Tag Name"
        colErrTagName.Name = "colErrTagName"
        colErrTagName.ReadOnly = True
        colErrTagName.Tag = "ValResultsColName"
        '
        ' colErrAddress
        '
        colErrAddress.HeaderText = "Address"
        colErrAddress.Name = "colErrAddress"
        colErrAddress.ReadOnly = True
        colErrAddress.Tag = "ValResultsColAddress"
        '
        ' colErrMessage
        '
        colErrMessage.HeaderText = "Error"
        colErrMessage.Name = "colErrMessage"
        colErrMessage.ReadOnly = True
        colErrMessage.Tag = "ValResultsColError"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 350)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(700, 50)
        pnlBottom.TabIndex = 1
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(580, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 0
        btnClose.Tag = "ValResultsBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' ValidationResultsForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(700, 400)
        Controls.Add(dgvErrors)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(500, 300)
        Name = "ValidationResultsForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "ValResultsFormTitle"
        Text = "Validation Results"
        CType(dgvErrors, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvErrors As DataGridView
    Friend WithEvents colErrTagName As DataGridViewTextBoxColumn
    Friend WithEvents colErrAddress As DataGridViewTextBoxColumn
    Friend WithEvents colErrMessage As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
