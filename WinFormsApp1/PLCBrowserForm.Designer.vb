<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCBrowserForm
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
        dgvPlcs = New DataGridView()
        colPlcName = New DataGridViewTextBoxColumn()
        colPlcDeviceName = New DataGridViewTextBoxColumn()
        colPlcCpuType = New DataGridViewTextBoxColumn()
        colPlcOrderNumber = New DataGridViewTextBoxColumn()
        colPlcFirmware = New DataGridViewTextBoxColumn()
        colPlcSelected = New DataGridViewTextBoxColumn()
        pnlBottom = New Panel()
        btnClose = New Button()
        CType(dgvPlcs, ComponentModel.ISupportInitialize).BeginInit()
        pnlBottom.SuspendLayout()
        SuspendLayout()
        '
        ' dgvPlcs
        '
        dgvPlcs.AllowUserToAddRows = False
        dgvPlcs.AllowUserToDeleteRows = False
        dgvPlcs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPlcs.BackgroundColor = Color.White
        dgvPlcs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPlcs.Columns.AddRange(New DataGridViewColumn() {colPlcName, colPlcDeviceName, colPlcCpuType, colPlcOrderNumber, colPlcFirmware, colPlcSelected})
        dgvPlcs.Dock = DockStyle.Fill
        dgvPlcs.Location = New Point(0, 0)
        dgvPlcs.MultiSelect = False
        dgvPlcs.Name = "dgvPlcs"
        dgvPlcs.ReadOnly = True
        dgvPlcs.RowHeadersVisible = False
        dgvPlcs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPlcs.Size = New Size(800, 400)
        dgvPlcs.TabIndex = 0
        '
        ' colPlcName
        '
        colPlcName.HeaderText = "PLC Name"
        colPlcName.Name = "colPlcName"
        colPlcName.ReadOnly = True
        colPlcName.Tag = "PlcBrowseColName"
        '
        ' colPlcDeviceName
        '
        colPlcDeviceName.HeaderText = "Device Name"
        colPlcDeviceName.Name = "colPlcDeviceName"
        colPlcDeviceName.ReadOnly = True
        colPlcDeviceName.Tag = "PlcBrowseColDevice"
        '
        ' colPlcCpuType
        '
        colPlcCpuType.HeaderText = "CPU Type"
        colPlcCpuType.Name = "colPlcCpuType"
        colPlcCpuType.ReadOnly = True
        colPlcCpuType.Tag = "PlcBrowseColCpuType"
        '
        ' colPlcOrderNumber
        '
        colPlcOrderNumber.HeaderText = "Order Number"
        colPlcOrderNumber.Name = "colPlcOrderNumber"
        colPlcOrderNumber.ReadOnly = True
        colPlcOrderNumber.Tag = "PlcBrowseColOrder"
        '
        ' colPlcFirmware
        '
        colPlcFirmware.HeaderText = "Firmware"
        colPlcFirmware.Name = "colPlcFirmware"
        colPlcFirmware.ReadOnly = True
        colPlcFirmware.Tag = "PlcBrowseColFirmware"
        '
        ' colPlcSelected
        '
        colPlcSelected.HeaderText = "Selected"
        colPlcSelected.Name = "colPlcSelected"
        colPlcSelected.ReadOnly = True
        colPlcSelected.Tag = "PlcBrowseColSelected"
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
        btnClose.Tag = "PlcBrowseBtnClose"
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        '
        ' PLCBrowserForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(800, 450)
        Controls.Add(dgvPlcs)
        Controls.Add(pnlBottom)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(600, 300)
        Name = "PLCBrowserForm"
        StartPosition = FormStartPosition.CenterParent
        Tag = "PlcBrowseFormTitle"
        Text = "PLC Browser"
        CType(dgvPlcs, ComponentModel.ISupportInitialize).EndInit()
        pnlBottom.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvPlcs As DataGridView
    Friend WithEvents colPlcName As DataGridViewTextBoxColumn
    Friend WithEvents colPlcDeviceName As DataGridViewTextBoxColumn
    Friend WithEvents colPlcCpuType As DataGridViewTextBoxColumn
    Friend WithEvents colPlcOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents colPlcFirmware As DataGridViewTextBoxColumn
    Friend WithEvents colPlcSelected As DataGridViewTextBoxColumn
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnClose As Button

End Class
