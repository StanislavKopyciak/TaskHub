using AutoMapper;
using MediatR;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;
using TaskHub.Core.Entities;

namespace TaskHub.Application.Services.TaskService.Query.GetAllTasks
{
    public class GetAllTasksHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskItemDTO>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly TaskQueueService _queue;
        private readonly IMapper _mapper;

        public GetAllTasksHandler(ITaskRepository taskRepository, IMapper mapper, TaskQueueService queue)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
            _queue = queue;
        }

        public async Task<IEnumerable<TaskItemDTO>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _taskRepository.GetAllByUserIdAsync(request.UserId, cancellationToken);

            var dtos = _mapper.Map<List<TaskItemDTO>>(tasks);
            var completed = dtos.Where(t => t.State == TaskHub.Core.Enums.State.Completed)
                .OrderByDescending(t => t.UpdatedAt).ThenBy(t => t.Id);
            return _queue.Rank(dtos, DateTime.UtcNow).Concat(completed).ToList();
        }
    }
}
