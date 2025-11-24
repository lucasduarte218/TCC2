using OnTrack.Application.Entities.Auth;

namespace OnTrack.Application.Interfaces.Authentication;

public interface IAuthService
{
    Task<AuthenticateResultDTO> AuthenticateAsync(AuthenticateDTO authenticateDTO, CancellationToken cancellationToken);
    Task<AuthenticateResultDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDTO, CancellationToken cancellationToken);
    Task<RevokeTokenResultDTO> RevokeTokenAsync(RevokeTokenDTO revokeTokenRequestDTO, CancellationToken cancellationToken);
}