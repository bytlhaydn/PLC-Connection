<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SnapshotControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    ' Every control on this page is built in code (BuildUi(), called from
    ' the constructor) - same reasoning as PLCMonitorControl/Form1's own
    ' SetupResponsiveMenu: this page has no visual-designer authoring
    ' session behind it at all, so there is nothing for a generated
    ' Designer.vb to capture beyond this stub.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Name = "SnapshotControl"
        Me.Size = New System.Drawing.Size(1000, 700)
    End Sub

End Class
