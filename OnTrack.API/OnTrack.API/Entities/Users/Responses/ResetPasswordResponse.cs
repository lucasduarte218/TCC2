using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Users.Responses;

public class ResetPasswordResponse
{
    public required string Username { get; init; }
    public required UserStatus Status { get; init; }
}