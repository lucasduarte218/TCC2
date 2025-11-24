using OnTrack.API.Entities.Auth;
using OnTrack.Application.Entities.Auth;

namespace OnTrack.API.Mappers;

public static class AuthMapper
{
    public static AuthenticateDTO ToDTO(this AuthenticateRequest authenticateRequest)
    {
        return new AuthenticateDTO()
        {
            UsernameOrEmail = authenticateRequest.Username,
            Password = authenticateRequest.Password
        };
    }

    public static AuthenticateResponse ToResponse(this AuthenticateResultDTO authenticateResultDTO)
    {
        return new AuthenticateResponse
        {
            AccessToken = authenticateResultDTO.AccessToken,
            RefreshToken = authenticateResultDTO.RefreshToken,
            ExpiresAt = authenticateResultDTO.ExpiresAt,
            Username = authenticateResultDTO.Username,
        };
    }

    public static RefreshTokenDTO ToDTO(this RefreshTokenRequest refreshTokenRequest)
    {
        return new RefreshTokenDTO
        {
            RefreshToken = refreshTokenRequest.RefreshToken,
        };
    }
}