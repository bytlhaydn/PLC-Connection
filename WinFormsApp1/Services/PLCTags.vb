Public NotInheritable Class PLCTags

    Private Sub New()
    End Sub


    Public Shared ReadOnly HatNo As New PLCTag With {
    .Name = "HatNo",
    .Address = PLCAddresses.HatNo,
    .DataType = PLCTagDataType.IntegerType
}

    Public Shared ReadOnly IstNo As New PLCTag With {
    .Name = "IstNo",
    .Address = PLCAddresses.IstNo,
    .DataType = PLCTagDataType.IntegerType
}

    Public Shared ReadOnly PCBaslangicIstNo As New PLCTag With {
        .Name = "PC_Baslangic_IstNo",
        .Address = PLCAddresses.PCBaslangicIstNo,
        .DataType = PLCTagDataType.IntegerType
    }

    Public Shared ReadOnly IsEmri As New PLCTag With {
        .Name = "IsEmri",
        .Address = PLCAddresses.IsEmri,
        .DataType = PLCTagDataType.BooleanType
    }

    Public Shared ReadOnly RfidVar As New PLCTag With {
        .Name = "RfidVar",
        .Address = PLCAddresses.RfidVar,
        .DataType = PLCTagDataType.BooleanType
    }

    Public Shared ReadOnly Harici As New PLCTag With {
        .Name = "Harici",
        .Address = PLCAddresses.Harici,
        .DataType = PLCTagDataType.BooleanType
    }

    Public Shared ReadOnly OtoCalismaIzni As New PLCTag With {
        .Name = "OtoCalismaIzni",
        .Address = PLCAddresses.OtoCalismaIzni,
        .DataType = PLCTagDataType.BooleanType
    }

    Public Shared ReadOnly PaletVar As New PLCTag With {
        .Name = "PaletVar",
        .Address = PLCAddresses.PaletVar,
        .DataType = PLCTagDataType.BooleanType
    }

    Public Shared ReadOnly SeriNo As New PLCTag With {
    .Name = "SeriNo",
    .DB = 310,
    .StartByte = 8,
    .Length = 13,
    .DataType = PLCTagDataType.StringType
}

    Public Shared ReadOnly TipKodu As New PLCTag With {
        .Name = "TipKodu",
        .DB = 310,
        .StartByte = 24,
        .Length = 40,
        .DataType = PLCTagDataType.StringType
    }


    Public Shared ReadOnly All As New List(Of PLCTag) From {
        HatNo,
        IstNo,
        PCBaslangicIstNo,
        IsEmri,
        RfidVar,
        Harici,
        SeriNo,
        TipKodu,
        OtoCalismaIzni,
        PaletVar
    }

End Class
