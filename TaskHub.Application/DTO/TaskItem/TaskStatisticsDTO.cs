namespace TaskHub.Application.DTO.TaskItem;

public enum StatisticsPeriod { Last7Days, Last30Days, ThisYear, AllTime }
public enum StatisticsGrouping { Day, Week, Month }

public sealed record PriorityDistribution(int High, int Medium, int Low, int Unestimated)
{
    public int Total => High + Medium + Low + Unestimated;
}

public sealed record ProductivityPoint(DateOnly StartDate, DateOnly EndDate, int Completed);

public sealed record TaskStatisticsDTO(
    StatisticsPeriod Period, StatisticsGrouping Grouping,
    DateOnly From, DateOnly Through,
    int TotalTasks, int CompletedTasks, int ActiveTasks, int OverdueTasks,
    PriorityDistribution Priorities,
    IReadOnlyList<ProductivityPoint> Productivity,
    int UndatedCompletedTasks, int UnknownCreationDates)
{
    public double CompletionPercent => Percent(CompletedTasks, TotalTasks);
    public double OverduePercent => Percent(OverdueTasks, TotalTasks);
    public int ProductivityTotal => Productivity.Sum(p => p.Completed);

    public static double Percent(int count, int total) =>
        total == 0 ? 0 : Math.Round(100d * count / total, 1, MidpointRounding.AwayFromZero);
}
