using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Users.Responses;

public class ActivateUserResponse
{
    public required GetUserResponse User { get; init; }
    public required UserStatus Status { get; init; }
}