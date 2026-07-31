' Outcome of an AddressAnalyzer.Analyze() call. TagManagerControl only
' reads these properties to build its summary MessageBox, and passes
' Entries straight through to AddressAnalysisForm for display.
Public Class AddressAnalysisReport

    Public Property TotalTags As Integer = 0

    Public Property UniqueDataBlocks As Integer = 0

    Public Property Inputs As Integer = 0

    Public Property Outputs As Integer = 0

    Public Property Markers As Integer = 0

    Public Property DataBlocks As Integer = 0

    Public Property Entries As New List(Of AddressAnalysisEntry)

End Class
