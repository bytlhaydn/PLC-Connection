' Ordered by increasing privilege so a single "CurrentUser.Role < UserRole.Engineer"
' style comparison is enough to gate an action - no separate PermissionService
' needed. Operator can only monitor; Engineer additionally writes/forces PLC
' values and edits Tags/Alarm Rules; Admin additionally manages Users and
' sensitive Settings sections.
Public Enum UserRole

    [Operator] = 0
    Engineer = 1
    Admin = 2

End Enum
