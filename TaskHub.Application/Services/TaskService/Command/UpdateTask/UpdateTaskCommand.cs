using MediatR;
using TaskHub.Application.Common;
using TaskHub.Application.DTO.TaskItem;

namespace TaskHub.Application.Services.TaskService.Command.UpdateTask;
public class UpdateTaskCommand : IRequest<Results<TaskItemDTO>>
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DeadLine { get; set; }
    public int? EstimatedMinutes { get; set; }
    public int? Importance { get; set; }
    public int? Consequences { get; set; }
}
