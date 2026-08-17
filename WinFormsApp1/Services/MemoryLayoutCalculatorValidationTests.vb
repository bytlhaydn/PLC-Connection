#If DEBUG Then
''' <summary>
''' Sprint 4.1 - TIA Memory Layout Engine Foundation: unit-style validation
''' for MemoryLayoutCalculator, built against a temporary in-memory Tag
''' hierarchy (never touches TagRepository/SQLite). Mirrors the existing
''' RunAllTests() convention already used by BatchOperationIntegrityTests/
''' ConnectionThreadSafetyTests/ResponsiveLayoutServiceTests/
''' UserExperienceServiceTests in this project.
'''
''' Sprint 4.1A: updated for the resolver-based API (no functional change to
''' any expected offset).
'''
''' Sprint 4.2 - Recursive Structure Layout Engine: every Sprint 4.1 case
''' below is re-expressed through MemoryLayoutNode.ForPrimitive (Calculate
''' now takes nodes, not raw Tags) with every expected offset unchanged,
''' plus five new tests covering STRUCT/nested STRUCT/UDT recursion.
'''
''' Sprint 4.2A: explicit NodeType coverage (Root/Structure/UDT chain,
''' Array/ArrayElement rejected).
'''
''' Sprint 4.3 - Array Layout Engine: six new tests cover array of
''' primitive/BOOL bit-packing/REAL/STRUCT/UDT and a STRUCT containing an
''' ARRAY.
'''
''' Sprint 4.3A - Array Engine Architecture Refinement: Calculate now
''' returns IReadOnlyList(Of MemoryLayoutResult) instead of Dictionary(Of
''' Tag, CalculatedMemoryAddress) - every test below that used to index
''' results by Tag now uses the FindResult/FindResultForElement helpers,
''' which look a result up by (original Node.Tag reference, ArrayIndices)
''' instead. No expected offset changed; only how a test locates its result
''' changed. TestArray_ElementsGetDistinctAddresses is replaced by
''' TestArray_NoCloningNoGuids, which checks what Sprint 4.3A actually
''' changed: every array element's result now references the SAME original
''' node/Tag (never a clone, never a new Guid), distinguished only by
''' ArrayIndices.
''' </summary>
Public Class MemoryLayoutCalculatorValidationTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        ' Sprint 4.1/4.1A primitive coverage - re-expressed as node trees,
        ' every expected offset unchanged.
        passed = passed And TestObservedTiaAnchor_HatNo_IstNo()
        passed = passed And TestBoolBitPacking()
        passed = passed And TestByteAllocation()
        passed = passed And TestIntAlignment()
        passed = passed And TestRealAlignment()
        passed = passed And TestTimeAlignment()
        passed = passed And TestStringAllocation()
        passed = passed And TestFullMixedSequence()
        passed = passed And TestUnsupportedDataTypeThrows()

        ' Sprint 4.2 recursive structure coverage.
        passed = passed And TestRecursion1_FlatPrimitives()
        passed = passed And TestRecursion2_SingleStruct()
        passed = passed And TestRecursion3_NestedStruct()
        passed = passed And TestRecursion4_DeepMixedHierarchy()
        passed = passed And TestRecursion5_UdtMatchesStruct()
        passed = passed And TestRecursion_StructNodesNeverAppearInResults()

        ' Sprint 4.2A - explicit NodeType coverage.
        passed = passed And TestRecursion6_RootStructureUdtChainMatchesFlat()

        ' Sprint 4.3 - array layout coverage.
        passed = passed And TestArray1_ArrayOfInt()
        passed = passed And TestArray2_ArrayOfBool_BitPackingAcrossBytes()
        passed = passed And TestArray3_ArrayOfReal()
        passed = passed And TestArray4_ArrayOfStruct()
        passed = passed And TestArray5_ArrayOfUdtMatchesArrayOfStruct()
        passed = passed And TestArray6_StructContainingArray()
        passed = passed And TestArray_ContainerNodesNeverAppearInResults()

        ' Sprint 4.3A - no cloning / no Guids / pure-calculation-engine coverage.
        passed = passed And TestArray_NoCloningNoGuids()
        passed = passed And TestArray_LargeArrayNoBlowup()

        Return passed
    End Function

    Private Shared Function NewTag(name As String, dataType As String) As Tag
        Return New Tag With {.Id = Guid.NewGuid(), .Name = name, .DataType = dataType}
    End Function

    ' Sprint 4.3A: locates the (non-array) result for a given original Tag -
    ' i.e. a result with an empty ArrayIndices path, referencing that exact
    ' Tag by reference. Returns Nothing if no such result exists.
    Private Shared Function FindResult(results As IReadOnlyList(Of MemoryLayoutResult), tag As Tag) As MemoryLayoutResult

        For Each r As MemoryLayoutResult In results
            If r.Node.Tag Is tag AndAlso r.ArrayIndices.Count = 0 Then
                Return r
            End If
        Next

        Return Nothing

    End Function

    ' Sprint 4.3A: locates the result for a given original template Tag at a
    ' specific array element path (e.g. FindResultForElement(results, tag, 2)
    ' for the 2nd element of a single array). Returns Nothing if no such
    ' result exists.
    Private Shared Function FindResultForElement(results As IReadOnlyList(Of MemoryLayoutResult), tag As Tag, ParamArray indices() As Integer) As MemoryLayoutResult

        For Each r As MemoryLayoutResult In results

            If r.Node.Tag Is tag AndAlso r.ArrayIndices.Count = indices.Length Then

                Dim isMatch As Boolean = True

                For i As Integer = 0 To indices.Length - 1
                    If r.ArrayIndices(i) <> indices(i) Then
                        isMatch = False
                        Exit For
                    End If
                Next

                If isMatch Then Return r

            End If

        Next

        Return Nothing

    End Function

    Private Shared Function CountResultsForTag(results As IReadOnlyList(Of MemoryLayoutResult), tag As Tag) As Integer

        Dim count As Integer = 0

        For Each r As MemoryLayoutResult In results
            If r.Node.Tag Is tag Then count += 1
        Next

        Return count

    End Function

    ' ===================================================================
    ' Sprint 4.1/4.1A - primitive allocation, unchanged, re-expressed as
    ' flat node lists (a list of primitive leaves with no STRUCT wrapper is
    ' exactly what Sprint 4.1's IEnumerable(Of Tag) already meant).
    ' ===================================================================

    Private Shared Function TestObservedTiaAnchor_HatNo_IstNo() As Boolean

        Dim hatNo As Tag = NewTag("HatNo", "Int")
        Dim istNo As Tag = NewTag("IstNo", "Int")

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({MemoryLayoutNode.ForPrimitive(hatNo), MemoryLayoutNode.ForPrimitive(istNo)})

        Dim hatNoResult = FindResult(results, hatNo)
        Dim istNoResult = FindResult(results, istNo)
        If hatNoResult Is Nothing OrElse istNoResult Is Nothing Then Return False

        If hatNoResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If hatNoResult.CalculatedAddress.BitOffset IsNot Nothing Then Return False
        If hatNoResult.CalculatedAddress.AddressKind <> AddressKind.DBW Then Return False
        If istNoResult.CalculatedAddress.ByteOffset <> 2 Then Return False

        Return True

    End Function

    Private Shared Function TestBoolBitPacking() As Boolean

        Dim tags As New List(Of Tag)
        For i As Integer = 1 To 10
            tags.Add(NewTag($"Bool{i}", "Bool"))
        Next

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        Dim expectedByte() As Integer = {0, 0, 0, 0, 0, 0, 0, 0, 1, 1}
        Dim expectedBit() As Integer = {0, 1, 2, 3, 4, 5, 6, 7, 0, 1}

        For i As Integer = 0 To tags.Count - 1

            Dim result = FindResult(results, tags(i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expectedByte(i) Then Return False
            If result.CalculatedAddress.BitOffset <> expectedBit(i) Then Return False
            If result.CalculatedAddress.AddressKind <> AddressKind.DBX Then Return False

        Next

        Return True

    End Function

    Private Shared Function TestByteAllocation() As Boolean

        Dim tags As New List(Of Tag)
        For i As Integer = 1 To 5
            tags.Add(NewTag($"Byte{i}", "Byte"))
        Next

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        For i As Integer = 0 To tags.Count - 1

            Dim result = FindResult(results, tags(i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> i Then Return False
            If result.CalculatedAddress.BitOffset IsNot Nothing Then Return False
            If result.CalculatedAddress.AddressKind <> AddressKind.DBB Then Return False

        Next

        Return True

    End Function

    Private Shared Function TestIntAlignment() As Boolean

        Dim tags As New List(Of Tag)
        For i As Integer = 1 To 5
            tags.Add(NewTag($"Int{i}", "Int"))
        Next

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        Dim expectedByte() As Integer = {0, 2, 4, 6, 8}

        For i As Integer = 0 To tags.Count - 1
            Dim result = FindResult(results, tags(i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expectedByte(i) Then Return False
        Next

        Return True

    End Function

    Private Shared Function TestRealAlignment() As Boolean

        Dim boolTag As Tag = NewTag("Flag", "Bool")
        Dim tags As New List(Of Tag) From {boolTag}
        For i As Integer = 1 To 5
            tags.Add(NewTag($"Real{i}", "Real"))
        Next

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        Dim boolResult = FindResult(results, boolTag)
        If boolResult Is Nothing Then Return False
        If boolResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If boolResult.CalculatedAddress.BitOffset <> 0 Then Return False

        Dim expectedByte() As Integer = {4, 8, 12, 16, 20}

        For i As Integer = 0 To 4
            Dim result = FindResult(results, tags(i + 1))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expectedByte(i) Then Return False
            If result.CalculatedAddress.AddressKind <> AddressKind.DBD Then Return False
        Next

        Return True

    End Function

    ' ===================================================================
    ' Sprint 4.4D - TIME Primitive Support: TIME resolves as a 4-byte,
    ' 4-byte-aligned DBD type, identically to REAL/DINT/DWORD (documented
    ' as DINT-equivalent storage - see PrimitiveTypeResolver's TIME Case
    ' remarks and this sprint's delivered report for sources).
    ' ===================================================================
    Private Shared Function TestTimeAlignment() As Boolean

        Dim boolTag As Tag = NewTag("Flag", "Bool")
        Dim tags As New List(Of Tag) From {boolTag}
        For i As Integer = 1 To 5
            tags.Add(NewTag($"Time{i}", "Time"))
        Next

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        Dim boolResult = FindResult(results, boolTag)
        If boolResult Is Nothing Then Return False
        If boolResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If boolResult.CalculatedAddress.BitOffset <> 0 Then Return False

        Dim expectedByte() As Integer = {4, 8, 12, 16, 20}

        For i As Integer = 0 To 4
            Dim result = FindResult(results, tags(i + 1))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expectedByte(i) Then Return False
            If result.CalculatedAddress.AddressKind <> AddressKind.DBD Then Return False
        Next

        Return True

    End Function

    Private Shared Function TestStringAllocation() As Boolean

        Dim string13 As Tag = NewTag("Str13", "String[13]")
        Dim string40 As Tag = NewTag("Str40", "String[40]")

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({MemoryLayoutNode.ForPrimitive(string13), MemoryLayoutNode.ForPrimitive(string40)})

        Dim result13 = FindResult(results, string13)
        Dim result40 = FindResult(results, string40)
        If result13 Is Nothing OrElse result40 Is Nothing Then Return False

        If result13.CalculatedAddress.ByteOffset <> 0 Then Return False
        If result13.CalculatedAddress.AddressKind <> AddressKind.DBString Then Return False
        If result40.CalculatedAddress.ByteOffset <> 15 Then Return False ' 13 + 2

        Return True

    End Function

    Private Shared Function TestFullMixedSequence() As Boolean

        Dim tags As New List(Of Tag)

        For i As Integer = 1 To 10
            tags.Add(NewTag($"Bool{i}", "Bool"))
        Next

        For i As Integer = 1 To 5
            tags.Add(NewTag($"Byte{i}", "Byte"))
        Next

        For i As Integer = 1 To 5
            tags.Add(NewTag($"Int{i}", "Int"))
        Next

        For i As Integer = 1 To 5
            tags.Add(NewTag($"Real{i}", "Real"))
        Next

        Dim string13 As Tag = NewTag("Str13", "String[13]")
        Dim string40 As Tag = NewTag("Str40", "String[40]")
        tags.Add(string13)
        tags.Add(string40)

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate(ToPrimitiveNodes(tags))

        Dim boolExpectedByte() As Integer = {0, 0, 0, 0, 0, 0, 0, 0, 1, 1}
        Dim boolExpectedBit() As Integer = {0, 1, 2, 3, 4, 5, 6, 7, 0, 1}
        For i As Integer = 0 To 9
            Dim result = FindResult(results, tags(i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> boolExpectedByte(i) Then Return False
            If result.CalculatedAddress.BitOffset <> boolExpectedBit(i) Then Return False
        Next

        Dim byteExpected() As Integer = {2, 3, 4, 5, 6}
        For i As Integer = 0 To 4
            Dim result = FindResult(results, tags(10 + i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> byteExpected(i) Then Return False
        Next

        Dim intExpected() As Integer = {8, 10, 12, 14, 16}
        For i As Integer = 0 To 4
            Dim result = FindResult(results, tags(15 + i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> intExpected(i) Then Return False
        Next

        Dim realExpected() As Integer = {20, 24, 28, 32, 36}
        For i As Integer = 0 To 4
            Dim result = FindResult(results, tags(20 + i))
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> realExpected(i) Then Return False
        Next

        Dim result13 = FindResult(results, string13)
        Dim result40 = FindResult(results, string40)
        If result13 Is Nothing OrElse result40 Is Nothing Then Return False
        If result13.CalculatedAddress.ByteOffset <> 40 Then Return False
        If result40.CalculatedAddress.ByteOffset <> 55 Then Return False

        Return True

    End Function

    Private Shared Function TestUnsupportedDataTypeThrows() As Boolean

        Dim calculator As New MemoryLayoutCalculator()

        Try
            calculator.Calculate({MemoryLayoutNode.ForPrimitive(NewTag("Nested", "Struct"))})
            Return False ' should have thrown
        Catch ex As NotSupportedException
            ' expected
        End Try

        Try
            calculator.Calculate({MemoryLayoutNode.ForPrimitive(NewTag("Instance", """Udt_Islem"""))})
            Return False ' should have thrown
        Catch ex As NotSupportedException
            ' expected
        End Try

        Try
            calculator.Calculate({MemoryLayoutNode.ForPrimitive(NewTag("ArrOfBool", "Array[1..8] of Bool"))})
            Return False ' should have thrown
        Catch ex As NotSupportedException
            ' expected
        End Try

        Return True

    End Function

    Private Shared Function ToPrimitiveNodes(tags As IEnumerable(Of Tag)) As List(Of MemoryLayoutNode)

        Dim nodes As New List(Of MemoryLayoutNode)

        For Each tag As Tag In tags
            nodes.Add(MemoryLayoutNode.ForPrimitive(tag))
        Next

        Return nodes

    End Function

    ' ===================================================================
    ' Sprint 4.2/4.2A - recursive structure traversal.
    ' ===================================================================

    ' Test 1: Bool, Int, Real (flat, no STRUCT) - the baseline every
    ' STRUCT-wrapped variant below must reproduce exactly, since a STRUCT
    ' consumes no memory of its own.
    Private Shared Function TestRecursion1_FlatPrimitives() As Boolean

        Dim boolTag As Tag = NewTag("Bool1", "Bool")
        Dim intTag As Tag = NewTag("Int1", "Int")
        Dim realTag As Tag = NewTag("Real1", "Real")

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({
            MemoryLayoutNode.ForPrimitive(boolTag),
            MemoryLayoutNode.ForPrimitive(intTag),
            MemoryLayoutNode.ForPrimitive(realTag)
        })

        Return AssertBoolIntReal(results, boolTag, intTag, realTag)

    End Function

    ' Test 2: Struct { Bool, Int, Real } - identical offsets to Test 1; the
    ' STRUCT node itself must not produce a result.
    Private Shared Function TestRecursion2_SingleStruct() As Boolean

        Dim boolTag As Tag = NewTag("Bool1", "Bool")
        Dim intTag As Tag = NewTag("Int1", "Int")
        Dim realTag As Tag = NewTag("Real1", "Real")

        Dim root = MemoryLayoutNode.ForStructure("Panel", {
            MemoryLayoutNode.ForPrimitive(boolTag),
            MemoryLayoutNode.ForPrimitive(intTag),
            MemoryLayoutNode.ForPrimitive(realTag)
        })

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({root})

        If results.Count <> 3 Then Return False ' the Struct node itself must not produce a result

        Return AssertBoolIntReal(results, boolTag, intTag, realTag)

    End Function

    ' Test 3: Struct { Struct { Bool, Int, Real } } - double nesting,
    ' still identical offsets; unlimited nesting depth works.
    Private Shared Function TestRecursion3_NestedStruct() As Boolean

        Dim boolTag As Tag = NewTag("Bool1", "Bool")
        Dim intTag As Tag = NewTag("Int1", "Int")
        Dim realTag As Tag = NewTag("Real1", "Real")

        Dim inner = MemoryLayoutNode.ForStructure("Inner", {
            MemoryLayoutNode.ForPrimitive(boolTag),
            MemoryLayoutNode.ForPrimitive(intTag),
            MemoryLayoutNode.ForPrimitive(realTag)
        })
        Dim outer = MemoryLayoutNode.ForStructure("Outer", {inner})

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({outer})

        If results.Count <> 3 Then Return False

        Return AssertBoolIntReal(results, boolTag, intTag, realTag)

    End Function

    ' Test 4: Struct { Bool, Struct { Bool, Struct { Int, Real } }, Int } -
    ' a deep, mixed hierarchy verifying the shared MemoryLayoutContext
    ' really does carry continuously across every recursion level,
    ' including back out to the outer struct's third child after two
    ' levels of nested descent.
    Private Shared Function TestRecursion4_DeepMixedHierarchy() As Boolean

        Dim boolA As Tag = NewTag("BoolA", "Bool")
        Dim boolB As Tag = NewTag("BoolB", "Bool")
        Dim intC As Tag = NewTag("IntC", "Int")
        Dim realC As Tag = NewTag("RealC", "Real")
        Dim intD As Tag = NewTag("IntD", "Int")

        Dim structC = MemoryLayoutNode.ForStructure("StructC", {
            MemoryLayoutNode.ForPrimitive(intC),
            MemoryLayoutNode.ForPrimitive(realC)
        })
        Dim structB = MemoryLayoutNode.ForStructure("StructB", {
            MemoryLayoutNode.ForPrimitive(boolB),
            structC
        })
        Dim structOuter = MemoryLayoutNode.ForStructure("StructOuter", {
            MemoryLayoutNode.ForPrimitive(boolA),
            structB,
            MemoryLayoutNode.ForPrimitive(intD)
        })

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({structOuter})

        If results.Count <> 5 Then Return False

        Dim boolAResult = FindResult(results, boolA)
        Dim boolBResult = FindResult(results, boolB)
        Dim intCResult = FindResult(results, intC)
        Dim realCResult = FindResult(results, realC)
        Dim intDResult = FindResult(results, intD)
        If boolAResult Is Nothing OrElse boolBResult Is Nothing OrElse intCResult Is Nothing OrElse realCResult Is Nothing OrElse intDResult Is Nothing Then Return False

        If boolAResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If boolAResult.CalculatedAddress.BitOffset <> 0 Then Return False

        If boolBResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If boolBResult.CalculatedAddress.BitOffset <> 1 Then Return False

        If intCResult.CalculatedAddress.ByteOffset <> 2 Then Return False
        If realCResult.CalculatedAddress.ByteOffset <> 4 Then Return False

        ' The outer struct's third child, calculated only after fully
        ' returning from two levels of nested recursion - proves the
        ' context genuinely carried through rather than being reset.
        If intDResult.CalculatedAddress.ByteOffset <> 8 Then Return False

        Return True

    End Function

    ' Test 5: a UDT node (NodeType.UDT, via ForUdt) and a STRUCT node
    ' (NodeType.[Structure], via ForStructure) with the same Bool/Int/Real
    ' children must produce identical layouts - Sprint 4.2A gives UDT and
    ' STRUCT distinct NodeType values, but WalkNode still routes both
    ' through the exact same WalkStructure implementation, so this confirms
    ' that distinction is purely classificatory and never behavioral.
    Private Shared Function TestRecursion5_UdtMatchesStruct() As Boolean

        Dim structBool As Tag = NewTag("Bool1", "Bool")
        Dim structInt As Tag = NewTag("Int1", "Int")
        Dim structReal As Tag = NewTag("Real1", "Real")

        Dim udtBool As Tag = NewTag("Bool1", "Bool")
        Dim udtInt As Tag = NewTag("Int1", "Int")
        Dim udtReal As Tag = NewTag("Real1", "Real")

        Dim structNode = MemoryLayoutNode.ForStructure("Panel", {
            MemoryLayoutNode.ForPrimitive(structBool),
            MemoryLayoutNode.ForPrimitive(structInt),
            MemoryLayoutNode.ForPrimitive(structReal)
        })
        Dim udtNode = MemoryLayoutNode.ForUdt("Udt_Panel", {
            MemoryLayoutNode.ForPrimitive(udtBool),
            MemoryLayoutNode.ForPrimitive(udtInt),
            MemoryLayoutNode.ForPrimitive(udtReal)
        })

        Dim calculator As New MemoryLayoutCalculator()
        Dim structResults = calculator.Calculate({structNode})
        Dim udtResults = calculator.Calculate({udtNode})

        Dim structBoolResult = FindResult(structResults, structBool)
        Dim udtBoolResult = FindResult(udtResults, udtBool)
        Dim structIntResult = FindResult(structResults, structInt)
        Dim udtIntResult = FindResult(udtResults, udtInt)
        Dim structRealResult = FindResult(structResults, structReal)
        Dim udtRealResult = FindResult(udtResults, udtReal)

        If structBoolResult Is Nothing OrElse udtBoolResult Is Nothing OrElse
           structIntResult Is Nothing OrElse udtIntResult Is Nothing OrElse
           structRealResult Is Nothing OrElse udtRealResult Is Nothing Then Return False

        If structBoolResult.CalculatedAddress.ByteOffset <> udtBoolResult.CalculatedAddress.ByteOffset Then Return False
        If structBoolResult.CalculatedAddress.BitOffset <> udtBoolResult.CalculatedAddress.BitOffset Then Return False
        If structIntResult.CalculatedAddress.ByteOffset <> udtIntResult.CalculatedAddress.ByteOffset Then Return False
        If structRealResult.CalculatedAddress.ByteOffset <> udtRealResult.CalculatedAddress.ByteOffset Then Return False

        Return AssertBoolIntReal(structResults, structBool, structInt, structReal) AndAlso
               AssertBoolIntReal(udtResults, udtBool, udtInt, udtReal)

    End Function

    ' Explicitly confirms a STRUCT node is never itself a result - only its
    ' (eventual, possibly deeply nested) leaves are.
    Private Shared Function TestRecursion_StructNodesNeverAppearInResults() As Boolean

        Dim leaf As Tag = NewTag("OnlyLeaf", "Bool")

        Dim inner = MemoryLayoutNode.ForStructure("Inner", {MemoryLayoutNode.ForPrimitive(leaf)})
        Dim outer = MemoryLayoutNode.ForStructure("Outer", {inner})

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({outer})

        Return results.Count = 1 AndAlso FindResult(results, leaf) IsNot Nothing

    End Function

    ' Sprint 4.2A, section 6: Root -> Structure -> UDT -> Primitive must
    ' produce identical offsets to the flat baseline (Test 1) regardless of
    ' nesting depth or which container NodeTypes are involved - Root,
    ' Structure, and UDT all route through the same WalkStructure, so a
    ' three-deep chain of all three must be exactly as transparent to the
    ' cursor as a single Structure was in Test 2/3.
    Private Shared Function TestRecursion6_RootStructureUdtChainMatchesFlat() As Boolean

        Dim boolTag As Tag = NewTag("Bool1", "Bool")
        Dim intTag As Tag = NewTag("Int1", "Int")
        Dim realTag As Tag = NewTag("Real1", "Real")

        Dim chain = MemoryLayoutNode.ForRoot("Root", {
            MemoryLayoutNode.ForStructure("Struct", {
                MemoryLayoutNode.ForUdt("Udt", {
                    MemoryLayoutNode.ForPrimitive(boolTag),
                    MemoryLayoutNode.ForPrimitive(intTag),
                    MemoryLayoutNode.ForPrimitive(realTag)
                })
            })
        })

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({chain})

        If results.Count <> 3 Then Return False ' Root/Structure/UDT containers never appear

        Return AssertBoolIntReal(results, boolTag, intTag, realTag)

    End Function

    ' ===================================================================
    ' Sprint 4.3 - array layout traversal.
    ' ===================================================================

    ' Test 1: Array of INT, INT[5] - identical spacing to Sprint 4.1's
    ' TestIntAlignment (5 flat Int siblings), since an array of primitive is
    ' just N repetitions of the same 2-byte-aligned allocation. All 5
    ' results reference the SAME template Tag (Sprint 4.3A - never cloned),
    ' distinguished by ArrayIndices {1}..{5}.
    Private Shared Function TestArray1_ArrayOfInt() As Boolean

        Dim templateTag As Tag = NewTag("Value", "Int")
        Dim arrayNode = MemoryLayoutNode.ForArray("IntArray", elementCount:=5, elementTemplate:=MemoryLayoutNode.ForPrimitive(templateTag))

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 5 Then Return False
        If CountResultsForTag(results, templateTag) <> 5 Then Return False

        Dim expected() As Integer = {0, 2, 4, 6, 8}
        For i As Integer = 0 To 4
            Dim result = FindResultForElement(results, templateTag, i + 1)
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expected(i) Then Return False
        Next

        Return True

    End Function

    ' Test 2: Array of BOOL, BOOL[16] - verifies bit packing continues
    ' correctly across the byte boundary at element 9 (16 bools = exactly
    ' two full bytes: elements 1-8 fill byte 0 bits 0-7, elements 9-16 fill
    ' byte 1 bits 0-7).
    Private Shared Function TestArray2_ArrayOfBool_BitPackingAcrossBytes() As Boolean

        Dim templateTag As Tag = NewTag("Flag", "Bool")
        Dim arrayNode = MemoryLayoutNode.ForArray("BoolArray", elementCount:=16, elementTemplate:=MemoryLayoutNode.ForPrimitive(templateTag))

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 16 Then Return False

        For i As Integer = 0 To 15

            Dim result = FindResultForElement(results, templateTag, i + 1)
            If result Is Nothing Then Return False

            Dim expectedByte As Integer = i \ 8
            Dim expectedBit As Integer = i Mod 8

            If result.CalculatedAddress.ByteOffset <> expectedByte Then Return False
            If result.CalculatedAddress.BitOffset <> expectedBit Then Return False
            If result.CalculatedAddress.AddressKind <> AddressKind.DBX Then Return False

        Next

        Return True

    End Function

    ' Test 3: Array of REAL, REAL[5] - each element 4-byte aligned; already
    ' aligned throughout since 4 divides every element's own 4-byte size.
    Private Shared Function TestArray3_ArrayOfReal() As Boolean

        Dim templateTag As Tag = NewTag("Value", "Real")
        Dim arrayNode = MemoryLayoutNode.ForArray("RealArray", elementCount:=5, elementTemplate:=MemoryLayoutNode.ForPrimitive(templateTag))

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 5 Then Return False

        Dim expected() As Integer = {0, 4, 8, 12, 16}
        For i As Integer = 0 To 4
            Dim result = FindResultForElement(results, templateTag, i + 1)
            If result Is Nothing Then Return False
            If result.CalculatedAddress.ByteOffset <> expected(i) Then Return False
        Next

        Return True

    End Function

    ' Test 4: Array of STRUCT { Bool, Int, Real } x 5. Each element's own
    ' internal layout is exactly Sprint 4.2's Test 1/2 (Bool@+0.0, Int@+2,
    ' Real@+4), and because that element happens to total exactly 8 bytes
    ' (already a multiple of Real's own 4-byte alignment), consecutive
    ' elements land on a clean 8-byte stride with no gap: 0, 8, 16, 24, 32.
    Private Shared Function TestArray4_ArrayOfStruct() As Boolean

        Dim boolTemplate As Tag = NewTag("Flag", "Bool")
        Dim intTemplate As Tag = NewTag("Count", "Int")
        Dim realTemplate As Tag = NewTag("Value", "Real")

        Dim structTemplate = MemoryLayoutNode.ForStructure("Element", {
            MemoryLayoutNode.ForPrimitive(boolTemplate),
            MemoryLayoutNode.ForPrimitive(intTemplate),
            MemoryLayoutNode.ForPrimitive(realTemplate)
        })
        Dim arrayNode = MemoryLayoutNode.ForArray("StructArray", elementCount:=5, elementTemplate:=structTemplate)

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 15 Then Return False ' 5 elements x 3 leaves, no struct/array node itself

        Return VerifyStructArrayLayout(results, boolTemplate, intTemplate, realTemplate, elementStrideBytes:=8)

    End Function

    ' Test 5: Array of UDT must produce an identical layout to Array of
    ' STRUCT (Test 4) - UDT and Structure share the exact same WalkStructure
    ' implementation, so there is nothing array-specific left to duplicate
    ' between them either.
    Private Shared Function TestArray5_ArrayOfUdtMatchesArrayOfStruct() As Boolean

        Dim boolTemplate As Tag = NewTag("Flag", "Bool")
        Dim intTemplate As Tag = NewTag("Count", "Int")
        Dim realTemplate As Tag = NewTag("Value", "Real")

        Dim udtTemplate = MemoryLayoutNode.ForUdt("Element", {
            MemoryLayoutNode.ForPrimitive(boolTemplate),
            MemoryLayoutNode.ForPrimitive(intTemplate),
            MemoryLayoutNode.ForPrimitive(realTemplate)
        })
        Dim arrayNode = MemoryLayoutNode.ForArray("UdtArray", elementCount:=5, elementTemplate:=udtTemplate)

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 15 Then Return False

        Return VerifyStructArrayLayout(results, boolTemplate, intTemplate, realTemplate, elementStrideBytes:=8)

    End Function

    ' Shared assertion for Test 4/5 - both must produce exactly five
    ' (Bool@+0.0, Int@+2, Real@+4) triples, at strides of elementStrideBytes
    ' apart, starting at byte 0, using ArrayIndices {1}..{5} to pick out
    ' each element's own copy (all sharing the same three template Tags).
    Private Shared Function VerifyStructArrayLayout(results As IReadOnlyList(Of MemoryLayoutResult), boolTemplate As Tag, intTemplate As Tag, realTemplate As Tag, elementStrideBytes As Integer) As Boolean

        If CountResultsForTag(results, boolTemplate) <> 5 Then Return False
        If CountResultsForTag(results, intTemplate) <> 5 Then Return False
        If CountResultsForTag(results, realTemplate) <> 5 Then Return False

        For i As Integer = 0 To 4

            Dim elementBase As Integer = i * elementStrideBytes

            Dim boolResult = FindResultForElement(results, boolTemplate, i + 1)
            Dim intResult = FindResultForElement(results, intTemplate, i + 1)
            Dim realResult = FindResultForElement(results, realTemplate, i + 1)
            If boolResult Is Nothing OrElse intResult Is Nothing OrElse realResult Is Nothing Then Return False

            If boolResult.CalculatedAddress.ByteOffset <> elementBase Then Return False
            If boolResult.CalculatedAddress.BitOffset <> 0 Then Return False
            If intResult.CalculatedAddress.ByteOffset <> elementBase + 2 Then Return False
            If realResult.CalculatedAddress.ByteOffset <> elementBase + 4 Then Return False

        Next

        Return True

    End Function

    ' Test 6: STRUCT { Int, Array[1..3] of Bool, Real } - verifies recursion
    ' continues correctly across a struct-then-array-then-struct-sibling
    ' sequence, entirely through the existing dispatch (no special casing
    ' for "the child after an array"). IntBefore is 2-byte aligned from a
    ' clean start (@0); three Bools bit-pack immediately after (@2.0, 2.1,
    ' 2.2 - byte 2 is left with 5 unused bits); RealAfter must flush that
    ' partial byte (2 -> 3) then 4-byte align (3 -> 4) before landing @4.
    Private Shared Function TestArray6_StructContainingArray() As Boolean

        Dim intBefore As Tag = NewTag("IntBefore", "Int")
        Dim realAfter As Tag = NewTag("RealAfter", "Real")
        Dim boolTemplate As Tag = NewTag("Flag", "Bool")

        Dim arrayNode = MemoryLayoutNode.ForArray("Flags", elementCount:=3, elementTemplate:=MemoryLayoutNode.ForPrimitive(boolTemplate))

        Dim structNode = MemoryLayoutNode.ForStructure("Container", {
            MemoryLayoutNode.ForPrimitive(intBefore),
            arrayNode,
            MemoryLayoutNode.ForPrimitive(realAfter)
        })

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({structNode})

        If results.Count <> 5 Then Return False ' IntBefore, 3 Bools, RealAfter - struct/array containers absent

        Dim intBeforeResult = FindResult(results, intBefore)
        If intBeforeResult Is Nothing Then Return False
        If intBeforeResult.CalculatedAddress.ByteOffset <> 0 Then Return False

        Dim flag1 = FindResultForElement(results, boolTemplate, 1)
        Dim flag2 = FindResultForElement(results, boolTemplate, 2)
        Dim flag3 = FindResultForElement(results, boolTemplate, 3)
        If flag1 Is Nothing OrElse flag2 Is Nothing OrElse flag3 Is Nothing Then Return False

        If flag1.CalculatedAddress.ByteOffset <> 2 OrElse flag1.CalculatedAddress.BitOffset <> 0 Then Return False
        If flag2.CalculatedAddress.ByteOffset <> 2 OrElse flag2.CalculatedAddress.BitOffset <> 1 Then Return False
        If flag3.CalculatedAddress.ByteOffset <> 2 OrElse flag3.CalculatedAddress.BitOffset <> 2 Then Return False

        Dim realAfterResult = FindResult(results, realAfter)
        If realAfterResult Is Nothing Then Return False
        If realAfterResult.CalculatedAddress.ByteOffset <> 4 Then Return False

        Return True

    End Function

    ' Array/Structure/UDT/Root container nodes must never produce a result
    ' themselves - only leaves do, no matter how deeply an array nests them.
    Private Shared Function TestArray_ContainerNodesNeverAppearInResults() As Boolean

        Dim leafTemplate As Tag = NewTag("Value", "Byte")
        Dim arrayNode = MemoryLayoutNode.ForArray("Bytes", elementCount:=4, elementTemplate:=MemoryLayoutNode.ForPrimitive(leafTemplate))

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        Return results.Count = 4

    End Function

    ' ===================================================================
    ' Sprint 4.3A - no cloning / no Guid generation / pure calculation
    ' engine coverage.
    ' ===================================================================

    ' Directly confirms what Sprint 4.3A changed: every array element's
    ' result references the SAME original node/Tag object (never a clone,
    ' never a new Guid), and is distinguished purely by ArrayIndices.
    Private Shared Function TestArray_NoCloningNoGuids() As Boolean

        Dim templateTag As Tag = NewTag("Value", "Int")
        Dim originalId As Guid = templateTag.Id
        Dim templateNode As MemoryLayoutNode = MemoryLayoutNode.ForPrimitive(templateTag)
        Dim arrayNode = MemoryLayoutNode.ForArray("MyArray", elementCount:=3, elementTemplate:=templateNode)

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 3 Then Return False

        For Each r As MemoryLayoutResult In results

            ' No cloning: every result references the exact same original
            ' node and Tag instance - never a copy.
            If Not (r.Node Is templateNode) Then Return False
            If Not (r.Node.Tag Is templateTag) Then Return False

            ' No new Guid: the Tag's identity is exactly what it was before
            ' Calculate ever ran.
            If r.Node.Tag.Id <> originalId Then Return False

            ' Exactly one array index, at the single array level this
            ' element came from.
            If r.ArrayIndices.Count <> 1 Then Return False

        Next

        ' Each element is distinguished purely by ArrayIndices, not by
        ' object identity - three results, three different indices, over
        ' the SAME node/Tag.
        Dim indices As New List(Of Integer)
        For Each r As MemoryLayoutResult In results
            indices.Add(r.ArrayIndices(0))
        Next
        indices.Sort()

        If indices(0) <> 1 OrElse indices(1) <> 2 OrElse indices(2) <> 3 Then Return False

        ' Offsets themselves are still correct and distinct per element.
        Dim result1 = FindResultForElement(results, templateTag, 1)
        Dim result2 = FindResultForElement(results, templateTag, 2)
        Dim result3 = FindResultForElement(results, templateTag, 3)
        If result1 Is Nothing OrElse result2 Is Nothing OrElse result3 Is Nothing Then Return False

        Return result1.CalculatedAddress.ByteOffset = 0 AndAlso
               result2.CalculatedAddress.ByteOffset = 2 AndAlso
               result3.CalculatedAddress.ByteOffset = 4

    End Function

    ' A large array (1000 elements) completes and produces exactly 1000
    ' results with correctly spaced offsets - an indirect sanity check that
    ' nothing scales worse than the O(N) result records themselves (no
    ' per-element Tag/Node/hierarchy clone is being built up alongside them
    ' anymore).
    Private Shared Function TestArray_LargeArrayNoBlowup() As Boolean

        Dim templateTag As Tag = NewTag("Value", "Byte")
        Dim arrayNode = MemoryLayoutNode.ForArray("BigArray", elementCount:=1000, elementTemplate:=MemoryLayoutNode.ForPrimitive(templateTag))

        Dim calculator As New MemoryLayoutCalculator()
        Dim results = calculator.Calculate({arrayNode})

        If results.Count <> 1000 Then Return False

        Dim first = FindResultForElement(results, templateTag, 1)
        Dim last = FindResultForElement(results, templateTag, 1000)
        If first Is Nothing OrElse last Is Nothing Then Return False

        Return first.CalculatedAddress.ByteOffset = 0 AndAlso last.CalculatedAddress.ByteOffset = 999

    End Function

    Private Shared Function AssertBoolIntReal(results As IReadOnlyList(Of MemoryLayoutResult), boolTag As Tag, intTag As Tag, realTag As Tag) As Boolean

        Dim boolResult = FindResult(results, boolTag)
        Dim intResult = FindResult(results, intTag)
        Dim realResult = FindResult(results, realTag)
        If boolResult Is Nothing OrElse intResult Is Nothing OrElse realResult Is Nothing Then Return False

        If boolResult.CalculatedAddress.ByteOffset <> 0 Then Return False
        If boolResult.CalculatedAddress.BitOffset <> 0 Then Return False
        If boolResult.CalculatedAddress.AddressKind <> AddressKind.DBX Then Return False

        If intResult.CalculatedAddress.ByteOffset <> 2 Then Return False
        If intResult.CalculatedAddress.AddressKind <> AddressKind.DBW Then Return False

        If realResult.CalculatedAddress.ByteOffset <> 4 Then Return False
        If realResult.CalculatedAddress.AddressKind <> AddressKind.DBD Then Return False

        Return True

    End Function

End Class
#End If
