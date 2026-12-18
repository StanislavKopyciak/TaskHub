using TaskHub.Application.DTO.TaskItem;
using TaskHub.Core.Enums;

namespace TaskHub.Application.Services.TaskService;

public sealed class TaskQueueService
{
    private readonly PriorityService _priority;
    private readonly FirstTwoOptimizer _optimizer;

    public TaskQueueService(PriorityService priority, FirstTwoOptimizer optimizer)
    {
        _priority = priority;
        _optimizer = optimizer;
    }

    public IReadOnlyList<TaskItemDTO> Rank(IEnumerable<TaskItemDTO> tasks, DateTime now)
    {
        var active = tasks.Where(t => t.State == State.NotCompleted).ToList();
        foreach (var task in active)
        {
            task.QueueExplanation = null;
            task.Calculation = _priority.Calculate(task.DeadLine, task.EstimatedMinutes,
                task.Importance, task.Consequences, now);
        }
        var sorted = active.OrderByDescending(t => t.Calculation!.Score.HasValue)
            .ThenByDescending(t => t.Calculation!.Score)
            .ThenBy(t => t.DeadLine ?? DateTime.MaxValue)
            .ThenBy(t => t.Id).ToList();
        _optimizer.Optimize(sorted);
        return sorted;
    }
}
