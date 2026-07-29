Public Class WriteRequest

    Public Property Tag As PLCTag

    Public Property Value As Object

    Public Sub New(tag As PLCTag, value As Object)

        Me.Tag = tag
        Me.Value = value

    End Sub

End Class
