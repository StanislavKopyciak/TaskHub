using TaskHub.Core.Enums;

namespace TaskHub.Application.Services.TaskService;

public sealed class ProcessService
{
    public static bool IsOverdue(State state, DateTime? deadline, DateTime now) =>
        state == State.NotCompleted && deadline.HasValue && deadline.Value != default && deadline.Value < now;
}
