<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PLCMonitorControl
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
        grpWrite = New GroupBox()
        txtWriteValue = New TextBox()
        cmbWriteVariable = New ComboBox()
        lblWriteValue = New Label()
        lblWriteVariable = New Label()
        btnWrite = New Button()
        grpRead = New GroupBox()
        lblOtoCalismaİzniValue = New Label()
        lblPaletVarValue = New Label()
        lblTipkoduValue = New Label()
        lblSerinoValue = New Label()
        lblOtoCalismaİzniText = New Label()
        lblPaletVarTitle = New Label()
        lblTipKoduTitle = New Label()
        lblSeriNoTitle = New Label()
        lblHariciValue = New Label()
        lblHariciTitle = New Label()
        lblRdifvarValue = New Label()
        lblRfidVarTitle = New Label()
        lblIsEmriValue = New Label()
        lblIstEmriTitle = New Label()
        lblPC_Baslangic_IstNoValue = New Label()
        lblPC_Baslangic_IstNoTitle = New Label()
        lblIstNoValue = New Label()
        lblIstNoTitle = New Label()
        lblHatNoValue = New Label()
        lblHatNoTitle = New Label()
        btnRead = New Button()
        grpConnectionSettings = New GroupBox()
        btnConnect = New Button()
        txtSlot = New TextBox()
        txtRack = New TextBox()
        lblSlot = New Label()
        txtIP = New TextBox()
        btnDisconnect = New Button()
        lblRack = New Label()
        lblIP = New Label()
        grpWrite.SuspendLayout()
        grpRead.SuspendLayout()
        grpConnectionSettings.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpWrite
        ' 
        grpWrite.Controls.Add(txtWriteValue)
        grpWrite.Controls.Add(cmbWriteVariable)
        grpWrite.Controls.Add(lblWriteValue)
        grpWrite.Controls.Add(lblWriteVariable)
        grpWrite.Controls.Add(btnWrite)
        grpWrite.Location = New Point(316, 79)
        grpWrite.Name = "grpWrite"
        grpWrite.Size = New Size(345, 307)
        grpWrite.TabIndex = 13
        grpWrite.TabStop = False
        grpWrite.Text = "PLC Write"
        ' 
        ' txtWriteValue
        ' 
        txtWriteValue.Location = New Point(118, 104)
        txtWriteValue.Name = "txtWriteValue"
        txtWriteValue.Size = New Size(100, 23)
        txtWriteValue.TabIndex = 14
        ' 
        ' cmbWriteVariable
        ' 
        cmbWriteVariable.DropDownStyle = ComboBoxStyle.DropDownList
        cmbWriteVariable.FormattingEnabled = True
        cmbWriteVariable.Items.AddRange(New Object() {"HatNo", "IstNo", "PC_Baslangic_IstNo", "IsEmri", "RfidVar", "Harici", "Seri_No", "Tip_Kodu", "PaletVar", "OtoCalismaIzni"})
        cmbWriteVariable.Location = New Point(76, 44)
        cmbWriteVariable.Name = "cmbWriteVariable"
        cmbWriteVariable.Size = New Size(253, 23)
        cmbWriteVariable.TabIndex = 13
        ' 
        ' lblWriteValue
        ' 
        lblWriteValue.AutoSize = True
        lblWriteValue.Location = New Point(16, 107)
        lblWriteValue.Name = "lblWriteValue"
        lblWriteValue.Size = New Size(68, 15)
        lblWriteValue.TabIndex = 1
        lblWriteValue.Text = "New Value :"
        ' 
        ' lblWriteVariable
        ' 
        lblWriteVariable.AutoSize = True
        lblWriteVariable.Location = New Point(16, 47)
        lblWriteVariable.Name = "lblWriteVariable"
        lblWriteVariable.Size = New Size(54, 15)
        lblWriteVariable.TabIndex = 0
        lblWriteVariable.Text = "Variable :"
        ' 
        ' btnWrite
        ' 
        btnWrite.Location = New Point(143, 177)
        btnWrite.Name = "btnWrite"
        btnWrite.Size = New Size(75, 23)
        btnWrite.TabIndex = 2
        btnWrite.Text = "Write"
        btnWrite.UseVisualStyleBackColor = True
        ' 
        ' grpRead
        ' 
        grpRead.Controls.Add(lblOtoCalismaİzniValue)
        grpRead.Controls.Add(lblPaletVarValue)
        grpRead.Controls.Add(lblTipkoduValue)
        grpRead.Controls.Add(lblSerinoValue)
        grpRead.Controls.Add(lblOtoCalismaİzniText)
        grpRead.Controls.Add(lblPaletVarTitle)
        grpRead.Controls.Add(lblTipKoduTitle)
        grpRead.Controls.Add(lblSeriNoTitle)
        grpRead.Controls.Add(lblHariciValue)
        grpRead.Controls.Add(lblHariciTitle)
        grpRead.Controls.Add(lblRdifvarValue)
        grpRead.Controls.Add(lblRfidVarTitle)
        grpRead.Controls.Add(lblIsEmriValue)
        grpRead.Controls.Add(lblIstEmriTitle)
        grpRead.Controls.Add(lblPC_Baslangic_IstNoValue)
        grpRead.Controls.Add(lblPC_Baslangic_IstNoTitle)
        grpRead.Controls.Add(lblIstNoValue)
        grpRead.Controls.Add(lblIstNoTitle)
        grpRead.Controls.Add(lblHatNoValue)
        grpRead.Controls.Add(lblHatNoTitle)
        grpRead.Controls.Add(btnRead)
        grpRead.Location = New Point(667, 79)
        grpRead.Name = "grpRead"
        grpRead.Size = New Size(430, 560)
        grpRead.TabIndex = 14
        grpRead.TabStop = False
        grpRead.Text = "Plc Read "
        ' 
        ' lblOtoCalismaİzniValue
        ' 
        lblOtoCalismaİzniValue.BorderStyle = BorderStyle.FixedSingle
        lblOtoCalismaİzniValue.Location = New Point(121, 431)
        lblOtoCalismaİzniValue.Name = "lblOtoCalismaİzniValue"
        lblOtoCalismaİzniValue.Size = New Size(233, 23)
        lblOtoCalismaİzniValue.TabIndex = 21
        lblOtoCalismaİzniValue.Text = "-"
        lblOtoCalismaİzniValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPaletVarValue
        ' 
        lblPaletVarValue.BorderStyle = BorderStyle.FixedSingle
        lblPaletVarValue.Location = New Point(102, 389)
        lblPaletVarValue.Name = "lblPaletVarValue"
        lblPaletVarValue.Size = New Size(252, 23)
        lblPaletVarValue.TabIndex = 20
        lblPaletVarValue.Text = "-"
        lblPaletVarValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTipkoduValue
        ' 
        lblTipkoduValue.BorderStyle = BorderStyle.FixedSingle
        lblTipkoduValue.Location = New Point(102, 344)
        lblTipkoduValue.Name = "lblTipkoduValue"
        lblTipkoduValue.Size = New Size(252, 23)
        lblTipkoduValue.TabIndex = 19
        lblTipkoduValue.Text = "-"
        lblTipkoduValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSerinoValue
        ' 
        lblSerinoValue.BorderStyle = BorderStyle.FixedSingle
        lblSerinoValue.Location = New Point(102, 304)
        lblSerinoValue.Name = "lblSerinoValue"
        lblSerinoValue.Size = New Size(252, 30)
        lblSerinoValue.TabIndex = 18
        lblSerinoValue.Text = "-"
        lblSerinoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblOtoCalismaİzniText
        ' 
        lblOtoCalismaİzniText.AutoSize = True
        lblOtoCalismaİzniText.Location = New Point(17, 435)
        lblOtoCalismaİzniText.Name = "lblOtoCalismaİzniText"
        lblOtoCalismaİzniText.Size = New Size(96, 15)
        lblOtoCalismaİzniText.TabIndex = 17
        lblOtoCalismaİzniText.Text = "OtoCalismaİzni : "
        ' 
        ' lblPaletVarTitle
        ' 
        lblPaletVarTitle.AutoSize = True
        lblPaletVarTitle.Location = New Point(17, 389)
        lblPaletVarTitle.Name = "lblPaletVarTitle"
        lblPaletVarTitle.Size = New Size(55, 15)
        lblPaletVarTitle.TabIndex = 16
        lblPaletVarTitle.Text = "PaletVar :"
        ' 
        ' lblTipKoduTitle
        ' 
        lblTipKoduTitle.AutoSize = True
        lblTipKoduTitle.Location = New Point(17, 344)
        lblTipKoduTitle.Name = "lblTipKoduTitle"
        lblTipKoduTitle.Size = New Size(63, 15)
        lblTipKoduTitle.TabIndex = 14
        lblTipKoduTitle.Text = "Tip_Kodu :"
        ' 
        ' lblSeriNoTitle
        ' 
        lblSeriNoTitle.AutoSize = True
        lblSeriNoTitle.Location = New Point(17, 308)
        lblSeriNoTitle.Name = "lblSeriNoTitle"
        lblSeriNoTitle.Size = New Size(53, 15)
        lblSeriNoTitle.TabIndex = 13
        lblSeriNoTitle.Text = "Seri_No :"
        ' 
        ' lblHariciValue
        ' 
        lblHariciValue.BorderStyle = BorderStyle.FixedSingle
        lblHariciValue.Location = New Point(102, 263)
        lblHariciValue.Name = "lblHariciValue"
        lblHariciValue.Size = New Size(252, 23)
        lblHariciValue.TabIndex = 12
        lblHariciValue.Text = "-"
        lblHariciValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblHariciTitle
        ' 
        lblHariciTitle.AutoSize = True
        lblHariciTitle.Location = New Point(17, 267)
        lblHariciTitle.Name = "lblHariciTitle"
        lblHariciTitle.Size = New Size(47, 15)
        lblHariciTitle.TabIndex = 11
        lblHariciTitle.Text = "Harici : "
        ' 
        ' lblRdifvarValue
        ' 
        lblRdifvarValue.BorderStyle = BorderStyle.FixedSingle
        lblRdifvarValue.Location = New Point(102, 223)
        lblRdifvarValue.Name = "lblRdifvarValue"
        lblRdifvarValue.Size = New Size(252, 23)
        lblRdifvarValue.TabIndex = 10
        lblRdifvarValue.Text = "-"
        lblRdifvarValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRfidVarTitle
        ' 
        lblRfidVarTitle.AutoSize = True
        lblRfidVarTitle.Location = New Point(17, 227)
        lblRfidVarTitle.Name = "lblRfidVarTitle"
        lblRfidVarTitle.Size = New Size(53, 15)
        lblRfidVarTitle.TabIndex = 9
        lblRfidVarTitle.Text = "RfidVar : "
        ' 
        ' lblIsEmriValue
        ' 
        lblIsEmriValue.BorderStyle = BorderStyle.FixedSingle
        lblIsEmriValue.Location = New Point(102, 181)
        lblIsEmriValue.Name = "lblIsEmriValue"
        lblIsEmriValue.Size = New Size(252, 23)
        lblIsEmriValue.TabIndex = 8
        lblIsEmriValue.Text = "-"
        lblIsEmriValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblIstEmriTitle
        ' 
        lblIstEmriTitle.AutoSize = True
        lblIstEmriTitle.Location = New Point(17, 185)
        lblIstEmriTitle.Name = "lblIstEmriTitle"
        lblIstEmriTitle.Size = New Size(51, 15)
        lblIstEmriTitle.TabIndex = 7
        lblIstEmriTitle.Text = "Is Emri : "
        ' 
        ' lblPC_Baslangic_IstNoValue
        ' 
        lblPC_Baslangic_IstNoValue.BorderStyle = BorderStyle.FixedSingle
        lblPC_Baslangic_IstNoValue.Location = New Point(121, 143)
        lblPC_Baslangic_IstNoValue.Name = "lblPC_Baslangic_IstNoValue"
        lblPC_Baslangic_IstNoValue.Size = New Size(233, 23)
        lblPC_Baslangic_IstNoValue.TabIndex = 6
        lblPC_Baslangic_IstNoValue.Text = "-"
        lblPC_Baslangic_IstNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPC_Baslangic_IstNoTitle
        ' 
        lblPC_Baslangic_IstNoTitle.AutoSize = True
        lblPC_Baslangic_IstNoTitle.Location = New Point(6, 147)
        lblPC_Baslangic_IstNoTitle.Name = "lblPC_Baslangic_IstNoTitle"
        lblPC_Baslangic_IstNoTitle.Size = New Size(116, 15)
        lblPC_Baslangic_IstNoTitle.TabIndex = 5
        lblPC_Baslangic_IstNoTitle.Text = "PC_Baslangic_IstNo :"
        ' 
        ' lblIstNoValue
        ' 
        lblIstNoValue.BorderStyle = BorderStyle.FixedSingle
        lblIstNoValue.Location = New Point(102, 107)
        lblIstNoValue.Name = "lblIstNoValue"
        lblIstNoValue.Size = New Size(252, 23)
        lblIstNoValue.TabIndex = 4
        lblIstNoValue.Text = "-"
        lblIstNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblIstNoTitle
        ' 
        lblIstNoTitle.AutoSize = True
        lblIstNoTitle.Location = New Point(17, 111)
        lblIstNoTitle.Name = "lblIstNoTitle"
        lblIstNoTitle.Size = New Size(47, 15)
        lblIstNoTitle.TabIndex = 3
        lblIstNoTitle.Text = "Ist No : "
        ' 
        ' lblHatNoValue
        ' 
        lblHatNoValue.BorderStyle = BorderStyle.FixedSingle
        lblHatNoValue.Location = New Point(102, 65)
        lblHatNoValue.Name = "lblHatNoValue"
        lblHatNoValue.Size = New Size(252, 23)
        lblHatNoValue.TabIndex = 2
        lblHatNoValue.Text = "-"
        lblHatNoValue.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblHatNoTitle
        ' 
        lblHatNoTitle.AutoSize = True
        lblHatNoTitle.Location = New Point(17, 65)
        lblHatNoTitle.Name = "lblHatNoTitle"
        lblHatNoTitle.Size = New Size(51, 15)
        lblHatNoTitle.TabIndex = 1
        lblHatNoTitle.Text = "Hat No :"
        ' 
        ' btnRead
        ' 
        btnRead.Location = New Point(177, 489)
        btnRead.Name = "btnRead"
        btnRead.Size = New Size(75, 23)
        btnRead.TabIndex = 0
        btnRead.Text = "Read"
        btnRead.UseVisualStyleBackColor = True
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
        grpConnectionSettings.Location = New Point(1201, 84)
        grpConnectionSettings.Name = "grpConnectionSettings"
        grpConnectionSettings.Size = New Size(218, 407)
        grpConnectionSettings.TabIndex = 15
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
        ' PLCMonitorControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        Controls.Add(grpConnectionSettings)
        Controls.Add(grpRead)
        Controls.Add(grpWrite)
        Name = "PLCMonitorControl"
        Size = New Size(1614, 797)
        grpWrite.ResumeLayout(False)
        grpWrite.PerformLayout()
        grpRead.ResumeLayout(False)
        grpRead.PerformLayout()
        grpConnectionSettings.ResumeLayout(False)
        grpConnectionSettings.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents grpWrite As GroupBox
    Friend WithEvents txtWriteValue As TextBox
    Friend WithEvents cmbWriteVariable As ComboBox
    Friend WithEvents lblWriteValue As Label
    Friend WithEvents lblWriteVariable As Label
    Friend WithEvents btnWrite As Button
    Friend WithEvents grpRead As GroupBox
    Friend WithEvents lblOtoCalismaİzniValue As Label
    Friend WithEvents lblPaletVarValue As Label
    Friend WithEvents lblTipkoduValue As Label
    Friend WithEvents lblSerinoValue As Label
    Friend WithEvents lblOtoCalismaİzniText As Label
    Friend WithEvents lblPaletVarTitle As Label
    Friend WithEvents lblTipKoduTitle As Label
    Friend WithEvents lblSeriNoTitle As Label
    Friend WithEvents lblHariciValue As Label
    Friend WithEvents lblHariciTitle As Label
    Friend WithEvents lblRdifvarValue As Label
    Friend WithEvents lblRfidVarTitle As Label
    Friend WithEvents lblIsEmriValue As Label
    Friend WithEvents lblIstEmriTitle As Label
    Friend WithEvents lblPC_Baslangic_IstNoValue As Label
    Friend WithEvents lblPC_Baslangic_IstNoTitle As Label
    Friend WithEvents lblIstNoValue As Label
    Friend WithEvents lblIstNoTitle As Label
    Friend WithEvents lblHatNoValue As Label
    Friend WithEvents lblHatNoTitle As Label
    Friend WithEvents btnRead As Button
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
