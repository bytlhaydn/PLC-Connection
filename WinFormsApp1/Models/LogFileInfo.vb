' Sprint 20.4: read-only metadata about one daily log file - built fresh
' from the file system by LogFileService.GetDailyLogFiles()/
' GetCurrentLogFile(), never a stored/cached model that could drift from
' what's actually on disk.
Public Class LogFileInfo

    Public Property FileName As String

    Public Property FilePath As String

    Public Property CreatedDate As DateTime

    Public Property Size As Long

    Public Property EntryCount As Integer

End Class
