using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users;

public class ActivateUserResultDTO
{
    public required GetUserResultDTO User { get; init; }
    public required UserStatus Status { get; init; }
}