using TaskHub.Core.Entities;

namespace TaskHub.Application.Interfaces;
public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct);
    Task<RefreshToken> AddAsync(RefreshToken token, CancellationToken ct);
    Task<int> RotateAsync(string oldToken, string newToken, DateTime now, DateTime expires, CancellationToken ct);
    Task<int> DeleteByTokenAsync(string token, CancellationToken ct);
}
