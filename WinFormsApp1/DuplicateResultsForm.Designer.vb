<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DuplicateResultsForm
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
        dgvDuplicates = New DataGridView()
        colDupType = New DataGridViewTextBoxColumn()
        colDupTagName = New DataGridViewTextBoxColumn()
        colDupAddress = New DataGridViewTextBoxColumn()
        colDupOccurrences = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvDuplicates, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvDuplicates
        '
        dgvDuplicates.AllowUserToAddRows = False
        dgvDuplicates.AllowUserToDeleteRows = False
        dgvDuplicates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDuplicates.BackgroundColor = Color.White
        dgvDuplicates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDuplicates.Columns.AddRange(New DataGridViewColumn() {colDupType, colDupTagName, colDupAddress, colDupOccurrences})
        dgvDuplicates.Dock = DockStyle.Fill
        dgvDuplicates.Location = New Point(0, 0)
        dgvDuplicates.MultiSelect = False
        dgvDuplicates.Name = "dgvDuplicates"
        dgvDuplicates.ReadOnly = True
        dgvDuplicates.RowHeadersVisible = False
        dgvDuplicates.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDuplicates.Size = New Size(700, 350)
        dgvDuplicates.TabIndex = 0
        '
        ' colDupType
        '
        colDupType.HeaderText = "Type"
        colDupType.Name = "colDupType"
        colDupType.ReadOnly = True
        colDupType.Tag = "DupResultsColType"
        '
        ' colDupTagName
        '
        colDupTagName.HeaderText = "Tag Name"
        colDupTagName.Name = "colDupTagName"
        colDupTagName.ReadOnly = True
        colDupTagName.Tag = "DupResultsColName"
        '
        ' colDupAddress
        '
        colDupAddress.HeaderText = "Address"
        colDupAddress.Name = "colDupAddress"
        colDupAddress.ReadOnly = True
        colDupAddress.Tag = "DupResultsColAddress"
        '
        ' colDupOccurrences
        '
        colDupOccurrences.HeaderText = "Occurrences"
        colDupOccurrences.Name = "colDupOccurrences"
        colDupOccurrences.ReadOnly = True
        colDupOccurrences.Tag = "DupResultsColOccurrences"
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
        btnClose.Tag = "DupResultsBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' DuplicateResultsForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(700, 400)
        Controls.Add(dgvDuplicates)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(500, 300)
        Name = "DuplicateResultsForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "DupResultsFormTitle"
        Text = "Duplicate Tags"
        CType(dgvDuplicates, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvDuplicates As DataGridView
    Friend WithEvents colDupType As DataGridViewTextBoxColumn
    Friend WithEvents colDupTagName As DataGridViewTextBoxColumn
    Friend WithEvents colDupAddress As DataGridViewTextBoxColumn
    Friend WithEvents colDupOccurrences As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
