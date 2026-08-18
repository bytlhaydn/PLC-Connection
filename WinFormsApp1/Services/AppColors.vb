' Single brand accent palette for action buttons across every page -
' before this, the sidebar (and the newest pages: Reports/Users/Email)
' used FromArgb(37,99,235)/FromArgb(220,38,38) while most of the older
' pages used the named Color.RoyalBlue/Color.Firebrick instead, so the
' same "primary action" button looked like two different blues depending
' on which page you were on. ThemeService's own hover/pressed logic
' (ApplyButtonHoverPressedTheme/IsCustomAccentColor) already treats any
' explicit, non-palette-neutral BackColor as "this button owns its own
' accent color" regardless of the exact RGB value, so retrofitting every
' page to these two constants is a pure color-value change - it does not
' alter how hover/pressed/dark-mode theming already behaves.
Public Module AppColors

    Public ReadOnly Primary As Color = Color.FromArgb(37, 99, 235)
    Public ReadOnly Danger As Color = Color.FromArgb(220, 38, 38)

End Module
