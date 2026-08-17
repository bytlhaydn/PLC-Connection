''' <summary>
''' Sprint 4.4 - Repository Integration &amp; Automatic Address Generation:
''' orchestrates the "Tag Tree Builder -&gt; MemoryLayoutCalculator -&gt;
''' PlcAddressFormatter" pipeline stages for one imported Data Block.
''' </summary>
''' <remarks>
''' Has no TagRepository/TIA Openness/pipe dependency of its own - it takes
''' an IMemoryLayoutInput and a DB number, and returns one
''' TagAddressGenerationResult per node. The caller (TIAProjectService)
''' decides what to do with the repository.
'''
''' Sprint 4.4A - Address Generation Architecture Refinement:
''' - Consumes IMemoryLayoutInput instead of IReadOnlyList(Of Tag) directly
'''   - this service no longer knows or cares that today's only real input
'''   (FlatTagLayoutInput) happens to be built from TIA import's flattened
'''   candidate sequence. That knowledge moved to FlatTagLayoutInput.
''' - Depends on IAddressFormatter instead of the concrete
'''   PlcAddressFormatter class, constructor-injected (defaulting to
'''   PlcAddressFormatter so every existing call site is unaffected).
''' - Failures are classified into AddressGenerationFailureReason, never a
'''   free-text string - see TagAddressGenerationResult.FailureMessage for
'''   the (enum-derived) human-readable form.
''' - Only reads MemoryLayoutResult's public contract (Node, CalculatedAddress)
'''   - never anything calculator-internal.
''' No offset, address, or unsupported/tail-poisoning/string-handling
''' behaviour changed from Sprint 4.4.
'''
''' "Tag Tree Builder": FlatTagLayoutInput builds one MemoryLayoutNode per
''' Tag, in the exact order supplied - not a hierarchical Structure/Array
''' tree reconstructed from dotted/bracketed TagName text. See
''' FlatTagLayoutInput's own remarks for why a flat sequence is sufficient,
''' including for array-of-STRUCT/UDT members.
'''
''' Sprint 4.4B - Production Array Detection: a scalar array (e.g.
''' "Array[1..22] of Byte") is now a real MemoryLayoutNode.ForArray, built
''' by FlatTagLayoutInput and carrying the array's own real Tag (stamped
''' directly onto the Array node - WalkArray never reads it, so this has no
''' effect on calculation). Since that Tag's DataType is the whole array's
''' declared text (never recognized by PrimitiveTypeResolver, by design),
''' this class now: (1) decides supportability per-node via
''' TryIsSupportedNode, which for an Array node checks its ElementTemplate
''' instead of the array's own DataType text; (2) after Calculate,
''' recognizes each array's first-element result (ArrayIndices = {1}, found
''' via arrayNodeByElementTemplate) and additionally records that address
''' under the array's own real Tag - its base/representative address, since
''' one Tag row cannot hold N per-element addresses. No offset/alignment/
''' recursion logic changed to do this; it only affects which Tag a
''' result's address is recorded against.
'''
''' MemoryLayoutCalculator.Calculate is invoked at most once per
''' GenerateAddresses call (never once per tag), and is not modified by
''' this sprint. PrimitiveTypeResolver.Resolve is called directly (not
''' reimplemented) purely to test supportability ahead of the batch
''' Calculate call.
''' </remarks>
Public Class TagAddressGenerationService

    Private ReadOnly _formatter As IAddressFormatter

    ''' <summary>Uses PlcAddressFormatter (Siemens S7 addressing) - this project's only formatter today.</summary>
    Public Sub New()
        Me.New(New PlcAddressFormatter())
    End Sub

    ''' <summary>Allows a different IAddressFormatter to be substituted (e.g. for testing, or a future non-Siemens vendor).</summary>
    Public Sub New(formatter As IAddressFormatter)
        _formatter = formatter
    End Sub

    ''' <summary>
    ''' Calculates and formats an address for every node in
    ''' <paramref name="input"/> that MemoryLayoutCalculator/IAddressFormatter
    ''' can resolve, in the order given. Never mutates any Tag - callers
    ''' apply the returned addresses themselves.
    ''' </summary>
    ''' <param name="input">The Data Block's members to calculate, in declaration order.</param>
    ''' <param name="dbNumber">
    ''' The Data Block's number, used only for formatting - never for
    ''' calculation. Nothing if TIA Openness could not report it, in which
    ''' case every node is returned unresolved (MissingDBNumber).
    ''' </param>
    Public Function GenerateAddresses(input As IMemoryLayoutInput, dbNumber As Integer?) As IReadOnlyList(Of TagAddressGenerationResult)

        Dim nodes As IReadOnlyList(Of MemoryLayoutNode) = input.Nodes

        Dim results As New List(Of TagAddressGenerationResult)

        If Not dbNumber.HasValue Then

            For Each node As MemoryLayoutNode In nodes
                results.Add(New TagAddressGenerationResult(node.Tag, Nothing, Nothing, AddressGenerationFailureReason.MissingDBNumber))
            Next

            Return results

        End If

        Dim failureByTag As New Dictionary(Of Tag, AddressGenerationFailureReason)
        Dim supportedPrefixNodes As New List(Of MemoryLayoutNode)
        Dim reachedUnsupported As Boolean = False

        ' Sprint 4.4, requirement 5: the moment an unsupported data type is
        ' hit, every tag after it in this flat sequence has an unknowable
        ' true offset too - its real memory consumption cannot be
        ' determined without a layout rule for it, so continuing to
        ' calculate past that point would be guessing, not calculating.
        For Each node As MemoryLayoutNode In nodes

            Dim tag As Tag = node.Tag

            If tag Is Nothing Then
                ' Defensive: every node FlatTagLayoutInput actually produces
                ' carries a Tag (a Primitive leaf has its own; an Array
                ' node has its whole array's real Tag stamped on - see
                ' FlatTagLayoutInput's remarks). A node with no Tag at all
                ' has nothing to report a result against.
                reachedUnsupported = True
                Continue For
            End If

            If reachedUnsupported Then
                failureByTag(tag) = AddressGenerationFailureReason.UnknownMemoryLayout
                Continue For
            End If

            If TryIsSupportedNode(node) Then
                supportedPrefixNodes.Add(node)
            Else
                reachedUnsupported = True
                failureByTag(tag) = AddressGenerationFailureReason.UnsupportedDataType
            End If

        Next

        Dim calculatedAddressByTag As New Dictionary(Of Tag, CalculatedMemoryAddress)
        Dim formattedAddressByTag As New Dictionary(Of Tag, String)

        If supportedPrefixNodes.Count > 0 Then

            ' Sprint 4.4B: an Array node's own real Tag (stamped on by
            ' FlatTagLayoutInput) can never be resolved directly -
            ' PrimitiveTypeResolver does not recognize array-shaped
            ' DataType text, by design, and never will (unmodified this
            ' sprint). Its base/first-element address is what the loop
            ' below assigns to that real Tag instead, once found - this
            ' map lets it recognize "this result is array X's first
            ' element" by matching Node references (WalkArray never clones
            ' ElementTemplate, so every element's result references the
            ' exact same node object).
            Dim arrayNodeByElementTemplate As New Dictionary(Of MemoryLayoutNode, MemoryLayoutNode)
            For Each node As MemoryLayoutNode In supportedPrefixNodes
                If node.NodeType = MemoryLayoutNodeType.[Array] Then
                    arrayNodeByElementTemplate(node.ElementTemplate) = node
                End If
            Next

            ' Exactly one Calculate call for this entire Data Block's
            ' supported prefix - never once per tag.
            Dim calculator As New MemoryLayoutCalculator()
            Dim layoutResults As IReadOnlyList(Of MemoryLayoutResult) = calculator.Calculate(supportedPrefixNodes)

            For Each layoutResult As MemoryLayoutResult In layoutResults

                ' Only MemoryLayoutResult's public contract is read here -
                ' Node and CalculatedAddress - never anything about how the
                ' calculator produced them.
                Dim tag As Tag = layoutResult.Node.Tag
                Dim calculatedAddress As CalculatedMemoryAddress = layoutResult.CalculatedAddress

                calculatedAddressByTag(tag) = calculatedAddress

                Dim formattedAddress As String = Nothing
                Dim formatted As Boolean = _formatter.TryFormat(dbNumber.Value, calculatedAddress, formattedAddress)

                If formatted Then
                    formattedAddressByTag(tag) = formattedAddress
                Else
                    failureByTag(tag) = ClassifyFormatFailure(calculatedAddress.AddressKind)
                End If

                Dim arrayNode As MemoryLayoutNode = Nothing

                If layoutResult.ArrayIndices IsNot Nothing AndAlso
                   layoutResult.ArrayIndices.Count = 1 AndAlso
                   layoutResult.ArrayIndices(0) = 1 AndAlso
                   arrayNodeByElementTemplate.TryGetValue(layoutResult.Node, arrayNode) Then

                    calculatedAddressByTag(arrayNode.Tag) = calculatedAddress

                    If formatted Then
                        formattedAddressByTag(arrayNode.Tag) = formattedAddress
                    Else
                        failureByTag(arrayNode.Tag) = ClassifyFormatFailure(calculatedAddress.AddressKind)
                    End If

                End If

            Next

        End If

        For Each node As MemoryLayoutNode In nodes

            Dim tag As Tag = node.Tag

            Dim calculatedAddress As CalculatedMemoryAddress = Nothing
            calculatedAddressByTag.TryGetValue(tag, calculatedAddress)

            Dim formattedAddress As String = Nothing

            If formattedAddressByTag.TryGetValue(tag, formattedAddress) Then
                results.Add(New TagAddressGenerationResult(tag, calculatedAddress, formattedAddress, AddressGenerationFailureReason.None))
            Else

                Dim reason As AddressGenerationFailureReason
                If Not failureByTag.TryGetValue(tag, reason) Then
                    reason = AddressGenerationFailureReason.UnknownMemoryLayout
                End If

                results.Add(New TagAddressGenerationResult(tag, calculatedAddress, Nothing, reason))

            End If

        Next

        Return results

    End Function

    ''' <summary>Classifies why IAddressFormatter could not format an otherwise-successfully-calculated address, by AddressKind - never by string.</summary>
    Private Shared Function ClassifyFormatFailure(addressKind As AddressKind) As AddressGenerationFailureReason

        Select Case addressKind

            Case AddressKind.DBString
                Return AddressGenerationFailureReason.UnknownStringFormat

            Case Else
                Return AddressGenerationFailureReason.UnknownAddressKind

        End Select

    End Function

    ''' <summary>
    ''' Checks whether PrimitiveTypeResolver recognizes
    ''' <paramref name="dataTypeText"/> without throwing. PrimitiveTypeResolver.Resolve
    ''' itself is unmodified and still throws NotSupportedException for
    ''' anything it does not recognize; this only catches that to decide
    ''' batching - it does not reimplement any resolution rule.
    ''' </summary>
    Private Function TryIsSupportedPrimitive(dataTypeText As String) As Boolean

        Try
            PrimitiveTypeResolver.Resolve(dataTypeText)
            Return True
        Catch ex As NotSupportedException
            Return False
        End Try

    End Function

    ''' <summary>
    ''' Sprint 4.4B: NodeType-aware supportability check - a Primitive
    ''' node is supported exactly as TryIsSupportedPrimitive already
    ''' decided (its own Tag.DataType); an Array node is supported only if
    ''' its ElementTemplate is (the array's own Tag carries the whole
    ''' array's declared text, e.g. "Array[1..22] of Byte", which
    ''' PrimitiveTypeResolver never recognizes - checking it directly would
    ''' incorrectly reject every array). Any other NodeType at this
    ''' top-level position is not one FlatTagLayoutInput produces today, so
    ''' it is treated as unsupported rather than guessed.
    ''' </summary>
    Private Function TryIsSupportedNode(node As MemoryLayoutNode) As Boolean

        Select Case node.NodeType

            Case MemoryLayoutNodeType.Primitive
                Return TryIsSupportedPrimitive(node.Tag.DataType)

            Case MemoryLayoutNodeType.[Array]
                Return TryIsSupportedNode(node.ElementTemplate)

            Case Else
                Return False

        End Select

    End Function

End Class
