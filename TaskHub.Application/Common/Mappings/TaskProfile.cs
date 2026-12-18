using AutoMapper;
using TaskHub.Application.DTO.TaskItem;
using TaskHub.Application.Services.TaskService.Command.CreateTask;
using TaskHub.Application.Services.TaskService.Command.UpdateTask;
using TaskHub.Core.Entities;

namespace TaskHub.Application.Common.Mappings;
public class TaskProfile : Profile
{
    public TaskProfile()
    {
        CreateMap<TaskCreateDTO, CreateTaskCommand>()
            .ForMember(d => d.UserId, o => o.Ignore());
        CreateMap<TaskCreateDTO, UpdateTaskCommand>()
            .ForMember(d => d.UserId, o => o.Ignore());
        CreateMap<TaskItem, TaskItemDTO>()
            .ForMember(d => d.DeadLine, o => o.MapFrom(s => s.DeadLine == default ? (DateTime?)null : s.DeadLine))
            .ForMember(d => d.Calculation, o => o.Ignore())
            .ForMember(d => d.QueueExplanation, o => o.Ignore());
        CreateMap<CreateTaskCommand, TaskItem>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.CompletedAt, o => o.Ignore())
            .ForMember(d => d.State, o => o.Ignore())
            .ForMember(d => d.Priority, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description ?? string.Empty));
    }
}
