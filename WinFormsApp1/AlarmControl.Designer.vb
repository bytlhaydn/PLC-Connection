<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmControl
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
        dgvAlarms = New DataGridView()
        colTime = New DataGridViewTextBoxColumn()
        colSeverity = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colOld = New DataGridViewTextBoxColumn()
        colNew = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        CType(dgvAlarms, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvAlarms
        ' 
        dgvAlarms.AllowUserToAddRows = False
        dgvAlarms.AllowUserToDeleteRows = False
        dgvAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAlarms.Columns.AddRange(New DataGridViewColumn() {colTime, colSeverity, colTag, colOld, colNew, colStatus})
        dgvAlarms.Location = New Point(614, 296)
        dgvAlarms.MultiSelect = False
        dgvAlarms.Name = "dgvAlarms"
        dgvAlarms.ReadOnly = True
        dgvAlarms.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarms.Size = New Size(429, 166)
        dgvAlarms.TabIndex = 15
        ' 
        ' colTime
        ' 
        colTime.HeaderText = "Time"
        colTime.Name = "colTime"
        colTime.ReadOnly = True
        ' 
        ' colSeverity
        ' 
        colSeverity.HeaderText = "Severity"
        colSeverity.Name = "colSeverity"
        colSeverity.ReadOnly = True
        ' 
        ' colTag
        ' 
        colTag.HeaderText = "Tag"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        ' 
        ' colOld
        ' 
        colOld.HeaderText = "Old Value"
        colOld.Name = "colOld"
        colOld.ReadOnly = True
        ' 
        ' colNew
        ' 
        colNew.HeaderText = "New Value"
        colNew.Name = "colNew"
        colNew.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' AlarmControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(dgvAlarms)
        Name = "AlarmControl"
        Size = New Size(1656, 759)
        CType(dgvAlarms, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvAlarms As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colOld As DataGridViewTextBoxColumn
    Friend WithEvents colNew As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn

End Class
