Imports System.IO

' TIA Openness foundation layer (Sprint 13.1), project open/close
' (Sprint 13.2), device enumeration (Sprint 13.3), PLC software / program
' block enumeration (Sprint 13.4), Data Block and Data Block member
' enumeration (Sprints 13.5/13.6), and Data Block member import
' (Sprint 13.7). Owns the one TiaPortal instance and the one Project
' instance this application ever creates, and is the ONLY class in the
' project allowed to reference the Siemens.Engineering namespace - every
' other file (UI or otherwise) talks to this service through plain .NET
' types (TIAPortalMode, TIAConnectionResult, TIAProjectInfo,
' TIADeviceInfo/TIADeviceReport, TIAProgramBlockInfo/TIAProgramBlockReport,
' TIADataBlockInfo/TIADataBlockReport,
' TIADataBlockMemberInfo/TIADataBlockMemberReport, and the existing Tag/
' TagRepository/TagValidator/ImportResult types) and never sees a Siemens
' type or a Siemens exception.
Public Class TIAProjectService
    Implements IDisposable

    ' Internal-only block classification (Sprint 13.4) - never exposed on
    ' a model property (TIAProgramBlockInfo.BlockType is the plain,
    ' display-friendly "OB"/"FB"/"FC"/"DB"/"Other" String built from this).
    ' Named Ob/Fb/Fc/Db rather than the natural OB/FB/FC/DB to avoid "FC"
    ' colliding with nothing in particular, but mainly because "Function"
    ' is a VB reserved word and would need bracket-escaping as an enum
    ' member name.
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

    ' True only while this service owns a live TiaPortal instance.
    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _tiaPortal IsNot Nothing
        End Get
    End Property

    ' True only while this service owns a live, opened Project instance.
    Public ReadOnly Property HasOpenProject As Boolean
        Get
            Return _currentProject IsNot Nothing
        End Get
    End Property

    ' The currently open project, described purely with application
    ' models - Nothing if no project is open. Never returns the Siemens
    ' Project object itself.
    Public ReadOnly Property CurrentProject As TIAProjectInfo
        Get
            If _currentProject Is Nothing Then
                Return Nothing
            End If

            Return BuildProjectInfo()

        End Get
    End Property

    ' Starts a new TiaPortal instance in the requested mode. Synchronous,
    ' as required for this sprint - no Task.Run/BackgroundWorker. Every
    ' failure (Siemens-specific or otherwise) is caught here and converted
    ' into a TIAConnectionResult; nothing Siemens-related is ever thrown
    ' back to the caller.
    Public Function Initialize(mode As TIAPortalMode) As TIAConnectionResult

        LoggingService.Instance.LogInfo("TIA Openness initialization started.", "TIAProjectService")

        If _tiaPortal IsNot Nothing Then

            ' Calling Initialize() again while already connected must be
            ' safe and must not start a second TiaPortal process.
            LoggingService.Instance.LogInfo(
                "TIA Openness already initialized; reusing the existing instance.", "TIAProjectService")

            Return BuildSuccessResult()

        End If

        Try

            Dim siemensMode As Siemens.Engineering.TiaPortalMode = ToSiemensMode(mode)

            _tiaPortal = New Siemens.Engineering.TiaPortal(siemensMode)

            Dim result As TIAConnectionResult = BuildSuccessResult()

            LoggingService.Instance.LogInfo(
                $"TIA Openness initialization succeeded (Version {result.PortalVersion}).", "TIAProjectService")

            Return result

        Catch ex As Siemens.Engineering.EngineeringException

            _tiaPortal = Nothing

            LoggingService.Instance.LogError($"TIA Openness initialization failed: {ex.Message}", "TIAProjectService")

            Return BuildFailureResult(ex.Message)

        Catch ex As Exception

            _tiaPortal = Nothing

            LoggingService.Instance.LogError($"TIA Openness initialization failed: {ex.Message}", "TIAProjectService")

            Return BuildFailureResult(ex.Message)

        End Try

    End Function

    ' Opens the TIA project at projectPath. Ensures TiaPortal is running
    ' first (auto-initializing with the user-interface mode if Initialize()
    ' was never called - this is what lets "Open TIA Project" work as a
    ' standalone action rather than requiring "Test TIA Connection" to be
    ' clicked first), closes any already-open project, then opens the
    ' requested one. Every failure - missing file, another project already
    ' open and unable to close, EngineeringException, UnauthorizedAccess,
    ' or anything else - is caught and re-thrown as a plain .NET exception
    ' (never a Siemens.Engineering type), so a UI caller can use a plain
    ' `Catch ex As Exception` without ever referencing Siemens.Engineering.
    Public Function OpenProject(projectPath As String) As TIAProjectInfo

        LoggingService.Instance.LogInfo($"Opening TIA project: {projectPath}", "TIAProjectService")

        If Not File.Exists(projectPath) Then

            Dim message As String = $"Project file not found: {projectPath}"
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New FileNotFoundException(message, projectPath)

        End If

        If _tiaPortal Is Nothing Then

            Dim initResult As TIAConnectionResult = Initialize(TIAPortalMode.WithUserInterface)

            If Not initResult.Success Then

                Dim message As String = $"Cannot open project - TIA Openness initialization failed: {initResult.ErrorMessage}"
                LoggingService.Instance.LogError(message, "TIAProjectService")
                Throw New InvalidOperationException(message)

            End If

        End If

        ' Another project already open - close it first, per the sprint.
        If _currentProject IsNot Nothing Then
            CloseProject()
        End If

        Try

            Dim fileInfo As New FileInfo(projectPath)

            _currentProject = _tiaPortal.Projects.Open(fileInfo)

            Dim info As TIAProjectInfo = BuildProjectInfo()

            LoggingService.Instance.LogInfo(
                $"TIA project opened: {info.ProjectName} (Version {info.ProjectVersion}).", "TIAProjectService")

            Return info

        Catch ex As Siemens.Engineering.EngineeringException

            _currentProject = Nothing

            LoggingService.Instance.LogError($"Opening TIA project failed: {ex.Message}", "TIAProjectService")

            Throw New InvalidOperationException($"Failed to open the TIA project: {ex.Message}", ex)

        Catch ex As UnauthorizedAccessException

            _currentProject = Nothing

            LoggingService.Instance.LogError($"Opening TIA project failed (access denied): {ex.Message}", "TIAProjectService")

            Throw New InvalidOperationException($"Access denied while opening the project: {ex.Message}", ex)

        Catch ex As Exception

            _currentProject = Nothing

            LoggingService.Instance.LogError($"Opening TIA project failed: {ex.Message}", "TIAProjectService")

            Throw New InvalidOperationException($"Failed to open the TIA project: {ex.Message}", ex)

        End Try

    End Function

    ' Closes the currently open project, if any. Safe to call any number
    ' of times - a second call sees _currentProject already Nothing and
    ' returns immediately, exactly like Shutdown()'s handling of _tiaPortal.
    Public Sub CloseProject()

        If _currentProject Is Nothing Then
            Return
        End If

        Try

            _currentProject.Close()

            LoggingService.Instance.LogInfo("TIA project closed.", "TIAProjectService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Closing TIA project encountered an error: {ex.Message}", "TIAProjectService")

        Finally

            ' Always cleared, even if Close() itself threw - mirrors how
            ' Shutdown() always clears _tiaPortal in its Finally block.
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

    ' Enumerates the top-level Devices in the currently open project (only
    ' Project.Devices - never a device's own DeviceItems composition, per
    ' this sprint's scope) and converts each into a TIADeviceInfo. Requires
    ' TiaPortal to be initialized and a project to be open; both are
    ' asserted up front rather than silently auto-fixed, since - unlike
    ' OpenProject() auto-initializing TiaPortal - there's no reasonable
    ' project to fall back to opening here.
    Public Function GetDevices() As TIADeviceReport

        LoggingService.Instance.LogInfo("Device enumeration started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate devices - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate devices - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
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

            LoggingService.Instance.LogInfo(
                $"Device enumeration completed ({report.DeviceCount} device(s), {report.PLCCount} PLC(s)).", "TIAProjectService")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"Device enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate devices: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Device enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate devices: {ex.Message}", ex)

        End Try

    End Function

    ' Converts one Siemens Device into a TIADeviceInfo. Every field is
    ' fetched independently (via the small Try* helpers below) so a single
    ' unavailable attribute leaves just that one property empty instead of
    ' discarding the whole device.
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

    ' HardwareObject.GetAttribute(name) throws if the requested attribute
    ' does not apply to this particular device - caught here and turned
    ' into an empty string so one missing/unsupported attribute never
    ' fails the whole enumeration, per the sprint's resilience requirement.
    Private Function TryGetAttributeString(device As Siemens.Engineering.HW.Device, attributeName As String) As String

        Try

            Dim value As Object = device.GetAttribute(attributeName)

            Return If(value Is Nothing, String.Empty, value.ToString())

        Catch

            Return String.Empty

        End Try

    End Function

    ' Heuristic PLC detection, kept entirely inside TIAProjectService and
    ' deliberately based only on Device-level information (TypeName/Order
    ' Number) - browsing DeviceItems, the precise way Openness normally
    ' identifies a PLC's CPU module (via GetService(Of SoftwareContainer)),
    ' is out of scope for this sprint. Virtually every Siemens CPU's
    ' descriptive type name or order number contains "CPU" (e.g.
    ' "CPU 1516-3 PN/DP"), so that substring is used as the signal; devices
    ' with neither (HMIs, drives, switches, PCs, ...) are classified False.
    Private Function ClassifyIsPlc(typeName As String, orderNumber As String) As Boolean

        Return ContainsCpu(typeName) OrElse ContainsCpu(orderNumber)

    End Function

    Private Function ContainsCpu(value As String) As Boolean

        Return Not String.IsNullOrEmpty(value) AndAlso
               value.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) >= 0

    End Function

    ' Locates the PLC software in the open project and enumerates every
    ' Program Block it contains. Requires TiaPortal initialized and a
    ' project open (same as GetDevices()); "at least one PLC exists" is
    ' verified by successfully locating PlcSoftware itself - if no device
    ' in the project exposes PLC software, that is exactly the "no PLC"
    ' case, so a separate device-count check is not needed on top of it.
    Public Function GetProgramBlocks() As TIAProgramBlockReport

        LoggingService.Instance.LogInfo("Program block enumeration started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate program blocks - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate program blocks - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate program blocks - no PLC software was found in the open project."
                LoggingService.Instance.LogError(message, "TIAProjectService")
                Throw New InvalidOperationException(message)

            End If

            LoggingService.Instance.LogInfo($"PLC software located: {plcSoftware.Name}.", "TIAProjectService")

            Dim report As New TIAProgramBlockReport()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)
                AddBlockToReport(entry.Key, entry.Value, report)
            Next

            LoggingService.Instance.LogInfo(
                $"Program block enumeration completed ({report.BlockCount} block(s): " &
                $"{report.DataBlockCount} DB, {report.FunctionBlockCount} FB, " &
                $"{report.FunctionCount} FC, {report.OrganizationBlockCount} OB).",
                "TIAProjectService")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"Program block enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate program blocks: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Program block enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate program blocks: {ex.Message}", ex)

        End Try

    End Function

    ' Enumerates only the Data Blocks inside the open project's PLC
    ' software - every other block type (OB/FB/FC, and anything else) is
    ' filtered out. Reuses FindPlcSoftware() and CollectAllBlockEntries()
    ' unchanged from GetProgramBlocks()/Sprint 13.4, so the PLC software
    ' lookup and the block-tree walk exist only once in this class.
    Public Function GetDataBlocks() As TIADataBlockReport

        LoggingService.Instance.LogInfo("Data Block enumeration started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate data blocks - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate data blocks - no PLC software was found in the open project."
                LoggingService.Instance.LogError(message, "TIAProjectService")
                Throw New InvalidOperationException(message)

            End If

            LoggingService.Instance.LogInfo($"PLC software located: {plcSoftware.Name}.", "TIAProjectService")

            Dim report As New TIADataBlockReport()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)

                ' Ignore every block that isn't a Data Block (OB/FB/FC) -
                ' TryCast returns Nothing for those and they're skipped.
                Dim dataBlock As Siemens.Engineering.SW.Blocks.DataBlock = TryCast(entry.Key, Siemens.Engineering.SW.Blocks.DataBlock)

                If dataBlock Is Nothing Then
                    Continue For
                End If

                AddDataBlockToReport(dataBlock, entry.Value, report)

            Next

            LoggingService.Instance.LogInfo(
                $"Data Block enumeration completed ({report.DataBlockCount} DB(s): " &
                $"{report.GlobalDataBlockCount} Global, {report.InstanceDataBlockCount} Instance, " &
                $"{report.SystemDataBlockCount} System).",
                "TIAProjectService")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"Data Block enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Data Block enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate data blocks: {ex.Message}", ex)

        End Try

    End Function

    ' Converts one Data Block and folds it into the report's counters in
    ' the same pass, mirroring AddBlockToReport's shape. A block is
    ' counted as System first (regardless of Global/Instance kind) so the
    ' three counters stay mutually exclusive and always sum to
    ' DataBlockCount; IsInstanceDB on the model itself is independent of
    ' that and always reflects the real Siemens type.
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

    ' Classifies by the block's real .NET type (GlobalDB/InstanceDB/
    ' ArrayDB), the same way ClassifyBlockCategory does for the broader
    ' OB/FB/FC/DB split.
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

    ' Enumerates every member (leaf variable) inside every Data Block in
    ' the open project's PLC software. Reuses FindPlcSoftware() and
    ' CollectAllBlockEntries() unchanged from Sprints 13.4/13.5, and
    ' filters to DataBlock the same way GetDataBlocks() does - the Data
    ' Block discovery/traversal is never duplicated here.
    Public Function GetDataBlockMembers() As TIADataBlockMemberReport

        LoggingService.Instance.LogInfo("DB member enumeration started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate data block members - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate data block members - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot enumerate data block members - no PLC software was found in the open project."
                LoggingService.Instance.LogError(message, "TIAProjectService")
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

            LoggingService.Instance.LogInfo(
                $"DB member enumeration completed ({report.DataBlockCount} Data Block(s), {report.MemberCount} member(s)).",
                "TIAProjectService")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"DB member enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate data block members: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"DB member enumeration failed: {ex.Message}", "TIAProjectService")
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

    ' Recurses through one Data Block's interface members. parentPath
    ' carries the dotted hierarchy built up so far ("Motor", then
    ' "Motor.Status", ...) so every leaf member's MemberName preserves its
    ' full struct path, per the sprint's example (Motor.Status.Run).
    ' Arrays are never expanded and never recursed into, even if the
    ' Siemens API would otherwise expose element/sub-members for them -
    ' each declared array becomes exactly one TIADataBlockMemberInfo.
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

                ' Struct/UDT-typed member - walk its own Members
                ' composition recursively instead of treating it as a
                ' leaf, per "If the Siemens API exposes nested
                ' structures, walk them recursively."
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

    ' Member exposes DataTypeName/Offset/Comment (and everything else)
    ' only through the generic attribute API - there are no typed
    ' properties for them. A member whose attribute doesn't apply (e.g. no
    ' Comment was ever entered) throws here, caught and turned into an
    ' empty string so one missing attribute never fails the whole
    ' enumeration.
    Private Function TryGetMemberAttributeString(member As Siemens.Engineering.SW.Blocks.Interface.Member, attributeName As String) As String

        Try

            Dim value As Object = member.GetAttribute(attributeName)

            Return If(value Is Nothing, String.Empty, value.ToString())

        Catch

            Return String.Empty

        End Try

    End Function

    ' A struct/UDT-typed member exposes its own sub-members through the
    ' generic IEngineeringObject.GetComposition("Members") call rather
    ' than a typed property (Member itself has no public "Members"
    ' getter - only PlcBlockInterface does). A plain scalar member has no
    ' such composition and this throws, which is caught here and treated
    ' as "this member is a leaf."
    Private Function TryGetNestedMembers(member As Siemens.Engineering.SW.Blocks.Interface.Member) As Siemens.Engineering.SW.Blocks.Interface.MemberComposition

        Try

            Dim engineeringObject As Siemens.Engineering.IEngineeringObject = member
            Dim composition As Siemens.Engineering.IEngineeringCompositionOrObject = engineeringObject.GetComposition("Members")

            Return TryCast(composition, Siemens.Engineering.SW.Blocks.Interface.MemberComposition)

        Catch

            Return Nothing

        End Try

    End Function

    ' TIA's textual DataTypeName for an array-typed member always starts
    ' with "Array[" (e.g. "Array[0..9] of Int") - no separate boolean flag
    ' is exposed, so this is derived from the type name already fetched
    ' above rather than a second lookup.
    Private Function IsArrayDataType(dataTypeName As String) As Boolean

        Return Not String.IsNullOrEmpty(dataTypeName) AndAlso
               dataTypeName.IndexOf("Array[", StringComparison.OrdinalIgnoreCase) >= 0

    End Function

    ' Sprint 13.7: converts Data Block members into Tag objects and adds
    ' the valid ones to the given repository. Reuses FindPlcSoftware() and
    ' CollectAllBlockEntries() unchanged from Sprints 13.4-13.6 for
    ' discovery, and TagValidator.Validate(...) unchanged from
    ' TagEditorForm/CsvTagImporter for validation - no lookup or
    ' validation logic is duplicated here. Only members whose Siemens data
    ' type maps onto a flat S7 address (Bool/Byte/Int/DInt/Real) are
    ' importable; anything else (String, Array, Struct/UDT, or a member
    ' whose Offset/Number can't be read) is skipped and recorded in
    ' ImportResult.Errors, exactly like CsvTagImporter treats a malformed
    ' row - one skip never aborts the whole import.
    Public Function ImportDataBlockMembers(repository As TagRepository) As ImportResult

        LoggingService.Instance.LogInfo("TIA Data Block member import started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot import data block members - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot import data block members - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        Try

            Dim plcSoftware As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftware()

            If plcSoftware Is Nothing Then

                Dim message As String = "Cannot import data block members - no PLC software was found in the open project."
                LoggingService.Instance.LogError(message, "TIAProjectService")
                Throw New InvalidOperationException(message)

            End If

            Dim result As New ImportResult()

            For Each entry As KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean) In CollectAllBlockEntries(plcSoftware)

                Dim dataBlock As Siemens.Engineering.SW.Blocks.DataBlock = TryCast(entry.Key, Siemens.Engineering.SW.Blocks.DataBlock)

                If dataBlock Is Nothing Then
                    Continue For
                End If

                Dim dbName As String = TryGetBlockName(dataBlock)
                Dim dbNumber As Integer? = TryGetBlockNumber(dataBlock)
                Dim topLevelMembers As Siemens.Engineering.SW.Blocks.Interface.MemberComposition = TryGetInterfaceMembers(dataBlock)

                If Not dbNumber.HasValue OrElse topLevelMembers Is Nothing Then

                    result.SkippedCount += 1
                    result.Errors.Add($"Data Block '{dbName}': block number or interface unavailable - skipped.")
                    Continue For

                End If

                CollectImportableTags(dbNumber.Value, dbName, topLevelMembers, String.Empty, repository, result)

            Next

            LoggingService.Instance.LogInfo(
                $"TIA Data Block member import completed (Imported: {result.ImportedCount}, Skipped: {result.SkippedCount}).",
                "TIAProjectService")

            Return result

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"TIA Data Block member import failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to import data block members: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"TIA Data Block member import failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to import data block members: {ex.Message}", ex)

        End Try

    End Function

    ' Same tree-walk shape as CollectMembersFromComposition (Sprint 13.6) -
    ' struct members recurse, arrays never expand/recurse - but instead of
    ' building a display model, each leaf becomes a candidate Tag that is
    ' validated and, if valid, added to the repository immediately.
    Private Sub CollectImportableTags(dbNumber As Integer,
                                       dataBlockName As String,
                                       members As Siemens.Engineering.SW.Blocks.Interface.MemberComposition,
                                       parentPath As String,
                                       repository As TagRepository,
                                       result As ImportResult)

        For Each member As Siemens.Engineering.SW.Blocks.Interface.Member In members

            Dim memberName As String = TryGetMemberName(member)
            Dim fullPath As String = If(String.IsNullOrEmpty(parentPath), memberName, $"{parentPath}.{memberName}")

            Dim dataTypeName As String = TryGetMemberAttributeString(member, "DataTypeName")
            Dim isArray As Boolean = IsArrayDataType(dataTypeName)

            Dim nestedMembers As Siemens.Engineering.SW.Blocks.Interface.MemberComposition =
                If(isArray, Nothing, TryGetNestedMembers(member))

            If nestedMembers IsNot Nothing AndAlso nestedMembers.Count > 0 Then

                CollectImportableTags(dbNumber, dataBlockName, nestedMembers, fullPath, repository, result)

            Else

                Dim address As String = Nothing
                Dim mappedDataType As String = Nothing

                If isArray OrElse Not S7AddressBuilder.TryBuildAddress(dbNumber, TryGetMemberAttributeString(member, "Offset"), dataTypeName, address, mappedDataType) Then

                    result.SkippedCount += 1
                    result.Errors.Add($"{dataBlockName}.{fullPath}: data type '{dataTypeName}' has no simple S7 address - skipped.")
                    Continue For

                End If

                Dim tag As New Tag With {
                    .Name = S7AddressBuilder.BuildTagName(dataBlockName, fullPath),
                    .Address = address,
                    .DataType = mappedDataType,
                    .Group = dataBlockName,
                    .Description = TryGetMemberAttributeString(member, "Comment"),
                    .Enabled = True
                }

                ' Same validation call TagEditorForm/CsvTagImporter use -
                ' editingId:=Nothing because every imported member is
                ' always a new tag, never an edit.
                Dim validation As ValidationResult = TagValidator.Validate(tag, repository, editingId:=Nothing)

                If validation.IsValid Then

                    repository.Add(tag)
                    result.ImportedCount += 1

                Else

                    result.SkippedCount += 1
                    result.Errors.Add($"{dataBlockName}.{fullPath}: {validation.ErrorMessage}")

                End If

            End If

        Next

    End Sub

    ' Enumerates every PLC CPU in the open project (Sprint 14.1) - unlike
    ' FindPlcSoftware() below (which stops at the first match, used by
    ' Sprints 13.4-13.9's single-PLC workflows), this visits every
    ' top-level Device and reuses the exact same per-device search
    ' (FindPlcSoftwareInItems) that FindPlcSoftware() itself calls, just
    ' without stopping after the first hit - so multi-PLC projects are
    ' fully supported without any new detection logic. A Device with no
    ' PlcSoftware anywhere in its DeviceItem tree (HMI, drive, PC station,
    ' switch, etc.) is silently skipped - never added to the report.
    Public Function GetPlcs() As TIAPlcReport

        LoggingService.Instance.LogInfo("PLC enumeration started.", "TIAProjectService")

        If _tiaPortal Is Nothing Then

            Dim message As String = "Cannot enumerate PLCs - TIA Openness has not been initialized."
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New InvalidOperationException(message)

        End If

        If _currentProject Is Nothing Then

            Dim message As String = "Cannot enumerate PLCs - no TIA project is currently open."
            LoggingService.Instance.LogError(message, "TIAProjectService")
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

            ' The first discovered PLC becomes the default selected PLC -
            ' Sprint 14.2 replaces this with real user-driven selection.
            If report.Plcs.Count > 0 Then
                report.Plcs(0).IsSelected = True
            End If

            LoggingService.Instance.LogInfo($"PLC enumeration completed ({report.PlcCount} PLC(s) found).", "TIAProjectService")

            Return report

        Catch ex As Siemens.Engineering.EngineeringException

            LoggingService.Instance.LogError($"PLC enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate PLCs: {ex.Message}", ex)

        Catch ex As Exception

            LoggingService.Instance.LogError($"PLC enumeration failed: {ex.Message}", "TIAProjectService")
            Throw New InvalidOperationException($"Failed to enumerate PLCs: {ex.Message}", ex)

        End Try

    End Function

    ' Name/DeviceName come from the two different real objects a PLC CPU
    ' is represented by - PlcSoftware.Name (the software/program name) and
    ' Device.Name (the physical station name); they're often equal in a
    ' default project but are two distinct Siemens properties. CpuType
    ' reuses the exact TypeName-with-TypeIdentifier-fallback pattern
    ' BuildDeviceInfo (Sprint 13.3) already established, and OrderNumber/
    ' FirmwareVersion reuse the same TryGetAttributeString helper.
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

    ' Locates PLC software via the official SoftwareContainer service
    ' rather than any hardcoded DeviceItem index/position - walks every
    ' top-level Device's DeviceItem tree recursively until one item's
    ' SoftwareContainer.Software is a PlcSoftware.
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

            ' Recurse into nested DeviceItems (e.g. submodules) rather
            ' than assuming the software-carrying item is a direct child.
            Dim nested As Siemens.Engineering.SW.PlcSoftware = FindPlcSoftwareInItems(item.DeviceItems)

            If nested IsNot Nothing Then
                Return nested
            End If

        Next

        Return Nothing

    End Function

    ' Walks the whole block tree under a PlcSoftware exactly once - the
    ' regular "Program blocks" tree plus the separate "System blocks"
    ' tree - and returns every block paired with whether it came from the
    ' system tree. Both GetProgramBlocks() (Sprint 13.4) and
    ' GetDataBlocks() (Sprint 13.5) consume this same list instead of each
    ' re-walking PlcSoftware.BlockGroup/.SystemBlockGroups themselves, so
    ' the tree-walking logic and the PLC software lookup it depends on
    ' exist in exactly one place.
    Private Function CollectAllBlockEntries(plcSoftware As Siemens.Engineering.SW.PlcSoftware) As List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean))

        Dim entries As New List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean))

        CollectBlockEntriesFromGroup(plcSoftware.BlockGroup, isSystemBlock:=False, entries)
        CollectBlockEntriesFromSystemGroups(plcSoftware.BlockGroup.SystemBlockGroups, entries)

        Return entries

    End Function

    ' Recurses through a regular block group's own Blocks and nested user
    ' Groups - covers the whole "Program blocks" tree the user sees in TIA
    ' Portal, without assuming any fixed folder depth.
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

    ' Same idea as CollectBlockEntriesFromGroup, but for the separate
    ' "System blocks" composition type - every block found this way is
    ' paired with isSystemBlock = True.
    Private Sub CollectBlockEntriesFromSystemGroups(systemGroups As Siemens.Engineering.SW.Blocks.PlcSystemBlockGroupComposition,
                                                     entries As List(Of KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)))

        For Each systemGroup As Siemens.Engineering.SW.Blocks.PlcSystemBlockGroup In systemGroups

            For Each block As Siemens.Engineering.SW.Blocks.PlcBlock In systemGroup.Blocks
                entries.Add(New KeyValuePair(Of Siemens.Engineering.SW.Blocks.PlcBlock, Boolean)(block, True))
            Next

            CollectBlockEntriesFromSystemGroups(systemGroup.Groups, entries)

        Next

    End Sub

    ' Converts one block and folds it into the report's counters in the
    ' same pass - the single place a PlcBlock becomes a TIAProgramBlockInfo
    ' and the single place block-type counters are incremented, so
    ' GetProgramBlocks()'s two collection helpers above never duplicate
    ' this logic.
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

    ' Classifies by the block's real .NET type (OB/FB/FC all inherit
    ' CodeBlock; GlobalDB/InstanceDB/ArrayDB all inherit DataBlock) rather
    ' than parsing a name or attribute string.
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

    ' Disposes the owned TiaPortal instance and releases it. Any open
    ' project is closed first (via the same CloseProject() used by the
    ' UI), so Shutdown() alone is always enough to leave no open project
    ' and no TiaPortal process behind. Safe to call any number of times,
    ' and safe even if Initialize()/OpenProject() were never called or
    ' never succeeded - nothing here assumes _tiaPortal or _currentProject
    ' is set.
    Public Sub Shutdown()

        If _currentProject IsNot Nothing Then
            CloseProject()
        End If

        If _tiaPortal Is Nothing Then
            Return
        End If

        Try

            _tiaPortal.Dispose()

            LoggingService.Instance.LogInfo("TIA Openness shutdown completed.", "TIAProjectService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"TIA Openness shutdown encountered an error: {ex.Message}", "TIAProjectService")

        Finally

            ' Always cleared, even if Dispose() itself threw - a half-
            ' disposed TiaPortal must never be treated as still connected,
            ' and this is also what makes a second Shutdown() call a
            ' harmless no-op.
            _tiaPortal = Nothing

        End Try

    End Sub

    ' The Openness assembly version this service was built against (e.g.
    ' "18.0.0.0" for the TIA Portal V18 PublicAPI). Available even without
    ' an active TiaPortal instance, since it only reflects over the
    ' referenced assembly rather than asking a live object for its version.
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

    ' Siemens versions the Openness assembly to match the TIA Portal
    ' release it ships with (18.0.0.0 for V18, 17.0.0.0 for V17, ...), so
    ' the assembly's own major version number is translated here into the
    ' "V18"-style text the sprint's example MessageBox expects - the UI
    ' never has to parse a Version object itself.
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
