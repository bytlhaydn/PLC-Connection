Imports Xunit

Public Class ReadEngineTests

    Private ReadOnly _engine As New ReadEngine()

    <Theory>
    <InlineData("BOOL")>
    <InlineData("bool")>
    <InlineData("INT")>
    <InlineData("REAL")>
    <InlineData("BYTE")>
    <InlineData("WORD")>
    <InlineData("DWORD")>
    <InlineData("DINT")>
    <InlineData("TIME")>
    Public Sub IsSupportedDataType_ScalarPrimitives_ReturnsTrue(dataType As String)

        Assert.True(_engine.IsSupportedDataType(dataType))

    End Sub

    <Theory>
    <InlineData("STRING[10]")>
    <InlineData("string[1]")>
    <InlineData("STRING[80]")>
    Public Sub IsSupportedDataType_DeclaredLengthString_ReturnsTrue(dataType As String)

        Assert.True(_engine.IsSupportedDataType(dataType))

    End Sub

    <Theory>
    <InlineData("LREAL")>
    <InlineData("STRING")>
    <InlineData("STRUCT")>
    <InlineData("SIKICI_YONETIM_FB")>
    <InlineData("DATE_AND_TIME")>
    <InlineData("")>
    <InlineData(Nothing)>
    Public Sub IsSupportedDataType_UnsupportedScalarTypes_ReturnsFalse(dataType As String)

        Assert.False(_engine.IsSupportedDataType(dataType))

    End Sub

    <Theory>
    <InlineData("Array[1..22] of Byte")>
    <InlineData("Array[1..30] of Bool")>
    <InlineData("array[0..9] of Int")>
    <InlineData("Array[1..5] of Real")>
    Public Sub IsSupportedDataType_ArrayOfSupportedElementType_ReturnsTrue(dataType As String)

        Assert.True(_engine.IsSupportedDataType(dataType))

    End Sub

    <Fact>
    Public Sub IsSupportedDataType_ArrayOfString_ReturnsFalse()

        ' PLCService.ReadArrayTag documents this as a genuinely
        ' not-yet-implemented case (a STRING array's per-element addressing
        ' differs from every other element type) - IsSupportedDataType must
        ' keep rejecting it here, not silently claim a read that would throw.
        Assert.False(_engine.IsSupportedDataType("Array[1..10] of String"))

    End Sub

    <Fact>
    Public Sub IsSupportedDataType_ArrayOfUnsupportedElementType_ReturnsFalse()

        Assert.False(_engine.IsSupportedDataType("Array[1..10] of LReal"))

    End Sub

End Class
