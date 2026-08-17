#If DEBUG Then
''' <summary>
''' Sprint 4.5A - Production Validation Architecture Cleanup: the two real,
''' independently-corroborated addresses this session was able to obtain
''' for db310_pc_haberlesme1 (see Sprint 4.5's delivered report for
''' provenance - HatNo is persisted with a real Address in the app's own
''' SQLite Tags table; IstNo was directly observed in TIA Portal but has no
''' separately-captured artifact). TIA Openness itself never exposes a
''' computed address on any API property (confirmed this session - every
''' offset-related property throws EngineeringNotSupportedException), so
''' this hand-maintained list is the only ground truth available; a future
''' IGroundTruthProvider could read a larger, externally-captured dataset
''' without RealDataBlockValidationHarness changing at all.
''' </summary>
Public Class ManualGroundTruthProvider
    Implements IGroundTruthProvider

    Public Function GetGroundTruth(parseResult As RealDataBlockXmlParseResult) As IReadOnlyDictionary(Of Tag, String) Implements IGroundTruthProvider.GetGroundTruth

        Dim groundTruth As New Dictionary(Of Tag, String)

        If parseResult.HatNoTag IsNot Nothing Then groundTruth(parseResult.HatNoTag) = "DB310.DBW0"
        If parseResult.IstNoTag IsNot Nothing Then groundTruth(parseResult.IstNoTag) = "DB310.DBW2"

        Return groundTruth

    End Function

End Class
#End If
