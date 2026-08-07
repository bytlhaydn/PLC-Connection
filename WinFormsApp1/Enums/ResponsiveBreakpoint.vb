' Sprint 31.4: Screen resolution breakpoints for responsive layout management.
' Supports screen resolutions: 1280x720, 1366x768, 1600x900, 1920x1080, 2560x1440, 3840x2160.
Public Enum ResponsiveBreakpoint
    ExtraSmall = 0  ' < 1280 width (Legacy / Compact)
    Small = 1       ' 1280 x 720 (HD)
    Medium = 2      ' 1366 x 768 (WXGA)
    Large = 3       ' 1600 x 900 (HD+)
    ExtraLarge = 4  ' 1920 x 1080 (FHD)
    Ultra = 5       ' 2560 x 1440 (QHD)
    FourK = 6       ' 3840 x 2160 (UHD / 4K)
End Enum
