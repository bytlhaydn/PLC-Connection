#If DEBUG Then
''' <summary>
''' Sprint 4.5 - Production Validation Against Real TIA Data Blocks:
''' validation-only helper that checks whether every Primitive leaf
''' reachable from a MemoryLayoutNode resolves via PrimitiveTypeResolver,
''' without ever calling MemoryLayoutCalculator.Calculate (no address
''' calculation, no shared context - a pure, side-effect-free tree walk).
''' </summary>
''' <remarks>
''' Used to decide, before ever calling Calculate, which part of a real
''' Data Block's tree can be safely included in one continuous calculation
''' (see RealDataBlockSafePrefixBuilder) - mirrors
''' TagAddressGenerationService's own "is this data type supported" check
''' (Sprint 4.4), generalized from a flat tag list to a MemoryLayoutNode
''' tree. Calls PrimitiveTypeResolver.Resolve directly (unmodified) purely
''' to catch its documented NotSupportedException; it does not reimplement
''' any resolution rule.
''' </remarks>
Public Class MemoryLayoutSupportChecker

    ''' <summary>True if every Primitive leaf reachable from <paramref name="node"/> is recognized by PrimitiveTypeResolver.</summary>
    Public Shared Function IsFullySupported(node As MemoryLayoutNode) As Boolean
        Return FindFirstUnsupportedLeaf(node) Is Nothing
    End Function

    ''' <summary>
    ''' The first Primitive leaf (in the same order MemoryLayoutCalculator
    ''' would visit it) whose DataType PrimitiveTypeResolver rejects, or
    ''' Nothing if every leaf is supported. An Array's ElementTemplate is
    ''' checked once, not once per element - support does not depend on how
    ''' many times a template repeats.
    ''' </summary>
    Public Shared Function FindFirstUnsupportedLeaf(node As MemoryLayoutNode) As Tag

        Select Case node.NodeType

            Case MemoryLayoutNodeType.Primitive
                Return If(IsSupportedPrimitive(node.Tag.DataType), Nothing, node.Tag)

            Case MemoryLayoutNodeType.Root, MemoryLayoutNodeType.[Structure], MemoryLayoutNodeType.UDT, MemoryLayoutNodeType.ArrayElement

                For Each child As MemoryLayoutNode In node.Children
                    Dim found As Tag = FindFirstUnsupportedLeaf(child)
                    If found IsNot Nothing Then Return found
                Next

                Return Nothing

            Case MemoryLayoutNodeType.[Array]
                Return FindFirstUnsupportedLeaf(node.ElementTemplate)

            Case Else
                Return Nothing

        End Select

    End Function

    Public Shared Function IsSupportedPrimitive(dataTypeText As String) As Boolean

        Try
            PrimitiveTypeResolver.Resolve(dataTypeText)
            Return True
        Catch ex As NotSupportedException
            Return False
        End Try

    End Function

End Class
#End If
