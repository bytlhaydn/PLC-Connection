Imports System.Linq

' Sprint 22.4: a pure consumer of the three existing history repositories
' (RuntimeStatisticsRepository - Sprints 21.4/22.1, TagReadHistoryRepository -
' Sprint 22.2, TagWriteHistoryRepository - Sprint 22.3). Never executes SQL
' itself, never opens a database connection, never collects new PLC data,
' never adds a table - every method here is: call an existing repository
' query, then aggregate the already-materialized List(Of T) it returns with
' LINQ/a single manual pass. Analytics failures are caught and logged here
' independently of whatever the repositories themselves already do, so a
' bug in aggregation logic can never surface as an unhandled exception that
' might otherwise propagate into a caller on the polling/UI thread.
Public Class HistoricalAnalyticsService

    Private ReadOnly _runtimeStatisticsRepository As RuntimeStatisticsRepository
    Private ReadOnly _tagReadHistoryRepository As TagReadHistoryRepository
    Private ReadOnly _tagWriteHistoryRepository As TagWriteHistoryRepository

    Public Sub New(runtimeStatisticsRepository As RuntimeStatisticsRepository,
                   tagReadHistoryRepository As TagReadHistoryRepository,
                   tagWriteHistoryRepository As TagWriteHistoryRepository)

        _runtimeStatisticsRepository = runtimeStatisticsRepository
        _tagReadHistoryRepository = tagReadHistoryRepository
        _tagWriteHistoryRepository = tagWriteHistoryRepository

    End Sub

    ' ----------------------------------------------------------------
    ' Runtime Analytics
    ' ----------------------------------------------------------------

    Public Function AnalyzeRuntimeHistory(startDate As DateTime, endDate As DateTime) As RuntimeAnalyticsResult

        Try

            Dim records As List(Of RuntimeStatistics) = _runtimeStatisticsRepository.GetByDateRange(startDate, endDate)

            Dim result As New RuntimeAnalyticsResult With {
                .StartDate = startDate,
                .EndDate = endDate,
                .SampleCount = records.Count
            }

            If records.Count = 0 Then
                Return result
            End If

            Dim cpuStats = ComputeStats(records.Where(Function(r) r.CpuUsage.HasValue).Select(Function(r) r.CpuUsage.Value))
            result.AverageCpuUsage = cpuStats.Average
            result.MinCpuUsage = cpuStats.Min
            result.MaxCpuUsage = cpuStats.Max

            Dim memoryStats = ComputeStats(records.Where(Function(r) r.MemoryUsageMB.HasValue).Select(Function(r) r.MemoryUsageMB.Value))
            result.AverageMemoryUsageMB = memoryStats.Average
            result.MinMemoryUsageMB = memoryStats.Min
            result.MaxMemoryUsageMB = memoryStats.Max

            Dim workingSetStats = ComputeStats(records.Where(Function(r) r.WorkingSetMB.HasValue).Select(Function(r) r.WorkingSetMB.Value))
            result.AverageWorkingSetMB = workingSetStats.Average
            result.PeakWorkingSetMB = workingSetStats.Max

            Dim threadStats = ComputeStats(records.Where(Function(r) r.ThreadCount.HasValue).Select(Function(r) CDbl(r.ThreadCount.Value)))
            result.AverageThreadCount = threadStats.Average
            result.PeakThreadCount = If(threadStats.Max.HasValue, CInt(threadStats.Max.Value), CType(Nothing, Integer?))

            Dim alarmStats = ComputeStats(records.Select(Function(r) CDbl(r.ActiveAlarmCount)))
            result.AverageActiveAlarmCount = alarmStats.Average
            result.MaxActiveAlarmCount = If(alarmStats.Max.HasValue, CInt(alarmStats.Max.Value), CType(Nothing, Integer?))

            Return result

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "HistoricalAnalyticsService")
            Return New RuntimeAnalyticsResult With {.StartDate = startDate, .EndDate = endDate, .SampleCount = 0}

        End Try

    End Function

    ' ----------------------------------------------------------------
    ' Tag Read Analytics
    ' ----------------------------------------------------------------

    ' Single-tag query: TagReadHistoryRepository.GetByTag(tagName) is the
    ' more selective existing query for one specific tag (never pulls in
    ' every other tag's rows the way GetByDateRange would), so the date
    ' window is then applied as one in-memory filter over just that tag's
    ' history.
    Public Function AnalyzeTagReadHistory(tagName As String, startDate As DateTime, endDate As DateTime) As TagReadAnalyticsResult

        Try

            Dim inRange As List(Of TagReadHistoryEntry) =
                _tagReadHistoryRepository.GetByTag(tagName).
                Where(Function(e) e.Timestamp >= startDate AndAlso e.Timestamp <= endDate).
                ToList()

            Return BuildReadResult(tagName, startDate, endDate, inRange)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "HistoricalAnalyticsService")
            Return New TagReadAnalyticsResult With {.TagName = tagName, .StartDate = startDate, .EndDate = endDate}

        End Try

    End Function

    ' All-tags breakdown: TagReadHistoryRepository.GetByDateRange(...) is
    ' the more selective existing query for a time window across every tag,
    ' grouped once (a single pass over the returned list) into one result
    ' per tag.
    Public Function AnalyzeAllTagReads(startDate As DateTime, endDate As DateTime) As List(Of TagReadAnalyticsResult)

        Try

            Dim records As List(Of TagReadHistoryEntry) = _tagReadHistoryRepository.GetByDateRange(startDate, endDate)

            Return records.
                GroupBy(Function(r) r.TagName).
                Select(Function(g) BuildReadResult(g.Key, startDate, endDate, g.ToList())).
                ToList()

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "HistoricalAnalyticsService")
            Return New List(Of TagReadAnalyticsResult)

        End Try

    End Function

    Public Function GetMostFrequentlyReadTags(startDate As DateTime, endDate As DateTime, Optional topCount As Integer = 10) As List(Of TagReadAnalyticsResult)

        Return AnalyzeAllTagReads(startDate, endDate).
            OrderByDescending(Function(r) r.TotalReadCount).
            Take(topCount).
            ToList()

    End Function

    Private Function BuildReadResult(tagName As String, startDate As DateTime, endDate As DateTime, entries As List(Of TagReadHistoryEntry)) As TagReadAnalyticsResult

        Dim result As New TagReadAnalyticsResult With {
            .TagName = tagName,
            .StartDate = startDate,
            .EndDate = endDate,
            .TotalReadCount = entries.Count
        }

        If entries.Count = 0 Then
            Return result
        End If

        result.SuccessfulReadCount = entries.FindAll(Function(e) e.Quality = TagReadQuality.Good).Count

        Dim durationStats = ComputeStats(entries.Select(Function(e) CDbl(e.ReadDurationMs)))
        result.AverageReadDurationMs = durationStats.Average
        result.MinReadDurationMs = durationStats.Min
        result.MaxReadDurationMs = durationStats.Max

        result.LastReadTime = entries.Max(Function(e) e.Timestamp)

        Return result

    End Function

    ' ----------------------------------------------------------------
    ' Tag Write Analytics
    ' ----------------------------------------------------------------

    Public Function AnalyzeTagWriteHistory(tagName As String, startDate As DateTime, endDate As DateTime) As TagWriteAnalyticsResult

        Try

            Dim inRange As List(Of TagWriteHistoryEntry) =
                _tagWriteHistoryRepository.GetByTag(tagName).
                Where(Function(e) e.Timestamp >= startDate AndAlso e.Timestamp <= endDate).
                ToList()

            Return BuildWriteResult(tagName, startDate, endDate, inRange)

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "HistoricalAnalyticsService")
            Return New TagWriteAnalyticsResult With {.TagName = tagName, .StartDate = startDate, .EndDate = endDate}

        End Try

    End Function

    Public Function AnalyzeAllTagWrites(startDate As DateTime, endDate As DateTime) As List(Of TagWriteAnalyticsResult)

        Try

            Dim records As List(Of TagWriteHistoryEntry) = _tagWriteHistoryRepository.GetByDateRange(startDate, endDate)

            Return records.
                GroupBy(Function(r) r.TagName).
                Select(Function(g) BuildWriteResult(g.Key, startDate, endDate, g.ToList())).
                ToList()

        Catch ex As Exception

            LoggingService.Instance.LogException(ex, "HistoricalAnalyticsService")
            Return New List(Of TagWriteAnalyticsResult)

        End Try

    End Function

    Public Function GetMostFrequentlyWrittenTags(startDate As DateTime, endDate As DateTime, Optional topCount As Integer = 10) As List(Of TagWriteAnalyticsResult)

        Return AnalyzeAllTagWrites(startDate, endDate).
            OrderByDescending(Function(r) r.TotalWriteCount).
            Take(topCount).
            ToList()

    End Function

    Private Function BuildWriteResult(tagName As String, startDate As DateTime, endDate As DateTime, entries As List(Of TagWriteHistoryEntry)) As TagWriteAnalyticsResult

        Dim result As New TagWriteAnalyticsResult With {
            .TagName = tagName,
            .StartDate = startDate,
            .EndDate = endDate,
            .TotalWriteCount = entries.Count
        }

        If entries.Count = 0 Then
            Return result
        End If

        Dim durationStats = ComputeStats(entries.Select(Function(e) CDbl(e.WriteDurationMs)))
        result.AverageWriteDurationMs = durationStats.Average
        result.MinWriteDurationMs = durationStats.Min
        result.MaxWriteDurationMs = durationStats.Max

        result.LastWriteTime = entries.Max(Function(e) e.Timestamp)

        Return result

    End Function

    ' ----------------------------------------------------------------
    ' Shared aggregation
    ' ----------------------------------------------------------------

    ' Average/Min/Max in one pass over values - "avoid multiple scans of
    ' the same collection." Returns all-Nothing for an empty sequence
    ' rather than throwing (System.Linq's own Average()/Min()/Max() throw
    ' on an empty sequence).
    Private Function ComputeStats(values As IEnumerable(Of Double)) As (Average As Double?, Min As Double?, Max As Double?)

        Dim count As Integer = 0
        Dim sum As Double = 0
        Dim min As Double = Double.MaxValue
        Dim max As Double = Double.MinValue

        For Each value As Double In values

            count += 1
            sum += value

            If value < min Then
                min = value
            End If

            If value > max Then
                max = value
            End If

        Next

        If count = 0 Then
            Return (CType(Nothing, Double?), CType(Nothing, Double?), CType(Nothing, Double?))
        End If

        Return (sum / count, min, max)

    End Function

End Class
