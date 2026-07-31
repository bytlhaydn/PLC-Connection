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
        colStatus = New DataGridViewTextBoxColumn()
        colTag = New DataGridViewTextBoxColumn()
        colDescription = New DataGridViewTextBoxColumn()
        colOld = New DataGridViewTextBoxColumn()
        colNew = New DataGridViewTextBoxColumn()
        lblActiveAlarmCountTitle = New Label()
        lblActiveAlarmCountValue = New Label()
        lblLastAlarmTimeTitle = New Label()
        lblLastAlarmTimeValue = New Label()
        CType(dgvAlarms, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' lblActiveAlarmCountTitle
        '
        lblActiveAlarmCountTitle.AutoSize = True
        lblActiveAlarmCountTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblActiveAlarmCountTitle.Location = New Point(20, 20)
        lblActiveAlarmCountTitle.Name = "lblActiveAlarmCountTitle"
        lblActiveAlarmCountTitle.Size = New Size(130, 19)
        lblActiveAlarmCountTitle.TabIndex = 0
        lblActiveAlarmCountTitle.Text = "Active Alarms :"
        '
        ' lblActiveAlarmCountValue
        '
        lblActiveAlarmCountValue.AutoSize = True
        lblActiveAlarmCountValue.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblActiveAlarmCountValue.ForeColor = Color.Green
        lblActiveAlarmCountValue.Location = New Point(150, 20)
        lblActiveAlarmCountValue.Name = "lblActiveAlarmCountValue"
        lblActiveAlarmCountValue.Size = New Size(15, 19)
        lblActiveAlarmCountValue.TabIndex = 1
        lblActiveAlarmCountValue.Text = "0"
        '
        ' lblLastAlarmTimeTitle
        '
        lblLastAlarmTimeTitle.AutoSize = True
        lblLastAlarmTimeTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblLastAlarmTimeTitle.Location = New Point(300, 20)
        lblLastAlarmTimeTitle.Name = "lblLastAlarmTimeTitle"
        lblLastAlarmTimeTitle.Size = New Size(130, 19)
        lblLastAlarmTimeTitle.TabIndex = 2
        lblLastAlarmTimeTitle.Text = "Last Alarm Time :"
        '
        ' lblLastAlarmTimeValue
        '
        lblLastAlarmTimeValue.AutoSize = True
        lblLastAlarmTimeValue.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblLastAlarmTimeValue.Location = New Point(440, 20)
        lblLastAlarmTimeValue.Name = "lblLastAlarmTimeValue"
        lblLastAlarmTimeValue.Size = New Size(21, 19)
        lblLastAlarmTimeValue.TabIndex = 3
        lblLastAlarmTimeValue.Text = "--"
        '
        ' dgvAlarms
        '
        dgvAlarms.AllowUserToAddRows = False
        dgvAlarms.AllowUserToDeleteRows = False
        dgvAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAlarms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAlarms.Columns.AddRange(New DataGridViewColumn() {colTime, colSeverity, colStatus, colTag, colDescription, colOld, colNew})
        dgvAlarms.Location = New Point(20, 60)
        dgvAlarms.MultiSelect = False
        dgvAlarms.Name = "dgvAlarms"
        dgvAlarms.ReadOnly = True
        dgvAlarms.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlarms.Size = New Size(1600, 650)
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
        ' colStatus
        '
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        '
        ' colTag
        '
        colTag.HeaderText = "Tag Name"
        colTag.Name = "colTag"
        colTag.ReadOnly = True
        '
        ' colDescription
        '
        colDescription.HeaderText = "Description"
        colDescription.Name = "colDescription"
        colDescription.ReadOnly = True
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
        ' AlarmControl
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(lblActiveAlarmCountTitle)
        Controls.Add(lblActiveAlarmCountValue)
        Controls.Add(lblLastAlarmTimeTitle)
        Controls.Add(lblLastAlarmTimeValue)
        Controls.Add(dgvAlarms)
        Name = "AlarmControl"
        Size = New Size(1656, 759)
        CType(dgvAlarms, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvAlarms As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colSeverity As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTag As DataGridViewTextBoxColumn
    Friend WithEvents colDescription As DataGridViewTextBoxColumn
    Friend WithEvents colOld As DataGridViewTextBoxColumn
    Friend WithEvents colNew As DataGridViewTextBoxColumn
    Friend WithEvents lblActiveAlarmCountTitle As Label
    Friend WithEvents lblActiveAlarmCountValue As Label
    Friend WithEvents lblLastAlarmTimeTitle As Label
    Friend WithEvents lblLastAlarmTimeValue As Label

End Class
