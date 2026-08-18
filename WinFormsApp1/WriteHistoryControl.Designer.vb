<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WriteHistoryControl
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    ' Every control on this page is built in code (BuildUi()) - same
    ' convention as AlarmRuleControl/SnapshotControl.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Name = "WriteHistoryControl"
        Me.Size = New System.Drawing.Size(1100, 700)
    End Sub

End Class
