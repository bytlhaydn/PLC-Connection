''' <summary>
''' Sprint 4.1A - Memory Layout Engine Architecture Refinement: the logical
''' Siemens Standard Access address kind a calculated offset resolves to.
''' </summary>
''' <remarks>
''' Purely a classification - never formatted into an address string here.
''' DBX/DBB/DBW/DBD are the classic single-letter S7 mnemonics (bit/byte/
''' word/double word). DBLReal and DBString are this engine's own logical
''' classification for the two primitive types that have no classic
''' single-instruction S7 mnemonic of their own; a future repository/import
''' layer decides how each of these is actually rendered into address text
''' (e.g. "DB310.DBW2").
''' </remarks>
Public Enum AddressKind

    ''' <summary>A single bit (BOOL).</summary>
    DBX

    ''' <summary>A single byte (BYTE).</summary>
    DBB

    ''' <summary>A 2-byte word (WORD, INT).</summary>
    DBW

    ''' <summary>A 4-byte double word (DWORD, DINT, REAL).</summary>
    DBD

    ''' <summary>An 8-byte value (LREAL).</summary>
    DBLReal

    ''' <summary>A variable-length declared string (STRING(n)).</summary>
    DBString

End Enum
