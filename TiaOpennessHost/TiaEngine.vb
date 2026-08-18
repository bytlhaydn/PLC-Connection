Imports System.IO
Imports System.Linq
Imports System.Xml.Linq

' TIA Openness Out-of-Process Host Task: this is the exact body of the
' former TIAProjectService.vb, moved here unchanged (same TIA Openness
' foundation/project-open-close/device-enumeration/program-block-and-Data-
' Block-and-DB-member-enumeration/Data-Block-member-import logic) - proven
' by the TIA Openness .NET Runtime Compatibility Investigation to require
' .NET Framework, which is exactly what this project targets. Owns the one
' TiaPortal instance and the one Project instance this process ever
' creates, and is the ONLY class in the whole solution allowed to reference
' the Siemens.Engineering namespace - every other project (the main .NET 10
' application, TiaOpenness.Contracts) talks to it, indirectly, through
' Program.vb's Named Pipe/JSON dispatcher and the plain TiaOpenness.Contracts
' types (TIAPortalMode, TIAConnectionResult, TIAProjectInfo,
' TIADeviceInfo/TIADeviceReport, TIAProgramBlockInfo/TIAProgramBlockReport,
' TIADataBlockInfo/TIADataBlockReport,
' TIADataBlockMemberInfo/TIADataBlockMemberReport,
' TIAImportCandidateInfo/TIAImportCandidateReport) and never sees a Siemens
' type or a Siemens exception.
'
' The real behavior change from the original TIAProjectService:
' ImportDataBlockMembers no longer takes a TagRepository (this process has
' no reference to it - TagRepository is SQLite-backed and lives only in the
' main .NET 10 application) and no longer calls TagValidator/
' repository.Add itself. TIA Tag Import Redesign - Phase 1 further replaced
' the Data Block/member walk itself: it no longer uses
' Member.GetAttribute/S7AddressBuilder at all (Interface.Member does not
' expose "DataTypeName"/"Offset" in TIA Openness V18 - see
' ImportDataBlockMembers's own remarks below), so no S7 address is ever
' computed here and every candidate's Address is always empty. It still
' returns the same classification shape (importable candidate vs.
' skipped-with-a-reason) as a plain TIAImportCandidateReport; the main
' application's TIAProjectService (the IPC client) does the
' validation-and-Add step that used to happen right here, inline, in the
' same method.
Public Class TiaEngine
    Implements IDisposable

    Private Enum BlockCategory
        Ob
        Fb
        Fc
        Db
        Other
    End Enum

    Private _tiaPortal As Siemens.Engineering.TiaPortal
    Private _currentProject As Siemens.Engineering.Project
    Private _disposed As Boolean = False

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _tiaPortal IsNot Nothing
        End Get
    End Property

    Public ReadOnly Property HasOpenProject As Boolean
        Get
            Return _currentProject IsNot Nothing
        End Get
    End Property

    Public ReadOnly Property CurrentProject As TIAProjectInfo
        Get
            If _currentProject Is Nothing Then
                Return Nothing
            End If

            Return BuildProjectInfo()

        End Get
    End Property

    Public Function Initialize(mode As TIAPortalMode) As TIAConnectionResult

        Logger.LogInfo("TIA Openness initialization started.", "TiaOpennessHost")

        If _tiaPortal IsNot Nothing Then

            Logger.LogInfo(
                "TIA Openness already initialized; reusing the existing instance.", "TiaOpennessHost")

            Return BuildSuccessResult()

        End If

        Try

            Dim siemensMode As Siemens.Engineering.TiaPortalMode = ToSiemensMode(mode)

            _tiaPortal = New Siemens.Engineering.TiaPortal(siemensMode)

            Dim result As TIAConnectionResult = BuildSuccessResult()

            Logger.LogInfo(
                $"TIA Openness initialization succeeded (Version {result.PortalVersion}).", "TiaOpennessHost")

            Return result

        Catch ex As Siemens.Engineering.EngineeringException

            _tiaPortal = Nothing

            Logger.LogError($"TIA Openness initialization failed: {ex.Message}", "TiaOpennessHost")

            Return BuildFailureResult(ex.Message)

        Catch ex As Exception

            _tiaPortal = Nothing

            Logger.LogError($"TIA Openness initialization failed: {ex.Message}", "TiaOpennessHost")

            Return BuildFailureResult(ex.Message)

        End Try

    End Function

    Public Function OpenProject(projectPath As String) As TIAProjectInfo

        Logger.LogInfo($"Opening TIA project: {projectPath}", "TiaOpennessHost")

        If Not File.Exists(projectPath) Then

            Dim message As String = $"Project file not found: {projectPath}"
            Logger.LogError(message, "TiaOpennessHost")
            Throw New FileNotFoundException(message, projectPath)

        End If

        If _tiaPortal Is Nothing Then

            Dim initResult As TIAConnectionResult = Initialize(TIAPortalMode.WithUserInterface)

            If Not initResult.Success Then

                Dim message As String = $"Cannot open project - TIA Openness initialization failed: {initResult.ErrorMessage}"
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

        End If

        If _currentProject IsNot Nothing Then
            CloseProject()
        End If

        Try

            Dim fileInfo As New FileInfo(projectPath)

            _currentProject = _tiaPortal.Projects.Open(fileInfo)

            Dim info As TIAProjectInfo = BuildProjectInfo()

            Logger.LogInfo(
                $"TIA project opened: {info.ProjectName} (Version {info.ProjectVersion}).", "TiaOpennessHost")

            Return info

        Catch ex As Siemens.Engineering.EngineeringException

            _currentProject = Nothing

            Logger.LogError($"Opening TIA project failed: {ex.Message}", "TiaOpennessHost")

            Throw New InvalidOperationException($"Failed to open the TIA project: {ex.Message}", ex)

        Catch ex As UnauthorizedAccessException

            _currentProject = Nothing

            Logger.LogError($"Opening TIA project failed (access denied): {ex.Message}", "TiaOpennessHost")

            Throw New InvalidOperationException($"Access denied while opening the project: {ex.Message}", ex)

        Catch ex As Exception

            _currentProject = Nothing

            Logger.LogError($"Opening TIA project failed: {ex.Message}", "TiaOpennessHost")

            Throw New InvalidOperationException($"Failed to open the TIA project: {ex.Message}", ex)

        End Try

    End Function

    Public Sub CloseProject()

        If _currentProject Is Nothing Then
            Return
        End If

        Try

            _currentProject.Close()

            Logger.LogInfo("TIA project closed.", "TiaOpennessHost")

        Catch ex As Exception

            Logger.LogError($"Closing TIA project encountered an error: {ex.Message}", "TiaOpennessHost")

        Finally

            _currentProject = Nothing

        End Try

    End Sub

    Private Function BuildProjectInfo() As TIAProjectInfo

        Return New TIAProjectInfo With {
            .ProjectName = _currentProject.Name,
            .ProjectPath = _currentProject.Path.FullName,
            .ProjectVersion = _currentProject.Version,
            .IsOpen = True
        }

    End Function

    Public Function GetDevices() As TIADeviceReport

        Logger.LogInfo("Device enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate devices - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate devices - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim report As New TIADeviceReport()

            For Each device As Siemens.Engineering.HW.Device In _currentProject.Devices

                Dim info As TIADeviceInfo = BuildDeviceInfo(device)

                report.Devices.Add(info)
                report.DeviceCount += 1

                If info.IsPLC Then
                    report.PLCCount += 1
                End If

            Next

            Logger.LogInfo(
                $"Device enumeration completed ({report.DeviceCount} device(s), {report.PLCCount} PLC(s)).", "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"Device enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate devices: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"Device enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate devices: {ex.Message}", ex)

        End Try

    End Function

    Private Function BuildDeviceInfo(device As Siemens.Engineering.HW.Device) As TIADeviceInfo

        Dim name As String = TryGetName(device)

        Dim typeName As String = TryGetAttributeString(device, "TypeName")

        If String.IsNullOrEmpty(typeName) Then
            typeName = TryGetTypeIdentifier(device)
        End If

        Dim orderNumber As String = TryGetAttributeString(device, "OrderNumber")
        Dim firmwareVersion As String = TryGetAttributeString(device, "FirmwareVersion")

        Return New TIADeviceInfo With {
            .Name = name,
            .TypeName = typeName,
            .OrderNumber = orderNumber,
            .FirmwareVersion = firmwareVersion,
            .IsPLC = ClassifyIsPlc(typeName, orderNumber)
        }

    End Function

    Private Function TryGetName(device As Siemens.Engineering.HW.Device) As String

        Try
            Return device.Name
        Catch
            Return String.Empty
        End Try

    End Function

    Private Function TryGetTypeIdentifier(device As Siemens.Engineering.HW.Device) As String

        Try
            Return device.TypeIdentifier
        Catch
            Return String.Empty
        End Try

    End Function

    Private Function TryGetAttributeString(device As Siemens.Engineering.HW.Device, attributeName As String) As String

        Try

            Dim value As Object = device.GetAttribute(attributeName)

            Return If(value Is Nothing, String.Empty, value.ToString())

        Catch

            Return String.Empty

        End Try

    End Function

    Private Function ClassifyIsPlc(typeName As String, orderNumber As String) As Boolean

        Return ContainsCpu(typeName) OrElse ContainsCpu(orderNumber)

    End Function

    Private Function ContainsCpu(value As String) As Boolean

        Return Not String.IsNullOrEmpty(value) AndAlso
               value.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) >= 0

    End Function

    Public Function GetProgramBlocks() As TIAProgramBlockReport

        Logger.LogInfo("Program block enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate program blocks - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate program blocks - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate program blocks - no PLC software was found in the open project."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Logger.LogInfo($"PLC software located: {plcSoftware.Name}.", "TiaOpennessHost")

            Dim report As New TIAProgramBlockReport()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)
                AddBlockToReport(entry.Key, entry.Value, report)
            Next

            Logger.LogInfo(
                $"Program block enumeration completed ({report.BlockCount} block(s): " &
                $"{report.DataBlockCount} DB, {report.FunctionBlockCount} FB, " &
                $"{report.FunctionCount} FC, {report.OrganizationBlockCount} OB).",
                "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"Program block enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate program blocks: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"Program block enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate program blocks: {ex.Message}", ex)

        End Try

    End Function

    Public Function GetDataBlocks() As TIADataBlockReport

        Logger.LogInfo("Data Block enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate data blocks - no PLC software was found in the open project."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Logger.LogInfo($"PLC software located: {plcSoftware.Name}.", "TiaOpennessHost")

            Dim report As New TIADataBlockReport()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)

                Dim dataBlock As Siemens.Engineering.SW.Blocks.DataBlock = TryCast(entry.Key, Siemens.Engineering.SW.Blocks.DataBlock)

                If dataBlock Is Nothing Then
                    Continue For
                End If

                AddDataBlockToReport(dataBlock, entry.Value, report)

            Next

            Logger.LogInfo(
                $"Data Block enumeration completed ({report.DataBlockCount} DB(s): " &
                $"{report.GlobalDataBlockCount} Global, {report.InstanceDataBlockCount} Instance, " &
                $"{report.SystemDataBlockCount} System).",
                "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"Data Block enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"Data Block enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        End Try

    End Function

    Private Sub AddDataBlockToReport(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock,
                                      isSystemBlock As Boolean,
                                      report As TIADataBlockReport)

        report.DataBlocks.Add(BuildDataBlockInfo(dataBlock, isSystemBlock))

        report.DataBlockCount += 1

        If isSystemBlock Then

            report.SystemDataBlockCount += 1

        ElseIf TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.InstanceDB Then

            report.InstanceDataBlockCount += 1

        Else

            report.GlobalDataBlockCount += 1

        End If

    End Sub

    Private Function BuildDataBlockInfo(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock, isSystemBlock As Boolean) As TIADataBlockInfo

        Return New TIADataBlockInfo With {
            .Name = TryGetBlockName(dataBlock),
            .Number = TryGetBlockNumber(dataBlock),
            .Type = GetDataBlockTypeLabel(dataBlock),
            .IsInstanceDB = TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.InstanceDB,
            .IsSystemBlock = isSystemBlock
        }

    End Function

    Private Function GetDataBlockTypeLabel(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock) As String

        If TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.InstanceDB Then
            Return "Instance"

        ElseIf TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.ArrayDB Then
            Return "Array"

        ElseIf TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.GlobalDB Then
            Return "Global"

        Else
            Return "DataBlock"

        End If

    End Function

    Private Function TryGetBlockNumber(block As Siemens.Engineering.SW.Blocks.PlcBlock) As Integer?

        Try
            Return block.Number
        Catch
            Return Nothing
        End Try

    End Function

    Public Function GetDataBlockMembers() As TIADataBlockMemberReport

        Logger.LogInfo("DB member enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate data block members - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate data block members - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate data block members - no PLC software was found in the open project."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Dim report As New TIADataBlockMemberReport()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)

                Dim dataBlock As Siemens.Engineering.SW.Blocks.DataBlock = TryCast(entry.Key, Siemens.Engineering.SW.Blocks.DataBlock)

                If dataBlock Is Nothing Then
                    Continue For
                End If

                report.DataBlockCount += 1

                Dim dataBlockName As String = TryGetBlockName(dataBlock)
                Dim dataBlockNumber As Integer? = TryGetBlockNumber(dataBlock)
                Dim topLevelMembers As Siemens.Engineering.SW.Blocks.Interface.MemberComposition = TryGetInterfaceMembers(dataBlock)

                If topLevelMembers IsNot Nothing Then
                    CollectMembersFromComposition(dataBlockName, dataBlockNumber, topLevelMembers, String.Empty, report)
                End If

            Next

            Logger.LogInfo(
                $"DB member enumeration completed ({report.DataBlockCount} Data Block(s), {report.MemberCount} member(s)).",
                "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"DB member enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data block members: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"DB member enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data block members: {ex.Message}", ex)

        End Try

    End Function

    Private Function TryGetInterfaceMembers(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock) As Siemens.Engineering.SW.Blocks.Interface.MemberComposition

        Try
            Return dataBlock.Interface.Members
        Catch
            Return Nothing
        End Try

    End Function

    Private Sub CollectMembersFromComposition(dataBlockName As String,
                                               dataBlockNumber As Integer?,
                                               members As Siemens.Engineering.SW.Blocks.Interface.MemberComposition,
                                               parentPath As String,
                                               report As TIADataBlockMemberReport)

        For Each member As Siemens.Engineering.SW.Blocks.Interface.Member In members

            Dim memberName As String = TryGetMemberName(member)
            Dim fullPath As String = If(String.IsNullOrEmpty(parentPath), memberName, $"{parentPath}.{memberName}")

            Dim dataTypeName As String = TryGetMemberAttributeString(member, "DataTypeName")
            Dim isArray As Boolean = IsArrayDataType(dataTypeName)

            Dim nestedMembers As Siemens.Engineering.SW.Blocks.Interface.MemberComposition =
                If(isArray, Nothing, TryGetNestedMembers(member))

            If nestedMembers IsNot Nothing AndAlso nestedMembers.Count > 0 Then

                CollectMembersFromComposition(dataBlockName, dataBlockNumber, nestedMembers, fullPath, report)

            Else

                report.Members.Add(New TIADataBlockMemberInfo With {
                    .DataBlockName = dataBlockName,
                    .DataBlockNumber = dataBlockNumber,
                    .MemberName = fullPath,
                    .DataType = dataTypeName,
                    .Offset = TryGetMemberAttributeString(member, "Offset"),
                    .Comment = TryGetMemberAttributeString(member, "Comment"),
                    .IsArray = isArray
                })

                report.MemberCount += 1

            End If

        Next

    End Sub

    Private Function TryGetMemberName(member As Siemens.Engineering.SW.Blocks.Interface.Member) As String

        Try
            Return member.Name
        Catch
            Return String.Empty
        End Try

    End Function

    Private Function TryGetMemberAttributeString(member As Siemens.Engineering.SW.Blocks.Interface.Member, attributeName As String) As String

        Try

            Dim value As Object = member.GetAttribute(attributeName)

            Return If(value Is Nothing, String.Empty, value.ToString())

        Catch

            Return String.Empty

        End Try

    End Function

    Private Function TryGetNestedMembers(member As Siemens.Engineering.SW.Blocks.Interface.Member) As Siemens.Engineering.SW.Blocks.Interface.MemberComposition

        Try

            Dim engineeringObject As Siemens.Engineering.IEngineeringObject = member
            Dim composition As Siemens.Engineering.IEngineeringCompositionOrObject = engineeringObject.GetComposition("Members")

            Return TryCast(composition, Siemens.Engineering.SW.Blocks.Interface.MemberComposition)

        Catch

            Return Nothing

        End Try

    End Function

    Private Function IsArrayDataType(dataTypeName As String) As Boolean

        Return Not String.IsNullOrEmpty(dataTypeName) AndAlso
               dataTypeName.IndexOf("Array[", StringComparison.OrdinalIgnoreCase) >= 0

    End Function

    ' Import Scope Restriction: the "real Data Block" filter (skip system
    ' blocks, skip non-DataBlock PlcBlocks, allow-list GlobalDB/InstanceDB/
    ' ArrayDB only) - shared by GetDataBlockNames() (the picker's list) and
    ' ImportDataBlockMembers() (the actual import) so both always agree on
    ' exactly the same definition of "real Data Block" instead of it being
    ' computed twice. See IsRealDataBlock's own remarks for why this is an
    ' allow-list rather than a deny-list.
    Private Function GetImportableDataBlocks(plcSoftware As Siemens.Engineering.SW.PlcSoftware) As List(Of Siemens.Engineering.SW.Blocks.DataBlock)

        Dim result As New List(Of Siemens.Engineering.SW.Blocks.DataBlock)

        For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)

            If entry.Value Then
                Continue For
            End If

            Dim dataBlock As Siemens.Engineering.SW.Blocks.DataBlock = TryCast(entry.Key, Siemens.Engineering.SW.Blocks.DataBlock)

            If dataBlock Is Nothing Then
                Continue For
            End If

            If Not IsRealDataBlock(dataBlock) Then
                Continue For
            End If

            result.Add(dataBlock)

        Next

        Return result

    End Function

    ' Single-Data-Block Import Workflow: lists every real Data Block's
    ' name so the main application can show a picker before importing -
    ' lightweight (no DataBlock.Export() calls at all, just the same block
    ' walk GetDataBlocks()/ImportDataBlockMembers() already do), so it's
    ' fast even on a project with hundreds of blocks.
    Public Function GetDataBlockNames() As TIADataBlockListReport

        Logger.LogInfo("Data Block name enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate data blocks - no PLC software was found in the open project."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Dim report As New TIADataBlockListReport()

            For Each dataBlock As Siemens.Engineering.SW.Blocks.DataBlock In GetImportableDataBlocks(plcSoftware)
                report.DataBlockNames.Add(TryGetBlockName(dataBlock))
            Next

            Logger.LogInfo($"Data Block name enumeration completed ({report.DataBlockNames.Count} real Data Block(s)).", "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"Data Block name enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"Data Block name enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        End Try

    End Function

    ' TIA Tag Import Redesign - Phase 1: proven (via GetAttributeInfos() on a
    ' real member, and via an EngineeringNotSupportedException for every
    ' guessed name) that Siemens.Engineering.SW.Blocks.Interface.Member does
    ' not expose "DataTypeName" or "Offset" as live attributes in TIA
    ' Openness V18 - the former CollectImportCandidates (which called
    ' GetAttribute for both) was calling an API that does not exist, which
    ' is why every candidate used to be skipped. The only place Siemens
    ' actually publishes a member's data type is the officially documented
    ' DataBlock.Export() XML (confirmed against a real export of this same
    ' project's db310_pc_haberlesme1: <Member Name="HatNo" Datatype="Int">
    ' with nested <Sections><Section>...</Section></Sections> for
    ' struct/UDT-typed members) - no byte/bit offset appears anywhere in
    ' that XML either, for Standard or Optimized blocks alike, so this
    ' import intentionally never computes an S7 address. Every imported
    ' candidate's Address is left empty; assigning a real address is a
    ' separate, not-yet-implemented phase.
    '
    ' Single-Data-Block Import Workflow: now targets exactly one Data
    ' Block (dbName, chosen by the user from a GetDataBlockNames() picker)
    ' instead of looping every Data Block in the project - the per-Data-
    ' Block logic itself (ImportDataBlockMembersFromExport, XML export,
    ' array-of-struct expansion, member walk) is completely unchanged.
    Public Function ImportDataBlockMembers(dbName As String) As TIAImportCandidateReport

        Logger.LogInfo($"TIA Data Block member import started for '{dbName}'.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot import data block members - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot import data block members - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If String.IsNullOrWhiteSpace(dbName) Then

            Dim message As String = "Cannot import data block members - no Data Block was specified."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot import data block members - no PLC software was found in the open project."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Dim targetDataBlock As Siemens.Engineering.SW.Blocks.DataBlock = Nothing

            For Each dataBlock As Siemens.Engineering.SW.Blocks.DataBlock In GetImportableDataBlocks(plcSoftware)

                If String.Equals(TryGetBlockName(dataBlock), dbName, StringComparison.OrdinalIgnoreCase) Then
                    targetDataBlock = dataBlock
                    Exit For
                End If

            Next

            If targetDataBlock Is Nothing Then

                Dim message As String = $"Cannot import data block members - Data Block '{dbName}' was not found (or is not a real Data Block)."
                Logger.LogError(message, "TiaOpennessHost")
                Throw New InvalidOperationException(message)

            End If

            Dim report As New TIAImportCandidateReport()

            ImportDataBlockMembersFromExport(targetDataBlock, dbName, report)

            Logger.LogInfo(
                $"TIA Data Block member import completed for '{dbName}' - Candidates: {report.Candidates.Count}, Skipped members: {report.SkippedEntries.Count}.",
                "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"TIA Data Block member import failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to import data block members: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"TIA Data Block member import failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to import data block members: {ex.Message}", ex)

        End Try

    End Function

    ' Import Scope Restriction: explicit allow-list of the real, user-
    ' visible Data Block subtypes - confirmed via reflection against the
    ' installed Siemens.Engineering V18 assembly to be exactly these three
    ' (GlobalDB, InstanceDB, ArrayDB). Deliberately an allow-list rather
    ' than a deny-list: DataBlock's fourth known subclass,
    ' TechnologicalObjects.TechnologicalInstanceDB, is excluded by not
    ' being named here, and any future Siemens API addition is excluded by
    ' default too, rather than silently let through the way a bare
    ' "TypeOf x Is DataBlock" check already was.
    Private Function IsRealDataBlock(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock) As Boolean

        Return TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.GlobalDB OrElse
               TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.InstanceDB OrElse
               TypeOf dataBlock Is Siemens.Engineering.SW.Blocks.ArrayDB

    End Function

    Private Shared ReadOnly InterfaceXmlNamespace As XNamespace = "http://www.siemens.com/automation/Openness/SW/Interface/v5"

    ' Exports one Data Block to a temporary XML file (deleted in Finally)
    ' and walks its <Sections>/<Section>/<Member> tree - the block's own
    ' declared interface is the one <Sections> element in the document that
    ' is not nested inside a <Member>; every other <Sections> belongs to a
    ' struct/UDT-typed member's own nested fields.
    Private Sub ImportDataBlockMembersFromExport(dataBlock As Siemens.Engineering.SW.Blocks.DataBlock, dbName As String, report As TIAImportCandidateReport)

        ' Sprint 4.4: report the block's number alongside its members - TIA
        ' Openness gives this for free (unlike Offset, see below), and the
        ' main application's address formatter needs it to turn a
        ' calculated byte/bit offset into a "DB{n}...." address string.
        report.DBNumber = TryGetBlockNumber(dataBlock)

        Dim tempXmlPath As String = Path.Combine(Path.GetTempPath(), $"tia_export_{Guid.NewGuid()}.xml")

        Try

            Try
                dataBlock.Export(New FileInfo(tempXmlPath), Siemens.Engineering.ExportOptions.WithDefaults)
            Catch ex As Exception
                report.SkippedEntries.Add($"Data Block '{dbName}': export failed - {ex.Message}")
                Return
            End Try

            Dim doc As XDocument

            Try
                doc = XDocument.Load(tempXmlPath)
            Catch ex As Exception
                report.SkippedEntries.Add($"Data Block '{dbName}': export XML could not be parsed - {ex.Message}")
                Return
            End Try

            Dim topSections As XElement =
                doc.Descendants(InterfaceXmlNamespace + "Sections") _
                   .FirstOrDefault(Function(s) Not s.Ancestors(InterfaceXmlNamespace + "Member").Any())

            If topSections Is Nothing Then
                report.SkippedEntries.Add($"Data Block '{dbName}': no interface section found in export.")
                Return
            End If

            For Each sectionEl As XElement In topSections.Elements(InterfaceXmlNamespace + "Section")
                WalkExportedMembers(dbName, sectionEl.Elements(InterfaceXmlNamespace + "Member"), String.Empty, report)
            Next

        Finally

            Try
                If File.Exists(tempXmlPath) Then
                    File.Delete(tempXmlPath)
                End If
            Catch
            End Try

        End Try

    End Sub

    ' Phase 1 review fix: an array whose element type is itself a
    ' struct/UDT carries a nested <Sections> exactly like a plain (non-
    ' array) struct member does - Siemens exports the element type's field
    ' template once, not once per element. Recursing into it the same way
    ' a plain struct is recursed would silently produce one candidate per
    ' field (e.g. "...Adimlar.Islem_no") that looks like a single scalar
    ' tag but is actually a field repeated across every array element -
    ' confirmed against this project's own real export (db310_pc_haberlesme1's
    ' "Adimlar" member: Datatype="Array[1..50] of &quot;Udt_Islem&quot;"
    ' with a nested <Sections> template for Islem_no/Prg_No/...). This
    ' constant caps how many elements ExpandArrayOfStructMembers will
    ' fully enumerate, purely as a safety valve against a pathological
    ' bound (e.g. Array[1..50000]) generating an unreasonable number of
    ' candidates - every array in this project's real export is well
    ' under this.
    Private Const MaxArrayElementsToExpand As Integer = 500

    Private Shared ReadOnly ArrayBoundsPattern As New System.Text.RegularExpressions.Regex(
        "^Array\[\s*(-?\d+)\s*\.\.\s*(-?\d+)\s*\]\s+of\s+.+$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase)

    ' Recurses into a struct/UDT-typed member's own nested <Sections> the
    ' same way the DB's own top-level Sections is walked - this is what
    ' produces dotted paths like "Panel_Islemler.Reset" for nested members,
    ' matching a real UDT-typed member confirmed in this project's export:
    ' <Member Name="Panel_Islemler" Datatype="&quot;Udt_PC_Panel&quot;">
    '   <Sections><Section Name="None">
    '     <Member Name="Reset" Datatype="Bool" />
    '     ...
    Private Sub WalkExportedMembers(dbName As String, members As IEnumerable(Of XElement), parentPath As String, report As TIAImportCandidateReport)

        For Each memberEl As XElement In members

            Dim memberName As String = CStr(memberEl.Attribute("Name"))

            If String.IsNullOrEmpty(memberName) Then
                Continue For
            End If

            Dim fullPath As String = If(String.IsNullOrEmpty(parentPath), memberName, $"{parentPath}.{memberName}")

            Dim datatypeAttr As XAttribute = memberEl.Attribute("Datatype")
            Dim datatype As String = If(datatypeAttr IsNot Nothing, datatypeAttr.Value, String.Empty)

            Dim nestedSections As XElement = memberEl.Element(InterfaceXmlNamespace + "Sections")

            If nestedSections IsNot Nothing AndAlso IsArrayDatatypeText(datatype) Then

                ' Array-of-struct/UDT: never fall back to plain struct
                ' recursion for anything identified as an array, even if
                ' its bounds can't be parsed (e.g. a multi-dimensional
                ' array) - that would silently produce the exact incorrect,
                ' un-indexed field names this fix exists to prevent.
                Dim lowerBound As Integer
                Dim upperBound As Integer

                If TryParseArrayBounds(datatype, lowerBound, upperBound) Then

                    ExpandArrayOfStructMembers(dbName, fullPath, datatype, nestedSections, lowerBound, upperBound, report)

                Else

                    report.SkippedEntries.Add($"{dbName}.{fullPath}: Array of Struct is not supported.")

                End If

            ElseIf nestedSections IsNot Nothing Then

                For Each nestedSectionEl As XElement In nestedSections.Elements(InterfaceXmlNamespace + "Section")
                    WalkExportedMembers(dbName, nestedSectionEl.Elements(InterfaceXmlNamespace + "Member"), fullPath, report)
                Next

            ElseIf memberEl.Elements(InterfaceXmlNamespace + "Member").Any() Then

                ' Sprint 4.4C - Direct STRUCT Import Support: the second real
                ' STRUCT export shape this project's own Data Blocks use
                ' (confirmed against db310_pc_haberlesme1's PC_Gelen/
                ' PC_Giden members) - a generic Datatype="Struct" member
                ' whose fields are direct <Member> children of the member
                ' element itself, with no <Sections> wrapper at all (unlike
                ' a quoted UDT reference, which always uses the wrapped
                ' shape handled above). Recursing through this exact same
                ' method - not a second implementation - means unlimited
                ' nesting (struct-in-struct-in-struct), an array member
                ' inside it, and a Sections-wrapped UDT member inside it are
                ' all already handled by whichever branch each nested
                ' <Member> matches on the next call, with no duplicated
                ' array/struct logic here.
                WalkExportedMembers(dbName, memberEl.Elements(InterfaceXmlNamespace + "Member"), fullPath, report)

            Else

                ' Tag Name Fix: Name is the exact symbolic member path as it
                ' appears in TIA Portal (fullPath alone - e.g. "HatNo" or
                ' "Panel_Islemler.Reset"), never DB-qualified. Previously
                ' this was "{dbName}.{fullPath}" to work around
                ' TagValidator's duplicate-name check being Name-only,
                ' which would otherwise reject every same-named member in
                ' a second Data Block (e.g. db301_pc_haberlesme.HatNo
                ' after db310_pc_haberlesme1.HatNo already existed). That
                ' check is now (Group + Name) (TagValidator.Validate), so
                ' Group alone (set to dbName below) already disambiguates
                ' identically-named members across different Data Blocks -
                ' the Name itself no longer needs to carry the DB name.
                report.Candidates.Add(New TIAImportCandidateInfo With {
                    .TagName = fullPath,
                    .Address = String.Empty,
                    .DataType = datatype,
                    .Group = dbName,
                    .Description = ReadMemberComment(memberEl)
                })

            End If

        Next

    End Sub

    ' Array-of-struct/UDT handling (Phase 1 review fix): the array's bounds
    ' are a fixed, declared part of the type ("Array[1..50] of ...") and
    ' every element shares the exact same field layout (arrays are
    ' homogeneous), so every element's field names can be safely
    ' synthesized without reading anything per-element from TIA - generates
    ' "Recipe[1].Temperature", "Recipe[2].Temperature", ... one full walk
    ' of the same nested-Sections template per index. Falls back to a
    ' single clear SkippedEntries message (never a guessed/incorrect tag
    ' name) when the element count would be unreasonably large.
    Private Sub ExpandArrayOfStructMembers(dbName As String,
                                            fullPath As String,
                                            datatype As String,
                                            nestedSections As XElement,
                                            lowerBound As Integer,
                                            upperBound As Integer,
                                            report As TIAImportCandidateReport)

        Dim elementCount As Long = CLng(upperBound) - CLng(lowerBound) + 1L

        If elementCount < 1L OrElse elementCount > MaxArrayElementsToExpand Then

            report.SkippedEntries.Add($"{dbName}.{fullPath}: Array of Struct is not supported.")
            Return

        End If

        For index As Integer = lowerBound To upperBound

            Dim indexedPath As String = $"{fullPath}[{index}]"

            For Each nestedSectionEl As XElement In nestedSections.Elements(InterfaceXmlNamespace + "Section")
                WalkExportedMembers(dbName, nestedSectionEl.Elements(InterfaceXmlNamespace + "Member"), indexedPath, report)
            Next

        Next

    End Sub

    ' True for any Siemens Datatype text that declares an array ("Array[...]
    ' of ..."), regardless of whether TryParseArrayBounds below can further
    ' decompose its bounds - used by WalkExportedMembers to decide whether
    ' a struct-shaped member (one with nested <Sections>) must never be
    ' flattened as a plain struct, even when its exact bounds can't be
    ' parsed (e.g. a multi-dimensional array falls in that "can't parse"
    ' case and is skipped with a message instead, never silently
    ' mis-flattened).
    Private Function IsArrayDatatypeText(datatype As String) As Boolean

        Return Not String.IsNullOrEmpty(datatype) AndAlso
               datatype.TrimStart().StartsWith("Array[", StringComparison.OrdinalIgnoreCase)

    End Function

    ' Parses Siemens's "Array[low..high] of X" Datatype text. Only matches
    ' a single-dimension, numeric-bound range - a multi-dimensional array
    ' ("Array[1..5, 1..5] of X") or any other shape this doesn't recognize
    ' returns False, which the caller (WalkExportedMembers) treats as
    ' "array of struct with un-enumerable bounds" and skips with a clear
    ' message rather than guessing.
    Private Function TryParseArrayBounds(datatype As String, ByRef lowerBound As Integer, ByRef upperBound As Integer) As Boolean

        lowerBound = 0
        upperBound = 0

        If String.IsNullOrEmpty(datatype) Then
            Return False
        End If

        Dim match As System.Text.RegularExpressions.Match = ArrayBoundsPattern.Match(datatype.Trim())

        If Not match.Success Then
            Return False
        End If

        Return Integer.TryParse(match.Groups(1).Value, lowerBound) AndAlso
               Integer.TryParse(match.Groups(2).Value, upperBound)

    End Function

    Private Function ReadMemberComment(memberEl As XElement) As String

        Dim commentEl As XElement = memberEl.Element(InterfaceXmlNamespace + "Comment")

        If commentEl Is Nothing Then
            Return String.Empty
        End If

        Dim textEl As XElement = commentEl.Elements(InterfaceXmlNamespace + "MultiLanguageText").FirstOrDefault()

        If textEl IsNot Nothing Then
            Return textEl.Value
        End If

        Return commentEl.Value

    End Function

    Public Function GetPlcs() As TIAPlcReport

        Logger.LogInfo("PLC enumeration started.", "TiaOpennessHost")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate PLCs - TIA Openness has not been initialized."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate PLCs - no TIA project is currently open."
            Logger.LogError(message, "TiaOpennessHost")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim report As New TIAPlcReport()

            For Each device As Siemens.Engineering.HW.Device In _currentProject.Devices

                Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftwareInItems(device.DeviceItems)

                If plcSoftware Is Nothing Then
                    Continue For
                End If

                report.Plcs.Add(BuildPlcInfo(device, plcSoftware))
                report.PlcCount += 1

            Next

            If report.Plcs.Count > 0 Then
                report.Plcs(0).IsSelected = True
            End If

            Logger.LogInfo($"PLC enumeration completed ({report.PlcCount} PLC(s) found).", "TiaOpennessHost")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            Logger.LogError($"PLC enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate PLCs: {ex.Message}", ex)

        Catch ex As Exception

            Logger.LogError($"PLC enumeration failed: {ex.Message}", "TiaOpennessHost")
            Throw New InvalidOperationException($"Failed to enumerate PLCs: {ex.Message}", ex)

        End Try

    End Function

    Private Function BuildPlcInfo(device As Siemens.Engineering.HW.Device, plcSoftware As Siemens.Engineering.SW.PlcSoftware) As TIAPlcInfo

        Dim cpuType As String = TryGetAttributeString(device, "TypeName")

        If String.IsNullOrEmpty(cpuType) Then
            cpuType = TryGetTypeIdentifier(device)
        End If

        Return New TIAPlcInfo With {
            .Name = TryGetPlcSoftwareName(plcSoftware),
            .DeviceName = TryGetName(device),
            .OrderNumber = TryGetAttributeString(device, "OrderNumber"),
            .FirmwareVersion = TryGetAttributeString(device, "FirmwareVersion"),
            .CpuType = cpuType,
            .IsSelected = False
        }

    End Function

    Private Function TryGetPlcSoftwareName(plcSoftware As Siemens.Engineering.SW.PlcSoftware) As String

        Try
            Return plcSoftware.Name
        Catch
            Return String.Empty
        End Try

    End Function

    Private Function FindPlcSoftware() As Siemens.Engineering.SW.PlcSoftware

        For Each device As Siemens.Engineering.HW.Device In _currentProject.Devices

            Dim software As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftwareInItems(device.DeviceItems)

            If software IsNot Nothing Then
                Return software
            End If

        Next

        Return Nothing

    End Function

    Private Function FindPlcSoftwareInItems(items As Siemens.Engineering.HW.DeviceItemComposition) As Siemens.Engineering.SW.PlcSoftware

        For Each item As Siemens.Engineering.HW.DeviceItem In items

            Dim container As Siemens.Engineering.HW.Features.SoftwareContainer =
                item.GetService(Of Siemens.Engineering.HW.Features.SoftwareContainer)()

            If container IsNot Nothing Then

                Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware =
                    TryCast(container.Software, Siemens.Engineering.SW.PlcSoftware)

                If plcSoftware IsNot Nothing Then
                    Return plcSoftware
                End If

            End If

            Dim nested As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftwareInItems(item.DeviceItems)

            If nested IsNot Nothing Then
                Return nested
            End If

        Next

        Return Nothing

    End Function

    Private Function CollectAllBlockEntries(plcSoftware As Siemens.Engineering.SW.PlcSoftware) As List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean))

        Dim entries As New List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean))

        CollectBlockEntriesFromGroup(plcSoftware.BlockGroup, isSystemBlock:=False, entries)
        CollectBlockEntriesFromSystemGroups(plcSoftware.BlockGroup.SystemBlockGroups, entries)

        Return entries

    End Function

    Private Sub CollectBlockEntriesFromGroup(group As Siemens.Engineering.SW.Blocks.PlcBlockGroup,
                                              isSystemBlock As Boolean,
                                              entries As List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)))

        For Each block As Siemens.Engineering.SW.Blocks.PlcBlock In group.Blocks
            entries.Add(New KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)(block, isSystemBlock))
        Next

        For Each subGroup As Siemens.Engineering.SW.Blocks.PlcBlockUserGroup In group.Groups
            CollectBlockEntriesFromGroup(subGroup, isSystemBlock, entries)
        Next

    End Sub

    Private Sub CollectBlockEntriesFromSystemGroups(systemGroups As Siemens.Engineering.SW.Blocks.PlcSystemBlockGroupComposition,
                                                     entries As List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)))

        For Each systemGroup As Siemens.Engineering.SW.Blocks.PlcSystemBlockGroup In systemGroups

            For Each block As Siemens.Engineering.SW.Blocks.PlcBlock In systemGroup.Blocks
                entries.Add(New KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)(block, True))
            Next

            CollectBlockEntriesFromSystemGroups(systemGroup.Groups, entries)

        Next

    End Sub

    Private Sub AddBlockToReport(block As Siemens.Engineering.SW.Blocks.PlcBlock,
                                  isSystemBlock As Boolean,
                                  report As TIAProgramBlockReport)

        Dim category As BlockCategory = ClassifyBlockCategory(block)

        report.Blocks.Add(New TIAProgramBlockInfo With {
            .Name = TryGetBlockName(block),
            .BlockType = GetBlockTypeLabel(category),
            .ProgrammingLanguage = TryGetProgrammingLanguage(block),
            .IsSystemBlock = isSystemBlock
        })

        report.BlockCount += 1

        Select Case category

            Case BlockCategory.Db
                report.DataBlockCount += 1

            Case BlockCategory.Fb
                report.FunctionBlockCount += 1

            Case BlockCategory.Fc
                report.FunctionCount += 1

            Case BlockCategory.Ob
                report.OrganizationBlockCount += 1

        End Select

    End Sub

    Private Function ClassifyBlockCategory(block As Siemens.Engineering.SW.Blocks.PlcBlock) As BlockCategory

        If TypeOf block Is Siemens.Engineering.SW.Blocks.OB Then
            Return BlockCategory.Ob

        ElseIf TypeOf block Is Siemens.Engineering.SW.Blocks.FB Then
            Return BlockCategory.Fb

        ElseIf TypeOf block Is Siemens.Engineering.SW.Blocks.FC Then
            Return BlockCategory.Fc

        ElseIf TypeOf block Is Siemens.Engineering.SW.Blocks.DataBlock Then
            Return BlockCategory.Db

        Else
            Return BlockCategory.Other

        End If

    End Function

    Private Function GetBlockTypeLabel(category As BlockCategory) As String

        Select Case category

            Case BlockCategory.Ob
                Return "OB"

            Case BlockCategory.Fb
                Return "FB"

            Case BlockCategory.Fc
                Return "FC"

            Case BlockCategory.Db
                Return "DB"

            Case Else
                Return "Other"

        End Select

    End Function

    Private Function TryGetBlockName(block As Siemens.Engineering.SW.Blocks.PlcBlock) As String

        Try
            Return block.Name
        Catch
            Return String.Empty
        End Try

    End Function

    Private Function TryGetProgrammingLanguage(block As Siemens.Engineering.SW.Blocks.PlcBlock) As String

        Try
            Return block.ProgrammingLanguage.ToString()
        Catch
            Return String.Empty
        End Try

    End Function

    Public Sub Shutdown()

        If _currentProject IsNot Nothing Then
            CloseProject()
        End If

        If _tiaPortal Is Nothing Then
            Return
        End If

        Try

            _tiaPortal.Dispose()

            Logger.LogInfo("TIA Openness shutdown completed.", "TiaOpennessHost")

        Catch ex As Exception

            Logger.LogError($"TIA Openness shutdown encountered an error: {ex.Message}", "TiaOpennessHost")

        Finally

            _tiaPortal = Nothing

        End Try

    End Sub

    Public Function GetInstalledVersion() As String

        Return GetType(Siemens.Engineering.TiaPortal).Assembly.GetName().Version.ToString()

    End Function

    Private Function BuildSuccessResult() As TIAConnectionResult

        Return New TIAConnectionResult With {
            .Success = True,
            .ErrorMessage = Nothing,
            .PortalVersion = GetPortalVersionDisplay(),
            .IsPortalRunning = True
        }

    End Function

    Private Function BuildFailureResult(errorMessage As String) As TIAConnectionResult

        Return New TIAConnectionResult With {
            .Success = False,
            .ErrorMessage = errorMessage,
            .PortalVersion = Nothing,
            .IsPortalRunning = False
        }

    End Function

    Private Function GetPortalVersionDisplay() As String

        Dim major As Integer = GetType(Siemens.Engineering.TiaPortal).Assembly.GetName().Version.Major

        Return $"V{major}"

    End Function

    Private Function ToSiemensMode(mode As TIAPortalMode) As Siemens.Engineering.TiaPortalMode

        Select Case mode

            Case TIAPortalMode.WithUserInterface
                Return Siemens.Engineering.TiaPortalMode.WithUserInterface

            Case Else
                Return Siemens.Engineering.TiaPortalMode.WithoutUserInterface

        End Select

    End Function

#Region "IDisposable"

    Protected Overridable Sub Dispose(disposing As Boolean)

        If _disposed Then
            Return
        End If

        If disposing Then
            Shutdown()
        End If

        _disposed = True

    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose

        Dispose(True)
        GC.SuppressFinalize(Me)

    End Sub

#End Region

End Class
