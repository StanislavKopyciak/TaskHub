using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Services.TaskService.Query.GetTaskStatistics;
using TaskHub.MVC.Services;

namespace TaskHub.MVC.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class StatisticsController : Controller
{
    private readonly IMediator _mediator;
    public StatisticsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("/Statistics")]
    [HttpGet("/Statistics/Index")]
    public async Task<IActionResult> Index([FromQuery] StatisticsPeriod period = StatisticsPeriod.Last30Days,
        [FromQuery] StatisticsGrouping? grouping = null, CancellationToken ct = default)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || userId == Guid.Empty)
            return Challenge();
        if (!ModelState.IsValid || !Enum.IsDefined(period) || (grouping.HasValue && !Enum.IsDefined(grouping.Value)))
            return BadRequest("Некоректний період або групування.");

        var selectedGrouping = grouping ?? (period is StatisticsPeriod.ThisYear or StatisticsPeriod.AllTime
            ? StatisticsGrouping.Month : StatisticsGrouping.Day);
        var result = await _mediator.Send(new GetTaskStatisticsQuery(userId, period,
            selectedGrouping, DateTime.UtcNow, KyivTime.TimeZone), ct);
        return View(result);
    }
}
