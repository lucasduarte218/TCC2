namespace OnTrack.Application.Entities.Auth;

public class AuthenticateDTO
{
    public required string UsernameOrEmail { get; set; }
    public required string Password { get; set; }
}