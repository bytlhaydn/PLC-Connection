''' <summary>
''' Sprint 4.1 - TIA Memory Layout Engine Foundation: one primitive member's
''' calculated Standard Access memory location, in terms of layout only.
''' </summary>
''' <remarks>
''' Pure data - no string parsing, no PLC communication, and this is never
''' written back into a Tag, never persisted, and never touches
''' TagRepository/SQLite.
'''
''' Sprint 4.1A - Memory Layout Engine Architecture Refinement: no longer
''' carries a DB number (the layout engine calculates layout only - which DB
''' this belongs to is the import layer's concern, not this engine's) and no
''' longer formats DBX/DBB/DBW/DBD address strings itself (AddressKind below
''' exposes only the logical kind; a future repository/import layer is
''' responsible for turning that plus a DB number into address text such as
''' "DB310.DBW2").
''' </remarks>
Public Class CalculatedMemoryAddress

    ''' <summary>The calculated byte offset within the Data Block.</summary>
    Public Property ByteOffset As Integer

    ''' <summary>
    ''' The calculated bit offset within ByteOffset, 0-7. Nothing for every
    ''' address kind except DBX, the only bit-addressable kind.
    ''' </summary>
    Public Property BitOffset As Integer?

    ''' <summary>The logical Siemens address kind this address resolves to.</summary>
    Public Property AddressKind As AddressKind

End Class
