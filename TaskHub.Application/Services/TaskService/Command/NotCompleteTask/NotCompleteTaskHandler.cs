using MediatR;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;
using TaskHub.Core.Entities;
using TaskHub.Core.Enums;

namespace TaskHub.Application.Services.TaskService.Command.NotCompleteTask
{
    public class NotCompleteTaskHandler : IRequestHandler<NotCompleteTaskCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public NotCompleteTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle(NotCompleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
            if (task == null)
                return false;

            if (task.UserId != request.UserId)
            {
                return false;
            }

            task.State = State.NotCompleted;
            task.UpdatedAt = DateTime.UtcNow;
            return await _taskRepository.UpdateAsync(task, cancellationToken) > 0;
        }
    }
}
