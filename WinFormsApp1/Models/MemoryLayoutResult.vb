''' <summary>
''' Sprint 4.3A - Array Engine Architecture Refinement: one calculated
''' leaf's layout, referencing the original MemoryLayoutNode that produced
''' it (never a clone) plus, for a leaf reached through one or more Array
''' nodes, the sequence of element indices that identifies which repetition
''' of the array's element template this particular result came from.
''' </summary>
''' <remarks>
''' Replaces Sprint 4.1-4.3's Dictionary(Of Tag, CalculatedMemoryAddress).
''' That design required a unique Tag per array element to use as a
''' dictionary key, which meant fabricating a new Tag object (and a new
''' Guid) purely as an identity placeholder every time an array element was
''' calculated - the engine was manufacturing imported objects it was never
''' given. This class instead lets the same template node (and its one real
''' Tag) be referenced by every element's result, with ArrayIndices as the
''' actual disambiguating information, so nothing is ever cloned.
'''
''' Immutable: every property is set once, in the constructor.
''' </remarks>
Public Class MemoryLayoutResult

    ''' <summary>
    ''' The original MemoryLayoutNode this result was calculated for - the
    ''' exact node instance the caller supplied to Calculate (possibly
    ''' nested inside a Structure/UDT/Array's element template), never a
    ''' clone or copy.
    ''' </summary>
    Public ReadOnly Property Node As MemoryLayoutNode

    ''' <summary>The calculated byte/bit offset and address kind for this leaf.</summary>
    Public ReadOnly Property CalculatedAddress As CalculatedMemoryAddress

    ''' <summary>
    ''' Empty for a leaf reached with no enclosing Array. For a leaf inside
    ''' one or more (possibly nested) arrays, the 1-based element index at
    ''' each array level, outermost first - e.g. {2} for the 2nd element of
    ''' a single array, or {2, 4} for the 4th element of a nested array that
    ''' sits inside the 2nd element of an outer array.
    ''' </summary>
    Public ReadOnly Property ArrayIndices As IReadOnlyList(Of Integer)

    Public Sub New(node As MemoryLayoutNode, calculatedAddress As CalculatedMemoryAddress, arrayIndices As IReadOnlyList(Of Integer))

        Me.Node = node
        Me.CalculatedAddress = calculatedAddress
        Me.ArrayIndices = arrayIndices

    End Sub

End Class
