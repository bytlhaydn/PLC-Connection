''' <summary>
''' Sprint 4.4A - Address Generation Architecture Refinement: the
''' formatting-only contract TagAddressGenerationService depends on,
''' instead of the concrete PlcAddressFormatter class directly.
''' </summary>
''' <remarks>
''' An implementation must only convert an already-calculated
''' CalculatedMemoryAddress into a vendor address string - never calculate
''' an offset, never inspect TagRepository, never inspect TIA import data.
''' PlcAddressFormatter is this project's only implementation today
''' (Siemens S7 "DB{n}.DBX/DBB/DBW/DBD{offset}" addressing); a future
''' Fanuc/Beckhoff formatter would implement this same interface without
''' TagAddressGenerationService changing at all.
''' </remarks>
Public Interface IAddressFormatter

    ''' <summary>
    ''' Formats <paramref name="address"/> as a vendor-specific address
    ''' string.
    ''' </summary>
    ''' <param name="dbNumber">The owning block's number - never derived here.</param>
    ''' <param name="address">An already-calculated address - never recalculated here.</param>
    ''' <param name="formattedAddress">The formatted address, or Nothing if this AddressKind has no supported format.</param>
    ''' <returns>True if a string was produced; False otherwise.</returns>
    Function TryFormat(dbNumber As Integer, address As CalculatedMemoryAddress, ByRef formattedAddress As String) As Boolean

End Interface
