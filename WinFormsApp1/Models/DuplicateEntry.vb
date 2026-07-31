' One duplicate group found by DuplicateDetector. For a Name-type entry,
' TagName holds the shared name and Address is left empty; for an
' Address-type entry, Address holds the shared address and TagName is left
' empty - matching the sprint's two example entries.
Public Class DuplicateEntry

    Public Property DuplicateType As DuplicateType

    Public Property TagName As String

    Public Property Address As String

    Public Property Occurrences As Integer

End Class
