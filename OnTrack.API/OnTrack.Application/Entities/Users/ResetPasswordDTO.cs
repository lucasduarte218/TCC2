namespace OnTrack.Application.Entities.Users;

public class ResetPasswordDTO
{
    public required string Username { get; init; }
    public required string Token { get; init; }
    public required string NewPassword { get; init; }
    public required string ConfirmPassword { get; init; }
}