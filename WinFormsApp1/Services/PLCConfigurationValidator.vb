Imports System.Net
Imports System.Net.Sockets

' UI-layer validation for PLC configuration Add/Edit - the exact same
' architecture as TagValidator (Sprint 11.7): a dedicated class, called
' from the editor form before the repository is touched, returning the
' already-existing ValidationResult type rather than a second, duplicate
' result wrapper. PLCConfigurationRepository itself performs no validation
' and assumes whatever it's given is already valid.
Public Class PLCConfigurationValidator

    ' Single validation entry point, usable identically for Add (Sprint
    ' 14.2) and Edit (Sprint 14.3) - editingId is Nothing for Add; for
    ' Edit it will be the Id of the configuration being edited, so that
    ' configuration is excluded from the duplicate-Name check against
    ' itself, exactly like TagValidator.Validate already does for Tags.
    Public Shared Function Validate(config As PLCConfiguration,
                                     repository As PLCConfigurationRepository,
                                     editingId As Guid?) As ValidationResult

        If String.IsNullOrWhiteSpace(config.Name) Then
            Return ValidationResult.Failure("PLC Name cannot be empty.")
        End If

        If String.IsNullOrWhiteSpace(config.IPAddress) Then
            Return ValidationResult.Failure("IP Address cannot be empty.")
        End If

        If Not IsValidIPv4(config.IPAddress) Then
            Return ValidationResult.Failure($"'{config.IPAddress}' is not a valid IPv4 address.")
        End If

        If config.Rack < 0 Then
            Return ValidationResult.Failure("Rack must be 0 or greater.")
        End If

        If config.Slot < 0 Then
            Return ValidationResult.Failure("Slot must be 0 or greater.")
        End If

        If String.IsNullOrWhiteSpace(config.CpuType) Then
            Return ValidationResult.Failure("CPU Type must be selected.")
        End If

        ' Duplicate Name - reuses the repository's existing GetAll()
        ' rather than adding a new repository search method.
        For Each existing As PLCConfiguration In repository.GetAll()

            If editingId.HasValue AndAlso existing.Id = editingId.Value Then
                Continue For
            End If

            If String.Equals(existing.Name, config.Name, StringComparison.OrdinalIgnoreCase) Then
                Return ValidationResult.Failure($"A PLC named '{config.Name}' already exists.")
            End If

        Next

        Return ValidationResult.Success()

    End Function

    ' IPAddress.TryParse alone would also accept IPv6 text, so
    ' AddressFamily is checked too to enforce "valid IPv4 format"
    ' specifically.
    Private Shared Function IsValidIPv4(text As String) As Boolean

        Dim address As IPAddress = Nothing

        Return IPAddress.TryParse(text, address) AndAlso
               address.AddressFamily = AddressFamily.InterNetwork

    End Function

End Class
