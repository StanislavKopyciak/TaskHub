using System.Security.Cryptography;
using TaskHub.Application.DTO.User;
using TaskHub.Application.Interfaces;

namespace TaskHub.Infrastructure.Services.Auth;
public class RefreshTokenService : IRefreshTokenService
{
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepository _refreshRepos;
    public RefreshTokenService(IRefreshTokenRepository refreshRepos, IJwtService jwtService)
    {
        _refreshRepos = refreshRepos;
        _jwtService = jwtService;
    }

    public async Task<AuthResult?> RefreshAsync(string? token, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var stored = await _refreshRepos.GetByTokenAsync(token, ct);
        if (stored is null) return null;
        var now = DateTime.UtcNow;
        if (stored.Expires <= now)
        {
            await _refreshRepos.DeleteByTokenAsync(token, ct);
            return null;
        }
        var accessToken = _jwtService.GenerateAccessToken(stored.UserId);
        var nextToken = GenerateRefreshToken();
        if (await _refreshRepos.RotateAsync(token, nextToken, now, now.AddDays(7), ct) != 1)
            return null;
        return new AuthResult { AccessToken = accessToken, RefreshToken = nextToken };
    }

    public string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
}
