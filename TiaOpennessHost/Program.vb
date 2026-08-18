Imports System.IO.Pipes
Imports System.Text.Json

' TIA Openness Out-of-Process Host Task: the Named Pipe / JSON server loop.
' Accepts one client connection at a time (this application only ever has
' one UI thread making TIA calls, never concurrently), reads exactly one
' TiaIpcRequest, dispatches it to the single, process-lifetime TiaEngine
' instance (so Initialize/OpenProject state persists across separate pipe
' connections exactly like TIAProjectService's own fields used to persist
' across separate method calls), writes back exactly one TiaIpcResponse,
' then loops to accept the next connection - until a Shutdown request asks
' it to exit.
Module Program

    Private ReadOnly _engine As New TiaEngine()

    Sub Main(args As String())

        Logger.LogInfo("TiaOpennessHost starting.", "Program")

        Dim running As Boolean = True

        Try

            While running

                Using pipeServer As New NamedPipeServerStream(
                    TiaIpcOperations.PipeName,
                    PipeDirection.InOut,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.None)

                    pipeServer.WaitForConnection()

                    Try

                        Dim requestJson As String = PipeMessageFraming.ReadMessage(pipeServer)
                        Dim request As TiaIpcRequest = JsonSerializer.Deserialize(Of TiaIpcRequest)(requestJson)

                        Dim response As TiaIpcResponse = Dispatch(request)

                        If String.Equals(request.Operation, TiaIpcOperations.Shutdown, StringComparison.Ordinal) Then
                            running = False
                        End If

                        Dim responseJson As String = JsonSerializer.Serialize(response)
                        PipeMessageFraming.WriteMessage(pipeServer, responseJson)

                        pipeServer.WaitForPipeDrain()

                    Catch ex As Exception

                        Logger.LogError($"Pipe connection handling failed: {ex.Message}", "Program")

                    End Try

                End Using

            End While

        Catch ex As Exception

            Logger.LogError($"Fatal host error: {ex.Message}", "Program")

        Finally

            _engine.Shutdown()
            Logger.LogInfo("TiaOpennessHost exiting.", "Program")

        End Try

    End Sub

    ' Every operation this process supports - one Case per public TiaEngine
    ' method, all 11 operations Initialize/OpenProject/CloseProject/
    ' GetDevices/GetProgramBlocks/GetDataBlocks/GetDataBlockMembers/
    ' GetDataBlockNames/ImportDataBlockMembers/GetPLCs/Shutdown, plus the
    ' Ping the client uses to detect that a freshly-launched host is ready
    ' to accept requests.
    ' Never lets a Siemens exception (or any exception) escape to the pipe
    ' loop above - always converted into a TiaIpcResponse with
    ' Success = False, mirroring the plain-.NET-exception contract
    ' TIAProjectService's own methods already had before this task moved
    ' their bodies into TiaEngine.
    Private Function Dispatch(request As TiaIpcRequest) As TiaIpcResponse

        Try

            Select Case request.Operation

                Case TiaIpcOperations.Ping

                    Return OkResponse(JsonSerializer.Serialize(True))

                Case TiaIpcOperations.Initialize

                    Dim mode As TIAPortalMode = CType([Enum].Parse(GetType(TIAPortalMode), request.Mode), TIAPortalMode)
                    Return OkResponse(JsonSerializer.Serialize(_engine.Initialize(mode)))

                Case TiaIpcOperations.OpenProject

                    Return OkResponse(JsonSerializer.Serialize(_engine.OpenProject(request.ProjectPath)))

                Case TiaIpcOperations.CloseProject

                    _engine.CloseProject()
                    Return OkResponse(Nothing)

                Case TiaIpcOperations.GetDevices

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetDevices()))

                Case TiaIpcOperations.GetProgramBlocks

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetProgramBlocks()))

                Case TiaIpcOperations.GetDataBlocks

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetDataBlocks()))

                Case TiaIpcOperations.GetDataBlockMembers

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetDataBlockMembers()))

                Case TiaIpcOperations.GetDataBlockNames

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetDataBlockNames()))

                Case TiaIpcOperations.ImportDataBlockMembers

                    Return OkResponse(JsonSerializer.Serialize(_engine.ImportDataBlockMembers(request.DataBlockName)))

                Case TiaIpcOperations.GetPlcs

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetPlcs()))

                Case TiaIpcOperations.GetInstalledVersion

                    Return OkResponse(JsonSerializer.Serialize(_engine.GetInstalledVersion()))

                Case TiaIpcOperations.Shutdown

                    _engine.Shutdown()
                    Return OkResponse(Nothing)

                Case Else

                    Return New TiaIpcResponse With {
                        .Success = False,
                        .ErrorMessage = $"Unknown TIA Openness Host operation '{request.Operation}'."
                    }

            End Select

        Catch ex As Exception

            Logger.LogError($"Operation '{request.Operation}' failed: {ex.Message}", "Program")

            Return New TiaIpcResponse With {
                .Success = False,
                .ErrorMessage = ex.Message
            }

        End Try

    End Function

    Private Function OkResponse(resultJson As String) As TiaIpcResponse

        Return New TiaIpcResponse With {
            .Success = True,
            .ResultJson = resultJson
        }

    End Function

End Module
