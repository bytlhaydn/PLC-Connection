' [New] is bracket-escaped because New is a VB reserved keyword - the
' identifier itself is still exactly "New" (ToString() returns "New").
Public Enum TIASynchronizationStatus

    [New]

    Existing

    Changed

    Invalid

End Enum
