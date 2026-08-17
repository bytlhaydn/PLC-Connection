''' <summary>
''' Sprint 4.1A - Memory Layout Engine Architecture Refinement: an immutable
''' description of one Siemens primitive data type's layout behavior, as
''' produced by PrimitiveTypeResolver.
''' </summary>
''' <remarks>
''' This is the single place a primitive's size/alignment/address kind/bit-
''' or-string nature is recorded - MemoryLayoutCalculator never hard-codes
''' any of this itself, it only asks PrimitiveTypeResolver.Resolve for one
''' of these and acts on what it returns. Every property is set once, in the
''' constructor, and never changed afterward.
''' </remarks>
Public Class PrimitiveTypeInfo

    ''' <summary>
    ''' The number of whole bytes this occurrence consumes. For a bit type
    ''' (IsBitType = True) this is 0 - bit types are allocated a single bit,
    ''' never whole bytes. For STRING(n), this is already fully resolved to
    ''' n + 2 (the declared length plus its 2-byte length header) - the
    ''' calculator never computes that "+2" itself.
    ''' </summary>
    Public ReadOnly Property Size As Integer

    ''' <summary>
    ''' The byte alignment this type requires before allocation (1 means no
    ''' effective alignment beyond flushing any pending bits, since rounding
    ''' up to a multiple of 1 is always a no-op).
    ''' </summary>
    Public ReadOnly Property Alignment As Integer

    ''' <summary>The logical Siemens address kind this type resolves to.</summary>
    Public ReadOnly Property AddressKind As AddressKind

    ''' <summary>True only for BOOL - the sole bit-packed primitive.</summary>
    Public ReadOnly Property IsBitType As Boolean

    ''' <summary>True only for STRING(n).</summary>
    Public ReadOnly Property IsString As Boolean

    Public Sub New(size As Integer, alignment As Integer, addressKind As AddressKind, isBitType As Boolean, isString As Boolean)

        Me.Size = size
        Me.Alignment = alignment
        Me.AddressKind = addressKind
        Me.IsBitType = isBitType
        Me.IsString = isString

    End Sub

End Class
