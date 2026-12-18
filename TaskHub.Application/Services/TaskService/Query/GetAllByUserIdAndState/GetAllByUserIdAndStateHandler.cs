using AutoMapper;
using MediatR;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;

namespace TaskHub.Application.Services.TaskService.Query.GetAllByUserIdAndState
{
    public class GetAllByUserIdAndStateHandler : IRequestHandler<GetAllByUserIdAndStateQuery, IEnumerable<TaskItemDTO>>
    {
        private readonly IMapper _mapper;
        private readonly ITaskRepository _taskRepository;
        private readonly TaskQueueService _queue;

        public GetAllByUserIdAndStateHandler(IMapper mapper, ITaskRepository taskRepository, TaskQueueService queue)
        {
            _mapper = mapper;
            _queue = queue;
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItemDTO>> Handle(GetAllByUserIdAndStateQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _taskRepository.GetAllByUserIdAndStateAsync(request.UserId, request.State, cancellationToken);

            var dtos = _mapper.Map<List<TaskItemDTO>>(tasks);
            var completed = dtos.Where(t => t.State == TaskHub.Core.Enums.State.Completed)
                .OrderByDescending(t => t.UpdatedAt).ThenBy(t => t.Id);
            return _queue.Rank(dtos, DateTime.UtcNow).Concat(completed).ToList();
        }
    }
}
