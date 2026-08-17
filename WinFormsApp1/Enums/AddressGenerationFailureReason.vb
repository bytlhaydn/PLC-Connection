''' <summary>
''' Sprint 4.4A - Address Generation Architecture Refinement: why a tag's
''' address could not be generated - replaces Sprint 4.4's free-text
''' UnresolvedReason string. Internal logic (TagAddressGenerationService,
''' TIAProjectService) must branch on this enum, never on a failure
''' message's text.
''' </summary>
Public Enum AddressGenerationFailureReason

    ''' <summary>No failure - an address was generated.</summary>
    None

    ''' <summary>PrimitiveTypeResolver does not recognize this tag's DataType - no layout rule exists for it.</summary>
    UnsupportedDataType

    ''' <summary>An offset was calculated, but this project has no established STRING address-string convention (AddressKind.DBString).</summary>
    UnknownStringFormat

    ''' <summary>An offset was calculated, but PlcAddressFormatter has no format for this AddressKind (e.g. DBLReal).</summary>
    UnknownAddressKind

    ''' <summary>The Data Block's number is unavailable, so no address string can be formatted regardless of offset.</summary>
    MissingDBNumber

    ''' <summary>This tag follows an unsupported-data-type tag earlier in the same sequence - its true offset is unknowable.</summary>
    UnknownMemoryLayout

End Enum
