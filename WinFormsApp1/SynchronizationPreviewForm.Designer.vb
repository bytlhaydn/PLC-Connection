<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SynchronizationPreviewForm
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
        dgvEntries = New DataGridView()
        colSyncTagName = New DataGridViewTextBoxColumn()
        colSyncAddress = New DataGridViewTextBoxColumn()
        colSyncStatus = New DataGridViewTextBoxColumn()
        colSyncDescription = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvEntries, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvEntries
        '
        dgvEntries.AllowUserToAddRows = False
        dgvEntries.AllowUserToDeleteRows = False
        dgvEntries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvEntries.BackgroundColor = Color.White
        dgvEntries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEntries.Columns.AddRange(New DataGridViewColumn() {colSyncTagName, colSyncAddress, colSyncStatus, colSyncDescription})
        dgvEntries.Dock = DockStyle.Fill
        dgvEntries.Location = New Point(0, 0)
        dgvEntries.MultiSelect = False
        dgvEntries.Name = "dgvEntries"
        dgvEntries.ReadOnly = True
        dgvEntries.RowHeadersVisible = False
        dgvEntries.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEntries.Size = New Size(900, 500)
        dgvEntries.TabIndex = 0
        '
        ' colSyncTagName
        '
        colSyncTagName.HeaderText = "Tag Name"
        colSyncTagName.Name = "colSyncTagName"
        colSyncTagName.ReadOnly = True
        colSyncTagName.Tag = "SyncPreviewColName"
        '
        ' colSyncAddress
        '
        colSyncAddress.HeaderText = "Address"
        colSyncAddress.Name = "colSyncAddress"
        colSyncAddress.ReadOnly = True
        colSyncAddress.Tag = "SyncPreviewColAddress"
        '
        ' colSyncStatus
        '
        colSyncStatus.HeaderText = "Status"
        colSyncStatus.Name = "colSyncStatus"
        colSyncStatus.ReadOnly = True
        colSyncStatus.Tag = "SyncPreviewColStatus"
        '
        ' colSyncDescription
        '
        colSyncDescription.HeaderText = "Description"
        colSyncDescription.Name = "colSyncDescription"
        colSyncDescription.ReadOnly = True
        colSyncDescription.Tag = "SyncPreviewColDesc"
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.WhiteSmoke
        pnlBottom.Controls.Add(btnClose)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 500)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(900, 50)
        pnlBottom.TabIndex = 1
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Font = New Font("Segoe UI", 9.0F)
        btnClose.Location = New Point(780, 9)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 32)
        btnClose.TabIndex = 0
        btnClose.Tag = "SyncPreviewBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' SynchronizationPreviewForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(900, 550)
        Controls.Add(dgvEntries)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(650, 350)
        Name = "SynchronizationPreviewForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "SyncPreviewFormTitle"
        Text = "Synchronization Preview"
        CType(dgvEntries, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvEntries As DataGridView
    Friend WithEvents colSyncTagName As DataGridViewTextBoxColumn
    Friend WithEvents colSyncAddress As DataGridViewTextBoxColumn
    Friend WithEvents colSyncStatus As DataGridViewTextBoxColumn
    Friend WithEvents colSyncDescription As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
