using MediatR;
using TaskHub.Application.Interfaces;

namespace TaskHub.Application.Services.TaskService.Command.NotCompleteTask;

public class NotCompleteTaskHandler : IRequestHandler<NotCompleteTaskCommand, bool>
{
    private readonly ITaskRepository _taskRepository;

    public NotCompleteTaskHandler(ITaskRepository taskRepository) => _taskRepository = taskRepository;

    public Task<bool> Handle(NotCompleteTaskCommand request, CancellationToken cancellationToken) =>
        _taskRepository.SetCompletionAsync(request.TaskId, request.UserId, false, DateTime.UtcNow, cancellationToken);
}
