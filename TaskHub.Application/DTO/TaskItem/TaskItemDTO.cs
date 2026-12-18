using TaskHub.Core.Enums;
using TaskHub.Application.Services.TaskService;

namespace TaskHub.Application.DTO.TaskItem;
public class TaskItemDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DeadLine { get; set; }
    public State State { get; set; }
    public int? EstimatedMinutes { get; set; }
    public int? Importance { get; set; }
    public int? Consequences { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public PriorityExplanation? Calculation { get; set; }
    public string? QueueExplanation { get; set; }
}
