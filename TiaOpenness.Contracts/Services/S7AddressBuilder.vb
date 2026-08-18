' Pure address-generation helper. Has no Siemens.Engineering dependency at
' all (just plain strings/integers), so it lives in TiaOpenness.Contracts
' and is shared unchanged by TiaOpennessHost (which uses it for the real
' import, walking real Siemens Data Block members) and by the main
' application's TIASynchronizationService (which deliberately has no
' Siemens/TiaOpennessHost access at all, for the preview comparison) -
' the mapping and offset-parsing rules exist in exactly one place either
' way.
Public Class S7AddressBuilder

    ' Maps a Siemens elementary data type name onto a flat S7 address
    ' (DBX for Bool, DBB/DBW/DBD by size for the integer/real types) using
    ' the byte/bit already supplied - never a manually calculated offset.
    ' Returns False (no out parameters set) for any type without a simple
    ' flat representation - String, Array, Struct/UDT, LReal, date/time
    ' types, etc.
    Public Shared Function TryBuildAddress(dbNumber As Integer,
                                            offsetText As String,
                                            siemensDataType As String,
                                            ByRef address As String,
                                            ByRef mappedDataType As String) As Boolean

        address = Nothing
        mappedDataType = Nothing

        Dim byteOffset As Integer
        Dim bitOffset As Integer

        If Not TryParseOffset(offsetText, byteOffset, bitOffset) Then
            Return False
        End If

        Select Case If(siemensDataType, "").Trim().ToUpperInvariant()

            Case "BOOL"
                address = $"DB{dbNumber}.DBX{byteOffset}.{bitOffset}"
                mappedDataType = "Bool"

            Case "BYTE", "CHAR", "SINT", "USINT"
                address = $"DB{dbNumber}.DBB{byteOffset}"
                mappedDataType = "Byte"

            Case "INT", "WORD", "UINT"
                address = $"DB{dbNumber}.DBW{byteOffset}"
                mappedDataType = "Int"

            Case "DINT", "DWORD", "UDINT"
                address = $"DB{dbNumber}.DBD{byteOffset}"
                mappedDataType = "DInt"

            Case "REAL"
                address = $"DB{dbNumber}.DBD{byteOffset}"
                mappedDataType = "Real"

            Case Else
                Return False

        End Select

        Return True

    End Function

    ' Parses Siemens's "byte.bit" Offset attribute text (e.g. "4.0"). A
    ' byte-aligned type still reports a ".0" bit suffix; a missing/
    ' unparseable value means the offset isn't available, so the caller
    ' skips the member rather than guessing an address.
    Public Shared Function TryParseOffset(offsetText As String, ByRef byteOffset As Integer, ByRef bitOffset As Integer) As Boolean

        byteOffset = 0
        bitOffset = 0

        If String.IsNullOrWhiteSpace(offsetText) Then
            Return False
        End If

        Dim parts() As String = offsetText.Split("."c)

        If Not Integer.TryParse(parts(0), byteOffset) Then
            Return False
        End If

        If parts.Length > 1 Then
            Integer.TryParse(parts(1), bitOffset) ' left at 0 if this fails
        End If

        Return True

    End Function

    ' Shared Tag-naming convention for a Data Block member, used
    ' identically by TiaOpennessHost (the real import) and
    ' TIASynchronizationService (the preview comparison), so a given member
    ' always resolves to the same candidate Tag Name in both places.
    Public Shared Function BuildTagName(dataBlockName As String, memberPath As String) As String

        Return $"{dataBlockName}_{memberPath}".Replace("."c, "_"c)

    End Function

End Class
