''' <summary>
''' Sprint 4.1 - TIA Memory Layout Engine Foundation: the calculator's
''' running cursor position while walking a member sequence.
''' </summary>
''' <remarks>
''' Holds only the current offset state - no UI, no repository reference, no
''' persistence, and no knowledge of which member it is currently positioned
''' at (that pairing is MemoryLayoutCalculator's own responsibility, kept out
''' of this class so it stays a pure position cursor). A fresh instance is
''' created per MemoryLayoutCalculator.Calculate call, so this class carries
''' no state between unrelated calculations.
''' </remarks>
Public Class MemoryLayoutContext

    ''' <summary>The next byte offset to allocate from.</summary>
    Public Property CurrentByteOffset As Integer

    ''' <summary>
    ''' The next bit offset (0-7) within CurrentByteOffset to allocate from -
    ''' only ever nonzero while positioned in the middle of a run of
    ''' consecutively bit-packed BOOL members.
    ''' </summary>
    Public Property CurrentBitOffset As Integer

End Class
