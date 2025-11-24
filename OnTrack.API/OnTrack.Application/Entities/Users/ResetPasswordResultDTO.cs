using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users;

public class ResetPasswordResultDTO
{
    public required string Username { get; init; }
    public required UserStatus Status { get; init; }
}