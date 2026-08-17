#If DEBUG Then
''' <summary>
''' Sprint 4.5 - Production Validation Against Real TIA Data Blocks:
''' validation-only helper that splits a Root/Structure/UDT container's
''' children into a "safe" prefix (every child fully supported, up to but
''' excluding the first one that is not) and the remaining "poisoned"
''' children (the first unsupported one and everything declared after it).
''' </summary>
''' <remarks>
''' This is the same tail-poisoning rule TagAddressGenerationService
''' already applies to a flat tag sequence (Sprint 4.4: "the moment an
''' unsupported data type is hit, everything after it has an unknowable
''' true offset too"), generalized here to one level of container children
''' at a time. It is reusable at any nesting depth by calling it again on a
''' poisoned child that is itself a Structure/UDT - see
''' RealDataBlockValidationHarness, which does exactly that to build its
''' Tier 2 (relative/local) validation units.
'''
''' MemoryLayoutCalculator itself is never called here - this only rewrites
''' which MemoryLayoutNode objects (never cloned; the exact same instances)
''' get passed to Calculate afterwards.
''' </remarks>
Public Class RealDataBlockSafePrefixBuilder

    Public Shared Function SplitSafePrefix(container As MemoryLayoutNode) As (SafeContainer As MemoryLayoutNode, PoisonedChildren As IReadOnlyList(Of MemoryLayoutNode))

        Dim safeChildren As New List(Of MemoryLayoutNode)
        Dim poisonedChildren As New List(Of MemoryLayoutNode)
        Dim cutoffReached As Boolean = False

        For Each child As MemoryLayoutNode In container.Children

            If Not cutoffReached AndAlso MemoryLayoutSupportChecker.IsFullySupported(child) Then
                safeChildren.Add(child)
            Else
                cutoffReached = True
                poisonedChildren.Add(child)
            End If

        Next

        Dim safeContainer As MemoryLayoutNode

        Select Case container.NodeType

            Case MemoryLayoutNodeType.UDT
                safeContainer = MemoryLayoutNode.ForUdt(container.Name, safeChildren)

            Case MemoryLayoutNodeType.Root
                safeContainer = MemoryLayoutNode.ForRoot(container.Name, safeChildren)

            Case Else
                safeContainer = MemoryLayoutNode.ForStructure(container.Name, safeChildren)

        End Select

        Return (safeContainer, poisonedChildren)

    End Function

End Class
#End If
