Imports System
Imports System.Collections.Generic

''' <summary>
''' Represents per-PLC summary details for PLC Information Reports.
''' </summary>
Public Class PlcItemSummary

    Public Property PlcId As Guid
    Public Property Name As String
    Public Property CpuType As String
    Public Property IpAddress As String
    Public Property Rack As Integer
    Public Property Slot As Integer
    Public Property FirmwareVersion As String = "V1.0"
    Public Property IsConnected As Boolean
    Public Property ConnectedSince As DateTime?
    Public Property LastConnectionTime As DateTime?
    Public Property TotalTags As Integer
    Public Property EnabledTags As Integer
    Public Property DisabledTags As Integer

End Class

''' <summary>
''' Sprint 26.4: DTO holding calculated PLC inventory, connection rates, communication history, and tag counts.
''' </summary>
Public Class PlcInformationReportStatistics

    ' PLC Inventory Metrics
    Public Property TotalPlcCount As Integer
    Public Property ConnectedPlcCount As Integer
    Public Property DisconnectedPlcCount As Integer
    Public Property ConnectionRate As Double

    ' Tag Inventory Metrics
    Public Property TotalConfiguredTags As Integer
    Public Property EnabledTagsCount As Integer
    Public Property DisabledTagsCount As Integer

    ' Communication Summary Metrics
    Public Property TotalHistoryEvents As Integer
    Public Property SuccessfulConnectEvents As Integer
    Public Property FailedConnectEvents As Integer
    Public Property DisconnectEvents As Integer

    ' Individual PLC Summaries
    Public Property PlcSummaries As New List(Of PlcItemSummary)()

End Class
