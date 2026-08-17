''' <summary>
''' Sprint 4.4A - Address Generation Architecture Refinement: the ordered
''' MemoryLayoutNode sequence TagAddressGenerationService calculates
''' addresses for - MemoryLayoutCalculator.Calculate's own input shape.
''' </summary>
''' <remarks>
''' TagAddressGenerationService consumes only this abstraction - it never
''' knows or cares whether the nodes came from today's flattened TIA import
''' sequence (FlatTagLayoutInput), a future hierarchical parser, or a
''' hand-built tree. Introducing a new source of layout input means writing
''' a new IMemoryLayoutInput implementation; TagAddressGenerationService
''' does not change.
''' </remarks>
Public Interface IMemoryLayoutInput

    ''' <summary>The nodes to calculate, in declaration order.</summary>
    ReadOnly Property Nodes As IReadOnlyList(Of MemoryLayoutNode)

End Interface
