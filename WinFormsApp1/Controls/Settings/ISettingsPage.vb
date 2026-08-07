' Sprint 23.2: the contract SettingsForm's Apply/OK/Cancel buttons use to
' act on whichever page is currently displayed, without ever knowing which
' concrete page it is - "avoid hardcoded page switching logic" from Sprint
' 23.1 applies here too. A page that has no real settings yet (every
' placeholder from Sprint 23.1) simply does not implement this interface,
' so SettingsForm's TryCast against it is naturally a no-op for those pages
' without any per-page branching anywhere.
Public Interface ISettingsPage

    ' Validates whatever the user currently has entered on this page,
    ' without saving or mutating anything. Returns an empty list when
    ' valid.
    Function ValidateChanges() As List(Of String)

    ' Persists and applies the page's current values. Only ever called
    ' after ValidateChanges() returned no errors.
    Sub ApplyChanges()

    ' Reverts the page's own displayed values back to whatever was last
    ' successfully applied - called when Cancel is clicked.
    Sub DiscardChanges()

End Interface
