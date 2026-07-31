<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LogsControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvLogs = New DataGridView()
        colLogTime = New DataGridViewTextBoxColumn()
        colLogLevel = New DataGridViewTextBoxColumn()
        colLogSource = New DataGridViewTextBoxColumn()
        colLogMessage = New DataGridViewTextBoxColumn()
        grpTagHistory = New DataGridView()
        colHistoryTime = New DataGridViewTextBoxColumn()
        colHistoryTag = New DataGridViewTextBoxColumn()
        colHistoryOldValue = New DataGridViewTextBoxColumn()
        colHistoryNewValue = New DataGridViewTextBoxColumn()
        CType(dgvLogs, ComponentModel.ISupportInitialize).BeginInit()
        CType(grpTagHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' dgvLogs
        '
        dgvLogs.AllowUserToAddRows = False
        dgvLogs.AllowUserToDeleteRows = False
        dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLogs.Columns.AddRange(New DataGridViewColumn() {colLogTime, colLogLevel, colLogSource, colLogMessage})
        dgvLogs.Location = New Point(20, 20)
        dgvLogs.MultiSelect = False
        dgvLogs.Name = "dgvLogs"
        dgvLogs.ReadOnly = True
        dgvLogs.RowHeadersVisible = False
        dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLogs.Size = New Size(540, 700)
        dgvLogs.TabIndex = 14
        '
        ' colLogTime
        '
        colLogTime.HeaderText = "Time"
        colLogTime.Name = "colLogTime"
        colLogTime.ReadOnly = True
        '
        ' colLogLevel
        '
        colLogLevel.HeaderText = "Level"
        colLogLevel.Name = "colLogLevel"
        colLogLevel.ReadOnly = True
        '
        ' colLogSource
        '
        colLogSource.HeaderText = "Source"
        colLogSource.Name = "colLogSource"
        colLogSource.ReadOnly = True
        '
        ' colLogMessage
        '
        colLogMessage.HeaderText = "Message"
        colLogMessage.Name = "colLogMessage"
        colLogMessage.ReadOnly = True
        '
        ' grpTagHistory
        ' 
        grpTagHistory.AllowUserToAddRows = False
        grpTagHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grpTagHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        grpTagHistory.Columns.AddRange(New DataGridViewColumn() {colHistoryTime, colHistoryTag, colHistoryOldValue, colHistoryNewValue})
        grpTagHistory.Location = New Point(578, 112)
        grpTagHistory.Name = "grpTagHistory"
        grpTagHistory.Size = New Size(534, 399)
        grpTagHistory.TabIndex = 20
        ' 
        ' colHistoryTime
        ' 
        colHistoryTime.HeaderText = "Time"
        colHistoryTime.Name = "colHistoryTime"
        ' 
        ' colHistoryTag
        ' 
        colHistoryTag.HeaderText = "Tag"
        colHistoryTag.Name = "colHistoryTag"
        ' 
        ' colHistoryOldValue
        ' 
        colHistoryOldValue.HeaderText = "Old Value"
        colHistoryOldValue.Name = "colHistoryOldValue"
        ' 
        ' colHistoryNewValue
        ' 
        colHistoryNewValue.HeaderText = "New Value"
        colHistoryNewValue.Name = "colHistoryNewValue"
        ' 
        ' LogsControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(grpTagHistory)
        Controls.Add(dgvLogs)
        Name = "LogsControl"
        Size = New Size(1614, 760)
        CType(dgvLogs, ComponentModel.ISupportInitialize).EndInit()
        CType(grpTagHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvLogs As DataGridView
    Friend WithEvents colLogTime As DataGridViewTextBoxColumn
    Friend WithEvents colLogLevel As DataGridViewTextBoxColumn
    Friend WithEvents colLogSource As DataGridViewTextBoxColumn
    Friend WithEvents colLogMessage As DataGridViewTextBoxColumn
    Friend WithEvents grpTagHistory As DataGridView
    Friend WithEvents colHistoryTime As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryTag As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryOldValue As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryNewValue As DataGridViewTextBoxColumn

End Class
