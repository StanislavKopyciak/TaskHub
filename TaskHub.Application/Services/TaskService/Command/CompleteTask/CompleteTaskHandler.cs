using MediatR;
using TaskHub.Application.Interfaces;
using TaskHub.Application.Services.TaskService.Command.CompleteTask;

public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, bool>
{
    private readonly ITaskRepository _taskRepository;

    public CompleteTaskCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public Task<bool> Handle(CompleteTaskCommand request, CancellationToken cancellationToken) =>
        _taskRepository.SetCompletionAsync(request.TaskId, request.UserId, true, DateTime.UtcNow, cancellationToken);
}
