namespace OnTrack.API.Entities.Auth;

public class AuthenticateResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public DateTimeOffset ExpiresAt { get; init; }
    public required string Username { get; init; }
}