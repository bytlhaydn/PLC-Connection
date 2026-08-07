' Sprint 17.1: manages Trend Series only - creation, removal, clearing, and
' querying. Never touches a Chart control, a PLC, or PollingService itself;
' TrendControl is the only thing that ever reads GetSeries() to render it,
' matching "TrendService manages all Trend Series, TrendControl is
' responsible only for visualization." Keyed by TagId in a Dictionary, so
' several Series already coexist here - Sprint 17.1's UI only ever created
' one at a time; Sprint 17.2's multi-Tag Trend Chart needed no redesign of
' this class to add more, only the color-assignment change below.
'
' Sprint 17.2: color selection moved out of this class entirely and into
' TrendColorManager - CreateSeries()/RemoveSeries() now assign/release a
' Series' color as part of its own lifecycle, but never decide what that
' color actually is themselves ("TrendColorManager manages colors only").
'
' Sprint 17.4: point storage moved out of this class (and out of
' TrendSeries itself) entirely and into TrendHistoryService's circular
' buffers - CreateSeries()/RemoveSeries() now create/remove a Series'
' History Buffer as part of its own lifecycle, AddPoint()/GetPoints()/
' ClearSeries() are thin pass-throughs to it, and this class never touches
' a TrendPoint array itself ("TrendHistoryService owns every History
' Buffer"). TrendControl still only ever reads through this class.
Public Class TrendService

    Private ReadOnly _tagRepository As TagRepository
    Private ReadOnly _colorManager As TrendColorManager
    Private ReadOnly _historyService As TrendHistoryService
    Private ReadOnly _series As New Dictionary(Of Guid, TrendSeries)

    Public Sub New(tagRepository As TagRepository, colorManager As TrendColorManager, historyService As TrendHistoryService)

        _tagRepository = tagRepository
        _colorManager = colorManager
        _historyService = historyService

    End Sub

    ' Creates a new, empty TrendSeries for tagId. Reuses TagRepository.GetById
    ' for the display name rather than accepting a caller-supplied one, so
    ' a Trend Series can never show anything but a Tag Manager Tag's own
    ' real Name - "Users may only select Tags already existing in Tag
    ' Manager." Returns Nothing (never throws) for a missing Tag or a Tag
    ' that already has a Series - "Duplicate Tags are not allowed" -
    ' TrendControl surfaces both as a message to the user.
    Public Function CreateSeries(tagId As Guid) As TrendSeries

        Try

            If _series.ContainsKey(tagId) Then

                LoggingService.Instance.LogWarning($"Duplicate Trend series prevented ({tagId}).", "TrendService")
                Return Nothing

            End If

            Dim tag As Tag = _tagRepository.GetById(tagId)

            If tag Is Nothing Then

                LoggingService.Instance.LogError($"Trend series creation failed - Tag not found ({tagId}).", "TrendService")
                Return Nothing

            End If

            Dim series As New TrendSeries With {
                .TagId = tag.Id,
                .TagName = tag.Name,
                .Color = _colorManager.AssignColor(tag.Id),
                .Visible = True
            }

            _series(tagId) = series
            _historyService.CreateBuffer(tag.Id)

            LoggingService.Instance.LogInfo($"Trend series added: {tag.Name}.", "TrendService")

            Return series

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend series creation failed: {ex.Message}", "TrendService")
            Return Nothing

        End Try

    End Function

    ' Removes tagId's Series entirely and frees its color for reuse by a
    ' future Series - "Removing a Tag removes only its Trend Series. Other
    ' Series remain unchanged." A harmless no-op (never throws) if no
    ' Series exists for it.
    Public Sub RemoveSeries(tagId As Guid)

        Try

            Dim series As TrendSeries = Nothing

            If Not _series.TryGetValue(tagId, series) Then
                Return
            End If

            _series.Remove(tagId)
            _colorManager.ReleaseColor(tagId)
            _historyService.RemoveBuffer(tagId)

            LoggingService.Instance.LogInfo($"Trend series removed: {series.TagName}.", "TrendService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend series removal failed: {ex.Message}", "TrendService")

        End Try

    End Sub

    ' "Remove All: Remove every Trend Series. The Chart remains
    ' initialized." Reuses RemoveSeries() per Series (rather than a second
    ' removal/color-release code path), so every removal still logs and
    ' releases its color exactly as an individual Remove would.
    Public Sub RemoveAllSeries()

        For Each tagId As Guid In New List(Of Guid)(_series.Keys)
            RemoveSeries(tagId)
        Next

    End Sub

    ' Removes every TrendPoint from tagId's Series but keeps the Series
    ' itself (TagId/TagName/Color/Visible all untouched) - "Clear button
    ' removes every TrendPoint but keeps the Series" (Sprint 17.1). Now a
    ' thin pass-through to TrendHistoryService.ClearBuffer() rather than
    ' clearing a List this class no longer owns.
    Public Sub ClearSeries(tagId As Guid)

        Try

            Dim series As TrendSeries = Nothing

            If Not _series.TryGetValue(tagId, series) Then

                LoggingService.Instance.LogWarning($"Trend clear requested for a Series that does not exist ({tagId}).", "TrendService")
                Return

            End If

            _historyService.ClearBuffer(tagId)

            LoggingService.Instance.LogInfo($"Trend cleared: {series.TagName}.", "TrendService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend clear failed: {ex.Message}", "TrendService")

        End Try

    End Sub

    ' Shows or hides tagId's Series without removing it - "Hidden Series
    ' remain loaded": Points/Color/TagName are all untouched, only Visible
    ' changes.
    Public Sub SetVisibility(tagId As Guid, visible As Boolean)

        Try

            Dim series As TrendSeries = Nothing

            If Not _series.TryGetValue(tagId, series) Then
                Return
            End If

            series.Visible = visible

            LoggingService.Instance.LogInfo(
                $"Trend visibility changed: {series.TagName} -> {If(visible, "Visible", "Hidden")}.", "TrendService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend visibility change failed: {ex.Message}", "TrendService")

        End Try

    End Sub

    ' Every Series currently tracked.
    Public Function GetSeries() As IReadOnlyList(Of TrendSeries)

        Return New List(Of TrendSeries)(_series.Values).AsReadOnly()

    End Function

    ' Not one of the four methods the spec names explicitly, but something
    ' has to be able to put a TrendPoint into a Series in the first place -
    ' TrendControl's placeholder sample data uses this, and Sprint 17.5's
    ' Real-Time Trend Engine will call this exact same method once per
    ' poll tick rather than a redesigned one. A thin pass-through to
    ' TrendHistoryService.AddPoint() - "unknown Trend Series" is checked
    ' here first so a stale/removed tagId never reaches the History Buffer
    ' at all.
    Public Sub AddPoint(tagId As Guid, point As TrendPoint)

        Try

            If Not _series.ContainsKey(tagId) Then

                LoggingService.Instance.LogError($"Trend point add failed - unknown Trend Series ({tagId}).", "TrendService")
                Return

            End If

            _historyService.AddPoint(tagId, point)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend point add failed: {ex.Message}", "TrendService")

        End Try

    End Sub

    ' The read path TrendControl (and TrendNavigationService) now use
    ' instead of a TrendSeries.Points list - a thin pass-through to
    ' TrendHistoryService.GetPoints(), keeping "TrendControl must never
    ' access TrendHistoryBuffer directly" true.
    Public Function GetPoints(tagId As Guid) As IReadOnlyList(Of TrendPoint)

        Return _historyService.GetPoints(tagId)

    End Function

    ' A thin pass-through to TrendHistoryService.SetMaximumPoints() -
    ' "Allow future configuration through SetMaximumPoints()" prepared here
    ' even though no UI calls it yet this sprint.
    Public Sub SetMaximumPoints(tagId As Guid, maxPoints As Integer)

        _historyService.SetMaximumPoints(tagId, maxPoints)

    End Sub

End Class
