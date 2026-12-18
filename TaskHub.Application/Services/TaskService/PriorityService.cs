namespace TaskHub.Application.Services.TaskService;

public enum TimingStatus
{
    OnTrack, Overdue, InsufficientTime, StartNow, EstimateRequired
}

public sealed record PriorityExplanation(
    double? Score, double? UrgencyPoints, double? ImportancePoints, double? ConsequencesPoints,
    double? MinutesUntilDeadline, double? SlackMinutes, TimingStatus Timing)
{
    public string TimingLabel => Timing switch
    {
        TimingStatus.Overdue => "Прострочено",
        TimingStatus.InsufficientTime => "Часу вже недостатньо",
        TimingStatus.StartNow => "Почати зараз",
        TimingStatus.EstimateRequired => "Уточніть оцінку",
        _ => "Є запас часу"
    };
}

public sealed class PriorityService
{
    public const double HorizonMinutes = 1440;

    public PriorityExplanation Calculate(DateTime? deadline, int? estimatedMinutes, int? importance,
        int? consequences, DateTime now)
    {
        double? d = deadline.HasValue && deadline.Value != default
            ? (deadline.Value - now).TotalMinutes : null;
        double? slack = estimatedMinutes is > 0 && d.HasValue ? d.Value - estimatedMinutes.Value : null;
        var timing = ProcessService.IsOverdue(TaskHub.Core.Enums.State.NotCompleted, deadline, now) ? TimingStatus.Overdue
            : slack is < 0 ? TimingStatus.InsufficientTime
            : slack == 0 ? TimingStatus.StartNow
            : !slack.HasValue ? TimingStatus.EstimateRequired
            : TimingStatus.OnTrack;

        if (!slack.HasValue || importance is not (>= 1 and <= 5) ||
            consequences is not (>= 1 and <= 5))
            return new(null, null, null, null, d, slack,
                timing == TimingStatus.OnTrack ? TimingStatus.EstimateRequired : timing);

        double u = Math.Clamp(1 - slack.Value / HorizonMinutes, 0, 1);
        double urgency = 50 * u;
        double i = 30 * (importance.Value - 1) / 4.0;
        double c = 20 * (consequences.Value - 1) / 4.0;
        return new(Math.Clamp(urgency + i + c, 0, 100), urgency, i, c, d, slack, timing);
    }
}
