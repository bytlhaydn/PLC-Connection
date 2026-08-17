#If DEBUG Then
''' <summary>
''' Sprint 4.5A - Production Validation Architecture Cleanup: replaces
''' Sprint 4.5's RealDataBlockValidationStatistics with a smaller,
''' self-contained set of counts - everything else (per-category detail) is
''' derivable from MemoryLayoutValidationReport.Rows by grouping on
''' Category.
''' </summary>
''' <remarks>
''' Named MemoryLayoutValidationReport/-Statistics, not the bare
''' "ValidationReport"/"ValidationStatistics" this sprint's own examples
''' suggested - this project already has an unrelated, pre-existing
''' Models/ValidationReport.vb (RepositoryValidator's Tag-repository
''' integrity check, TotalTags/ValidTags/InvalidTags/Errors, used by
''' TagManagerControl). That file is untouched by this sprint; these are a
''' distinct type for a distinct concern (validating the Memory Layout
''' Engine against real TIA data), just renamed to not collide with it.
''' </remarks>
Public Class MemoryLayoutValidationStatistics

    ''' <summary>Every row this report produced. Nothing is silently dropped.</summary>
    Public Property TotalRows As Integer

    Public Property Matched As Integer
    Public Property Mismatched As Integer

    ''' <summary>Every row the engine successfully calculated an offset for, regardless of tier, formatting, or ground-truth availability (Matched + Mismatched + ResolvedNoGroundTruth + ResolvedUnformattable + Tier2RelativeValidation).</summary>
    Public Property SupportedResolved As Integer

    Public Property Unsupported As Integer
    Public Property Excluded As Integer

    ''' <summary>SupportedResolved / (SupportedResolved + Unsupported) * 100 - the share of leaves actually fed to the engine (excluding structurally out-of-scope members) it successfully resolved. Unsupported types do not reduce this by design. Double.NaN if the denominator is 0.</summary>
    Public Property Coverage As Double

    ''' <summary>Matched / (Matched + Mismatched) * 100 - the only real "does the calculator agree with known-real addresses" percentage this report can produce. Double.NaN if no ground truth was available at all.</summary>
    Public Property Accuracy As Double

End Class

''' <summary>Sprint 4.5A: the full Memory Layout Engine validation report - every row plus its summary statistics.</summary>
Public Class MemoryLayoutValidationReport

    Public ReadOnly Property Rows As IReadOnlyList(Of ValidationRow)
    Public ReadOnly Property Statistics As MemoryLayoutValidationStatistics

    Public Sub New(rows As IReadOnlyList(Of ValidationRow), statistics As MemoryLayoutValidationStatistics)
        Me.Rows = rows
        Me.Statistics = statistics
    End Sub

End Class
#End If
