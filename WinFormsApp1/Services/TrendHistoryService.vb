' Sprint 17.4: owns every Trend Series' History Buffer - the in-memory
' circular storage that becomes the actual data source for Zoom/Pan/Time
' Navigation now, and Real-Time Trend updates in Sprint 17.5. Never
' connects to a PLC and never reads PollingService - TrendService.AddPoint()
' still only ever feeds this the same placeholder TrendPoints previous
' sprints already used.
'
' TrendControl never references this class directly - it keeps reading
' through TrendService (TrendService.GetPoints()/AddPoint() are thin pass-
' throughs to the methods below), matching "TrendControl must never access
' TrendHistoryBuffer directly."
Public Class TrendHistoryService

    Private Const DefaultMaximumPoints As Integer = 1000

    ' The public-facing descriptor per Series - SeriesId/MaximumPoints/
    ' CurrentPointCount/OldestTimestamp/NewestTimestamp only. Kept in sync
    ' by this class every time a point is added, the buffer is cleared, or
    ' its capacity changes; never holds a TrendPoint itself.
    Private ReadOnly _buffers As New Dictionary(Of Guid, TrendHistoryBuffer)

    ' The real circular storage per Series - entirely private, never
    ' exposed as a type. A fixed-size array plus a head index and count,
    ' so adding a point is always exactly one array write and two integer
    ' updates, regardless of how full the buffer already is.
    Private ReadOnly _stores As New Dictionary(Of Guid, CircularPointStore)

    ' Creates a new, empty History Buffer for seriesId at the default
    ' capacity (1000). Idempotent - a second call for a Series that
    ' already has a buffer just returns the existing one, never resets it.
    Public Function CreateBuffer(seriesId As Guid) As TrendHistoryBuffer

        Try

            If _buffers.ContainsKey(seriesId) Then
                Return _buffers(seriesId)
            End If

            Dim buffer As New TrendHistoryBuffer With {
                .SeriesId = seriesId,
                .MaximumPoints = DefaultMaximumPoints,
                .CurrentPointCount = 0,
                .OldestTimestamp = Nothing,
                .NewestTimestamp = Nothing
            }

            _buffers(seriesId) = buffer
            _stores(seriesId) = New CircularPointStore(DefaultMaximumPoints)

            LoggingService.Instance.LogInfo($"History Buffer created ({seriesId}).", "TrendHistoryService")

            Return buffer

        Catch ex As Exception

            LoggingService.Instance.LogError($"History Buffer creation failed: {ex.Message}", "TrendHistoryService")
            Return Nothing

        End Try

    End Function

    ' Circular insert: once the buffer is full, the oldest TrendPoint is
    ' overwritten in place by the new one - a single O(1) array write does
    ' both "remove oldest" and "insert new" at once, never shifting any
    ' other element and never growing the array.
    Public Sub AddPoint(seriesId As Guid, point As TrendPoint)

        Try

            If point Is Nothing Then

                LoggingService.Instance.LogWarning("Trend point add rejected - point was Nothing.", "TrendHistoryService")
                Return

            End If

            Dim store As CircularPointStore = Nothing
            Dim buffer As TrendHistoryBuffer = Nothing

            If Not _stores.TryGetValue(seriesId, store) OrElse Not _buffers.TryGetValue(seriesId, buffer) Then

                LoggingService.Instance.LogError($"Trend point add failed - unknown Trend Series ({seriesId}).", "TrendHistoryService")
                Return

            End If

            store.Add(point)

            buffer.CurrentPointCount = store.Count
            buffer.OldestTimestamp = store.OldestTimestamp
            buffer.NewestTimestamp = store.NewestTimestamp

            LoggingService.Instance.LogInfo($"TrendPoint added ({seriesId}).", "TrendHistoryService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend point add failed: {ex.Message}", "TrendHistoryService")

        End Try

    End Sub

    ' Returns every currently held TrendPoint for seriesId, oldest first -
    ' an unknown Series returns an empty list rather than throwing.
    Public Function GetPoints(seriesId As Guid) As IReadOnlyList(Of TrendPoint)

        Try

            Dim store As CircularPointStore = Nothing

            If Not _stores.TryGetValue(seriesId, store) Then
                Return New List(Of TrendPoint)().AsReadOnly()
            End If

            Return store.GetPoints().AsReadOnly()

        Catch ex As Exception

            LoggingService.Instance.LogError($"Trend point retrieval failed: {ex.Message}", "TrendHistoryService")
            Return New List(Of TrendPoint)().AsReadOnly()

        End Try

    End Function

    ' "ClearBuffer() removes every TrendPoint without deleting the Trend
    ' Series" - only this Series' buffer is affected; the buffer's own
    ' capacity/array is kept, never reallocated.
    Public Sub ClearBuffer(seriesId As Guid)

        Try

            Dim store As CircularPointStore = Nothing
            Dim buffer As TrendHistoryBuffer = Nothing

            If Not _stores.TryGetValue(seriesId, store) OrElse Not _buffers.TryGetValue(seriesId, buffer) Then

                LoggingService.Instance.LogWarning($"History Buffer clear requested for an unknown Trend Series ({seriesId}).", "TrendHistoryService")
                Return

            End If

            store.Clear()

            buffer.CurrentPointCount = 0
            buffer.OldestTimestamp = Nothing
            buffer.NewestTimestamp = Nothing

            LoggingService.Instance.LogInfo($"History Buffer cleared ({seriesId}).", "TrendHistoryService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"History Buffer clear failed: {ex.Message}", "TrendHistoryService")

        End Try

    End Sub

    ' Changes seriesId's capacity - the one operation allowed to allocate a
    ' new array (an explicit, infrequent configuration change, never a
    ' per-insert cost). Keeps as many of the most recent points as still
    ' fit in the new capacity. "Invalid buffer size" (zero or negative) is
    ' rejected and logged, never applied.
    Public Sub SetMaximumPoints(seriesId As Guid, maxPoints As Integer)

        Try

            If maxPoints <= 0 Then

                LoggingService.Instance.LogError($"Invalid buffer size rejected ({maxPoints}) for Trend Series ({seriesId}).", "TrendHistoryService")
                Return

            End If

            Dim store As CircularPointStore = Nothing
            Dim buffer As TrendHistoryBuffer = Nothing

            If Not _stores.TryGetValue(seriesId, store) OrElse Not _buffers.TryGetValue(seriesId, buffer) Then

                LoggingService.Instance.LogError($"Maximum buffer size change failed - unknown Trend Series ({seriesId}).", "TrendHistoryService")
                Return

            End If

            store.Resize(maxPoints)

            buffer.MaximumPoints = maxPoints
            buffer.CurrentPointCount = store.Count
            buffer.OldestTimestamp = store.OldestTimestamp
            buffer.NewestTimestamp = store.NewestTimestamp

            LoggingService.Instance.LogInfo($"Maximum buffer size changed to {maxPoints} ({seriesId}).", "TrendHistoryService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Maximum buffer size change failed: {ex.Message}", "TrendHistoryService")

        End Try

    End Sub

    ' Not one of the five methods the spec names explicitly, but needed so
    ' a removed Trend Series' buffer doesn't linger in memory forever -
    ' called from TrendService.RemoveSeries()/RemoveAllSeries().
    Public Sub RemoveBuffer(seriesId As Guid)

        Try

            _stores.Remove(seriesId)
            _buffers.Remove(seriesId)

        Catch ex As Exception

            LoggingService.Instance.LogError($"History Buffer removal failed: {ex.Message}", "TrendHistoryService")

        End Try

    End Sub

    ' -----------------------------------------------------------------
    ' The real circular array. Entirely private to TrendHistoryService -
    ' never exposed as a type, never referenced from TrendControl.
    ' -----------------------------------------------------------------
    Private Class CircularPointStore

        Private _array As TrendPoint()
        Private _head As Integer = 0
        Private _count As Integer = 0

        Public Sub New(capacity As Integer)

            _array = New TrendPoint(capacity - 1) {}

        End Sub

        Public ReadOnly Property Count As Integer
            Get
                Return _count
            End Get
        End Property

        Public ReadOnly Property OldestTimestamp As DateTime?
            Get

                If _count = 0 Then
                    Return Nothing
                End If

                Dim oldestIndex As Integer = If(_count < _array.Length, 0, _head)
                Return _array(oldestIndex).Timestamp

            End Get
        End Property

        Public ReadOnly Property NewestTimestamp As DateTime?
            Get

                If _count = 0 Then
                    Return Nothing
                End If

                Dim newestIndex As Integer = (_head - 1 + _array.Length) Mod _array.Length
                Return _array(newestIndex).Timestamp

            End Get
        End Property

        ' O(1): always exactly one write to _array(_head) plus two integer
        ' updates. Once the array is full, _head always points at the
        ' slot holding the oldest surviving point, so writing there IS
        ' "remove the oldest, then insert the new one" done as a single
        ' step - never a separate removal pass, never a shift of any other
        ' element, never a resize.
        Public Sub Add(point As TrendPoint)

            _array(_head) = point
            _head = (_head + 1) Mod _array.Length

            If _count < _array.Length Then
                _count += 1
            End If

        End Sub

        ' O(n) - this is a read/rendering operation, not insertion or
        ' removal, so the O(1) requirement doesn't apply here. Returns
        ' every held point oldest-first.
        Public Function GetPoints() As List(Of TrendPoint)

            Dim result As New List(Of TrendPoint)(_count)
            Dim startIndex As Integer = If(_count < _array.Length, 0, _head)

            For i As Integer = 0 To _count - 1
                result.Add(_array((startIndex + i) Mod _array.Length))
            Next

            Return result

        End Function

        ' A logical clear only - _head/_count reset, but the existing
        ' array is kept exactly as-is (never reallocated). Old TrendPoint
        ' references simply get overwritten by future Add() calls.
        Public Sub Clear()

            _head = 0
            _count = 0

        End Sub

        ' The one operation that allocates a new array - an explicit
        ' capacity change, not a per-insert cost. Keeps the most recent
        ' points that still fit in the new capacity.
        Public Sub Resize(newCapacity As Integer)

            Dim existing As List(Of TrendPoint) = GetPoints()

            _array = New TrendPoint(newCapacity - 1) {}
            _head = 0
            _count = 0

            Dim startIndex As Integer = Math.Max(0, existing.Count - newCapacity)

            For i As Integer = startIndex To existing.Count - 1
                Add(existing(i))
            Next

        End Sub

    End Class

End Class
