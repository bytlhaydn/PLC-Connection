Public NotInheritable Class PLCAddresses

    Private Sub New()
    End Sub

    Public Const DBNumber As Integer = 310

    ' Integer
    Public Const HatNo As String = "DB310.DBW0"
    Public Const IstNo As String = "DB310.DBW2"
    Public Const PCBaslangicIstNo As String = "DB310.DBW4"

    ' Boolean
    Public Const IsEmri As String = "DB310.DBX6.0"
    Public Const RfidVar As String = "DB310.DBX6.1"
    Public Const Harici As String = "DB310.DBX6.2"
    Public Const OtoCalismaIzni As String = "DB310.DBX66.0"
    Public Const PaletVar As String = "DB310.DBX66.1"

    ' String
    Public Const SeriNoStart As Integer = 8
    Public Const SeriNoLength As Integer = 13

    Public Const TipKoduStart As Integer = 24
    Public Const TipKoduLength As Integer = 40

End Class