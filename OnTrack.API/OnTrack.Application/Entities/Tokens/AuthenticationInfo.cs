using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Entities.Tokens;

public record AuthenticationInfo
{
    public required Guid JwtId { get; set; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string Subject { get; init; }
    public required DateTimeOffset NotBefore { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required DateTimeOffset IssuedAt { get; init; }
    public required UserContext UserContext { get; init; }
    public required string JwtToken { get; init; }
}