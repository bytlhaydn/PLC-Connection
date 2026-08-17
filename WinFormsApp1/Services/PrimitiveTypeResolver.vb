Imports System.Text.RegularExpressions

''' <summary>
''' Sprint 4.1A - Memory Layout Engine Architecture Refinement: the single
''' place a Tag.DataType string (e.g. "Bool", "Int", "String[13]") is
''' interpreted into layout-relevant facts.
''' </summary>
''' <remarks>
''' Replaces Sprint 4.1's PrimitiveDataType enum plus the Select Case spread
''' across MemoryLayoutCalculator - every datatype-specific constant (size,
''' alignment, address kind, bit/string nature) now lives here, in exactly
''' one place. Adding a future Siemens type (USINT, ULINT, LWORD, etc.)
''' means adding one Case here; MemoryLayoutCalculator does not change.
'''
''' Sprint 4.4D - TIME Primitive Support: added TIME (documented as
''' DINT-equivalent storage - see the TIME Case's own remarks and this
''' sprint's delivered report for sources/confidence). No new allocation
''' path - it reuses the exact size:=4/alignment:=4/AddressKind.DBD shape
''' DWORD/DINT/REAL already use.
''' </remarks>
Public Class PrimitiveTypeResolver

    ' Matches the "String[13]"-shaped Datatype text TIA Export XML/TagRepository
    ' already use for STRING members (confirmed against this project's own
    ' real Data Block exports). CultureInvariant is required alongside
    ' IgnoreCase: under Turkish culture, 'I' is not the uppercase of 'i', so
    ' "STRING" would otherwise silently fail to match "String[13]" on a
    ' Turkish-locale machine (caught by Sprint 4.1's own executed
    ' validation).
    Private Shared ReadOnly StringLengthPattern As New Regex(
        "^STRING\[(\d+)\]$",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    ''' <summary>
    ''' Resolves a Tag.DataType string to its layout-relevant facts.
    ''' </summary>
    ''' <param name="dataTypeText">The raw Siemens data type text, e.g. "Bool", "Int", "String[13]".</param>
    ''' <returns>An immutable PrimitiveTypeInfo describing how to lay this type out.</returns>
    ''' <exception cref="NotSupportedException">
    ''' Thrown for any data type this resolver does not yet recognize -
    ''' STRUCT, UDT, ARRAY, TIME-family types, and any other data type have
    ''' no verified layout rule yet, by design.
    ''' </exception>
    Public Shared Function Resolve(dataTypeText As String) As PrimitiveTypeInfo

        Dim normalized As String = If(dataTypeText, String.Empty).Trim()

        Select Case normalized.ToUpperInvariant()

            Case "BOOL"
                Return New PrimitiveTypeInfo(size:=0, alignment:=1, addressKind:=AddressKind.DBX, isBitType:=True, isString:=False)

            Case "BYTE"
                Return New PrimitiveTypeInfo(size:=1, alignment:=1, addressKind:=AddressKind.DBB, isBitType:=False, isString:=False)

            Case "WORD"
                Return New PrimitiveTypeInfo(size:=2, alignment:=2, addressKind:=AddressKind.DBW, isBitType:=False, isString:=False)

            Case "INT"
                Return New PrimitiveTypeInfo(size:=2, alignment:=2, addressKind:=AddressKind.DBW, isBitType:=False, isString:=False)

            Case "DWORD"
                Return New PrimitiveTypeInfo(size:=4, alignment:=4, addressKind:=AddressKind.DBD, isBitType:=False, isString:=False)

            Case "DINT"
                Return New PrimitiveTypeInfo(size:=4, alignment:=4, addressKind:=AddressKind.DBD, isBitType:=False, isString:=False)

            Case "REAL"
                Return New PrimitiveTypeInfo(size:=4, alignment:=4, addressKind:=AddressKind.DBD, isBitType:=False, isString:=False)

            ' Sprint 4.4D - TIME Primitive Support: Siemens TIME is
            ' documented as a 32-bit signed integer stored exactly like
            ' DINT ("Storage Size: 32 bits (DINT)"), value = milliseconds,
            ' range T#-24d20h31m23s648ms..T#24d20h31m23s647ms (IEC 61131-3
            ' duration type) - see this project's Sprint 4.4D report for
            ' the full source list and confidence levels. No official
            ' Siemens page was found stating TIME's Standard-access
            ' alignment explicitly (unsurprising - this project has never
            ' found Siemens documenting alignment for ANY type; every
            ' alignment rule here, including DINT's own, was established
            ' through this project's own TIA-observed validation, not a
            ' citable manual page). Given TIME's documented storage format
            ' is byte-for-byte identical to DINT, it uses the exact same
            ' size/alignment/address-kind this resolver already assigns
            ' every other 4-byte type (DWORD/DINT/REAL) - no new rule
            ' invented, just this type routed into the existing one.
            Case "TIME"
                Return New PrimitiveTypeInfo(size:=4, alignment:=4, addressKind:=AddressKind.DBD, isBitType:=False, isString:=False)

            Case "LREAL"
                Return New PrimitiveTypeInfo(size:=8, alignment:=8, addressKind:=AddressKind.DBLReal, isBitType:=False, isString:=False)

            Case Else

                Dim match As Match = StringLengthPattern.Match(normalized)

                If match.Success Then

                    Dim declaredLength As Integer = Integer.Parse(match.Groups(1).Value)

                    ' The "+2" length-header rule is resolved here, once -
                    ' MemoryLayoutCalculator only ever sees the final Size,
                    ' never the raw declared length or the "+2" itself.
                    Return New PrimitiveTypeInfo(size:=declaredLength + 2, alignment:=1, addressKind:=AddressKind.DBString, isBitType:=False, isString:=True)

                End If

                Throw New NotSupportedException($"Data type '{dataTypeText}' is not a supported primitive data type.")

        End Select

    End Function

End Class
