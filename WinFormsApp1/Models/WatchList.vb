' Sprint 16.1: a named grouping of Tag references the user builds inside
' Watch Table. Holds no Tag data itself - WatchTag rows are what link a
' WatchList to the Tags it contains.
Public Class WatchList

    Public Property Id As Guid = Guid.NewGuid()

    Public Property Name As String

    Public Property Description As String

    Public Property CreatedAt As DateTime = DateTime.Now

End Class
