using Microsoft.AspNetCore.Authentication;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Domain.Enums;
using OnTrack.Domain.Utils;
using OnTrack.Domain.ValueObjects;
using OnTrack.Infrastructure.Authentication;
using System.Security.Claims;

namespace OnTrack.API.Services;

public class HttpUserContext(IHttpContextAccessor httpContextAccessor, ILogger<HttpUserContext> logger) : IUserContextService
{
    public UserContext GetUserContext()
    {
        try
        {
            ClaimsPrincipal? principal = (httpContextAccessor.HttpContext?.User) ?? throw new Exception("Não foi possível obter detalhes do Usuário");

            long? userId = principal.GetInt64(JwtTokenClaims.Identifier);
            string? name = principal.GetString(JwtTokenClaims.GivenName);
            string? username = principal.GetString(JwtTokenClaims.Name);
            UserType? role = principal.GetEnum<UserType>(JwtTokenClaims.Role);
            long? companyId = principal.GetInt64(JwtTokenClaims.Company);
            UserStatus? status = principal.GetEnum<UserStatus>(JwtTokenClaims.Status);

            List<object?> requiredClaims =
            [
                userId,
                name,
                username,
                role,
                status,
            ];

            return requiredClaims.Any(claim => claim is null)
                ? throw new Exception("Usuário do contexto inválido")
                : new UserContext
                {
                    Name = name!,
                    UserId = userId!.Value,
                    Username = username!,
                    Type = role!.Value,
                    Status = status!.Value,
                    CompanyId = companyId,
                };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving user context.");
            throw;
        }
    }

    public bool TryGetUserContext(out UserContext? context)
    {
        try
        {
            context = GetUserContext();
            return true;
        }
        catch
        {
            context = null;
            return false;
        }
    }
}