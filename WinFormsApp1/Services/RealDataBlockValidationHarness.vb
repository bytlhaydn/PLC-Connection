#If DEBUG Then
''' <summary>
''' Sprint 4.5 - Production Validation Against Real TIA Data Blocks:
''' orchestrates RealDataBlockXmlParser -&gt; MemoryLayoutCalculator (Sprints
''' 4.1-4.3A, unmodified) -&gt; PlcAddressFormatter (Sprint 4.4A, unmodified)
''' against a real TIA export, and produces ValidationReport.
''' </summary>
''' <remarks>
''' Two validation tiers, both built entirely from the unmodified engine -
''' this file adds no new calculation or formatting logic of its own:
'''
''' Tier 1 (absolute address validation): the single continuous walk from
''' the real start of the Data Block's memory (Input, then Output, then
''' InOut, then Static, in real declared order - Temp is skipped, see
''' RealDataBlockXmlParser's remarks), stopping at the first top-level
''' member whose subtree contains any data type PrimitiveTypeResolver does
''' not recognize. Everything included here shares one real, unbroken
''' memory region with nothing of unknown size before it, so these are
''' genuine absolute addresses - the only ones this report compares against
''' real, independently-corroborated ground truth (IGroundTruthProvider).
'''
''' Tier 2 (structural/relative validation, supplementary,
''' Category.Tier2RelativeValidation): everything after that cutoff cannot
''' have a trustworthy absolute address, but most of it uses fully-
''' supported types on their own. Each such safely-supported subtree is
''' calculated in ISOLATION, starting at its own local offset 0, purely to
''' prove the engine's STRUCT/UDT/ARRAY traversal runs correctly against
''' these real shapes - never presented as this tag's true absolute
''' address. RealDataBlockSafePrefixBuilder is applied recursively (a
''' poisoned Structure/UDT child is itself split again) to find as many of
''' these safe islands as exist.
'''
''' Sprint 4.5A - Production Validation Architecture Cleanup:
''' - Ground truth no longer hardcoded here - supplied by an injected
'''   IGroundTruthProvider (ManualGroundTruthProvider by default).
''' - Every Calculate() call is now guarded: an unexpected exception
'''   becomes a Category.CalculationFailure row instead of crashing the
'''   whole validation run (previously, Sprint 4.5's own stride-guard bug
'''   would have done exactly that had it not been caught and fixed by
'''   hand).
''' - ArrayStrideConsistencyValidator (a validation-layer class, not part
'''   of MemoryLayoutCalculator any more) re-checks Tier 1's own output for
'''   the same stride-consistency property the removed in-engine guard used
'''   to check internally; any finding becomes a CalculationFailure row too.
''' - Uses the renamed ValidationRow/ValidationResultCategory/
'''   ValidationReport/ValidationStatistics models.
'''
''' A genuinely unsupported leaf and a structurally out-of-scope
''' multi-instance FB call member are both reported as their own distinct
''' row - never silently dropped, never guessed.
''' </remarks>
Public Class RealDataBlockValidationHarness

    Public Shared Function RunValidation(xmlPath As String, dbNumber As Integer) As MemoryLayoutValidationReport
        Return RunValidation(xmlPath, dbNumber, New ManualGroundTruthProvider())
    End Function

    Public Shared Function RunValidation(xmlPath As String, dbNumber As Integer, groundTruthProvider As IGroundTruthProvider) As MemoryLayoutValidationReport

        Dim parseResult As RealDataBlockXmlParseResult = RealDataBlockXmlParser.Parse(xmlPath)
        Dim groundTruthByTag As IReadOnlyDictionary(Of Tag, String) = groundTruthProvider.GetGroundTruth(parseResult)

        Dim calculator As New MemoryLayoutCalculator()
        Dim formatter As IAddressFormatter = New PlcAddressFormatter()

        Dim rows As New List(Of ValidationRow)

        ' ---- Tier 1 ----
        Dim tier1Split = RealDataBlockSafePrefixBuilder.SplitSafePrefix(parseResult.Root)

        Try

            Dim tier1Results As IReadOnlyList(Of MemoryLayoutResult) = calculator.Calculate({tier1Split.SafeContainer})

            For Each result As MemoryLayoutResult In tier1Results
                rows.Add(BuildTier1Row(result, dbNumber, formatter, groundTruthByTag))
            Next

            For Each finding As ArrayStrideConsistencyValidator.Finding In ArrayStrideConsistencyValidator.Validate(tier1Results)
                rows.Add(New ValidationRow With {
                    .TagName = finding.TagName,
                    .Category = ValidationResultCategory.CalculationFailure,
                    .Notes = $"Post-hoc stride consistency check failed: {finding.Description}"
                })
            Next

        Catch ex As Exception

            rows.Add(New ValidationRow With {
                .TagName = tier1Split.SafeContainer.Name,
                .Category = ValidationResultCategory.CalculationFailure,
                .Notes = $"Tier 1 Calculate() threw: {ex.Message}"
            })

        End Try

        ' ---- Tier 2 (recursive) ----
        ProcessTier2(tier1Split.PoisonedChildren, calculator, formatter, dbNumber, rows)

        ' ---- Structurally excluded (multi-instance FB call members) ----
        For Each excluded As ExcludedRealMember In parseResult.ExcludedMembers

            rows.Add(New ValidationRow With {
                .TagName = excluded.Name,
                .DataType = excluded.DataType,
                .ValidationTier = 0,
                .Category = ValidationResultCategory.ExcludedMultiInstanceFB,
                .Notes = excluded.Reason
            })

        Next

        Return New MemoryLayoutValidationReport(rows, BuildStatistics(rows))

    End Function

    Private Shared Function BuildTier1Row(result As MemoryLayoutResult, dbNumber As Integer, formatter As IAddressFormatter, groundTruthByTag As IReadOnlyDictionary(Of Tag, String)) As ValidationRow

        Dim tag As Tag = result.Node.Tag
        Dim row As New ValidationRow With {.TagName = tag.Name, .DataType = tag.DataType, .ValidationTier = 1}

        Dim formattedAddress As String = Nothing

        If Not formatter.TryFormat(dbNumber, result.CalculatedAddress, formattedAddress) Then
            row.Category = ValidationResultCategory.ResolvedUnformattable
            row.Notes = $"Offset calculated ({result.CalculatedAddress.AddressKind}), but no supported address-string format exists for it."
            Return row
        End If

        row.GeneratedAddress = formattedAddress

        Dim knownAddress As String = Nothing

        If Not groundTruthByTag.TryGetValue(tag, knownAddress) Then
            row.Category = ValidationResultCategory.ResolvedNoGroundTruth
            row.Notes = "No ground truth was available for this tag (see the injected IGroundTruthProvider)."
            Return row
        End If

        row.KnownAddress = knownAddress

        If String.Equals(formattedAddress, knownAddress, StringComparison.Ordinal) Then
            row.Category = ValidationResultCategory.Matched
        Else
            row.Category = ValidationResultCategory.Mismatched
            row.MismatchCategory = ClassifyMismatch(result)
        End If

        Return row

    End Function

    Private Shared Sub ProcessTier2(poisonedChildren As IReadOnlyList(Of MemoryLayoutNode),
                                     calculator As MemoryLayoutCalculator,
                                     formatter As IAddressFormatter,
                                     dbNumber As Integer,
                                     rows As List(Of ValidationRow))

        For Each child As MemoryLayoutNode In poisonedChildren

            Select Case child.NodeType

                Case MemoryLayoutNodeType.Primitive

                    rows.Add(New ValidationRow With {
                        .TagName = child.Tag.Name,
                        .DataType = child.Tag.DataType,
                        .Category = ValidationResultCategory.UnsupportedDataType,
                        .Notes = "PrimitiveTypeResolver does not recognize this data type - no verified layout rule exists for it."
                    })

                Case MemoryLayoutNodeType.[Array]

                    If MemoryLayoutSupportChecker.IsFullySupported(child) Then
                        CalculateTier2Unit(child, calculator, formatter, dbNumber, rows)
                    Else
                        rows.Add(New ValidationRow With {
                            .TagName = child.Name,
                            .DataType = "Array",
                            .Category = ValidationResultCategory.UnsupportedDataType,
                            .Notes = "This array's element type is not recognized by PrimitiveTypeResolver - no verified layout rule exists for it."
                        })
                    End If

                Case MemoryLayoutNodeType.[Structure], MemoryLayoutNodeType.UDT

                    Dim split = RealDataBlockSafePrefixBuilder.SplitSafePrefix(child)

                    If split.SafeContainer.Children.Count > 0 Then
                        CalculateTier2Unit(split.SafeContainer, calculator, formatter, dbNumber, rows)
                    End If

                    ' Recurse - the first poisoned grandchild (and everything after it) gets the exact same treatment, arbitrarily deep.
                    ProcessTier2(split.PoisonedChildren, calculator, formatter, dbNumber, rows)

                Case Else
                    ' Root/ArrayElement never appear as a poisoned child here.

            End Select

        Next

    End Sub

    Private Shared Sub CalculateTier2Unit(unitRoot As MemoryLayoutNode, calculator As MemoryLayoutCalculator, formatter As IAddressFormatter, dbNumber As Integer, rows As List(Of ValidationRow))

        Try

            Dim localResults As IReadOnlyList(Of MemoryLayoutResult) = calculator.Calculate({unitRoot})

            For Each result As MemoryLayoutResult In localResults

                Dim tag As Tag = result.Node.Tag
                Dim row As New ValidationRow With {.TagName = tag.Name, .DataType = tag.DataType, .ValidationTier = 2}

                Dim formattedAddress As String = Nothing

                If formatter.TryFormat(dbNumber, result.CalculatedAddress, formattedAddress) Then
                    row.GeneratedAddress = formattedAddress
                    row.Category = ValidationResultCategory.Tier2RelativeValidation
                    row.Notes = "Calculated in isolation starting at a local offset 0 - proves the engine's STRUCT/UDT/ARRAY traversal against this real shape, but this is NOT this tag's true absolute address (unknowable - it is declared after an earlier unsupported-type gap in the same Data Block)."
                Else
                    row.Category = ValidationResultCategory.ResolvedUnformattable
                    row.Notes = $"Tier 2 (relative/local only): offset calculated ({result.CalculatedAddress.AddressKind}), but no supported address-string format exists for it."
                End If

                rows.Add(row)

            Next

            For Each finding As ArrayStrideConsistencyValidator.Finding In ArrayStrideConsistencyValidator.Validate(localResults)
                rows.Add(New ValidationRow With {
                    .TagName = finding.TagName,
                    .ValidationTier = 2,
                    .Category = ValidationResultCategory.CalculationFailure,
                    .Notes = $"Post-hoc stride consistency check failed (Tier 2 unit '{unitRoot.Name}'): {finding.Description}"
                })
            Next

        Catch ex As Exception

            rows.Add(New ValidationRow With {
                .TagName = unitRoot.Name,
                .ValidationTier = 2,
                .Category = ValidationResultCategory.CalculationFailure,
                .Notes = $"Tier 2 Calculate() threw for unit '{unitRoot.Name}': {ex.Message}"
            })

        End Try

    End Sub

    ''' <summary>
    ''' Classifies a mismatch by where the tag actually sits in the tree -
    ''' never invented, never guessed. Both of this report's real
    ''' ground-truth tags (HatNo, IstNo) are plain top-level Input-section
    ''' Int primitives with no enclosing Array/Structure, so a mismatch on
    ''' either can only stem from primitive allocation/alignment - never
    ''' array stride or structure recursion, which this specific pair does
    ''' not exercise.
    ''' </summary>
    Private Shared Function ClassifyMismatch(result As MemoryLayoutResult) As MismatchCategory

        If result.ArrayIndices IsNot Nothing AndAlso result.ArrayIndices.Count > 0 Then
            Return MismatchCategory.ArrayStrideError
        End If

        Return MismatchCategory.AlignmentError

    End Function

    Private Shared Function BuildStatistics(rows As IReadOnlyList(Of ValidationRow)) As MemoryLayoutValidationStatistics

        Dim stats As New MemoryLayoutValidationStatistics With {.TotalRows = rows.Count}

        Dim resolvedNoGroundTruth As Integer = 0
        Dim resolvedUnformattable As Integer = 0
        Dim tier2Resolved As Integer = 0

        For Each row As ValidationRow In rows

            Select Case row.Category
                Case ValidationResultCategory.Matched : stats.Matched += 1
                Case ValidationResultCategory.Mismatched : stats.Mismatched += 1
                Case ValidationResultCategory.ResolvedNoGroundTruth : resolvedNoGroundTruth += 1
                Case ValidationResultCategory.ResolvedUnformattable : resolvedUnformattable += 1
                Case ValidationResultCategory.Tier2RelativeValidation : tier2Resolved += 1
                Case ValidationResultCategory.UnsupportedDataType : stats.Unsupported += 1
                Case ValidationResultCategory.ExcludedMultiInstanceFB : stats.Excluded += 1
            End Select

        Next

        stats.SupportedResolved = stats.Matched + stats.Mismatched + resolvedNoGroundTruth + resolvedUnformattable + tier2Resolved

        Dim coverageDenominator As Integer = stats.SupportedResolved + stats.Unsupported
        stats.Coverage = If(coverageDenominator = 0, Double.NaN, 100.0 * stats.SupportedResolved / coverageDenominator)

        Dim accuracyDenominator As Integer = stats.Matched + stats.Mismatched
        stats.Accuracy = If(accuracyDenominator = 0, Double.NaN, 100.0 * stats.Matched / accuracyDenominator)

        Return stats

    End Function

End Class
#End If
