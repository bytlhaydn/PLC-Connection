Imports Xunit

' Exercises PLCService's Friend (internal, see InternalsVisibleTo in
' Plc_connection.vbproj) address-parsing helpers directly, without needing
' a live PLC connection - these are exactly the functions that decide
' whether a Tag's Address string is well-formed before any network I/O
' happens, and a parsing mistake here is indistinguishable from a real PLC
' rejection to whoever is just watching the "Failed Reads" counter (see
' docs/TROUBLESHOOTING.md).
Public Class PLCServiceAddressParsingTests

    Private ReadOnly _service As New PLCService()

    <Theory>
    <InlineData("DB5.DBX10.3", 5, 10, 3)>
    <InlineData("DB310.DBX2448.4", 310, 2448, 4)>
    <InlineData("db1.dbx0.0", 1, 0, 0)>
    Public Sub TryParseBitAddress_WellFormed_ExtractsDbByteBit(address As String, expectedDb As Integer, expectedByte As Integer, expectedBit As Integer)

        Dim db As Integer
        Dim startByte As Integer
        Dim bitOffset As Integer

        Dim ok = _service.TryParseBitAddress(address, db, startByte, bitOffset)

        Assert.True(ok)
        Assert.Equal(expectedDb, db)
        Assert.Equal(expectedByte, startByte)
        Assert.Equal(expectedBit, bitOffset)

    End Sub

    <Theory>
    <InlineData("")>
    <InlineData(Nothing)>
    <InlineData("DB5.DBX10")>                 ' missing the bit segment
    <InlineData("DB5.DBW10.3")>                ' wrong mnemonic (word, not bit)
    <InlineData("5.DBX10.3")>                  ' missing "DB" prefix
    <InlineData("DB5.DBX10.3.7")>              ' too many segments
    <InlineData("DBfive.DBX10.3")>             ' non-numeric DB number
    Public Sub TryParseBitAddress_Malformed_ReturnsFalse(address As String)

        Dim db As Integer
        Dim startByte As Integer
        Dim bitOffset As Integer

        Dim ok = _service.TryParseBitAddress(address, db, startByte, bitOffset)

        Assert.False(ok)

    End Sub

    <Theory>
    <InlineData("DB5.DBW10", "DBW", 5, 10)>
    <InlineData("DB5.DBB20", "DBB", 5, 20)>
    <InlineData("DB1.DBD0", "DBD", 1, 0)>
    Public Sub TryParseFixedWidthAddress_MatchingSuffix_ExtractsDbAndByte(address As String, suffix As String, expectedDb As Integer, expectedByte As Integer)

        Dim db As Integer
        Dim startByte As Integer

        Dim ok = _service.TryParseFixedWidthAddress(address, suffix, db, startByte)

        Assert.True(ok)
        Assert.Equal(expectedDb, db)
        Assert.Equal(expectedByte, startByte)

    End Sub

    <Fact>
    Public Sub TryParseFixedWidthAddress_MismatchedSuffix_ReturnsFalse()

        ' A WORD-typed Tag whose Address string was accidentally generated
        ' with a DBB (byte) mnemonic, or vice versa, must fail loudly here
        ' rather than reading the wrong-width value from the PLC.
        Dim db As Integer
        Dim startByte As Integer

        Dim ok = _service.TryParseFixedWidthAddress("DB5.DBB10", "DBW", db, startByte)

        Assert.False(ok)

    End Sub

    <Fact>
    Public Sub TryParseDoubleWordAddress_DelegatesToDbdSuffix()

        Dim db As Integer
        Dim startByte As Integer

        Dim ok = _service.TryParseDoubleWordAddress("DB7.DBD40", db, startByte)

        Assert.True(ok)
        Assert.Equal(7, db)
        Assert.Equal(40, startByte)

    End Sub

End Class
