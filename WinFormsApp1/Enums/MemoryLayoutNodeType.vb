''' <summary>
''' Sprint 4.2A - Recursive Layout Engine Architecture Refinement: the
''' explicit classification of a MemoryLayoutNode, replacing Sprint 4.2's
''' implicit "IsStructure" inference (Children IsNot Nothing).
''' </summary>
''' <remarks>
''' MemoryLayoutCalculator.WalkNode switches on this exclusively - it never
''' infers a node's kind from Tag.DataType text or from whether Children
''' happens to be populated. Array and ArrayElement are declared now so
''' Sprint 4.3 can add real array support without another enum change, but
''' this sprint deliberately still throws NotSupportedException for both -
''' see MemoryLayoutCalculator.WalkNode.
''' </remarks>
Public Enum MemoryLayoutNodeType

    ''' <summary>The synthetic top-level container passed into Calculate - behaves exactly like Structure/UDT (consumes no memory, only its children do).</summary>
    Root

    ''' <summary>A leaf member with a Tag whose DataType PrimitiveTypeResolver resolves.</summary>
    Primitive

    ''' <summary>A STRUCT container - consumes no memory of its own, only its children do.</summary>
    [Structure]

    ''' <summary>A UDT instance container - behaves identically to Structure, never a separate implementation.</summary>
    UDT

    ''' <summary>An array of elements - not yet supported; reserved for Sprint 4.3.</summary>
    [Array]

    ''' <summary>One element of an array - not yet supported; reserved for Sprint 4.3.</summary>
    ArrayElement

End Enum
