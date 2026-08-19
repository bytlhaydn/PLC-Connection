Imports Xunit

Public Class S7AddressBuilderTests

    <Theory>
    <InlineData("BOOL", "DB5.DBX10.3", "Bool")>
    <InlineData("BYTE", "DB5.DBB10", "Byte")>
    <InlineData("CHAR", "DB5.DBB10", "Byte")>
    <InlineData("SINT", "DB5.DBB10", "Byte")>
    <InlineData("USINT", "DB5.DBB10", "Byte")>
    <InlineData("INT", "DB5.DBW10", "Int")>
    <InlineData("WORD", "DB5.DBW10", "Int")>
    <InlineData("UINT", "DB5.DBW10", "Int")>
    <InlineData("DINT", "DB5.DBD10", "DInt")>
    <InlineData("DWORD", "DB5.DBD10", "DInt")>
    <InlineData("UDINT", "DB5.DBD10", "DInt")>
    <InlineData("REAL", "DB5.DBD10", "Real")>
    <InlineData("bool", "DB5.DBX10.3", "Bool")>
    Public Sub TryBuildAddress_SupportedType_ProducesExpectedFlatAddress(siemensType As String, expectedAddress As String, expectedMappedType As String)

        Dim address As String = Nothing
        Dim mappedDataType As String = Nothing

        Dim ok = S7AddressBuilder.TryBuildAddress(5, "10.3", siemensType, address, mappedDataType)

        Assert.True(ok)
        Assert.Equal(expectedAddress, address)
        Assert.Equal(expectedMappedType, mappedDataType)

    End Sub

    <Theory>
    <InlineData("STRING")>
    <InlineData("LREAL")>
    <InlineData("STRUCT")>
    <InlineData("DATE_AND_TIME")>
    <InlineData("SIKICI_YONETIM_FB")>
    <InlineData("")>
    <InlineData(Nothing)>
    Public Sub TryBuildAddress_UnsupportedType_ReturnsFalse(siemensType As String)

        Dim address As String = Nothing
        Dim mappedDataType As String = Nothing

        Dim ok = S7AddressBuilder.TryBuildAddress(5, "10.0", siemensType, address, mappedDataType)

        Assert.False(ok)
        Assert.Null(address)
        Assert.Null(mappedDataType)

    End Sub

    <Fact>
    Public Sub TryBuildAddress_UnparsableOffset_ReturnsFalse()

        Dim address As String = Nothing
        Dim mappedDataType As String = Nothing

        Dim ok = S7AddressBuilder.TryBuildAddress(5, "not-an-offset", "BOOL", address, mappedDataType)

        Assert.False(ok)

    End Sub

    <Theory>
    <InlineData("4.0", 4, 0)>
    <InlineData("10.3", 10, 3)>
    <InlineData("0.7", 0, 7)>
    <InlineData("2448.4", 2448, 4)>
    Public Sub TryParseOffset_ByteDotBit_ParsesBothParts(offsetText As String, expectedByte As Integer, expectedBit As Integer)

        Dim byteOffset As Integer
        Dim bitOffset As Integer

        Dim ok = S7AddressBuilder.TryParseOffset(offsetText, byteOffset, bitOffset)

        Assert.True(ok)
        Assert.Equal(expectedByte, byteOffset)
        Assert.Equal(expectedBit, bitOffset)

    End Sub

    <Fact>
    Public Sub TryParseOffset_ByteOnly_NoDotSuffix_DefaultsBitToZero()

        ' TIA reports a byte-aligned member's Offset with a ".0" suffix in
        ' practice, but this parser must not depend on that - a bare "10"
        ' (no dot at all) still needs byteOffset=10, bitOffset=0.
        Dim byteOffset As Integer
        Dim bitOffset As Integer

        Dim ok = S7AddressBuilder.TryParseOffset("10", byteOffset, bitOffset)

        Assert.True(ok)
        Assert.Equal(10, byteOffset)
        Assert.Equal(0, bitOffset)

    End Sub

    <Theory>
    <InlineData("")>
    <InlineData(" ")>
    <InlineData(Nothing)>
    <InlineData("abc.def")>
    Public Sub TryParseOffset_EmptyOrUnparsable_ReturnsFalse(offsetText As String)

        Dim byteOffset As Integer
        Dim bitOffset As Integer

        Dim ok = S7AddressBuilder.TryParseOffset(offsetText, byteOffset, bitOffset)

        Assert.False(ok)

    End Sub

    <Fact>
    Public Sub BuildTagName_JoinsBlockAndMemberPath_ReplacingDots()

        Dim tagName = S7AddressBuilder.BuildTagName("SIKICI_YONETIM", "Input.HatNo")

        Assert.Equal("SIKICI_YONETIM_Input_HatNo", tagName)

    End Sub

End Class
