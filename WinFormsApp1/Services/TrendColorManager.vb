' Sprint 17.2: manages Trend Series colors only - never creates, removes,
' or otherwise knows about a TrendSeries/Chart Series itself. TrendService
' is the only caller (from CreateSeries()/RemoveSeries()), keyed by the
' same TagId a TrendSeries already uses as its own identity, so one Tag
' always gets exactly one color for as long as its Series exists.
Public Class TrendColorManager

    ' 20 visually distinct colors - "Support at least 20 Trend Series"
    ' without ever repeating a color while the palette isn't exhausted.
    Private ReadOnly _palette As Color() = {
        Color.RoyalBlue, Color.Firebrick, Color.SeaGreen, Color.DarkOrange,
        Color.MediumPurple, Color.Teal, Color.DeepPink, Color.Goldenrod,
        Color.SlateGray, Color.Chocolate, Color.CadetBlue, Color.Crimson,
        Color.OliveDrab, Color.Indigo, Color.SteelBlue, Color.DarkCyan,
        Color.Sienna, Color.MediumVioletRed, Color.DarkSlateBlue, Color.ForestGreen
    }

    Private ReadOnly _assignedColors As New Dictionary(Of Guid, Color)

    ' Colors freed by ReleaseColor(), most-recently-released first -
    ' "Reuse released colors whenever possible" is satisfied by always
    ' checking here before falling back to an untouched palette entry.
    Private ReadOnly _releasedColors As New Stack(Of Color)

    ' Commits a color to ownerId - reuses whatever it already has if called
    ' twice for the same owner, rather than assigning a second color.
    Public Function AssignColor(ownerId As Guid) As Color

        Try

            If _assignedColors.ContainsKey(ownerId) Then
                Return _assignedColors(ownerId)
            End If

            Dim color As Color = GetAvailableColor()

            If _releasedColors.Count > 0 AndAlso _releasedColors.Peek() = color Then
                _releasedColors.Pop()
            End If

            _assignedColors(ownerId) = color

            Return color

        Catch ex As Exception

            LoggingService.Instance.LogError($"Color assignment failed: {ex.Message}", "TrendColorManager")
            Return Color.Gray

        End Try

    End Function

    ' Frees ownerId's color back for reuse - a harmless no-op if it never
    ' had one.
    Public Sub ReleaseColor(ownerId As Guid)

        Try

            Dim color As Color = Nothing

            If Not _assignedColors.TryGetValue(ownerId, color) Then
                Return
            End If

            _assignedColors.Remove(ownerId)
            _releasedColors.Push(color)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Color release failed: {ex.Message}", "TrendColorManager")

        End Try

    End Sub

    ' Pure lookup - never mutates any state, so calling this on its own
    ' (without assigning) never consumes a color. Prefers a released color,
    ' then the first untouched palette entry, then a shared neutral gray
    ' once every palette slot is already assigned - a full palette is
    ' logged as a warning, never thrown as an error.
    Public Function GetAvailableColor() As Color

        Try

            If _releasedColors.Count > 0 Then
                Return _releasedColors.Peek()
            End If

            For Each candidate As Color In _palette

                If Not _assignedColors.ContainsValue(candidate) Then
                    Return candidate
                End If

            Next

            LoggingService.Instance.LogWarning("Trend color palette exhausted - reusing a shared default color.", "TrendColorManager")
            Return Color.Gray

        Catch ex As Exception

            LoggingService.Instance.LogError($"Color allocation failed: {ex.Message}", "TrendColorManager")
            Return Color.Gray

        End Try

    End Function

End Class
