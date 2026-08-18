' Mirrors Siemens.Engineering.TiaPortalMode's two values, so neither the
' main application nor TiaOpennessHost's IPC contract ever needs to
' reference the Siemens enum directly - TiaOpennessHost's TiaEngine
' translates between the two internally, exactly as TIAProjectService used
' to before the TIA Openness Out-of-Process Host Task moved it out of the
' main process.
Public Enum TIAPortalMode

    WithUserInterface

    WithoutUserInterface

End Enum
