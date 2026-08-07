' Sprint 16.1: a reference from a WatchList to an existing Tag in
' TagRepository - never a copy of the Tag itself. Only TagId is stored;
' every other displayed field (name, address, data type, PLC) is looked up
' from TagRepository at render time, so a WatchTag can never drift out of
' sync with the Tag it points to.
Public Class WatchTag

    Public Property Id As Guid = Guid.NewGuid()

    Public Property WatchListId As Guid

    Public Property TagId As Guid

    Public Property DisplayOrder As Integer

End Class
