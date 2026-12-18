using AutoMapper;
using MediatR;
using TaskHub.Application.Common;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;
using TaskHub.Core.Entities;

namespace TaskHub.Application.Services.TaskService.Command.UpdateTask
{
    public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, Results<TaskItemDTO>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        public UpdateTaskHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<Results<TaskItemDTO>> Handle(UpdateTaskCommand command, CancellationToken ct)
        {
            var task = await _taskRepository.GetByIdAsync(command.Id, ct);
            if (task == null || task.UserId != command.UserId)
                return Results<TaskItemDTO>.Fail("Завдання не знайдено.");

            var validation = await new UpdateTaskValidator().ValidateAsync(command, ct);
            if (!validation.IsValid)
                return Results<TaskItemDTO>.Fail(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            task.Title = command.Title.Trim();
            task.Description = command.Description ?? string.Empty;
            task.DeadLine = command.DeadLine!.Value;
            task.EstimatedMinutes = command.EstimatedMinutes;
            task.Importance = command.Importance;
            task.Consequences = command.Consequences;
            task.UpdatedAt = DateTime.UtcNow;

            if (await _taskRepository.UpdateAsync(task, ct) == 0)
                return Results<TaskItemDTO>.Fail("Завдання не знайдено.");

            return Results<TaskItemDTO>.Ok(_mapper.Map<TaskItemDTO>(task));
        }
    }
}
