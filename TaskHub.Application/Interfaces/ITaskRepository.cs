using TaskHub.Core.Entities;
using TaskHub.Core.Enums;

namespace TaskHub.Application.Interfaces
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetAllByUserIdAndStateAsync(Guid userId, State state, CancellationToken ct);
        Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(Guid userId, CancellationToken ct);
        Task<bool> SetCompletionAsync(Guid id, Guid userId, bool completed, DateTime nowUtc, CancellationToken ct);
    }
}
