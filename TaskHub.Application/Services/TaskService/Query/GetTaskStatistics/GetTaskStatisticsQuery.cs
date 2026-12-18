using MediatR;
using TaskHub.Application.DTO.TaskItem;

namespace TaskHub.Application.Services.TaskService.Query.GetTaskStatistics;

public sealed record GetTaskStatisticsQuery(Guid UserId, StatisticsPeriod Period,
    StatisticsGrouping Grouping, DateTime NowUtc, TimeZoneInfo TimeZone) : IRequest<TaskStatisticsDTO>;
