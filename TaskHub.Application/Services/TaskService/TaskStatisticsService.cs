using TaskHub.Application.DTO.TaskItem;
using TaskHub.Core.Entities;
using TaskHub.Core.Enums;

namespace TaskHub.Application.Services.TaskService;

public sealed class TaskStatisticsService
{
    private readonly PriorityService _priority;
    public const double MediumThreshold = 40;
    public const double HighThreshold = 70;

    public TaskStatisticsService(PriorityService priority) => _priority = priority;

    public TaskStatisticsDTO Calculate(IEnumerable<TaskItem> source, Guid userId,
        StatisticsPeriod period, StatisticsGrouping grouping, DateTime nowUtc, TimeZoneInfo zone)
    {
        if (userId == Guid.Empty) throw new ArgumentException("User id is required.", nameof(userId));
        if (nowUtc.Kind != DateTimeKind.Utc) throw new ArgumentException("UTC required.", nameof(nowUtc));
        if (!Enum.IsDefined(period)) throw new ArgumentOutOfRangeException(nameof(period));
        if (!Enum.IsDefined(grouping)) throw new ArgumentOutOfRangeException(nameof(grouping));

        var owned = source.Where(t => t.UserId == userId && t.CreatedAt <= nowUtc).ToList();
        DateOnly today = LocalDate(nowUtc, zone);
        var createdDates = owned.Where(t => t.CreatedAt != default)
            .Select(t => LocalDate(t.CreatedAt, zone)).ToList();
        var completionDates = owned.Where(t => t.State == State.Completed &&
                t.CompletedAt.HasValue && t.CompletedAt.Value != default && t.CompletedAt.Value <= nowUtc)
            .Select(t => LocalDate(t.CompletedAt!.Value, zone)).ToList();
        DateOnly from = period switch
        {
            StatisticsPeriod.Last7Days => today.AddDays(-6),
            StatisticsPeriod.Last30Days => today.AddDays(-29),
            StatisticsPeriod.ThisYear => new DateOnly(today.Year, 1, 1),
            _ => createdDates.Concat(completionDates).DefaultIfEmpty(today).Min()
        };

        bool InPeriod(DateOnly date) => date >= from && date <= today;
        var cohort = owned.Where(t => t.CreatedAt == default
                ? period == StatisticsPeriod.AllTime
                : InPeriod(LocalDate(t.CreatedAt, zone))).ToList();

        var completed = cohort.Count(t => t.State == State.Completed);
        var active = cohort.Where(t => t.State == State.NotCompleted).ToList();
        int overdue = active.Count(t => ProcessService.IsOverdue(t.State, t.DeadLine, nowUtc));

        int high = 0, medium = 0, low = 0, unestimated = 0;
        foreach (var task in active)
        {
            var score = _priority.Calculate(task.DeadLine, task.EstimatedMinutes,
                task.Importance, task.Consequences, nowUtc).Score;
            if (!score.HasValue) unestimated++;
            else if (score.Value >= HighThreshold) high++;
            else if (score.Value >= MediumThreshold) medium++;
            else low++;
        }

        var totals = completionDates.Where(InPeriod)
            .GroupBy(d => BucketStart(d, grouping))
            .ToDictionary(g => g.Key, g => g.Count());
        var points = BuildPoints(from, today, grouping, totals);

        int undated = owned.Count(t => t.State == State.Completed &&
            (!t.CompletedAt.HasValue || t.CompletedAt.Value == default || t.CompletedAt.Value > nowUtc));
        return new(period, grouping, from, today, cohort.Count, completed, active.Count, overdue,
            new(high, medium, low, unestimated), points, undated, owned.Count(t => t.CreatedAt == default));
    }

    private static DateOnly LocalDate(DateTime utc, TimeZoneInfo zone) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone));

    private static DateOnly BucketStart(DateOnly date, StatisticsGrouping grouping) => grouping switch
    {
        StatisticsGrouping.Week => date.AddDays(-(((int)date.DayOfWeek + 6) % 7)),
        StatisticsGrouping.Month => new DateOnly(date.Year, date.Month, 1),
        _ => date
    };

    private static DateOnly NextBucket(DateOnly start, StatisticsGrouping grouping) => grouping switch
    {
        StatisticsGrouping.Week => start.AddDays(7),
        StatisticsGrouping.Month => start.AddMonths(1),
        _ => start.AddDays(1)
    };

    private static IReadOnlyList<ProductivityPoint> BuildPoints(DateOnly from, DateOnly through,
        StatisticsGrouping grouping, IReadOnlyDictionary<DateOnly, int> totals)
    {
        var points = new List<ProductivityPoint>();
        DateOnly last = BucketStart(through, grouping);
        for (var key = BucketStart(from, grouping);;)
        {
            DateOnly start = key < from ? from : key;
            DateOnly end = key == last ? through : NextBucket(key, grouping).AddDays(-1);
            points.Add(new(start, end, totals.GetValueOrDefault(key)));
            if (key == last) break;
            key = NextBucket(key, grouping);
        }
        return points;
    }
}
