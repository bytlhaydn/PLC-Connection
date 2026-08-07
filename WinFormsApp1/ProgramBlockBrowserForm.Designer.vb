<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProgramBlockBrowserForm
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
        dgvBlocks = New DataGridView()
        colBlockName = New DataGridViewTextBoxColumn()
        colBlockType = New DataGridViewTextBoxColumn()
        colBlockLanguage = New DataGridViewTextBoxColumn()
        colBlockIsSystem = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvBlocks, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvBlocks
        '
        dgvBlocks.AllowUserToAddRows = False
        dgvBlocks.AllowUserToDeleteRows = False
        dgvBlocks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBlocks.BackgroundColor = Color.White
        dgvBlocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBlocks.Columns.AddRange(New DataGridViewColumn() {colBlockName, colBlockType, colBlockLanguage, colBlockIsSystem})
        dgvBlocks.Dock = DockStyle.Fill
        dgvBlocks.Location = New Point(0, 0)
        dgvBlocks.MultiSelect = False
        dgvBlocks.Name = "dgvBlocks"
        dgvBlocks.ReadOnly = True
        dgvBlocks.RowHeadersVisible = False
        dgvBlocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBlocks.Size = New Size(800, 400)
        dgvBlocks.TabIndex = 0
        '
        ' colBlockName
        '
        colBlockName.HeaderText = "Name"
        colBlockName.Name = "colBlockName"
        colBlockName.ReadOnly = True
        colBlockName.Tag = "ProgBrowseColName"
        '
        ' colBlockType
        '
        colBlockType.HeaderText = "Block Type"
        colBlockType.Name = "colBlockType"
        colBlockType.ReadOnly = True
        colBlockType.Tag = "ProgBrowseColType"
        '
        ' colBlockLanguage
        '
        colBlockLanguage.HeaderText = "Language"
        colBlockLanguage.Name = "colBlockLanguage"
        colBlockLanguage.ReadOnly = True
        colBlockLanguage.Tag = "ProgBrowseColLanguage"
        '
        ' colBlockIsSystem
        '
        colBlockIsSystem.HeaderText = "System Block"
        colBlockIsSystem.Name = "colBlockIsSystem"
        colBlockIsSystem.ReadOnly = True
        colBlockIsSystem.Tag = "ProgBrowseColSystem"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 400)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(800, 50)
        pnlBottom.TabIndex = 1
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(680, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 0
        btnClose.Tag = "ProgBrowseBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' ProgramBlockBrowserForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(800, 450)
        Controls.Add(dgvBlocks)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(600, 300)
        Name = "ProgramBlockBrowserForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "ProgBrowseFormTitle"
        Text = "Program Block Browser"
        CType(dgvBlocks, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvBlocks As DataGridView
    Friend WithEvents colBlockName As DataGridViewTextBoxColumn
    Friend WithEvents colBlockType As DataGridViewTextBoxColumn
    Friend WithEvents colBlockLanguage As DataGridViewTextBoxColumn
    Friend WithEvents colBlockIsSystem As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
