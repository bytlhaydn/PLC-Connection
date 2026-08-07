Imports System.Drawing.Printing

''' <summary>
''' Sprint 25.4: Configuration options for report printing.
''' </summary>
Public Class PrintOptions

    Public Property ReportType As PdfReportType = PdfReportType.AlarmHistory

    Public Property StartDate As DateTime?

    Public Property EndDate As DateTime?

    Public Property Title As String

    Public Property CompanyName As String = "PLC Connection & Automation System"

    Public Property Landscape As Boolean = True

    Public Property PaperSize As PaperKind = PaperKind.A4

    Public Property PrinterName As String

    Public Property MaxRecords As Integer = 5000

End Class
