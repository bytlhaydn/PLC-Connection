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
        grpLogs = New ListBox()
        grpTagHistory = New DataGridView()
        colHistoryTime = New DataGridViewTextBoxColumn()
        colHistoryTag = New DataGridViewTextBoxColumn()
        colHistoryOldValue = New DataGridViewTextBoxColumn()
        colHistoryNewValue = New DataGridViewTextBoxColumn()
        CType(grpTagHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpLogs
        ' 
        grpLogs.FormattingEnabled = True
        grpLogs.HorizontalScrollbar = True
        grpLogs.Location = New Point(227, 102)
        grpLogs.Name = "grpLogs"
        grpLogs.Size = New Size(345, 424)
        grpLogs.TabIndex = 14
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
        Controls.Add(grpLogs)
        Name = "LogsControl"
        Size = New Size(1614, 760)
        CType(grpTagHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpLogs As ListBox
    Friend WithEvents grpTagHistory As DataGridView
    Friend WithEvents colHistoryTime As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryTag As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryOldValue As DataGridViewTextBoxColumn
    Friend WithEvents colHistoryNewValue As DataGridViewTextBoxColumn

End Class
