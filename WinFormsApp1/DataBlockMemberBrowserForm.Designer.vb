<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataBlockMemberBrowserForm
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
        dgvMembers = New DataGridView()
        colMemberDataBlock = New DataGridViewTextBoxColumn()
        colMemberName = New DataGridViewTextBoxColumn()
        colMemberDataType = New DataGridViewTextBoxColumn()
        colMemberOffset = New DataGridViewTextBoxColumn()
        colMemberComment = New DataGridViewTextBoxColumn()
        colMemberIsArray = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvMembers, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvMembers
        '
        dgvMembers.AllowUserToAddRows = False
        dgvMembers.AllowUserToDeleteRows = False
        dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMembers.BackgroundColor = Color.White
        dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMembers.Columns.AddRange(New DataGridViewColumn() {colMemberDataBlock, colMemberName, colMemberDataType, colMemberOffset, colMemberComment, colMemberIsArray})
        dgvMembers.Dock = DockStyle.Fill
        dgvMembers.Location = New Point(0, 0)
        dgvMembers.MultiSelect = False
        dgvMembers.Name = "dgvMembers"
        dgvMembers.ReadOnly = True
        dgvMembers.RowHeadersVisible = False
        dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMembers.Size = New Size(1000, 500)
        dgvMembers.TabIndex = 0
        '
        ' colMemberDataBlock
        '
        colMemberDataBlock.HeaderText = "Data Block"
        colMemberDataBlock.Name = "colMemberDataBlock"
        colMemberDataBlock.ReadOnly = True
        colMemberDataBlock.Tag = "DbMemBrowseColBlock"
        '
        ' colMemberName
        '
        colMemberName.HeaderText = "Member"
        colMemberName.Name = "colMemberName"
        colMemberName.ReadOnly = True
        colMemberName.Tag = "DbMemBrowseColName"
        '
        ' colMemberDataType
        '
        colMemberDataType.HeaderText = "Data Type"
        colMemberDataType.Name = "colMemberDataType"
        colMemberDataType.ReadOnly = True
        colMemberDataType.Tag = "DbMemBrowseColDataType"
        '
        ' colMemberOffset
        '
        colMemberOffset.HeaderText = "Offset"
        colMemberOffset.Name = "colMemberOffset"
        colMemberOffset.ReadOnly = True
        colMemberOffset.Tag = "DbMemBrowseColOffset"
        '
        ' colMemberComment
        '
        colMemberComment.HeaderText = "Comment"
        colMemberComment.Name = "colMemberComment"
        colMemberComment.ReadOnly = True
        colMemberComment.Tag = "DbMemBrowseColComment"
        '
        ' colMemberIsArray
        '
        colMemberIsArray.HeaderText = "Array"
        colMemberIsArray.Name = "colMemberIsArray"
        colMemberIsArray.ReadOnly = True
        colMemberIsArray.Tag = "DbMemBrowseColArray"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 500)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(1000, 50)
        pnlBottom.TabIndex = 1
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(880, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 0
        btnClose.Tag = "DbMemBrowseBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' DataBlockMemberBrowserForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1000, 550)
        Controls.Add(dgvMembers)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(700, 350)
        Name = "DataBlockMemberBrowserForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "DbMemBrowseFormTitle"
        Text = "Data Block Member Browser"
        CType(dgvMembers, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvMembers As DataGridView
    Friend WithEvents colMemberDataBlock As DataGridViewTextBoxColumn
    Friend WithEvents colMemberName As DataGridViewTextBoxColumn
    Friend WithEvents colMemberDataType As DataGridViewTextBoxColumn
    Friend WithEvents colMemberOffset As DataGridViewTextBoxColumn
    Friend WithEvents colMemberComment As DataGridViewTextBoxColumn
    Friend WithEvents colMemberIsArray As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
