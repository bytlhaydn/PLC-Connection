<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddressAnalysisForm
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
        dgvAreas = New DataGridView()
        colAreaName = New DataGridViewTextBoxColumn()
        colAreaCount = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvAreas, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvAreas
        '
        dgvAreas.AllowUserToAddRows = False
        dgvAreas.AllowUserToDeleteRows = False
        dgvAreas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAreas.BackgroundColor = Color.White
        dgvAreas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAreas.Columns.AddRange(New DataGridViewColumn() {colAreaName, colAreaCount})
        dgvAreas.Dock = DockStyle.Fill
        dgvAreas.Location = New Point(0, 0)
        dgvAreas.MultiSelect = False
        dgvAreas.Name = "dgvAreas"
        dgvAreas.ReadOnly = True
        dgvAreas.RowHeadersVisible = False
        dgvAreas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAreas.Size = New Size(400, 350)
        dgvAreas.TabIndex = 0
        '
        ' colAreaName
        '
        colAreaName.HeaderText = "Area"
        colAreaName.Name = "colAreaName"
        colAreaName.ReadOnly = True
        colAreaName.Tag = "AddrAnalysisColArea"
        '
        ' colAreaCount
        '
        colAreaCount.HeaderText = "Count"
        colAreaCount.Name = "colAreaCount"
        colAreaCount.ReadOnly = True
        colAreaCount.Tag = "AddrAnalysisColCount"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 350)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(400, 50)
        pnlBottom.TabIndex = 1
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(280, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 0
        btnClose.Tag = "AddrAnalysisBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' AddressAnalysisForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(400, 400)
        Controls.Add(dgvAreas)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(320, 260)
        Name = "AddressAnalysisForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "AddrAnalysisFormTitle"
        Text = "Address Analysis"
        CType(dgvAreas, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvAreas As DataGridView
    Friend WithEvents colAreaName As DataGridViewTextBoxColumn
    Friend WithEvents colAreaCount As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
