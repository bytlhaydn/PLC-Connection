Imports System.IO
Imports System.Text.Json

' Single source of truth for stored Siemens PLC configurations - the same
' architecture TagRepository already established: a private in-memory
' List(Of PLCConfiguration), with every caller going through
' GetAll/GetById/GetByName/Count/Add instead of touching the collection
' directly. Only stores data - never opens a connection, never creates a
' PLCService. Add-only this sprint; Update/Delete are expected to be
' added the same way TagRepository grew them (Sprint 14.3 Edit PLC,
' Sprint 14.4 Delete PLC) without needing to change GetAll/GetById/
' GetByName/Count.
'
' Sprint 14.10: persists the same List(Of PLCConfiguration) to
' plc_configurations.json under the application's Data folder - the only
' place JSON (de)serialization for PLC configurations happens, per "keep
' serialization logic inside PLCConfigurationRepository." IsConnected is
' marked <JsonIgnore> on the model itself (runtime state, never
' persisted); every other property already matches what this sprint asks
' to be stored, so PLCConfiguration is reused as-is with no separate
' storage DTO.
Public Class PLCConfigurationRepository

    Private ReadOnly _configurations As New List(Of PLCConfiguration)

    Private Shared ReadOnly DataFolder As String =
        Path.Combine(Application.StartupPath, "Data")

    Private Shared ReadOnly FilePath As String =
        Path.Combine(DataFolder, "plc_configurations.json")

    Private Shared ReadOnly BackupFilePath As String =
        Path.Combine(DataFolder, "plc_configurations.backup.json")

    ' Loads once, automatically, the moment the repository is constructed -
    ' mirrors TagRepository's own constructor calling SeedInitialData() -
    ' so simply constructing PLCConfigurationRepository already restores
    ' whatever was saved last session; no separate startup call is needed
    ' anywhere else.
    Public Sub New()

        Load()

    End Sub

    Public Function GetAll() As IReadOnlyList(Of PLCConfiguration)

        Return _configurations.AsReadOnly()

    End Function

    Public Function GetById(id As Guid) As PLCConfiguration

        For Each config As PLCConfiguration In _configurations

            If config.Id = id Then
                Return config
            End If

        Next

        Return Nothing

    End Function

    Public Function GetByName(name As String) As PLCConfiguration

        For Each config As PLCConfiguration In _configurations

            If String.Equals(config.Name, name, StringComparison.OrdinalIgnoreCase) Then
                Return config
            End If

        Next

        Return Nothing

    End Function

    Public Function Count() As Integer

        Return _configurations.Count

    End Function

    ' Appends the new configuration - no validation here (that's
    ' PLCConfigurationValidator's job, called before this from
    ' PLCEditorForm), no duplicate checking. Sprint 14.10: now saves to
    ' disk automatically, so no separate "Save" button is ever needed.
    Public Sub Add(configuration As PLCConfiguration)

        _configurations.Add(configuration)
        Save()

    End Sub

    ' Sprint 14.3: finds the existing configuration by Id (reusing GetById
    ' rather than duplicating the lookup) and copies every editable field
    ' onto it in place - the existing PLCConfiguration object, and
    ' therefore its Id, is never replaced or regenerated. No validation,
    ' no duplicate checking, same as Add - PLCConfigurationValidator has
    ' already run by the time this is called.
    Public Sub Update(configuration As PLCConfiguration)

        Dim existing As PLCConfiguration = GetById(configuration.Id)

        If existing Is Nothing Then
            Return
        End If

        existing.Name = configuration.Name
        existing.IPAddress = configuration.IPAddress
        existing.Rack = configuration.Rack
        existing.Slot = configuration.Slot
        existing.CpuType = configuration.CpuType
        existing.Description = configuration.Description
        existing.Enabled = configuration.Enabled

        Save()

    End Sub

    ' Sprint 14.4: finds the configuration by Id (reusing GetById rather
    ' than duplicating the lookup) and removes only that one entry. A
    ' missing Id is a silent no-op - never throws - so a caller can always
    ' call Delete() without needing its own existence check first.
    Public Sub Delete(id As Guid)

        Dim existing As PLCConfiguration = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        _configurations.Remove(existing)

        Save()

    End Sub

    ' Loads plc_configurations.json into the in-memory list. Any failure
    ' (missing file, invalid/corrupted JSON, access denied) leaves the
    ' repository empty rather than throwing - "recovery is impossible"
    ' always means "start empty," never a crash.
    Public Sub Load()

        Try

            If Not File.Exists(FilePath) Then

                LoggingService.Instance.LogInfo(
                    "No PLC configuration file found - starting with an empty repository.", "PLCConfigurationRepository")

                Return

            End If

            Dim json As String = File.ReadAllText(FilePath)

            Dim loaded As List(Of PLCConfiguration) = JsonSerializer.Deserialize(Of List(Of PLCConfiguration))(json)

            _configurations.Clear()

            If loaded IsNot Nothing Then
                _configurations.AddRange(loaded)
            End If

            LoggingService.Instance.LogInfo(
                $"Configuration loaded: {_configurations.Count} PLC(s).", "PLCConfigurationRepository")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Configuration load failed: {ex.Message}", "PLCConfigurationRepository")

            _configurations.Clear()

        End Try

    End Sub

    ' Writes the current in-memory list to plc_configurations.json. Called
    ' automatically after Add/Update/Delete/Clear - never requires a
    ' manual Save button. Backs up whatever file is already on disk before
    ' overwriting it; if the write itself throws, the exception is caught
    ' here (never propagated) and the previous plc_configurations.json is
    ' left exactly as it was, since nothing overwrote it yet at that point.
    Public Sub Save()

        Try

            If Not Directory.Exists(DataFolder) Then
                Directory.CreateDirectory(DataFolder)
            End If

            If File.Exists(FilePath) Then

                File.Copy(FilePath, BackupFilePath, overwrite:=True)

                LoggingService.Instance.LogInfo("Configuration backup created.", "PLCConfigurationRepository")

            End If

            Dim json As String = JsonSerializer.Serialize(
                _configurations,
                New JsonSerializerOptions With {.WriteIndented = True})

            File.WriteAllText(FilePath, json)

            LoggingService.Instance.LogInfo(
                $"Configuration saved: {_configurations.Count} PLC(s).", "PLCConfigurationRepository")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Configuration save failed: {ex.Message}", "PLCConfigurationRepository")

        End Try

    End Sub

    ' Empties the repository and persists that empty state - a bulk
    ' reset, analogous to deleting every configuration at once. Prepares
    ' the ground for a future import/export feature that needs to replace
    ' the whole stored list rather than merge into it.
    Public Sub Clear()

        _configurations.Clear()
        Save()

    End Sub

End Class
