''' <summary>
''' Sprint 4.4 - Repository Integration &amp; Automatic Address Generation: the
''' "Address Generator" pipeline stage - converts an already-calculated
''' CalculatedMemoryAddress into the Siemens address string TagValidator/
''' PLCService already expect.
''' </summary>
''' <remarks>
''' Formatting only - this class never calculates an offset itself, never
''' walks a MemoryLayoutNode tree, and never touches TagRepository. The DB
''' number is supplied by the caller (CalculatedMemoryAddress deliberately
''' carries no DB number of its own since Sprint 4.1A).
'''
''' The "DB{n}.DBX/DBB/DBW/DBD{offset}" shape matches this project's one
''' existing address-formatting convention, S7AddressBuilder.TryBuildAddress
''' (TiaOpenness.Contracts) - reused here, not reinvented.
'''
''' DBLReal is deliberately left unsupported: S7AddressBuilder has no LREAL
''' case either, so there is no established project convention to reuse,
''' and inventing one would be exactly the kind of unverified guess this
''' project's sprints explicitly disallow. Its offset is still calculated
''' correctly by MemoryLayoutCalculator - only the address STRING is left
''' unformatted, and reported as such by the caller.
'''
''' Sprint 4.4A - Address Generation Architecture Refinement: now an
''' instance class implementing IAddressFormatter instead of exposing a
''' Shared method, so TagAddressGenerationService can depend on the
''' interface rather than this concrete Siemens implementation - the
''' formatting logic and every produced string are unchanged.
'''
''' Sprint 4.4E - Siemens STRING Address Formatting Investigation &amp;
''' Support: DBString now formats identically to DBB
''' ("DB{n}.DBB{offset}"). This is not a new convention invented for this
''' project - it is the documented behavior of the S7 protocol itself and
''' every widely-used S7 client library (see this sprint's delivered
''' report for the full source list): Siemens defines no distinct textual
''' address syntax for STRING anywhere (no "DBSTRING"/"DBS" mnemonic
''' exists in the STL/absolute-addressing reference, confirmed by
''' S7AddressBuilder's own pre-existing lack of a STRING case). A STRING
''' is simply a byte array starting with a 2-byte header (max length,
''' current length) followed by the characters - Snap7's GetStringAt/
''' SetStringAt take a plain byte Pos, and S7netplus's own DataItem uses
''' StartByteAdr (a plain byte address) plus VarType.String/Count to
''' convey "this is a string of declared length N" - the "stringness" is
''' never encoded in the address text in any of them, only in a
''' side-channel type/length parameter. This project's own
''' PLCService.ReadString/WriteString already follow the exact same shape
''' (db As Integer, startByte As Integer, length As Integer - length
''' coming from the tag's DataType text, never the address). So a
''' STRING's address really is indistinguishable, as text, from a BYTE's
''' address pointing to the same offset - reusing DBB's existing format
''' path is the documented/library-observed behavior, not an invention.
''' </remarks>
Public Class PlcAddressFormatter
    Implements IAddressFormatter

    ''' <summary>
    ''' Formats <paramref name="address"/> as a "DB{n}...." string.
    ''' </summary>
    ''' <param name="dbNumber">The owning Data Block's number - never derived here.</param>
    ''' <param name="address">An already-calculated address - never recalculated here.</param>
    ''' <param name="formattedAddress">The formatted address, or Nothing if this AddressKind has no supported format.</param>
    ''' <returns>True if a string was produced; False for an AddressKind with no established convention (DBLReal).</returns>
    Public Function TryFormat(dbNumber As Integer, address As CalculatedMemoryAddress, ByRef formattedAddress As String) As Boolean Implements IAddressFormatter.TryFormat

        Select Case address.AddressKind

            Case AddressKind.DBX
                formattedAddress = $"DB{dbNumber}.DBX{address.ByteOffset}.{If(address.BitOffset, 0)}"
                Return True

            Case AddressKind.DBB
                formattedAddress = $"DB{dbNumber}.DBB{address.ByteOffset}"
                Return True

            Case AddressKind.DBW
                formattedAddress = $"DB{dbNumber}.DBW{address.ByteOffset}"
                Return True

            Case AddressKind.DBD
                formattedAddress = $"DB{dbNumber}.DBD{address.ByteOffset}"
                Return True

            Case AddressKind.DBString
                ' No dedicated STRING mnemonic exists in Siemens' own
                ' addressing scheme or in any S7 client library (Snap7,
                ' S7netplus, Sharp7, libnodave all address a STRING by its
                ' plain starting byte) - see this class's remarks. A
                ' STRING's address is exactly its BYTE address.
                formattedAddress = $"DB{dbNumber}.DBB{address.ByteOffset}"
                Return True

            Case Else

                formattedAddress = Nothing
                Return False

        End Select

    End Function

End Class
