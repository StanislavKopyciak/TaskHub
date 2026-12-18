using AutoMapper;
using MediatR;
using TaskHub.Application.Common;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;
using TaskHub.Core.Entities;

namespace TaskHub.Application.Services.TaskService.Query.GetTask
{
    public class GetTaskHandler : IRequestHandler<GetTaskQuery, Results<TaskItemDTO>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        private readonly PriorityService _priority;

        public GetTaskHandler(
            ITaskRepository repository,
            IMapper mapper, PriorityService priority)
        {
            _taskRepository = repository;
            _mapper = mapper;
            _priority = priority;
        }

        public async Task<Results<TaskItemDTO>> Handle(GetTaskQuery command, CancellationToken ct)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId, ct);

            if (task == null || task.UserId != command.UserId)
                return Results<TaskItemDTO>.Fail("Завдання не знайдено.");

            var dto = _mapper.Map<TaskItemDTO>(task);

            if (dto.State == TaskHub.Core.Enums.State.NotCompleted)
                dto.Calculation = _priority.Calculate(dto.DeadLine, dto.EstimatedMinutes,
                    dto.Importance, dto.Consequences, DateTime.UtcNow);
            return Results<TaskItemDTO>.Ok(dto);
        }
    }
}
