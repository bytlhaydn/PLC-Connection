''' <summary>
''' Sprint 4.4 - Repository Integration &amp; Automatic Address Generation: one
''' Tag's outcome from TagAddressGenerationService.GenerateAddresses.
''' </summary>
''' <remarks>
''' Sprint 4.4A - Address Generation Architecture Refinement: replaces the
''' free-text UnresolvedReason with the AddressGenerationFailureReason enum
''' (FailureReason) - no internal logic ever compares failure reasons by
''' string. FailureMessage remains available as a human-readable string,
''' derived purely from FailureReason (a Select Case over the enum, never a
''' free-standing string), for callers that just want to log/report it.
'''
''' Also now carries CalculatedAddress - the calculator's raw result for
''' this tag, when one was calculated, even if it could not be formatted
''' into a string (e.g. STRING/LREAL - see AddressGenerationFailureReason.
''' UnknownStringFormat/UnknownAddressKind). Nothing if no offset was ever
''' calculated for this tag.
''' </remarks>
Public Class TagAddressGenerationResult

    Public ReadOnly Property Tag As Tag

    ''' <summary>
    ''' The calculator's raw result for this tag, if an offset was
    ''' calculated - set even when GeneratedAddress is Nothing (a
    ''' calculated-but-unformattable case). Nothing if this tag's offset was
    ''' never calculated at all (UnsupportedDataType/UnknownMemoryLayout/
    ''' MissingDBNumber).
    ''' </summary>
    Public ReadOnly Property CalculatedAddress As CalculatedMemoryAddress

    ''' <summary>The formatted PLC address string, or Nothing if unresolved.</summary>
    Public ReadOnly Property GeneratedAddress As String

    ''' <summary>None when resolved; otherwise why GeneratedAddress is Nothing.</summary>
    Public ReadOnly Property FailureReason As AddressGenerationFailureReason

    Public ReadOnly Property IsResolved As Boolean
        Get
            Return FailureReason = AddressGenerationFailureReason.None
        End Get
    End Property

    ''' <summary>
    ''' A human-readable explanation of FailureReason, for logging/reporting
    ''' only - derived purely from the enum (and Tag, for context), never
    ''' itself compared against.
    ''' </summary>
    Public ReadOnly Property FailureMessage As String
        Get

            Select Case FailureReason

                Case AddressGenerationFailureReason.None
                    Return Nothing

                Case AddressGenerationFailureReason.UnsupportedDataType
                    Return $"Data type '{Tag.DataType}' is not supported by the Memory Layout Engine."

                Case AddressGenerationFailureReason.UnknownMemoryLayout
                    Return "Offset unknown - follows an unsupported data type earlier in this Data Block."

                Case AddressGenerationFailureReason.UnknownStringFormat
                    Return $"'{Tag.DataType}' has a calculated offset but no supported STRING address format."

                Case AddressGenerationFailureReason.UnknownAddressKind
                    Return $"'{Tag.DataType}' has a calculated offset ({If(CalculatedAddress?.AddressKind.ToString(), "?")}) but no supported address-string format."

                Case AddressGenerationFailureReason.MissingDBNumber
                    Return "Data Block number is unavailable - cannot format an address without it."

                Case Else
                    Return "Address could not be generated."

            End Select

        End Get
    End Property

    Public Sub New(tag As Tag, calculatedAddress As CalculatedMemoryAddress, generatedAddress As String, failureReason As AddressGenerationFailureReason)

        Me.Tag = tag
        Me.CalculatedAddress = calculatedAddress
        Me.GeneratedAddress = generatedAddress
        Me.FailureReason = failureReason

    End Sub

End Class
