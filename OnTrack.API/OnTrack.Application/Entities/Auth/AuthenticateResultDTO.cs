namespace OnTrack.Application.Entities.Auth;

public class AuthenticateResultDTO
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required string Username { get; init; }
}