namespace OnTrack.Application.Entities.Users;

public class ActivateUserDTO
{
    public required string Username { get; init; }
    public required string Token { get; init; }
    public required string Password { get; init; }
}