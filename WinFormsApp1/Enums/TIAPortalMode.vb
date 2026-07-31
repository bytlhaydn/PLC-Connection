' Mirrors Siemens.Engineering.TiaPortalMode's two values, so the UI layer
' and TIAProjectService's own public signature never need to reference
' the Siemens enum directly - TIAProjectService translates between the
' two internally.
Public Enum TIAPortalMode

    WithUserInterface

    WithoutUserInterface

End Enum
