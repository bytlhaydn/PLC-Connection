#If DEBUG Then
''' <summary>
''' Sprint 4.5A - Production Validation Architecture Cleanup: the source of
''' real, independently-corroborated PLC addresses RealDataBlockValidationHarness
''' compares its calculated addresses against - extracted so the harness
''' never hardcodes a ground-truth value itself.
''' </summary>
''' <remarks>
''' ManualGroundTruthProvider is this project's only implementation today
''' (the two addresses this session was actually able to independently
''' corroborate - see Sprint 4.5's delivered report for their provenance).
''' A future implementation could instead read an external dataset (a file
''' of tag-name/address pairs, a database, etc.) - the interface only
''' requires returning known addresses keyed by the exact Tag reference
''' RealDataBlockXmlParser produced, so the harness can look them up by
''' object identity (never by name, which this same real Data Block has
''' shown can collide - see RealDataBlockXmlParser's own remarks).
''' </remarks>
Public Interface IGroundTruthProvider

    ''' <summary>Known real addresses for a subset of <paramref name="parseResult"/>'s tags, keyed by the exact Tag reference.</summary>
    Function GetGroundTruth(parseResult As RealDataBlockXmlParseResult) As IReadOnlyDictionary(Of Tag, String)

End Interface
#End If
