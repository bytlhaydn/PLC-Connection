''' <summary>
''' Sprint 4.1 - TIA Memory Layout Engine Foundation: calculates Siemens
''' Standard Access Data Block memory offsets, using the currently verified
''' primitive layout rules only.
''' </summary>
''' <remarks>
''' Completely independent from TagRepository, PLCService, the TIA Import
''' workflow, SQLite, Tag Manager, PLC Monitor, and Watch Table - it takes an
''' in-memory MemoryLayoutNode tree (whose leaves wrap Tag objects purely as
''' plain Name + DataType data, not through any repository) and returns
''' calculated results in memory. No side effects, no repository writes, no
''' database access, no UI.
'''
''' Stateless and reusable: every call to Calculate creates its own fresh
''' MemoryLayoutContext, so one MemoryLayoutCalculator instance can safely
''' calculate multiple, unrelated Data Blocks.
'''
''' Sprint 4.1A - Memory Layout Engine Architecture Refinement: every
''' datatype-specific constant (size, alignment, address kind, bit/string
''' nature) was moved out of this class and into PrimitiveTypeResolver -
''' AllocatePrimitive below is one uniform code path driven entirely by the
''' PrimitiveTypeInfo the resolver returns, with no per-type Select Case of
''' its own.
'''
''' Sprint 4.2 - Recursive Structure Layout Engine: added recursive
''' traversal for STRUCT/nested STRUCT/UDT container nodes. The Sprint 4.1/
''' 4.1A primitive allocator - FlushBits/Align/AllocateBits/AllocateBytes/
''' AllocatePrimitive - is completely unchanged; WalkPrimitive is the only
''' caller of AllocatePrimitive. A container node itself never allocates
''' anything and never appears in the results - only its children do, over
''' the same MemoryLayoutContext the caller already had (never reset).
'''
''' Sprint 4.2A - Recursive Layout Engine Architecture Refinement: WalkNode
''' switches on the explicit MemoryLayoutNode.NodeType instead of an
''' inferred "IsStructure" check, and the child-traversal loop is the single
''' VisitChildren helper every container-shaped case calls. Root/Structure/
''' UDT/ArrayElement all route through the exact same WalkStructure
''' implementation - there has never been, and still is not, a second
''' allocation or traversal algorithm.
'''
''' Sprint 4.3 - Array Layout Engine: added WalkArray, repeating an Array
''' node's ElementTemplate ElementCount times over the same shared context.
'''
''' Sprint 4.3A - Array Engine Architecture Refinement: this class no longer
''' clones anything. Sprint 4.3's WalkArray fabricated a new Tag (and a new
''' Guid) per array element purely so each element's leaf could be a unique
''' key in a Dictionary(Of Tag, CalculatedMemoryAddress) - that dictionary
''' is gone. Calculate now returns IReadOnlyList(Of MemoryLayoutResult):
''' every result references the ORIGINAL node/Tag the caller supplied
''' (the same template node is referenced by every one of its array
''' element's results), disambiguated by an ArrayIndices path threaded
''' through the recursion instead of by object identity. This is a pure
''' calculation engine now - it consumes the imported hierarchy and
''' produces layout results only, never manufacturing an imported object it
''' was not given.
'''
''' Sprint 4.5A - Production Validation Architecture Cleanup: removed the
''' last validation-specific logic from this class (WalkArray's stride
''' self-consistency guard and its CalculateArrayStride probe, added in
''' 4.3A and adjusted in 4.5) - this class now only calculates. Nothing in
''' here references, imports, or is aware of anything under the validation
''' layer (RealDataBlock*/Validation*/ArrayStrideConsistencyValidator); the
''' dependency runs one way, from that layer to this one.
''' </remarks>
Public Class MemoryLayoutCalculator

    ''' <summary>
    ''' Calculates a Standard Access memory layout for <paramref name="rootNode"/>,
    ''' a sequence of top-level nodes (each either a primitive leaf or a
    ''' container) in declaration order.
    ''' </summary>
    ''' <param name="rootNode">
    ''' The top-level nodes to calculate, in declaration order. Only
    ''' MemoryLayoutNode.Tag.Name/DataType are read for Primitive leaves, and
    ''' MemoryLayoutNode.Children/ElementTemplate for container node types -
    ''' Calculate never queries or writes through TagRepository, and never
    ''' creates a Tag, a Guid, or a copy of any node it is given.
    ''' </param>
    ''' <returns>
    ''' One MemoryLayoutResult per leaf member, each referencing the exact
    ''' node instance that produced it. Container nodes (Root/Structure/UDT/
    ''' Array) never produce a result of their own - only their leaves do. A
    ''' leaf reached through N nested arrays produces one result per
    ''' combination of element indices, all sharing the same Node reference
    ''' and distinguished only by ArrayIndices.
    ''' </returns>
    ''' <exception cref="NotSupportedException">
    ''' Thrown for any Primitive leaf whose DataType PrimitiveTypeResolver
    ''' does not recognize - by design, per this engine's current scope.
    ''' </exception>
    Public Function Calculate(rootNode As IEnumerable(Of MemoryLayoutNode)) As IReadOnlyList(Of MemoryLayoutResult)

        If rootNode Is Nothing Then
            Throw New ArgumentNullException(NameOf(rootNode))
        End If

        Dim context As New MemoryLayoutContext()
        Dim results As New List(Of MemoryLayoutResult)

        VisitChildren(rootNode, context, Array.Empty(Of Integer)(), results)

        Return results

    End Function

    ' ---------------------------------------------------------------
    ' Sprint 4.2/4.2A/4.3/4.3A - recursive traversal. None of these touch
    ' the offset arithmetic directly - WalkPrimitive is the only path into
    ' AllocatePrimitive, so there is exactly one place that ever advances
    ' MemoryLayoutContext. arrayIndices is threaded through, read-only,
    ' every step of the way - only WalkArray ever builds a new (longer) one,
    ' to pass down into the element it is about to walk.
    ' ---------------------------------------------------------------

    ''' <summary>
    ''' Walks a sequence of sibling nodes in declaration order, over the same
    ''' shared context. The one and only child-traversal loop in this class -
    ''' Calculate's top-level walk and WalkStructure's nested walk both call
    ''' this instead of each looping independently.
    ''' </summary>
    Private Sub VisitChildren(nodes As IEnumerable(Of MemoryLayoutNode), context As MemoryLayoutContext, arrayIndices As IReadOnlyList(Of Integer), results As List(Of MemoryLayoutResult))

        For Each node As MemoryLayoutNode In nodes
            WalkNode(node, context, arrayIndices, results)
        Next

    End Sub

    ''' <summary>
    ''' Dispatches one node purely by its explicit NodeType - never by
    ''' inspecting Tag.DataType text or by checking whether Children happens
    ''' to be populated. Root/Structure/UDT/ArrayElement all share the one
    ''' WalkStructure implementation; Array has its own method (WalkArray)
    ''' since it alone needs to repeat a template rather than simply walk an
    ''' already-given list.
    ''' </summary>
    Private Sub WalkNode(node As MemoryLayoutNode, context As MemoryLayoutContext, arrayIndices As IReadOnlyList(Of Integer), results As List(Of MemoryLayoutResult))

        Select Case node.NodeType

            Case MemoryLayoutNodeType.Primitive
                WalkPrimitive(node, context, arrayIndices, results)

            Case MemoryLayoutNodeType.Root, MemoryLayoutNodeType.[Structure], MemoryLayoutNodeType.UDT, MemoryLayoutNodeType.ArrayElement
                WalkStructure(node, context, arrayIndices, results)

            Case MemoryLayoutNodeType.[Array]
                WalkArray(node, context, arrayIndices, results)

            Case Else
                Throw New NotSupportedException($"Unrecognized MemoryLayoutNodeType '{node.NodeType}'.")

        End Select

    End Sub

    ''' <summary>
    ''' A Root/Structure/UDT/ArrayElement node consumes no memory of its own
    ''' and never produces a result - it only walks its children, using the
    ''' exact same MemoryLayoutContext instance the caller passed in (never a
    ''' fresh one), so nesting is transparent to the byte/bit cursor. This is
    ''' the one implementation all four of those NodeType values share.
    ''' (ArrayElement is retained in the enum and here for forward/defensive
    ''' compatibility - Sprint 4.3A's WalkArray no longer constructs one
    ''' itself, see WalkArray's remarks.)
    ''' </summary>
    Private Sub WalkStructure(node As MemoryLayoutNode, context As MemoryLayoutContext, arrayIndices As IReadOnlyList(Of Integer), results As List(Of MemoryLayoutResult))

        VisitChildren(node.Children, context, arrayIndices, results)

    End Sub

    ''' <summary>
    ''' A primitive leaf resolves its Tag.DataType, allocates it, and records
    ''' a result referencing this exact node (never a copy) plus whatever
    ''' array path led here. The only place in this recursive traversal that
    ''' calls AllocatePrimitive.
    ''' </summary>
    Private Sub WalkPrimitive(node As MemoryLayoutNode, context As MemoryLayoutContext, arrayIndices As IReadOnlyList(Of Integer), results As List(Of MemoryLayoutResult))

        Dim info As PrimitiveTypeInfo = PrimitiveTypeResolver.Resolve(node.Tag.DataType)
        Dim address As CalculatedMemoryAddress = AllocatePrimitive(context, info)

        results.Add(New MemoryLayoutResult(node, address, arrayIndices))

    End Sub

    ''' <summary>
    ''' Sprint 4.3A: repeats node.ElementTemplate node.ElementCount times
    ''' over the same shared context, WITHOUT cloning it - each iteration
    ''' walks the identical template node object again (WalkNode does not
    ''' mutate what it is given), with a longer ArrayIndices path
    ''' distinguishing element 1's results from element 2's, instead of a
    ''' fabricated per-element Tag distinguishing them. The Array node
    ''' itself never produces a result, and consecutive elements are never
    ''' given extra padding beyond what the template's own primitive rules
    ''' would already produce.
    ''' </summary>
    ''' <remarks>
    ''' Sprint 4.5A - Production Validation Architecture Cleanup: this method
    ''' no longer probes or cross-checks its own stride against anything -
    ''' Sprint 4.3A/4.5's in-loop self-consistency guard (and the
    ''' CalculateArrayStride probe that fed it) has been removed entirely
    ''' from this production class. That guard was a validation concern, not
    ''' a calculation one: WalkNode/AllocatePrimitive are the only things
    ''' that ever determine an element's real offset, and they are always
    ''' correct on their own (context-aware, unchanged since Sprint 4.1) -
    ''' the guard only ever re-checked their own output after the fact.
    ''' Equivalent post-hoc consistency checking, when wanted, now lives
    ''' entirely outside this class, in the validation layer
    ''' (ArrayStrideConsistencyValidator), which depends on this class's
    ''' public Calculate output only - this class has no reciprocal
    ''' knowledge of it.
    ''' </remarks>
    Private Sub WalkArray(node As MemoryLayoutNode, context As MemoryLayoutContext, arrayIndices As IReadOnlyList(Of Integer), results As List(Of MemoryLayoutResult))

        For elementIndex As Integer = 1 To node.ElementCount

            Dim elementIndices As New List(Of Integer)(arrayIndices)
            elementIndices.Add(elementIndex)

            WalkNode(node.ElementTemplate, context, elementIndices, results)

        Next

    End Sub

    ' ---------------------------------------------------------------
    ' Sprint 4.1/4.1A primitive allocator - UNCHANGED by Sprint 4.2, 4.2A,
    ' 4.3, or 4.3A. Each helper still does exactly one job; WalkPrimitive
    ' above is the only caller of AllocatePrimitive.
    ' ---------------------------------------------------------------

    ''' <summary>
    ''' Closes out any in-progress bit-packing run - if CurrentBitOffset is
    ''' nonzero, advances to the start of the next byte and resets it to 0.
    ''' Every non-bit type starts on a fresh byte, never mid-byte.
    ''' </summary>
    Private Sub FlushBits(context As MemoryLayoutContext)

        If context.CurrentBitOffset > 0 Then
            context.CurrentByteOffset += 1
            context.CurrentBitOffset = 0
        End If

    End Sub

    ''' <summary>
    ''' Rounds CurrentByteOffset up to the next multiple of
    ''' <paramref name="alignment"/>, if it is not already aligned. An
    ''' alignment of 1 is always a no-op, which is how Byte/String (no real
    ''' alignment requirement beyond flushing bits) share this same code
    ''' path with Word/DWord/LReal instead of needing a special case.
    ''' Callers are responsible for calling FlushBits first - Align only
    ''' ever operates on a byte-level cursor.
    ''' </summary>
    Private Sub Align(context As MemoryLayoutContext, alignment As Integer)

        Dim remainder As Integer = context.CurrentByteOffset Mod alignment

        If remainder <> 0 Then
            context.CurrentByteOffset += (alignment - remainder)
        End If

    End Sub

    ''' <summary>
    ''' Allocates exactly one bit at the current cursor position (BOOL's
    ''' allocation unit) and advances the cursor - after bit 7, rolls over
    ''' to the next byte at bit 0.
    ''' </summary>
    Private Function AllocateBits(context As MemoryLayoutContext) As (ByteOffset As Integer, BitOffset As Integer)

        Dim allocated = (ByteOffset:=context.CurrentByteOffset, BitOffset:=context.CurrentBitOffset)

        context.CurrentBitOffset += 1

        If context.CurrentBitOffset > 7 Then
            context.CurrentByteOffset += 1
            context.CurrentBitOffset = 0
        End If

        Return allocated

    End Function

    ''' <summary>
    ''' Allocates <paramref name="count"/> whole bytes starting at the
    ''' current cursor position and advances the cursor past them. Callers
    ''' are responsible for calling FlushBits (and Align, where the type
    ''' requires it) first.
    ''' </summary>
    Private Function AllocateBytes(context As MemoryLayoutContext, count As Integer) As Integer

        Dim byteOffset As Integer = context.CurrentByteOffset
        context.CurrentByteOffset += count
        Return byteOffset

    End Function

    ''' <summary>
    ''' The one place a primitive is actually allocated - entirely driven by
    ''' <paramref name="info"/> (from PrimitiveTypeResolver), with no
    ''' datatype-specific constant of its own. Bit types (IsBitType) bit-pack
    ''' via AllocateBits; every other type flushes any pending bits, aligns
    ''' to info.Alignment, then consumes info.Size bytes.
    ''' </summary>
    Private Function AllocatePrimitive(context As MemoryLayoutContext, info As PrimitiveTypeInfo) As CalculatedMemoryAddress

        If info.IsBitType Then

            Dim bits = AllocateBits(context)

            Return New CalculatedMemoryAddress With {
                .ByteOffset = bits.ByteOffset,
                .BitOffset = bits.BitOffset,
                .AddressKind = info.AddressKind
            }

        End If

        FlushBits(context)
        Align(context, info.Alignment)

        Return New CalculatedMemoryAddress With {
            .ByteOffset = AllocateBytes(context, info.Size),
            .AddressKind = info.AddressKind
        }

    End Function

End Class
