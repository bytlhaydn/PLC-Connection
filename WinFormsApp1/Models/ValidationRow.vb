#If DEBUG Then
''' <summary>
''' Sprint 4.5A - Production Validation Architecture Cleanup: replaces
''' Sprint 4.5's RealDataBlockValidationOutcome - a general-purpose
''' validation outcome, not tied to any one validation source. Internal
''' logic (RealDataBlockValidationHarness, its statistics) must branch on
''' this enum, never on a Notes string.
''' </summary>
Public Enum ValidationResultCategory

    ''' <summary>Resolved, formatted, and confirmed identical to a real, independently-corroborated address (IGroundTruthProvider).</summary>
    Matched

    ''' <summary>Resolved, formatted, but different from a real, independently-corroborated address - a genuine bug signal.</summary>
    Mismatched

    ''' <summary>Resolved and formatted; no ground truth was available to compare against.</summary>
    ResolvedNoGroundTruth

    ''' <summary>Offset calculated, but this AddressKind has no supported address-string format (STRING/LREAL).</summary>
    ResolvedUnformattable

    ''' <summary>The data type (or, for an array, its element type) is not recognized by PrimitiveTypeResolver - no verified layout rule exists for it.</summary>
    UnsupportedDataType

    ''' <summary>Structurally out of scope: a multi-instance FB call interface (Input/Output/InOut/Static), a different Siemens concept than STRUCT/UDT/ARRAY.</summary>
    ExcludedMultiInstanceFB

    ''' <summary>Resolved and formatted only via an isolated, local-offset-0 calculation (Tier 2) - never a true absolute address, since it is declared after an earlier unsupported-type gap in the same Data Block.</summary>
    Tier2RelativeValidation

    ''' <summary>MemoryLayoutCalculator.Calculate itself threw for this unit - an unexpected failure, not a known/anticipated unsupported-type case.</summary>
    CalculationFailure

End Enum

''' <summary>Sprint 4.5: why a Mismatched row's generated address differs from the known address - never invented; classified from the mismatch's actual position in the tree.</summary>
Public Enum MismatchCategory

    None
    AlignmentError
    ArrayStrideError
    StructureRecursionError
    FormatterError
    UnsupportedDataType
    UnknownRule

End Enum

''' <summary>Sprint 4.5A: one row of ValidationReport.</summary>
Public Class ValidationRow

    Public Property TagName As String
    Public Property DataType As String

    ''' <summary>The formatted address, or Nothing if unresolved/unformattable.</summary>
    Public Property GeneratedAddress As String

    ''' <summary>The real, independently-corroborated address, or Nothing if none is available.</summary>
    Public Property KnownAddress As String

    ''' <summary>
    ''' 1 = calculated as part of the single continuous walk from the real
    ''' start of the Data Block's memory - a genuine absolute address. 2 =
    ''' calculated in isolation (see Category.Tier2RelativeValidation). 0 =
    ''' not applicable (unsupported/excluded/failed).
    ''' </summary>
    Public Property ValidationTier As Integer

    Public Property Category As ValidationResultCategory

    Public Property MismatchCategory As MismatchCategory = MismatchCategory.None

    Public Property Notes As String

End Class
#End If
