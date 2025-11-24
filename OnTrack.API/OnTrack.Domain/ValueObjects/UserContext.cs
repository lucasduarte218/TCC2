using OnTrack.Domain.Enums;

namespace OnTrack.Domain.ValueObjects;

public record UserContext
{
    public required long UserId { get; init; }
    public required string Name { get; init; }
    public required string Username { get; init; }
    public required UserType Type { get; init; }
    public required UserStatus Status { get; init; }
    public long? CompanyId { get; init; }
}