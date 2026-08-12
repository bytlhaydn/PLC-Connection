Imports System
Imports System.Collections.Generic
Imports System.Threading.Tasks

#If DEBUG Then
''' <summary>
''' Task 4: Unit testing suite for Batch Read and Batch Write PLC operation integrity.
''' Verifies that every tag resolves exclusively to its owning PLC connection
''' and that no silent fallback to arbitrary connections occurs.
''' </summary>
Public Class BatchOperationIntegrityTests

    Public Shared Function RunAllTests() As Boolean
        Dim passed As Boolean = True

        passed = passed And TestBatchReadStrictOwnershipNoFallback()
        passed = passed And TestBatchWriteStrictOwnershipNoFallback()

        Return passed
    End Function

    Private Shared Function TestBatchReadStrictOwnershipNoFallback() As Boolean
        Dim configRepo As New PLCConfigurationRepository()
        Dim connManager As New PLCConnectionManager(configRepo)
        Dim tagRepo As New TagRepository(New DatabaseManager())

        Dim batchReadService As New BatchReadService(connManager, tagRepo)

        Dim testTag As New Tag With {
            .Id = Guid.NewGuid(),
            .Name = "UnconnectedPLC_Tag",
            .Address = "DB1.DBD0",
            .PLCId = Guid.NewGuid(),
            .PLCName = "NonExistentPLC",
            .Enabled = True
        }

        Dim req As New BatchReadRequest With {
            .SelectedTags = New List(Of Tag) From {testTag}
        }

        Dim taskResult = Task.Run(Function() batchReadService.ExecuteBatchReadAsync(req)).Result

        ' Must contain 1 failed tag result due to missing PLC connection, NOT fallback
        If taskResult.TagResults.Count <> 1 Then Return False
        Dim res = taskResult.TagResults(0)

        If res.IsSuccess Then Return False
        If Not res.ErrorMessage.Contains("No matching PLC connection") AndAlso Not res.ErrorMessage.Contains("not connected") Then Return False

        Return True
    End Function

    Private Shared Function TestBatchWriteStrictOwnershipNoFallback() As Boolean
        Dim configRepo As New PLCConfigurationRepository()
        Dim connManager As New PLCConnectionManager(configRepo)
        Dim tagRepo As New TagRepository(New DatabaseManager())

        Dim batchWriteService As New BatchWriteService(connManager, tagRepo, New WriteEngine())

        Dim testTag As New Tag With {
            .Id = Guid.NewGuid(),
            .Name = "UnconnectedPLC_Tag2",
            .Address = "DB1.DBD4",
            .PLCId = Guid.NewGuid(),
            .PLCName = "NonExistentPLC2",
            .Enabled = True
        }

        Dim req As New BatchWriteRequest With {
            .Items = New List(Of BatchWriteItem) From {
                New BatchWriteItem With {.Tag = testTag, .Value = 123}
            }
        }

        Dim taskResult = Task.Run(Function() batchWriteService.ExecuteBatchWriteAsync(req)).Result

        If taskResult.TagResults.Count <> 1 Then Return False
        Dim res = taskResult.TagResults(0)

        If res.IsSuccess Then Return False
        If Not res.ErrorMessage.Contains("No matching PLC connection") AndAlso Not res.ErrorMessage.Contains("not connected") Then Return False

        Return True
    End Function

End Class
#End If
