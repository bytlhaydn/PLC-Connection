' The comparison an AlarmRule evaluates between a tag's live value and its
' own ThresholdValue. Bool/String tags only ever make sense with Equals/
' NotEquals (see AlarmRuleEditorForm, which restricts the operator picker
' accordingly); numeric tags (Byte/Word/Int/DWord/DInt/Real/Time) support
' all six.
Public Enum AlarmComparisonOperator

    Equals
    NotEquals
    GreaterThan
    GreaterThanOrEqual
    LessThan
    LessThanOrEqual

End Enum
