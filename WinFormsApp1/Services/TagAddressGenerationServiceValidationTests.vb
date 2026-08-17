#If DEBUG Then
''' <summary>
''' Sprint 4.4 - Repository Integration &amp; Automatic Address Generation:
''' unit-style validation for TagAddressGenerationService/PlcAddressFormatter,
''' built against plain in-memory Tag lists (never touches TagRepository/
''' SQLite/the TIA Openness pipe). Mirrors the existing RunAllTests()
''' convention already used by MemoryLayoutCalculatorValidationTests and the
''' other *ValidationTests classes in this project.
'''
''' Sprint 4.4A - Address Generation Architecture Refinement: updated for
''' the IMemoryLayoutInput/FlatTagLayoutInput and IAddressFormatter
''' abstractions and the AddressGenerationFailureReason enum - every
''' expected address/offset below is unchanged from Sprint 4.4. Adds
''' explicit FailureReason coverage (enum values, not strings) and a
''' substitute IAddressFormatter test proving the dependency inversion
''' actually works.
''' </summary>
Public Class TagAddressGenerationServiceValidationTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestObservedTiaAnchor_HatNo_IstNo()
        passed = passed And TestBoolByteIntReal_FullAddressStrings()
        passed = passed And TestString_ResolvesToByteAddress_DoesNotPoisonLaterTags()
        passed = passed And TestUnsupportedDataType_PoisonsOnlyTheTail()
        passed = passed And TestFlattenedArrayOfStructShape_SequentialAddresses()
        passed = passed And TestDeterminism_SameInputTwiceProducesIdenticalAddresses()
        passed = passed And TestNoDbNumber_EveryTagUnresolved()
        passed = passed And TestResultOrderMatchesInputOrder()

        ' Sprint 4.4A - new coverage.
        passed = passed And TestFailureReasons_AreExactEnumValues()
        passed = passed And TestLReal_CalculatedButUnknownAddressKind()
        passed = passed And TestSubstituteFormatter_IsUsedInsteadOfPlcAddressFormatter()
        passed = passed And TestCalculatedAddress_SetEvenWhenUnformattable()

        ' Sprint 4.4B - scalar array detection in FlatTagLayoutInput.
        passed = passed And TestScalarArrayOfByte_ResolvesToBaseAddress()
        passed = passed And TestScalarArrayTextVariants_AllParseIdentically()
        passed = passed And TestScalarArrayOfBool_BitPackedBaseAddress()
        passed = passed And TestScalarArrayOfReal_AlignedBaseAddress()
        passed = passed And TestScalarArrayOfString_ConsumesFullSizeForLaterTags()
        passed = passed And TestScalarArray_NoLongerPoisonsFollowingTags()
        passed = passed And TestScalarArrayOfIecTimer_StillUnsupported()

        ' Sprint 4.4E - STRING address formatting.
        passed = passed And TestString_DifferentDeclaredLengths_AllFormatAsPlainByteAddress()
        passed = passed And TestLReal_StillUnformattable_ScopeIsExactlyString()

        Return passed
    End Function

    Private Shared Function NewTag(name As String, dataType As String) As Tag
        Return New Tag With {.Id = Guid.NewGuid(), .Name = name, .DataType = dataType, .Address = String.Empty, .Group = "TestDB", .Enabled = True}
    End Function

    Private Shared Function FindResult(results As IReadOnlyList(Of TagAddressGenerationResult), tag As Tag) As TagAddressGenerationResult
        For Each r As TagAddressGenerationResult In results
            If r.Tag Is tag Then Return r
        Next
        Return Nothing
    End Function

    ' ===================================================================
    ' Reproduces this project's own real, TIA-confirmed observation
    ' (HatNo -> byte0.0, IstNo -> byte2.0) as full formatted address
    ' strings, matching Sprint 4.1's TestObservedTiaAnchor_HatNo_IstNo but
    ' one layer up (through the address generator, not the raw calculator).
    ' ===================================================================
    Private Shared Function TestObservedTiaAnchor_HatNo_IstNo() As Boolean

        Dim hatNo As Tag = NewTag("HatNo", "Int")
        Dim istNo As Tag = NewTag("IstNo", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({hatNo, istNo}), dbNumber:=310)

        Dim hatNoResult = FindResult(results, hatNo)
        Dim istNoResult = FindResult(results, istNo)
        If hatNoResult Is Nothing OrElse istNoResult Is Nothing Then Return False

        If Not hatNoResult.IsResolved OrElse hatNoResult.GeneratedAddress <> "DB310.DBW0" Then Return False
        If Not istNoResult.IsResolved OrElse istNoResult.GeneratedAddress <> "DB310.DBW2" Then Return False

        If hatNoResult.FailureReason <> AddressGenerationFailureReason.None Then Return False
        If istNoResult.FailureReason <> AddressGenerationFailureReason.None Then Return False

        Return True

    End Function

    ' ===================================================================
    ' BOOL/BYTE/INT/REAL each produce the address kind their PLC address
    ' actually uses (DBX/DBB/DBW/DBD), through the full formatter.
    ' ===================================================================
    Private Shared Function TestBoolByteIntReal_FullAddressStrings() As Boolean

        Dim boolTag As Tag = NewTag("Flag", "Bool")
        Dim byteTag As Tag = NewTag("RawByte", "Byte")
        Dim intTag As Tag = NewTag("Counter", "Int")
        Dim realTag As Tag = NewTag("Setpoint", "Real")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({boolTag, byteTag, intTag, realTag}), dbNumber:=99)

        Dim boolResult = FindResult(results, boolTag)
        Dim byteResult = FindResult(results, byteTag)
        Dim intResult = FindResult(results, intTag)
        Dim realResult = FindResult(results, realTag)

        If boolResult Is Nothing OrElse byteResult Is Nothing OrElse intResult Is Nothing OrElse realResult Is Nothing Then Return False

        ' Bool at byte0.0, then Byte flushes to byte1, then Int 2-byte
        ' aligned at byte2, then Real 4-byte aligned at byte4.
        If boolResult.GeneratedAddress <> "DB99.DBX0.0" Then Return False
        If byteResult.GeneratedAddress <> "DB99.DBB1" Then Return False
        If intResult.GeneratedAddress <> "DB99.DBW2" Then Return False
        If realResult.GeneratedAddress <> "DB99.DBD4" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4E: a STRING member has a well-defined size (n+2) so its
    ' offset is calculated normally and does NOT poison members after it -
    ' and now formats to a real DBB address (its byte offset - see
    ' PlcAddressFormatter's remarks for why STRING's address is exactly
    ' its BYTE address, per Siemens/S7-library-documented behavior, not an
    ' invented convention).
    ' ===================================================================
    Private Shared Function TestString_ResolvesToByteAddress_DoesNotPoisonLaterTags() As Boolean

        Dim before As Tag = NewTag("Before", "Int")
        Dim text As Tag = NewTag("Comment", "String[13]")
        Dim after As Tag = NewTag("After", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, text, after}), dbNumber:=5)

        Dim beforeResult = FindResult(results, before)
        Dim textResult = FindResult(results, text)
        Dim afterResult = FindResult(results, after)

        If beforeResult Is Nothing OrElse textResult Is Nothing OrElse afterResult Is Nothing Then Return False

        If beforeResult.GeneratedAddress <> "DB5.DBW0" Then Return False

        ' String[13] -> 15 bytes, no alignment, starting right after Before's 2 bytes - formats as a plain byte address.
        If Not textResult.IsResolved Then Return False
        If textResult.FailureReason <> AddressGenerationFailureReason.None Then Return False
        If textResult.GeneratedAddress <> "DB5.DBB2" Then Return False

        If textResult.CalculatedAddress Is Nothing Then Return False
        If textResult.CalculatedAddress.ByteOffset <> 2 Then Return False

        ' After must still be correctly calculated past the String's real
        ' 15-byte size (byte 2 + 15 = byte 17), then rounded up to Int's
        ' 2-byte alignment (byte 18), proving the String's offset really
        ' was calculated correctly.
        If afterResult.GeneratedAddress <> "DB5.DBW18" Then Return False
        If afterResult.FailureReason <> AddressGenerationFailureReason.None Then Return False

        Return True

    End Function

    ' ===================================================================
    ' A genuinely unsupported data type (no layout rule at all) has an
    ' unknowable size, so everything after it in the same flat sequence
    ' becomes unresolved too - nothing after it is guessed.
    ' ===================================================================
    Private Shared Function TestUnsupportedDataType_PoisonsOnlyTheTail() As Boolean

        Dim before As Tag = NewTag("Before", "Int")
        Dim unsupported As Tag = NewTag("Timer1", "DTL")
        Dim after As Tag = NewTag("After", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, unsupported, after}), dbNumber:=7)

        Dim beforeResult = FindResult(results, before)
        Dim unsupportedResult = FindResult(results, unsupported)
        Dim afterResult = FindResult(results, after)

        If beforeResult Is Nothing OrElse unsupportedResult Is Nothing OrElse afterResult Is Nothing Then Return False

        If Not beforeResult.IsResolved OrElse beforeResult.GeneratedAddress <> "DB7.DBW0" Then Return False

        If unsupportedResult.IsResolved Then Return False
        If unsupportedResult.FailureReason <> AddressGenerationFailureReason.UnsupportedDataType Then Return False
        If unsupportedResult.CalculatedAddress IsNot Nothing Then Return False

        If afterResult.IsResolved Then Return False
        If afterResult.FailureReason <> AddressGenerationFailureReason.UnknownMemoryLayout Then Return False
        If afterResult.CalculatedAddress IsNot Nothing Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Reproduces the REAL shape TiaOpennessHost's ExpandArrayOfStructMembers
    ' already emits for an array of struct: one full pass through the
    ' struct's fields per array index, as flat, individually-named,
    ' already-ordered candidates (e.g. "Adimlar[1].Islem_no",
    ' "Adimlar[1].Prg_No", "Adimlar[2].Islem_no", ...) - FlatTagLayoutInput
    ' does not build a nested MemoryLayoutNode.ForArray/ForStructure tree;
    ' feeding this flat sequence straight through still produces the exact
    ' sequential addresses a real array-of-struct layout has, because a
    ' STRUCT/array container consumes no memory of its own (Sprint
    ' 4.2/4.3's own validation).
    ' ===================================================================
    Private Shared Function TestFlattenedArrayOfStructShape_SequentialAddresses() As Boolean

        Dim tags As New List(Of Tag)

        For elementIndex As Integer = 1 To 3

            Dim islemNo As Tag = NewTag($"Adimlar[{elementIndex}].Islem_no", "Int")
            Dim prgNo As Tag = NewTag($"Adimlar[{elementIndex}].Prg_No", "Int")

            tags.Add(islemNo)
            tags.Add(prgNo)

        Next

        ' Each struct instance is 2 Ints = 4 bytes: element 1 at 0/2, element 2 at 4/6, element 3 at 8/10.
        Dim expectedByteOffsets() As Integer = {0, 2, 4, 6, 8, 10}

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput(tags), dbNumber:=310)

        For i As Integer = 0 To tags.Count - 1

            Dim result = FindResult(results, tags(i))
            If result Is Nothing Then Return False
            If Not result.IsResolved Then Return False
            If result.GeneratedAddress <> $"DB310.DBW{expectedByteOffsets(i)}" Then Return False

        Next

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4, requirement 6: importing the same Data Block twice must
    ' produce identical addresses - GenerateAddresses has no cached/shared
    ' state between calls, so calling it twice with equivalent (freshly
    ' built, distinct Tag instances - as a real second import would produce)
    ' input must yield the same formatted address strings both times.
    ' ===================================================================
    Private Shared Function TestDeterminism_SameInputTwiceProducesIdenticalAddresses() As Boolean

        Dim service As New TagAddressGenerationService()

        Dim firstRun As New List(Of Tag) From {NewTag("HatNo", "Int"), NewTag("IstNo", "Int"), NewTag("Flag", "Bool")}
        Dim secondRun As New List(Of Tag) From {NewTag("HatNo", "Int"), NewTag("IstNo", "Int"), NewTag("Flag", "Bool")}

        Dim firstResults = service.GenerateAddresses(New FlatTagLayoutInput(firstRun), dbNumber:=310)
        Dim secondResults = service.GenerateAddresses(New FlatTagLayoutInput(secondRun), dbNumber:=310)

        If firstResults.Count <> secondResults.Count Then Return False

        For i As Integer = 0 To firstResults.Count - 1

            If firstResults(i).IsResolved <> secondResults(i).IsResolved Then Return False
            If firstResults(i).GeneratedAddress <> secondResults(i).GeneratedAddress Then Return False
            If firstResults(i).FailureReason <> secondResults(i).FailureReason Then Return False

        Next

        Return True

    End Function

    ' ===================================================================
    ' Without a DB number (TIA Openness could not report one), no address
    ' can be safely formatted for any member - every tag is reported
    ' unresolved (MissingDBNumber) rather than guessing DB0.
    ' ===================================================================
    Private Shared Function TestNoDbNumber_EveryTagUnresolved() As Boolean

        Dim hatNo As Tag = NewTag("HatNo", "Int")
        Dim istNo As Tag = NewTag("IstNo", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({hatNo, istNo}), dbNumber:=Nothing)

        If results.Count <> 2 Then Return False

        For Each r As TagAddressGenerationResult In results
            If r.IsResolved Then Return False
            If r.FailureReason <> AddressGenerationFailureReason.MissingDBNumber Then Return False
        Next

        Return True

    End Function

    ' ===================================================================
    ' GenerateAddresses's returned list must be in the same order as the
    ' input tags, regardless of which ones ended up in the supported
    ' prefix vs. the unresolved tail - callers rely on this to zip results
    ' back up against their own tag list positionally as well as by lookup.
    ' ===================================================================
    Private Shared Function TestResultOrderMatchesInputOrder() As Boolean

        Dim a As Tag = NewTag("A", "Int")
        Dim b As Tag = NewTag("B", "DTL")
        Dim c As Tag = NewTag("C", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({a, b, c}), dbNumber:=1)

        If results.Count <> 3 Then Return False
        If Not (results(0).Tag Is a) Then Return False
        If Not (results(1).Tag Is b) Then Return False
        If Not (results(2).Tag Is c) Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4A: every non-resolved result's FailureReason must be an
    ' actual enum member (never "None" for a failed result, never leaking
    ' as a raw string comparison anywhere in this test itself).
    ' ===================================================================
    Private Shared Function TestFailureReasons_AreExactEnumValues() As Boolean

        Dim unsupported As Tag = NewTag("Timer1", "DTL")
        Dim after As Tag = NewTag("After", "Int")
        Dim text As Tag = NewTag("Comment", "String[5]")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({unsupported, after, text}), dbNumber:=1)

        Dim unsupportedResult = FindResult(results, unsupported)
        Dim afterResult = FindResult(results, after)

        If unsupportedResult.FailureReason <> AddressGenerationFailureReason.UnsupportedDataType Then Return False
        If afterResult.FailureReason <> AddressGenerationFailureReason.UnknownMemoryLayout Then Return False

        Return True

    End Function

    ' ===================================================================
    ' LREAL has a well-defined 8-byte layout rule (calculated correctly)
    ' but AddressKind.DBLReal has no PlcAddressFormatter case either
    ' (S7AddressBuilder has no LREAL case) - UnknownAddressKind, distinct
    ' from STRING's UnknownStringFormat.
    ' ===================================================================
    Private Shared Function TestLReal_CalculatedButUnknownAddressKind() As Boolean

        Dim lrealTag As Tag = NewTag("BigValue", "LReal")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({lrealTag}), dbNumber:=1)

        Dim result = FindResult(results, lrealTag)
        If result Is Nothing Then Return False

        If result.IsResolved Then Return False
        If result.FailureReason <> AddressGenerationFailureReason.UnknownAddressKind Then Return False
        If result.CalculatedAddress Is Nothing Then Return False
        If result.CalculatedAddress.AddressKind <> AddressKind.DBLReal Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Proves the IAddressFormatter dependency inversion actually works: a
    ' substitute formatter (not PlcAddressFormatter) is used when injected,
    ' and TagAddressGenerationService never builds a DBX/DBB/DBW/DBD string
    ' itself.
    ' ===================================================================
    Private Class RecordingFormatter
        Implements IAddressFormatter

        Public CallCount As Integer = 0

        Public Function TryFormat(dbNumber As Integer, address As CalculatedMemoryAddress, ByRef formattedAddress As String) As Boolean Implements IAddressFormatter.TryFormat
            CallCount += 1
            formattedAddress = $"CUSTOM://{dbNumber}/{address.AddressKind}/{address.ByteOffset}"
            Return True
        End Function

    End Class

    Private Shared Function TestSubstituteFormatter_IsUsedInsteadOfPlcAddressFormatter() As Boolean

        Dim intTag As Tag = NewTag("Counter", "Int")

        Dim recorder As New RecordingFormatter()
        Dim service As New TagAddressGenerationService(recorder)
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({intTag}), dbNumber:=42)

        Dim result = FindResult(results, intTag)
        If result Is Nothing Then Return False
        If recorder.CallCount <> 1 Then Return False
        If result.GeneratedAddress <> "CUSTOM://42/DBW/0" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' CalculatedAddress must be populated for every resolved result too
    ' (not only for the unformattable STRING/LREAL cases above), so a
    ' caller can always inspect the raw offset independent of formatting.
    ' ===================================================================
    Private Shared Function TestCalculatedAddress_SetEvenWhenUnformattable() As Boolean

        Dim intTag As Tag = NewTag("Counter", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({intTag}), dbNumber:=1)

        Dim result = FindResult(results, intTag)
        If result Is Nothing Then Return False
        If result.CalculatedAddress Is Nothing Then Return False
        If result.CalculatedAddress.ByteOffset <> 0 Then Return False
        If result.CalculatedAddress.AddressKind <> AddressKind.DBW Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4B: a scalar array ("Array[1..22] of Byte") now becomes a
    ' real MemoryLayoutNode.ForArray in FlatTagLayoutInput instead of an
    ' unresolvable Primitive - the array's own Tag receives its first
    ' element's address as its base/representative address (one Tag row
    ' cannot hold 22 addresses).
    ' ===================================================================
    Private Shared Function TestScalarArrayOfByte_ResolvesToBaseAddress() As Boolean

        Dim before As Tag = NewTag("Before", "Int")
        Dim arrayTag As Tag = NewTag("Rezerve_Input", "Array[1..22] of Byte")
        Dim after As Tag = NewTag("After", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, arrayTag, after}), dbNumber:=310)

        Dim beforeResult = FindResult(results, before)
        Dim arrayResult = FindResult(results, arrayTag)
        Dim afterResult = FindResult(results, after)

        If beforeResult Is Nothing OrElse arrayResult Is Nothing OrElse afterResult Is Nothing Then Return False

        If beforeResult.GeneratedAddress <> "DB310.DBW0" Then Return False

        ' Byte alignment is 1, so the array starts immediately after Before's 2 bytes.
        If Not arrayResult.IsResolved Then Return False
        If arrayResult.GeneratedAddress <> "DB310.DBB2" Then Return False

        ' 22 bytes really consumed (byte2..byte23) - After lands at byte24, still Int-aligned.
        If afterResult.GeneratedAddress <> "DB310.DBW24" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Case-insensitive, whitespace-insensitive around brackets/bounds/"of" -
    ' every variant must parse to the exact same array and produce the
    ' exact same base address.
    ' ===================================================================
    Private Shared Function TestScalarArrayTextVariants_AllParseIdentically() As Boolean

        Dim variants() As String = {
            "Array[1..22] of Byte",
            "ARRAY[1..22] OF BYTE",
            "Array [1..22] Of Byte",
            "Array[ 1 .. 22 ] of Byte"
        }

        Dim service As New TagAddressGenerationService()
        Dim expectedAddress As String = Nothing

        For Each variantText As String In variants

            Dim arrayTag As Tag = NewTag("Rezerve_Input", variantText)
            Dim after As Tag = NewTag("After", "Int")

            Dim results = service.GenerateAddresses(New FlatTagLayoutInput({arrayTag, after}), dbNumber:=310)

            Dim arrayResult = FindResult(results, arrayTag)
            Dim afterResult = FindResult(results, after)

            If arrayResult Is Nothing OrElse afterResult Is Nothing Then Return False
            If Not arrayResult.IsResolved Then Return False
            If afterResult.FailureReason <> AddressGenerationFailureReason.None Then Return False

            If expectedAddress Is Nothing Then
                expectedAddress = arrayResult.GeneratedAddress
            ElseIf arrayResult.GeneratedAddress <> expectedAddress Then
                Return False
            End If

        Next

        Return True

    End Function

    ' ===================================================================
    ' Array[1..30] of Bool - element alignment is bit-based; the base
    ' address is element 1's bit position (DBX), matching Sprint 4.1's
    ' BOOL bit-packing rule applied through the array's own first element.
    ' ===================================================================
    Private Shared Function TestScalarArrayOfBool_BitPackedBaseAddress() As Boolean

        Dim before As Tag = NewTag("Before", "Int")
        Dim arrayTag As Tag = NewTag("ISLEM_OK_P", "Array[1..30] of Bool")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, arrayTag}), dbNumber:=1)

        Dim arrayResult = FindResult(results, arrayTag)
        If arrayResult Is Nothing OrElse Not arrayResult.IsResolved Then Return False

        If arrayResult.GeneratedAddress <> "DB1.DBX2.0" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Array[1..15] of Real - element alignment is 4 bytes; the base
    ' address is element 1's (4-byte-aligned) offset.
    ' ===================================================================
    Private Shared Function TestScalarArrayOfReal_AlignedBaseAddress() As Boolean

        Dim before As Tag = NewTag("Before", "Bool")
        Dim arrayTag As Tag = NewTag("Measurements", "Array[1..15] of Real")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, arrayTag}), dbNumber:=1)

        Dim arrayResult = FindResult(results, arrayTag)
        If arrayResult Is Nothing OrElse Not arrayResult.IsResolved Then Return False

        If arrayResult.GeneratedAddress <> "DB1.DBD4" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Array[1..5] of String[13] - every element really consumes its full
    ' 15-byte (13+2) size; a following tag must land 75 bytes later,
    ' proving all 5 elements were actually walked, not just the first.
    ' ===================================================================
    Private Shared Function TestScalarArrayOfString_ConsumesFullSizeForLaterTags() As Boolean

        Dim arrayTag As Tag = NewTag("Messages", "Array[1..5] of String[13]")
        Dim after As Tag = NewTag("After", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({arrayTag, after}), dbNumber:=1)

        Dim arrayResult = FindResult(results, arrayTag)
        Dim afterResult = FindResult(results, after)

        If arrayResult Is Nothing OrElse afterResult Is Nothing Then Return False

        ' Sprint 4.4E: String now formats as a plain byte address (its base
        ' element's offset) - the array's real 5*15=75-byte size must
        ' still have been consumed for After to land correctly.
        If Not arrayResult.IsResolved Then Return False
        If arrayResult.FailureReason <> AddressGenerationFailureReason.None Then Return False
        If arrayResult.GeneratedAddress <> "DB1.DBB0" Then Return False

        ' 5 * 15 = 75 bytes (odd), so Int's 2-byte alignment rounds up to byte 76.
        If afterResult.GeneratedAddress <> "DB1.DBW76" Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4B's core requirement: a tag declared after a scalar array
    ' must no longer be tail-poisoned (UnknownMemoryLayout) - it resolves
    ' normally now that the array itself resolves.
    ' ===================================================================
    Private Shared Function TestScalarArray_NoLongerPoisonsFollowingTags() As Boolean

        Dim arrayTag As Tag = NewTag("Rezerve_Input", "Array[1..22] of Byte")
        Dim after1 As Tag = NewTag("PC_Gelen_Field1", "Int")
        Dim after2 As Tag = NewTag("PC_Gelen_Field2", "Bool")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({arrayTag, after1, after2}), dbNumber:=1)

        Dim after1Result = FindResult(results, after1)
        Dim after2Result = FindResult(results, after2)

        If after1Result Is Nothing OrElse after2Result Is Nothing Then Return False

        If after1Result.FailureReason = AddressGenerationFailureReason.UnknownMemoryLayout Then Return False
        If after2Result.FailureReason = AddressGenerationFailureReason.UnknownMemoryLayout Then Return False

        If Not after1Result.IsResolved Then Return False
        If Not after2Result.IsResolved Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Array[1..5] of IEC_TIMER - IEC_TIMER is not, and remains not, a
    ' PrimitiveTypeResolver-recognized type (unmodified this sprint), so
    ' this array (and, per the tail-poisoning rule, only what follows it)
    ' stays correctly unresolved rather than guessed.
    ' ===================================================================
    Private Shared Function TestScalarArrayOfIecTimer_StillUnsupported() As Boolean

        Dim before As Tag = NewTag("Before", "Int")
        Dim arrayTag As Tag = NewTag("Tmr", "Array[1..5] of IEC_TIMER")
        Dim after As Tag = NewTag("After", "Int")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({before, arrayTag, after}), dbNumber:=1)

        Dim beforeResult = FindResult(results, before)
        Dim arrayResult = FindResult(results, arrayTag)
        Dim afterResult = FindResult(results, after)

        If beforeResult Is Nothing OrElse arrayResult Is Nothing OrElse afterResult Is Nothing Then Return False

        If Not beforeResult.IsResolved Then Return False

        If arrayResult.IsResolved Then Return False
        If arrayResult.FailureReason <> AddressGenerationFailureReason.UnsupportedDataType Then Return False

        If afterResult.IsResolved Then Return False
        If afterResult.FailureReason <> AddressGenerationFailureReason.UnknownMemoryLayout Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4E: String[13]/String[40]/String[254] (the three example
    ' declared lengths this sprint's report investigates) all format as a
    ' plain "DB{n}.DBB{offset}" byte address - the declared length affects
    ' only the SIZE consumed (and so later tags' offsets), never the
    ' address text itself, matching Snap7/S7netplus's own documented
    ' behavior (see PlcAddressFormatter's remarks).
    ' ===================================================================
    Private Shared Function TestString_DifferentDeclaredLengths_AllFormatAsPlainByteAddress() As Boolean

        Dim str13 As Tag = NewTag("Short", "String[13]")
        Dim str40 As Tag = NewTag("Medium", "String[40]")
        Dim str254 As Tag = NewTag("Long", "String[254]")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({str13, str40, str254}), dbNumber:=310)

        Dim r13 = FindResult(results, str13)
        Dim r40 = FindResult(results, str40)
        Dim r254 = FindResult(results, str254)

        If r13 Is Nothing OrElse r40 Is Nothing OrElse r254 Is Nothing Then Return False

        If r13.GeneratedAddress <> "DB310.DBB0" Then Return False   ' byte 0
        If r40.GeneratedAddress <> "DB310.DBB15" Then Return False  ' 0 + (13+2)
        If r254.GeneratedAddress <> "DB310.DBB57" Then Return False ' 15 + (40+2)

        If r13.FailureReason <> AddressGenerationFailureReason.None Then Return False
        If r40.FailureReason <> AddressGenerationFailureReason.None Then Return False
        If r254.FailureReason <> AddressGenerationFailureReason.None Then Return False

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4E's fix is scoped to STRING only - LREAL (a different
    ' AddressKind with its own, still-unestablished convention) must
    ' remain exactly as unformattable as before.
    ' ===================================================================
    Private Shared Function TestLReal_StillUnformattable_ScopeIsExactlyString() As Boolean

        Dim lrealTag As Tag = NewTag("BigValue", "LReal")

        Dim service As New TagAddressGenerationService()
        Dim results = service.GenerateAddresses(New FlatTagLayoutInput({lrealTag}), dbNumber:=1)

        Dim result = FindResult(results, lrealTag)
        If result Is Nothing Then Return False

        If result.IsResolved Then Return False
        If result.FailureReason <> AddressGenerationFailureReason.UnknownAddressKind Then Return False

        Return True

    End Function

End Class
#End If
