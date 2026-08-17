Imports System.Linq
Imports Microsoft.Data.Sqlite

' Single source of truth for user-defined AlarmRule records - the
' persistence layer AlarmRuleControl (the editor UI) and
' AlarmRuleEvaluationService (the background evaluator) both go through,
' same repository/DatabaseManager pattern TagRepository/
' PLCConfigurationRepository already use. The in-memory List(Of AlarmRule)
' is a read-optimized cache loaded once at construction and kept in sync
' with the AlarmRules table by every mutating method here.
Public Class AlarmRuleRepository

    Private ReadOnly _rules As New List(Of AlarmRule)
    Private ReadOnly _databaseManager As DatabaseManager

    Public Sub New(databaseManager As DatabaseManager)

        _databaseManager = databaseManager

        Load()

    End Sub

    Public Function GetAll() As IReadOnlyList(Of AlarmRule)

        Return _rules.AsReadOnly()

    End Function

    Public Function GetEnabled() As IReadOnlyList(Of AlarmRule)

        Return _rules.Where(Function(r) r.Enabled).ToList()

    End Function

    Public Function GetById(id As Guid) As AlarmRule

        For Each rule As AlarmRule In _rules

            If rule.Id = id Then
                Return rule
            End If

        Next

        Return Nothing

    End Function

    Public Function Count() As Integer

        Return _rules.Count

    End Function

    Public Sub Add(rule As AlarmRule)

        _rules.Add(rule)
        Save(rule)

    End Sub

    Public Sub Update(rule As AlarmRule)

        Dim index As Integer = _rules.FindIndex(Function(r) r.Id = rule.Id)

        If index >= 0 Then
            _rules(index) = rule
        Else
            _rules.Add(rule)
        End If

        Save(rule)

    End Sub

    Public Sub Remove(id As Guid)

        Dim existing As AlarmRule = GetById(id)

        If existing Is Nothing Then
            Return
        End If

        _rules.Remove(existing)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction
                    command.CommandText = "DELETE FROM AlarmRules WHERE Id = $id;"
                    command.Parameters.AddWithValue("$id", id.ToString())

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

    Private Sub Load()

        Try

            _rules.Clear()

            Using connection As SqliteConnection = _databaseManager.CreateConnection()
                Using command As SqliteCommand = connection.CreateCommand()

                    command.CommandText = "SELECT Id, TagId, TagName, ""Group"", PLCId, PLCName, DataType, Operator, ThresholdValue, Severity, Message, Enabled, CreatedAt FROM AlarmRules;"

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            _rules.Add(New AlarmRule With {
                                .Id = Guid.Parse(reader.GetString(0)),
                                .TagId = Guid.Parse(reader.GetString(1)),
                                .TagName = If(reader.IsDBNull(2), Nothing, reader.GetString(2)),
                                .Group = If(reader.IsDBNull(3), Nothing, reader.GetString(3)),
                                .PLCId = If(reader.IsDBNull(4), CType(Nothing, Guid?), Guid.Parse(reader.GetString(4))),
                                .PLCName = If(reader.IsDBNull(5), Nothing, reader.GetString(5)),
                                .DataType = If(reader.IsDBNull(6), Nothing, reader.GetString(6)),
                                .Operator = CType([Enum].Parse(GetType(AlarmComparisonOperator), reader.GetString(7)), AlarmComparisonOperator),
                                .ThresholdValue = If(reader.IsDBNull(8), Nothing, reader.GetString(8)),
                                .Severity = CType([Enum].Parse(GetType(AlarmSeverity), reader.GetString(9)), AlarmSeverity),
                                .Message = If(reader.IsDBNull(10), Nothing, reader.GetString(10)),
                                .Enabled = reader.GetBoolean(11),
                                .CreatedAt = DateTime.Parse(reader.GetString(12), Globalization.CultureInfo.InvariantCulture)
                            })

                        End While

                    End Using

                End Using
            End Using

            LoggingService.Instance.LogInfo($"Alarm rules loaded: {_rules.Count} rule(s).", "AlarmRuleRepository")

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "AlarmRuleRepository")

            _rules.Clear()

        End Try

    End Sub

    Private Sub Save(rule As AlarmRule)

        _databaseManager.ExecuteInTransaction(
            Sub(connection As SqliteConnection, transaction As SqliteTransaction)

                Using command As SqliteCommand = connection.CreateCommand()

                    command.Transaction = transaction

                    command.CommandText =
                        "INSERT INTO AlarmRules (Id, TagId, TagName, ""Group"", PLCId, PLCName, DataType, Operator, ThresholdValue, Severity, Message, Enabled, CreatedAt)
                         VALUES ($id, $tagId, $tagName, $group, $plcId, $plcName, $dataType, $operator, $thresholdValue, $severity, $message, $enabled, $createdAt)
                         ON CONFLICT(Id) DO UPDATE SET
                            TagId = excluded.TagId,
                            TagName = excluded.TagName,
                            ""Group"" = excluded.""Group"",
                            PLCId = excluded.PLCId,
                            PLCName = excluded.PLCName,
                            DataType = excluded.DataType,
                            Operator = excluded.Operator,
                            ThresholdValue = excluded.ThresholdValue,
                            Severity = excluded.Severity,
                            Message = excluded.Message,
                            Enabled = excluded.Enabled,
                            CreatedAt = excluded.CreatedAt;"

                    command.Parameters.AddWithValue("$id", rule.Id.ToString())
                    command.Parameters.AddWithValue("$tagId", rule.TagId.ToString())
                    command.Parameters.AddWithValue("$tagName", If(rule.TagName Is Nothing, CObj(DBNull.Value), CObj(rule.TagName)))
                    command.Parameters.AddWithValue("$group", If(rule.Group Is Nothing, CObj(DBNull.Value), CObj(rule.Group)))
                    command.Parameters.AddWithValue("$plcId", If(rule.PLCId.HasValue, CObj(rule.PLCId.Value.ToString()), CObj(DBNull.Value)))
                    command.Parameters.AddWithValue("$plcName", If(rule.PLCName Is Nothing, CObj(DBNull.Value), CObj(rule.PLCName)))
                    command.Parameters.AddWithValue("$dataType", If(rule.DataType Is Nothing, CObj(DBNull.Value), CObj(rule.DataType)))
                    command.Parameters.AddWithValue("$operator", rule.Operator.ToString())
                    command.Parameters.AddWithValue("$thresholdValue", If(rule.ThresholdValue Is Nothing, CObj(DBNull.Value), CObj(rule.ThresholdValue)))
                    command.Parameters.AddWithValue("$severity", rule.Severity.ToString())
                    command.Parameters.AddWithValue("$message", If(rule.Message Is Nothing, CObj(DBNull.Value), CObj(rule.Message)))
                    command.Parameters.AddWithValue("$enabled", If(rule.Enabled, 1, 0))
                    command.Parameters.AddWithValue("$createdAt", rule.CreatedAt.ToString("O", Globalization.CultureInfo.InvariantCulture))

                    command.ExecuteNonQuery()

                End Using

            End Sub)

    End Sub

End Class
