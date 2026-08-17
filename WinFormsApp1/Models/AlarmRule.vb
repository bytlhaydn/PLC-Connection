''' <summary>
''' A user-defined, per-tag alarm condition - the data-driven replacement
''' for AlarmService's own hardcoded 10-tag Select Case. Persisted via
''' AlarmRuleRepository, evaluated continuously by AlarmRuleEvaluationService
''' against every enabled rule's own tag, on whichever PLC that tag belongs
''' to (PLCId/PLCName are the rule's own copy, resolved once when the rule
''' is created - a rule always evaluates against the specific PLC it was
''' authored for, never "whichever PLC happens to be selected").
''' </summary>
Public Class AlarmRule

    Public Property Id As Guid = Guid.NewGuid()

    Public Property TagId As Guid
    Public Property TagName As String

    ' The tag's Data Block/Group at the moment the rule was created - shown
    ' in the rules list so "which Data Block does this rule watch" is
    ' answerable without re-resolving the tag, and kept even if the tag is
    ' later renamed/reassigned.
    Public Property Group As String

    Public Property PLCId As Guid?
    Public Property PLCName As String

    ' Cached from Tag.DataType at creation time - AlarmService's evaluator
    ' needs this to parse ThresholdValue as the right CLR type (a Bool tag's
    ' "1" must parse as True, a Real tag's "1" must parse as 1.0), and to
    ' offer only the operators that make sense for that type.
    Public Property DataType As String

    Public Property [Operator] As AlarmComparisonOperator

    ' Always stored as text (mirrors PlcSnapshotItem.Value's own Object-typed
    ' storage-as-text-on-serialize pattern) - AlarmService.EvaluateCondition
    ' parses it against DataType at evaluation time, never at load time, so
    ' a rule saved for a tag whose DataType later changes still loads
    ' cleanly (it will just fail evaluation until corrected, not throw on
    ' load).
    Public Property ThresholdValue As String

    Public Property Severity As AlarmSeverity = AlarmSeverity.Warning

    ' Optional - AlarmService falls back to an auto-generated message
    ' ("{TagName} {Operator} {ThresholdValue}") when blank, the same
    ' fallback shape DetermineMessage already uses for the legacy rules.
    Public Property Message As String

    Public Property Enabled As Boolean = True

    Public Property CreatedAt As DateTime = DateTime.Now

End Class
