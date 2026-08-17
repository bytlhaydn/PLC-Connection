' Sprint 16.3: a pure value-comparison cache - it never reads a PLC, never
' subscribes to PollingService/WatchMonitoringService itself, and owns no
' timer or thread. WatchTableControl is the one that already subscribes to
' WatchMonitoringService.ValueUpdated (Sprint 16.2); on each event it hands
' the newly-arrived value to UpdateValue() here, which does the actual
' PreviousValue/CurrentValue comparison and returns the resulting
' WatchValueState for the caller to render - no monitoring logic
' (connections, polling, reads) is duplicated anywhere in this class.
Public Class WatchHighlightService

    Private ReadOnly _states As New Dictionary(Of Guid, WatchValueState)

    ' Records a newly-arrived value for one Tag and returns its resulting
    ' state. The very first value ever seen for a Tag is never treated as
    ' a "change" - there is nothing yet to compare it against.
    Public Function UpdateValue(tagId As Guid, newValue As Object) As WatchValueState

        Try

            Dim existing As WatchValueState = Nothing

            If Not _states.TryGetValue(tagId, existing) Then

                existing = New WatchValueState With {
                    .TagId = tagId,
                    .PreviousValue = Nothing,
                    .CurrentValue = newValue,
                    .HasChanged = False,
                    .LastChangedTime = Nothing
                }

                _states(tagId) = existing

                Return existing

            End If

            Dim previousCurrent As Object = existing.CurrentValue

            existing.CurrentValue = newValue

            If Object.Equals(previousCurrent, newValue) Then

                ' No change this tick - fade out a highlight left over from
                ' an earlier change instead of leaving it lit forever.
                ' PreviousValue is deliberately left untouched here: this
                ' branch runs on every redundant call for an unchanged
                ' value (a WatchAutoRefreshService UI tick re-rendering the
                ' same cached value, or a real poll tick that just confirms
                ' the value hasn't moved) - overwriting PreviousValue with
                ' the same value here was the actual bug (confirmed against
                ' a real repro: value truly changed 45 -> 31, but the next
                ' redundant call before the user looked at the screen
                ' clobbered PreviousValue to 31 too, so both cells showed
                ' 31 instead of Previous=45/Current=31).
                If existing.HasChanged Then
                    ResetHighlight(tagId)
                End If

            Else

                ' Only a genuine transition updates PreviousValue - it
                ' stays frozen at the last real previous value across any
                ' number of subsequent no-change calls, exactly like
                ' LastChangedTime already does.
                existing.PreviousValue = previousCurrent
                existing.HasChanged = True
                existing.LastChangedTime = DateTime.Now

                LoggingService.Instance.LogInfo(
                    $"Value changed: Tag ({tagId}) {previousCurrent} -> {newValue}.", "WatchHighlightService")

            End If

            Return existing

        Catch ex As Exception

            LoggingService.Instance.LogError($"Highlight update failed: {ex.Message}", "WatchHighlightService")
            Return Nothing

        End Try

    End Function

    ' Clears just the highlight flag for one Tag - PreviousValue,
    ' CurrentValue, and LastChangedTime are left untouched, so the "Last
    ' Changed" column keeps showing when the value last actually changed
    ' even after its highlight has faded.
    Public Sub ResetHighlight(tagId As Guid)

        Dim existing As WatchValueState = Nothing

        If _states.TryGetValue(tagId, existing) Then

            existing.HasChanged = False

            LoggingService.Instance.LogInfo($"Highlight reset: Tag ({tagId}).", "WatchHighlightService")

        End If

    End Sub

    ' Wipes every cached state outright - used only when monitoring itself
    ' stops, so a later restart never compares a fresh first reading
    ' against a stale value left over from a previous session.
    Public Sub ClearAllHighlights()

        _states.Clear()

        LoggingService.Instance.LogInfo("Monitoring stopped - all highlights cleared.", "WatchHighlightService")

    End Sub

    ' Read-only lookup used by WatchTableControl's full-grid rebuild path
    ' (Watch List selection change / Tag add-remove), so a Tag's existing
    ' PreviousValue/CurrentValue/HasChanged survive a rebuild exactly as
    ' the incremental per-row update path already preserves them.
    Public Function GetHighlightState(tagId As Guid) As WatchValueState

        Dim existing As WatchValueState = Nothing
        _states.TryGetValue(tagId, existing)
        Return existing

    End Function

End Class
