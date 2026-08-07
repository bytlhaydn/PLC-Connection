<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataBlockBrowserForm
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
        dgvDataBlocks = New DataGridView()
        colDbName = New DataGridViewTextBoxColumn()
        colDbNumber = New DataGridViewTextBoxColumn()
        colDbType = New DataGridViewTextBoxColumn()
        colDbIsInstance = New DataGridViewTextBoxColumn()
        colDbIsSystem = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvDataBlocks, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvDataBlocks
        '
        dgvDataBlocks.AllowUserToAddRows = False
        dgvDataBlocks.AllowUserToDeleteRows = False
        dgvDataBlocks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDataBlocks.BackgroundColor = Color.White
        dgvDataBlocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDataBlocks.Columns.AddRange(New DataGridViewColumn() {colDbName, colDbNumber, colDbType, colDbIsInstance, colDbIsSystem})
        dgvDataBlocks.Dock = DockStyle.Fill
        dgvDataBlocks.Location = New Point(0, 0)
        dgvDataBlocks.MultiSelect = False
        dgvDataBlocks.Name = "dgvDataBlocks"
        dgvDataBlocks.ReadOnly = True
        dgvDataBlocks.RowHeadersVisible = False
        dgvDataBlocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDataBlocks.Size = New Size(800, 400)
        dgvDataBlocks.TabIndex = 0
        '
        ' colDbName
        '
        colDbName.HeaderText = "Name"
        colDbName.Name = "colDbName"
        colDbName.ReadOnly = True
        colDbName.Tag = "DbBrowseColName"
        '
        ' colDbNumber
        '
        colDbNumber.HeaderText = "Number"
        colDbNumber.Name = "colDbNumber"
        colDbNumber.ReadOnly = True
        colDbNumber.Tag = "DbBrowseColNumber"
        '
        ' colDbType
        '
        colDbType.HeaderText = "Type"
        colDbType.Name = "colDbType"
        colDbType.ReadOnly = True
        colDbType.Tag = "DbBrowseColType"
        '
        ' colDbIsInstance
        '
        colDbIsInstance.HeaderText = "Instance DB"
        colDbIsInstance.Name = "colDbIsInstance"
        colDbIsInstance.ReadOnly = True
        colDbIsInstance.Tag = "DbBrowseColInstance"
        '
        ' colDbIsSystem
        '
        colDbIsSystem.HeaderText = "System DB"
        colDbIsSystem.Name = "colDbIsSystem"
        colDbIsSystem.ReadOnly = True
        colDbIsSystem.Tag = "DbBrowseColSystem"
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
        btnClose.Tag = "DbBrowseBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' DataBlockBrowserForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(800, 450)
        Controls.Add(dgvDataBlocks)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(600, 300)
        Name = "DataBlockBrowserForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "DbBrowseFormTitle"
        Text = "Data Block Browser"
        CType(dgvDataBlocks, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvDataBlocks As DataGridView
    Friend WithEvents colDbName As DataGridViewTextBoxColumn
    Friend WithEvents colDbNumber As DataGridViewTextBoxColumn
    Friend WithEvents colDbType As DataGridViewTextBoxColumn
    Friend WithEvents colDbIsInstance As DataGridViewTextBoxColumn
    Friend WithEvents colDbIsSystem As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
