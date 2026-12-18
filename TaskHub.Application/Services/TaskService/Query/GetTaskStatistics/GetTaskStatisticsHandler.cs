using MediatR;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Interfaces;

namespace TaskHub.Application.Services.TaskService.Query.GetTaskStatistics;

public sealed class GetTaskStatisticsHandler : IRequestHandler<GetTaskStatisticsQuery, TaskStatisticsDTO>
{
    private readonly ITaskRepository _repository;
    private readonly TaskStatisticsService _statistics;

    public GetTaskStatisticsHandler(ITaskRepository repository, TaskStatisticsService statistics)
    {
        _repository = repository;
        _statistics = statistics;
    }

    public async Task<TaskStatisticsDTO> Handle(GetTaskStatisticsQuery request, CancellationToken ct)
    {
        // One owner-scoped, read-only repository query. No user ID comes from a request parameter.
        if (request.UserId == Guid.Empty) throw new ArgumentException("User id is required.");
        var tasks = await _repository.GetAllByUserIdAsync(request.UserId, ct);
        return _statistics.Calculate(tasks, request.UserId, request.Period,
            request.Grouping, request.NowUtc, request.TimeZone);
    }
}
