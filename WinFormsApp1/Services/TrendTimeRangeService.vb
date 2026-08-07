' Sprint 17.6: manages only the visible time filtering for the Trend Chart.
' Never touches TrendHistoryBuffer (TrendHistoryService owns that), never
' recreates Chart/Series, never communicates with PLCs - only computes
' which TrendPoints from the existing History Buffer fall within the
' currently selected time window.
'
' TrendControl is the only consumer: it calls SetRange()/SetCustomRange()
' from its toolbar ComboBox/DateTimePickers, GetVisiblePoints() when
' rendering, and ResetToLive() when the operator wants to return to the
' newest incoming data.
'
' Prepared for Sprint 17.7 (Trend Export) - GetVisiblePoints() returns
' exactly the filtered set an export would need.
Public Class TrendTimeRangeService

    Private ReadOnly _historyService As TrendHistoryService
    Private ReadOnly _navigationService As TrendNavigationService
    Private ReadOnly _window As New TrendTimeWindow()

    Public Sub New(historyService As TrendHistoryService, navigationService As TrendNavigationService)

        _historyService = historyService
        _navigationService = navigationService

        ' Initialize to the default range so the window has valid times
        ' from the very first read.
        ApplyPresetDuration(TrendTimeRange.Last1Minute)

    End Sub

    ' The current time window - read by TrendControl to set
    ' TrendNavigationService.State.VisibleStartTime/EndTime.
    Public ReadOnly Property Window As TrendTimeWindow
        Get
            Return _window
        End Get
    End Property

    ' Selects one of the six fixed-duration presets (or Custom, which is a
    ' no-op here - use SetCustomRange() instead). Computes StartTime =
    ' Now - duration, EndTime = Now, then disengages Auto Scroll since the
    ' user explicitly chose a time window that isn't "follow the newest."
    Public Sub SetRange(range As TrendTimeRange)

        Try

            If range = TrendTimeRange.Custom Then
                ' Custom is handled by SetCustomRange(); calling SetRange
                ' with Custom just marks the enum so the UI knows to show
                ' the DateTimePickers - no time computation here.
                _window.Range = TrendTimeRange.Custom
                Return
            End If

            ApplyPresetDuration(range)

            _navigationService.DisableAutoScroll()

            LoggingService.Instance.LogInfo($"Time range changed: {GetRangeDisplayName(range)}.", "TrendTimeRangeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Time range change failed: {ex.Message}", "TrendTimeRangeService")

        End Try

    End Sub

    ' Sets an explicit start/end window chosen by the user's
    ' DateTimePicker controls. Rejects start >= end with a warning log
    ' and keeps the previous window, never crashing.
    Public Sub SetCustomRange(startTime As DateTime, endTime As DateTime)

        Try

            If startTime >= endTime Then

                LoggingService.Instance.LogWarning("Custom range rejected - start time is not before end time.", "TrendTimeRangeService")
                Return

            End If

            _window.Range = TrendTimeRange.Custom
            _window.StartTime = startTime
            _window.EndTime = endTime

            _navigationService.DisableAutoScroll()

            LoggingService.Instance.LogInfo($"Custom range selected: {startTime:yyyy-MM-dd HH:mm:ss} to {endTime:yyyy-MM-dd HH:mm:ss}.", "TrendTimeRangeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Custom range selection failed: {ex.Message}", "TrendTimeRangeService")

        End Try

    End Sub

    ' Filters allPoints by Timestamp only - never duplicates points, never
    ' re-requests data from TrendHistoryService, never modifies the History
    ' Buffer. Returns an empty list if nothing falls within the window,
    ' which TrendControl renders as an empty chart rather than crashing.
    Public Function GetVisiblePoints(seriesId As Guid, allPoints As IReadOnlyList(Of TrendPoint)) As List(Of TrendPoint)

        Try

            If allPoints Is Nothing OrElse allPoints.Count = 0 Then
                Return New List(Of TrendPoint)()
            End If

            Dim result As New List(Of TrendPoint)()

            For Each point As TrendPoint In allPoints

                If point.Timestamp >= _window.StartTime AndAlso point.Timestamp <= _window.EndTime Then
                    result.Add(point)
                End If

            Next

            Return result

        Catch ex As Exception

            LoggingService.Instance.LogError($"Visible point filtering failed: {ex.Message}", "TrendTimeRangeService")
            Return New List(Of TrendPoint)()

        End Try

    End Function

    ' Returns the chart to the newest incoming TrendPoints - resets to
    ' Last1Minute, re-enables Auto Scroll on TrendNavigationService.
    Public Sub ResetToLive()

        Try

            ApplyPresetDuration(TrendTimeRange.Last1Minute)

            _navigationService.EnableAutoScroll()

            LoggingService.Instance.LogInfo("Returned to live mode.", "TrendTimeRangeService")

        Catch ex As Exception

            LoggingService.Instance.LogError($"Reset to live failed: {ex.Message}", "TrendTimeRangeService")

        End Try

    End Sub

    ' Refreshes StartTime/EndTime for the current preset range based on
    ' "now" - called during live auto-scroll so the window slides forward
    ' with each new TrendPoint without the user re-selecting anything.
    ' A no-op when the range is Custom (the user's explicit window is
    ' never overwritten by an auto-scroll tick).
    Public Sub RefreshCurrentRange()

        Try

            If _window.Range = TrendTimeRange.Custom Then
                Return
            End If

            ApplyPresetDuration(_window.Range)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Range refresh failed: {ex.Message}", "TrendTimeRangeService")

        End Try

    End Sub

    ' Maps a TrendTimeRange enum value to its duration in seconds.
    Private Function GetDurationSeconds(range As TrendTimeRange) As Double

        Select Case range
            Case TrendTimeRange.Last30Seconds
                Return 30.0
            Case TrendTimeRange.Last1Minute
                Return 60.0
            Case TrendTimeRange.Last5Minutes
                Return 300.0
            Case TrendTimeRange.Last15Minutes
                Return 900.0
            Case TrendTimeRange.Last30Minutes
                Return 1800.0
            Case TrendTimeRange.Last1Hour
                Return 3600.0
            Case Else
                Return 60.0
        End Select

    End Function

    ' Sets the window to [Now - duration, Now] for the given preset.
    Private Sub ApplyPresetDuration(range As TrendTimeRange)

        Dim durationSeconds As Double = GetDurationSeconds(range)
        Dim now As DateTime = DateTime.Now

        _window.Range = range
        _window.StartTime = now.AddSeconds(-durationSeconds)
        _window.EndTime = now

    End Sub

    ' Human-readable display name for logging.
    Private Function GetRangeDisplayName(range As TrendTimeRange) As String

        Select Case range
            Case TrendTimeRange.Last30Seconds
                Return "Last 30 Seconds"
            Case TrendTimeRange.Last1Minute
                Return "Last 1 Minute"
            Case TrendTimeRange.Last5Minutes
                Return "Last 5 Minutes"
            Case TrendTimeRange.Last15Minutes
                Return "Last 15 Minutes"
            Case TrendTimeRange.Last30Minutes
                Return "Last 30 Minutes"
            Case TrendTimeRange.Last1Hour
                Return "Last 1 Hour"
            Case TrendTimeRange.Custom
                Return "Custom"
            Case Else
                Return "Unknown"
        End Select

    End Function

End Class
