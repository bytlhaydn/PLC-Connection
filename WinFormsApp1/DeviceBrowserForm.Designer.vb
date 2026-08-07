<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DeviceBrowserForm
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
        dgvDevices = New DataGridView()
        colDevName = New DataGridViewTextBoxColumn()
        colDevType = New DataGridViewTextBoxColumn()
        colDevOrderNumber = New DataGridViewTextBoxColumn()
        colDevFirmware = New DataGridViewTextBoxColumn()
        colDevIsPlc = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvDevices, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvDevices
        '
        dgvDevices.AllowUserToAddRows = False
        dgvDevices.AllowUserToDeleteRows = False
        dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDevices.BackgroundColor = Color.White
        dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDevices.Columns.AddRange(New DataGridViewColumn() {colDevName, colDevType, colDevOrderNumber, colDevFirmware, colDevIsPlc})
        dgvDevices.Dock = DockStyle.Fill
        dgvDevices.Location = New Point(0, 0)
        dgvDevices.MultiSelect = False
        dgvDevices.Name = "dgvDevices"
        dgvDevices.ReadOnly = True
        dgvDevices.RowHeadersVisible = False
        dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDevices.Size = New Size(800, 400)
        dgvDevices.TabIndex = 0
        '
        ' colDevName
        '
        colDevName.HeaderText = "Name"
        colDevName.Name = "colDevName"
        colDevName.ReadOnly = True
        colDevName.Tag = "DevBrowseColName"
        '
        ' colDevType
        '
        colDevType.HeaderText = "Type"
        colDevType.Name = "colDevType"
        colDevType.ReadOnly = True
        colDevType.Tag = "DevBrowseColType"
        '
        ' colDevOrderNumber
        '
        colDevOrderNumber.HeaderText = "Order Number"
        colDevOrderNumber.Name = "colDevOrderNumber"
        colDevOrderNumber.ReadOnly = True
        colDevOrderNumber.Tag = "DevBrowseColOrder"
        '
        ' colDevFirmware
        '
        colDevFirmware.HeaderText = "Firmware"
        colDevFirmware.Name = "colDevFirmware"
        colDevFirmware.ReadOnly = True
        colDevFirmware.Tag = "DevBrowseColFirmware"
        '
        ' colDevIsPlc
        '
        colDevIsPlc.HeaderText = "PLC"
        colDevIsPlc.Name = "colDevIsPlc"
        colDevIsPlc.ReadOnly = True
        colDevIsPlc.Tag = "DevBrowseColIsPlc"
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
        btnClose.Tag = "DevBrowseBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' DeviceBrowserForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(800, 450)
        Controls.Add(dgvDevices)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(600, 300)
        Name = "DeviceBrowserForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "DevBrowseFormTitle"
        Text = "Device Browser"
        CType(dgvDevices, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvDevices As DataGridView
    Friend WithEvents colDevName As DataGridViewTextBoxColumn
    Friend WithEvents colDevType As DataGridViewTextBoxColumn
    Friend WithEvents colDevOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents colDevFirmware As DataGridViewTextBoxColumn
    Friend WithEvents colDevIsPlc As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
