Imports System
Imports System.Threading

''' <summary>
''' Sprint 28.1: Options configuration for executing Communication Diagnostics.
''' </summary>
Public Class CommunicationDiagnosticsOptions

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property PlcId As Guid?

    Public Property PlcName As String

    Public Property MaxRecords As Integer = 10000

    Public Property CancellationToken As CancellationToken = CancellationToken.None

End Class
