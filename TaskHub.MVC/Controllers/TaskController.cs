using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Services.TaskService.Command.CompleteTask;
using TaskHub.Application.Services.TaskService.Command.CreateTask;
using TaskHub.Application.Services.TaskService.Command.UpdateTask;
using TaskHub.Application.Services.TaskService.Command.NotCompleteTask;
using TaskHub.Application.Services.TaskService.Query.GetAllByUserIdAndState;
using TaskHub.Application.Services.TaskService.Query.GetTask;
using TaskHub.MVC.Models;
using TaskHub.MVC.Services;

namespace TaskHub.MVC.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class TaskController : Controller
{
    private readonly IValidator<CreateTaskCommand> _validatorTaskCreate;
    private readonly IValidator<UpdateTaskCommand> _validatorTaskUpdate;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public TaskController(IValidator<CreateTaskCommand> validatorCreate,
        IValidator<UpdateTaskCommand> validatorUpdate, IMapper mapper, IMediator mediator)
    {
        _validatorTaskCreate = validatorCreate;
        _validatorTaskUpdate = validatorUpdate;
        _mapper = mapper;
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;

    [HttpGet]
    public IActionResult Create() => View(new TaskCreateDTO { Hours = 0, Minutes = 0 });

    [HttpPost("/Task/Create")]
    public async Task<IActionResult> Create(TaskCreateDTO dto, CancellationToken ct)
    {
        if (!ValidateInput(dto, out var utc)) return View(dto);
        var command = _mapper.Map<CreateTaskCommand>(dto);
        command.UserId = CurrentUserId;
        command.DeadLine = utc;
        var validation = await _validatorTaskCreate.ValidateAsync(command, ct);
        AddErrors(validation);
        if (!ModelState.IsValid) return View(dto);

        var result = await _mediator.Send(command, ct);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Error ?? "Не вдалося створити завдання.");
            return View(dto);
        }
        TempData["Success"] = "Завдання створено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/Task/Edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTaskQuery { TaskId = id, UserId = CurrentUserId }, ct);
        if (!result.Success || result.Value is null) return NotFound();
        var t = result.Value;
        return View(new TaskCreateDTO
        {
            Id = t.Id, Title = t.Title, Description = t.Description, DeadLine = KyivTime.ToLocal(t.DeadLine),
            Hours = t.EstimatedMinutes / 60, Minutes = t.EstimatedMinutes % 60,
            Importance = t.Importance, Consequences = t.Consequences
        });
    }

    [HttpPost("/Task/Edit/{id}")]
    public async Task<IActionResult> Edit([FromRoute] Guid id, TaskCreateDTO dto, CancellationToken ct)
    {
        if (id == Guid.Empty || dto.Id != id) return BadRequest();
        var existing = await _mediator.Send(new GetTaskQuery { TaskId = id, UserId = CurrentUserId }, ct);
        if (!existing.Success) return NotFound();
        if (!ValidateInput(dto, out var utc)) return View(dto);
        var command = _mapper.Map<UpdateTaskCommand>(dto);
        command.UserId = CurrentUserId;
        command.DeadLine = utc;
        var validation = await _validatorTaskUpdate.ValidateAsync(command, ct);
        AddErrors(validation);
        if (!ModelState.IsValid) return View(dto);

        var result = await _mediator.Send(command, ct);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Error ?? "Не вдалося оновити завдання.");
            return View(dto);
        }
        TempData["Success"] = "Завдання оновлено.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool FieldValid(string key) =>
        !ModelState.TryGetValue(key, out var entry) || entry.Errors.Count == 0;

    private bool ValidateInput(TaskCreateDTO dto, out DateTime utc)
    {
        if (!KyivTime.TryToUtc(dto.DeadLine, out utc) && FieldValid(nameof(dto.DeadLine)))
            ModelState.AddModelError(nameof(dto.DeadLine), "Вкажіть коректний час за Києвом (не неоднозначний час переходу на літній/зимовий час).");
        if (dto.EstimatedMinutes is not > 0 && FieldValid(nameof(dto.Hours)) &&
            FieldValid(nameof(dto.Minutes)))
            ModelState.AddModelError(nameof(dto.Minutes), "Тривалість має бути більшою за 0 хвилин.");
        return ModelState.IsValid;
    }

    private void AddErrors(FluentValidation.Results.ValidationResult validation)
    {
        foreach (var error in validation.Errors)
            ModelState.AddModelError(error.PropertyName == "EstimatedMinutes" ? nameof(TaskCreateDTO.Minutes) : error.PropertyName,
                error.ErrorMessage);
    }

    [HttpGet("/Task/Index")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await _mediator.Send(
        new GetAllByUserIdAndStateQuery { UserId = CurrentUserId, State = Core.Enums.State.NotCompleted }, ct));

    [HttpGet("/Task/CompletedList")]
    public async Task<IActionResult> CompletedList(CancellationToken ct) => View(await _mediator.Send(
        new GetAllByUserIdAndStateQuery { UserId = CurrentUserId, State = Core.Enums.State.Completed }, ct));

    [HttpGet("/Task/Details/{id}")]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTaskQuery { TaskId = id, UserId = CurrentUserId }, ct);
        return result.Success ? View(result.Value) : NotFound();
    }

    [HttpPost("/Task/Delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteTaskCommand { Id = id, UserId = CurrentUserId }, ct);
        if (!result.Success) TempData["Error"] = result.Error;
        else TempData["Success"] = "Завдання видалено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct) =>
        await _mediator.Send(new CompleteTaskCommand(id, CurrentUserId), ct)
            ? RedirectToAction(nameof(Index)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken ct) =>
        await _mediator.Send(new NotCompleteTaskCommand { TaskId = id, UserId = CurrentUserId }, ct)
            ? RedirectToAction(nameof(Index)) : NotFound();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
