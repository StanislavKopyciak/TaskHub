using Microsoft.AspNetCore.Authorization;
using TaskHub.Application.Interfaces;
using TaskHub.MVC.HttpCookieService;

namespace TaskHub.MVC.Middleware;
public class JwtRefreshMiddleware
{
    public const string RefreshedAccessKey = "TaskHub.RefreshedAccess";
    public const string RejectedAccessKey = "TaskHub.RejectedAccess";
    private readonly RequestDelegate _next;
    public JwtRefreshMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context, IJwtService jwtService,
        IRefreshTokenService refreshTokenService, CookieService cookieService)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null ||
            endpoint?.Metadata.GetMetadata<IAuthorizeData>() == null)
        {
            await _next(context);
            return;
        }

        var access = cookieService.GetAccessToken();
        var refresh = cookieService.GetRefreshToken();
        if ((string.IsNullOrEmpty(access) || !jwtService.ValidateAccessToken(access)) &&
            (!string.IsNullOrEmpty(access) || !string.IsNullOrEmpty(refresh)))
        {
            var tokens = await refreshTokenService.RefreshAsync(refresh, context.RequestAborted);
            if (tokens?.AccessToken is not null && tokens.RefreshToken is not null)
            {
                cookieService.SetAccessCookie(tokens.AccessToken);
                cookieService.SetRefreshCookie(tokens.RefreshToken);
                context.Items[RefreshedAccessKey] = tokens.AccessToken;
            }
            else
            {
                cookieService.ClearAuthCookie();
                context.Items[RejectedAccessKey] = true;
            }
        }
        await _next(context);
    }
}
