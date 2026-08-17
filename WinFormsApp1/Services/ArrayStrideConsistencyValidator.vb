#If DEBUG Then
''' <summary>
''' Sprint 4.5A - Production Validation Architecture Cleanup: validation-only
''' replacement for the in-loop stride self-consistency guard Sprint 4.3A
''' added to WalkArray (and Sprint 4.5 adjusted) - that guard has been
''' removed from MemoryLayoutCalculator entirely. This class re-checks the
''' same property from entirely outside the calculator, using only
''' MemoryLayoutCalculator.Calculate's own public output
''' (IReadOnlyList(Of MemoryLayoutResult)) - it has no access to, and makes
''' no assumptions about, anything internal to the calculator.
''' </summary>
''' <remarks>
''' The property checked: for any leaf reached through an array, every
''' repetition of that leaf from the second element onward must be spaced
''' by the same constant byte stride as every other repetition (the first
''' element may legitimately differ - see MemoryLayoutCalculator's own
''' WalkArray remarks for why: an array's real starting position can impose
''' a one-time leading-alignment cost on just its first element that has no
''' bearing on element-to-element spacing thereafter).
'''
''' This is strictly a diagnostic aid - MemoryLayoutCalculator's own
''' Align/AllocatePrimitive already determine every offset correctly on
''' their own (proven across Sprints 4.1-4.5's validation, including
''' against this project's real db310_pc_haberlesme1 Data Block). A finding
''' here would mean the calculator's output disagrees with itself, which
''' has never occurred in this project's validation history - not that any
''' individual address is wrong.
''' </remarks>
Public Class ArrayStrideConsistencyValidator

    ''' <summary>One inconsistency this validator found.</summary>
    Public Class Finding
        Public ReadOnly Property TagName As String
        Public ReadOnly Property Description As String

        Public Sub New(tagName As String, description As String)
            Me.TagName = tagName
            Me.Description = description
        End Sub
    End Class

    ''' <summary>
    ''' Re-verifies stride consistency across every array reflected in
    ''' <paramref name="results"/> - a plain, already-produced
    ''' Calculate() output. Returns an empty list when everything is
    ''' consistent (the expected, and so far only ever observed, case).
    ''' </summary>
    Public Shared Function Validate(results As IReadOnlyList(Of MemoryLayoutResult)) As IReadOnlyList(Of Finding)

        Dim findings As New List(Of Finding)

        ' Group every leaf result by (its own Node reference, its
        ' ArrayIndices path with the innermost/last index removed) - each
        ' group is "the same field, across repetitions of its innermost
        ' enclosing array", ordered by that innermost index.
        Dim groups = results.
            Where(Function(r) r.ArrayIndices IsNot Nothing AndAlso r.ArrayIndices.Count > 0).
            GroupBy(Function(r) New With {
                .Node = r.Node,
                .OuterPath = String.Join(",", r.ArrayIndices.Take(r.ArrayIndices.Count - 1))
            })

        For Each group In groups

            Dim ordered = group.OrderBy(Function(r) r.ArrayIndices(r.ArrayIndices.Count - 1)).ToList()
            If ordered.Count < 3 Then Continue For ' need at least elements 2 and 3 to compare a stride against another stride

            Dim strides As New List(Of Integer)
            For i As Integer = 1 To ordered.Count - 1
                strides.Add(ordered(i).CalculatedAddress.ByteOffset - ordered(i - 1).CalculatedAddress.ByteOffset)
            Next

            ' strides(0) is the element1->element2 gap, which may
            ' legitimately differ (leading alignment on element 1 only -
            ' see this class's remarks) - every later gap must match the
            ' first later gap exactly.
            If strides.Count < 2 Then Continue For

            Dim expectedStride As Integer = strides(1)

            For i As Integer = 2 To strides.Count - 1
                If strides(i) <> expectedStride Then
                    findings.Add(New Finding(
                        group.Key.Node.Name,
                        $"Element-to-element stride inconsistent: elements {i + 1}->{i + 2} advanced {strides(i)} bytes, expected {expectedStride} bytes (matching elements 2->3)."))
                End If
            Next

        Next

        Return findings

    End Function

End Class
#End If
