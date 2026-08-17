''' <summary>
''' Sprint 4.2 - Recursive Structure Layout Engine: one node in the tree
''' MemoryLayoutCalculator.Calculate walks - either a primitive leaf (wraps
''' a Tag) or a container (holds Children).
''' </summary>
''' <remarks>
''' This is the tree-shaped input Sprint 4.1's flat IEnumerable(Of Tag)
''' could not express - a plain Tag has no notion of nested members, so
''' recursion needed a node type that can be either a leaf or a container.
'''
''' Sprint 4.2A - Recursive Layout Engine Architecture Refinement: node kind
''' is now the explicit NodeType property (MemoryLayoutNodeType), not an
''' inferred "Children IsNot Nothing" check - the old IsStructure property is
''' gone. UDT now has its own factory (ForUdt) distinct from Structure
''' (ForStructure), even though both produce a container node the calculator
''' treats identically - the distinction exists only so future callers can
''' tell UDT and STRUCT apart if they ever need to; MemoryLayoutCalculator
''' itself does not care which one it is.
'''
''' Sprint 4.3 - Array Layout Engine: adds ElementCount/ElementTemplate (set
''' only for NodeType.Array) and the ForArray factory. An Array node does
''' not pre-expand its N elements into Children itself - MemoryLayoutCalculator.
''' WalkArray does that at calculation time, cloning ElementTemplate once per
''' element with a fresh Tag identity per leaf (so element 1's and element
''' 2's members become distinct keys in the result dictionary, never the
''' same Tag reused).
''' </remarks>
Public Class MemoryLayoutNode

    ''' <summary>The node's name, for readability/diagnostics only - never used in any calculation.</summary>
    Public Property Name As String

    ''' <summary>The explicit node classification - MemoryLayoutCalculator switches on this only.</summary>
    Public Property NodeType As MemoryLayoutNodeType

    ''' <summary>
    ''' Set only for a Primitive leaf - the Tag whose DataType
    ''' PrimitiveTypeResolver resolves, and the key its calculated address
    ''' is stored under. Nothing for every container NodeType.
    ''' </summary>
    Public Property Tag As Tag

    ''' <summary>
    ''' Set (possibly to an empty list) for every non-Array container
    ''' NodeType (Root/Structure/UDT/ArrayElement), in declaration order.
    ''' Nothing for a Primitive leaf or an Array node (which uses
    ''' ElementTemplate instead - see below).
    ''' </summary>
    Public Property Children As List(Of MemoryLayoutNode)

    ''' <summary>Set only for NodeType.Array - how many times ElementTemplate repeats.</summary>
    Public Property ElementCount As Integer

    ''' <summary>
    ''' Set only for NodeType.Array - the shape of exactly one element
    ''' (Primitive, or a Structure/UDT for an array of structures). Never
    ''' walked directly; WalkArray clones it once per element with a fresh
    ''' Tag identity, then walks each clone.
    ''' </summary>
    Public Property ElementTemplate As MemoryLayoutNode

    ''' <summary>Builds a Primitive leaf node wrapping <paramref name="tag"/>.</summary>
    Public Shared Function ForPrimitive(tag As Tag) As MemoryLayoutNode
        Return New MemoryLayoutNode With {.Name = tag.Name, .Tag = tag, .NodeType = MemoryLayoutNodeType.Primitive}
    End Function

    ''' <summary>Builds a Structure container node.</summary>
    Public Shared Function ForStructure(name As String, children As IEnumerable(Of MemoryLayoutNode)) As MemoryLayoutNode
        Return New MemoryLayoutNode With {.Name = name, .Children = New List(Of MemoryLayoutNode)(children), .NodeType = MemoryLayoutNodeType.[Structure]}
    End Function

    ''' <summary>
    ''' Builds a UDT container node - the same shape as ForStructure and
    ''' walked by the exact same MemoryLayoutCalculator code path; only the
    ''' NodeType differs.
    ''' </summary>
    Public Shared Function ForUdt(name As String, children As IEnumerable(Of MemoryLayoutNode)) As MemoryLayoutNode
        Return New MemoryLayoutNode With {.Name = name, .Children = New List(Of MemoryLayoutNode)(children), .NodeType = MemoryLayoutNodeType.UDT}
    End Function

    ''' <summary>Builds the synthetic top-level Root container node passed into Calculate.</summary>
    Public Shared Function ForRoot(name As String, children As IEnumerable(Of MemoryLayoutNode)) As MemoryLayoutNode
        Return New MemoryLayoutNode With {.Name = name, .Children = New List(Of MemoryLayoutNode)(children), .NodeType = MemoryLayoutNodeType.Root}
    End Function

    ''' <summary>
    ''' Builds an Array node - <paramref name="elementTemplate"/> describes
    ''' one element's shape (Primitive for an array of primitives, or a
    ''' Structure/UDT node for an array of structures); WalkArray repeats it
    ''' <paramref name="elementCount"/> times at calculation time.
    ''' </summary>
    Public Shared Function ForArray(name As String, elementCount As Integer, elementTemplate As MemoryLayoutNode) As MemoryLayoutNode
        Return New MemoryLayoutNode With {.Name = name, .NodeType = MemoryLayoutNodeType.[Array], .ElementCount = elementCount, .ElementTemplate = elementTemplate}
    End Function

End Class
