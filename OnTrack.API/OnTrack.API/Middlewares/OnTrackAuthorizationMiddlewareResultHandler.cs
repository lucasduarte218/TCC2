using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using OnTrack.API.Entities;

namespace OnTrack.API.Middlewares;

public class OnTrackAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler defaultHandler = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Succeeded)
        {
            await defaultHandler.HandleAsync(next, context, policy, authorizeResult);
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ApiResponse response = new()
            {
                Message = "O token informado não é válido. Autentique novamente",
                Success = false,
                Reason = "invalid_token"
            };
            await context.Response.WriteAsJsonAsync(response, context.RequestAborted);
        }
    }
}