<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsControl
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
        grpConnectionSettings = New GroupBox()
        btnConnect = New Button()
        txtSlot = New TextBox()
        txtRack = New TextBox()
        lblSlot = New Label()
        txtIP = New TextBox()
        btnDisconnect = New Button()
        lblRack = New Label()
        lblIP = New Label()
        grpConnectionSettings.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpConnectionSettings
        ' 
        grpConnectionSettings.Controls.Add(btnConnect)
        grpConnectionSettings.Controls.Add(txtSlot)
        grpConnectionSettings.Controls.Add(txtRack)
        grpConnectionSettings.Controls.Add(lblSlot)
        grpConnectionSettings.Controls.Add(txtIP)
        grpConnectionSettings.Controls.Add(btnDisconnect)
        grpConnectionSettings.Controls.Add(lblRack)
        grpConnectionSettings.Controls.Add(lblIP)
        grpConnectionSettings.Location = New Point(698, 105)
        grpConnectionSettings.Name = "grpConnectionSettings"
        grpConnectionSettings.Size = New Size(218, 241)
        grpConnectionSettings.TabIndex = 11
        grpConnectionSettings.TabStop = False
        grpConnectionSettings.Text = "Connection Settings"
        ' 
        ' btnConnect
        ' 
        btnConnect.Location = New Point(6, 167)
        btnConnect.Name = "btnConnect"
        btnConnect.Size = New Size(75, 23)
        btnConnect.TabIndex = 1
        btnConnect.Text = "Connect"
        btnConnect.UseVisualStyleBackColor = True
        ' 
        ' txtSlot
        ' 
        txtSlot.Location = New Point(89, 111)
        txtSlot.Name = "txtSlot"
        txtSlot.Size = New Size(100, 23)
        txtSlot.TabIndex = 16
        txtSlot.Text = "1"
        ' 
        ' txtRack
        ' 
        txtRack.Location = New Point(89, 73)
        txtRack.Name = "txtRack"
        txtRack.Size = New Size(100, 23)
        txtRack.TabIndex = 14
        txtRack.Text = "0"
        ' 
        ' lblSlot
        ' 
        lblSlot.AutoSize = True
        lblSlot.Location = New Point(22, 114)
        lblSlot.Name = "lblSlot"
        lblSlot.Size = New Size(27, 15)
        lblSlot.TabIndex = 15
        lblSlot.Text = "Slot"
        ' 
        ' txtIP
        ' 
        txtIP.Location = New Point(89, 41)
        txtIP.Name = "txtIP"
        txtIP.Size = New Size(100, 23)
        txtIP.TabIndex = 12
        txtIP.Text = "192.168.1.10"
        ' 
        ' btnDisconnect
        ' 
        btnDisconnect.Location = New Point(128, 167)
        btnDisconnect.Name = "btnDisconnect"
        btnDisconnect.Size = New Size(75, 23)
        btnDisconnect.TabIndex = 5
        btnDisconnect.Text = "Disconnect"
        btnDisconnect.UseVisualStyleBackColor = True
        ' 
        ' lblRack
        ' 
        lblRack.AutoSize = True
        lblRack.Location = New Point(22, 76)
        lblRack.Name = "lblRack"
        lblRack.Size = New Size(32, 15)
        lblRack.TabIndex = 13
        lblRack.Text = "Rack"
        ' 
        ' lblIP
        ' 
        lblIP.AutoSize = True
        lblIP.Location = New Point(6, 44)
        lblIP.Name = "lblIP"
        lblIP.Size = New Size(62, 15)
        lblIP.TabIndex = 11
        lblIP.Text = "IP Address"
        ' 
        ' SettingsControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(grpConnectionSettings)
        Name = "SettingsControl"
        Size = New Size(1614, 761)
        grpConnectionSettings.ResumeLayout(False)
        grpConnectionSettings.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpConnectionSettings As GroupBox
    Friend WithEvents btnConnect As Button
    Friend WithEvents txtSlot As TextBox
    Friend WithEvents txtRack As TextBox
    Friend WithEvents lblSlot As Label
    Friend WithEvents txtIP As TextBox
    Friend WithEvents btnDisconnect As Button
    Friend WithEvents lblRack As Label
    Friend WithEvents lblIP As Label

End Class
