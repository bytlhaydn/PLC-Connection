Imports S7.Net

Public Class AlarmService

    Public Event AlarmRaised(alarm As PLCAlarm)
    Public Event AlarmCleared(alarm As PLCAlarm)

    Private ReadOnly activeAlarms As New Dictionary(Of String, PLCAlarm)

    ' CheckForAlarms can be invoked from more than one thread at the same
    ' time (background polling cycle vs. a manual Read/Write triggered from
    ' the UI), and activeAlarms is a plain Dictionary, so every access to it
    ' must be serialized to avoid corrupting alarm state or losing a Clear.
    Private ReadOnly activeAlarmsLock As New Object()

    Public ReadOnly Property CurrentAlarms As IReadOnlyCollection(Of PLCAlarm)
        Get
            SyncLock activeAlarmsLock
                Return New List(Of PLCAlarm)(activeAlarms.Values)
            End SyncLock
        End Get
    End Property

    Public ReadOnly Property ActiveAlarmCount As Integer
        Get
            SyncLock activeAlarmsLock
                Return activeAlarms.Count
            End SyncLock
        End Get
    End Property

    Private ReadOnly severityRules As New Dictionary(Of String, AlarmSeverity) From {
        {"HatNo", AlarmSeverity.Info},
        {"IstNo", AlarmSeverity.Info},
        {"PCBaslangicIstNo", AlarmSeverity.Info},
        {"SeriNo", AlarmSeverity.Info},
        {"TipKodu", AlarmSeverity.Info},
        {"IsEmri", AlarmSeverity.Warning},
        {"RfidVar", AlarmSeverity.Info},
        {"Harici", AlarmSeverity.Warning},
        {"OtoCalismaIzni", AlarmSeverity.Warning},
        {"PaletVar", AlarmSeverity.Warning}
    }

    Private ReadOnly messageRules As New Dictionary(Of String, String) From {
        {"PaletVar", "No pallet detected."},
        {"OtoCalismaIzni", "Automatic operation is not permitted."},
        {"Harici", "External mode is active."},
        {"RfidVar", "RFID tag not detected."}
    }

    Public Function DetermineSeverity(tag As PLCTag) As AlarmSeverity

        Dim severity As AlarmSeverity

        If severityRules.TryGetValue(tag.Name, severity) Then
            Return severity
        End If

        Return AlarmSeverity.Info

    End Function

    Private Function DetermineMessage(tag As PLCTag) As String

        Dim message As String = String.Empty

        If messageRules.TryGetValue(tag.Name, message) Then
            Return message
        End If

        Return $"Alarm detected for tag '{tag.Name}'."

    End Function

    Public Function CreateAlarm(tag As PLCTag) As PLCAlarm

        Return New PLCAlarm With {
            .TagName = tag.Name,
            .Message = DetermineMessage(tag),
            .OldValue = tag.PreviousValue,
            .NewValue = tag.Value,
            .Time = DateTime.Now,
            .Severity = DetermineSeverity(tag),
            .Status = AlarmStatus.Active,
            .ClearedTime = Nothing
        }

    End Function

    Private Sub RaiseAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = Nothing

        SyncLock activeAlarmsLock

            If activeAlarms.ContainsKey(tag.Name) Then
                Return
            End If

            alarm = CreateAlarm(tag)

            activeAlarms.Add(tag.Name, alarm)

        End SyncLock

        OnAlarmRaised(alarm)

    End Sub

    Private Sub ClearAlarm(tag As PLCTag)

        Dim alarm As PLCAlarm = Nothing

        SyncLock activeAlarmsLock

            If Not activeAlarms.ContainsKey(tag.Name) Then
                Return
            End If

            alarm = activeAlarms(tag.Name)

            activeAlarms.Remove(tag.Name)

        End SyncLock

        alarm.Status = AlarmStatus.Cleared
        alarm.ClearedTime = DateTime.Now

        OnAlarmCleared(alarm)

    End Sub

    Private Function IsAlarmCondition(tag As PLCTag) As Boolean

        If Not TypeOf tag.Value Is Boolean Then
            Return False
        End If

        Dim value As Boolean = DirectCast(tag.Value, Boolean)

        Select Case tag.Name

            Case "PaletVar"
                Return Not value

            Case "OtoCalismaIzni"
                Return Not value

            Case "Harici"
                Return value

            Case "RfidVar"
                Return Not value

            Case Else
                Return False

        End Select

    End Function



    Public Sub CheckForAlarms(tags As IEnumerable(Of PLCTag))

        For Each tag As PLCTag In tags

            ' İlk okuma ise alarm üretme
            If tag.PreviousValue Is Nothing Then

                tag.PreviousValue = tag.Value
                Continue For

            End If

            If Equals(tag.PreviousValue, tag.Value) Then
                Continue For
            End If

            If IsAlarmCondition(tag) Then
                RaiseAlarm(tag)
            Else
                ClearAlarm(tag)
            End If

        Next

    End Sub

    ' -----------------------------------------------------------------
    ' AlarmRule evaluation - the data-driven counterpart to
    ' CheckForAlarms/IsAlarmCondition above, for user-defined rules against
    ' any TagRepository tag (any Data Block, any PLC), not just the 10
    ' hardcoded PLCTags.All names. AlarmRuleEvaluationService is the only
    ' caller: it owns the actual PLC reads (this class stays free of
    ' PLCConnectionManager/ReadEngine) and calls CheckRule once per enabled
    ' rule, every evaluation cycle.
    '
    ' Reuses the exact same activeAlarms dictionary/RaiseEvent AlarmRaised/
    ' AlarmCleared pipeline as the legacy path above, keyed by "rule:{Id}"
    ' instead of a tag name so a rule-based alarm and a legacy hardcoded
    ' alarm can never collide even if they reference the same tag, and so
    ' AlarmHistoryService/AlarmControl/Timeline/Statistics/Reports all pick
    ' up rule-based alarms automatically with no changes of their own -
    ' "Never create another alarm engine" (see AlarmHistoryService's own
    ' remarks) means the raise/clear/history pipeline itself stays singular
    ' even though the detection logic feeding it now has two sources.
    ' -----------------------------------------------------------------

    Public Sub CheckRule(rule As AlarmRule, currentValue As Object, readSucceeded As Boolean)

        If rule Is Nothing OrElse Not rule.Enabled Then
            Return
        End If

        ' A failed read says nothing about the tag's actual value - neither
        ' raising nor clearing on missing data would be honest, so the
        ' rule's alarm (if any) is simply left exactly as it was.
        If Not readSucceeded Then
            Return
        End If

        If EvaluateRuleCondition(rule, currentValue) Then
            RaiseRuleAlarm(rule, currentValue)
        Else
            ClearRuleAlarm(rule)
        End If

    End Sub

    ' Called by AlarmRuleEvaluationService for a rule that just became
    ' disabled or was deleted, so a previously-active rule alarm doesn't
    ' stay "active" forever once nothing is evaluating that rule anymore.
    Public Sub ClearRuleAlarmById(ruleId As Guid)

        Dim key As String = RuleAlarmKey(ruleId)
        Dim alarm As PLCAlarm = Nothing

        SyncLock activeAlarmsLock

            If Not activeAlarms.TryGetValue(key, alarm) Then
                Return
            End If

            activeAlarms.Remove(key)

        End SyncLock

        alarm.Status = AlarmStatus.Cleared
        alarm.ClearedTime = DateTime.Now

        OnAlarmCleared(alarm)

    End Sub

    Private Function RuleAlarmKey(ruleId As Guid) As String
        Return $"rule:{ruleId}"
    End Function

    Private Sub RaiseRuleAlarm(rule As AlarmRule, currentValue As Object)

        Dim alarm As PLCAlarm = Nothing
        Dim key As String = RuleAlarmKey(rule.Id)

        SyncLock activeAlarmsLock

            If activeAlarms.ContainsKey(key) Then
                Return
            End If

            alarm = New PLCAlarm With {
                .TagName = rule.TagName,
                .Message = If(String.IsNullOrWhiteSpace(rule.Message), $"{rule.TagName} {DescribeOperator(rule.Operator)} {rule.ThresholdValue}", rule.Message),
                .OldValue = Nothing,
                .NewValue = currentValue,
                .Time = DateTime.Now,
                .Severity = rule.Severity,
                .Status = AlarmStatus.Active,
                .ClearedTime = Nothing
            }

            activeAlarms.Add(key, alarm)

        End SyncLock

        OnAlarmRaised(alarm)

    End Sub

    Private Sub ClearRuleAlarm(rule As AlarmRule)

        ClearRuleAlarmById(rule.Id)

    End Sub

    Private Function DescribeOperator(op As AlarmComparisonOperator) As String

        Select Case op
            Case AlarmComparisonOperator.Equals : Return "="
            Case AlarmComparisonOperator.NotEquals : Return "≠"
            Case AlarmComparisonOperator.GreaterThan : Return ">"
            Case AlarmComparisonOperator.GreaterThanOrEqual : Return "≥"
            Case AlarmComparisonOperator.LessThan : Return "<"
            Case AlarmComparisonOperator.LessThanOrEqual : Return "≤"
            Case Else : Return "?"
        End Select

    End Function

    ' Bool/String comparisons are exact; every numeric primitive
    ' (Byte/Word/Int/DWord/DInt/Time/Real) is compared as Double - the same
    ' "unify every numeric primitive through one comparable representation"
    ' approach this project already uses (WriteEngine's text parsing keeps
    ' each type distinct only where the write itself needs an exact CLR
    ' type; a threshold *comparison* has no such requirement).
    Private Function EvaluateRuleCondition(rule As AlarmRule, currentValue As Object) As Boolean

        If currentValue Is Nothing Then
            Return False
        End If

        Dim normalizedType As String = If(rule.DataType, "").Trim().ToUpperInvariant()

        If normalizedType = "BOOL" Then

            Dim actual As Boolean

            Try
                actual = Convert.ToBoolean(currentValue)
            Catch
                Return False
            End Try

            Dim threshold As Boolean? = ParseBooleanThreshold(rule.ThresholdValue)

            If Not threshold.HasValue Then
                Return False
            End If

            Select Case rule.Operator
                Case AlarmComparisonOperator.Equals
                    Return actual = threshold.Value
                Case AlarmComparisonOperator.NotEquals
                    Return actual <> threshold.Value
                Case Else
                    ' >/>=/</<= are meaningless for Bool - AlarmRuleEditorForm
                    ' never offers them for a Bool tag, but a rule saved
                    ' before a DataType change (or edited outside the app)
                    ' should fail safe rather than throw.
                    Return False
            End Select

        ElseIf normalizedType = "BYTE" OrElse normalizedType = "WORD" OrElse normalizedType = "INT" OrElse
               normalizedType = "DWORD" OrElse normalizedType = "DINT" OrElse normalizedType = "TIME" OrElse
               normalizedType = "REAL" Then

            Dim actual As Double

            Try
                actual = Convert.ToDouble(currentValue, Globalization.CultureInfo.InvariantCulture)
            Catch
                Return False
            End Try

            Dim threshold As Double

            If Not Double.TryParse(rule.ThresholdValue, Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, threshold) Then
                Return False
            End If

            Select Case rule.Operator
                Case AlarmComparisonOperator.Equals
                    Return actual = threshold
                Case AlarmComparisonOperator.NotEquals
                    Return actual <> threshold
                Case AlarmComparisonOperator.GreaterThan
                    Return actual > threshold
                Case AlarmComparisonOperator.GreaterThanOrEqual
                    Return actual >= threshold
                Case AlarmComparisonOperator.LessThan
                    Return actual < threshold
                Case AlarmComparisonOperator.LessThanOrEqual
                    Return actual <= threshold
                Case Else
                    Return False
            End Select

        Else

            ' STRING[n] and anything else not explicitly modeled above
            ' (arrays, unrecognized types) - text equality only, same as
            ' WriteEngine's own STRING handling elsewhere in this project.
            Dim actual As String = currentValue.ToString()
            Dim threshold As String = If(rule.ThresholdValue, "")

            Select Case rule.Operator
                Case AlarmComparisonOperator.Equals
                    Return String.Equals(actual, threshold, StringComparison.OrdinalIgnoreCase)
                Case AlarmComparisonOperator.NotEquals
                    Return Not String.Equals(actual, threshold, StringComparison.OrdinalIgnoreCase)
                Case Else
                    Return False
            End Select

        End If

    End Function

    ' Same ON/OFF/TRUE/FALSE/1/0 vocabulary WriteEngine.ParseBooleanValue
    ' already uses for a Bool tag's Write text - a rule author typing a
    ' threshold for a Bool tag expects the same words to work.
    Private Function ParseBooleanThreshold(text As String) As Boolean?

        Select Case If(text, "").Trim().ToUpperInvariant()

            Case "ON", "1", "TRUE", "YES"
                Return True

            Case "OFF", "0", "FALSE", "NO"
                Return False

            Case Else
                Return Nothing

        End Select

    End Function

    Protected Overridable Sub OnAlarmRaised(alarm As PLCAlarm)

        RaiseEvent AlarmRaised(alarm)

    End Sub

    Protected Overridable Sub OnAlarmCleared(alarm As PLCAlarm)

        RaiseEvent AlarmCleared(alarm)

    End Sub

End Class