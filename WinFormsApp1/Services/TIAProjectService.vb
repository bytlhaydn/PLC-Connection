Imports System.Diagnostics
Imports System.IO
Imports System.IO.Pipes
Imports System.Linq
Imports System.Text.Json

' TIA Openness Out-of-Process Host Task: TIAProjectService is now an IPC
' client - every method it exposes has the exact same name, parameters, and
' return type it always had (SettingsControl, TagManagerControl, and
' WatchModeService needed no changes beyond the constructor injection this
' task's own DI wiring requires), but the actual Siemens Openness
' foundation/project-open-close/device-enumeration/program-block-and-Data-
' Block-and-DB-member-enumeration/Data-Block-member-import logic that used
' to live directly in this class now lives, unchanged, in TiaOpennessHost's
' TiaEngine - moved there, not duplicated. This class's own job shrank to
' exactly three things: (1) lazily launch/keep alive the TiaOpennessHost.exe
' child process, (2) send one Named Pipe / JSON request per call and
' translate the response back into the same plain-.NET-exception contract
' this class always had ("every failure surfaces as a plain .NET exception,
' never a Siemens type" - true again, just because Siemens exceptions can
' no longer even reach this process), and (3) for ImportDataBlockMembers
' only, apply TagValidator/TagRepository.Add to the plain candidate list
' TiaOpennessHost returns - the one piece of logic that could never move to
' the host, since TagRepository (SQLite-backed) only exists in this
' process. See the TIA Openness .NET Runtime Compatibility Investigation
' for why this process itself can never reference Siemens.Engineering.dll
' directly (proven: MissingMethodException under .NET 10, works correctly
' under .NET Framework 4.8).
Public Class TIAProjectService
    Implements IDisposable

    Private ReadOnly _lock As New Object()
    Private _hostProcess As Process
    Private _disposed As Boolean = False

    ' Client-side shadow of TiaOpennessHost's own state - updated whenever
    ' Initialize/OpenProject/CloseProject/Shutdown succeed, so these three
    ' properties stay instant, synchronous, and never-throwing (matching
    ' their original behavior) instead of each needing its own IPC round
    ' trip. WatchModeService.IsForceSupported() in particular calls
    ' HasOpenProject on effectively every Force-support check, so keeping
    ' this cheap matters.
    Private _isConnected As Boolean = False
    Private _hasOpenProject As Boolean = False
    Private _currentProjectInfo As TIAProjectInfo

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _isConnected
        End Get
    End Property

    Public ReadOnly Property HasOpenProject As Boolean
        Get
            Return _hasOpenProject
        End Get
    End Property

    Public ReadOnly Property CurrentProject As TIAProjectInfo
        Get
            Return _currentProjectInfo
        End Get
    End Property

    Public Function Initialize(mode As TIAPortalMode) As TIAConnectionResult

        LoggingService.Instance.LogInfo("TIA Openness initialization requested.", "TIAProjectService")

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {
            .Operation = TiaIpcOperations.Initialize,
            .Mode = mode.ToString()
        })

        If Not response.Success Then

            _isConnected = False
            LoggingService.Instance.LogError($"TIA Openness initialization failed: {response.ErrorMessage}", "TIAProjectService")

            Return New TIAConnectionResult With {.Success = False, .ErrorMessage = response.ErrorMessage}

        End If

        Dim result As TIAConnectionResult = JsonSerializer.Deserialize(Of TIAConnectionResult)(response.ResultJson)

        _isConnected = result.Success

        LoggingService.Instance.LogInfo(
            $"TIA Openness initialization {(If(result.Success, "succeeded", "failed"))}.", "TIAProjectService")

        Return result

    End Function

    Public Function OpenProject(projectPath As String) As TIAProjectInfo

        LoggingService.Instance.LogInfo($"Opening TIA project: {projectPath}", "TIAProjectService")

        ' Checked here (same as TiaEngine.OpenProject also checks, since
        ' the file must exist on this same machine either way) so a missing
        ' file fails fast, with the same exception type the original,
        ' in-process TIAProjectService always threw for it, without an
        ' unnecessary round trip to the host.
        If Not File.Exists(projectPath) Then

            Dim message As String = $"Project file not found: {projectPath}"
            LoggingService.Instance.LogError(message, "TIAProjectService")
            Throw New FileNotFoundException(message, projectPath)

        End If

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {
            .Operation = TiaIpcOperations.OpenProject,
            .ProjectPath = projectPath
        })

        If Not response.Success Then

            _hasOpenProject = False
            _currentProjectInfo = Nothing

            LoggingService.Instance.LogError($"Opening TIA project failed: {response.ErrorMessage}", "TIAProjectService")
            Throw New InvalidOperationException(response.ErrorMessage)

        End If

        Dim info As TIAProjectInfo = JsonSerializer.Deserialize(Of TIAProjectInfo)(response.ResultJson)

        _hasOpenProject = True
        _currentProjectInfo = info

        LoggingService.Instance.LogInfo(
            $"TIA project opened: {info.ProjectName} (Version {info.ProjectVersion}).", "TIAProjectService")

        Return info

    End Function

    Public Sub CloseProject()

        If Not _hasOpenProject Then
            Return
        End If

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {.Operation = TiaIpcOperations.CloseProject})

        _hasOpenProject = False
        _currentProjectInfo = Nothing

        If response.Success Then
            LoggingService.Instance.LogInfo("TIA project closed.", "TIAProjectService")
        Else
            LoggingService.Instance.LogError($"Closing TIA project encountered an error: {response.ErrorMessage}", "TIAProjectService")
        End If

    End Sub

    Public Function GetDevices() As TIADeviceReport

        Return CallAndDeserialize(Of TIADeviceReport)(TiaIpcOperations.GetDevices, "Device enumeration", "TIAProjectService")

    End Function

    Public Function GetProgramBlocks() As TIAProgramBlockReport

        Return CallAndDeserialize(Of TIAProgramBlockReport)(TiaIpcOperations.GetProgramBlocks, "Program block enumeration", "TIAProjectService")

    End Function

    Public Function GetDataBlocks() As TIADataBlockReport

        Return CallAndDeserialize(Of TIADataBlockReport)(TiaIpcOperations.GetDataBlocks, "Data Block enumeration", "TIAProjectService")

    End Function

    Public Function GetDataBlockMembers() As TIADataBlockMemberReport

        Return CallAndDeserialize(Of TIADataBlockMemberReport)(TiaIpcOperations.GetDataBlockMembers, "DB member enumeration", "TIAProjectService")

    End Function

    ' Single-Data-Block Import Workflow: lists every real Data Block's
    ' name (same GlobalDB/InstanceDB/ArrayDB allow-list
    ' ImportDataBlockMembers itself uses) so the caller can show a picker
    ' before importing.
    Public Function GetDataBlockNames() As List(Of String)

        Dim report As TIADataBlockListReport =
            CallAndDeserialize(Of TIADataBlockListReport)(TiaIpcOperations.GetDataBlockNames, "Data Block name enumeration", "TIAProjectService")

        Return report.DataBlockNames

    End Function

    ' The one method that still does real work in this process:
    ' TiaOpennessHost returns the plain candidate list (see
    ' TiaEngine.ImportDataBlockMembers's own remarks for why it can only
    ' get this far), and this method applies exactly the same
    ' TagValidator.Validate sequence the original, in-process
    ' CollectImportableTags used to apply inline, on the exact same
    ' repository every other Tag-adding path in this application
    ' (TagEditorForm, CsvTagImporter) already uses the same way.
    '
    ' Single-Data-Block Import Workflow: dbName (one of GetDataBlockNames's
    ' results, chosen via a picker dialog) scopes the import to exactly
    ' that one Data Block - TiaOpennessHost no longer loops every Data
    ' Block in the project.
    '
    ' Sprint 5.1 - Automatic PLC Assignment for Imported Tags: plcId/
    ' plcName identify the PLC every imported tag must automatically
    ' belong to - the caller (TagManagerControl/SettingsControl) resolves
    ' these via the same AssignPLCForm picker manual assignment already
    ' uses, exactly like TagRepository.AssignToPLC's own plcId/plcName
    ' parameters (this method never takes a PLCConfigurationRepository
    ' dependency either). Every candidate is classified against the
    ' repository's existing tags (matched by Group+Name, TagValidator's
    ' own duplicate key) into exactly one of: brand-new (assigned to the
    ' selected PLC), already correctly assigned (left untouched), assigned
    ' to a different PLC (never reassigned, reported), or existing-but-
    ' unassigned (assigned now). The whole batch commits through
    ' TagRepository.CommitImportBatch in ONE transaction - see that
    ' method's own remarks for why a failure there leaves nothing changed.
    Public Function ImportDataBlockMembers(repository As TagRepository, dbName As String, plcId As Guid, plcName As String) As ImportResult

        LoggingService.Instance.LogInfo($"TIA Data Block member import requested for '{dbName}' (target PLC '{plcName}').", "TIAProjectService")

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {.Operation = TiaIpcOperations.ImportDataBlockMembers, .DataBlockName = dbName})

        If Not response.Success Then

            LoggingService.Instance.LogError($"TIA Data Block member import failed: {response.ErrorMessage}", "TIAProjectService")
            Throw New InvalidOperationException(response.ErrorMessage)

        End If

        Dim candidateReport As TIAImportCandidateReport = JsonSerializer.Deserialize(Of TIAImportCandidateReport)(response.ResultJson)

        Dim result As New ImportResult With {.AssignedPlcName = plcName}

        For Each skipMessage As String In candidateReport.SkippedEntries
            result.SkippedCount += 1
            result.Errors.Add(skipMessage)
        Next

        ' Sprint 4.4 - Repository Integration & Automatic Address
        ' Generation: build every candidate's Tag first, in declaration
        ' order, Address left blank - this is the "Tag Tree Builder" input
        ' (see TagAddressGenerationService's remarks for why a flat
        ' sequence, in this order, is sufficient). PLC assignment happens
        ' later, per-candidate, once each one's existing/new status is known.
        Dim tags As New List(Of Tag)
        For Each candidate As TIAImportCandidateInfo In candidateReport.Candidates

            tags.Add(New Tag With {
                .Name = candidate.TagName,
                .Address = String.Empty,
                .DataType = candidate.DataType,
                .Group = candidate.Group,
                .Description = candidate.Description,
                .Enabled = True,
                .PLCId = Nothing,
                .PLCName = Nothing
            })

        Next

        ' Sprint 4.4A: FlatTagLayoutInput is the one place that knows this
        ' project's TIA import currently produces a flat, already-ordered
        ' Tag sequence rather than a hierarchy - TagAddressGenerationService
        ' itself only depends on the IMemoryLayoutInput abstraction.
        ' MemoryLayoutCalculator.Calculate is invoked exactly once for this
        ' whole Data Block (inside GenerateAddresses), never once per tag.
        Dim addressGenerator As New TagAddressGenerationService()
        Dim addressResults As IReadOnlyList(Of TagAddressGenerationResult) = addressGenerator.GenerateAddresses(New FlatTagLayoutInput(tags), candidateReport.DBNumber)

        ' Sprint 5.1: TagImportAssignmentPlanner does all the classification
        ' (new / already-assigned / wrong-PLC / duplicate-within-batch) -
        ' it never touches the repository itself, so nothing is added or
        ' updated until the single CommitImportBatch call below.
        Dim plan As TagImportAssignmentPlan = TagImportAssignmentPlanner.Plan(addressResults, repository, plcId, plcName)

        result.ImportedCount += plan.ImportedCount
        result.AddressesGeneratedCount += plan.AddressesGeneratedCount
        result.AssignedCount += plan.AssignedCount
        result.AlreadyAssignedToSelectedPlcCount += plan.AlreadyAssignedToSelectedPlcCount
        result.WrongPlcCount += plan.WrongPlcCount
        result.SkippedCount += plan.SkippedCount
        result.Errors.AddRange(plan.Errors)

        ' ---- Sprint 5.1: the whole batch commits in exactly one transaction ----
        Dim committed As Boolean = True

        If plan.NewTags.Count > 0 OrElse plan.UpdatedExisting.Count > 0 Then
            committed = repository.CommitImportBatch(plan.NewTags, plan.UpdatedExisting)
        End If

        If Not committed Then

            LoggingService.Instance.LogError("TIA Data Block member import failed to commit - the whole batch was rolled back, no tags were added, updated, or assigned.", "TIAProjectService")

            Return New ImportResult With {
                .Committed = False,
                .AssignedPlcName = plcName,
                .Errors = New List(Of String) From {"Import failed to commit - the database transaction was rolled back. No tags were added, updated, or assigned."}
            }

        End If

        ' ---- Sprint 5.1: independent post-commit verification, re-reading
        ' the repository itself rather than trusting the loop's own
        ' bookkeeping - confirms every candidate's (Group, Name) key now
        ' resolves to exactly one Tag, correctly assigned. ----
        Dim distinctKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim verifiedUnassigned As Integer = 0
        Dim verifiedDuplicates As Integer = 0

        For Each tag As Tag In tags

            Dim key As String = $"{tag.Group}::{tag.Name}"
            If Not distinctKeys.Add(key) Then Continue For

            Dim matches As List(Of Tag) = repository.GetAll().
                Where(Function(t) String.Equals(t.Name, tag.Name, StringComparison.OrdinalIgnoreCase) AndAlso
                                  String.Equals(t.Group, tag.Group, StringComparison.OrdinalIgnoreCase)).
                ToList()

            If matches.Count > 1 Then verifiedDuplicates += 1

            Dim match As Tag = matches.FirstOrDefault()
            If match IsNot Nothing AndAlso Not match.PLCId.HasValue Then verifiedUnassigned += 1

        Next

        result.UnassignedCount = verifiedUnassigned
        result.DuplicateAssignmentCount = verifiedDuplicates

        LoggingService.Instance.LogInfo(
            $"TIA Data Block member import completed (Imported: {result.ImportedCount}, Assigned: {result.AssignedCount}, Unassigned: {result.UnassignedCount}, WrongPlc: {result.WrongPlcCount}, Duplicates: {result.DuplicateAssignmentCount}).",
            "TIAProjectService")

        Return result

    End Function

    Public Function GetPlcs() As TIAPlcReport

        Return CallAndDeserialize(Of TIAPlcReport)(TiaIpcOperations.GetPlcs, "PLC enumeration", "TIAProjectService")

    End Function

    Public Function GetInstalledVersion() As String

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {.Operation = TiaIpcOperations.GetInstalledVersion})

        If Not response.Success Then
            Return Nothing
        End If

        Return JsonSerializer.Deserialize(Of String)(response.ResultJson)

    End Function

    ' Shared by every read-only enumeration method above - each one only
    ' differs by which operation it sends and which type it deserializes
    ' the response into, so that's the only thing each one still spells
    ' out itself.
    Private Function CallAndDeserialize(Of T)(operation As String, logLabel As String, logSource As String) As T

        LoggingService.Instance.LogInfo($"{logLabel} requested.", logSource)

        Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {.Operation = operation})

        If Not response.Success Then

            LoggingService.Instance.LogError($"{logLabel} failed: {response.ErrorMessage}", logSource)
            Throw New InvalidOperationException(response.ErrorMessage)

        End If

        Return JsonSerializer.Deserialize(Of T)(response.ResultJson)

    End Function

    ' Disposes the owned TiaOpennessHost process, telling it to shut down
    ' its own TiaPortal/Project first. Safe to call any number of times,
    ' and safe even if Initialize()/OpenProject() were never called or
    ' never succeeded (the host process is simply never started).
    Public Sub Shutdown()

        SyncLock _lock

            If _hostProcess Is Nothing OrElse _hostProcess.HasExited Then

                _hostProcess = Nothing
                _isConnected = False
                _hasOpenProject = False
                _currentProjectInfo = Nothing
                Return

            End If

            Try

                SendRequest(New TiaIpcRequest With {.Operation = TiaIpcOperations.Shutdown}, launchIfNeeded:=False)

                If Not _hostProcess.WaitForExit(5000) Then
                    _hostProcess.Kill()
                End If

                LoggingService.Instance.LogInfo("TIA Openness shutdown completed.", "TIAProjectService")

            Catch ex As Exception

                LoggingService.Instance.LogError($"TIA Openness shutdown encountered an error: {ex.Message}", "TIAProjectService")

                Try
                    If Not _hostProcess.HasExited Then
                        _hostProcess.Kill()
                    End If
                Catch
                End Try

            Finally

                _hostProcess = Nothing
                _isConnected = False
                _hasOpenProject = False
                _currentProjectInfo = Nothing

            End Try

        End SyncLock

    End Sub

    ' -----------------------------------------------------------------
    ' TiaOpennessHost process lifecycle + Named Pipe transport
    ' -----------------------------------------------------------------

    Private Function GetHostExecutablePath() As String

        Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TiaOpennessHost", "TiaOpennessHost.exe")

    End Function

    ' Starts TiaOpennessHost.exe if it isn't already running, then waits
    ' for its Named Pipe to actually accept a connection (a fresh process
    ' needs a moment before NamedPipeServerStream.WaitForConnection() is
    ' listening) - polls with a short Ping round trip rather than a fixed
    ' Sleep, so this returns as soon as the host is genuinely ready instead
    ' of a guessed delay.
    Private Sub EnsureHostRunning()

        SyncLock _lock

            If _hostProcess IsNot Nothing AndAlso Not _hostProcess.HasExited Then
                Return
            End If

            Dim exePath As String = GetHostExecutablePath()

            If Not File.Exists(exePath) Then

                Dim message As String = $"TiaOpennessHost.exe not found at '{exePath}'."
                LoggingService.Instance.LogError(message, "TIAProjectService")
                Throw New InvalidOperationException(message)

            End If

            LoggingService.Instance.LogInfo("Starting TiaOpennessHost.exe.", "TIAProjectService")

            _hostProcess = Process.Start(New ProcessStartInfo(exePath) With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .WorkingDirectory = Path.GetDirectoryName(exePath)
            })

        End SyncLock

        Dim deadline As DateTime = DateTime.Now.AddSeconds(15)

        While DateTime.Now < deadline

            If TryPing() Then
                Return
            End If

            Threading.Thread.Sleep(200)

        End While

        Throw New InvalidOperationException("TiaOpennessHost.exe did not become ready in time.")

    End Sub

    Private Function TryPing() As Boolean

        Try

            Dim response As TiaIpcResponse = SendRequest(New TiaIpcRequest With {.Operation = TiaIpcOperations.Ping}, launchIfNeeded:=False, connectTimeoutMs:=500)
            Return response.Success

        Catch
            Return False
        End Try

    End Function

    ' One Named Pipe connection per request/response pair - simple and
    ' robust, and matches how this application only ever makes one TIA
    ' call at a time from its single UI thread.
    Private Function SendRequest(request As TiaIpcRequest, Optional launchIfNeeded As Boolean = True, Optional connectTimeoutMs As Integer = 10000) As TiaIpcResponse

        If launchIfNeeded Then
            EnsureHostRunning()
        End If

        Using pipeClient As New NamedPipeClientStream(".", TiaIpcOperations.PipeName, PipeDirection.InOut)

            pipeClient.Connect(connectTimeoutMs)

            Dim requestJson As String = JsonSerializer.Serialize(request)
            PipeMessageFraming.WriteMessage(pipeClient, requestJson)

            Dim responseJson As String = PipeMessageFraming.ReadMessage(pipeClient)

            Return JsonSerializer.Deserialize(Of TiaIpcResponse)(responseJson)

        End Using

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
